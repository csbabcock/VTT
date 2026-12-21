using GameCore.PlayerData;
using GameCore.PlayerData.Rulesets;
using GameCore.PlayerData.Rulesets.Definitions;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using System.Linq;

namespace GameCore.UI.InGame
{
    /// <summary>
    /// Character sheet UI updater using ruleset-agnostic architecture.
    /// Follows SOLID principles:
    /// - Single Responsibility: Only handles UI updates
    /// - Open/Closed: Can extend with new rulesets without modification
    /// - Dependency Inversion: Depends on abstractions (ICharacterSheet, IRulesetCalculator, ICharacterDataAdapter)
    /// </summary>
    public static class CharacterSheetUIUpdater
    {
        /// <summary>
        /// Updates all character sheet UI elements from a character sheet.
        /// Uses ruleset calculator and adapter for ruleset-agnostic updates.
        /// </summary>
        public static void UpdateCharacterSheet(VisualElement root, ICharacterSheet sheet, string rulesetId = null)
        {
            if (root == null)
            {
                Debug.LogWarning("CharacterSheetUIUpdater: Root element is null!");
                return;
            }

            if (sheet == null)
            {
                Debug.LogWarning("CharacterSheetUIUpdater: Character sheet is null!");
                return;
            }

            rulesetId = string.IsNullOrEmpty(rulesetId) ? sheet.RulesetId : rulesetId;

            // Get ruleset calculator and adapter for this sheet's ruleset.
            var calculator = RulesetCalculatorFactory.GetCalculator(rulesetId) ?? RulesetCalculatorFactory.GetDefaultCalculator();
            var adapter = RulesetAdapterFactory.GetAdapter(rulesetId) ?? RulesetAdapterFactory.GetDefaultAdapter();

            // The sheet IS the ruleset domain object the adapter consumes.
            object rulesetData = sheet;

            CharacterSheetHeaderView.BindIdentity(root, sheet.CharacterName);
            if (rulesetId == "DnD5e" && sheet is DnD5eCharacterData dnd)
            {
                string role = string.IsNullOrWhiteSpace(dnd.characterClass) ? "Adventurer" : dnd.characterClass;
                string details = $"Level {Mathf.Max(1, dnd.level)} {role}";
                if (!string.IsNullOrWhiteSpace(dnd.race) && dnd.race != "Unknown") details += $" · {dnd.RaceDisplayName}";
                CharacterSheetHeaderView.BindStats(root, details, dnd.armorClass, dnd.dexterityModifier,
                    dnd.walkingSpeed > 0 ? dnd.walkingSpeed : 30);
                CharacterSheetHeaderView.BindArmor(root, dnd);
                CharacterSheetHeaderView.BindHealth(root, dnd.currentHitPoints,
                    CharacterHitPoints.GetDisplayMaxHp(dnd), dnd.temporaryHitPoints);
            }
            var reference = root.Q<Label>("breath-reference");
            if (reference != null)
            {
                string detail = null;
                if (rulesetId == "DnD5e" && sheet is DnD5eCharacterData dragonborn &&
                    !string.IsNullOrEmpty(dragonborn.DraconicAncestry) &&
                    RulesetContentQueryProvider.GetOrCreate(rulesetId).TryGetRace(dragonborn.raceId, out var race))
                {
                    detail = race.selectableChoices?.Find(c => c.id == DnD5eCharacterData.DraconicAncestryChoiceId)
                        ?.DetailFor(dragonborn.DraconicAncestry);
                }
                reference.text = detail ?? string.Empty;
                reference.style.display = string.IsNullOrEmpty(detail) ? DisplayStyle.None : DisplayStyle.Flex;
            }
            SheetSpellbookView.Bind(root, sheet as DnD5eCharacterData);
            SheetInventoryView.Bind(root, (sheet as DnD5eCharacterData)?.inventory);
            UpdateAbilityScores(root, adapter, calculator, rulesetData);
            UpdateSkills(root, adapter, calculator, rulesetData);
            UpdateAttacks(root, adapter, calculator, rulesetData);
        }

        /// <summary>
        /// Updates all ability score buttons using the ruleset adapter.
        /// </summary>
        private static void UpdateAbilityScores(VisualElement root, ICharacterDataAdapter adapter,
            IRulesetCalculator calculator, object rulesetData)
        {
            var mapping = CharacterSheetUIMapper.GetAbilityScoreMapping();
            var abilityScores = adapter.GetAbilityScores(rulesetData);
            var abilityModifiers = adapter.GetAbilityModifiers(rulesetData, calculator);

            foreach (var kvp in mapping)
            {
                string buttonName = kvp.Key;
                string abilityName = kvp.Value;

                int score = abilityScores.TryGetValue(abilityName, out var s) ? s : 10;
                int modifier = abilityModifiers.TryGetValue(abilityName, out var m) ? m : 0;

                UpdateAbilityScore(root, buttonName, abilityName, score, modifier);
            }
        }

        /// <summary>
        /// Updates a single ability score button.
        /// </summary>
        private static void UpdateAbilityScore(VisualElement root, string buttonName, string abilityName, int score, int modifier)
        {
            var buttons = root.Query<Button>(name: buttonName).ToList();
            foreach (var button in buttons)
            {
                string modifierText = modifier >= 0 ? $"+{modifier}" : modifier.ToString();
                button.text = $"{abilityName}  {score}\n<b><size=21>{modifierText}</size></b>";
                button.tooltip = $"Roll a {abilityName} check ({modifierText}).";
            }
        }

        /// <summary>
        /// Updates all skill buttons using the ruleset adapter.
        /// </summary>
        private static void UpdateSkills(VisualElement root, ICharacterDataAdapter adapter,
            IRulesetCalculator calculator, object rulesetData)
        {
            var skillMapping = CharacterSheetUIMapper.GetSkillMapping();
            var proficientSkills = new HashSet<string>(adapter.GetProficientSkills(rulesetData));
            var skillModifiers = adapter.GetSkillModifiers(rulesetData, calculator);

            foreach (var kvp in skillMapping)
            {
                string buttonName = kvp.Key;
                string skillName = kvp.Value;

                var buttons = root.Query<Button>(name: buttonName).ToList();

                foreach (var button in buttons)
                {
                    bool isProficient = proficientSkills.Contains(skillName);
                    int modifier = skillModifiers.TryGetValue(skillName, out var m) ? m : 0;

                    UpdateSkill(button, skillName, modifier, isProficient);
                }
            }
        }

        /// <summary>
        /// Updates a single skill button.
        /// </summary>
        private static bool UpdateSkill(Button button, string skillName, int modifier, bool isProficient)
        {
            if (button == null)
                return false;

            // Update modifier label
            var modifierLabel = button.Q<Label>(className: CharacterSheetUIMapper.GetSkillModifierClassName());
            if (modifierLabel == null)
            {
                modifierLabel = button.Q<Label>(CharacterSheetUIMapper.GetSkillModifierClassName());
            }

            if (modifierLabel != null)
            {
                string modifierText = modifier >= 0 ? $"+{modifier}" : modifier.ToString();
                modifierLabel.text = modifierText;
            }

            // Update proficiency indicator
            var icon = button.Q<VisualElement>(className: CharacterSheetUIMapper.GetSkillIconClassName());
            var spacer = button.Q<VisualElement>(className: CharacterSheetUIMapper.GetSkillIconSpacerClassName());

            if (isProficient)
            {
                button.AddToClassList(CharacterSheetUIMapper.GetProficientClassName());
                if (icon != null) icon.style.display = DisplayStyle.Flex;
                if (spacer != null) spacer.style.display = DisplayStyle.None;
            }
            else
            {
                button.RemoveFromClassList(CharacterSheetUIMapper.GetProficientClassName());
                if (icon != null) icon.style.display = DisplayStyle.None;
                if (spacer != null) spacer.style.display = DisplayStyle.Flex;
            }

            return true;
        }

        private static void UpdateAttacks(VisualElement root, ICharacterDataAdapter adapter,
            IRulesetCalculator calculator, object rulesetData)
        {
            var guide = root.Q("action-guide");
            if (guide == null) return;
            foreach (var entry in CharacterSheetUIMapper.GetAttackMapping())
            {
                var row = guide.Q<Button>(entry.Key);
                var detail = guide.Q("detail-" + entry.Key);
                if (row == null || detail == null) continue;

                var weapon = adapter.GetWeaponData(entry.Value, rulesetData, calculator);
                var properties = calculator.GetWeaponProperties(entry.Value);
                if (!properties.HasValue || weapon == null) continue;
                var props = properties.Value;
                string ability = weapon.AbilityName;
                int modifier = weapon.DamageModifier;
                int proficiency = weapon.ProficiencyBonus;
                string training = proficiency == 0 ? "" : $"   {proficiency:+0;-0} proficiency";
                string basis = weapon.DamageDice == 0 ? props.FlatBaseDamage.ToString()
                    : $"{weapon.DamageDice}d{weapon.DamageDieType}";
                string damage = weapon.DamageDice == 0
                    ? Mathf.Max(0, props.FlatBaseDamage + modifier).ToString()
                    : basis + (modifier == 0 ? "" : modifier.ToString("+0;-0"));
                row.Q<Label>("hit").text = weapon.AttackBonus.ToString("+0;-0;+0");
                row.Q<Label>("damage").text = damage;
                detail.Q<Label>("hit-source").text = $"1d20   {weapon.AbilityModifier:+0;-0;+0} {ability}{training}";
                detail.Q<Label>("damage-source").text =
                    $"{basis}   {modifier:+0;-0;+0} {ability}   ·   {props.DamageType}";
            }
        }
    }
}
