using GameCore.PlayerData;
using GameCore.PlayerData.Rulesets;
using GameCore.PlayerData.Rulesets.Definitions;
using UnityEngine;
using UnityEngine.UIElements;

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
            SheetSkillsView.Bind(root, sheet);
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

                SheetAbilitiesView.Bind(root, buttonName, abilityName, score, modifier);
            }
        }

        private static void UpdateAttacks(VisualElement root, ICharacterDataAdapter adapter,
            IRulesetCalculator calculator, object rulesetData)
        {
            var guide = root.Q("action-guide");
            if (guide == null) return;
            foreach (var entry in CharacterSheetUIMapper.GetAttackMapping())
            {
                var row = guide.Q<Button>("info-" + entry.Key);
                var detail = guide.Q("detail-" + entry.Key);
                if (row == null || detail == null) continue;

                var name = entry.Value;
                if (entry.Key == "action-attack")
                {
                    string equipped = DnD5eWeaponCalculator.GetEquippedWeaponName(rulesetData as ICharacterSheet);
                    if (!string.IsNullOrWhiteSpace(equipped)) name = equipped;
                    var attack = GameCore.Combat.Definitions.EquippedWeaponAttackDefinition.ForSheet(rulesetData as ICharacterSheet);
                    row.Q<Label>("range").text = attack is GameCore.Combat.Definitions.RangedAttack ranged
                        ? $"{ranged.Feet} ft" : "5 ft";
                    row.Q<Label>("title").text = name;
                    row.tooltip = $"{name} details";
                }
                var weapon = adapter.GetWeaponData(name, rulesetData, calculator);
                var properties = calculator.GetWeaponProperties(name);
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
