using System;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    /// <summary>Browsing a group or opening a description never submits a gameplay request.</summary>
    public static class SheetActionsView
    {
        public static void Build(VisualElement root, Action<string> act, Action<string> roll, SheetHelpView help = null)
        {
            var guide = root.Q("action-guide");
            if (guide == null) return;
            guide.Clear();
            var groups = new VisualElement();
            groups.AddToClassList("action-groups");
            guide.Add(groups);
            Button selectedGroup = null;
            VisualElement selectedList = null;
            help ??= new SheetHelpView();

            VisualElement Group(string id, string title)
            {
                var list = new VisualElement { name = "choices-" + id };
                guide.Add(list);
                var tab = new Button { name = "group-" + id, text = title };
                tab.AddToClassList("enc-button");
                tab.AddToClassList("action-group");
                groups.Add(tab);
                void Select()
                {
                    if (tab == selectedGroup) return;
                    selectedGroup?.RemoveFromClassList("enc-primary");
                    if (selectedList != null) selectedList.style.display = DisplayStyle.None;
                    help.Close();
                    selectedGroup = tab;
                    selectedList = list;
                    tab.AddToClassList("enc-primary");
                    list.style.display = DisplayStyle.Flex;
                }
                tab.clicked += Select;
                if (selectedGroup == null) Select();
                else list.style.display = DisplayStyle.None;
                return list;
            }


            var standard = Group("action", "Action");
            var attacks = new VisualElement();
            standard.Add(attacks);
            var headings = new VisualElement();
            headings.AddToClassList("attack-headings");
            attacks.Add(headings);
            AddColumns(headings, "Attack", "Range", "To hit", "Damage");

            void Choice(VisualElement list, string id, string title, string purpose, string explanation,
                string command = null, Action submit = null)
            {
                var line = new VisualElement();
                line.AddToClassList("action-line");
                list.Add(line);
                var row = new Button { name = "info-" + id, tooltip = $"{title} details" };
                row.AddToClassList("enc-button");
                row.AddToClassList("action-choice");
                if (list == attacks) AddColumns(row, title, purpose, "—", "—");
                else
                {
                    row.Add(new Label(title) { pickingMode = PickingMode.Ignore });
                    var hint = new Label(purpose) { pickingMode = PickingMode.Ignore };
                    hint.AddToClassList("action-purpose");
                    row.Add(hint);
                }
                line.Add(row);
                var use = new Button(submit ?? (() => act(title)))
                {
                    name = id, tooltip = command ?? $"Add {title} to the game log",
                    text = command == null ? "Log" : id == "action-attack" ? "Target" : "Use"
                };
                if (list == attacks && id != "action-attack")
                {
                    use.text = "";
                    use.Add(DiceResultView.DieIcon(20));
                    use.Add(new Label("Roll") { pickingMode = PickingMode.Ignore });
                }
                use.AddToClassList("enc-button");
                use.AddToClassList("action-use");
                line.Add(use);
                var detail = new VisualElement();
                help.Bind(row, id, detail);
                if (list == attacks)
                {
                    foreach (string stat in new[] { "hit", "damage" })
                    {
                        var source = new VisualElement();
                        source.AddToClassList("attack-source");
                        source.Add(new Label(stat == "hit" ? "To hit" : "Damage"));
                        source.Add(new Label { name = stat + "-source" });
                        detail.Add(source);
                    }
                }
                var description = new Label(explanation);
                description.AddToClassList("action-description");
                detail.Add(description);
                list.Add(detail);
            }

            Choice(attacks, "action-attack", "Unarmed strike", "5 ft",
                "Equip a weapon on the character sheet to use its attack and show its model. Otherwise strike unarmed. Esc cancels.",
                "Choose target", () => act("Attack"));
            Choice(attacks, "attack-longsword", "Longsword", "5 ft",
                "One-handed swing. The DM applies damage on a hit.",
                "Roll attack + damage", () => roll("Longsword"));
            Choice(attacks, "attack-shortbow", "Shortbow", "80 ft",
                "Beyond 80 ft, ask the DM about disadvantage. Maximum 320 ft.",
                "Roll attack + damage", () => roll("Shortbow"));
            Choice(attacks, "attack-battleaxe", "Battleaxe", "5 ft",
                "One-handed swing. The DM applies damage on a hit.",
                "Roll attack + damage", () => roll("Battleaxe"));

            Choice(standard, "action-dash", "Dash", "Move farther this turn",
                "Gain your speed again. With 30 ft of speed, move up to 60 ft this turn.",
                "Dash this turn");
            Choice(standard, "action-disengage", "Disengage", "Leave a fight safely",
                "Leaving an enemy’s reach won’t trigger a free attack this turn.");
            Choice(standard, "action-dodge", "Dodge", "Make yourself harder to hit",
                "Until your next turn, foes you see take the lower of two rolls to hit. You take the higher on Dexterity saves. Ends if you can’t act or your speed drops to zero.");

            Choice(standard, "action-help", "Help", "Give an ally a better chance",
                "Assist a task or distract a nearby enemy. Ask the DM when your ally rolls twice and keeps the higher result.");
            Choice(standard, "action-hide", "Hide", "Try to go unnoticed",
                "Find cover. If the DM agrees, roll Stealth in Skills.");
            Choice(standard, "action-ready", "Ready", "Wait for a specific event",
                "“If the guard opens the door, I shoot.” Spend your reaction if it happens before your next turn.");
            Choice(standard, "action-search", "Search", "Look for something hidden",
                "Tell the DM where you look. They may ask for Perception or Investigation.");
            Choice(standard, "action-use-object", "Use Object", "Choose an object",
                "Choose a nearby chest or dropped weapon. Within 5 ft, pick up a weapon to hold it or put it in your inventory.", "Choose object");

            var bonus = Group("bonus", "Bonus Action");
            bonus.Add(new VisualElement { name = "bonus-features" });
            Choice(bonus, "action-offhand", "Two-weapon fighting", "Off-hand attack",
                "After attacking with a light melee weapon, you may strike with a different light melee weapon in your other hand. Resolve the roll with the DM.");

            var reaction = Group("reaction", "Reaction");
            Choice(reaction, "action-opportunity", "Opportunity attack", "Foe leaves reach",
                "When a foe you see leaves your reach, ask the DM if you can make a melee attack before it moves away.");
            Choice(reaction, "action-readied", "Readied response", "Trigger occurs",
                "If the event you named when you used Ready happens before your next turn, follow through or let it pass.");

            var free = Group("free", "Free Action");
            Choice(free, "action-interact", "Interact", "Draw or open",
                "You can usually draw a weapon or open a door as part of moving or acting. A second interaction normally costs an action.");
            Choice(free, "action-speak", "Speak", "Brief message",
                "Say a few words or signal an ally during your turn.");
        }

        private static void AddColumns(VisualElement row, string title, string range, string hit, string damage)
        {
            void Cell(string id, string text)
            {
                var label = new Label(text) { name = id, pickingMode = PickingMode.Ignore };
                label.AddToClassList("attack-" + id);
                row.Add(label);
            }
            Cell("title", title);
            Cell("range", range);
            Cell("hit", hit);
            Cell("damage", damage);
        }
    }
}
