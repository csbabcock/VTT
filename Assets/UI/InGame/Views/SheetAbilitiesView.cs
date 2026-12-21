using System;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    public static class SheetAbilitiesView
    {
        public static void Build(VisualElement root, Action<string> roll, SheetHelpView help = null)
        {
            var grid = root.Q("ability-grid");
            if (grid == null) return;
            grid.Clear();
            help ??= new SheetHelpView();
            var abilities = CharacterSheetUIMapper.GetAbilityScoreMapping();
            foreach (var (id, code) in abilities)
            {
                var tile = new VisualElement();
                tile.AddToClassList("ability-tile");
                var score = new Button { name = "info-" + id, text = code };
                score.AddToClassList("enc-button");
                score.AddToClassList("ability-score");
                var modifier = new Button(() => roll(code)) { name = id, text = "—" };
                modifier.AddToClassList("enc-button");
                modifier.AddToClassList("ability-roll");
                tile.Add(score);
                tile.Add(modifier);
                grid.Add(tile);
            }

            foreach (var (id, code) in abilities)
            {
                var detail = new Label(code switch
                {
                    "STR" => "Strength · Lift, push or break something.",
                    "DEX" => "Dexterity · Move quickly or keep your balance.",
                    "CON" => "Constitution · Endure a long march or hold your breath.",
                    "INT" => "Intelligence · Recall a fact or solve a puzzle.",
                    "WIS" => "Wisdom · Notice a sound or read someone’s mood.",
                    "CHA" => "Charisma · Influence or entertain a crowd.",
                    _ => code
                });
                detail.AddToClassList("ability-detail");
                grid.Add(detail);
                help.Bind(grid.Q<Button>("info-" + id), id, detail);
            }
        }

        public static void Bind(VisualElement root, string id, string code, int score, int modifier)
        {
            var info = root.Q<Button>("info-" + id);
            var roll = root.Q<Button>(id);
            if (info == null || roll == null) return;
            info.text = $"{code}  {score}";
            info.tooltip = $"{code} score · Show details";
            roll.text = modifier.ToString("+0;-0;+0");
            roll.tooltip = $"Roll {code} · 1d20 {roll.text}";
        }
    }
}
