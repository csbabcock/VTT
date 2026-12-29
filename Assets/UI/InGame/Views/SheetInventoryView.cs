using System.Collections.Generic;
using System.Linq;
using GameCore.PlayerData;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    /// <summary>Shows manual gear records and edits only a detached sheet draft.</summary>
    public static class SheetInventoryView
    {
        public static void Bind(VisualElement root, List<SheetItem> items,
            System.Action<VisualElement, SheetItem> addControls = null)
        {
            var preview = root.Q("inventory-preview");
            var equipped = root.Q("equipped-items");
            var carried = root.Q("inventory-grid");
            if (preview == null && equipped == null && carried == null) return;
            preview?.Clear();
            equipped?.Clear();
            carried?.Clear();

            int worn = 0, packed = 0;
            if (items != null)
            {
                foreach (var item in items.Take(SheetItem.MaxEntries))
                {
                    if (item == null) continue;
                    var row = ItemRow(item);
                    addControls?.Invoke(row, item);
                    if (item.equipped)
                    {
                        worn++;
                        equipped?.Add(row);
                        if (worn <= 3) preview?.Add(ItemRow(item));
                    }
                    else
                    {
                        packed++;
                        carried?.Add(row);
                    }
                }
            }
            Show(root.Q("overview-inventory"), worn + packed > 0);
            Show(preview, worn > 0);
            Show(root.Q("inventory-empty"), worn + packed == 0);
            Show(root.Q("equipped-section"), worn > 0);
            Show(root.Q("carried-section"), packed > 0);
            SetText(root, "inventory-summary", (worn, packed) switch
            {
                (0, 0) => string.Empty,
                (0, _) => $"{packed} carried",
                (_, 0) => $"{worn} equipped",
                _ => $"{worn} equipped   ·   {packed} carried"
            });
            SetText(root, "equipped-count", Entries(worn));
            SetText(root, "carried-count", Entries(packed));
            if (worn > 3) preview?.Add(Hint($"View {worn - 3} more in Inventory."));
        }

        private static void Show(VisualElement element, bool visible)
        {
            if (element != null) element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private static string Entries(int count) => count > 1 ? $"{count} entries" : string.Empty;

        private static void SetText(VisualElement root, string name, string text)
        {
            var label = root.Q<Label>(name);
            if (label != null) label.text = text;
        }

        private static Label Hint(string text)
        {
            var label = new Label(text);
            label.AddToClassList("inventory-hint");
            return label;
        }

        private static VisualElement ItemRow(SheetItem item)
        {
            var row = new VisualElement();
            row.AddToClassList("inventory-row");
            var title = new Label(item.name) { enableRichText = false };
            title.AddToClassList("inventory-name");
            row.Add(title);
            var quantity = new Label($"× {item.quantity}");
            quantity.AddToClassList("inventory-quantity");
            row.Add(quantity);
            return row;
        }

        public static void BuildEditor(VisualElement body, List<SheetItem> draft)
        {
            var list = new ScrollView(ScrollViewMode.Vertical) { name = "inventory-draft" };
            var add = new Button { name = "inventory-add", text = "+ Add item" };
            add.AddToClassList("enc-button");
            SheetEditView.AddListHeader(body, add,
                "Equipped weapons draw in combat and stow afterward. Use Drop in Inventory to leave a weapon in this session.");
            body.Add(list);

            void RefreshLimit()
            {
                bool full = draft.Count >= SheetItem.MaxEntries;
                add.SetEnabled(!full);
                add.text = full ? $"{SheetItem.MaxEntries} entries reached" : "+ Add item";
            }

            TextField AddRow(SheetItem item)
            {
                var row = new VisualElement();
                row.AddToClassList("enc-card");
                row.AddToClassList("inventory-edit-row");
                var title = new TextField("Item") { name = "item-name", value = item.name, maxLength = SheetItem.MaxNameLength };
                title.RegisterValueChangedCallback(e => item.name = e.newValue.Trim());
                var first = new VisualElement();
                first.AddToClassList("sheet-entry-line");
                first.Add(title);
                row.Add(first);
                var controls = new VisualElement();
                controls.AddToClassList("inventory-row");
                var quantity = new IntegerField("Qty") { name = "item-quantity", value = item.quantity };
                quantity.RegisterValueChangedCallback(e => item.quantity = e.newValue);
                first.Add(quantity);
                var equipped = new Toggle { name = "item-equipped", text = "Equipped", value = item.equipped };
                equipped.RegisterValueChangedCallback(e => item.equipped = e.newValue);
                controls.Add(equipped);
                var remove = new Button(() =>
                {
                    draft.Remove(item);
                    row.RemoveFromHierarchy();
                    RefreshLimit();
                }) { name = "item-remove", text = "Remove" };
                remove.AddToClassList("enc-button");
                controls.Add(remove);
                row.Add(controls);
                list.Add(row);
                return title;
            }

            foreach (var item in draft) AddRow(item);
            RefreshLimit();
            add.clicked += () =>
            {
                if (draft.Count >= SheetItem.MaxEntries) return;
                var item = new SheetItem();
                draft.Add(item);
                var field = AddRow(item);
                RefreshLimit();
                field.schedule.Execute(() =>
                {
                    list.ScrollTo(field.parent.parent);
                    field.Focus();
                });
            };
        }
    }
}
