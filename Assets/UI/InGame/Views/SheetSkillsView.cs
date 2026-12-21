using System;
using GameCore.PlayerData;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    public static class SheetSkillsView
    {
        public static void Build(VisualElement root, Action<string> roll, SheetHelpView help = null)
        {
            var list = root.Q("skills-list");
            if (list == null) return;
            list.Clear();
            help ??= new SheetHelpView();
            VisualElement pair = null;
            foreach (var (id, skill) in CharacterSheetUIMapper.GetSkillMapping())
            {
                if (pair == null || pair.childCount == 2)
                {
                    pair = new VisualElement();
                    pair.AddToClassList("skill-pair");
                    list.Add(pair);
                }
                var line = new VisualElement();
                line.AddToClassList("action-line");
                pair.Add(line);
                var info = new Button { name = "info-" + id, text = skill, tooltip = $"{skill} details" };
                info.AddToClassList("enc-button");
                info.AddToClassList("skill-name");
                line.Add(info);
                var button = new Button(() => roll(skill)) { name = id, tooltip = $"Roll {skill}" };
                button.AddToClassList("enc-button");
                button.AddToClassList("charsheet-skill-button");
                button.Add(DiceResultView.DieIcon(20));
                var total = new Label("—") { pickingMode = PickingMode.Ignore };
                total.AddToClassList("skill-modifier");
                button.Add(total);
                line.Add(button);

                var detail = new VisualElement();
                var sources = new Label { name = "skill-sources" };
                sources.AddToClassList("skill-sources");
                detail.Add(sources);
                var example = new Label(Example(skill));
                example.AddToClassList("action-description");
                detail.Add(example);
                help.Bind(info, id, detail);
                list.Add(detail);
            }
        }

        public static void Bind(VisualElement root, ICharacterSheet sheet)
        {
            var list = root.Q("skills-list");
            if (list == null) return;
            foreach (var (id, skill) in CharacterSheetUIMapper.GetSkillMapping())
            {
                var button = list.Q<Button>(id);
                if (button == null) continue;
                int total = sheet.GetSkillModifier(skill);
                button.Q<Label>(className: "skill-modifier").text = total.ToString("+0;-0;+0");
                string ability = sheet.GetSkillAbility(skill);
                int modifier = sheet.GetAbilityModifier(ability);
                bool expert = sheet.HasExpertiseInSkill(skill);
                bool trained = expert || sheet.IsProficientInSkill(skill);
                list.Q<Button>("info-" + id).EnableInClassList("proficient", trained);
                string bonus = trained ? $"  {total - modifier:+0;-0;+0} {(expert ? "Expertise" : "Proficiency")}" : "";
                list.Q("detail-" + id).Q<Label>("skill-sources").text =
                    $"{skill}   ·   1d20  {modifier:+0;-0;+0} {ability}{bonus}";
            }
        }

        private static string Example(string skill) => skill switch
        {
            "Acrobatics" => "Keep your balance on a narrow ledge.",
            "Animal Handling" => "Calm a frightened horse or guide a mount.",
            "Arcana" => "Recognize a magical symbol or recall a spell.",
            "Athletics" => "Climb a wall, swim against a current or grapple a foe.",
            "Deception" => "Sell a disguise or bluff your way past a guard.",
            "History" => "Recall the story behind a ruined fortress.",
            "Insight" => "Read someone’s mood or spot a hidden motive.",
            "Intimidation" => "Use a threat to make a foe back down.",
            "Investigation" => "Piece together clues to work out how a trap works.",
            "Medicine" => "Stabilize a dying ally or identify an illness.",
            "Nature" => "Identify a poisonous plant or predict the weather.",
            "Perception" => "Notice a hidden door or hear approaching footsteps.",
            "Performance" => "Entertain a crowd with music, acting or a story.",
            "Persuasion" => "Negotiate a better price or win someone’s trust.",
            "Religion" => "Recognize a holy symbol or remember a ritual.",
            "Sleight of Hand" => "Palm a coin or slip an item into a pocket.",
            "Stealth" => "Sneak past a guard or stay hidden in cover.",
            "Survival" => "Follow tracks or find food and water in the wild.",
            _ => string.Empty
        };
    }
}
