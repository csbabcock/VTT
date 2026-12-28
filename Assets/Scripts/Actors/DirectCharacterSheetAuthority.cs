using GameCore.Networking;
using GameCore.EncounterMode;
using GameCore.PlayerData;

namespace GameCore.Actors
{
    /// <summary>
    /// Offline/local DM mutations against an in-memory character sheet. Used when no
    /// networked authority component is present on the actor.
    /// </summary>
    public sealed class DirectCharacterSheetAuthority : ICharacterSheetAuthority
    {
        private readonly DnD5eCharacterData _data;
        private readonly IPlayerDataService _service;
        private readonly IActor _actor;

        public DirectCharacterSheetAuthority(DnD5eCharacterData data, IPlayerDataService service, IActor actor = null)
        {
            _data = data;
            _service = service;
            _actor = actor;
        }

        public CharacterCombatState CombatState => CharacterCombatState.FromSheet(_data);

        public int CurrentHitPoints => CombatState.CurrentHitPoints;

        public int MaxHitPoints => CharacterHitPoints.GetDisplayMaxHp(_data);

        public int TemporaryHitPoints => CombatState.TemporaryHitPoints;

        public int DeathSaveSuccesses => CombatState.DeathSaveSuccesses;

        public int DeathSaveFailures => CombatState.DeathSaveFailures;

        public uint ConditionFlags => CombatState.ConditionFlags;

        public int ExhaustionLevel => CombatState.ExhaustionLevel;

        public bool HasInspiration => CombatState.HasInspiration;

        public void RequestSetCurrentHitPoints(int value) =>
            RequestCombatMutation(CombatSheetEdit.SetHp, value);

        public void RequestAdjustCurrentHitPoints(int delta) =>
            RequestCombatMutation(CombatSheetEdit.AdjustHp, delta);

        public void RequestSetTemporaryHitPoints(int value) =>
            RequestCombatMutation(CombatSheetEdit.SetTemporaryHp, value);

        public void RequestAdjustTemporaryHitPoints(int delta) =>
            RequestCombatMutation(CombatSheetEdit.AdjustTemporaryHp, delta);

        public void RequestSetDeathSaves(int successes, int failures) =>
            RequestCombatMutation(CombatSheetEdit.SetDeathSaves, successes, failures);

        public void RequestResetDeathSaves() => RequestSetDeathSaves(0, 0);

        public void RequestFeatureUse(LimitedFeature feature, bool refund, int amount = 1)
        {
            bool dm = SessionRoleLocator.IsDungeonMaster;
            if (_data == null || !CharacterCombatMutationPolicy.CanMutate(dm,
                    _actor != null && CharacterCombatMutationPolicy.IsLocalOwner(_actor))) return;
            var state = CombatState;
            var next = FeatureUseRules.Record(state, _data, feature, refund, dm, true, amount);
            if (next.Equals(state)) return;
            next.ApplyToSheet(_data);
            NotifyChanged();
        }

        public void RequestRest(RestKind kind)
        {
            if (_data == null || !CharacterCombatMutationPolicy.CanMutate(SessionRoleLocator.IsDungeonMaster,
                    _actor != null && CharacterCombatMutationPolicy.IsLocalOwner(_actor))) return;

            var state = CombatState;
            var next = CharacterRestRules.Apply(state, _data, kind,
                EncounterSessionLocator.IsEncounterActive(), new GameCore.Combat.UnityRandomSource().RollDie);
            if (next.Equals(state)) return;
            next.ApplyToSheet(_data);
            NotifyChanged();
        }

        public void RequestRollDeathSave() => RequestCombatMutation(CombatSheetEdit.RollDeathSave, 0);
        public void RequestStabilize() => RequestCombatMutation(CombatSheetEdit.Stabilize, 0);
        public void RequestRevive(int hitPoints) => RequestCombatMutation(CombatSheetEdit.Revive, hitPoints);

        public void RequestToggleCondition(string conditionId)
        {
            if (DnD5eConditions.TryParse(conditionId, out var flag))
                RequestCombatMutation(CombatSheetEdit.ToggleCondition, (int)flag);
        }

        public void RequestSetExhaustionLevel(int level) =>
            RequestCombatMutation(CombatSheetEdit.SetExhaustion, level);

        public void RequestAdjustExhaustionLevel(int delta) =>
            RequestCombatMutation(CombatSheetEdit.AdjustExhaustion, delta);

        public void RequestSetInspiration(bool hasInspiration) =>
            RequestCombatMutation(CombatSheetEdit.SetInspiration, hasInspiration ? 1 : 0);

        private void RequestCombatMutation(CombatSheetEdit edit, int value, int secondary = 0)
        {
            if (_data == null)
                return;

            bool isDm = Networking.SessionRoleLocator.IsDungeonMaster;
            bool isOwner = _actor != null && CharacterCombatMutationPolicy.IsLocalOwner(_actor);
            if (!CharacterCombatMutationPolicy.CanMutate(isDm, isOwner))
                return;
            if (edit == CombatSheetEdit.Revive && !isDm) return;
            if (edit == CombatSheetEdit.RollDeathSave)
                value = new GameCore.Combat.UnityRandomSource().RollDie(20);

            CharacterCombatStateRules.Apply(CombatState, MaxHitPoints, edit, value, secondary, _data).ApplyToSheet(_data);
            NotifyChanged();
        }

        private void NotifyChanged()
        {
            switch (_service)
            {
                case InMemoryPlayerDataService inMemory:
                    inMemory.NotifyChanged();
                    break;
                case JsonPlayerDataService json:
                    json.NotifyChanged();
                    break;
                case LocalPlayerDataService local:
                    local.NotifyChanged();
                    break;
            }
        }
    }
}
