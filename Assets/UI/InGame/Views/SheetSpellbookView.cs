using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.PlayerData;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    public sealed class SheetSpellbookView : VisualElement
    {
        private static readonly List<string> Statuses = new() { "Known", "In book", "Prepared", "Always prepared" };
        private readonly TextField _search = new() { name = "spell-search" };
        private readonly Button _prepared = new() { name = "spell-prepared", text = "Prepared only" };
        private readonly VisualElement _filters = new() { name = "spell-filters" };
        private readonly VisualElement _list = new();
        private DnD5eCharacterData _sheet;
        private bool _preparedOnly;

        private SheetSpellbookView()
        {
            _filters.AddToClassList("spell-row");
            _search.textEdition.placeholder = "Find a spell or source";
            _search.RegisterValueChangedCallback(_ => Render());
            _filters.Add(_search);
            _prepared.AddToClassList("enc-button");
            _prepared.clicked += () =>
            {
                _preparedOnly = !_preparedOnly;
                Render();
            };
            _filters.Add(_prepared);
            Add(_filters);
            Add(_list);
        }

        public static void Bind(VisualElement root, DnD5eCharacterData sheet)
        {
            var summary = root.Q<Label>("spell-summary");
            var spells = sheet?.spellbook?.Take(SheetSpell.MaxEntries);
            int count = spells?.Count(s => s != null) ?? 0;
            int prepared = spells?.Count(s => s?.IsPrepared == true) ?? 0;
            var row = root.Q("overview-spells");
            if (row != null) row.style.display = count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            if (summary != null)
                summary.text = count == 0 ? string.Empty :
                    $"{count} total   ·   {prepared} prepared";

            var host = root.Q("spellbook");
            if (host == null) return;
            var view = host.Q<SheetSpellbookView>();
            if (view == null)
            {
                view = new SheetSpellbookView();
                host.Add(view);
            }
            bool canFilterPrepared = prepared > 0 && prepared < count;
            view._filters.style.display = count > 1 ? DisplayStyle.Flex : DisplayStyle.None;
            view._prepared.style.display = canFilterPrepared ? DisplayStyle.Flex : DisplayStyle.None;
            if (!ReferenceEquals(view._sheet, sheet) || count <= 1) view.ResetFilters();
            if (!canFilterPrepared) view._preparedOnly = false;
            view._sheet = sheet;
            view.Render();
        }

        private void ResetFilters()
        {
            _search.SetValueWithoutNotify("");
            _preparedOnly = false;
        }

        private static Label Text(string value, string style)
        {
            var label = new Label(value) { enableRichText = false };
            label.AddToClassList(style);
            return label;
        }

        private void Render()
        {
            _list.Clear();
            _prepared.EnableInClassList("enc-primary", _preparedOnly);
            var spells = _sheet?.spellbook;
            if (spells == null || !spells.Take(SheetSpell.MaxEntries).Any(s => s != null))
            {
                _list.Add(Text("No spells recorded.", "spell-hint"));
                return;
            }

            string term = _search.value?.Trim() ?? "";
            var catalog = GameCore.Content.ContentCatalogAsset.LoadParty();
            bool Matches(string value) => value?.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0;
            var results = spells.Take(SheetSpell.MaxEntries)
                .Where(s => s != null && (!_preparedOnly || s.IsPrepared) && (Matches(s.name) || Matches(s.source)))
                .OrderBy(s => s.level).ThenBy(s => s.name, StringComparer.OrdinalIgnoreCase);

            foreach (var group in results.GroupBy(s => s.level))
            {
                _list.Add(Text(group.Key == 0 ? "Cantrips" : $"Level {group.Key}", "spell-level"));
                foreach (var spell in group)
                {
                    var row = new VisualElement();
                    row.AddToClassList("enc-card");
                    row.AddToClassList("spell-row");
                    var details = new VisualElement();
                    details.AddToClassList("spell-details");
                    details.Add(Text(spell.name, "spell-name"));
                    details.Add(Text(spell.source, "spell-source"));
                    if (catalog && !string.IsNullOrEmpty(spell.definitionId) &&
                        catalog.TryGetSpell(spell.definitionId, out var definition) &&
                        string.IsNullOrEmpty(definition.runtimeActionId))
                        details.Add(Text("Manual · casting unavailable", "spell-hint"));
                    row.Add(details);
                    int index = (int)spell.status;
                    var status = Text(index >= 0 && index < Statuses.Count ? Statuses[index] : "Check status", "spell-status");
                    status.EnableInClassList("spell-ready", spell.IsPrepared);
                    row.Add(status);
                    _list.Add(row);
                }
            }
            if (_list.childCount == 0)
            {
                _list.Add(Text("No matching spells.", "spell-hint"));
                var clear = new Button(() => { ResetFilters(); Render(); }) { name = "spell-clear", text = "Clear filters" };
                clear.AddToClassList("enc-button");
                _list.Add(clear);
            }
        }

        public static void BuildEditor(VisualElement body, List<SheetSpell> draft)
        {
            var add = new Button { name = "spell-add" };
            add.AddToClassList("enc-button");
            SheetEditView.AddListHeader(body, add,
                "Use level 0 for cantrips. Source is the class, feat or item that grants the spell. Check preparation limits and resolve effects at the table.");
            var list = new ScrollView(ScrollViewMode.Vertical) { name = "spell-draft" };
            body.Add(list);

            void RefreshLimit()
            {
                bool full = draft.Count >= SheetSpell.MaxEntries;
                add.SetEnabled(!full);
                add.text = full ? $"{SheetSpell.MaxEntries} entries reached" : "+ Add spell";
            }

            TextField AddRow(SheetSpell spell)
            {
                var card = new VisualElement();
                card.AddToClassList("enc-card");
                card.AddToClassList("spell-edit-row");
                var title = new TextField("Spell") { name = "spell-name", value = spell.name, maxLength = SheetSpell.MaxName };
                title.RegisterValueChangedCallback(e => spell.name = e.newValue.Trim());
                var first = new VisualElement();
                first.AddToClassList("sheet-entry-line");
                first.Add(title);
                card.Add(first);
                var source = new TextField("Source") { name = "spell-source", value = spell.source, maxLength = SheetSpell.MaxSource };
                source.RegisterValueChangedCallback(e => spell.source = e.newValue.Trim());

                var controls = new VisualElement();
                controls.AddToClassList("spell-row");
                var level = new IntegerField("Level") { name = "spell-level", value = spell.level };
                level.RegisterValueChangedCallback(e => spell.level = e.newValue);
                first.Add(level);
                var status = new DropdownField(Statuses, (int)spell.status) { name = "spell-status" };
                status.RegisterValueChangedCallback(e => spell.status = (SpellRecordStatus)Statuses.IndexOf(e.newValue));
                controls.Add(source);
                controls.Add(status);
                var remove = new Button(() =>
                {
                    draft.Remove(spell);
                    card.RemoveFromHierarchy();
                    RefreshLimit();
                }) { name = "spell-remove", text = "Remove" };
                remove.AddToClassList("enc-button");
                controls.Add(remove);
                card.Add(controls);
                list.Add(card);
                return title;
            }

            foreach (var spell in draft) AddRow(spell);
            RefreshLimit();
            add.clicked += () =>
            {
                if (draft.Count >= SheetSpell.MaxEntries) return;
                var spell = new SheetSpell();
                draft.Add(spell);
                var title = AddRow(spell);
                RefreshLimit();
                title.schedule.Execute(() =>
                {
                    list.ScrollTo(title.parent.parent);
                    title.Focus();
                });
            };
        }
    }
}
