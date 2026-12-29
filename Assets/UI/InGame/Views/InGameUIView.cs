using GameCore.UI;
using GameCore.UI.InGame.Services;
using GameCore.UI.InGame.Models;
using GameCore.PlayerData;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GameCore.UI.InGame
{
    /// <summary>
    /// Base view for in-game UI using UI Toolkit.
    /// Intended for diegetic-style HUD elements anchored in the world or screen.
    /// </summary>
    [RequireComponent(typeof(PanelRenderer))]
    public class InGameUIView : MonoBehaviour, IUIView<InGameUIState>
    {
        #region Constants
        private const float PANEL_OFFSCREEN_RIGHT = -568f;
        private const float PANEL_ONSCREEN_RIGHT = 48f;
        private const float VISIBILITY_DISTANCE_THRESHOLD = 100f; // Distance from on-screen position to consider visible
        private const float INSTANT_CLOSE_DISTANCE_THRESHOLD = 50f; // Distance from off-screen to skip animation
        private const float MIN_VISIBILITY_CHANGE_INTERVAL = 0.1f; // Minimum seconds between visibility changes
        private const float SCREEN_EDGE_BUFFER = 5f; // Buffer from screen edges
        #endregion

        #region Serialized Fields
        [Header("Assets")]
        [Tooltip("USS stylesheet for this view. Drag InGameUI.uss here.")]
        [SerializeField] private StyleSheet _inGameStyleSheet;
        #endregion

        #region Private Fields

        private PanelRenderer _panelRenderer;
        private bool _panelReloadRegistered;
        private Coroutine _deferredBindCoroutine;
        private bool _visualTreeBound;
        private VisualElement _root;
        private VisualElement _characterSheetPanel;
        // Component references (SOLID - Single Responsibility)
        private UIAnimationController _animationController;
        private GameLogView _gameLogView;
        private CharacterSheetTabsView _sheetTabs;
        private ButtonNavigationView _buttonNavigationView;
        
        // Animation state
        private bool? _targetVisibilityState = null; // Track what state we're animating to (null = not animating)
        private float _lastVisibilityChangeTime = 0f; // Track when we last changed visibility to prevent rapid toggling

        private Button _moveButton;
        private System.Action _moveButtonClickedHandler;
        private DmPanelView _dmPanelView = new DmPanelView();
        private CharacterSheetCombatSectionView _combatSectionView = new CharacterSheetCombatSectionView();
        private VisualElement _dmHudColumn;
        private VisualElement _controlsCheatsheetPanel;
        private VisualElement _dmControlsCheatsheetPanel;
        private VisualElement _gameLogPanel;
        private Label _encounterTurnLabel;
        private VisualElement _feedback;
        private bool _reserveSheetSpace;
        private bool _playerHudVisible = true;
        private bool _dmHudMode;
        #endregion

        #region Public Properties

        public VisualElement Root => _root;
        private readonly SheetHelpView _sheetHelp = new SheetHelpView();
        public void ResetInspectionDetails() => _sheetHelp.ResetForActor(_root);
        private HudInput _hudInput;
        private ControlTooltip _tooltip;
        public bool IsFieldEditing => _hudInput?.CapturesKeyboard(Time.frameCount) == true;

        private System.Action _confirmInteraction, _cancelInteraction, _holdInteraction;
        public bool InteractionVisible => _root?.Q("interaction-panel")?.style.display.value == DisplayStyle.Flex;

        public void ShowInteraction(string message, System.Action close, string label = null, System.Action use = null,
            System.Action hold = null)
        {
            var panel = _root?.Q("interaction-panel");
            if (panel == null) return;
            _confirmInteraction = use;
            _holdInteraction = hold;
            panel.Q<Button>("interaction-hold").style.display = hold == null ? DisplayStyle.None : DisplayStyle.Flex;
            _cancelInteraction = close;
            var prompt = panel.Q<Label>("interaction-message");
            prompt.enableRichText = false;
            prompt.text = message;
            var button = panel.Q<Button>("interaction-use");
            button.text = label;
            button.style.display = use == null ? DisplayStyle.None : DisplayStyle.Flex;
            panel.style.display = DisplayStyle.Flex;
            panel.BringToFront();
        }

        public void HideInteraction()
        {
            _confirmInteraction = _cancelInteraction = _holdInteraction = null;
            var panel = _root?.Q("interaction-panel");
            if (panel != null) panel.style.display = DisplayStyle.None;
        }

        /// <summary>DM-only player list and encounter controls.</summary>
        public DmPanelView DmPanel => _dmPanelView;

        /// <summary>Shared character sheet combat controls.</summary>
        public CharacterSheetCombatSectionView CombatSection => _combatSectionView;

        /// <summary>
        /// Shows or hides player-only HUD (controls cheatsheet).
        /// Character sheet visibility is driven by model state.
        /// </summary>
        public void SetPlayerHudVisible(bool visible)
        {
            _playerHudVisible = visible;
            if (!visible)
                SetControlsCheatsheetVisible(false);
            else
                SetControlsCheatsheetVisible(true);
        }

        /// <summary>
        /// Enables DM HUD: dm-panel, dm controls cheatsheet; hides player cheatsheet.
        /// </summary>
        public void SetDmHudMode(bool enabled)
        {
            _dmHudMode = enabled;
            SetControlsCheatsheetVisible(!enabled);
            SetDmControlsCheatsheetVisible(enabled);
            SetDmHudColumnVisible(enabled);
        }

        /// <summary>
        /// Checks if the character sheet is currently open/visible.
        /// </summary>
        public bool IsCharacterSheetOpen()
        {
            if (_characterSheetPanel == null)
                return false;

            return _characterSheetPanel.style.display == DisplayStyle.Flex;
        }

        public bool IsEditingSheet => _characterSheetPanel?.ClassListContains("editing-sheet") == true;

        /// <summary>
        /// Checks if the mouse is currently over any visible HUD panel (character sheet, game log,
        /// controls cheatsheet, turn banner, DM panels, etc.).
        /// </summary>
        public bool IsMouseOverUI() =>
            GetMouseScreenPosition() is Vector2 position && BlocksWorldAt(position);

        public bool BlocksWorldAt(Vector2 screenPosition)
        {
            var panel = _root?.panel;
            if (panel == null)
                return false;

            var pickedElement = panel.Pick(HudInput.PanelPosition(panel, screenPosition));
            if (pickedElement == null)
                return false;

            for (VisualElement current = pickedElement; current != null && current != _root; current = current.parent)
            {
                if (IsBlockingHudPanelRoot(current))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Checks if the mouse is currently over the character sheet panel.
        /// Uses multiple detection methods for reliability.
        /// </summary>
        public bool IsMouseOverCharacterSheet()
        {
            // First check if character sheet is open - if not, mouse can't be over it
            if (!IsCharacterSheetOpen())
                return false;

            if (_root == null || _characterSheetPanel == null)
                return false;

            var screenPosition = GetMouseScreenPosition();
            var panel = _root.panel;
            if (!screenPosition.HasValue || panel == null) return false;

            var position = HudInput.PanelPosition(panel, screenPosition.Value);
            return IsMouseOverPanelUsingPick(panel, position) || IsMouseOverPanelUsingBounds(position);
        }

        /// <summary>
        /// Gets the current mouse position in screen coordinates.
        /// </summary>
        private Vector2? GetMouseScreenPosition()
        {
#if ENABLE_INPUT_SYSTEM
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse == null)
                return null;
            return mouse.position.ReadValue();
#else
            return Input.mousePosition;
#endif
        }

        /// <summary>
        /// Checks if mouse is over the character sheet panel using Panel.Pick method.
        /// </summary>
        private bool IsMouseOverPanelUsingPick(IPanel panel, Vector2 panelPosition)
        {
            var pickedElement = panel.Pick(panelPosition);
            if (pickedElement == null)
                return false;

            // Check if the picked element is within the character sheet panel hierarchy
            VisualElement current = pickedElement;
            while (current != null)
            {
                if (current == _characterSheetPanel)
                {
                    // Verify the panel can actually receive events
                    if (current.pickingMode != PickingMode.Ignore && 
                        current.enabledInHierarchy &&
                        current.resolvedStyle.display == DisplayStyle.Flex)
                    {
                        return true;
                    }
                }
                current = current.parent;
            }

            return false;
        }

        /// <summary>
        /// Checks if mouse is over the character sheet panel using bounds checking.
        /// </summary>
        private bool IsMouseOverPanelUsingBounds(Vector2? panelSpacePos)
        {
            if (!panelSpacePos.HasValue || _characterSheetPanel == null)
                return false;

            Rect panelRect = _characterSheetPanel.worldBound;
            
            if (panelRect.Contains(panelSpacePos.Value))
            {
                // Additional check: verify the element is actually visible and enabled
                if (_characterSheetPanel.resolvedStyle.display == DisplayStyle.Flex &&
                    _characterSheetPanel.enabledInHierarchy &&
                    _characterSheetPanel.pickingMode != PickingMode.Ignore)
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsBlockingHudPanelRoot(VisualElement element)
        {
            if (element == null
                || element.pickingMode == PickingMode.Ignore
                || !element.enabledInHierarchy
                || element.resolvedStyle.display != DisplayStyle.Flex)
            {
                return false;
            }

            if (element.name == "interaction-panel")
                return true;

            if (_characterSheetPanel != null && element == _characterSheetPanel)
                return IsCharacterSheetOpen();

            if (_gameLogPanel != null && element == _gameLogPanel)
                return true;

            if (_controlsCheatsheetPanel != null && element == _controlsCheatsheetPanel)
                return true;

            if (_dmHudColumn != null && element == _dmHudColumn)
                return true;

            if (_dmControlsCheatsheetPanel != null && element == _dmControlsCheatsheetPanel)
                return true;

            if (_encounterTurnLabel != null && element == _encounterTurnLabel)
                return true;

            return false;
        }
        #endregion

        #region Events
        /// <summary>
        /// Fired when a tab button is clicked. Parameter is the tab index.
        /// </summary>
        public event System.Action<int> TabClicked;

        /// <summary>
        /// Fired when an ability score button is clicked. Parameter is the ability name (e.g., "STR", "DEX").
        /// </summary>
        public event System.Action<string> AbilityScoreClicked;

        /// <summary>
        /// Fired when a skill button is clicked. Parameter is the skill name (e.g., "Acrobatics", "Athletics").
        /// </summary>
        public event System.Action<string> SkillClicked;

        /// <summary>
        /// Fired when an action button is clicked. Parameter is the action name (e.g., "Attack", "Dash").
        /// </summary>
        public event System.Action<string> ActionClicked;

        /// <summary>
        /// Fired when an attack button is clicked. Parameter is the attack name (e.g., "Longsword", "Shortbow").
        /// </summary>
        public event System.Action<string> AttackClicked;

        /// <summary>
        /// Records a resource use or a DM refund without applying the feature effect.
        /// </summary>
        public event System.Action<LimitedFeature, bool, int> FeatureClicked;
        public event System.Action CureRequested;
        public event System.Action AllyCureRequested;
        public event System.Action HealingWordRequested;
        public event System.Action MagicMissileRequested;
        public event System.Action GuidingBoltRequested;
        public event System.Action InflictWoundsRequested;
        public event System.Action SpareTheDyingRequested;

        /// <summary>
        /// Requests an adjudicated short or long rest.
        /// </summary>
        public event System.Action<RestKind> RestClicked;

        /// <summary>
        /// Fired when the clear log button is clicked.
        /// </summary>
        public event System.Action ClearLogClicked;

        /// <summary>
        /// Fired when a log entry delete button is clicked. Parameter is the log entry card element.
        /// </summary>
        public event System.Action<VisualElement> LogEntryDeleteClicked;

        /// <summary>
        /// Fired when the Move button is clicked.
        /// </summary>
        public event System.Action MoveButtonClicked;

        /// <summary>Fired after the UXML visual tree is bound (including deferred PanelRenderer loads).</summary>
        public event System.Action VisualTreeBound;

        public event System.Action<int> CombatHitPointsAdjusted;
        public event System.Action<int> CombatTemporaryHitPointsAdjusted;
        public event System.Action<int, int> CombatDeathSavesChanged;
        public event System.Action CombatDeathSavesReset;
        public event System.Action CombatDeathSaveRolled;
        public event System.Action CombatStabilized;
        public event System.Action CombatRevived;
        public event System.Action<string> CombatConditionToggled;
        public event System.Action<string> ItemUseRequested;
        public event System.Action<bool> CombatInspirationChanged;
        public event System.Action<int> CombatExhaustionAdjusted;
        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            _panelRenderer = GetComponent<PanelRenderer>();
        }

        private void OnEnable()
        {
            if (_panelRenderer == null)
            {
                _panelRenderer = GetComponent<PanelRenderer>();
            }

            EnsurePanelReloadSubscription();
            if (_panelRenderer != null)
            {
                ((IPanelComponent)_panelRenderer).PerformUpdate();
            }

            TrySyncRootFromPanel();
            TryBindVisualTree();
            ScheduleDeferredBindIfNeeded();
            Show();
        }

        private void OnDisable()
        {
            if (_deferredBindCoroutine != null)
            {
                StopCoroutine(_deferredBindCoroutine);
                _deferredBindCoroutine = null;
            }

            ReleasePanelReloadSubscription();

            TeardownBoundVisualTree();
            _sheetHelp.Close();
            _root = null;
            Hide();
        }

        private void OnPanelUiReload(PanelRenderer _, VisualElement root, int version)
        {
            // PanelRenderer replaces the visual tree; cached elements become invalid but
            // TryBindVisualTree() no-ops while _visualTreeBound is true — tear down first.
            TeardownBoundVisualTree();
            _root = root;
            TryBindVisualTree();
            if (isActiveAndEnabled)
            {
                Show();
                ScheduleDeferredBindIfNeeded();
            }
        }

        private void EnsurePanelReloadSubscription()
        {
            if (_panelRenderer == null || _panelReloadRegistered)
            {
                return;
            }

            _panelRenderer.RegisterUIReloadCallback(OnPanelUiReload);
            _panelReloadRegistered = true;
        }

        private void ReleasePanelReloadSubscription()
        {
            if (_panelRenderer == null || !_panelReloadRegistered)
            {
                return;
            }

            _panelRenderer.UnregisterUIReloadCallback(OnPanelUiReload);
            _panelReloadRegistered = false;
        }

        /// <summary>
        /// Clears Toolkit subscriptions and element caches so <see cref="TryBindVisualTree"/> can run again.
        /// Uses try/catch around unsubscriptions because elements may already be disposed after a panel reload.
        /// </summary>
        private void TeardownBoundVisualTree()
        {
            _hudInput?.Dispose();
            _hudInput = null;
            _tooltip?.Dispose();
            _tooltip = null;
            if (_animationController == null)
                _animationController = GetComponent<UIAnimationController>();
            _animationController?.StopAllAnimations();
            _targetVisibilityState = null;

            DetachMoveButton();

            _sheetTabs?.Dispose();
            _sheetTabs = null;
            _buttonNavigationView = null;
            _feedback?.parent?.UnregisterCallback<GeometryChangedEvent>(OnHudGeometryChanged);
            _controlsCheatsheetPanel?.UnregisterCallback<GeometryChangedEvent>(OnHudGeometryChanged);
            _dmHudColumn?.UnregisterCallback<GeometryChangedEvent>(OnHudGeometryChanged);
            _characterSheetPanel = null;
            _controlsCheatsheetPanel = null;
            _dmHudColumn = null;
            _dmControlsCheatsheetPanel = null;
            _gameLogPanel = null;
            HideAttackResult();
            _feedback = null;
            _reserveSheetSpace = false;
            _encounterTurnLabel = null;
            _targetVisibilityState = null;
            _combatSectionView.Reset();
            _dmPanelView.Reset();
            _visualTreeBound = false;
        }

        private void DetachMoveButton()
        {
            if (_moveButton != null && _moveButtonClickedHandler != null)
            {
                try
                {
                    _moveButton.clicked -= _moveButtonClickedHandler;
                }
                catch
                {
                }
            }

            _moveButton = null;
            _moveButtonClickedHandler = null;
        }

        private static bool IsElementUnderRoot(VisualElement element, VisualElement root)
        {
            if (element == null || root == null)
                return false;

            try
            {
                for (VisualElement p = element; p != null; p = p.hierarchy.parent)
                {
                    if (p == root)
                        return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Ensures cached elements match the current <see cref="_root"/>; rebinds after a tree reload or missed callback.
        /// </summary>
        private bool EnsureVisualTreeReadyForUpdate()
        {
            TrySyncRootFromPanel();
            if (_root == null && _panelRenderer != null)
            {
                _root = PanelRendererUtility.TryGetRootVisualElement(_panelRenderer);
            }

            bool treeSwapped = _visualTreeBound
                && _root != null
                && _characterSheetPanel != null
                && !IsElementUnderRoot(_characterSheetPanel, _root);

            if (treeSwapped)
            {
                TeardownBoundVisualTree();
                _root = _panelRenderer != null
                    ? PanelRendererUtility.TryGetRootVisualElement(_panelRenderer)
                    : null;
            }

            if (!_visualTreeBound && _root != null)
            {
                TryBindVisualTree();
            }

            if (!_visualTreeBound)
            {
                ScheduleDeferredBindIfNeeded();
                return false;
            }

            return _characterSheetPanel != null;
        }

        private void TrySyncRootFromPanel()
        {
            if (_root != null || _panelRenderer == null)
            {
                return;
            }

            _root = PanelRendererUtility.TryGetRootVisualElement(_panelRenderer);
        }

        private void ScheduleDeferredBindIfNeeded()
        {
            if (_visualTreeBound || !isActiveAndEnabled)
            {
                return;
            }

            if (_deferredBindCoroutine != null)
            {
                StopCoroutine(_deferredBindCoroutine);
            }

            _deferredBindCoroutine = StartCoroutine(CoDeferredBindPanelTree());
        }

        private IEnumerator CoDeferredBindPanelTree()
        {
            try
            {
                for (int i = 0; i < 24; i++)
                {
                    if (_visualTreeBound)
                    {
                        yield break;
                    }

                    TrySyncRootFromPanel();
                    TryBindVisualTree();
                    if (_visualTreeBound)
                    {
                        yield break;
                    }

                    yield return null;
                }
            }
            finally
            {
                _deferredBindCoroutine = null;
            }
        }

        private void TryBindVisualTree()
        {
            if (_visualTreeBound || _root == null)
            {
                return;
            }

            _visualTreeBound = true;
            _hudInput = new HudInput(_root);
            _tooltip = new ControlTooltip(_root);

            // Configure root element for input
            _root.pickingMode = PickingMode.Position;
            _root.focusable = true;

            if (_root.resolvedStyle.display == DisplayStyle.None)
            {
                Debug.LogWarning("InGameUIView: Root element has display: none! UI won't be visible or interactive.");
            }

            // Add style sheet if assigned
            if (_inGameStyleSheet != null && !_root.styleSheets.Contains(_inGameStyleSheet))
            {
                _root.styleSheets.Add(_inGameStyleSheet);
            }

            _dmPanelView.Initialize(_root);
            _combatSectionView.Initialize(_root);
            WireCombatSectionEvents();

            _dmHudColumn = _root.Q<VisualElement>("dm-hud-column");
            _controlsCheatsheetPanel = _root.Q<VisualElement>("controls-cheatsheet-panel");
            _dmControlsCheatsheetPanel = _root.Q<VisualElement>("dm-controls-cheatsheet-panel");
            _gameLogPanel = _root.Q<VisualElement>("game-log-panel");
            _encounterTurnLabel = _root.Q<Label>("encounter-turn-label");
            _feedback = _root.Q(className: "combat-feedback");
            _feedback?.parent?.RegisterCallback<GeometryChangedEvent>(OnHudGeometryChanged);
            _controlsCheatsheetPanel?.RegisterCallback<GeometryChangedEvent>(OnHudGeometryChanged);
            _dmHudColumn?.RegisterCallback<GeometryChangedEvent>(OnHudGeometryChanged);
            if (_dmHudMode)
            {
                SetControlsCheatsheetVisible(false);
                SetDmControlsCheatsheetVisible(true);
            }
            else if (!_playerHudVisible)
            {
                SetControlsCheatsheetVisible(false);
            }

            _characterSheetPanel = _root.Q<VisualElement>("character-sheet-panel");

            // Ensure character sheet panel can receive pointer events
            // Only apply runtime positioning/hiding when in play mode (not in editor preview)
            if (_characterSheetPanel != null)
            {
                _characterSheetPanel.pickingMode = PickingMode.Position;
                
                // Only hide and position off-screen during play mode
                // In editor/preview, panels remain visible with default positioning from USS
                if (Application.isPlaying)
                {
                    _characterSheetPanel.style.display = DisplayStyle.None;
                    _characterSheetPanel.style.right = PANEL_OFFSCREEN_RIGHT;
                    _characterSheetPanel.SetEnabled(false);
                    _characterSheetPanel.AddToClassList("runtime-hidden");
                }
            }

            _sheetTabs = new CharacterSheetTabsView(_root, index => TabClicked?.Invoke(index));
            SheetAbilitiesView.Build(_root, code => AbilityScoreClicked?.Invoke(code), _sheetHelp);

            _sheetHelp.BindSectionHints(_root);
            SheetSkillsView.Build(_root, skill => SkillClicked?.Invoke(skill), _sheetHelp);
            WireButtons("overview-skills", () => TabClicked?.Invoke(1));

            WireButtons("cast-cure", () => CureRequested?.Invoke());
            WireButtons("cast-fire", () => ActionClicked?.Invoke(GameCore.Combat.Definitions.RangedAttack.FireBolt.AttackId));
            WireButtons("cast-chill-touch", () => ActionClicked?.Invoke(GameCore.Combat.Definitions.RangedAttack.ChillTouch.AttackId));
            WireButtons("cast-ray-of-frost", () => ActionClicked?.Invoke(GameCore.Combat.Definitions.RangedAttack.RayOfFrost.AttackId));
            WireButtons("cast-ally", () => AllyCureRequested?.Invoke());
            WireButtons("cast-healing-word", () => HealingWordRequested?.Invoke());
            WireButtons("cast-magic-missile", () => MagicMissileRequested?.Invoke());
            WireButtons("cast-guiding-bolt", () => GuidingBoltRequested?.Invoke());
            WireButtons("cast-inflict-wounds", () => InflictWoundsRequested?.Invoke());
            WireButtons("cast-spare-the-dying", () => SpareTheDyingRequested?.Invoke());
            WireButtons("interaction-use", () => _confirmInteraction?.Invoke());
            WireButtons("interaction-hold", () => _holdInteraction?.Invoke());
            WireButtons("interaction-cancel", () => _cancelInteraction?.Invoke());
            WireButtons("overview-actions", () => TabClicked?.Invoke(2));
            WireButtons("ac-container", () => CharacterSheetHeaderView.ToggleArmor(_root));
            SheetActionsView.Build(_root, action => ActionClicked?.Invoke(action), weapon => AttackClicked?.Invoke(weapon), _sheetHelp);

            // Wire up rest buttons
            WireButtons("short-rest-recharge", () => RestClicked?.Invoke(RestKind.ShortRest));
            WireButtons("short-rest-button", () => RestClicked?.Invoke(RestKind.SpendHitDie));
            foreach (var toggle in _root.Query<Toggle>("rest-provisions").ToList())
                toggle.RegisterValueChangedCallback(evt => SetRestProvisions(evt.newValue));
            foreach (var button in _root.Query<Button>("long-rest-button").ToList())
            {
                button.clicked += () =>
                {
                    var provisions = button.parent.Q<Toggle>("rest-provisions");
                    RestClicked?.Invoke(provisions?.value == true ? RestKind.LongRestWithFoodAndWater : RestKind.LongRest);
                    SetRestProvisions(false);
                };
            }

            // Game log view handles its own clear button wiring

            // Wire up Move button
            DetachMoveButton();
            _moveButton = _root.Q<Button>("move-button");
            if (_moveButton != null)
            {
                _moveButton.pickingMode = PickingMode.Position;
                _moveButtonClickedHandler = () => MoveButtonClicked?.Invoke();
                _moveButton.clicked += _moveButtonClickedHandler;
            }

            // Initialize component references (SOLID - Single Responsibility)
            // Must be called after tabs and buttons are initialized
            InitializeComponents();

            // Ensure all buttons in the character sheet can receive pointer events
            EnablePickingOnAllButtons(_root);

            // Start with character sheet hidden by default and positioned off-screen (only in play mode)
            if (_characterSheetPanel != null && Application.isPlaying)
            {
                _characterSheetPanel.style.display = DisplayStyle.None;
                _characterSheetPanel.style.right = PANEL_OFFSCREEN_RIGHT;
                _characterSheetPanel.SetEnabled(false);
                _characterSheetPanel.pickingMode = PickingMode.Ignore;
                _characterSheetPanel.AddToClassList("runtime-hidden");
            }

            VisualTreeBound?.Invoke();
        }

        /// <summary>
        /// Initializes component references following SOLID principles.
        /// </summary>
        private void InitializeComponents()
        {
            // Initialize animation controller
                _animationController = GetComponent<UIAnimationController>();
                if (_animationController == null)
                {
                    _animationController = gameObject.AddComponent<UIAnimationController>();
                }

            // Initialize game log view
            _gameLogView = GetComponent<GameLogView>();
            if (_gameLogView == null)
            {
                _gameLogView = gameObject.AddComponent<GameLogView>();
            }
            _gameLogView.Initialize(_root, _animationController);
            _gameLogView.LogEntryDeleteClicked += (entryCard) => LogEntryDeleteClicked?.Invoke(entryCard);
            _gameLogView.ClearLogClicked += () => ClearLogClicked?.Invoke();

            // Initialize button navigation view
            _buttonNavigationView = new ButtonNavigationView();
            _buttonNavigationView.Initialize(_root, _sheetTabs);
        }
        #endregion

        public void Initialize()
        {
            if (_panelRenderer == null)
            {
                _panelRenderer = GetComponent<PanelRenderer>();
            }

            if (_panelRenderer == null)
            {
                Debug.LogError("InGameUIView: PanelRenderer is missing.");
                return;
            }

            EnsurePanelReloadSubscription();
            ((IPanelComponent)_panelRenderer).PerformUpdate();
            TrySyncRootFromPanel();
            TryBindVisualTree();
            ScheduleDeferredBindIfNeeded();
        }

        #region IUIView Implementation

        /// <summary>
        /// Recursively enables picking mode on all interactive elements.
        /// </summary>
        private static void EnablePickingOnAllButtons(VisualElement element)
        {
            if (element == null)
                return;

            // Enable picking for interactive elements
            if (IsInteractiveElement(element))
            {
                element.pickingMode = PickingMode.Position;
            }

            // Recursively process children
            foreach (var child in element.Children())
            {
                EnablePickingOnAllButtons(child);
            }
        }

        /// <summary>
        /// Checks if an element is an interactive UI element that should receive pointer events.
        /// </summary>
        private static bool IsInteractiveElement(VisualElement element)
        {
            return element is Button 
                || element is Toggle 
                || element is TextField
                || element is IntegerField
                || element is Slider
                || element is ScrollView;
        }

        public void Show()
        {
            if (_root != null)
            {
                _root.style.display = DisplayStyle.Flex;
                _root.SetEnabled(true);
                _root.pickingMode = PickingMode.Position;
            }
        }

        public void Hide()
        {
            if (_root != null)
            {
                _root.style.display = DisplayStyle.None;
                _root.SetEnabled(false);
            }
        }
        #endregion

        #region View Updates

        /// <summary>
        /// Update the view based on the latest model state.
        /// </summary>
        /// <param name="state">Snapshot of the in-game UI state.</param>
        public void UpdateView(InGameUIState state)
        {
            if (!EnsureVisualTreeReadyForUpdate())
            {
                return;
            }

            if (!_playerHudVisible && !_dmHudMode)
                return;

            // If we're already animating to the target state, don't re-trigger
            // This prevents closing during opening animation
            if (_targetVisibilityState.HasValue && _targetVisibilityState.Value == state.IsCharacterSheetOpen)
            {
                // Already animating to this state, just update tab
                SetCharacterSheetTab(state.CharacterSheetTabIndex);
                return;
            }
            
            // If we're animating toward visible, consider it visible to prevent auto-closing
            bool currentlyVisible = false;
            if (_characterSheetPanel != null)
            {
                // If animating toward visible, treat as visible
                if (_targetVisibilityState == true)
                {
                    currentlyVisible = true;
                }
                else
                {
                    bool isDisplayed = _characterSheetPanel.resolvedStyle.display == DisplayStyle.Flex;
                    if (isDisplayed)
                    {
                        // Check if panel is actually on-screen (within reasonable distance of on-screen position)
                        float currentRight = _characterSheetPanel.resolvedStyle.right;
                        if (!float.IsNaN(currentRight))
                        {
                            // Consider visible if within 100px of on-screen position (accounts for animation)
                            float distanceFromOnScreen = Mathf.Abs(currentRight - PANEL_ONSCREEN_RIGHT);
                            currentlyVisible = distanceFromOnScreen < 100f;
                        }
                        else
                        {
                            // If position is invalid but displayed, check style property as fallback
                            float styleRight = _characterSheetPanel.style.right.value.value;
                            if (!float.IsNaN(styleRight))
                            {
                                float distanceFromOnScreen = Mathf.Abs(styleRight - PANEL_ONSCREEN_RIGHT);
                                currentlyVisible = distanceFromOnScreen < 100f;
                            }
                            else
                            {
                                // If both are invalid but displayed, assume it's visible (might be initializing)
                                currentlyVisible = true;
                            }
                        }
                    }
                }
            }
            
            // Only update visibility if the state actually changed
            // AND we're not already animating to that state
            // AND enough time has passed since last change (prevents rapid toggling)
            if (state.IsCharacterSheetOpen != currentlyVisible)
            {
                float timeSinceLastChange = Time.time - _lastVisibilityChangeTime;
                // Don't close if we're currently animating toward visible
                // Also prevent rapid toggling (wait at least 0.1 seconds between changes)
                bool shouldUpdate = !(state.IsCharacterSheetOpen == false && _targetVisibilityState == true);
                shouldUpdate = shouldUpdate && (timeSinceLastChange > 0.1f || _targetVisibilityState == null);
                
                if (shouldUpdate)
                {
                    SetCharacterSheetVisible(state.IsCharacterSheetOpen);
                    _lastVisibilityChangeTime = Time.time;
                }
            }
            
            // Always update tab (no animation needed)
            SetCharacterSheetTab(state.CharacterSheetTabIndex);
        }

        public void SetCharacterSheetVisible(bool isVisible)
        {
            if (!isVisible) _tooltip?.Hide();
            if (_characterSheetPanel == null)
            {
                Debug.LogWarning("InGameUIView: Character sheet panel is null!");
                return;
            }

            _reserveSheetSpace = isVisible;
            LayoutCombatNotices();

            // Stop any ongoing animation and capture current position
            float currentRight = GetCurrentPanelPosition(_characterSheetPanel, isVisible);
            if (_animationController != null)
            {
                _animationController.StopCurrentAnimation();
                _targetVisibilityState = null;
                currentRight = GetPanelRightPosition(_characterSheetPanel);
                if (float.IsNaN(currentRight))
                {
                    currentRight = isVisible ? PANEL_OFFSCREEN_RIGHT : PANEL_ONSCREEN_RIGHT;
                }
            }

            if (isVisible)
            {
                _targetVisibilityState = true;
                
                // Remove runtime-hidden class and show panel
                _characterSheetPanel.RemoveFromClassList("runtime-hidden");
                _characterSheetPanel.style.display = DisplayStyle.Flex;
                _characterSheetPanel.SetEnabled(true);
                _characterSheetPanel.pickingMode = PickingMode.Position;
                _characterSheetPanel.style.right = currentRight;
                _characterSheetPanel.MarkDirtyRepaint();
                
                EnablePickingOnAllButtons(_characterSheetPanel);
                ClampCharacterSheetToScreen();

                // Show game log panel using GameLogView
                _gameLogView?.SetVisible(true, PANEL_OFFSCREEN_RIGHT, PANEL_ONSCREEN_RIGHT);
                
                // Animate character sheet slide in
                if (_animationController != null)
                {
                    _animationController.AnimateSlideIn(_characterSheetPanel, currentRight, PANEL_ONSCREEN_RIGHT, () =>
                    {
                        _targetVisibilityState = null;
                    });
                }
            }
            else
            {
                _targetVisibilityState = false;
                
                if (_sheetTabs != null) ClearButtonSelection(_sheetTabs.ActiveIndex);
                // Hide game log panel
                _gameLogView?.SetVisible(false, PANEL_OFFSCREEN_RIGHT, PANEL_ONSCREEN_RIGHT);
                
                float distanceToOffScreen = Mathf.Abs(currentRight - PANEL_OFFSCREEN_RIGHT);
                bool shouldAnimate = distanceToOffScreen > INSTANT_CLOSE_DISTANCE_THRESHOLD;
                
                if (shouldAnimate && _animationController != null)
                {
                    _animationController.AnimateSlideOut(_characterSheetPanel, currentRight, PANEL_OFFSCREEN_RIGHT, () =>
                    {
                        _characterSheetPanel.AddToClassList("runtime-hidden");
                        _characterSheetPanel.style.display = DisplayStyle.None;
                        _characterSheetPanel.SetEnabled(false);
                        _characterSheetPanel.pickingMode = PickingMode.Ignore;
                        _targetVisibilityState = null;
                    });
                }
                else
                {
                    _characterSheetPanel.AddToClassList("runtime-hidden");
                    _characterSheetPanel.style.right = PANEL_OFFSCREEN_RIGHT;
                    _characterSheetPanel.style.display = DisplayStyle.None;
                    _characterSheetPanel.SetEnabled(false);
                    _characterSheetPanel.pickingMode = PickingMode.Ignore;
                    _targetVisibilityState = null;
                }
            }
        }

        /// <summary>
        /// Gets the right position of a panel, with fallback to style property if resolvedStyle is invalid.
        /// </summary>
        private float GetPanelRightPosition(VisualElement panel)
        {
            float position = panel.resolvedStyle.right;
            if (float.IsNaN(position))
        {
                position = panel.style.right.value.value;
            }
            return position;
        }

        /// <summary>
        /// Gets the current panel position, with appropriate defaults based on visibility state.
        /// </summary>
        private float GetCurrentPanelPosition(VisualElement panel, bool targetVisible)
        {
            if (panel.resolvedStyle.display == DisplayStyle.Flex)
            {
                float position = GetPanelRightPosition(panel);
                if (!float.IsNaN(position))
                {
                    return position;
            }
            }
            // Default based on target state
            return targetVisible ? PANEL_OFFSCREEN_RIGHT : PANEL_ONSCREEN_RIGHT;
        }


        public void SetCharacterSheetTab(int tabIndex)
        {
            if (_sheetTabs == null || _sheetTabs.ActiveIndex == tabIndex) return;
            _tooltip?.Hide();
            ClearButtonSelection(_sheetTabs.ActiveIndex);
            _sheetTabs.Show(tabIndex);
        }
        #endregion


        #region Button Wiring

        /// <summary>
        /// Wires up all buttons with the given name across all tabs.
        /// Follows DRY principle by centralizing the common wiring pattern.
        /// </summary>
        /// <param name="buttonName">The name of the buttons to wire up.</param>
        /// <param name="onClick">The action to invoke when any of the buttons is clicked.</param>
        private void WireButtons(string buttonName, System.Action onClick)
        {
            var buttons = _root.Query<Button>(buttonName).ToList();
                foreach (var button in buttons)
                {
                if (button != null)
                {
                    button.pickingMode = PickingMode.Position;
                    button.clicked += onClick;
                }
            }
        }

        private Button _packAdd;
        private System.Action<string, int> _changeStack;

        public void ResetPackEntry()
        {
            _root?.Q<TextField>("pack-name")?.SetValueWithoutNotify("");
            _root?.Q<IntegerField>("pack-quantity")?.SetValueWithoutNotify(1);
        }

        private void AddStack()
        {
            int amount = _root.Q<IntegerField>("pack-quantity").value;
            _changeStack?.Invoke(_root.Q<TextField>("pack-name").value, System.Math.Max(0, amount));
        }

        public void BindInventory(System.Collections.Generic.List<SheetItem> items, bool editable, bool saving, string message,
            System.Action<string, int> change, System.Action<string, bool> equip, System.Action<string> drop = null)
        {
            var add = _root?.Q<Button>("pack-add");
            if (add == null) return;
            if (_packAdd != add)
            {
                if (_packAdd != null) _packAdd.clicked -= AddStack;
                _packAdd = add;
                _packAdd.clicked += AddStack;
                _root.Q<TextField>("pack-name").textEdition.placeholder = "Item name";
            }
            _changeStack = change;
            var worn = items?.Where(item => item.CanEquip && item.equipped).Select(item => item.name).ToArray();
            _root.Q("pack-entry").SetEnabled(editable && !saving);
            _root.Q<Label>("pack-status").text = saving ? "Saving…" :
                !string.IsNullOrEmpty(message) ? message : !editable ? "Read only" :
                worn != null && worn.Length > 0 ? "Equipped " + string.Join(", ", worn) :
                "Equip a weapon, shield or casting focus.";
            SheetInventoryView.Bind(_root, items, (row, item) =>
            {
                if (item.CanEquip)
                {
                    var toggle = new Button(() => equip(item.name, !item.equipped))
                        { name = "pack-equip", text = item.equipped ? "Unequip" : "Equip" };
                    toggle.SetEnabled(editable && !saving);
                    row.Add(toggle);
                }
                if (drop != null && GameCore.Interaction.WeaponTransfer.Supported(item))
                {
                    var release = new Button(() => drop(item.name)) { name = "pack-drop", text = "Drop" };
                    release.SetEnabled(editable && !saving);
                    row.Add(release);
                }
                if (string.Equals(item.name, PotionOfHealingRules.ItemName, System.StringComparison.OrdinalIgnoreCase))
                {
                    var usePotion = new Button(() => ItemUseRequested?.Invoke(item.name))
                        { name = "pack-use", text = "Use" };
                    usePotion.SetEnabled(editable && !saving);
                    row.Add(usePotion);
                }
                var minus = new Button(() => change(item.name, -1)) { text = "−", name = "pack-minus" };
                var plus = new Button(() => change(item.name, 1)) { text = "+", name = "pack-plus" };
                minus.SetEnabled(editable && !saving);
                plus.SetEnabled(editable && !saving && item.quantity < 999);
                row.Add(minus);
                row.Add(plus);
            });
        }

        public void BindFireBolt(int dice, bool available)
        {
            var card = _root?.Q("fire-bolt");
            if (card == null) return;
            card.style.display = dice > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            card.Q<Label>("fire-detail").text = $"{dice}d10 fire · 120 ft · Cantrip · 1 action";
            card.Q<Button>("cast-fire").SetEnabled(available);
        }

        public void BindChillTouch(int dice, bool available)
        {
            var card = _root?.Q("chill-touch");
            if (card == null) return;
            card.style.display = dice > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            card.Q<Label>("chill-touch-detail").text =
                $"{dice}d8 necrotic · 120 ft · Cantrip · 1 action · Attack roll";
            card.Q<Button>("cast-chill-touch").SetEnabled(available);
        }

        public void BindRayOfFrost(int dice, bool available)
        {
            var card = _root?.Q("ray-of-frost");
            if (card == null) return;
            card.style.display = dice > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            card.Q<Label>("ray-of-frost-detail").text =
                $"{dice}d8 cold · 60 ft · Cantrip · 1 action · Attack roll · Speed rider unsupported";
            card.Q<Button>("cast-ray-of-frost").SetEnabled(available);
        }

        public void BindCureWounds(int maximum, int spent, int modifier, string blocked, bool wounded)
        {
            if (_root == null) return;
            string summary = maximum == 0 ? "No tracked spell slots" :
                $"Level 1    {System.Math.Max(0, maximum - spent)} / {maximum} available   ·   Long rest";
            foreach (var label in _root.Query<Label>("slot-summary").ToList())
                label.text = summary;
            var card = _root.Q("cure-wounds");
            if (card == null) return;
            card.style.display = maximum > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            if (maximum == 0) return;
            card.Q<Label>("cure-detail").text = $"Heal 1d8 {modifier:+0;-0;+0} HP   ·   1 action";
            card.Q<Label>("cure-status").text = blocked ?? "Uses one level 1 slot";
            card.Q<Button>("cast-cure").SetEnabled(blocked == null && wounded);
            card.Q<Button>("cast-ally").SetEnabled(blocked == null);
        }

        public void BindHealingWord(int maximum, int spent, int modifier, string blocked)
        {
            if (_root == null) return;
            var card = _root.Q("healing-word");
            if (card == null) return;
            card.style.display = maximum > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            if (maximum == 0) return;
            card.Q<Label>("healing-word-detail").text = $"Heal 1d4 {modifier:+0;-0;+0} HP · 60 ft · Bonus action";
            card.Q<Label>("healing-word-status").text = blocked ?? "Uses one level 1 slot";
            card.Q<Button>("cast-healing-word").SetEnabled(blocked == null);
        }

        public void BindMagicMissile(int maximum, int spent, string blocked)
        {
            if (_root == null) return;
            var card = _root.Q("magic-missile");
            if (card == null) return;
            card.style.display = maximum > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            if (maximum == 0) return;
            card.Q<Label>("magic-missile-detail").text = "3d4 + 3 force · 120 ft · 1 action";
            card.Q<Label>("magic-missile-status").text = blocked ?? "Uses one level 1 slot · No attack roll";
            card.Q<Button>("cast-magic-missile").SetEnabled(blocked == null);
        }

        public void BindGuidingBolt(int maximum, int spent, int attackBonus, string blocked)
        {
            if (_root == null) return;
            var card = _root.Q("guiding-bolt");
            if (card == null) return;
            card.style.display = maximum > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            if (maximum == 0) return;
            card.Q<Label>("guiding-bolt-detail").text =
                $"4d6 radiant · 120 ft · 1 action · Attack {attackBonus:+0;-0;+0}";
            card.Q<Label>("guiding-bolt-status").text = blocked ?? "Uses one level 1 slot · Attack roll";
            card.Q<Button>("cast-guiding-bolt").SetEnabled(blocked == null);
        }

        public void BindInflictWounds(int maximum, int spent, int attackBonus, string blocked)
        {
            if (_root == null) return;
            var card = _root.Q("inflict-wounds");
            if (card == null) return;
            card.style.display = maximum > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            if (maximum == 0) return;
            card.Q<Label>("inflict-wounds-detail").text =
                $"3d10 necrotic · 5 ft · 1 action · Attack {attackBonus:+0;-0;+0}";
            card.Q<Label>("inflict-wounds-status").text = blocked ?? "Uses one level 1 slot · Attack roll";
            card.Q<Button>("cast-inflict-wounds").SetEnabled(blocked == null);
        }

        public void BindSpareTheDying(bool available, string blocked)
        {
            if (_root == null) return;
            var card = _root.Q("spare-the-dying");
            if (card == null) return;
            card.style.display = available ? DisplayStyle.Flex : DisplayStyle.None;
            if (!available) return;
            card.Q<Label>("spare-the-dying-detail").text =
                "Stabilize a dying ally · 5 ft · Cantrip · 1 action";
            card.Q<Label>("spare-the-dying-status").text = blocked ?? "No slot · No attack roll";
            card.Q<Button>("cast-spare-the-dying").SetEnabled(blocked == null);
        }

        public void BindFeatureUses(IEnumerable<FeaturePool> pools, FeatureUses uses, bool canSpend, bool dm, DnD5eCharacterData sheet = null)
        {
            if (_root == null) return;
            void Request(LimitedFeature id, bool refund, int count) => FeatureClicked?.Invoke(id, refund, count);
            bool offered = uses.Endurance == EnduranceState.Offered;
            var death = _root.Q("charsheet-death-card");
            death?.Q("use-endurance")?.RemoveFromHierarchy();
            if (offered && death != null)
            {
                var use = new Button(() => Request(LimitedFeature.RelentlessEndurance, false, 1))
                {
                    name = "use-endurance", text = "Use Relentless Endurance · Stay at 1 HP"
                };
                use.AddToClassList("enc-button");
                use.AddToClassList("enc-primary");
                death.Insert(0, use);
            }

            var bonus = _root.Q("bonus-features");
            if (bonus != null)
            {
                bonus.Clear();
                foreach (var pool in pools)
                    if (pool.Id is LimitedFeature.SecondWind or LimitedFeature.BardicInspiration or LimitedFeature.AdrenalineRush)
                        bonus.Add(new FeaturePoolView(pool, uses.Spent(pool.Id), canSpend, dm, Request));
            }
            foreach (var list in _root.Query<VisualElement>("features-list").ToList())
            {
                list.Clear();
                foreach (var pool in pools)
                {
                    bool enabled = pool.Id == LimitedFeature.RelentlessEndurance ? offered : canSpend;
                    list.Add(new FeaturePoolView(pool, uses.Spent(pool.Id), enabled, dm, Request));
                }
                var note = new Label(list.childCount == 0 ? "No tracked uses for this character." :
                    "Track uses here. Resolve effects at the table.");
                note.AddToClassList("feature-detail");
                list.Add(note);
                foreach (var feature in sheet?.authoredFeatures ?? new List<SheetFeature>()) AddAuthoredFeature(list, feature);
                foreach (var trait in sheet?.authoredTraits ?? new List<SheetFeature>()) AddAuthoredFeature(list, trait);
            }
        }

        private static void AddAuthoredFeature(VisualElement list, SheetFeature feature)
        {
            if (feature == null || string.IsNullOrWhiteSpace(feature.name)) return;
            var row = new VisualElement();
            row.AddToClassList("feature-detail");
            row.Add(new Label($"{feature.name} · {feature.disposition}") { pickingMode = PickingMode.Ignore });
            if (!string.IsNullOrWhiteSpace(feature.source))
                row.Add(new Label(feature.source) { pickingMode = PickingMode.Ignore });
            list.Add(row);
        }

        public void SetRestProvisions(bool provided)
        {
            if (_root == null) return;
            foreach (var toggle in _root.Query<Toggle>("rest-provisions").ToList())
                toggle.SetValueWithoutNotify(provided);
        }

        public void BindRestOptions(string summary, bool canSpend, bool canRest)
        {
            if (_root == null) return;
            foreach (var label in _root.Query<Label>("rest-dice").ToList())
                label.text = summary;
            foreach (var button in _root.Query<Button>("short-rest-button").ToList())
                button.SetEnabled(canSpend);
            foreach (var button in _root.Query<Button>("short-rest-recharge").ToList())
                button.SetEnabled(canRest);
            foreach (var button in _root.Query<Button>("long-rest-button").ToList())
                button.SetEnabled(canRest);
            foreach (var toggle in _root.Query<Toggle>("rest-provisions").ToList())
                toggle.SetEnabled(canRest);
        }
        #endregion

        #region Game Log Methods

        #region Constants
        private const int MAX_LOG_ENTRIES = 100;
        #endregion

        /// <summary>
        /// Adds a new entry to the game log using structured data.
        /// Follows Single Responsibility Principle by delegating to focused helper methods.
        /// </summary>
        /// <param name="entry">The formatted log entry data.</param>
        /// <summary>
        /// Adds a new entry to the game log. Delegates to GameLogView component.
        /// </summary>
        public void AddLogEntry(FormattedLogEntry entry)
        {
            if (!string.IsNullOrEmpty(entry.CombatSummary)) ShowAttackResult(entry);
            _gameLogView?.AddLogEntry(entry);
        }

        /// <summary>
        /// Legacy method for simple text entries (for system messages, etc.).
        /// </summary>
        public void AddLogEntry(string message, string cssClass = "game-log-entry")
        {
            var entry = new FormattedLogEntry
            {
                CharacterName = "System",
                ActionType = "",
                SubActionType = "",
                DiceFormula = "",
                DiceBreakdown = "",
                Result = null,
                CssClass = cssClass,
                FullMessage = message
            };
            AddLogEntry(entry);
        }

        /// <summary>
        /// Clears all entries from the game log. Delegates to GameLogView component.
        /// </summary>
        public void ClearLog()
        {
            _gameLogView?.ClearLog();
        }

        /// <summary>
        /// Removes a specific log entry from the game log. Delegates to GameLogView component.
        /// </summary>
        public void RemoveLogEntry(VisualElement entryCard)
        {
            _gameLogView?.RemoveLogEntry(entryCard);
        }

        #endregion

        #region Button Navigation

        /// <summary>
        /// Gets all focusable buttons in the specified tab content. Delegates to ButtonNavigationView component.
        /// </summary>
        public List<Button> GetButtonsInTab(int tabIndex)
        {
            return _buttonNavigationView?.GetButtonsInTab(tabIndex) ?? new List<Button>();
        }

        /// <summary>
        /// Gets the index of the button currently under the mouse cursor. Delegates to ButtonNavigationView component.
        /// Returns -1 if no button is hovered.
        /// </summary>
        public int GetHoveredButtonIndex(int tabIndex)
        {
            if (!IsCharacterSheetOpen())
                return -1;
            return _buttonNavigationView?.GetHoveredButtonIndex(tabIndex) ?? -1;
        }

        /// <summary>
        /// Sets the selected button index and updates visual feedback. Delegates to ButtonNavigationView component.
        /// </summary>
        public void SetSelectedButtonIndex(int tabIndex, int buttonIndex)
        {
            _buttonNavigationView?.SetSelectedButtonIndex(tabIndex, buttonIndex);
        }

        /// <summary>
        /// Gets the currently selected button and triggers its click event. Delegates to ButtonNavigationView component.
        /// </summary>
        public bool ActivateSelectedButton(int tabIndex, int buttonIndex)
        {
            return _buttonNavigationView?.ActivateSelectedButton(tabIndex, buttonIndex) ?? false;
        }

        /// <summary>
        /// Clears the keyboard selection highlight from all buttons in the specified tab. Delegates to ButtonNavigationView component.
        /// </summary>
        public void ClearButtonSelection(int tabIndex)
        {
            _buttonNavigationView?.ClearButtonSelection(tabIndex);
        }

        /// <summary>
        /// Updates the speed display to show remaining movement.
        /// </summary>
        /// <param name="remainingFeet">Remaining movement in feet</param>
        /// <param name="maxFeet">Maximum movement in feet</param>
        public void UpdateSpeedDisplay(int remainingFeet, int maxFeet)
        {
            CharacterSheetHeaderView.BindMovement(_root, remainingFeet, maxFeet);
        }

        /// <summary>
        /// Updates the movement button state (Move/Cancel) and adds visual indicator.
        /// </summary>
        /// <param name="isMovementModeActive">Whether movement mode is currently active</param>
        public void UpdateMovementButtonState(bool isMovementModeActive)
        {
            var moveButton = _root?.Q<Button>("move-button");
            if (moveButton != null)
            {
                if (isMovementModeActive)
                {
                    moveButton.text = "Cancel";
                    moveButton.AddToClassList("move-button-active");
                }
                else
                {
                    moveButton.text = "Move";
                    moveButton.RemoveFromClassList("move-button-active");
                }
            }

            // Add visual indicator to speed container when in movement mode
            var speedContainer = _root?.Q<VisualElement>("speed-container");
            if (speedContainer != null)
            {
                if (isMovementModeActive)
                {
                    speedContainer.AddToClassList("movement-mode-active");
                }
                else
                {
                    speedContainer.RemoveFromClassList("movement-mode-active");
                }
            }
        }

        /// <summary>
        /// Shows or hides the encounter turn banner at the top of the HUD.
        /// </summary>
        public void UpdateEncounterTurnIndicator(string text, bool visible)
        {
            var label = _root?.Q<Label>("encounter-turn-label");
            if (label == null)
                return;

            label.text = text ?? string.Empty;
            label.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
        #endregion

        private IVisualElementScheduledItem _hideAttackResult;

        private void OnHudGeometryChanged(GeometryChangedEvent evt) => LayoutCombatNotices();

        private void LayoutCombatNotices()
        {
            if (_feedback?.parent == null || _encounterTurnLabel == null) return;
            var column = _dmHudMode ? _dmHudColumn : _controlsCheatsheetPanel;
            float width = _feedback.parent.layout.width;
            if (!(width > 0)) return;
            // Reserve the final panel footprint, independent of the slide animation.
            float right = width + (_reserveSheetSpace ? PANEL_OFFSCREEN_RIGHT : 0f);
            CombatNoticeLayout.Apply(_encounterTurnLabel, _feedback, right, column?.layout ?? Rect.zero);
        }

        public void SetAttackPromptVisible(bool visible)
        {
            var prompt = _root?.Q<Label>("attack-prompt");
            if (prompt != null)
                prompt.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            if (visible) HideAttackResult();
        }

        private void HideAttackResult()
        {
            _hideAttackResult?.Pause();
            _hideAttackResult = null;
            var notice = _root?.Q<Label>("attack-result");
            if (notice != null) notice.style.display = DisplayStyle.None;
        }

        private void ShowAttackResult(FormattedLogEntry entry)
        {
            var notice = _root?.Q<Label>("attack-result");
            if (notice == null) return;
            HideAttackResult();
            notice.text = entry.CombatSummary;
            notice.EnableInClassList("combat-warning", entry.CssClass == "log-combat-blocked");
            notice.style.display = DisplayStyle.Flex;
            _hideAttackResult = notice.schedule.Execute(HideAttackResult).StartingIn(5000);
        }

        #region Screen Bounds Helpers

        public void SetMoveButtonVisible(bool visible)
        {
            if (_moveButton != null)
                _moveButton.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        /// <summary>
        /// Ensures the visual tree is bound and safe to update. Returns false when the
        /// sheet is mid-reload and callers should defer UI writes.
        /// </summary>
        public bool EnsureReadyForSheetUpdate() => EnsureVisualTreeReadyForUpdate();

        public void BindCombatSection(CharacterCombatState combat, int maxHp, ulong actorId)
        {
            if (!EnsureVisualTreeReadyForUpdate())
                return;

            _combatSectionView.Bind(combat, maxHp, actorId);
        }

        private void WireCombatSectionEvents()
        {
            _combatSectionView.HitPointsAdjusted += delta => CombatHitPointsAdjusted?.Invoke(delta);
            _combatSectionView.TemporaryHitPointsAdjusted += delta => CombatTemporaryHitPointsAdjusted?.Invoke(delta);
            _combatSectionView.DeathSavesChanged += (s, f) => CombatDeathSavesChanged?.Invoke(s, f);
            _combatSectionView.DeathSavesReset += () => CombatDeathSavesReset?.Invoke();
            _combatSectionView.DeathSaveRolled += () => CombatDeathSaveRolled?.Invoke();
            _combatSectionView.Stabilized += () => CombatStabilized?.Invoke();
            _combatSectionView.Revived += () => CombatRevived?.Invoke();
            _combatSectionView.ConditionToggled += id => CombatConditionToggled?.Invoke(id);
            _combatSectionView.InspirationChanged += value => CombatInspirationChanged?.Invoke(value);
            _combatSectionView.ExhaustionAdjusted += delta => CombatExhaustionAdjusted?.Invoke(delta);
        }

        private void SetDmHudColumnVisible(bool visible)
        {
            if (_dmHudColumn == null)
                return;

            _dmHudColumn.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            _dmHudColumn.pickingMode = visible ? PickingMode.Position : PickingMode.Ignore;
        }

        private void SetDmControlsCheatsheetVisible(bool visible)
        {
            if (_dmControlsCheatsheetPanel == null)
                return;

            _dmControlsCheatsheetPanel.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            _dmControlsCheatsheetPanel.SetEnabled(visible);
            _dmControlsCheatsheetPanel.pickingMode = visible ? PickingMode.Position : PickingMode.Ignore;
        }

        private void SetControlsCheatsheetVisible(bool visible)
        {
            if (_controlsCheatsheetPanel == null)
                return;

            _controlsCheatsheetPanel.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            _controlsCheatsheetPanel.SetEnabled(visible);
            _controlsCheatsheetPanel.pickingMode = visible ? PickingMode.Position : PickingMode.Ignore;
        }

        /// <summary>
        /// Ensures the character sheet panel doesn't go off-screen vertically.
        /// </summary>
        private void ClampCharacterSheetToScreen()
        {
            if (_characterSheetPanel == null)
                return;

            float screenHeight = Screen.height;
            float panelTop = SCREEN_EDGE_BUFFER; // Character sheet top position (5px from top)
            float currentHeight = _characterSheetPanel.resolvedStyle.height;
            
            // If panel height would go off-screen, clamp it
            float maxHeight = screenHeight - panelTop - SCREEN_EDGE_BUFFER;
            if (currentHeight > maxHeight)
            {
                _characterSheetPanel.style.height = maxHeight;
            }
        }

        /// <summary>
        /// Scrolls the character sheet tab content up or down. Delegates to ButtonNavigationView component.
        /// </summary>
        /// <param name="scrollAmount">Positive value scrolls down, negative scrolls up.</param>
        public void ScrollTabContent(float scrollAmount)
        {
            _buttonNavigationView?.ScrollTabContent(scrollAmount);
        }

        #endregion
    }
}
