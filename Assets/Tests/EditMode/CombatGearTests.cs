using GameCore.Combat.Feedback;
using GameCore.Combat.Targeting;
using GameCore.Interaction;
using GameCore.Combat.Definitions;
using GameCore.Combat;
using GameCore.PlayerData;
using NUnit.Framework;
using UnityEngine;

namespace GameCore.Tests.EditMode
{
    public sealed class CombatGearTests
    {
        [TestCase("Shortbow", true)]
        [TestCase(" Longbow ", true)]
        [TestCase("Hand Crossbow", false)]
        [TestCase("Light Crossbow", false)]
        [TestCase("Heavy Crossbow", false)]
        [TestCase("Fire Bolt", false)]
        public void DrawClipOnlyAppliesToBows(string weapon, bool expected)
        {
            Assert.AreEqual(expected, CombatGear.UsesBowDraw(weapon));
        }

        [TestCase(false, false, true)]
        [TestCase(true, false, false)]
        [TestCase(false, true, false)]
        public void EquippedGearStowsUnlessInCombatOrExplicitlyHeld(bool combat, bool hold, bool stow)
        {
            Assert.AreEqual(stow, EquipmentPresentation.ShouldStow(combat, hold));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void PickupPreservesDefinitionAndOnlyHoldReplacesWeapon(bool hold)
        {
            var from = new SheetEditData();
            from.inventory.Add(new SheetItem { name = "Returning Trident", equipped = true, definitionId = "item.r-i005" });
            Assert.True(WeaponTransfer.Drop(from, "Returning Trident", out var weapon, out _));
            Assert.IsEmpty(from.inventory);
            Assert.False(WeaponTransfer.Drop(from, "Returning Trident", out _, out _));
            var to = new SheetEditData();
            to.inventory.Add(new SheetItem { name = "Longsword", equipped = true });
            to.inventory.Add(new SheetItem { name = "Shield", equipped = true });
            Assert.True(WeaponTransfer.Take(to, weapon, hold, out _));
            Assert.AreEqual(!hold, to.inventory[0].equipped);
            Assert.True(to.inventory[1].equipped);
            Assert.AreEqual(hold, to.inventory[2].equipped);
            Assert.AreEqual("item.r-i005", to.inventory[2].definitionId);
            Assert.AreEqual("Trident", to.inventory[2].RulesName);
        }

        [Test]
        public void DroppingOneFromStackAndRejectedPickupsDoNotLoseOtherItems()
        {
            var draft = new SheetEditData();
            draft.inventory.Add(new SheetItem { name = "Dagger", quantity = 2, equipped = true, definitionId = "one" });
            Assert.True(WeaponTransfer.Drop(draft, "Dagger", out var weapon, out _));
            Assert.AreEqual(1, draft.inventory[0].quantity);
            Assert.True(draft.inventory[0].equipped);
            weapon.definitionId = "two";
            Assert.False(WeaponTransfer.Take(draft, weapon, true, out _));
            Assert.AreEqual(1, draft.inventory[0].quantity);
            for (int i = 1; i < SheetItem.MaxEntries; i++) draft.inventory.Add(new SheetItem { name = "Tool " + i });
            Assert.False(WeaponTransfer.Drop(draft, "Tool 1", out _, out _));
            Assert.False(WeaponTransfer.Take(draft, new SheetItem { name = "Rapier" }, true, out _));
            Assert.True(draft.inventory[0].equipped);
            Assert.AreEqual(SheetItem.MaxEntries, draft.inventory.Count);
        }

        [Test]
        public void SurfaceRangeUsesGridScaleAndRejectsInvalidDistances()
        {
            Assert.True(SurfaceRoll.InRange(Vector3.zero, Vector3.forward * 1.524f, 5, 1.524f));
            Assert.False(SurfaceRoll.InRange(Vector3.zero, Vector3.forward * 1.6f, 5, 1.524f));
            Assert.True(SurfaceRoll.InRange(Vector3.zero, Vector3.forward * 24f, 120, 1f));
            Assert.False(SurfaceRoll.InRange(Vector3.zero, Vector3.forward, 120, float.NaN));
        }

        [Test]
        public void PreviewUsesDamageDiceAndDoesNotMutateSheet()
        {
            var sheet = new DnD5eCharacterData { level = 9, strength = 16, currentHitPoints = 12 };
            var before = JsonUtility.ToJson(sheet);
            Assert.AreEqual("15 force", SurfaceRoll.Resolve(sheet, null, CombatProp.Missile, sides => sides));
            Assert.AreEqual("30 necrotic", SurfaceRoll.Resolve(sheet, null, CombatProp.NecroticWounds, sides => sides));
            Assert.AreEqual("24 radiant", SurfaceRoll.Resolve(sheet, null, CombatProp.GuidingBolt, sides => sides));
            StringAssert.StartsWith("11 ", SurfaceRoll.Resolve(sheet, LongswordAttackDefinition.Instance,
                CombatProp.None, sides => sides));
            Assert.AreEqual(before, JsonUtility.ToJson(sheet));
        }

        [Test]
        public void SwordGuardFollowsForearmWithoutChangingSwingAxis()
        {
            var pose = Quaternion.Euler(39, 5, -13);
            var arm = new Vector3(.16f, -.12f, .31f);
            var grip = CombatGesture.SwordGrip(pose, arm);
            var shaft = pose * Vector3.up;
            Assert.Less(Vector3.Angle(shaft, grip * Vector3.up), .05f);
            Assert.Less(Vector3.Angle(Vector3.ProjectOnPlane(arm, shaft), grip * Vector3.right), .05f);
            Assert.AreEqual(pose, CombatGesture.SwordGrip(pose, shaft));
        }

        [Test]
        public void SwordAndShieldAnimationFollowsEquippedGearOnIndependentPlayers()
        {
            var first = new DnD5eCharacterData();
            var second = new DnD5eCharacterData();
            first.inventory.Add(new SheetItem { name = "Longsword", equipped = true });
            second.inventory.Add(new SheetItem { name = "Rapier", equipped = true });
            var shield = new SheetItem { name = "Shield", equipped = true };
            first.inventory.Add(shield);
            Assert.AreEqual("MeleeShield", CombatGear.MeleeSet(CombatGear.VisibleGear(first)));
            Assert.AreEqual("Melee", CombatGear.MeleeSet(CombatGear.VisibleGear(second)));
            first.inventory.Remove(shield);
            second.inventory.Add(shield);
            Assert.AreEqual("Melee", CombatGear.MeleeSet(CombatGear.VisibleGear(first)));
            Assert.AreEqual("MeleeShield", CombatGear.MeleeSet(CombatGear.VisibleGear(second)));
            shield.equipped = false;
            Assert.AreEqual("Melee", CombatGear.MeleeSet(CombatGear.VisibleGear(second)));
            Assert.IsNull(CombatGear.MeleeSet(0));
        }

        [TestCase(" shortbow ", CombatProp.Bow)]
        [TestCase("Longbow", CombatProp.Bow)]
        [TestCase("Battleaxe", CombatProp.Axe)]
        [TestCase("Longsword", CombatProp.Sword)]
        [TestCase("Trident", CombatProp.Trident)]
        [TestCase("Unarmed Strike", CombatProp.None)]
        [TestCase("Shield of faith", CombatProp.None)]
        public void ManualRoll_PicksOnlyKnownProps(string name, CombatProp prop) =>
            Assert.AreEqual(prop, CombatGear.Weapon(name));

        [Test]
        public void Focus_OnlyUsesWornItems_WithoutChangingAttackRules()
        {
            var sheet = new DnD5eCharacterData();
            sheet.inventory.Add(new SheetItem { name="Wand" });
            sheet.inventory.Add(new SheetItem { name="Shield", equipped=true });
            Assert.AreEqual(CombatProp.None, CombatGear.Focus(sheet));
            Assert.IsTrue(CombatGear.Wears(sheet, CombatProp.Shield));
            sheet.inventory.Add(new SheetItem { name="Quarterstaff", equipped=true });
            Assert.AreEqual(CombatProp.Staff, CombatGear.Focus(sheet));
            sheet.inventory[0].equipped = true;
            Assert.AreEqual(CombatProp.Wand, CombatGear.Focus(sheet));
            sheet.inventory[0].quantity = 0;
            Assert.AreEqual(CombatProp.Staff, CombatGear.Focus(sheet));
            Assert.IsFalse(DnD5eWeaponCalculator.HasLongswordEquipped(sheet));
        }

        [TestCase("Longsword", CombatProp.Sword)]
        [TestCase("Handaxe", CombatProp.Axe)]
        [TestCase("Shortbow", CombatProp.Bow)]
        [TestCase("Warhammer", CombatProp.Hammer)]
        [TestCase("Trident", CombatProp.Trident)]
        [TestCase("Wand", CombatProp.Wand)]
        [TestCase("Quarterstaff", CombatProp.Staff)]
        public void GearIsPerCharacterAndOnlyIncludesEquippedStacks(string name, CombatProp expected)
        {
            var sheet = new DnD5eCharacterData();
            var item = new SheetItem { name = name, equipped = true };
            Assert.True(item.CanEquip);
            sheet.inventory.Add(item);
            sheet.inventory.Add(new SheetItem { name = "Shield", equipped = true });
            sheet.inventory.Add(new SheetItem { name = "Greatsword" });
            byte mask = CombatGear.VisibleGear(sheet);
            Assert.AreEqual(expected, CombatGear.Primary(mask));
            Assert.AreEqual(expected switch
            {
                CombatProp.Sword or CombatProp.Axe or CombatProp.Hammer => "MeleeShield",
                CombatProp.Trident => "TridentShield",
                _ => null
            }, CombatGear.MeleeSet(mask));
            Assert.True(CombatGear.Includes(mask, CombatProp.Shield));
            Assert.Zero(CombatGear.VisibleGear(new DnD5eCharacterData()));
            item.quantity = 0;
            Assert.AreEqual(CombatProp.None, CombatGear.Primary(CombatGear.VisibleGear(sheet)));
        }

        [Test]
        public void WeaponCanCoexistWithFocusAndShieldButNotSecondWeapon()
        {
            var draft = new SheetEditData();
            foreach (string name in new[] { "Shortbow", "Shield", "Wand" })
            {
                Assert.True(draft.TryChangeStack(name, 1, out _));
                Assert.True(draft.TryEquip(name, true, out _));
            }
            Assert.True(draft.TryChangeStack("Longsword", 1, out _));
            Assert.False(draft.TryEquip("Longsword", true, out _));
            Assert.False(draft.inventory[3].equipped);
            Assert.True(draft.TryEquip("Shortbow", false, out _));
            Assert.True(draft.TryEquip("Longsword", true, out _));
        }

        [Test]
        public void EquippedAttack_UsesTheEquippedWeaponAndFallsBackToUnarmed()
        {
            var sheet = new DnD5eCharacterData();
            Assert.AreEqual(UnarmedStrikeAttackDefinition.Instance.AttackId,
                EquippedWeaponAttackDefinition.ForSheet(sheet).AttackId);

            sheet.inventory.Add(new SheetItem { name = "Battleaxe", equipped = true });
            var axe = EquippedWeaponAttackDefinition.ForSheet(sheet);
            Assert.AreEqual("Battleaxe", axe.DisplayName);
            Assert.AreEqual("Battleaxe", axe.WeaponName);
            Assert.AreEqual(AttackRangeKind.Melee5Feet, axe.RangeKind);

            sheet.inventory[0].equipped = false;
            sheet.inventory.Add(new SheetItem { name = "Shortbow", equipped = true });
            Assert.AreEqual(RangedAttack.Shortbow.AttackId,
                EquippedWeaponAttackDefinition.ForSheet(sheet).AttackId);
            sheet.inventory[1].equipped = false;
            sheet.inventory.Add(new SheetItem { name = "Longbow", equipped = true });
            Assert.AreEqual(RangedAttack.Longbow.AttackId,
                EquippedWeaponAttackDefinition.ForSheet(sheet).AttackId);
        }

        [Test]
        public void EquippedLightCrossbowKeepsItsOwnRangedProfile()
        {
            var sheet = new DnD5eCharacterData();
            sheet.inventory.Add(new SheetItem { name = "Light Crossbow", equipped = true });
            var attack = EquippedWeaponAttackDefinition.ForSheet(sheet);

            Assert.AreEqual("weapon:light-crossbow", attack.AttackId);
            Assert.AreEqual("Light Crossbow", attack.WeaponName);
            Assert.AreEqual(AttackRangeKind.Ranged, attack.RangeKind);
            Assert.True(attack is RangedAttack ranged && ranged.InRange(Vector3.zero, Vector3.forward * (16 * 1.524f), 1.524f));
        }

        [Test]
        public void EquippedWarhammerIsAValidMeleeWeapon()
        {
            var sheet = new DnD5eCharacterData();
            var item = new SheetItem { name = "Warhammer", equipped = true };
            Assert.True(item.CanEquip);
            sheet.inventory.Add(item);
            var attack = EquippedWeaponAttackDefinition.ForSheet(sheet);

            Assert.AreEqual("weapon:warhammer", attack.AttackId);
            Assert.AreEqual("Warhammer", attack.WeaponName);
            Assert.AreEqual(AttackRangeKind.Melee5Feet, attack.RangeKind);
        }

        [Test]
        public void EquippedTridentIsAValidMeleeWeapon()
        {
            var sheet = new DnD5eCharacterData();
            var item = new SheetItem { name = "Trident", equipped = true };
            Assert.True(item.CanEquip);
            sheet.inventory.Add(item);
            var attack = EquippedWeaponAttackDefinition.ForSheet(sheet);

            Assert.AreEqual("weapon:trident", attack.AttackId);
            Assert.AreEqual("Trident", attack.WeaponName);
            Assert.AreEqual(AttackRangeKind.Melee5Feet, attack.RangeKind);
        }

        [Test]
        public void ArrowUsesWorldRangeAndClampedFlight()
        {
            var bow = GameCore.Combat.Definitions.RangedAttack.Shortbow;
            var end = Vector3.forward * (16 * 1.524f);
            Assert.True(bow.InRange(Vector3.zero,end,1.524f));
            Assert.False(bow.InRange(Vector3.zero,end+Vector3.up,1.524f));
            Assert.False(bow.InRange(Vector3.zero,end,0));
            Assert.AreEqual(Vector3.zero,ProjectileFlight.Position(Vector3.zero,end,-1));
            Assert.Greater(ProjectileFlight.Position(Vector3.zero,end,.5f).y,0);
            Assert.AreEqual(end,ProjectileFlight.Position(Vector3.zero,end,1.1f));
        }

        [Test]
        public void MovingTargetOnlyRedirectsConfirmedHits()
        {
            var landing = new Vector3(4,0,6);
            var moved = new Vector3(7,2,8);
            var aim = ProjectileFlight.AimPoint(true,landing,moved);
            Assert.AreEqual(moved + Vector3.up*1.18f, aim);
            Assert.AreEqual(landing,ProjectileFlight.AimPoint(false,landing,moved));
            Assert.AreEqual(Vector3.zero, ProjectileFlight.Position(Vector3.zero,aim,0));
            Assert.AreEqual(aim, ProjectileFlight.Position(Vector3.zero,aim,1));
        }

        [Test]
        public void ScorchCoolsBeforeFadingAway()
        {
            var shader = Resources.Load<Shader>("ScorchedGround");
            Assert.IsNotNull(shader);
            Assert.False(UnityEditor.ShaderUtil.ShaderHasError(shader));
            Assert.AreEqual(1, ProjectileResidue.Fade(2));
            Assert.AreEqual(.5f, ProjectileResidue.Fade(5), .001f);
            Assert.Zero(ProjectileResidue.Fade(8));
            Assert.Zero(ProjectileResidue.Fade(12));
        }

        [Test]
        public void Props_HaveRenderableGeometryAndShader()
        {
            Assert.IsNotNull(Resources.Load<Shader>("CombatFacet"));
            foreach (CombatProp prop in System.Enum.GetValues(typeof(CombatProp)))
            {
                if (prop == CombatProp.None) continue;
                var mesh = CombatPropMesh.Build(prop);
                try
                {
                    Assert.Greater(mesh.vertexCount, 0, prop.ToString());
                    Assert.AreEqual(mesh.vertexCount, mesh.colors.Length);
                    Assert.Greater(mesh.bounds.size.magnitude, .1f);
                }
                finally { Object.DestroyImmediate(mesh); }
            }
        }
    }
}
