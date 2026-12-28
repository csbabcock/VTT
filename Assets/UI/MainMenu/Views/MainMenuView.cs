using System;
using System.Collections;
using System.Linq;
using GameCore.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace GameCore.UI.MainMenu
{
    /// <summary>
    /// Main Menu Controller
    /// Handles UI interactions, hover effects, and audio feedback
    /// </summary>
    [RequireComponent(typeof(PanelRenderer))]
    public class MainMenuView : MonoBehaviour, IUIView<MainMenuState>
    {
        [Header("Assets")]
        [Tooltip("Optional: USS stylesheet for this view. If not assigned, it will still work if referenced from the UXML.")]
        [SerializeField] private StyleSheet _mainMenuStyleSheet;
        
        [Header("Fonts")]
        [Tooltip("Roboto Regular font")]
        [SerializeField] private Font _robotoRegular;
        [Tooltip("Roboto Medium font")]
        [SerializeField] private Font _robotoMedium;
        [Tooltip("Roboto Bold font")]
        [SerializeField] private Font _robotoBold;
        [Tooltip("Roboto SemiBold font")]
        [SerializeField] private Font _robotoSemiBold;
        
        [Header("Audio")]
        [Tooltip("Optional: Audio clip for button hover sound")]
        [SerializeField] private AudioClip _hoverSound;
        
        [Tooltip("Optional: Audio clip for button click sound")]
        [SerializeField] private AudioClip _clickSound;

        private PanelRenderer _panelRenderer;
        private bool _panelReloadRegistered;
        private Coroutine _deferredBindCoroutine;
        private bool _visualTreeBound;
        private bool _hasLastState;
        private MainMenuState _lastState;
        private VisualElement _root;
        
        // Sidebar Navigation Items
        private Button _navHost;
        private Button _navJoin;
        private Button _navSettings;
        
        // Title Label and Version Label
        private Label _titleLabel;
        private Label _versionLabel;
        
        // Content Panels
        private VisualElement _hostContent;
        private VisualElement _joinContent;
        private VisualElement _settingsContent;
        
        // Map Selection Elements (in Host Content)
        private ScrollView _sceneGridScroll;
        private VisualElement _sceneGridContainer;
        private Label _selectedSceneNameLabel;
        private Button _loadSceneButton;
        private DropdownField _hostIpField;
        private System.Collections.Generic.List<string> _hostAddresses;
        
        // Character Selection Elements (in Join Content)
        private ScrollView _characterGridScroll;
        private VisualElement _characterGridContainer;
        private Label _selectedCharacterNameLabel;
        private string _characterStatus = string.Empty;

        public void ShowCharacterStatus(string message)
        {
            _characterStatus = message ?? string.Empty;
            var label = _root?.Q<Label>("character-status");
            if (label != null)
            {
                label.text = _characterStatus;
                label.style.display = string.IsNullOrEmpty(_characterStatus) ? DisplayStyle.None : DisplayStyle.Flex;
            }
        }
        private Button _createCharacterButton;
        private Button _joinSessionButton;
        private TextField _joinIpField;
        
        // Exit Button and Confirmation Dialog
        private Button _exitButton;
        private VisualElement _exitConfirmationDialog;
        private Button _dialogCancelButton;
        private Button _dialogConfirmButton;
        
        // Audio Source (optional)
        private AudioSource _audioSource;
        
        // Event handlers for navigation (stored for proper unregistration)
        private System.Action _onNavHostClicked;
        private System.Action _onNavJoinClicked;
        private System.Action _onNavSettingsClicked;

        // Events
        public event Action<string> SceneSelected;
        public event Action LoadSceneClicked;
        public event Action QuitClicked;
        public event Action<string> NavigationChanged;
        
        // Character Selection Events
        public event Action<string> CharacterSelected;
        public event Action CreateCharacterClicked;
        public event Action JoinSessionClicked;

        /// <summary>
        /// Supplies display strings for a character file name. Injected by the presenter so the
        /// view stays free of file/IO service dependencies.
        /// </summary>
        public Func<string, CharacterCardDisplay> CharacterDisplayProvider { get; set; }

        public VisualElement Root => _root;

        private void Awake()
        {
            _panelRenderer = GetComponent<PanelRenderer>();
            
            // Setup audio source if audio clips are assigned
            if (_hoverSound != null || _clickSound != null)
            {
                _audioSource = gameObject.AddComponent<AudioSource>();
                _audioSource.playOnAwake = false;
                _audioSource.volume = 0.5f;
            }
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
        }

        private void OnPanelUiReload(PanelRenderer _, VisualElement root, int version)
        {
            ResetBoundVisualTreeReferences();
            _root = root;
            TryBindVisualTree();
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

            // Add stylesheet if assigned
            if (_mainMenuStyleSheet != null && !_root.styleSheets.Contains(_mainMenuStyleSheet))
            {
                _root.styleSheets.Add(_mainMenuStyleSheet);
            }

            // Query UI Elements
            QueryUIElements();
            ShowCharacterStatus(_characterStatus);

            // Apply Fonts
            ApplyFonts();

            // Setup Event Handlers
            SetupEventHandlers();

            // Setup Hover Effects
            SetupHoverEffects();

            if (_hasLastState)
            {
                UpdateView(_lastState);
            }
        }

        public string HostIpAddress => _hostIpField?.value ?? "127.0.0.1";

        public void SetHostAddresses(System.Collections.Generic.List<string> addresses)
        {
            _hostAddresses = addresses;
            if (_hostIpField == null || addresses == null || addresses.Count == 0) return;

            static string Display(string ip) => ip == "127.0.0.1" ? "This PC only" : ip;
            _hostIpField.formatSelectedValueCallback = Display;
            _hostIpField.formatListItemCallback = Display;
            _hostIpField.choices = addresses;
            _hostIpField.SetValueWithoutNotify(addresses[0]);
        }

        public void ShowHostFailure()
        {
            var hint = _root?.Q<Label>("host-hint");
            if (hint != null)
                hint.text = "Couldn’t start hosting. Check your network or try another Host IP.";
        }

        /// <summary>
        /// The host IP address typed into the Join panel. Defaults to loopback when empty.
        /// </summary>
        public string JoinIpAddress =>
            string.IsNullOrWhiteSpace(_joinIpField?.value) ? "127.0.0.1" : _joinIpField.value.Trim();

        private void ResetBoundVisualTreeReferences()
        {
            _visualTreeBound = false;
            _root = null;
            _titleLabel = null;
            _versionLabel = null;
            _navHost = null;
            _navJoin = null;
            _navSettings = null;
            _hostContent = null;
            _joinContent = null;
            _settingsContent = null;
            _sceneGridScroll = null;
            _sceneGridContainer = null;
            _selectedSceneNameLabel = null;
            _loadSceneButton = null;
            _hostIpField = null;
            _characterGridScroll = null;
            _characterGridContainer = null;
            _selectedCharacterNameLabel = null;
            _createCharacterButton = null;
            _joinSessionButton = null;
            _joinIpField = null;
            _exitButton = null;
            _exitConfirmationDialog = null;
            _dialogCancelButton = null;
            _dialogConfirmButton = null;
            _onNavHostClicked = null;
            _onNavJoinClicked = null;
            _onNavSettingsClicked = null;
        }

        public void Initialize()
        {
            if (_panelRenderer == null)
            {
                _panelRenderer = GetComponent<PanelRenderer>();
            }

            if (_panelRenderer == null)
            {
                Debug.LogError("MainMenuView: PanelRenderer is missing.");
                return;
            }

            EnsurePanelReloadSubscription();
            ((IPanelComponent)_panelRenderer).PerformUpdate();
            TrySyncRootFromPanel();
            TryBindVisualTree();
            ScheduleDeferredBindIfNeeded();
        }
        
        private void ApplyFonts()
        {
            if (_root == null) return;
            
            ApplyFontToElement(_root, _robotoRegular);
            ApplyFontToElement(_root.Q<Label>("title-label"), _robotoBold);
            ApplyFontToElement(_versionLabel, _robotoRegular);
            ApplyFontToElement(_root.Q<Label>("selected-scene-name"), _robotoSemiBold);
            ApplyFontToElement(_root.Q<Label>(className: "menu-dialog-title"), _robotoBold);
            ApplyFontToElement(_root.Q<Label>(className: "menu-dialog-message"), _robotoRegular);
            
            // Apply fonts to header labels
            ApplyFontToElements(_root.Query<Label>(className: "menu-content-header-title"), _robotoBold);
            ApplyFontToElements(_root.Query<Label>(className: "menu-content-header-subtitle"), _robotoRegular);
            
            ApplyFontToElements(_root.Query<Button>(className: "menu-nav-item"), _robotoMedium);
            ApplyFontToElements(_root.Query<Button>(className: "menu-button-primary"), _robotoMedium);
        }
        
        private void ApplyFontToElement(VisualElement element, Font font)
        {
            if (element != null && font != null)
            {
                element.style.unityFont = new StyleFont(font);
            }
        }
        
        private void ApplyFontToElements(UQueryBuilder<Button> query, Font font)
        {
            if (font == null) return;
            
            foreach (var button in query.ToList())
            {
                button.style.unityFont = new StyleFont(font);
            }
        }
        
        private void ApplyFontToElements(UQueryBuilder<Label> query, Font font)
        {
            if (font == null) return;
            
            foreach (var label in query.ToList())
            {
                label.style.unityFont = new StyleFont(font);
            }
        }

        private void QueryUIElements()
        {
            // Title Label and Version Label
            _titleLabel = _root.Q<Label>("title-label");
            _versionLabel = _root.Q<Label>("version-label");
            
            // Sidebar Navigation Items
            _navHost = _root.Q<Button>("nav-host");
            _navJoin = _root.Q<Button>("nav-join");
            _navSettings = _root.Q<Button>("nav-settings");
            
            // Content Panels
            _hostContent = _root.Q<VisualElement>("host-content");
            _joinContent = _root.Q<VisualElement>("join-content");
            _settingsContent = _root.Q<VisualElement>("settings-content");
            
            // Map Selection (in Host Content)
            _sceneGridScroll = _root.Q<ScrollView>("scene-grid-scroll");
            _sceneGridContainer = _root.Q<VisualElement>("scene-grid-container");
            _selectedSceneNameLabel = _root.Q<Label>("selected-scene-name");
            _loadSceneButton = _root.Q<Button>("load-scene-button");
            _hostIpField = _root.Q<DropdownField>("host-ip-field");
            SetHostAddresses(_hostAddresses);
            
            // Character Selection (in Join Content)
            _characterGridScroll = _root.Q<ScrollView>("character-grid-scroll");
            _characterGridContainer = _root.Q<VisualElement>("character-grid-container");
            _selectedCharacterNameLabel = _root.Q<Label>("selected-character-name");
            _createCharacterButton = _root.Q<Button>("create-character-button");
            _joinSessionButton = _root.Q<Button>("join-session-button");
            _joinIpField = _root.Q<TextField>("join-ip-field");
            
            // Exit Button and Confirmation Dialog
            _exitButton = _root.Q<Button>("exit-button");
            _exitConfirmationDialog = _root.Q<VisualElement>("exit-confirmation-dialog");
            _dialogCancelButton = _root.Q<Button>("dialog-no");
            _dialogConfirmButton = _root.Q<Button>("dialog-yes");
            
            // Setup version label text
            SetupVersionLabel();
        }
        
        private void SetupVersionLabel()
        {
            if (_versionLabel == null) return;
            
            // Get the version from Application.version (Unity's build settings)
            string version = Application.version;
            
            // If version is empty, use a default
            if (string.IsNullOrEmpty(version))
            {
                version = "1.0.0";
            }
            
            _versionLabel.text = version;
        }

        private void SetupEventHandlers()
        {
            // Sidebar Navigation Items - store handlers for proper unregistration
            _onNavHostClicked = () => OnNavigationClicked("host");
            _onNavJoinClicked = () => OnNavigationClicked("join");
            _onNavSettingsClicked = () => OnNavigationClicked("settings");
            
            if (_navHost != null)
                _navHost.clicked += _onNavHostClicked;
            
            if (_navJoin != null)
                _navJoin.clicked += _onNavJoinClicked;
            
            if (_navSettings != null)
                _navSettings.clicked += _onNavSettingsClicked;
            
            // Map Selection
            if (_loadSceneButton != null)
                _loadSceneButton.clicked += OnLoadSceneClicked;
            
            // Character Selection
            if (_createCharacterButton != null)
                _createCharacterButton.clicked += OnCreateCharacterClicked;
            
            if (_joinSessionButton != null)
                _joinSessionButton.clicked += OnJoinSessionClicked;
            
            // Exit Button - shows confirmation dialog
            if (_exitButton != null)
                _exitButton.clicked += OnExitButtonClicked;
            
            // Dialog Buttons
            if (_dialogCancelButton != null)
                _dialogCancelButton.clicked += OnDialogCancelClicked;
            
            if (_dialogConfirmButton != null)
                _dialogConfirmButton.clicked += OnDialogConfirmClicked;
        }

        private void SetupHoverEffects()
        {
            RegisterHoverEffect(_navHost);
            RegisterHoverEffect(_navJoin);
            RegisterHoverEffect(_navSettings);
            RegisterHoverEffect(_loadSceneButton);
            RegisterHoverEffect(_createCharacterButton);
            RegisterHoverEffect(_joinSessionButton);
            RegisterHoverEffect(_exitButton);
            RegisterHoverEffect(_dialogCancelButton);
            RegisterHoverEffect(_dialogConfirmButton);
        }
        
        private void RegisterHoverEffect(Button button)
        {
            if (button != null)
            {
                button.RegisterCallback<MouseEnterEvent>(OnButtonHover);
            }
        }
        
        private void UnregisterHoverEffect(Button button)
        {
            if (button != null)
            {
                button.UnregisterCallback<MouseEnterEvent>(OnButtonHover);
            }
        }

        private void OnDisable()
        {
            if (_deferredBindCoroutine != null)
            {
                StopCoroutine(_deferredBindCoroutine);
                _deferredBindCoroutine = null;
            }

            ReleasePanelReloadSubscription();

            ResetBoundVisualTreeReferences();
        }
        
        private void UnregisterEventHandlers()
        {
            UnregisterClickHandler(_navHost, _onNavHostClicked);
            UnregisterClickHandler(_navJoin, _onNavJoinClicked);
            UnregisterClickHandler(_navSettings, _onNavSettingsClicked);
            
            if (_loadSceneButton != null)
            {
                _loadSceneButton.clicked -= OnLoadSceneClicked;
                UnregisterHoverEffect(_loadSceneButton);
            }
            
            if (_createCharacterButton != null)
            {
                _createCharacterButton.clicked -= OnCreateCharacterClicked;
                UnregisterHoverEffect(_createCharacterButton);
            }
            
            if (_joinSessionButton != null)
            {
                _joinSessionButton.clicked -= OnJoinSessionClicked;
                UnregisterHoverEffect(_joinSessionButton);
            }
            
            if (_exitButton != null)
            {
                _exitButton.clicked -= OnExitButtonClicked;
                UnregisterHoverEffect(_exitButton);
            }
            
            if (_dialogCancelButton != null)
            {
                _dialogCancelButton.clicked -= OnDialogCancelClicked;
                UnregisterHoverEffect(_dialogCancelButton);
            }
            
            if (_dialogConfirmButton != null)
            {
                _dialogConfirmButton.clicked -= OnDialogConfirmClicked;
                UnregisterHoverEffect(_dialogConfirmButton);
            }
        }
        
        private void UnregisterClickHandler(Button button, Action handler)
        {
            if (button != null && handler != null)
            {
                button.clicked -= handler;
                UnregisterHoverEffect(button);
            }
        }

        public void Show()
        {
            if (_root != null)
            {
                _root.style.display = DisplayStyle.Flex;
                _root.SetEnabled(true);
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

        /// <summary>
        /// Update the view based on the latest main menu state.
        /// </summary>
        public void UpdateView(MainMenuState state)
        {
            _lastState = state;
            _hasLastState = true;

            if (!_visualTreeBound)
            {
                return;
            }

            SetInteractable(state.IsInteractable);
            UpdateNavigation(state.CurrentSection);
            UpdateSceneList(state.AvailableScenes, state.SelectedSceneName);
            UpdateLoadButton(state.SelectedSceneName);
            UpdateSelectedSceneDisplay(state.SelectedSceneName);
            UpdateCharacterList(state.AvailableCharacterFileNames, state.SelectedCharacterFileName);
            UpdateJoinButton(state.SelectedCharacterFileName);
            UpdateSelectedCharacterDisplay(state.SelectedCharacterFileName);
        }

        private void UpdateNavigation(string currentSection)
        {
            // Update navigation button states
            UpdateNavButtonState(_navHost, currentSection == "host");
            UpdateNavButtonState(_navJoin, currentSection == "join");
            UpdateNavButtonState(_navSettings, currentSection == "settings");
            
            // Show/hide content panels
            if (_hostContent != null)
                _hostContent.style.display = currentSection == "host" ? DisplayStyle.Flex : DisplayStyle.None;
            
            if (_joinContent != null)
                _joinContent.style.display = currentSection == "join" ? DisplayStyle.Flex : DisplayStyle.None;
            
            if (_settingsContent != null)
                _settingsContent.style.display = currentSection == "settings" ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void UpdateNavButtonState(Button button, bool isSelected)
        {
            if (button == null) return;
            
            if (isSelected)
                button.AddToClassList("selected");
            else
                button.RemoveFromClassList("selected");
        }

        private void OnNavigationClicked(string section)
        {
            PlayClickSound();
            NavigationChanged?.Invoke(section);
        }

        private void OnExitButtonClicked()
        {
            PlayClickSound();
            ShowExitConfirmationDialog();
        }

        private void OnDialogCancelClicked()
        {
            PlayClickSound();
            HideExitConfirmationDialog();
        }

        private void OnDialogConfirmClicked()
        {
            PlayClickSound();
            HideExitConfirmationDialog();
            QuitClicked?.Invoke();
        }

        private void ShowExitConfirmationDialog()
        {
            if (_exitConfirmationDialog != null)
            {
                _exitConfirmationDialog.style.display = DisplayStyle.Flex;
            }
        }

        private void HideExitConfirmationDialog()
        {
            if (_exitConfirmationDialog != null)
            {
                _exitConfirmationDialog.style.display = DisplayStyle.None;
            }
        }

        private void UpdateSceneList(string[] scenes, string selectedScene)
        {
            if (_sceneGridContainer == null)
                return;

            bool needsRebuild = _sceneGridContainer.childCount != (scenes?.Length ?? 0);
            
            if (needsRebuild)
            {
                RebuildSceneCards(scenes);
            }

            UpdateSceneCardSelection(scenes, selectedScene);
        }
        
        private void RebuildSceneCards(string[] scenes)
        {
            ClearSceneCards();

            if (scenes == null || scenes.Length == 0)
                return;

            foreach (string sceneName in scenes)
            {
                VisualElement sceneCard = CreateSceneCard(sceneName);
                _sceneGridContainer.Add(sceneCard);
            }
        }
        
        private VisualElement CreateSceneCard(string sceneName)
        {
            return CreateSelectionCard($"scene-card-{sceneName}", sceneName, "Map",
                () => OnSceneCardClicked(sceneName));
        }

        private Button CreateSelectionCard(string id, string title, string subtitle, Action select)
        {
            var card = new Button(select) { name = id, tooltip = title };
            card.AddToClassList("menu-scene-card");
            card.Add(CreateSceneCardLabel(title, "menu-scene-card-title", _robotoSemiBold));
            card.Add(CreateSceneCardLabel(subtitle, "menu-scene-card-subtitle", _robotoRegular));
            card.Add(CreateSceneCardLabel("Selected", "menu-card-marker", _robotoMedium));
            card.RegisterCallback<MouseEnterEvent>(OnButtonHover);
            return card;
        }
        
        private void UpdateSceneCardSelection(string[] scenes, string selectedScene)
        {
            if (scenes == null || _sceneGridContainer == null)
                return;

            foreach (string sceneName in scenes)
            {
                VisualElement card = _sceneGridContainer.Q<VisualElement>($"scene-card-{sceneName}");
                if (card != null)
                {
                    if (sceneName == selectedScene)
                        card.AddToClassList("selected");
                    else
                        card.RemoveFromClassList("selected");
                }
            }
        }

        private void ClearSceneCards()
        {
            if (_sceneGridContainer == null)
                return;

            _sceneGridContainer.Clear();
        }

        private void UpdateLoadButton(string selectedScene)
        {
            if (_loadSceneButton != null)
            {
                _loadSceneButton.SetEnabled(!string.IsNullOrEmpty(selectedScene));
            }
        }

        private void UpdateSelectedSceneDisplay(string selectedScene)
        {
            if (_selectedSceneNameLabel != null)
            {
                _selectedSceneNameLabel.text = string.IsNullOrEmpty(selectedScene) ? "No map selected" : selectedScene;
            }
        }

        public void SetInteractable(bool value)
        {
            if (_root != null)
            {
                _root.SetEnabled(value);
            }
        }

        private void OnButtonHover(MouseEnterEvent evt)
        {
            PlayHoverSound();
        }

        private void OnLoadSceneClicked()
        {
            PlayClickSound();
            LoadSceneClicked?.Invoke();
        }

        private void OnSceneCardClicked(string sceneName)
        {
            PlayClickSound();
            SceneSelected?.Invoke(sceneName);
        }

        private void OnCreateCharacterClicked()
        {
            PlayClickSound();
            CreateCharacterClicked?.Invoke();
        }

        private void OnJoinSessionClicked()
        {
            PlayClickSound();
            JoinSessionClicked?.Invoke();
        }

        private void OnCharacterCardClicked(string characterFileName)
        {
            PlayClickSound();
            CharacterSelected?.Invoke(characterFileName);
        }
        
        private Label CreateSceneCardLabel(string text, string className, Font font)
        {
            Label label = new Label();
            label.text = text;
            label.AddToClassList(className);
            label.style.unityTextAlign = TextAnchor.MiddleCenter;
            label.style.width = Length.Percent(100);
            label.style.whiteSpace = WhiteSpace.Normal;
            label.style.overflow = Overflow.Hidden;
            
            if (font != null)
            {
                label.style.unityFont = new StyleFont(font);
            }
            
            return label;
        }

        private void PlayHoverSound()
        {
            if (_audioSource != null && _hoverSound != null)
            {
                _audioSource.PlayOneShot(_hoverSound);
            }
        }

        private void PlayClickSound()
        {
            if (_audioSource != null && _clickSound != null)
            {
                _audioSource.PlayOneShot(_clickSound);
            }
        }

        // ============================================
        // CHARACTER SELECTION METHODS
        // ============================================

        private void UpdateCharacterList(string[] characterFileNames, string selectedCharacterFileName)
        {
            if (_characterGridContainer == null)
                return;

            bool needsRebuild = _characterGridContainer.childCount != (characterFileNames?.Length ?? 0);
            
            if (needsRebuild)
            {
                RebuildCharacterCards(characterFileNames);
            }

            UpdateCharacterCardSelection(characterFileNames, selectedCharacterFileName);
        }

        private void RebuildCharacterCards(string[] characterFileNames)
        {
            ClearCharacterCards();

            if (characterFileNames == null || characterFileNames.Length == 0)
                return;

            foreach (string fileName in characterFileNames)
            {
                VisualElement characterCard = CreateCharacterCard(fileName);
                _characterGridContainer.Add(characterCard);
            }
        }

        private VisualElement CreateCharacterCard(string fileName)
        {
            CharacterCardDisplay display = ResolveCharacterDisplay(fileName);
            return CreateSelectionCard($"character-card-{fileName}", display.Title, display.Subtitle,
                () => OnCharacterCardClicked(fileName));
        }

        private CharacterCardDisplay ResolveCharacterDisplay(string fileName)
        {
            if (CharacterDisplayProvider != null)
                return CharacterDisplayProvider(fileName);

            // No provider wired: fall back to the raw file name so the menu still renders.
            return new CharacterCardDisplay(fileName, string.Empty);
        }

        private void UpdateCharacterCardSelection(string[] characterFileNames, string selectedCharacterFileName)
        {
            if (characterFileNames == null || _characterGridContainer == null)
                return;

            foreach (string fileName in characterFileNames)
            {
                VisualElement card = _characterGridContainer.Q<VisualElement>($"character-card-{fileName}");
                if (card != null)
                {
                    if (fileName == selectedCharacterFileName)
                        card.AddToClassList("selected");
                    else
                        card.RemoveFromClassList("selected");
                }
            }
        }

        private void ClearCharacterCards()
        {
            if (_characterGridContainer == null)
                return;

            _characterGridContainer.Clear();
        }

        private void UpdateJoinButton(string selectedCharacterFileName)
        {
            if (_joinSessionButton != null)
            {
                _joinSessionButton.SetEnabled(!string.IsNullOrEmpty(selectedCharacterFileName));
            }
        }

        private void UpdateSelectedCharacterDisplay(string selectedCharacterFileName)
        {
            if (_selectedCharacterNameLabel == null)
                return;

            if (string.IsNullOrEmpty(selectedCharacterFileName))
            {
                _selectedCharacterNameLabel.text = "No character selected";
                return;
            }

            CharacterCardDisplay display = ResolveCharacterDisplay(selectedCharacterFileName);
            string displayName = string.IsNullOrEmpty(display.Title) ? selectedCharacterFileName : display.Title;
            _selectedCharacterNameLabel.text = displayName;
        }

    }
}
