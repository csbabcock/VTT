using System;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    /// <summary>Each page owns its scroll position for the lifetime of the visual tree.</summary>
    public sealed class CharacterSheetTabsView : IDisposable
    {
        private readonly Button[] _buttons;
        private readonly ScrollView[] _pages;
        private readonly Action[] _handlers;
        public int ActiveIndex { get; private set; } = -1;
        public ScrollView ActivePage => PageAt(ActiveIndex);

        public CharacterSheetTabsView(VisualElement root, Action<int> select)
        {
            _buttons = root.Query<Button>(className: "charsheet-tab").ToList().ToArray();
            _pages = new ScrollView[_buttons.Length];
            _handlers = new Action[_buttons.Length];
            for (int i = 0; i < _buttons.Length; i++)
            {
                int index = i;
                var button = _buttons[i];
                var page = root.Q<ScrollView>(button.name + "-content");
                _pages[i] = page;
                if (page == null)
                {
                    button.SetEnabled(false);
                    continue;
                }

                page.contentContainer.AddToClassList("sheet-tab-body");
                button.tooltip = $"{button.text}  ·  Press {i + 1}";
                _handlers[i] = () => select(index);
                button.clicked += _handlers[i];
            }
        }

        public ScrollView PageAt(int index) =>
            index >= 0 && index < _pages.Length ? _pages[index] : null;

        public void Show(int index)
        {
            if (index == ActiveIndex || PageAt(index) == null) return;
            ActiveIndex = index;
            for (int i = 0; i < _buttons.Length; i++)
            {
                bool active = i == index;
                _buttons[i].EnableInClassList("active", active);
                if (_pages[i] == null) continue;
                _pages[i].EnableInClassList("active", active);
                _pages[i].style.display = active ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        public void Dispose()
        {
            for (int i = 0; i < _buttons.Length; i++)
                if (_handlers[i] != null) _buttons[i].clicked -= _handlers[i];
        }
    }
}
