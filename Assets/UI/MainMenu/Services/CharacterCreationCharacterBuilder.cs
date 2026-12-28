using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.PlayerData;
using GameCore.PlayerData.Rulesets;
using GameCore.PlayerData.Rulesets.Definitions;

namespace GameCore.UI.MainMenu.Services
{
    /// <summary>Validates creation inputs and builds an independent, persistable single-class sheet.</summary>
    public sealed class CharacterCreationCharacterBuilder
    {
        private readonly IRulesetContentQuery _content;
        private readonly IRulesetCalculator _calculator;

        public CharacterCreationCharacterBuilder(IRulesetContentQuery content, IRulesetCalculator calculator)
        {
            _content = content ?? throw new ArgumentNullException(nameof(content));
            _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
        }

        public bool TryBuild(string characterName, CharacterCreationState state,
            out DnD5eCharacterData character, out string error,
            IReadOnlyDictionary<string, string> classAbilityChoices = null)
        {
            character = null;
            error = null;
            if (string.IsNullOrWhiteSpace(characterName) || characterName.Trim().Length > 100 || characterName.Any(char.IsControl))
                return Fail("Enter a character name of 1–100 characters.", out error);
            if (!_content.TryGetClass(state.SelectedClassId ?? "", out ClassDefinition cls) || cls == null || cls.hitDie < 4 ||
                !_content.TryGetRace(state.SelectedRaceId ?? "", out RaceDefinition race) || race == null || race.isGroupOnly ||
                !_content.TryGetBackground(state.SelectedBackgroundId ?? "", out BackgroundDefinition background) || background == null)
                return Fail("Select a valid class, race, and background.", out error);
            if (state.CharacterLevel < 1 || state.CharacterLevel > 20 || state.ClassLevels == null ||
                state.ClassLevels.Count != 1 || !state.ClassLevels.TryGetValue(state.SelectedClassId, out int classLevel) ||
                classLevel != state.CharacterLevel)
                return Fail("Creation currently supports one class at a level from 1 to 20.", out error);
            if (state.AbilityScores == null || state.AbilityScores.Length != 6 || state.AbilityScores.Any(s => s < 1 || s > 20))
                return Fail("Assign all six ability scores from 1 to 20.", out error);
            if (state.SelectedScoreMethod != "Manual" && state.SelectedScoreMethod != "Roll" &&
                state.SelectedScoreMethod != "StandardArray" && state.SelectedScoreMethod != "PointBuy")
                return Fail("Choose an ability score method.", out error);
            if (state.SelectedScoreMethod == "PointBuy" && (state.AbilityScores.Any(s => s < 8 || s > 15) ||
                PointBuyCostTable.GetPointsRemaining(state.AbilityScores) < 0))
                return Fail("Point buy scores must stay within the 27-point budget.", out error);
            if (state.SelectedScoreMethod == "StandardArray" &&
                !state.AbilityScores.OrderBy(s => s).SequenceEqual(new[] { 8, 10, 12, 13, 14, 15 }))
                return Fail("Assign each standard array score once.", out error);

            int[] scores = (int[])state.AbilityScores.Clone();
            foreach (AbilityScoreBonusDefinition bonus in race.abilityScoreBonuses ?? new List<AbilityScoreBonusDefinition>())
                if (bonus != null && DnD5eAbilityCodes.TryIndexFromCode(bonus.ability, out int index)) scores[index] += bonus.bonus;
            foreach (AbilityScoreChoiceDefinition choice in race.abilityScoreChoices ?? new List<AbilityScoreChoiceDefinition>())
            {
                if (choice == null || string.IsNullOrEmpty(choice.id)) continue;
                if (state.SelectedRaceAbilityChoices == null || !state.SelectedRaceAbilityChoices.TryGetValue(choice.id, out string ability) ||
                    !DnD5eAbilityCodes.TryIndexFromCode(ability, out int index) ||
                    (choice.abilities != null && choice.abilities.Count > 0 && !choice.abilities.Contains(ability, StringComparer.OrdinalIgnoreCase)) ||
                    (choice.requiresUniqueAbility && state.SelectedRaceAbilityChoices.Any(pair =>
                        !Equal(pair.Key, choice.id) && Equal(pair.Value, ability))))
                    return Fail("Complete the race ability choices with valid, distinct abilities.", out error);
                scores[index] += choice.bonus;
            }
            foreach (string id in GetClassAbilityChoiceIds(cls, classLevel))
            {
                if (classAbilityChoices == null || !classAbilityChoices.TryGetValue(id, out string ability) ||
                    !DnD5eAbilityCodes.TryIndexFromCode(ability, out int index))
                    return Fail("Complete the class ability score improvements.", out error);
                if (scores[index] >= 20) return Fail("Class ability score improvements cannot raise an ability above 20.", out error);
                scores[index]++;
            }
            if (scores.Any(score => score < 1 || score > 20))
                return Fail("Final ability scores, including race bonuses, must be from 1 to 20.", out error);
            foreach (SelectableChoiceDefinition choice in race.selectableChoices ?? new List<SelectableChoiceDefinition>())
            {
                if (choice == null || string.IsNullOrEmpty(choice.id)) continue;
                if (choice.count != 1)
                    return Fail("Only one option per race choice is currently supported.", out error);
                if (state.SelectedRaceChoices == null ||
                    !state.SelectedRaceChoices.TryGetValue(choice.id, out string selected) || string.IsNullOrWhiteSpace(selected) ||
                    choice.options == null || choice.options.Count == 0 || !choice.options.Contains(selected, StringComparer.OrdinalIgnoreCase))
                    return Fail(string.IsNullOrWhiteSpace(choice.name) ? "Complete the race selections." :
                        $"Open Race and select {race.name}. {choice.name}.", out error);
            }
            foreach (SelectableChoiceDefinition choice in background.selectableChoices ?? new List<SelectableChoiceDefinition>())
            {
                if (choice == null || string.IsNullOrEmpty(choice.id)) continue;
                if (choice.count != 1 || state.SelectedBackgroundChoices == null ||
                    !state.SelectedBackgroundChoices.TryGetValue(choice.id, out string selected) || string.IsNullOrWhiteSpace(selected))
                    return Fail("Complete the background selections. Only one option per choice is currently supported.", out error);
                if (!Equal(choice.type, "skill") && !Equal(choice.type, "language") &&
                    !Equal(choice.type, "tool") && !Equal(choice.type, "weapon") && !Equal(choice.type, "armor"))
                    return Fail($"The background choice '{choice.name}' cannot be represented on this character sheet yet.", out error);
                if (Equal(choice.type, "skill") && !IsKnownSkill(selected))
                    return Fail($"'{selected}' is not a recognized skill for this ruleset.", out error);
            }
            if (!string.IsNullOrEmpty(race.size) && race.size.IndexOf(" or ", StringComparison.OrdinalIgnoreCase) >= 0 &&
                (state.SelectedRaceChoices == null || !state.SelectedRaceChoices.TryGetValue("choice.size", out string size) ||
                !race.size.Split(new[] { " or " }, StringSplitOptions.RemoveEmptyEntries).SelectMany(part => part.Split('/'))
                    .Any(s => string.Equals(s.Trim(), size, StringComparison.OrdinalIgnoreCase))))
                return Fail("Choose a size for this race.", out error);

            int con = _calculator.CalculateAbilityModifier(scores[2]);
            int hp = Math.Max(1, DnD5eDerivedStats.CalculateMaxHitPointsForLevel(cls, con, classLevel));
            var result = new DnD5eCharacterData
            {
                characterName = characterName.Trim(), level = classLevel,
                characterClass = cls.name, race = race.name, background = background.name,
                classId = cls.id, raceId = race.id, backgroundId = background.id,
                abilityScoreMethod = state.SelectedScoreMethod, baseAbilityScores = (int[])state.AbilityScores.Clone(),
                raceAbilityChoices = CopyChoices(state.SelectedRaceAbilityChoices),
                raceChoices = CopyChoices(state.SelectedRaceChoices), classAbilityChoices = CopyChoices(classAbilityChoices),
                backgroundChoices = CopyChoices(state.SelectedBackgroundChoices),
                strength = scores[0], dexterity = scores[1], constitution = scores[2],
                intelligence = scores[3], wisdom = scores[4], charisma = scores[5],
                maxHitPoints = hp, currentHitPoints = hp, walkingSpeed = race.speed,
                initiative = _calculator.CalculateAbilityModifier(scores[1]),
                hitDice = CharacterCreationRulesPreview.FormatHitDicePool(cls, classLevel),
                armorClass = CharacterCreationRulesPreview.ComputeUnarmoredArmorClassPreview(cls, scores, _calculator) ?? 10,
                proficientSavingThrows = Copy(cls.savingThrowProficiencies),
                proficientArmor = Copy(cls.armorProficiencies), proficientWeapons = Copy(cls.weaponProficiencies),
                proficientTools = Copy(background.toolProficiencies)
            };
            int? raceArmor = CharacterCreationRulesPreview.ComputeRaceArmorClassPreview(race, scores, _calculator);
            if (raceArmor.HasValue) result.armorClass = Math.Max(result.armorClass, raceArmor.Value);
            var skills = new List<DnD5eSkill>();
            foreach (string skill in background.skillProficiencies ?? new List<string>()) AddSkill(skills, skill);
            foreach (MechanicalEffectDefinition effect in race.mechanicalEffects ?? new List<MechanicalEffectDefinition>())
            {
                if (effect == null) continue;
                string value = !string.IsNullOrWhiteSpace(effect.value) ? effect.value : effect.name;
                if (Equal(effect.type, "language")) Add(result.languages, value ?? effect.target);
                if (Equal(effect.type, "proficiency")) AddProficiency(result, skills, effect.target, value);
                if (Equal(effect.type, "speed"))
                {
                    int speed = effect.amount;
                    if (Equal(effect.value, "equal to walking speed")) speed = result.walkingSpeed;
                    if (speed > 0)
                    {
                        if (Equal(effect.target, "fly")) result.flyingSpeed = speed;
                        if (Equal(effect.target, "swim")) result.swimmingSpeed = speed;
                        if (Equal(effect.target, "climb")) result.climbingSpeed = speed;
                    }
                }
            }
            foreach (SelectableChoiceDefinition choice in race.selectableChoices ?? new List<SelectableChoiceDefinition>())
            {
                if (choice == null || string.IsNullOrEmpty(choice.id)) continue;
                string selected = state.SelectedRaceChoices[choice.id];
                if (Equal(choice.type, "language")) Add(result.languages, selected);
                else AddProficiency(result, skills, choice.type, selected);
            }
            foreach (SelectableChoiceDefinition choice in background.selectableChoices ?? new List<SelectableChoiceDefinition>())
            {
                if (choice == null || string.IsNullOrEmpty(choice.id) || state.SelectedBackgroundChoices == null ||
                    !state.SelectedBackgroundChoices.TryGetValue(choice.id, out string selected)) continue;
                if (Equal(choice.type, "language")) Add(result.languages, selected);
                else AddProficiency(result, skills, choice.type, selected);
            }
            result.SetProficientSkills(skills);
            SeedStartingRecords(result, cls);
            character = result;
            return true;
        }

        // Give a newly-created sheet a small, visible starting loadout. These are
        // records the player can edit; they do not bypass the normal attack/spell
        // validation or grant effects on their own.
        private static void SeedStartingRecords(DnD5eCharacterData sheet, ClassDefinition cls)
        {
            bool martial = (cls.weaponProficiencies ?? new List<string>())
                .Any(p => p?.IndexOf("Martial", StringComparison.OrdinalIgnoreCase) >= 0);
            sheet.inventory.Add(new SheetItem { name = martial ? "Longsword" : "Quarterstaff", quantity = 1, equipped = true });
            if (string.Equals(cls.name, "Wizard", StringComparison.OrdinalIgnoreCase))
                sheet.spellbook.Add(new SheetSpell { name = "Fire Bolt", source = cls.name, level = 0, status = SpellRecordStatus.Known });
            if (string.Equals(cls.name, "Paladin", StringComparison.OrdinalIgnoreCase))
                sheet.spellbook.Add(new SheetSpell { name = "Cure Wounds", source = cls.name, level = 1, status = SpellRecordStatus.Prepared });
        }

        public static IEnumerable<string> GetClassAbilityChoiceIds(ClassDefinition cls, int level)
        {
            int ordinal = 0;
            foreach (ClassFeatureByLevelDefinition feature in (cls.featuresByLevel ?? new List<ClassFeatureByLevelDefinition>())
                .Where(f => f != null && f.level <= level && f.feature?.name != null &&
                    f.feature.name.IndexOf("Ability Score Improvement", StringComparison.OrdinalIgnoreCase) >= 0).OrderBy(f => f.level))
            {
                string prefix = $"{cls.id}.asi.{feature.level}.{++ordinal}";
                yield return prefix + ".first";
                yield return prefix + ".second";
            }
        }

        private void AddSkill(List<DnD5eSkill> skills, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            if (_content.TryGetSkill(value, out SkillDefinition definition)) value = definition.name;
            var parsed = DnD5eSkillExtensions.FromString(value);
            if (parsed.HasValue && !skills.Contains(parsed.Value)) skills.Add(parsed.Value);
        }

        private bool IsKnownSkill(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            if (_content.TryGetSkill(value, out SkillDefinition definition) && definition != null) return true;
            return DnD5eSkillExtensions.FromString(value).HasValue;
        }

        private void AddProficiency(DnD5eCharacterData result, List<DnD5eSkill> skills, string type, string value)
        {
            switch ((type ?? "").ToLowerInvariant())
            {
                case "skill": case "skills": AddSkill(skills, value); break;
                case "tool": case "tools": Add(result.proficientTools, value); break;
                case "weapon": case "weapons": Add(result.proficientWeapons, value); break;
                case "armor": Add(result.proficientArmor, value); break;
            }
        }

        private static List<CharacterCreationChoice> CopyChoices(IReadOnlyDictionary<string, string> source) =>
            source == null ? new List<CharacterCreationChoice>() : source.OrderBy(p => p.Key, StringComparer.Ordinal)
                .Select(p => new CharacterCreationChoice { id = p.Key, value = p.Value }).ToList();
        private static List<string> Copy(IEnumerable<string> source) => source == null ? new List<string>() :
            source.Where(s => !string.IsNullOrWhiteSpace(s)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        private static bool Equal(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        private static void Add(List<string> target, string value)
        {
            if (!string.IsNullOrWhiteSpace(value) && !target.Contains(value, StringComparer.OrdinalIgnoreCase)) target.Add(value);
        }
        private static bool Fail(string message, out string error) { error = message; return false; }
    }
}
