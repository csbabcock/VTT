using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    /// <summary>One optional explanation at a time within a sheet section.</summary>
    public sealed class SheetHelpView
    {
        private Button _selected;
        private VisualElement _open;

        public void ResetForActor(VisualElement root)
        {
            Close();
            CharacterSheetHeaderView.SetArmorVisible(root, false);
        }

        public void BindSectionHints(VisualElement root)
        {
            foreach (var hint in root.Query<Label>(className: "section-hint").ToList())
            {
                if (hint.ClassListContains("action-detail")) continue;
                var header = root.Q(hint.name + "-heading");
                if (header == null) continue;
                var label = header.Q<Label>();
                var title = new Button { text = label.text, name = "info-" + hint.name, tooltip = "Show details" };
                title.AddToClassList("section-title-button");
                header.Insert(0, title);
                label.RemoveFromHierarchy();
                Bind(title, hint.name, hint);
            }
        }

        public void Close()
        {
            if (_open == null) return;
            _open.style.display = DisplayStyle.None;
            _selected.RemoveFromClassList("action-open");
            _selected = null;
            _open = null;
        }

        public void Bind(Button info, string id, VisualElement detail)
        {
            detail.name = "detail-" + id;
            detail.AddToClassList("enc-card");
            detail.AddToClassList("action-detail");
            detail.style.display = DisplayStyle.None;
            info.clicked += () =>
            {
                bool closing = _selected == info;
                Close();
                if (closing) return;
                _selected = info;
                _open = detail;
                info.AddToClassList("action-open");
                detail.style.display = DisplayStyle.Flex;
                detail.schedule.Execute(() =>
                {
                    if (_open == detail) detail.GetFirstAncestorOfType<ScrollView>()?.ScrollTo(detail);
                });
            };
        }
    }
}
