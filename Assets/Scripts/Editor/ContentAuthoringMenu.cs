#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using GameCore.Content;
using GameCore.PlayerData;
using UnityEditor;
using UnityEngine;

namespace GameCore.Editor
{
    /// <summary>Imports the authoritative party fixtures into stable, editable content assets.</summary>
    public static class ContentAuthoringMenu
    {
        private const string Root = "Assets/Content/Authoring";
        private const string CatalogPath = Root + "/Resources/PartyContentCatalog.asset";
        private static readonly Regex QuantityPattern = new(@"(?:qty|quantity)\s*(\d+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        [MenuItem("VTT/Content/Import Authoritative Party Fixtures")]
        public static void ImportAuthoritativePartyFixtures()
        {
            EnsureFolder(Root + "/Resources");
            var catalog = AssetDatabase.LoadAssetAtPath<ContentCatalogAsset>(CatalogPath);
            if (!catalog)
            {
                catalog = ScriptableObject.CreateInstance<ContentCatalogAsset>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }
            ClearCatalog(catalog);

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string fixtures = Path.Combine(projectRoot, "docs", "party-fixtures");
            var rows = new List<CoverageRow>();
            foreach (string path in Directory.GetFiles(fixtures, "*-coverage.md")) rows.AddRange(ReadRows(path));

            var weaponsByName = new Dictionary<string, WeaponContentDefinition>(StringComparer.OrdinalIgnoreCase);
            var definitionsByRow = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var row in rows)
            {
                string id = DefinitionId(row);
                if (row.Kind == ContentRowKind.Feature)
                {
                    var feature = Create<FeatureContentDefinition>(catalog);
                    feature.id = id; feature.displayName = DisplayName(row.Entry);
                    feature.description = row.Entry; feature.sourceRowId = row.Id;
                    feature.sourceReference = row.Source; feature.disposition = row.Disposition;
                    feature.trait = IsTrait(row);
                    catalog.features.Add(feature);
                }
                else if (row.Kind == ContentRowKind.Spell)
                {
                    var spell = Create<SpellContentDefinition>(catalog);
                    string name = DisplayName(row.Entry);
                    spell.id = id; spell.displayName = name; spell.description = row.Entry;
                    spell.sourceRowId = row.Id; spell.sourceReference = row.Source;
                    spell.disposition = row.Disposition; spell.sourceOnly = row.Disposition != "Automated";
                    spell.castingSource = SpellSource(row.Entry);
                    spell.level = InferSpellLevel(name);
                    if (row.Disposition == "Automated" && string.Equals(name, "Fire Bolt", StringComparison.OrdinalIgnoreCase))
                    {
                        spell.runtimeActionId = "spell.fire-bolt"; spell.damageType = "Fire";
                    }
                    else if (row.Disposition == "Automated" && string.Equals(name, "Chill Touch", StringComparison.OrdinalIgnoreCase))
                    {
                        spell.runtimeActionId = "spell.chill-touch"; spell.targeting = ContentTargetingMode.Enemy;
                        spell.rangeFeet = 120; spell.requiresAttackRoll = true;
                        spell.damageDice = 1; spell.damageDie = 8; spell.damageType = "Necrotic";
                    }
                    else if (row.Disposition == "Automated" && string.Equals(name, "Ray of Frost", StringComparison.OrdinalIgnoreCase))
                    {
                        spell.runtimeActionId = "spell.ray-of-frost"; spell.targeting = ContentTargetingMode.Enemy;
                        spell.rangeFeet = 60; spell.requiresAttackRoll = true;
                        spell.damageDice = 1; spell.damageDie = 8; spell.damageType = "Cold";
                    }
                    else if (row.Disposition == "Automated" && string.Equals(name, "Spare the Dying", StringComparison.OrdinalIgnoreCase))
                    {
                        spell.runtimeActionId = "spell.spare-the-dying"; spell.targeting = ContentTargetingMode.Ally;
                        spell.rangeFeet = 5; spell.requiresAttackRoll = false; spell.damageType = "Stabilize";
                    }
                    else if (row.Disposition == "Automated" && string.Equals(name, "Cure Wounds", StringComparison.OrdinalIgnoreCase))
                    {
                        spell.runtimeActionId = "spell.cure-wounds"; spell.targeting = ContentTargetingMode.Ally;
                        spell.requiresAttackRoll = false; spell.damageType = "Healing";
                    }
                    else if (row.Disposition == "Automated" && string.Equals(name, "Healing Word", StringComparison.OrdinalIgnoreCase))
                    {
                        spell.runtimeActionId = "spell.healing-word"; spell.targeting = ContentTargetingMode.Ally;
                        spell.requiresAttackRoll = false; spell.damageType = "Healing";
                    }
                    else if (row.Disposition == "Automated" && string.Equals(name, "Magic Missile", StringComparison.OrdinalIgnoreCase))
                    {
                        spell.runtimeActionId = "spell.magic-missile"; spell.targeting = ContentTargetingMode.Enemy;
                        spell.rangeFeet = 120; spell.requiresAttackRoll = false;
                        spell.damageDice = 3; spell.damageDie = 4; spell.damageType = "Force";
                    }
                    else if (row.Disposition == "Automated" && string.Equals(name, "Guiding Bolt", StringComparison.OrdinalIgnoreCase))
                    {
                        spell.runtimeActionId = "spell.guiding-bolt"; spell.targeting = ContentTargetingMode.Enemy;
                        spell.rangeFeet = 120; spell.requiresAttackRoll = true;
                        spell.damageDice = 4; spell.damageDie = 6; spell.damageType = "Radiant";
                    }
                    else if (row.Disposition == "Automated" && string.Equals(name, "Inflict Wounds", StringComparison.OrdinalIgnoreCase))
                    {
                        spell.runtimeActionId = "spell.inflict-wounds"; spell.targeting = ContentTargetingMode.Enemy;
                        spell.rangeFeet = 5; spell.requiresAttackRoll = true;
                        spell.damageDice = 3; spell.damageDie = 10; spell.damageType = "Necrotic";
                    }
                    catalog.spells.Add(spell);
                }
                else if (row.Kind == ContentRowKind.Weapon)
                {
                    var weapon = Create<WeaponContentDefinition>(catalog);
                    string name = DisplayName(row.Entry);
                    weapon.id = id; weapon.displayName = name; weapon.description = row.Entry;
                    weapon.sourceRowId = row.Id; weapon.sourceReference = row.Source;
                    weapon.disposition = row.Disposition; ConfigureWeapon(weapon, name);
                    weapon.runtimeActionId = "weapon." + Slug(weapon.rulesWeaponName);
                    catalog.weapons.Add(weapon);
                    if (IsRulesWeapon(weapon.rulesWeaponName)) weaponsByName[weapon.rulesWeaponName] = weapon;
                }
                else
                {
                    var item = Create<ItemContentDefinition>(catalog);
                    string name = DisplayName(row.Entry);
                    item.id = id; item.displayName = name; item.description = row.Entry;
                    item.sourceRowId = row.Id; item.sourceReference = row.Source;
                    item.disposition = row.Disposition; item.sourceOnly = IsReferenceOnly(row);
                    if (row.Disposition == "Automated" && string.Equals(name, PotionOfHealingRules.ItemName, StringComparison.OrdinalIgnoreCase))
                    {
                        item.runtimeActionId = "item.potion-of-healing";
                        item.category = "Consumable"; item.stackLimit = 99;
                    }
                    item.equippable = IsEquippableItem(name);
                    string rulesName = RulesWeaponName(name);
                    if (IsRulesWeapon(rulesName))
                    {
                        if (!weaponsByName.TryGetValue(rulesName, out var weapon))
                        {
                            weapon = Create<WeaponContentDefinition>(catalog);
                            weapon.id = "weapon.rules." + Slug(rulesName); weapon.displayName = rulesName;
                            weapon.rulesWeaponName = rulesName; weapon.runtimeActionId = "weapon." + Slug(rulesName);
                            weapon.damageType = DamageType(rulesName); weapon.ranged = IsRanged(rulesName);
                            weapon.rangeFeet = weapon.ranged ? 80 : 5;
                            ConfigureWeapon(weapon, rulesName); catalog.weapons.Add(weapon);
                            weaponsByName[rulesName] = weapon;
                        }
                        item.weapon = weapon;
                    }
                    catalog.items.Add(item);
                }
                definitionsByRow[row.Id] = id;
            }
            EditorUtility.SetDirty(catalog);

            foreach (string path in Directory.GetFiles(Path.Combine(projectRoot, "docs", "party-fixtures"), "*.json"))
            {
                var fixture = JsonUtility.FromJson<PartyFixture>(File.ReadAllText(path));
                if (fixture == null || string.IsNullOrWhiteSpace(fixture.displayName)) continue;
                string key = fixture.characterId;
                var sheet = LoadOrCreateSheet(key);
                ApplyFixture(sheet, fixture);
                string prefix = key.Substring(0, 1).ToUpperInvariant() + "-";
                foreach (var row in rows.Where(r => r.Id.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
                {
                    var entry = new CharacterContentEntry { definitionId = DefinitionId(row), quantity = Quantity(row.Entry) };
                    if (row.Kind == ContentRowKind.Item)
                    {
                        entry.equipped = fixture.releaseTarget?.startingLoadout != null &&
                            (string.Equals(row.Id, fixture.releaseTarget.startingLoadout.heldWeapon, StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(row.Id, fixture.releaseTarget.startingLoadout.shield, StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(row.Id, fixture.releaseTarget.startingLoadout.armor, StringComparison.OrdinalIgnoreCase));
                        sheet.items.Add(entry);
                    }
                    else if (row.Kind == ContentRowKind.Weapon) sheet.weapons.Add(entry);
                    else if (row.Kind == ContentRowKind.Spell)
                    {
                        entry.prepared = IsPreparedSpell(row.Entry);
                        sheet.spells.Add(entry);
                    }
                    else if (IsTrait(row)) sheet.traits.Add(entry);
                    else sheet.features.Add(entry);
                }
                EditorUtility.SetDirty(sheet);
                WriteIfChanged(Path.Combine(projectRoot, "Assets", "StreamingAssets", "Characters", "Party-" + key + ".json"),
                    sheet.ToJson(catalog));
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"Imported {rows.Count} party source rows into {CatalogPath} and five authored character sheets.");
        }

        private static bool IsReferenceOnly(CoverageRow row) =>
            row.Disposition is not ("Automated" or "Tracked") || Quantity(row.Entry) == 0 ||
            row.Acceptance.IndexOf("Duplicate of", StringComparison.OrdinalIgnoreCase) >= 0 ||
            DisplayName(row.Entry).EndsWith(" (attuned)", StringComparison.OrdinalIgnoreCase) ||
            row.Id is "S-I007" or "S-I028";

        [MenuItem("VTT/Content/Publish Party Sheets")]
        public static void PublishPartySheets()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ContentCatalogAsset>(CatalogPath);
            string project = Directory.GetParent(Application.dataPath).FullName;
            var rows = Directory.GetFiles(Path.Combine(project, "docs", "party-fixtures"), "*-coverage.md")
                .SelectMany(ReadRows).Where(r => r.Kind == ContentRowKind.Item).ToDictionary(r => r.Id);
            foreach (var item in catalog.items)
            {
                if (!rows.TryGetValue(item.sourceRowId, out var row)) continue;
                bool referenceOnly = IsReferenceOnly(row);
                if (item.sourceOnly == referenceOnly) continue;
                item.sourceOnly = referenceOnly;
                EditorUtility.SetDirty(item);
            }
            AssetDatabase.SaveAssets();
            foreach (string path in Directory.GetFiles(Root, "*.asset"))
            {
                var sheet = AssetDatabase.LoadAssetAtPath<CharacterSheetAsset>(path);
                if (!sheet) continue;
                WriteIfChanged(Path.Combine(PlayerDataFilePaths.GetTemplateCharactersDirectory(),
                    "Party-" + Path.GetFileNameWithoutExtension(path) + ".json"), sheet.ToJson(catalog));
            }
            AssetDatabase.Refresh();
        }

        // Kept as a compatibility entry point for the original menu command.
        [MenuItem("VTT/Content/Create Catalog And Character Assets From Streaming Characters")]
        public static void ImportStreamingCharacters() => ImportAuthoritativePartyFixtures();

        private static CharacterSheetAsset LoadOrCreateSheet(string key)
        {
            string path = $"{Root}/{key}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<CharacterSheetAsset>(path);
            if (!asset)
            {
                asset = ScriptableObject.CreateInstance<CharacterSheetAsset>();
                AssetDatabase.CreateAsset(asset, path);
            }
            asset.items.Clear(); asset.weapons.Clear(); asset.spells.Clear(); asset.features.Clear(); asset.traits.Clear();
            return asset;
        }

        private static void ApplyFixture(CharacterSheetAsset sheet, PartyFixture fixture)
        {
            var source = fixture.sourceSnapshot; var release = fixture.releaseTarget;
            var abilities = release?.abilities != null && release.abilities.Any() ? release.abilities : source.abilities;
            sheet.characterName = fixture.displayName;
            sheet.characterClass = ClassDisplay(source.classLevels);
            sheet.subclass = !string.IsNullOrWhiteSpace(source.subclass) ? source.subclass :
                source.subclasses?.Cleric != null ? source.subclasses.Cleric + " / " + source.subclasses.Wizard : "";
            sheet.race = source.species; sheet.background = source.background; sheet.level = source.level;
            sheet.strength = abilities.STR; sheet.dexterity = abilities.DEX; sheet.constitution = abilities.CON;
            sheet.intelligence = abilities.INT; sheet.wisdom = abilities.WIS; sheet.charisma = abilities.CHA;
            sheet.maxHitPoints = source.maxHitPoints; sheet.currentHitPoints = source.maxHitPoints;
            sheet.armorClass = source.armorClass; sheet.initiative = source.initiative;
            sheet.walkingSpeed = source.walkingSpeed; sheet.swimmingSpeed = source.swimmingSpeed;
            sheet.hitDice = source.hitDice; sheet.firstLevelSpellSlots = source.classLevels?.Paladin > 0 ||
                source.classLevels?.Bard > 0 || source.classLevels?.Cleric > 0 || source.classLevels?.Wizard > 0 || source.classLevels?.Artificer > 0 ? 4 : 0;
            sheet.cureWoundsAbility = source.classLevels?.Cleric > 0 || source.classLevels?.Artificer > 0 ?
                (source.classLevels.Cleric > 0 ? "WIS" : "INT") : "CHA";
            sheet.savingThrows = Copy(source.proficiencies?.savingThrows);
            sheet.skills = Copy(source.proficiencies?.skills); sheet.expertise = Copy(source.proficiencies?.expertise);
            sheet.armor = Copy(source.proficiencies?.armor); sheet.weaponProficiencies = Copy(source.proficiencies?.weapons);
            sheet.tools = Copy(source.proficiencies?.tools); sheet.languages = Copy(release?.languages ?? source.proficiencies?.languages);
        }

        private static T Create<T>(ContentCatalogAsset catalog) where T : ScriptableObject
        {
            var value = ScriptableObject.CreateInstance<T>();
            AssetDatabase.AddObjectToAsset(value, catalog);
            return value;
        }

        private static void ClearCatalog(ContentCatalogAsset catalog)
        {
            foreach (var child in AssetDatabase.LoadAllAssetsAtPath(CatalogPath).Where(value => value != catalog).ToArray())
            {
                AssetDatabase.RemoveObjectFromAsset(child);
                UnityEngine.Object.DestroyImmediate(child, true);
            }
            catalog.spells.Clear(); catalog.weapons.Clear(); catalog.items.Clear(); catalog.features.Clear(); catalog.presentations.Clear();
        }

        private static IEnumerable<CoverageRow> ReadRows(string path)
        {
            foreach (string line in File.ReadAllLines(path))
            {
                if (!line.TrimStart().StartsWith("|", StringComparison.Ordinal)) continue;
                string[] cells = line.Trim().Trim('|').Split('|');
                if (cells.Length < 4 || !Regex.IsMatch(cells[0].Trim(), "^[A-Z]-[FAIS][0-9]+$")) continue;
                var id = cells[0].Trim();
                yield return new CoverageRow
                {
                    Id = id, Entry = cells[1].Trim(), Source = cells[2].Trim(), Disposition = cells[3].Trim(),
                    Acceptance = cells.Length > 5 ? cells[5].Trim() : "",
                    Kind = id[2] switch { 'F' => ContentRowKind.Feature, 'A' => ContentRowKind.Weapon, 'I' => ContentRowKind.Item, _ => ContentRowKind.Spell }
                };
            }
        }

        private static string DefinitionId(CoverageRow row) => row.Kind switch
        {
            ContentRowKind.Feature => "feature." + row.Id.ToLowerInvariant(),
            ContentRowKind.Weapon => "weapon." + row.Id.ToLowerInvariant(),
            ContentRowKind.Item => "item." + row.Id.ToLowerInvariant(),
            _ => "spell." + row.Id.ToLowerInvariant()
        };

        private static string DisplayName(string entry)
        {
            string name = entry.Split(';')[0].Trim();
            int marker = name.IndexOf(" •", StringComparison.Ordinal);
            return marker >= 0 ? name.Substring(0, marker).Trim() : name;
        }

        private static string SpellSource(string entry)
        {
            string[] cells = entry.Split(';').Select(x => x.Trim()).ToArray();
            if (cells.Length < 2) return "";
            return cells.Length == 3 && (cells[1] == "O" || cells[1] == "P") ? cells[2] : cells[1];
        }

        private static bool IsPreparedSpell(string entry) => entry.Contains("; P") ||
            string.Equals(DisplayName(entry), "Fire Bolt", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(DisplayName(entry), "Cure Wounds", StringComparison.OrdinalIgnoreCase);

        private static int Quantity(string entry)
        {
            var match = QuantityPattern.Match(entry);
            return match.Success && int.TryParse(match.Groups[1].Value, out int value) ? value : 1;
        }

        private static bool IsTrait(CoverageRow row)
        {
            string value = (row.Entry + " " + row.Source).ToLowerInvariant();
            return value.Contains("half-elf") || value.Contains("variant human") || value.Contains("harengon") ||
                value.Contains("firbolg") || value.Contains("orc") || value.Contains("creature type") ||
                value.Contains("powerful build") || value.Contains("darkvision") || value.Contains("fey ancestry") ||
                value.Contains("speech of beast") || value.Contains("relentless endurance") || value.Contains("adrenaline rush");
        }

        private static void ConfigureWeapon(WeaponContentDefinition weapon, string name)
        {
            string rules = RulesWeaponName(name); weapon.rulesWeaponName = rules;
            weapon.ranged = IsRanged(rules); weapon.rangeFeet = weapon.ranged ? 80 : 5;
            weapon.damageType = DamageType(rules); weapon.damageDice = 1; weapon.damageDie = rules == "Greatsword" ? 6 : 8;
            if (rules == "Greatsword") weapon.damageDice = 2;
        }

        private static string RulesWeaponName(string name) => DnD5eWeaponCalculator.RulesWeaponName(name);

        private static bool IsRulesWeapon(string name) => DnD5eWeaponCalculator.GetWeaponProperties(name).HasValue;
        private static bool IsRanged(string name) => name is "Shortbow" or "Longbow" or "Light Crossbow" or "Hand Crossbow" or "Heavy Crossbow";
        private static string DamageType(string name) => name is "Greatsword" or "Longsword" or "Handaxe" or "Greataxe" or "Battleaxe" ? "Slashing" : "Piercing";
        private static bool IsEquippableItem(string name) => IsRulesWeapon(RulesWeaponName(name)) || name.Contains("Shield", StringComparison.OrdinalIgnoreCase);
        private static string Slug(string value) => Regex.Replace(value.ToLowerInvariant().Replace("'", ""), "[^a-z0-9]+", "-").Trim('-');
        private static List<string> Copy(string[] values) => values == null ? new List<string>() : values.ToList();

        private static void WriteIfChanged(string path, string content)
        {
            if (File.Exists(path) && string.Equals(File.ReadAllText(path), content, StringComparison.Ordinal)) return;
            File.WriteAllText(path, content);
        }

        private static string ClassDisplay(ClassLevels levels)
        {
            if (levels == null) return "";
            var values = new[] { ("Bard", levels.Bard), ("Paladin", levels.Paladin), ("Cleric", levels.Cleric),
                ("Wizard", levels.Wizard), ("Artificer", levels.Artificer), ("Fighter", levels.Fighter) };
            return string.Join("/", values.Where(v => v.Item2 > 0).Select(v => v.Item1));
        }

        private static int InferSpellLevel(string name)
        {
            string value = name.Replace(" [R]", "");
            if (value == "Ray of Enfeeblement") return 2;
            if (new[] { "Message", "Vicious Mockery", "Minor Illusion", "Eldritch Blast", "Mind Sliver", "Guidance", "Word of Radiance", "Spare the Dying", "Shape Water", "Fire Bolt", "Chill Touch", "Mage Hand", "Ray of Frost", "True Strike", "Light", "Mending" }.Contains(value)) return 0;
            if (new[] { "Healing Word", "Command", "Cure Wounds", "Fog Cloud", "Protection from Evil and Good", "Hex", "Dissonant Whispers", "Silvery Barbs", "Thunderous Smite", "Divine Favor", "Shield of Faith", "Searing Smite", "Wrathful Smite", "Sanctuary", "Sleep", "Bless", "Detect Evil and Good", "Detect Magic", "Detect Poison and Disease", "Heroism", "Purify Food and Drink", "Compelled Duel", "Ceremony", "Magic Missile", "Shield", "Gift of Alacrity", "Find Familiar", "Guiding Bolt", "Bane", "Inflict Wounds", "Create or Destroy Water", "Feather Fall", "Absorb Elements", "Catapult", "Snare", "False Life", "Grease", "Jump", "Longstrider", "Disguise Self", "Identify", "Expeditious Retreat", "Alarm", "Faerie Fire", "Tasha's Caustic Brew" }.Contains(value)) return 1;
            if (new[] { "Suggestion", "Hold Person", "Mirror Image", "Barkskin", "Invisibility", "Levitate", "Blur", "Web", "Misty Step", "Dragon's Breath", "Lesser Restoration", "Aid", "Enhance Ability", "Silence", "Spiritual Weapon", "Warding Bond", "See Invisibility", "Moonbeam", "Prayer of Healing", "Calm Emotions", "Continual Flame", "Locate Object", "Protection from Poison", "Blindness/Deafness", "Gentle Repose", "Zone of Truth", "Magic Weapon", "Enlarge/Reduce", "Rope Trick", "Vortex Warp", "Kinetic Jaunt", "Air Bubble", "Pyrotechnics", "Skywrite", "Mind Spike", "Arcane Vigor", "Tortoise Shell", "Quick Clothier" }.Contains(value)) return 2;
            if (new[] { "Slow", "Hypnotic Pattern", "Fly", "Lightning Bolt", "Fireball", "Polymorph", "Counterspell", "Dispel Magic", "Remove Curse", "Revivify", "Magic Circle", "Daylight", "Create Food and Water", "Water Breathing", "Blink", "Tiny Servant", "Flame Arrows", "Catnap", "Intellect Fortress", "Ashardalon's Stride", "Protection from Energy", "Glyph of Warding", "Haste", "Elemental Weapon", "Call Lightning", "Clairvoyance", "Water Walk", "Searing Orb", "Borrowed Knowledge", "Spirit Shroud", "Aura of Vitality", "Shining Smite" }.Contains(value)) return 3;
            if (new[] { "Greater Invisibility", "Hold Monster", "Aura of Vitality", "Crusader's Mantle", "Freedom of Movement", "Stoneskin", "Arcane Eye", "Fabricate", "Leomund's Tiny Hut", "Wall of Fire", "Dimension Door", "Polymorph" }.Contains(value)) return 4;
            return 0;
        }

        private static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/'); string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        private enum ContentRowKind { Feature, Weapon, Item, Spell }
        private sealed class CoverageRow { public string Id, Entry, Source, Disposition, Acceptance; public ContentRowKind Kind; }
        [Serializable] private sealed class PartyFixture { public string characterId, displayName; public SourceSnapshot sourceSnapshot; public ReleaseTarget releaseTarget; }
        [Serializable] private sealed class SourceSnapshot
        {
            public int level, initiative, armorClass, maxHitPoints, walkingSpeed, swimmingSpeed; public string subclass, species, background, hitDice;
            public ClassLevels classLevels; public Subclasses subclasses; public Abilities abilities; public Proficiencies proficiencies;
        }
        [Serializable] private sealed class ReleaseTarget { public Abilities abilities; public string[] languages; public StartingLoadout startingLoadout; }
        [Serializable] private sealed class StartingLoadout { public string armor, shield, heldWeapon; }
        [Serializable] private sealed class ClassLevels { public int Bard, Paladin, Cleric, Wizard, Artificer, Fighter; }
        [Serializable] private sealed class Subclasses { public string Cleric, Wizard; }
        [Serializable] private sealed class Abilities { public int STR, DEX, CON, INT, WIS, CHA; public bool Any() => STR != 0 || DEX != 0 || CON != 0 || INT != 0 || WIS != 0 || CHA != 0; }
        [Serializable] private sealed class Proficiencies { public string[] savingThrows, skills, expertise, armor, weapons, tools, languages; }
    }
}
#endif
