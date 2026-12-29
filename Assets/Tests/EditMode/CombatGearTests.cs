using GameCore.Combat.Feedback;
using GameCore.Combat.Definitions;
using GameCore.Combat;
using GameCore.PlayerData;
using NUnit.Framework;
using UnityEngine;

namespace GameCore.Tests.EditMode
{
    public sealed class CombatGearTests
    {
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
