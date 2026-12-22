using System;
using System.Linq;
using GameCore.PlayerData;
using UnityEngine;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    public enum SheetEditSection { Character, Inventory, Spells }

    // Temporary form. Inputs belong to a detached draft until the owner confirms the save.
    public sealed class SheetEditView
    {
        private readonly VisualElement _overlay = new VisualElement { name = "sheet-editor" };
        private readonly VisualElement _body = new VisualElement();
        private readonly Label _status = new Label();
        private readonly Button _save, _cancel;
        private readonly Action _close;
        private readonly SheetEditData _draft;
        private readonly VisualElement[] _pages = new VisualElement[3];
        private readonly Button[] _tabs = new Button[3];
        private readonly string[] _levels = { "Untrained", "Proficient", "Expertise" };
        private bool _busy;

        public SheetEditView(VisualElement panel, SheetEditData draft, Action<SheetEditData> save, Action close,
            int proficiencyBonus = 2, SheetEditSection section = SheetEditSection.Character)
        {
            _draft = draft;
            _close = close;
            _overlay.AddToClassList("sheet-editor");
            _overlay.focusable = true;
            _overlay.RegisterCallback<KeyDownEvent>(evt =>
            {
                if (evt.keyCode == KeyCode.Escape && !_busy) close();
                evt.StopPropagation();
            });
            _overlay.RegisterCallback<NavigationCancelEvent>(evt =>
            {
                if (!_busy) close();
                evt.StopPropagation();
            });
            _overlay.Add(Text(section switch
            {
                SheetEditSection.Inventory => "Manage items",
                SheetEditSection.Spells => "Manage spells",
                _ => "Edit character"
            }, "sheet-edit-title"));
            _overlay.Add(Text(draft.characterName, "sheet-edit-caption"));
            _body.AddToClassList("sheet-edit-body");
            _overlay.Add(_body);
            if (section == SheetEditSection.Spells)
                SheetSpellbookView.BuildEditor(_body, draft.spellbook);
            else if (section == SheetEditSection.Inventory)
                SheetInventoryView.BuildEditor(_body, draft.inventory);
            else
            {
                var tabs = Row();
                _body.Add(tabs);
                var names = new[] { "Character", "Skills", "Training" };
                for (int i = 0; i < names.Length; i++)
                {
                    int index = i;
                    _tabs[i] = MakeButton(names[i], () => SelectPage(index));
                    tabs.Add(_tabs[i]);
                    _pages[i] = new ScrollView(ScrollViewMode.Vertical);
                    _body.Add(_pages[i]);
                }
                BuildCharacter(_pages[0], proficiencyBonus);
                BuildSkills(_pages[1]);
                BuildTraining(_pages[2]);
                SelectPage(0);
            }
            _status.AddToClassList("sheet-edit-message");
            _overlay.Add(_status);
            var actions = Row();
            _cancel = MakeButton("Cancel", close);
            _save = MakeButton("Save changes", () =>
            {
                if (!_draft.Validate(out var error)) { SetBusy(false, error); return; }
                SetBusy(true, "Saving to the player's character file…");
                save(_draft);
            });
            _save.name = "sheet-edit-save";
            _cancel.name = "sheet-edit-cancel";
            _save.AddToClassList("sheet-edit-primary");
            actions.Add(_cancel);
            actions.Add(_save);
            _overlay.Add(actions);
            panel.AddToClassList("editing-sheet");
            panel.Add(_overlay);
            _overlay.Focus();
        }

        internal static void AddListHeader(VisualElement body, Button add, string instructions)
        {
            var row = Row();
            var help = new Button { text = "Help" };
            help.AddToClassList("sheet-edit-button");
            help.name = "sheet-edit-help";
            var detail = Text(instructions, "sheet-edit-caption");
            new SheetHelpView().Bind(help, "sheet-edit-help", detail);
            row.Add(add);
            row.Add(help);
            body.Add(row);
            body.Add(detail);
        }

        private void SelectPage(int index)
        {
            for (int i = 0; i < _pages.Length; i++)
            {
                _tabs[i].EnableInClassList("sheet-edit-selected", index == i);
                _pages[i].style.display = index == i ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        private void BuildCharacter(VisualElement page, int proficiencyBonus)
        {
            var row = Row();
            row.Add(Field("Character name", _draft.characterName, s => _draft.characterName = s.Trim()));
            row.Add(Field("Player", _draft.playerName, s => _draft.playerName = s.Trim()));
            page.Add(row);
            row = Row();
            row.Add(Field("Background", _draft.background, s => _draft.background = s.Trim()));
            row.Add(Field("Alignment", _draft.alignment, s => _draft.alignment = s.Trim()));
            page.Add(row);
            page.Add(Text("Ability scores", "sheet-edit-heading"));
            page.Add(Text("Enter final scores. Check each proficient saving throw.", "sheet-edit-caption"));
            for (int i = 0; i < 6; i++)
            {
                int index = i;
                row = Row();
                var label = Text(SheetEditData.Abilities[i], "sheet-edit-stat");
                var score = new IntegerField { value = _draft.scores[i], name = "edit-" + label.text };
                var modifier = Text(Signed(score.value), "sheet-edit-mod");
                var save = new Toggle("Save") { value = _draft.saves[i], name = "save-" + label.text };
                var total = Text("", "sheet-edit-mod");
                void RefreshSave() => total.text = Signed(score.value, save.value ? proficiencyBonus : 0);
                RefreshSave();
                score.RegisterValueChangedCallback(e =>
                {
                    _draft.scores[index] = e.newValue;
                    modifier.text = Signed(e.newValue);
                    RefreshSave();
                });
                save.RegisterValueChangedCallback(e =>
                {
                    _draft.saves[index] = e.newValue;
                    RefreshSave();
                });
                row.Add(label);
                row.Add(score);
                row.Add(modifier);
                row.Add(save);
                row.Add(total);
                page.Add(row);
            }
            row = Row();
            row.Add(Text("AC", "sheet-edit-stat"));
            var ac = new IntegerField { value = _draft.armorClass, name = "edit-AC" };
            ac.RegisterValueChangedCallback(e => _draft.armorClass = e.newValue);
            row.Add(ac);
            row.Add(Text("Total including equipment", "sheet-edit-caption"));
            page.Add(row);
        }

        private void BuildSkills(VisualElement page)
        {
            page.Add(Text("Select a rank to cycle through training levels.", "sheet-edit-caption"));
            for (int i = 0; i < SheetEditData.Skills.Length; i++)
            {
                int index = i;
                var row = Row();
                row.Add(Text(SheetEditData.Skills[i].GetDisplayName(), "sheet-edit-skill"));
                var rank = MakeButton("", null);
                rank.name = "rank-" + SheetEditData.Skills[i];
                void Refresh()
                {
                    rank.text = _levels[_draft.training[index]];
                    rank.EnableInClassList("sheet-edit-selected", _draft.training[index] != 0);
                }
                rank.clicked += () =>
                {
                    _draft.training[index] = (_draft.training[index] + 1) % 3;
                    Refresh();
                };
                Refresh();
                row.Add(rank);
                page.Add(row);
            }
        }

        private void BuildTraining(VisualElement page)
        {
            page.Add(Text("Separate entries with semicolons. Leave empty for none.", "sheet-edit-caption"));
            page.Add(ListField("Tools and vehicles", _draft.tools, v => _draft.tools = v));
            page.Add(ListField("Languages", _draft.languages, v => _draft.languages = v));
            page.Add(ListField("Armor and shields", _draft.armor, v => _draft.armor = v));
            page.Add(ListField("Weapons", _draft.weapons, v => _draft.weapons = v));
            page.Add(Field("Notes for player and DM", _draft.sheetNotes, s => _draft.sheetNotes = s, true));
            page.Add(Text("Record feats, background features or training sources here. Notes do not change bonuses.",
                "sheet-edit-caption"));
        }

        private static VisualElement ListField(string title, string[] values, Action<string[]> change) =>
            Field(title, string.Join("; ", values), text => change(text.Split(';')
                .Select(v => v.Trim()).Where(v => v.Length != 0).ToArray()), true);

        private static VisualElement Field(string title, string value, Action<string> change, bool multiline = false)
        {
            var box = new VisualElement();
            box.AddToClassList("sheet-edit-field");
            box.Add(Text(title, "sheet-edit-caption"));
            var field = new TextField { multiline = multiline, value = value, name = "edit-" + title };
            if (multiline) field.AddToClassList("sheet-edit-list");
            field.RegisterValueChangedCallback(e => change(e.newValue));
            box.Add(field);
            return box;
        }

        private static string Signed(int score, int bonus = 0) => score < 1 || score > 30 ? "—" :
            (Mathf.FloorToInt((score - 10) / 2f) + bonus).ToString("+0;-0;0");

        private static Label Text(string text, string style)
        {
            var label = new Label(text);
            label.AddToClassList(style);
            return label;
        }

        private static VisualElement Row()
        {
            var row = new VisualElement();
            row.AddToClassList("sheet-edit-row");
            return row;
        }

        private static Button MakeButton(string text, Action onClick)
        {
            var button = new Button { text = text };
            if (onClick != null) button.clicked += onClick;
            button.AddToClassList("sheet-edit-button");
            return button;
        }

        public void SetBusy(bool busy, string message)
        {
            _busy = busy;
            _body.SetEnabled(!busy);
            _save.SetEnabled(!busy);
            _cancel.SetEnabled(!busy);
            _status.text = message;
        }

        public void Close()
        {
            _overlay.parent?.RemoveFromClassList("editing-sheet");
            _overlay.RemoveFromHierarchy();
        }
    }
}
