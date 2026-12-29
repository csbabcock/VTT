using System.Linq;
using GameCore.Combat.Definitions;
using GameCore.Content;
using GameCore.PlayerData;
using NUnit.Framework;
using UnityEditor;

namespace GameCore.Tests.EditMode
{
    public sealed class PartyContentAuthoringTests
    {
        private const string Root = "Assets/Content/Authoring/";

        [Test]
        public void ApateonHasFiveCantripsAndRayOfEnfeeblementIsSecondLevel()
        {
            var sheet = AssetDatabase.LoadAssetAtPath<CharacterSheetAsset>(Root + "apateon.asset")
                .ToRuntime(ContentCatalogAsset.LoadParty());
            CollectionAssert.AreEquivalent(new[] { "Message", "Vicious Mockery", "Minor Illusion",
                "Eldritch Blast", "Mind Sliver" }, sheet.spellbook.Where(s => s.level == 0).Select(s => s.name));
            Assert.AreEqual(2, sheet.spellbook.Single(s => s.name == "Ray of Enfeeblement").level);
        }


        [Test]
        public void ImportedPartySheets_PreserveExactLevelNineCombatSnapshots()
        {
            var catalog = ContentCatalogAsset.LoadParty();
            Assert.IsNotNull(catalog);

            AssertSheet(catalog, "apateon", "Apateon", "Bard", 8, 16, 14, 8, 13, 18, 66, 15);
            AssertSheet(catalog, "gideon", "Gideon Alexandros", "Paladin", 16, 8, 16, 8, 8, 18, 85, 20);
            AssertSheet(catalog, "joan", "Joan Springheel", "Cleric/Wizard", 8, 14, 14, 17, 14, 8, 60, 18);
            AssertSheet(catalog, "rowan", "Rowan Tidewell", "Artificer", 15, 18, 16, 19, 12, 12, 75, 18);
            AssertSheet(catalog, "sergio", "Sergio", "Fighter", 20, 16, 16, 11, 15, 12, 85, 17);
        }

        [Test]
        public void ImportedPartySheets_ResolveStableRowsAndDeferredSourceRecords()
        {
            var catalog = ContentCatalogAsset.LoadParty();
            var apateon = AssetDatabase.LoadAssetAtPath<CharacterSheetAsset>(Root + "apateon.asset");

            Assert.IsTrue(apateon.items.Any(item => item.definitionId == "item.a-i012" && item.quantity == 0));
            Assert.IsTrue(catalog.TryGetItem("item.a-i004", out var deferredItem));
            Assert.AreEqual("Deferred", deferredItem.disposition);
            Assert.IsTrue(catalog.TryGetFeature("feature.a-f001", out var feature));
            Assert.AreEqual("A-F001", feature.sourceRowId);
            Assert.IsTrue(catalog.TryGetSpell("spell.j-s005", out var fireBolt));
            Assert.AreEqual("spell.fire-bolt", fireBolt.runtimeActionId);
            Assert.IsTrue(catalog.TryGetSpell("spell.j-s011", out var healingWord));
            Assert.AreEqual("spell.healing-word", healingWord.runtimeActionId);
            Assert.IsTrue(catalog.TryGetSpell("spell.j-s042", out var magicMissile));
            Assert.AreEqual("spell.magic-missile", magicMissile.runtimeActionId);
            Assert.AreEqual(120, magicMissile.rangeFeet);
            Assert.AreEqual(3, magicMissile.damageDice);
            Assert.AreEqual(4, magicMissile.damageDie);
            Assert.AreEqual("Force", magicMissile.damageType);
            Assert.IsTrue(catalog.TryGetSpell("spell.j-s009", out var guidingBolt));
            Assert.AreEqual("spell.guiding-bolt", guidingBolt.runtimeActionId);
            Assert.AreEqual(120, guidingBolt.rangeFeet);
            Assert.AreEqual(4, guidingBolt.damageDice);
            Assert.AreEqual(6, guidingBolt.damageDie);
            Assert.AreEqual("Radiant", guidingBolt.damageType);
            Assert.IsTrue(catalog.TryGetSpell("spell.j-s021", out var inflictWounds));
            Assert.AreEqual("spell.inflict-wounds", inflictWounds.runtimeActionId);
            Assert.AreEqual(5, inflictWounds.rangeFeet);
            Assert.AreEqual(3, inflictWounds.damageDice);
            Assert.AreEqual(10, inflictWounds.damageDie);
            Assert.AreEqual("Necrotic", inflictWounds.damageType);
            Assert.IsTrue(catalog.TryGetSpell("spell.j-s007", out var chillTouch));
            Assert.AreEqual("spell.chill-touch", chillTouch.runtimeActionId);
            Assert.AreEqual(120, chillTouch.rangeFeet);
            Assert.AreEqual(1, chillTouch.damageDice);
            Assert.AreEqual(8, chillTouch.damageDie);
            Assert.AreEqual("Necrotic", chillTouch.damageType);
            Assert.IsTrue(catalog.TryGetSpell("spell.r-s001", out var rayOfFrost));
            Assert.AreEqual("spell.ray-of-frost", rayOfFrost.runtimeActionId);
            Assert.AreEqual(60, rayOfFrost.rangeFeet);
            Assert.AreEqual(1, rayOfFrost.damageDice);
            Assert.AreEqual(8, rayOfFrost.damageDie);
            Assert.AreEqual("Cold", rayOfFrost.damageType);
            Assert.IsTrue(catalog.TryGetSpell("spell.j-s003", out var spareTheDying));
            Assert.AreEqual("spell.spare-the-dying", spareTheDying.runtimeActionId);
            Assert.AreEqual(5, spareTheDying.rangeFeet);
            Assert.IsFalse(spareTheDying.requiresAttackRoll);
            Assert.AreEqual("Stabilize", spareTheDying.damageType);
            Assert.IsTrue(catalog.items.Any(item => item.sourceRowId == "J-I013" &&
                item.runtimeActionId == "item.potion-of-healing" && item.category == "Consumable"));
            Assert.IsTrue(catalog.TryGetSpell("spell.g-s035", out var deferredCure));
            Assert.IsTrue(string.IsNullOrEmpty(deferredCure.runtimeActionId));
            Assert.IsTrue(catalog.spells.Where(spell => !string.IsNullOrWhiteSpace(spell.runtimeActionId))
                .All(spell => spell.disposition == "Automated" && !spell.sourceOnly));

            var runtime = apateon.ToRuntime(catalog);
            Assert.AreEqual(1, runtime.inventory.Count(item => item.name == "Rations"));
            Assert.IsTrue(runtime.authoredItemIds.Contains("item.a-i015"));
        }

        [Test]
        public void PartyCatalog_HasUniqueStableIdsForAllSourceRows()
        {
            var catalog = ContentCatalogAsset.LoadParty();
            var ids = catalog.spells.Select(x => x.id).Concat(catalog.weapons.Select(x => x.id))
                .Concat(catalog.items.Select(x => x.id)).Concat(catalog.features.Select(x => x.id)).ToList();
            Assert.AreEqual(ids.Count, ids.Distinct().Count());
            Assert.AreEqual(664, catalog.spells.Count(x => !string.IsNullOrWhiteSpace(x.sourceRowId)) +
                catalog.weapons.Count(x => !string.IsNullOrWhiteSpace(x.sourceRowId)) +
                catalog.items.Count(x => !string.IsNullOrWhiteSpace(x.sourceRowId)) +
                catalog.features.Count(x => !string.IsNullOrWhiteSpace(x.sourceRowId)));
        }

        [Test]
        public void AuthoredPartyActions_UseContentIdsWithoutClassDefaults()
        {
            var catalog = ContentCatalogAsset.LoadParty();
            var joan = AssetDatabase.LoadAssetAtPath<CharacterSheetAsset>(Root + "joan.asset").ToRuntime(catalog);
            var rowan = AssetDatabase.LoadAssetAtPath<CharacterSheetAsset>(Root + "rowan.asset").ToRuntime(catalog);

            Assert.IsTrue(joan.authoredSpellIds.Contains("spell.fire-bolt"));
            Assert.IsTrue(joan.authoredSpellIds.Contains("spell.cure-wounds"));
            Assert.IsTrue(joan.authoredSpellIds.Contains("spell.magic-missile"));
            Assert.IsTrue(joan.authoredSpellIds.Contains("spell.guiding-bolt"));
            Assert.IsTrue(RangedAttack.CanUseFireBolt(joan));
            Assert.IsTrue(joan.authoredSpellIds.Contains("spell.chill-touch"));
            Assert.IsTrue(RangedAttack.CanUseChillTouch(joan));
            Assert.AreEqual(2, RangedAttack.ChillTouchDice(joan.level));
            Assert.IsTrue(rowan.authoredSpellIds.Contains("spell.ray-of-frost"));
            Assert.IsTrue(RangedAttack.CanUseRayOfFrost(rowan));
            Assert.AreEqual(2, RangedAttack.RayOfFrostDice(rowan.level));
            var trident = rowan.inventory.Single(item => item.name == "Returning Trident");
            Assert.True(trident.equipped && trident.CanEquip);
            Assert.AreEqual("Trident", DnD5eWeaponCalculator.GetEquippedWeaponName(rowan));
            Assert.AreEqual("weapon:trident", EquippedWeaponAttackDefinition.ForSheet(rowan).AttackId);
            Assert.IsTrue(joan.authoredSpellIds.Contains("spell.spare-the-dying"));
            Assert.IsTrue(SpareTheDyingRules.HasSpareTheDying(joan));
            Assert.AreEqual(4, CureWoundsRules.FirstLevelSlots(joan));
            Assert.IsTrue(MagicMissileRules.HasMagicMissile(joan));
            Assert.AreEqual(4, MagicMissileRules.FirstLevelSlots(joan));
            Assert.IsTrue(GuidingBoltRules.HasGuidingBolt(joan));
            Assert.AreEqual(4, GuidingBoltRules.FirstLevelSlots(joan));
            Assert.IsTrue(joan.authoredSpellIds.Contains("spell.inflict-wounds"));
            Assert.IsTrue(InflictWoundsRules.HasInflictWounds(joan));
            Assert.AreEqual(4, InflictWoundsRules.FirstLevelSlots(joan));
            Assert.AreEqual("WIS", joan.cureWoundsAbility);
            Assert.IsTrue(joan.authoredFeatures.Count > 0);
            Assert.IsTrue(joan.authoredTraits.Count > 0);
        }

        [Test]
        public void AuthoredHealingWord_UsesThePartySpellIdAndSharedSlotPool()
        {
            var catalog = ContentCatalogAsset.LoadParty();
            var apateon = AssetDatabase.LoadAssetAtPath<CharacterSheetAsset>(Root + "apateon.asset").ToRuntime(catalog);

            Assert.IsTrue(apateon.authoredSpellIds.Contains("spell.healing-word"));
            Assert.IsTrue(HealingWordRules.HasHealingWord(apateon));
            Assert.AreEqual(4, HealingWordRules.FirstLevelSlots(apateon));
        }

        [Test]
        public void ImportedPartySheets_AppearThroughExistingCharacterPickerPath()
        {
            var file = CharacterFileService.GetCharacterFile("Party-joan.json");
            Assert.IsNotNull(file);
            Assert.AreEqual("Joan Springheel", file.CharacterData.characterName);
            Assert.IsTrue(file.CharacterData.authoredSpellIds.Contains("spell.fire-bolt"));
            Assert.IsTrue(file.CharacterData.authoredFeatures.Count > 0);
        }

        [TestCase("apateon")]
        [TestCase("gideon")]
        [TestCase("joan")]
        [TestCase("rowan")]
        [TestCase("sergio")]
        public void PublishedPartySheetSupportsEditingAndRetainsDefinitionIds(string key)
        {
            var catalog = ContentCatalogAsset.LoadParty();
            var sheet = AssetDatabase.LoadAssetAtPath<CharacterSheetAsset>(Root + key + ".asset");
            var data = PlayerDataJsonLoader.LoadFromFile(System.IO.Path.Combine(
                PlayerDataFilePaths.GetTemplateCharactersDirectory(), "Party-" + key + ".json"));
            var edit = SheetEditData.FromSheet(data);
            Assert.True(edit.Validate(out var error), error);
            Assert.AreEqual(SheetEditData.FromSheet(sheet.ToRuntime(catalog)).Serialize(), edit.Serialize());
            Assert.IsNotEmpty(edit.inventory);
            Assert.True(edit.inventory.All(i => catalog.TryGetItem(i.definitionId, out var item) && !item.sourceOnly));
            Assert.True(edit.spellbook.All(s => catalog.TryGetSpell(s.definitionId, out var spell) && !spell.sourceOnly));
            Assert.False(edit.inventory.Any(i => i.name.EndsWith(" (attuned)")));
            Assert.True(edit.inventory.Any(i => catalog.TryGetItem(i.definitionId, out var item) && item.disposition == "Tracked"));
        }

        private static void AssertSheet(ContentCatalogAsset catalog, string id, string name, string characterClass,
            int strength, int dexterity, int constitution, int intelligence, int wisdom, int charisma, int hp, int ac)
        {
            var asset = AssetDatabase.LoadAssetAtPath<CharacterSheetAsset>(Root + id + ".asset");
            Assert.IsNotNull(asset, id);
            var data = asset.ToRuntime(catalog);
            Assert.AreEqual(name, data.characterName);
            Assert.AreEqual(characterClass, data.characterClass);
            Assert.AreEqual(9, data.level);
            Assert.AreEqual(strength, data.strength);
            Assert.AreEqual(dexterity, data.dexterity);
            Assert.AreEqual(constitution, data.constitution);
            Assert.AreEqual(intelligence, data.intelligence);
            Assert.AreEqual(wisdom, data.wisdom);
            Assert.AreEqual(charisma, data.charisma);
            Assert.AreEqual(hp, data.maxHitPoints);
            Assert.AreEqual(hp, data.currentHitPoints);
            Assert.AreEqual(ac, data.armorClass);
            Assert.IsTrue(data.authoredItemIds.Count > 0);
            Assert.IsTrue(asset.features.Count + asset.traits.Count > 0);
        }
    }
}
