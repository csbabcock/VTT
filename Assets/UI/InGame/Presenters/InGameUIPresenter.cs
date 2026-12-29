using GameCore.DmTools;
using GameCore.Actors;
using GameCore.UI;
using GameCore;
using GameCore.Combat;
using GameCore.Combat.Models;
using GameCore.Combat.Feedback;
using GameCore.Combat.Definitions;
using GameCore.Combat.Targeting;
using GameCore.UI.InGame.Services;
using GameCore.UI.InGame.Models;
using GameCore.EncounterMode.Services;
using GameCore.EncounterMode;
using GameCore.EncounterMode.Grid;
using GameCore.PlayerData;
using GameCore.PlayerData.Rulesets;
using GameCore.Networking;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GameCore.UI.InGame
{
    /// <summary>
    /// Presenter for in-game UI following the MVP pattern.
    /// Coordinates between the model and view, handles input, and manages player input state.
    /// </summary>
    [DisallowMultipleComponent]
    public partial class InGameUIPresenter : MonoBehaviour, IUIPresenter<InGameUIModel, InGameUIView>, ICursorPolicy
    {
        #region Serialized Fields
        [SerializeField] private InGameUIView _view;
        [Header("Input")]
        [Tooltip("PlayerInputs component to disable when character sheet is open. If not assigned, will search for it.")]
        [SerializeField] private PlayerInputs _playerInputs;
        #endregion

        #region Properties

        public InGameUIModel Model { get; private set; }
        public InGameUIView View => _view;

        /// <summary>
        /// True when the local machine is the host acting as Dungeon Master. Gates the
        /// DM player-management panel and server-authoritative HP adjustments.
        /// </summary>
        public bool IsLocalPlayerDungeonMaster => SessionRoleLocator.IsDungeonMaster;
        #endregion

        #region Private Fields
        private bool _initialized;
        private DiceRollService _diceRollService;
        private GameLogService _gameLogService;
        private InGameActionLogController _actionLog;
        private InGameCombatController _combatController;
        private CombatMeleeApproachService _combatApproachService;
        private IPlayerDataService _localDataService;
        private IPlayerDataService _boundDataService;
        private IActor _inspectedActor;
        private ulong _selectedActorId = 0;
        private bool _dmToolsInitialized;
        private bool _wasCharacterSheetOpenBeforeSpectate;
        private IEncounterSessionAuthority _encounterAuthority;
        private KeyboardNavigationService _keyboardNavigationService;
        private EncounterModeManager _encounterModeManager;
        CursorLockMode ICursorPolicy.CursorMode => CursorPolicyLocator.Resolve(
            IsLocalPlayerDungeonMaster, Model.IsCharacterSheetOpen, IsEncounterModeActive());
        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            if (_view == null)
            {
                _view = GetComponent<InGameUIView>();
            }

            // Find PlayerInputs if not assigned
            if (_playerInputs == null)
            {
                _playerInputs = FindAnyObjectByType<PlayerInputs>();
            }

            // Find EncounterModeManager
            _encounterModeManager = FindAnyObjectByType<EncounterModeManager>();

            Model = new InGameUIModel();
            
            // Initialize services
            // NOTE: Services are instantiated directly here. For a larger project, consider using
            // dependency injection (e.g., Zenject, VContainer) to improve testability and follow
            // Dependency Inversion Principle. For now, direct instantiation is acceptable as these
            // are stateless services with no external dependencies.
            _diceRollService = new DiceRollService();
            _gameLogService = new GameLogService();
            _actionLog = new InGameActionLogController(_diceRollService, _gameLogService, _view, GetActiveSheet);
            _combatController = new InGameCombatController(
                _gameLogService,
                _view,
                () => ActorRegistry.LocalActor,
                BuildEncounterContext,
                GetEncounterGridGenerator,
                GetFeetPerWorldUnit,
                targetResolver: _actorPicker, targeting: _targeting,
                onAttackTarget: target => StartCoroutine(CoCompleteAttackWithApproach(target)));
            _combatApproachService = new CombatMeleeApproachService(
                GetEncounterModeManager,
                GetEncounterGridGenerator,
                GetFeetPerWorldUnit);
            // Bind to the local player's actor when one exists so this UI follows a
            // specific participant (the foundation for per-client sheets in multiplayer).
            // Falls back to the global locator until a PlayerActor is present in the scene.
            _localDataService = ActorRegistry.LocalActor?.DataService ?? PlayerDataServiceLocator.Service;
            _keyboardNavigationService = new KeyboardNavigationService();

            BindActiveDataService();
            
            // Register the UI input gate (centralized UI blocking logic) for world-input consumers.
            if (_view != null)
            {
                UIInputGateLocator.Gate = new UIInteractionService(_view);
            }
        }

        private void OnEnable()
        {
            if (!_initialized)
            {
                Initialize();
            }
        }

        private void OnDisable()
        {
            Dispose();
        }

        public void Initialize()
        {
            if (_initialized)
                return;

            if (_view == null)
            {
                Debug.LogError("InGameUIPresenter: View reference is missing.");
                return;
            }

            _view.Initialize();
            _view.Show();

            // Validate UI input system configuration
            UIInputValidator.ValidateRuntimePanel(_view.GetComponent<IPanelComponent>());
            UIInputValidator.ValidateInputSystem();

            _view.TabClicked += OnTabClicked;
            _view.AbilityScoreClicked += OnAbilityScoreClicked;
            _view.SkillClicked += OnSkillClicked;
            _view.ActionClicked += OnActionClicked;
            _view.AttackClicked += OnAttackClicked;
            _view.FeatureClicked += OnFeatureClicked;
            _view.CureRequested += OnCureRequested;
            _view.AllyCureRequested += BeginAllyCure;
            _view.HealingWordRequested += BeginHealingWord;
            _view.MagicMissileRequested += BeginMagicMissile;
            _view.GuidingBoltRequested += BeginGuidingBolt;
            _view.InflictWoundsRequested += BeginInflictWounds;
            _view.SpareTheDyingRequested += BeginSpareTheDying;
            _targeting.Cancelled += OnTargetingCancelled;
            _view.RestClicked += OnRestClicked;
            _view.ClearLogClicked += OnClearLogClicked;
            _view.LogEntryDeleteClicked += OnLogEntryDeleteClicked;
            _view.MoveButtonClicked += OnMoveButtonClicked;
            _view.CombatHitPointsAdjusted += OnCombatHitPointsAdjusted;
            _view.CombatTemporaryHitPointsAdjusted += OnCombatTemporaryHitPointsAdjusted;
            _view.CombatDeathSavesChanged += OnCombatDeathSavesChanged;
            _view.CombatDeathSavesReset += OnCombatDeathSavesReset;
            _view.CombatDeathSaveRolled += OnCombatDeathSaveRolled;
            _view.CombatStabilized += OnCombatStabilized;
            _view.CombatRevived += OnCombatRevived;
            _view.CombatConditionToggled += OnCombatConditionToggled;
            _view.ItemUseRequested += OnItemUseRequested;
            _view.CombatInspirationChanged += OnCombatInspirationChanged;
            _view.CombatExhaustionAdjusted += OnCombatExhaustionAdjusted;
            _view.VisualTreeBound += OnViewVisualTreeBound;
            Model.StateChanged += OnModelStateChanged;

            // Push initial state to the view so it starts in sync with the model.
            // This will also configure input properly (UI starts closed, so input should be enabled)
            if (!IsLocalPlayerDungeonMaster)
            {
                _view.UpdateView(Model.State);
            }

            // PanelRenderer may attach the visual tree one frame after Initialize() when the reload callback fires.
            var initialSheet = GetActiveSheet();
            if (_view.Root != null && !IsLocalPlayerDungeonMaster)
            {
                UpdateCharacterSheetUI(initialSheet);
            }
            else if (_view.Root == null && !IsLocalPlayerDungeonMaster)
            {
                StartCoroutine(CoApplyInitialCharacterSheetWhenRootReady(initialSheet));
            }
            
            // Explicitly ensure input is enabled on startup (character sheet starts closed)
            if (_playerInputs != null && !IsLocalPlayerDungeonMaster)
            {
                _playerInputs.SetInputEnabled(true);
            }

            SetupDmToolsIfNeeded();
            if (IsLocalPlayerDungeonMaster)
            {
                ApplyDmUiMode();
            }
            else
            {
                BindLocalPlayerActorEvents();
            }

            BindEncounterAuthorityIfNeeded();
            RefreshDmPanelUi();
            RefreshEncounterTurnUi();

            _initialized = true;
            CursorPolicyLocator.Policy = this;
            UpdateCursorState(Model.IsCharacterSheetOpen);
        }

        private IEnumerator CoApplyInitialCharacterSheetWhenRootReady(ICharacterSheet initialSheet)
        {
            int waited = 0;
            while (_view != null && _view.Root == null && waited < 120)
            {
                waited++;
                yield return null;
            }

            if (_view == null || !_initialized)
            {
                yield break;
            }

            UpdateCharacterSheetUI(initialSheet);
            _view.UpdateView(Model.State);
        }

        public void Dispose()
        {
            if (ReferenceEquals(CursorPolicyLocator.Policy, this))
                CursorPolicyLocator.Clear();
            _targeting.Cancel();
            if (!_initialized)
                return;

            if (_view != null)
            {
                _view.TabClicked -= OnTabClicked;
                _view.AbilityScoreClicked -= OnAbilityScoreClicked;
                _view.SkillClicked -= OnSkillClicked;
                _view.ActionClicked -= OnActionClicked;
                _view.AttackClicked -= OnAttackClicked;
                _view.FeatureClicked -= OnFeatureClicked;
                _view.CureRequested -= OnCureRequested;
                _view.AllyCureRequested -= BeginAllyCure;
                _view.HealingWordRequested -= BeginHealingWord;
                _view.MagicMissileRequested -= BeginMagicMissile;
                _view.GuidingBoltRequested -= BeginGuidingBolt;
                _view.InflictWoundsRequested -= BeginInflictWounds;
                _view.SpareTheDyingRequested -= BeginSpareTheDying;
                _targeting.Cancelled -= OnTargetingCancelled;
                _view.RestClicked -= OnRestClicked;
                _view.ClearLogClicked -= OnClearLogClicked;
                _view.LogEntryDeleteClicked -= OnLogEntryDeleteClicked;
                _view.MoveButtonClicked -= OnMoveButtonClicked;
                _view.CombatHitPointsAdjusted -= OnCombatHitPointsAdjusted;
                _view.CombatTemporaryHitPointsAdjusted -= OnCombatTemporaryHitPointsAdjusted;
                _view.CombatDeathSavesChanged -= OnCombatDeathSavesChanged;
                _view.CombatDeathSavesReset -= OnCombatDeathSavesReset;
                _view.CombatDeathSaveRolled -= OnCombatDeathSaveRolled;
                _view.CombatStabilized -= OnCombatStabilized;
                _view.CombatRevived -= OnCombatRevived;
                _view.CombatConditionToggled -= OnCombatConditionToggled;
                _view.ItemUseRequested -= OnItemUseRequested;
                _view.CombatInspirationChanged -= OnCombatInspirationChanged;
                _view.CombatExhaustionAdjusted -= OnCombatExhaustionAdjusted;
                _view.VisualTreeBound -= OnViewVisualTreeBound;
            }

            if (Model != null)
            {
                Model.StateChanged -= OnModelStateChanged;
            }

            UnbindEditButton();
            TeardownDmTools();
            UnbindLocalPlayerActorEvents();
            UnbindEncounterAuthority();
            UnbindActiveDataService();

            _initialized = false;
        }
        #endregion

        #region DM Tools

        private void OnViewVisualTreeBound()
        {
            SetupDmToolsIfNeeded();
            if (IsLocalPlayerDungeonMaster)
            {
                ApplyDmUiMode();
            }
            else
            {
                SyncLocalPlayerActorBinding();
            }

            RefreshDmPanelUi();
            RefreshEncounterTurnUi();
        }

        private void SetupDmToolsIfNeeded()
        {
            if (!IsLocalPlayerDungeonMaster || _dmToolsInitialized || _view == null)
                return;

            var dmPanel = _view.DmPanel;
            dmPanel.PlayerSelected += OnDmPlayerSelected;
            dmPanel.SpectateToggled += OnDmSpectateToggled;
            dmPanel.StartEncounterClicked += OnDmStartEncounterClicked;
            dmPanel.EndEncounterClicked += OnDmEndEncounterClicked;
            dmPanel.NextTurnClicked += OnDmNextTurnClicked;
            dmPanel.Enemies.SpawnRequested += OnEnemySpawnRequested;
            dmPanel.Enemies.ControlRequested += OnEnemyControlRequested;
            dmPanel.Enemies.RemoveRequested += OnEnemyRemoveRequested;
            dmPanel.Enemies.ResetRequested += OnEnemyResetRequested;

            ActorRegistry.ActorRegistered += OnActorRegistryChanged;
            ActorRegistry.ActorUnregistered += OnActorUnregistered;
            ActorRegistry.ActorUpdated += OnActorUpdated;
            dmPanel.SetVisible(true);
            DmToolsBootstrap.EnsureForLocalSession();
            _dmToolsInitialized = true;
        }

        private void ApplyDmUiMode()
        {
            if (_view == null)
                return;

            Model.SetCharacterSheetOpen(false);
            _view.SetPlayerHudVisible(false);
            _view.SetDmHudMode(true);
            ApplyDmCursorState();

            if (_playerInputs != null)
                _playerInputs.SetInputEnabled(false);
        }

        private static void ApplyDmCursorState()
        {
            CursorPolicyLocator.Apply(CursorLockMode.None);
        }

        private void TeardownDmTools()
        {
            if (!_dmToolsInitialized || _view == null)
                return;

            var dmPanel = _view.DmPanel;
            dmPanel.PlayerSelected -= OnDmPlayerSelected;
            dmPanel.SpectateToggled -= OnDmSpectateToggled;
            dmPanel.StartEncounterClicked -= OnDmStartEncounterClicked;
            dmPanel.EndEncounterClicked -= OnDmEndEncounterClicked;
            dmPanel.NextTurnClicked -= OnDmNextTurnClicked;
            dmPanel.Enemies.SpawnRequested -= OnEnemySpawnRequested;
            dmPanel.Enemies.ControlRequested -= OnEnemyControlRequested;
            dmPanel.Enemies.RemoveRequested -= OnEnemyRemoveRequested;
            dmPanel.Enemies.ResetRequested -= OnEnemyResetRequested;

            ActorRegistry.ActorRegistered -= OnActorRegistryChanged;
            ActorRegistry.ActorUnregistered -= OnActorUnregistered;
            ActorRegistry.ActorUpdated -= OnActorUpdated;
            dmPanel.SetVisible(false);
            _view.SetDmHudMode(false);
            _view.SetPlayerHudVisible(true);

            _dmToolsInitialized = false;
            ExitPlayerSpectate();
        }

        private void OnDmSpectateToggled()
        {
            if (DmPlayerSpectateLocator.IsSpectating)
            {
                ExitPlayerSpectate();
                return;
            }

            if (_selectedActorId == 0 || !CanSpectateActor(_selectedActorId))
                return;

            EnterPlayerSpectate(_selectedActorId);
        }

        private void EnterPlayerSpectate(ulong actorId)
        {
            _wasCharacterSheetOpenBeforeSpectate = Model != null && Model.IsCharacterSheetOpen;
            DmPlayerSpectateLocator.SetSpectating(actorId);
            Model.SetCharacterSheetOpen(false);
            RefreshDmPanelUi();
        }

        private void ExitPlayerSpectate()
        {
            if (!DmPlayerSpectateLocator.IsSpectating)
                return;

            DmPlayerSpectateGateway.ExitSpectate();

            if (_wasCharacterSheetOpenBeforeSpectate && _inspectedActor != null)
                Model.SetCharacterSheetOpen(true);

            _wasCharacterSheetOpenBeforeSpectate = false;
            RefreshDmPanelUi();
        }

        private static bool CanSpectateActor(ulong actorId) =>
            DmPlayerSpectateGateway.CanSpectateActor(actorId);

        private void OnActorRegistryChanged(IActor actor) => RefreshDmPanelUi();

        private void OnActorUpdated(IActor actor)
        {
            RefreshDmPanelUi();
            if (actor != null && actor == GetCombatTargetActor()) RefreshFeatureUses();
            if (actor == GetCombatTargetActor() && !CharacterCombatStateRules.CanMoveAndAct(
                    CharacterSheetAuthorityHelper.GetCombatState(actor)))
            {
                _targeting.Cancel();
                _encounterModeManager?.DisableMovementMode();
            }

            if (_inspectedActor != null && _inspectedActor.ActorId == actor.ActorId)
            {
                BindActiveDataService();
                RefreshInspectedCharacterSheetUi();
            }
        }

        private void OnActorUnregistered(IActor actor)
        {
            if (DmPlayerSpectateLocator.IsSpectating && actor.ActorId == DmPlayerSpectateLocator.SpectatedActorId)
                ExitPlayerSpectate();

            if (ReferenceEquals(_inspectedActor, actor))
                SetInspectedActor(null);
            RefreshDmPanelUi();
        }

        private void OnDmPlayerSelected(ulong actorId)
        {
            if (_selectedActorId == actorId)
                SetInspectedActor(null);
            else
                SetInspectedActor(ActorRegistry.GetById(actorId));
        }

        private void OnCombatHitPointsAdjusted(int delta)
        {
            var actor = GetCombatTargetActor();
            CharacterSheetAuthorityHelper.TryGetMutableAuthority(actor)?.RequestAdjustCurrentHitPoints(delta);
            RefreshCharacterSheetAfterCombatEdit();
        }

        private void OnCombatTemporaryHitPointsAdjusted(int delta)
        {
            var actor = GetCombatTargetActor();
            var authority = CharacterSheetAuthorityHelper.TryGetMutableAuthority(actor);
            if (authority == null)
                return;

            authority.RequestAdjustTemporaryHitPoints(delta);
            RefreshCharacterSheetAfterCombatEdit();
        }

        private void OnCombatDeathSavesChanged(int successes, int failures)
        {
            CharacterSheetAuthorityHelper.TryGetMutableAuthority(GetCombatTargetActor())
                ?.RequestSetDeathSaves(successes, failures);
            RefreshCharacterSheetAfterCombatEdit();
        }

        private void OnCombatDeathSavesReset()
        {
            CharacterSheetAuthorityHelper.TryGetMutableAuthority(GetCombatTargetActor())?.RequestResetDeathSaves();
            RefreshCharacterSheetAfterCombatEdit();
        }

        private void OnCombatDeathSaveRolled()
        {
            CharacterSheetAuthorityHelper.TryGetMutableAuthority(GetCombatTargetActor())?.RequestRollDeathSave();
            RefreshCharacterSheetAfterCombatEdit();
        }

        private void OnCombatStabilized()
        {
            CharacterSheetAuthorityHelper.TryGetMutableAuthority(GetCombatTargetActor())?.RequestStabilize();
            RefreshCharacterSheetAfterCombatEdit();
        }

        private void OnCombatRevived()
        {
            CharacterSheetAuthorityHelper.TryGetMutableAuthority(GetCombatTargetActor())?.RequestRevive(1);
            RefreshCharacterSheetAfterCombatEdit();
        }

        private void OnCombatConditionToggled(string conditionId)
        {
            CharacterSheetAuthorityHelper.TryGetMutableAuthority(GetCombatTargetActor())
                ?.RequestToggleCondition(conditionId);
            RefreshCharacterSheetAfterCombatEdit();
        }

        private void OnCombatInspirationChanged(bool hasInspiration)
        {
            CharacterSheetAuthorityHelper.TryGetMutableAuthority(GetCombatTargetActor())
                ?.RequestSetInspiration(hasInspiration);
            RefreshCharacterSheetAfterCombatEdit();
        }

        private void OnCombatExhaustionAdjusted(int delta)
        {
            var authority = CharacterSheetAuthorityHelper.TryGetMutableAuthority(GetCombatTargetActor());
            if (authority == null)
                return;

            authority.RequestAdjustExhaustionLevel(delta);
            RefreshCharacterSheetAfterCombatEdit();
        }

        private IActor GetCombatTargetActor()
        {
            if (IsLocalPlayerDungeonMaster)
                return _inspectedActor;

            return ActorRegistry.LocalActor;
        }

        private void RefreshCharacterSheetAfterCombatEdit()
        {
            if (IsLocalPlayerDungeonMaster)
            {
                RefreshInspectedCharacterSheetUi();
                RefreshDmPanelUi();
                return;
            }

            if (Model != null && Model.IsCharacterSheetOpen)
                UpdateCharacterSheetUI(GetActiveSheet());
        }

        private void OnDmStartEncounterClicked()
        {
            EncounterSessionLocator.Authority?.RequestStartTurnOrder();
        }

        private void OnDmEndEncounterClicked()
        {
            var authority = EncounterSessionLocator.Authority;
            if (authority != null && authority.IsEncounterActive)
                authority.RequestToggleEncounter();
        }

        private void OnDmNextTurnClicked()
        {
            EncounterSessionLocator.Authority?.RequestEndTurn();
        }

        private void BindEncounterAuthorityIfNeeded()
        {
            var authority = EncounterSessionLocator.Authority;
            if (ReferenceEquals(authority, _encounterAuthority))
                return;

            UnbindEncounterAuthority();
            _encounterAuthority = authority;
            if (_encounterAuthority == null)
            {
                RefreshEncounterTurnUi();
                return;
            }

            _encounterAuthority.EncounterActiveChanged += OnEncounterActiveChanged;
            _encounterAuthority.DeathSaveDueChanged += RefreshDeathSaveButton;
            _encounterAuthority.TurnActorChanged += OnTurnActorChanged;
            RefreshEncounterTurnUi();
            RefreshEncounterControls();
        }

        private void UnbindEncounterAuthority()
        {
            if (_encounterAuthority == null)
                return;

            _encounterAuthority.EncounterActiveChanged -= OnEncounterActiveChanged;
            _encounterAuthority.DeathSaveDueChanged -= RefreshDeathSaveButton;
            _encounterAuthority.TurnActorChanged -= OnTurnActorChanged;
            _encounterAuthority = null;
        }

        private void OnEncounterActiveChanged(bool isActive)
        {
            CursorPolicyLocator.Apply(CursorPolicyLocator.Resolve(
                IsLocalPlayerDungeonMaster, Model.IsCharacterSheetOpen, isActive));
            RefreshRestOptions();
            RefreshEncounterTurnUi();
            RefreshDmPanelUi();
            if (!isActive)
            {
                _combatController?.ResetActionEconomyForNewTurn();
                _targeting.Cancel();
            }
        }

        private void OnTurnActorChanged(ulong actorId)
        {
            RefreshEncounterTurnUi();
            RefreshDmPanelUi();
            _combatController?.ResetActionEconomyForNewTurn();
            _targeting.Cancel();
            if (_encounterModeManager != null && !_encounterModeManager.IsLocalTurnActive)
                _encounterModeManager.DisableMovementMode();
        }

        private void RefreshDeathSaveButton()
        {
            var actor = GetCombatTargetActor();
            if (actor == null || _view == null) return;
            var session = _encounterAuthority;
            _view.CombatSection.SetDeathSaveEnabled(CharacterCombatStateRules.CanRollDeathSave(
                CharacterSheetAuthorityHelper.GetCombatState(actor), session?.IsEncounterActive == true,
                actor.ActorId, session?.CurrentTurnActorId ?? 0, session?.DeathSaveDueActorId ?? 0));
        }

        private void RefreshEncounterTurnUi()
        {
            RefreshDeathSaveButton();
            RefreshFeatureUses();
            if (_view == null)
                return;

            var authority = EncounterSessionLocator.Authority;
            if (authority == null || !authority.IsEncounterActive)
            {
                _view.UpdateEncounterTurnIndicator(null, false);
                return;
            }

            if (!authority.HasActiveTurnOrder)
            {
                _view.UpdateEncounterTurnIndicator("Encounter active", true);
                return;
            }

            var actor = ActorRegistry.GetById(authority.CurrentTurnActorId);
            string turnName = actor != null
                ? CharacterSheetAuthorityHelper.GetDisplayName(actor)
                : $"Player {authority.CurrentTurnActorId}";
            bool isLocalTurn = _encounterModeManager != null && _encounterModeManager.IsLocalTurnActive;
            string suffix = isLocalTurn ? " (your turn)" : string.Empty;
            _view.UpdateEncounterTurnIndicator($"{turnName}'s turn{suffix}", true);
        }

        private void SetInspectedActor(IActor actor)
        {
            CloseSheetEditor();
            _controlledEnemyId = 0;
            _targeting.Cancel();
            _encounterModeManager?.DisableMovementMode();
            if (actor == null && DmPlayerSpectateLocator.IsSpectating)
                ExitPlayerSpectate();

            if (_inspectedActor != actor)
                _view.ResetInspectionDetails();
            _view.SetRestProvisions(false);
            _inspectedActor = actor;
            _selectedActorId = actor?.ActorId ?? 0;

            if (actor != null && DmPlayerSpectateLocator.IsSpectating)
            {
                if (CanSpectateActor(actor.ActorId))
                    DmPlayerSpectateLocator.SetSpectating(actor.ActorId);
                else
                    ExitPlayerSpectate();
            }

            BindActiveDataService();
            RefreshDmPanelUi();

            if (actor != null)
            {
                RefreshInspectedCharacterSheetUi();
                Model.SetCharacterSheetOpen(true);
                _view.SetMoveButtonVisible(false);
            }
            else
            {
                Model.SetCharacterSheetOpen(false);
            }
        }

        private void RefreshInspectedCharacterSheetUi()
        {
            if (!IsLocalPlayerDungeonMaster || _inspectedActor == null)
                return;

            UpdateCharacterSheetUI(GetActiveSheet());
        }

        private void RefreshDmPanelUi()
        {
            if (!IsLocalPlayerDungeonMaster || _view == null)
                return;

            if (!_dmToolsInitialized)
                SetupDmToolsIfNeeded();

            _view.DmPanel.SetVisible(true);
            _view.DmPanel.RefreshPlayerList(BuildDmPlayerRows());
            RefreshEnemyControls();
            RefreshEncounterControls();
            RefreshSpectateControls();
        }

        private void RefreshSpectateControls()
        {
            if (!IsLocalPlayerDungeonMaster || _view == null)
                return;

            bool hasSelection = _selectedActorId != 0;
            bool isSpectating = DmPlayerSpectateLocator.IsSpectating;
            _view.DmPanel.SetSpectateControl(
                hasSelection,
                isSpectating,
                hasSelection && CanSpectateActor(_selectedActorId));
        }

        private void RefreshEncounterControls()
        {
            if (!IsLocalPlayerDungeonMaster || _view == null)
                return;

            var authority = EncounterSessionLocator.Authority;
            bool isActive = authority != null && authority.IsEncounterActive;
            bool hasTurnOrder = authority != null && authority.HasActiveTurnOrder;
            _view.DmPanel.SetEncounterControls(isActive, hasTurnOrder);
        }

        private List<DmPlayerRowState> BuildDmPlayerRows()
        {
            var rows = new List<DmPlayerRowState>();
            var actors = ActorRegistry.Actors;
            var authority = EncounterSessionLocator.Authority;
            ulong currentTurnActorId = authority != null && authority.HasActiveTurnOrder
                ? authority.CurrentTurnActorId
                : 0;

            for (int i = 0; i < actors.Count; i++)
            {
                var actor = actors[i];
                if (actor == null)
                    continue;

                var combat = CharacterSheetAuthorityHelper.GetCombatState(actor);
                int maxHp = CharacterSheetAuthorityHelper.GetMaxHitPoints(actor);

                rows.Add(new DmPlayerRowState
                {
                    ActorId = actor.ActorId,
                    DisplayName = CharacterSheetAuthorityHelper.GetDisplayName(actor),
                    CurrentHp = combat.CurrentHitPoints,
                    MaxHp = maxHp,
                    TemporaryHp = combat.TemporaryHitPoints,
                    IsEnemy = IsDmEnemy(actor),
                    StatusSummary = CharacterCombatStatusFormatter.FormatSummary(combat, maxHp),
                    IsSelected = actor.ActorId == _selectedActorId,
                    IsCurrentTurn = actor.ActorId == currentTurnActorId,
                });
            }

            return rows;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!_initialized || !hasFocus) return;
            UpdateCursorState(Model.IsCharacterSheetOpen);
            if (IsLocalPlayerDungeonMaster) EnsureDmHudInteractive();
        }

        private void EnsureDmHudInteractive()
        {
            if (_view == null)
                return;

            _view.Show();
            _view.SetDmHudMode(true);
            _view.DmPanel.SetVisible(true);
        }

        private IPlayerDataService GetActiveDataService()
        {
            if (_inspectedActor?.DataService != null)
                return _inspectedActor.DataService;

            return _localDataService ?? PlayerDataServiceLocator.Service;
        }

        private ICharacterSheet GetActiveSheet() => GetActiveDataService()?.GetCharacterSheet();

        private void BindActiveDataService()
        {
            var next = GetActiveDataService();
            if (ReferenceEquals(_boundDataService, next))
                return;

            UnbindActiveDataService();
            _boundDataService = next;
            if (_boundDataService != null)
                _boundDataService.CharacterSheetChanged += OnCharacterSheetChanged;
        }

        private void UnbindActiveDataService()
        {
            if (_boundDataService == null)
                return;

            _boundDataService.CharacterSheetChanged -= OnCharacterSheetChanged;
            _boundDataService = null;
        }

        #endregion

        #region Local Player Actor Binding

        private void BindLocalPlayerActorEvents()
        {
            if (IsLocalPlayerDungeonMaster)
                return;

            ActorRegistry.ActorRegistered += OnLocalPlayerActorLifecycleChanged;
            ActorRegistry.ActorUpdated += OnLocalPlayerActorLifecycleChanged;
            SyncLocalPlayerActorBinding();
        }

        private void UnbindLocalPlayerActorEvents()
        {
            ActorRegistry.ActorRegistered -= OnLocalPlayerActorLifecycleChanged;
            ActorRegistry.ActorUpdated -= OnLocalPlayerActorLifecycleChanged;
        }

        private void OnLocalPlayerActorLifecycleChanged(IActor actor)
        {
            if (IsLocalPlayerDungeonMaster || actor == null || !actor.IsLocalPlayer)
                return;

            SyncLocalPlayerActorBinding();
        }

        private void SyncLocalPlayerActorBinding()
        {
            var localActor = ActorRegistry.LocalActor;
            if (localActor == null)
                return;

            _localDataService = localActor.DataService ?? PlayerDataServiceLocator.Service;
            BindActiveDataService();

            if (_playerInputs == null)
                _playerInputs = ResolvePlayerInputs();

            if (_view != null && _initialized)
                UpdateCharacterSheetUI(GetActiveSheet());
        }

        #endregion

        #region Input Handling
        private void Update()
        {
            if (!_initialized || _sheetEditor != null)
                return;

            BindEncounterAuthorityIfNeeded();

            if (_view != null && _view.IsFieldEditing)
            {
                if (!IsLocalPlayerDungeonMaster) UpdateLookInputState();
                if (_keyboardNavigationService.HasSelection)
                {
                    _keyboardNavigationService.Reset();
                    _view.ClearButtonSelection(Model.State.CharacterSheetTabIndex);
                }
                return;
            }

#if ENABLE_INPUT_SYSTEM
            if (Model.IsCharacterSheetOpen && Keyboard.current is Keyboard keyboard)
            {
                for (int index = 0; index <= InGameUIModel.MAX_TAB_INDEX; index++)
                {
                    if (!keyboard[Key.Digit1 + index].wasPressedThisFrame) continue;
                    OnTabClicked(index);
                    return;
                }
            }
#endif
            if (IsLocalPlayerDungeonMaster)
            {
#if ENABLE_INPUT_SYSTEM
                HandleDmKeyboardInput();
                if (IsControllingInspectedEnemy) HandleTargetingInput();
#endif
                return;
            }

            UpdateLookInputState();

#if ENABLE_INPUT_SYSTEM
            HandleMouseMovement();
            HandleKeyboardInput();
            HandleTargetingInput();
#endif
        }

        private void LateUpdate()
        {
            if (_sheetEditor != null) return;
            if (!_initialized || (IsLocalPlayerDungeonMaster && !IsControllingInspectedEnemy) || _combatController == null)
                return;

#if ENABLE_INPUT_SYSTEM
            if (_targeting.IsActive)
            {
                var mouse = Mouse.current;
                if (mouse != null)
                {
                    if (UIInputGateLocator.ShouldBlockInput())
                        _targeting.ClearHover();
                    else
                        _targeting.Hover(GetGameplayCamera(), mouse.position.ReadValue());
                }
            }
#endif

            ProcessTargetClick();
        }

        private void UpdateLookInputState()
        {
            if (_playerInputs == null)
                return;

            bool pointerGatesLook = IsEncounterModeActive()
                || (Model != null && Model.IsCharacterSheetOpen);

            _playerInputs.cursorInputForLook = pointerGatesLook
                ? !UIInputGateLocator.ShouldBlockInput()
                : true;
        }

        private bool IsEncounterModeActive()
        {
            if (_encounterModeManager == null)
            {
                _encounterModeManager = FindAnyObjectByType<EncounterModeManager>();
            }

            return _encounterModeManager != null && _encounterModeManager.IsEncounterModeActive;
        }

#if ENABLE_INPUT_SYSTEM
        private void HandleDmKeyboardInput()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (keyboard.escapeKey.wasPressedThisFrame && DmPlayerSpectateLocator.IsSpectating)
            {
                ExitPlayerSpectate();
                return;
            }

            if (keyboard.vKey.wasPressedThisFrame && _selectedActorId != 0)
            {
                OnDmSpectateToggled();
                return;
            }

            if (_inspectedActor == null)
                return;

            if (keyboard.tabKey.wasPressedThisFrame)
            {
                Model.ToggleCharacterSheet();
                if (!Model.IsCharacterSheetOpen && _keyboardNavigationService != null)
                    _keyboardNavigationService.Reset();
            }
        }

        /// <summary>
        /// Handles mouse movement to clear keyboard selection when mouse is used.
        /// Delegates to KeyboardNavigationService to follow Single Responsibility Principle.
        /// </summary>
        private void HandleMouseMovement()
        {
            if (!Model.IsCharacterSheetOpen || _view == null || _keyboardNavigationService == null)
                return;

            bool isMouseOverUI = _view.IsMouseOverCharacterSheet();
            bool selectionCleared = _keyboardNavigationService.HandleMouseMovement(
                Model.IsCharacterSheetOpen, 
                isMouseOverUI
            );

            if (selectionCleared)
            {
                _view.ClearButtonSelection(Model.State.CharacterSheetTabIndex);
            }
        }

        /// <summary>
        /// Handles keyboard input for UI navigation.
        /// </summary>
        private void HandleKeyboardInput()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (keyboard.tabKey.wasPressedThisFrame)
            {
                Model.ToggleCharacterSheet();
                // Reset button selection when closing
                if (!Model.IsCharacterSheetOpen && _keyboardNavigationService != null)
                {
                    _keyboardNavigationService.Reset();
                }
                return;
            }

            // WASD and Arrow key navigation when character sheet is open
            if (Model.IsCharacterSheetOpen && _view != null && _keyboardNavigationService != null)
            {
                // Tab navigation: A/Left Arrow = previous tab, D/Right Arrow = next tab
                bool navigateLeft = keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame;
                bool navigateRight = keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame;
                
                if (navigateRight)
                {
                    Model.NextTab();
                    _keyboardNavigationService.Reset();
                    _view.ClearButtonSelection(Model.State.CharacterSheetTabIndex);
                }
                else if (navigateLeft)
                {
                    Model.PreviousTab();
                    _keyboardNavigationService.Reset();
                    _view.ClearButtonSelection(Model.State.CharacterSheetTabIndex);
                }

                // Button navigation: W/Up Arrow = previous button, S/Down Arrow = next button
                bool navigateUp = keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed;
                bool navigateDown = keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed;
                
                // If keyboard navigation is starting and no button is currently selected,
                // check if mouse is hovering over a button and start from there
                if ((navigateUp || navigateDown) && !_keyboardNavigationService.HasSelection)
                {
                    int hoveredIndex = _view.GetHoveredButtonIndex(Model.State.CharacterSheetTabIndex);
                    if (hoveredIndex >= 0)
                    {
                        _keyboardNavigationService.SetSelectedButtonIndex(hoveredIndex);
                        // Update view immediately to show the hovered button as selected
                        _view.SetSelectedButtonIndex(Model.State.CharacterSheetTabIndex, hoveredIndex);
                    }
                }
                
                // Delegate button navigation to service
                var buttons = _view.GetButtonsInTab(Model.State.CharacterSheetTabIndex);
                int newSelectedIndex = _keyboardNavigationService.HandleButtonNavigation(
                    buttons.Count, 
                    navigateUp, 
                    navigateDown
                );

                // Update view if selection changed
                if (newSelectedIndex >= 0)
                {
                    _view.SetSelectedButtonIndex(Model.State.CharacterSheetTabIndex, newSelectedIndex);
                }

                // Enter key: Activate selected button
                if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
                {
                    int selectedIndex = _keyboardNavigationService.SelectedButtonIndex;
                    if (selectedIndex >= 0)
                    {
                        _view.ActivateSelectedButton(Model.State.CharacterSheetTabIndex, selectedIndex);
                    }
                }
            }
            else
            {
                // Reset key state when character sheet is closed
                if (_keyboardNavigationService != null)
                {
                    _keyboardNavigationService.ResetKeyState();
                }
            }
        }
#endif
        #endregion

        #region Model Event Handlers
        private void OnModelStateChanged(InGameUIState state)
        {
            if (!state.IsCharacterSheetOpen) CloseSheetEditor();
            if (IsLocalPlayerDungeonMaster)
            {
                _view.UpdateView(state);
                if (state.IsCharacterSheetOpen)
                    StartCoroutine(RefreshUIAfterDelay(0.1f));
                ApplyDmCursorState();
                UpdateCursorState(state.IsCharacterSheetOpen);
                return;
            }

            _view.UpdateView(state);
            
            // Refresh UI data when character sheet opens
            if (state.IsCharacterSheetOpen)
            {
                // Small delay to ensure UI is fully visible before updating
                StartCoroutine(RefreshUIAfterDelay(0.1f));
            }
            
            // Keep the action map enabled for UI Toolkit; look input is filtered separately.
            UpdatePlayerInput(state.IsCharacterSheetOpen);
            UpdateCursorState(state.IsCharacterSheetOpen);
            
            // Restore cursor input for look when character sheet closes outside encounter mode.
            if (!state.IsCharacterSheetOpen && _playerInputs != null && !IsEncounterModeActive())
            {
                _playerInputs.cursorInputForLook = true;
            }
        }

        /// <summary>
        /// Refreshes the UI after a short delay to ensure elements are visible.
        /// </summary>
        private System.Collections.IEnumerator RefreshUIAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            
            var sheet = GetActiveSheet();
            UpdateCharacterSheetUI(sheet);
        }
        #endregion

        #region UI State Management
        /// <summary>
        /// Updates cursor lock state and visibility based on character sheet state.
        /// Shows cursor when sheet opens, hides it when sheet closes.
        /// Uses Confined mode when open so UI and tactical controls remain clickable.
        /// </summary>
        private void UpdateCursorState(bool isCharacterSheetOpen)
        {
            CursorPolicyLocator.Apply(CursorPolicyLocator.Resolve(
                IsLocalPlayerDungeonMaster, isCharacterSheetOpen, IsEncounterModeActive()));
        }

        /// <summary>
        /// Updates player input enabled state based on UI visibility.
        /// Look input is filtered per-frame so encounter mode and the character sheet can share
        /// the cursor with HUD panels while still allowing camera control over the world.
        /// Movement input is handled by PlayerController which checks if character sheet is open.
        /// </summary>
        private void UpdatePlayerInput(bool isUIOpen)
        {
            // The networked player spawns after this presenter's Awake, so resolve the
            // PlayerInputs lazily (preferring the local player's actor) and retry on later
            // state changes instead of warning.
            if (_playerInputs == null)
            {
                _playerInputs = ResolvePlayerInputs();
            }

            if (_playerInputs == null)
            {
                return;
            }

            // Keep input enabled so camera control and UI input still work
            // PlayerController will check if character sheet is open and conditionally use movement input
            // This follows SOLID principles - input system remains unchanged, PlayerController decides usage
            _playerInputs.SetInputEnabled(true);
        }

        /// <summary>
        /// Finds the local player's PlayerInputs. Prefers the local actor's GameObject so we
        /// never bind to a remote player's (disabled) input component.
        /// </summary>
        private PlayerInputs ResolvePlayerInputs()
        {
            var localActor = Actors.ActorRegistry.LocalActor;
            if (localActor?.Transform != null)
            {
                var actorInputs = localActor.Transform.GetComponent<PlayerInputs>();
                if (actorInputs != null)
                {
                    return actorInputs;
                }
            }

            return FindAnyObjectByType<PlayerInputs>();
        }
        #endregion

        #region Player Data Event Handlers

        /// <summary>
        /// Called when the character sheet changes. Updates UI to reflect new data.
        /// </summary>
        private void OnCharacterSheetChanged(ICharacterSheet sheet)
        {
            if (IsLocalPlayerDungeonMaster)
            {
                if (_inspectedActor != null)
                    UpdateCharacterSheetUI(sheet);
                RefreshDmPanelUi();
                return;
            }

            UpdateCharacterSheetUI(sheet);
        }

        /// <summary>
        /// Updates the character sheet UI from the current character sheet.
        /// </summary>
        private void UpdateCharacterSheetUI(ICharacterSheet sheet)
        {
            if (_view == null || sheet == null)
            {
                Debug.LogWarning("InGameUIPresenter: Cannot update UI - view or sheet is null");
                return;
            }

            if (!_view.EnsureReadyForSheetUpdate())
                return;

            var root = _view.Root;
            if (root == null)
            {
                Debug.LogWarning("InGameUIPresenter: Cannot update UI - root element is null");
                return;
            }

            CharacterSheetUIUpdater.UpdateCharacterSheet(root, sheet, sheet.RulesetId);
            BindEditButton(root);

            var targetActor = IsLocalPlayerDungeonMaster ? _inspectedActor : ActorRegistry.LocalActor;
            BindInventory(targetActor);
            if (targetActor != null)
            {
                var combat = CharacterSheetAuthorityHelper.GetCombatState(targetActor);
                _view.BindCombatSection(combat, CharacterSheetAuthorityHelper.GetMaxHitPoints(targetActor), targetActor.ActorId);
                RefreshDeathSaveButton();
                RefreshFeatureUses();
                RefreshRestOptions();
            }

            _view.SetMoveButtonVisible(!IsLocalPlayerDungeonMaster || IsControllingInspectedEnemy);

            if (_inspectedActor == null
                && _encounterModeManager != null
                && _encounterModeManager.IsEncounterModeActive)
            {
                _encounterModeManager.RefreshMovementDisplay();
            }
        }

        #endregion

        #region View Event Handlers
        private void OnTabClicked(int tabIndex)
        {
            if (Model.State.CharacterSheetTabIndex == tabIndex) return;
            _keyboardNavigationService.Reset();
            Model.SetTab(tabIndex);
        }

        private void OnAbilityScoreClicked(string abilityName) => _actionLog.RollAbilityCheck(abilityName);

        private void OnSkillClicked(string skillName) => _actionLog.RollSkillCheck(skillName);

        private bool IsUnconsciousInEncounter()
        {
            var actor = GetCombatTargetActor();
            return _encounterModeManager != null && _encounterModeManager.IsEncounterModeActive &&
                actor != null && !CharacterCombatStateRules.CanMoveAndAct(CharacterSheetAuthorityHelper.GetCombatState(actor));
        }

        private void OnActionClicked(string actionName)
        {
            if (IsUnconsciousInEncounter()) return;
            if (IsLocalPlayerDungeonMaster && !IsControllingInspectedEnemy) return;
            if (actionName == "Use Object")
            {
                BeginWorldInteraction();
                return;
            }
            if (actionName == RangedAttack.FireBolt.AttackId)
            {
                if (RangedAttack.CanUseFireBolt(GetCombatTargetActor()?.Sheet))
                    BeginAttackTargeting(true);
                return;
            }
            if (actionName == RangedAttack.ChillTouch.AttackId)
            {
                if (RangedAttack.CanUseChillTouch(GetCombatTargetActor()?.Sheet))
                    BeginAttackTargeting(false, RangedAttack.ChillTouch);
                return;
            }
            if (actionName == RangedAttack.RayOfFrost.AttackId)
            {
                if (RangedAttack.CanUseRayOfFrost(GetCombatTargetActor()?.Sheet))
                    BeginAttackTargeting(false, RangedAttack.RayOfFrost);
                return;
            }
            if (actionName == "Attack")
            {
                BeginAttackTargeting();
                return;
            }

            _actionLog.LogAction(actionName);

            // Handle Dash action - double movement speed
            if (actionName == "Dash" && _encounterModeManager != null)
            {
                if (!_encounterModeManager.IsLocalTurnActive)
                    return;

                _encounterModeManager.SetDashActive(true);
            }
        }

        private void OnTargetingCancelled()
        {
            _surfaceSpell = CombatProp.None;
            _view.HideInteraction();
            _view.SetAttackPromptVisible(false);
        }

        private void BeginAttackTargeting(bool fireBolt = false, RangedAttack rangedAttack = null)
        {
            if (_combatController == null)
                return;

            if (_encounterModeManager != null
                && _encounterModeManager.IsEncounterModeActive
                && !_encounterModeManager.IsLocalTurnActive)
            {
                var sheet = GetActiveSheet();
                string name = sheet?.CharacterName ?? "You";
                _view.AddLogEntry(_gameLogService.FormatCombatActionResult(
                    CombatActionResult.Failed(CombatFailureReason.NotYourTurn, name, string.Empty,
                        rangedAttack?.DisplayName ?? (fireBolt ? RangedAttack.FireBolt.DisplayName : LongswordAttackDefinition.ForSheet(sheet).DisplayName))));
                return;
            }

            if (!_combatController.CanBeginEncounterAttack())
            {
                var sheet = GetActiveSheet();
                string name = sheet?.CharacterName ?? "You";
                _view.AddLogEntry(_gameLogService.FormatCombatActionResult(
                    CombatActionResult.Failed(
                        CombatFailureReason.ActionAlreadyUsed,
                        name,
                        string.Empty,
                        rangedAttack?.DisplayName ?? (fireBolt ? RangedAttack.FireBolt.DisplayName : LongswordAttackDefinition.ForSheet(sheet).DisplayName))));
                return;
            }

            if (_encounterModeManager != null && _encounterModeManager.IsMovementModeActive)
                _encounterModeManager.DisableMovementMode();

            if (rangedAttack == RangedAttack.ChillTouch) _combatController.BeginChillTouchTargeting();
            else if (rangedAttack == RangedAttack.RayOfFrost) _combatController.BeginRayOfFrostTargeting();
            else if (fireBolt) _combatController.BeginFireBoltTargeting();
            else _combatController.BeginEquippedAttackTargeting();
            // Exploration needs the open sheet to keep the pointer unlocked.
            if (IsEncounterModeActive() && !IsLocalPlayerDungeonMaster)
                Model.SetCharacterSheetOpen(false);
            var attack = _combatController.ActiveAttack;
            ShowCombatPick(CombatProp.None, attack?.DisplayName, (attack as RangedAttack)?.Feet ?? 5);
            _view.SetAttackPromptVisible(true);
        }

        private void OnAttackClicked(string weaponName)
        {
            _actionLog.RollAttack(weaponName);
            // Manual rolls have no authoritative target or impact.
            var prop = CombatGear.Weapon(weaponName);
            if (prop is CombatProp.Bow or CombatProp.Axe or CombatProp.Sword or CombatProp.Staff)
                CombatGesture.Play(GetCombatTargetActor()?.Transform, prop,
                    CombatGear.Wears(GetActiveSheet() as DnD5eCharacterData, CombatProp.Shield), manual: true);
        }

        private void OnFeatureClicked(LimitedFeature feature, bool refund, int amount)
        {
            var authority = CharacterSheetAuthorityHelper.TryGetMutableAuthority(GetCombatTargetActor());
            if (authority == null || GetActiveSheet() is not DnD5eCharacterData sheet) return;
            authority.RequestFeatureUse(feature, refund, amount);
            foreach (var pool in FeatureUseRules.Pools(sheet))
                if (pool.Id == feature)
                    _actionLog.LogFeature(feature == LimitedFeature.LayOnHands ? $"{pool.Name} · {amount} HP" : pool.Name, refund);
            RefreshCharacterSheetAfterCombatEdit();
        }

        private void OnCureRequested()
        {
            if (CharacterSheetAuthorityHelper.TryGetMutableAuthority(GetCombatTargetActor())
                is not ICureWoundsCaster caster || !caster.CanRequestCast) return;
            _targeting.Cancel();
            caster.RequestCureWounds(GetCombatTargetActor(), ShowCastResult);
        }

        private void BeginHealingWord()
        {
            var source = GetCombatTargetActor();
            if (CharacterSheetAuthorityHelper.TryGetMutableAuthority(source)
                is not IHealingWordCaster caster || !caster.CanRequestCast) return;
            _encounterModeManager?.DisableMovementMode();
            _targeting.BeginActor(source, _actorPicker, target =>
            {
                _view.HideInteraction();
                caster.RequestHealingWord(target, ShowHealingWordResult);
            });
            if (IsEncounterModeActive()) Model.SetCharacterSheetOpen(false);
            ShowCombatPick(CombatProp.HealingWord, "Healing Word", 60);
        }

        private void ShowHealingWordResult(string message)
        {
            if (_view != null) _view.AddLogEntry(_gameLogService.FormatAction("Healing Word", message));
        }

        private void BeginMagicMissile()
        {
            var source = GetCombatTargetActor();
            if (CharacterSheetAuthorityHelper.TryGetMutableAuthority(source)
                is not IMagicMissileCaster caster || !caster.CanRequestCast) return;
            _encounterModeManager?.DisableMovementMode();
            _targeting.BeginActor(source, _actorPicker, target =>
            {
                _view.HideInteraction();
                caster.RequestMagicMissile(target, ShowMagicMissileResult);
            });
            if (IsEncounterModeActive()) Model.SetCharacterSheetOpen(false);
            ShowCombatPick(CombatProp.Missile, "Magic Missile", MagicMissileRules.RangeFeet);
        }

        private void ShowMagicMissileResult(string message)
        {
            if (_view != null) _view.AddLogEntry(_gameLogService.FormatAction("Magic Missile", message));
        }

        private void BeginGuidingBolt()
        {
            var source = GetCombatTargetActor();
            if (CharacterSheetAuthorityHelper.TryGetMutableAuthority(source)
                is not IGuidingBoltCaster caster || !caster.CanRequestCast) return;
            _encounterModeManager?.DisableMovementMode();
            _targeting.BeginActor(source, _actorPicker, target =>
            {
                _view.HideInteraction();
                caster.RequestGuidingBolt(target, ShowGuidingBoltResult);
            });
            if (IsEncounterModeActive()) Model.SetCharacterSheetOpen(false);
            ShowCombatPick(CombatProp.GuidingBolt, "Guiding Bolt", 120);
        }

        private void ShowGuidingBoltResult(string message)
        {
            if (_view != null) _view.AddLogEntry(_gameLogService.FormatAction("Guiding Bolt", message));
        }

        private void BeginInflictWounds()
        {
            var source = GetCombatTargetActor();
            if (CharacterSheetAuthorityHelper.TryGetMutableAuthority(source)
                is not IInflictWoundsCaster caster || !caster.CanRequestCast) return;
            _encounterModeManager?.DisableMovementMode();
            _targeting.BeginActor(source, _actorPicker, target =>
            {
                _view.HideInteraction();
                caster.RequestInflictWounds(target, ShowInflictWoundsResult);
            });
            if (IsEncounterModeActive()) Model.SetCharacterSheetOpen(false);
            ShowCombatPick(CombatProp.NecroticWounds, "Inflict Wounds", InflictWoundsRules.RangeFeet);
        }

        private void ShowInflictWoundsResult(string message)
        {
            if (_view != null) _view.AddLogEntry(_gameLogService.FormatAction("Inflict Wounds", message));
        }

        private void BeginSpareTheDying()
        {
            var source = GetCombatTargetActor();
            if (CharacterSheetAuthorityHelper.TryGetMutableAuthority(source)
                is not ISpareTheDyingCaster caster || !caster.CanRequestCast) return;
            _encounterModeManager?.DisableMovementMode();
            _targeting.BeginActor(source, _actorPicker, target =>
            {
                _view.HideInteraction();
                caster.RequestSpareTheDying(target, ShowSpareTheDyingResult);
            });
            if (IsEncounterModeActive()) Model.SetCharacterSheetOpen(false);
            ShowCombatPick(CombatProp.SpareTheDying, "Spare the Dying", 5);
        }

        private void ShowSpareTheDyingResult(string message)
        {
            if (_view != null) _view.AddLogEntry(_gameLogService.FormatAction("Spare the Dying", message));
        }

        private void RefreshFeatureUses()
        {
            var actor = GetCombatTargetActor();
            if (actor == null || _view == null || GetActiveSheet() is not DnD5eCharacterData sheet) return;
            var state = CharacterSheetAuthorityHelper.GetCombatState(actor);
            bool dm = IsLocalPlayerDungeonMaster;
            bool onTurn = _encounterAuthority == null || EncounterTurnPolicy.CanAct(
                _encounterAuthority.IsEncounterActive, _encounterAuthority.CurrentTurnActorId, actor.ActorId);
            _view.BindFeatureUses(FeatureUseRules.Pools(sheet), state.Features,
                dm || (onTurn && CharacterCombatStateRules.CanMoveAndAct(state)), dm, sheet);
            var caster = CharacterSheetAuthorityHelper.GetAuthority(actor) as ICureWoundsCaster;
            string blocked = caster?.CanRequestCast != true ? "Only the owning player can cast" :
                CureWoundsRules.BlockReason(sheet, state, onTurn,
                    _encounterAuthority?.IsEncounterActive != true || caster.HasCastAction);
            _view.BindFireBolt(RangedAttack.CanUseFireBolt(sheet) ? RangedAttack.FireDice(sheet.level) : 0,
                onTurn && CharacterCombatStateRules.CanMoveAndAct(state) && _combatController?.CanBeginEncounterAttack() == true);
            _view.BindChillTouch(RangedAttack.CanUseChillTouch(sheet) ? RangedAttack.ChillTouchDice(sheet.level) : 0,
                onTurn && CharacterCombatStateRules.CanMoveAndAct(state) && _combatController?.CanBeginEncounterAttack() == true);
            _view.BindRayOfFrost(RangedAttack.CanUseRayOfFrost(sheet) ? RangedAttack.RayOfFrostDice(sheet.level) : 0,
                onTurn && CharacterCombatStateRules.CanMoveAndAct(state) && _combatController?.CanBeginEncounterAttack() == true);
            _view.BindCureWounds(CureWoundsRules.FirstLevelSlots(sheet), state.Features.FirstLevelSlotsSpent,
                sheet.charismaModifier, blocked, state.CurrentHitPoints < CharacterHitPoints.GetDisplayMaxHp(sheet));
            var healingWordCaster = CharacterSheetAuthorityHelper.GetAuthority(actor) as IHealingWordCaster;
            string healingWordBlocked = healingWordCaster?.CanRequestCast != true ? "Only the owning player can cast" :
                HealingWordRules.BlockReason(sheet, state, onTurn,
                    _encounterAuthority?.IsEncounterActive != true || healingWordCaster.HasCastBonusAction);
            _view.BindHealingWord(HealingWordRules.FirstLevelSlots(sheet), state.Features.FirstLevelSlotsSpent,
                sheet.GetAbilityModifier(sheet.cureWoundsAbility), healingWordBlocked);
            var magicMissileCaster = CharacterSheetAuthorityHelper.GetAuthority(actor) as IMagicMissileCaster;
            string magicMissileBlocked = magicMissileCaster?.CanRequestCast != true ? "Only the owning player can cast" :
                MagicMissileRules.BlockReason(sheet, state, onTurn,
                    _encounterAuthority?.IsEncounterActive != true || magicMissileCaster.HasCastAction);
            _view.BindMagicMissile(MagicMissileRules.FirstLevelSlots(sheet), state.Features.FirstLevelSlotsSpent,
                magicMissileBlocked);
            var guidingBoltCaster = CharacterSheetAuthorityHelper.GetAuthority(actor) as IGuidingBoltCaster;
            string guidingBoltBlocked = guidingBoltCaster?.CanRequestCast != true ? "Only the owning player can cast" :
                GuidingBoltRules.BlockReason(sheet, state, onTurn,
                    _encounterAuthority?.IsEncounterActive != true || guidingBoltCaster.HasCastAction);
            _view.BindGuidingBolt(GuidingBoltRules.FirstLevelSlots(sheet), state.Features.FirstLevelSlotsSpent,
                GuidingBoltRules.SpellAttackBonus(sheet), guidingBoltBlocked);
            var inflictWoundsCaster = CharacterSheetAuthorityHelper.GetAuthority(actor) as IInflictWoundsCaster;
            string inflictWoundsBlocked = inflictWoundsCaster?.CanRequestCast != true ? "Only the owning player can cast" :
                InflictWoundsRules.BlockReason(sheet, state, onTurn,
                    _encounterAuthority?.IsEncounterActive != true || inflictWoundsCaster.HasCastAction);
            _view.BindInflictWounds(InflictWoundsRules.FirstLevelSlots(sheet), state.Features.FirstLevelSlotsSpent,
                InflictWoundsRules.SpellAttackBonus(sheet), inflictWoundsBlocked);
            var spareTheDyingCaster = CharacterSheetAuthorityHelper.GetAuthority(actor) as ISpareTheDyingCaster;
            string spareTheDyingBlocked = spareTheDyingCaster?.CanRequestCast != true ? "Only the owning player can cast" :
                SpareTheDyingRules.BlockReason(sheet, state, onTurn,
                    _encounterAuthority?.IsEncounterActive != true || spareTheDyingCaster.HasCastAction);
            _view.BindSpareTheDying(SpareTheDyingRules.HasSpareTheDying(sheet), spareTheDyingBlocked);
        }

        private void RefreshRestOptions()
        {
            var actor = GetCombatTargetActor();
            if (actor == null || _view == null || GetActiveSheet() is not DnD5eCharacterData sheet) return;
            var state = CharacterSheetAuthorityHelper.GetCombatState(actor);
            var dice = CharacterRestRules.HitDice(sheet, state.HitDiceUsed);
            bool inEncounter = _encounterAuthority?.IsEncounterActive ?? _encounterModeManager?.IsEncounterModeActive ?? false;
            bool allowed = CharacterRestRules.CanRest(state, inEncounter) && EnemyRoster?.CanControlEnemy(actor.ActorId) != true;
            string summary = dice.total == 0 ? "Hit Dice unavailable" :
                $"Hit Dice   {System.Math.Max(0, dice.total - state.HitDiceUsed)} / {dice.total}";
            if (dice.nextSides > 0)
                summary += $"   ·   Next 1d{dice.nextSides} {sheet.constitutionModifier:+0;-0;+0}";
            if (!allowed) summary = inEncounter ? "Rest after the encounter" : "Rest unavailable";
            _view.BindRestOptions(summary, allowed && dice.nextSides > 0 &&
                state.CurrentHitPoints < CharacterSheetAuthorityHelper.GetMaxHitPoints(actor), allowed);
        }

        private void OnRestClicked(RestKind kind)
        {
            var authority = CharacterSheetAuthorityHelper.TryGetMutableAuthority(GetCombatTargetActor());
            if (authority == null) return;
            authority.RequestRest(kind);
            _actionLog.LogRest(kind == RestKind.SpendHitDie ? "Short rest · requested 1 Hit Die" :
                kind == RestKind.ShortRest ? "Short rest requested" : "Long rest requested");
            RefreshCharacterSheetAfterCombatEdit();
        }

        private void OnClearLogClicked() => _actionLog.ClearLog();

        private void OnLogEntryDeleteClicked(UnityEngine.UIElements.VisualElement entryCard)
            => _actionLog.DeleteLogEntry(entryCard);

        private void OnMoveButtonClicked()
        {
            if (IsUnconsciousInEncounter()) return;
            if (IsLocalPlayerDungeonMaster && !IsControllingInspectedEnemy) return;
            if (_encounterModeManager == null || !_encounterModeManager.IsEncounterModeActive)
                return;

            if (!_encounterModeManager.IsLocalTurnActive)
                return;

            _targeting.Cancel();

            // Toggle movement mode: if active, disable it; if not active, enable it
            if (_encounterModeManager.IsMovementModeActive)
            {
                _encounterModeManager.DisableMovementMode();
            }
            else
            {
                _encounterModeManager.EnableGridSelection();
            }
        }
        #endregion

        #region Combat Targeting

        private EncounterContext BuildEncounterContext()
        {
            bool isEncounterActive = _encounterModeManager != null && _encounterModeManager.IsEncounterModeActive;
            bool isLocalTurnActive = _encounterModeManager == null || _encounterModeManager.IsLocalTurnActive;
            return new EncounterContext(isEncounterActive, isLocalTurnActive);
        }

        private Camera GetGameplayCamera() => Camera.main;

        private IGridGenerator GetEncounterGridGenerator()
        {
            if (_encounterModeManager == null)
                _encounterModeManager = FindAnyObjectByType<EncounterModeManager>();

            return _encounterModeManager != null ? _encounterModeManager.GridGenerator : null;
        }

        private float GetFeetPerWorldUnit()
        {
            if (_encounterModeManager == null)
                _encounterModeManager = FindAnyObjectByType<EncounterModeManager>();

            return _encounterModeManager != null ? _encounterModeManager.GridCellSize : 1.524f;
        }

#if ENABLE_INPUT_SYSTEM
        private void HandleTargetingInput()
        {
            if (!_targeting.IsActive && _combatController?.ActiveAttack == null && !_view.InteractionVisible)
                return;

            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                _targeting.Cancel();
                return;
            }

            var mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.wasPressedThisFrame)
                _targeting.Cancel();
        }

        private void ProcessTargetClick()
        {
            if (!_targeting.IsActive)
                return;

            var mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
                return;

            if (UIInputGateLocator.ShouldBlockInput())
                return;

            var camera = GetGameplayCamera();
            var point = mouse.position.ReadValue();
            if (_targeting.Confirm(camera, point))
                _view.SetAttackPromptVisible(false);
            else if (_targeting.IsActive && (_surfaceSpell != CombatProp.None || _combatController?.ActiveAttack != null))
                TrySurfacePick(camera, point);
        }

        private IEnumerator CoCompleteAttackWithApproach(IActor targetActor)
        {
            int revision = _targeting.Revision;
            var attack = _combatController.ActiveAttack;
            IActor localActor = ActorRegistry.LocalActor;
            if (localActor == null || attack == null)
            {
                _targeting.Cancel();
                yield break;
            }

            if (attack.RangeKind == AttackRangeKind.Melee5Feet &&
                !_combatController.IsWithinMeleeReach(localActor, targetActor))
            {
                bool approached = _combatApproachService.TryApproach(localActor, targetActor);
                if (!approached)
                {
                    var sheet = GetActiveSheet();
                    string attackerName = sheet?.CharacterName ?? "You";
                    string targetName = CharacterSheetAuthorityHelper.GetDisplayName(targetActor);
                    _view.AddLogEntry(_gameLogService.FormatCombatActionResult(
                        CombatActionResult.Failed(
                            CombatFailureReason.OutOfRange,
                            attackerName,
                            targetName,
                            attack.DisplayName)));
                    _targeting.Cancel();
                    yield break;
                }

                yield return _combatApproachService.WaitForApproachComplete(localActor);
                if (_targeting.Revision != revision) yield break;
                yield return _combatApproachService.CoWaitUntilInMeleeRange(
                    localActor,
                    targetActor,
                    () => _combatController.IsWithinMeleeReach(localActor, targetActor));

                if (_targeting.Revision != revision) yield break;
                yield return _combatApproachService.FinalizeMeleeRange(localActor, targetActor);
                yield return null;
                if (_targeting.Revision != revision) yield break;

                if (!_combatController.IsWithinMeleeReach(localActor, targetActor))
                {
                    var sheet = GetActiveSheet();
                    string attackerName = sheet?.CharacterName ?? "You";
                    string targetName = CharacterSheetAuthorityHelper.GetDisplayName(targetActor);
                    _view.AddLogEntry(_gameLogService.FormatCombatActionResult(
                        CombatActionResult.Failed(
                            CombatFailureReason.OutOfRange,
                            attackerName,
                            targetName,
                            attack.DisplayName)));
                    _targeting.Cancel();
                    yield break;
                }
            }

            _combatController.CompleteAttackAgainstTarget(targetActor);
        }

        private IEncounterModeManager GetEncounterModeManager()
        {
            if (_encounterModeManager == null)
                _encounterModeManager = FindAnyObjectByType<EncounterModeManager>();

            return _encounterModeManager;
        }
#endif
        #endregion
    }
}

