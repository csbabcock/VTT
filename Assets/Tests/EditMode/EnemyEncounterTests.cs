using System.Collections;
using System.Collections.Generic;
using GameCore.DmTools;
using GameCore.EncounterMode.Grid;
using GameCore.EncounterMode.Services;
using GameCore.Networking;
using GameCore.PlayerData;
using GameCore.UI.InGame;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace GameCore.Tests.EditMode
{
    public class EnemyEncounterTests
    {
        [Test]
        public void Definition_CreatesIndependentSheetsWithAuthoredStats()
        {
            var definition = new EnemyDefinition
            { Name = "  Guard  ", HitPoints = 25, ArmorClass = 16, Strength = 14, Dexterity = 12, SpeedFeet = 25 };
            Assert.IsTrue(definition.TryValidate(out _));
            var first = definition.CreateSheet();
            var second = definition.CreateSheet();
            Assert.AreEqual("Guard", first.characterName);
            Assert.AreEqual(25, first.currentHitPoints);
            Assert.AreEqual(25, CharacterHitPoints.GetDisplayMaxHp(first));
            Assert.AreEqual(16, first.armorClass);
            Assert.AreEqual(14, first.strength);
            Assert.AreEqual(1, first.initiativeModifier);
            Assert.AreEqual(25, first.walkingSpeed);
            first.currentHitPoints = 0;
            Assert.AreEqual(25, second.currentHitPoints);
        }

        [Test]
        public void Definition_AuthoredHitPointsSurviveCombatStateAndResetCopy()
        {
            var initial = new EnemyDefinition { Name = "Guard", HitPoints = 25 }.CreateSheet();
            var resetCopy = PlayerDataJsonLoader.LoadFromJson(PlayerDataJsonLoader.ToJson(initial, false));

            Assert.IsTrue(resetCopy.useAuthoredMaxHitPoints);
            Assert.AreEqual(25, CharacterHitPoints.GetDisplayMaxHp(resetCopy));
            Assert.AreEqual(25, CharacterCombatState.FromSheet(resetCopy).CurrentHitPoints);
        }

        [TestCase("name")]
        [TestCase("hp")]
        [TestCase("ac")]
        [TestCase("strength")]
        [TestCase("dexterity")]
        [TestCase("speed")]
        public void Definition_RejectsInvalidAuthoringBeforeSpawn(string field)
        {
            var definition = new EnemyDefinition();
            switch (field)
            {
                case "name": definition.Name = " "; break;
                case "hp": definition.HitPoints = 0; break;
                case "ac": definition.ArmorClass = 0; break;
                case "strength": definition.Strength = 31; break;
                case "dexterity": definition.Dexterity = -1; break;
                case "speed": definition.SpeedFeet = 17; break;
            }
            Assert.IsFalse(definition.TryValidate(out var error));
            Assert.IsNotEmpty(error);
        }

        [TestCase(false, true, 10, true)]
        [TestCase(false, true, 0, false)]
        [TestCase(true, true, 0, true)]
        [TestCase(true, false, 10, false)]
        public void Roster_PreservesPlayerDeathSaveTurnsButExcludesDefeatedEnemies(bool player, bool sheet, int hp, bool expected) =>
            Assert.AreEqual(expected, EncounterRosterPolicy.CanParticipate(player, sheet, hp));

        [Test]
        public void ThreeRounds_TwoEnemiesThenDefeatRemovalAndRestart_DoNotStrandTurn()
        {
            var turns = new EncounterTurnOrderService();
            var participants = new[] { (101UL, 10), (102UL, 5), (201UL, 0) };
            turns.RollInitiative(participants, new ConstantRoller());
            for (int round = 0; round < 3; round++)
            {
                Assert.AreEqual(101, turns.CurrentActorId);
                Assert.AreEqual(102, turns.Advance());
                Assert.AreEqual(201, turns.Advance());
                Assert.AreEqual(101, turns.Advance());
            }
            Assert.IsFalse(EncounterRosterPolicy.CanParticipate(false, true, 0));
            turns.RemoveActor(101);
            Assert.AreEqual(102, turns.CurrentActorId);
            turns.RemoveActor(102);
            Assert.AreEqual(201, turns.CurrentActorId);
            turns.Clear();
            Assert.IsFalse(turns.HasTurns);
            turns.RollInitiative(participants, new ConstantRoller());
            Assert.AreEqual(101, turns.CurrentActorId);
        }

        [Test]
        public void SpawnPlacement_ChoosesNearestFreeCellAndRefusesFullGrid()
        {
            var grid = new TestGrid();
            Assert.IsTrue(EncounterSpawnPlacement.TryFind(grid, Vector3.zero, new Vector3[0], out var first));
            Assert.AreEqual(Vector3.zero, first);
            Assert.IsTrue(EncounterSpawnPlacement.TryFind(grid, Vector3.zero, new[] { first }, out var second));
            Assert.AreEqual(new Vector3(2, 0, 0), second);
            Assert.IsFalse(EncounterSpawnPlacement.TryFind(grid, Vector3.zero, new[] { first, second }, out _));
        }

        [Test]
        public void SpawnPlacement_RejectsBlockedCellsAndMissingGrid()
        {
            var grid = new TestGrid();
            grid.Grid[0, 0].IsWalkable = false;
            Assert.IsTrue(EncounterSpawnPlacement.TryFind(grid, Vector3.zero, new Vector3[0], out var position));
            Assert.AreEqual(new Vector3(2, 0, 0), position);
            Assert.IsFalse(EncounterSpawnPlacement.TryFind(null, Vector3.zero, new Vector3[0], out _));
        }

        [Test]
        public void UnspawnedSession_RejectsEnemyMutations()
        {
            var go = new GameObject("Session authority test");
            try
            {
                var authority = (IEnemyRosterAuthority)go.AddComponent(typeof(NetworkEncounterSession));
                Assert.IsFalse(authority.CanManageEnemies);
                Assert.IsFalse(authority.TrySpawnEnemy(new EnemyDefinition(), Vector3.zero, out _));
                Assert.IsFalse(authority.TryRemoveEnemy(101, out _));
                Assert.IsFalse(authority.TryResetEncounter(out _));
                Assert.IsFalse(authority.CanControlEnemy(101));
            }
            finally { Object.DestroyImmediate(go); }
        }

        [UnityTest]
        public IEnumerator EnemyForm_EmitsAuthoredStatsAndExplicitControlEvents()
        {
            using var host = new UiToolkitTestHost();
            var root = new VisualElement();
            host.Attach(root);
            var view = new DmEnemyControlsView();
            view.Initialize(root);
            view.SetState(true, true, true, false);
            root.Q<Foldout>().value = true;
            root.Q<TextField>("enemy-name").value = "Guard";
            root.Q<IntegerField>("enemy-hp").value = 25;
            EnemyDefinition captured = null;
            int controls = 0, removals = 0, resets = 0;
            view.SpawnRequested += value => captured = value;
            view.ControlRequested += () => controls++;
            view.RemoveRequested += () => removals++;
            view.ResetRequested += () => resets++;
            yield return null;
            Click(root.Q<Button>("dm-spawn-enemy"));
            Assert.AreEqual("Guard", captured.Name);
            Assert.AreEqual(25, captured.HitPoints);
            Click(root.Q<Button>("dm-control-enemy"));
            Click(root.Q<Button>("dm-remove-enemy"));
            Assert.AreEqual(0, removals);
            Click(root.Q<Button>("dm-confirm"));
            Click(root.Q<Button>("dm-reset-enemies"));
            Assert.AreEqual(0, resets);
            Click(root.Q<Button>("dm-cancel"));
            Click(root.Q<Button>("dm-confirm"));
            Assert.AreEqual(0, resets);
            Click(root.Q<Button>("dm-reset-enemies"));
            Click(root.Q<Button>("dm-confirm"));
            Click(root.Q<Button>("dm-remove-enemy"));
            view.SetState(true, true, true, false, 123, "Another enemy");
            Click(root.Q<Button>("dm-confirm"));
            Assert.AreEqual(1, controls);
            Assert.AreEqual(1, removals);
            Assert.AreEqual(1, resets);
            view.SetState(false, false, false, false);
            Assert.IsFalse(root.Q<Button>("dm-spawn-enemy").enabledSelf);
            Assert.IsFalse(root.Q<Button>("dm-control-enemy").enabledSelf);
        }

        private static void Click(Button button)
        {
            using var click = NavigationSubmitEvent.GetPooled();
            click.target = button;
            button.SendEvent(click);
        }

        private sealed class ConstantRoller : IInitiativeRoller { public int Roll() => 10; }
        private sealed class TestGrid : IGridGenerator
        {
            public GridCell[,] Grid { get; } = { { new GridCell(0, 0, Vector3.zero) }, { new GridCell(1, 0, new Vector3(2, 0, 0)) } };
            public float CellSize => 2;
            public Vector3 GridOrigin => Vector3.zero;
            public void GenerateGrid(Vector3 origin, int width, int height, float size, LayerMask ground) { }
            public GridCell GetCell(int x, int z) => Grid[x, z];
            public GridCell GetCellAtWorldPosition(Vector3 position) => null;
        }
    }
}
