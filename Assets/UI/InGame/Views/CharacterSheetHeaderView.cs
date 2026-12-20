using System;
using System.Globalization;
using GameCore.PlayerData;
using UnityEngine;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    /// <summary>Renders identity and combat values supplied by the sheet and live actor.</summary>
    public static class CharacterSheetHeaderView
    {
        public static void BindIdentity(VisualElement root, string name)
        {
            string display = string.IsNullOrWhiteSpace(name) ? "—" : name.Trim();
            SetLabel(root, CharacterSheetUIMapper.GetCharacterNameElementName(), display, true);
            SetLabel(root, "hud-name", display, true);
            var parts = display.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string initials = StringInfo.GetNextTextElement(parts[0]);
            if (parts.Length > 1) initials += StringInfo.GetNextTextElement(parts[parts.Length - 1]);
            SetLabel(root, "portrait-initials", initials.ToUpperInvariant());
        }

        public static void BindStats(VisualElement root, string details, int armor, int initiative, int speed)
        {
            SetLabel(root, CharacterSheetUIMapper.GetCharacterDetailsElementName(), details, true);
            SetLabel(root, CharacterSheetUIMapper.GetArmorClassValueElementName(), armor.ToString());
            SetLabel(root, CharacterSheetUIMapper.GetInitiativeValueElementName(), initiative.ToString("+0;-0;+0"));
            SetLabel(root, "hud-ac", $"AC {armor}");
            BindMovement(root, speed, speed);
        }

        public static void BindMovement(VisualElement root, int remaining, int maximum)
        {
            BindSpeedLabel(root?.Q<Label>("hud-movement"), remaining, maximum);
            BindSpeedLabel(root?.Q<Label>(CharacterSheetUIMapper.GetSpeedValueElementName()), remaining, maximum);
        }

        private static void BindSpeedLabel(Label label, int remaining, int maximum)
        {
            if (label == null) return;
            label.text = $"{remaining} / {maximum} ft";
            label.EnableInClassList("speed-exhausted", remaining <= 0);
        }

        public static void BindHealth(VisualElement root, int current, int maximum, int temporary)
        {
            maximum = Mathf.Max(0, maximum);
            current = Mathf.Clamp(current, 0, maximum);
            temporary = Mathf.Max(0, temporary);
            SetLabel(root, CharacterSheetUIMapper.GetHitPointsValueElementName(), $"{current} / {maximum}");
            SetLabel(root, CharacterSheetUIMapper.GetTempHitPointsValueElementName(), temporary > 0 ? $"+{temporary}" : "0");
            SetLabel(root, "hud-hp", $"HP  {current} / {maximum}");
            SetLabel(root, "hud-temp", temporary > 0 ? $"+{temporary} temp" : string.Empty);
            SetFill(root, "hud-hp-fill", current, maximum);
            SetFill(root, "hp-fill", current, maximum);
            // Temp HP has no separate maximum. Only the visual width is capped.
            SetFill(root, "temp-hp-fill", temporary, maximum);
        }

        private static void SetFill(VisualElement root, string name, int amount, int maximum)
        {
            var fill = root.Q(name);
            if (fill != null)
                fill.style.width = Length.Percent(maximum > 0 ? 100f * Mathf.Clamp01((float)amount / maximum) : 0);
        }

        private static void SetLabel(VisualElement root, string name, string value, bool showHelp = false)
        {
            var label = root.Q<Label>(name);
            if (label == null) return;
            label.text = value;
            if (showHelp) label.tooltip = value;
        }
    }
}
