using System;
using System.Collections.Generic;
using GameCore.UI.InGame.Models;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    /// <summary>
    /// DM-only panel listing connected players and exposing encounter controls.
    /// </summary>
    public class DmPanelView
    {
        private VisualElement _panel;
        private VisualElement _playerList;
        private Button _startEncounterButton;
        private Button _endEncounterButton;
        private Button _nextTurnButton;
        private Button _spectateButton;
        private enum Filter { All, Players, Enemies }
        private Filter _filter;
        private Button _all, _players, _enemies, _turn;
        private IReadOnlyList<DmPlayerRowState> _rows;
        private DmPlayerRowState? _current;
        public DmEnemyControlsView Enemies { get; } = new();

        public event Action<ulong> PlayerSelected;
        public event Action SpectateToggled;
        public event Action StartEncounterClicked;
        public event Action EndEncounterClicked;
        public event Action NextTurnClicked;

        public void Reset()
        {
            _panel = null;
            _playerList = null;
            _startEncounterButton = null;
            _endEncounterButton = null;
            _nextTurnButton = null;
            _spectateButton = null;
            _rows = null;
            _current = null;
            _filter = Filter.All;
            _all = _players = _enemies = _turn = null;
        }

        public void Initialize(VisualElement root)
        {
            if (root == null)
                return;

            _panel = root.Q<VisualElement>("dm-panel");
            _playerList = root.Q<VisualElement>("dm-player-list");

            if (_playerList != null)
                _playerList.pickingMode = PickingMode.Position;

            var playerListScroll = root.Q<ScrollView>("dm-player-list-scroll");
            if (playerListScroll != null)
                playerListScroll.pickingMode = PickingMode.Position;

            if (_panel == null)
            {
                UnityEngine.Debug.LogWarning("DmPanelView: dm-panel not found in UXML.");
                return;
            }

            _panel.pickingMode = PickingMode.Position;

            _startEncounterButton = WireButton(root, "dm-start-encounter-button", () => StartEncounterClicked?.Invoke());
            _endEncounterButton = WireButton(root, "dm-end-encounter-button", () => EndEncounterClicked?.Invoke());
            _nextTurnButton = WireButton(root, "dm-next-turn-button", () => NextTurnClicked?.Invoke());
            _spectateButton = WireButton(root, "dm-spectate-button", () => SpectateToggled?.Invoke());
            _all = WireButton(root, "dm-all", () => SetFilter(Filter.All));
            _players = WireButton(root, "dm-players", () => SetFilter(Filter.Players));
            _enemies = WireButton(root, "dm-enemies", () => SetFilter(Filter.Enemies));
            _turn = WireButton(root, "dm-inspect-turn", InspectTurn);
            if (_turn != null) _turn.enableRichText = false;
            Enemies.Initialize(_panel.Q("dm-enemy-scroll") ?? _panel);
            WireButton(root, "dm-combat-menu", () => ShowEnemyTools(false));
            WireButton(root, "dm-tools-menu", () => ShowEnemyTools(true));
            ShowEnemyTools(false);

            SetVisible(false);
        }

        private void ShowEnemyTools(bool show)
        {
            var tools = _panel.Q("dm-enemy-scroll");
            var turns = _panel.Q("dm-encounter-controls");
            if (tools == null || turns == null) return;
            if (!show) Enemies.Cancel();
            tools.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
            turns.style.display = show ? DisplayStyle.None : DisplayStyle.Flex;
            _panel.Q<Button>("dm-combat-menu")?.EnableInClassList("dm-filter-active", !show);
            _panel.Q<Button>("dm-tools-menu")?.EnableInClassList("dm-filter-active", show);
        }

        public void SetVisible(bool visible)
        {
            if (_panel == null)
                return;

            _panel.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            _panel.SetEnabled(visible);
        }

        public void SetEncounterControls(bool isEncounterActive, bool hasTurnOrder)
        {
            var phase = _panel?.Q<Label>("dm-phase");
            if (phase != null)
            {
                phase.text = isEncounterActive ? "Encounter active" : "Exploration";
                phase.style.display = hasTurnOrder && _current.HasValue ? DisplayStyle.None : DisplayStyle.Flex;
            }

            if (_startEncounterButton != null)
                _startEncounterButton.SetEnabled(!isEncounterActive);

            if (_endEncounterButton != null)
                _endEncounterButton.SetEnabled(isEncounterActive);

            if (_nextTurnButton != null)
                _nextTurnButton.SetEnabled(isEncounterActive && hasTurnOrder);
        }

        public void SetSpectateControl(bool visible, bool isSpectating, bool canSpectate)
        {
            if (_spectateButton == null)
                return;

            _spectateButton.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            _spectateButton.text = isSpectating ? "Exit Player View" : "Player View";
            _spectateButton.SetEnabled(isSpectating || canSpectate);
        }

        public void RefreshPlayerList(IReadOnlyList<DmPlayerRowState> rows)
        {
            if (_playerList == null)
                return;

            _rows = rows ?? Array.Empty<DmPlayerRowState>();
            _current = null;
            int enemyCount = 0;
            foreach (var row in _rows)
            {
                if (row.IsEnemy) enemyCount++;
                if (row.IsCurrentTurn) _current = row;
            }
            if (_all != null) _all.text = $"All {_rows.Count}";
            if (_players != null) _players.text = $"Players {_rows.Count - enemyCount}";
            if (_enemies != null) _enemies.text = $"Enemies {enemyCount}";
            if (_turn != null)
            {
                _turn.style.display = _current.HasValue ? DisplayStyle.Flex : DisplayStyle.None;
                _turn.text = $"Turn  ·  {_current?.DisplayName}";
                _turn.tooltip = $"Find {_current?.DisplayName} in the roster and inspect their sheet.";
            }
            SetFilter(_filter);
        }

        private void InspectTurn()
        {
            if (!_current.HasValue) return;
            var actor = _current.Value;
            if (_filter != Filter.All) SetFilter(Filter.All);
            if (!actor.IsSelected) PlayerSelected?.Invoke(actor.ActorId);
            var row = _playerList.Q<Button>($"dm-player-{actor.ActorId}");
            row?.schedule.Execute(() => _panel?.Q<ScrollView>("dm-player-list-scroll")?.ScrollTo(row));
        }

        private void SetFilter(Filter filter)
        {
            _filter = filter;
            _all?.EnableInClassList("dm-filter-active", filter == Filter.All);
            _players?.EnableInClassList("dm-filter-active", filter == Filter.Players);
            _enemies?.EnableInClassList("dm-filter-active", filter == Filter.Enemies);
            _playerList.Clear();
            if (_rows != null)
            {
                foreach (var row in _rows)
                {
                    if (filter == Filter.Players && row.IsEnemy || filter == Filter.Enemies && !row.IsEnemy) continue;
                    _playerList.Add(BuildPlayerRow(row));
                }
            }
            if (_playerList.childCount > 0) return;
            var empty = new Label(filter == Filter.Enemies ? "No enemies yet. Open Enemy tools to add one."
                : filter == Filter.Players ? "No players connected." : "No participants yet.");
            empty.AddToClassList("dm-empty-label");
            _playerList.Add(empty);
        }

        private Button BuildPlayerRow(DmPlayerRowState row)
        {
            ulong actorId = row.ActorId;
            var button = new Button { name = $"dm-player-{actorId}" };
            button.AddToClassList("dm-player-button");
            button.AddToClassList("enc-button");
            button.AddToClassList("enc-help");
            button.tooltip = row.DisplayName;
            button.pickingMode = PickingMode.Position;
            button.focusable = true;
            if (row.IsSelected)
                button.AddToClassList("diegetic-button-selected");

            var rowContainer = new VisualElement();
            rowContainer.AddToClassList("dm-player-row");
            rowContainer.pickingMode = PickingMode.Ignore;

            var nameRow = new VisualElement();
            nameRow.style.flexDirection = FlexDirection.Row;
            nameRow.style.justifyContent = Justify.SpaceBetween;
            nameRow.style.width = Length.Percent(100);
            nameRow.pickingMode = PickingMode.Ignore;

            var nameLabel = new Label(row.DisplayName) { enableRichText = false };
            nameLabel.AddToClassList("dm-player-row-name");
            nameLabel.pickingMode = PickingMode.Ignore;
            nameRow.Add(nameLabel);

            if (row.IsCurrentTurn)
            {
                var turnLabel = new Label("Active turn");
                turnLabel.AddToClassList("dm-player-row-status");
                turnLabel.pickingMode = PickingMode.Ignore;
                nameRow.Add(turnLabel);
            }

            rowContainer.Add(nameRow);

            var track = new VisualElement { pickingMode = PickingMode.Ignore };
            track.AddToClassList("health-track");
            var fill = new VisualElement { pickingMode = PickingMode.Ignore };
            fill.AddToClassList("health-fill");
            fill.style.width = Length.Percent(row.MaxHp > 0 ? 100f * UnityEngine.Mathf.Clamp01((float)row.CurrentHp / row.MaxHp) : 0);
            track.Add(fill);
            rowContainer.Add(track);

            string role = row.IsEnemy ? "Enemy" : "Player";
            string temp = row.TemporaryHp > 0 ? $"   +{row.TemporaryHp} temp" : "";
            var hpLabel = new Label($"{role}   ·   {row.CurrentHp}/{row.MaxHp} HP{temp}");
            hpLabel.AddToClassList("dm-player-row-hp");
            hpLabel.pickingMode = PickingMode.Ignore;
            rowContainer.Add(hpLabel);

            if (!string.IsNullOrEmpty(row.StatusSummary))
            {
                var statusLabel = new Label(row.StatusSummary);
                statusLabel.AddToClassList("dm-status-summary");
                statusLabel.AddToClassList("dm-player-row-status");
                statusLabel.pickingMode = PickingMode.Ignore;
                rowContainer.Add(statusLabel);
            }

            button.Add(rowContainer);
            button.clicked += () => PlayerSelected?.Invoke(actorId);
            return button;
        }

        private static Button WireButton(VisualElement root, string name, Action onClick)
        {
            var button = root.Q<Button>(name);
            if (button != null)
                button.clicked += onClick;

            return button;
        }
    }
}
