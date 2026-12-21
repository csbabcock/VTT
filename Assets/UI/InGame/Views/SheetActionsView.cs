using System;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    /// <summary>Browsing a group or opening a description never submits a gameplay request.</summary>
    public static class SheetActionsView
    {
        public static void Build(VisualElement root, Action<string> act, Action<string> roll)
        {
            var guide = root.Q("action-guide");
            if (guide == null) return;
            guide.Clear();
            var groups = new VisualElement();
            groups.AddToClassList("action-groups");
            guide.Add(groups);
            Button selectedGroup = null;
            VisualElement selectedList = null;
            Button selectedHelp = null;
            VisualElement openDetail = null;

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
                    CloseDetail();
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

            void CloseDetail()
            {
                if (openDetail == null) return;
                openDetail.style.display = DisplayStyle.None;
                selectedHelp.RemoveFromClassList("action-open");
                selectedHelp.text = "?";
                selectedHelp = null;
                openDetail = null;
            }

            var attacks = Group("attack", "Attack");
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
                var row = new Button(submit ?? (() => act(title)))
                {
                    name = id,
                    tooltip = command ?? $"Add {title} to the game log"
                };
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
                var help = new Button { name = "help-" + id, text = "?", tooltip = $"{title} details" };
                help.AddToClassList("enc-button");
                help.AddToClassList("action-help");
                line.Add(help);

                var detail = new VisualElement { name = "detail-" + id };
                detail.AddToClassList("enc-card");
                detail.AddToClassList("action-detail");
                detail.style.display = DisplayStyle.None;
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
                help.clicked += () =>
                {
                    bool closing = selectedHelp == help;
                    CloseDetail();
                    if (closing) return;
                    selectedHelp = help;
                    openDetail = detail;
                    help.AddToClassList("action-open");
                    help.text = "−";
                    detail.style.display = DisplayStyle.Flex;
                    detail.schedule.Execute(() =>
                    {
                        if (openDetail == detail) guide.GetFirstAncestorOfType<ScrollView>()?.ScrollTo(detail);
                    });
                };
            }

            Choice(attacks, "action-attack", "Unarmed strike", "5 ft",
                "Punch or kick a nearby target. Esc cancels.",
                "Choose target", () => act("Attack"));
            Choice(attacks, "attack-longsword", "Longsword", "5 ft",
                "One-handed swing. The DM applies damage on a hit.",
                "Roll attack + damage", () => roll("Longsword"));
            Choice(attacks, "attack-shortbow", "Shortbow", "80 ft",
                "Beyond 80 ft, ask the DM about disadvantage. Maximum 320 ft.",
                "Roll attack + damage", () => roll("Shortbow"));

            var movement = Group("move", "Move & defend");
            Choice(movement, "action-dash", "Dash", "Move farther this turn",
                "Gain your speed again. With 30 ft of speed, move up to 60 ft this turn.",
                "Dash this turn");
            Choice(movement, "action-disengage", "Disengage", "Leave a fight safely",
                "Leaving an enemy’s reach won’t trigger a free attack this turn.");
            Choice(movement, "action-dodge", "Dodge", "Make yourself harder to hit",
                "Until your next turn, foes you see take the lower of two rolls to hit. You take the higher on Dexterity saves. Ends if you can’t act or your speed drops to zero.");

            var other = Group("other", "Other actions");
            Choice(other, "action-help", "Help", "Give an ally a better chance",
                "Assist a task or distract a nearby enemy. Ask the DM when your ally rolls twice and keeps the higher result.");
            Choice(other, "action-hide", "Hide", "Try to go unnoticed",
                "Find cover. If the DM agrees, roll Stealth in Skills.");
            Choice(other, "action-ready", "Ready", "Wait for a specific event",
                "“If the guard opens the door, I shoot.” Spend your reaction if it happens before your next turn.");
            Choice(other, "action-search", "Search", "Look for something hidden",
                "Tell the DM where you look. They may ask for Perception or Investigation.");
            Choice(other, "action-use-object", "Use Object", "Interact with an item",
                "Pull a lever or use an item. Ask the DM if it costs an action.");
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
