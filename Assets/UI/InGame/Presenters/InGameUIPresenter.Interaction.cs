using GameCore.Interaction;
using GameCore.Actors;
using GameCore.Combat.Targeting;
using GameCore.Combat.Feedback;
using GameCore.PlayerData;
using GameCore.Interaction.ScreenPick;
using UnityEngine;

namespace GameCore.UI.InGame
{
    public partial class InGameUIPresenter
    {
        private readonly TargetingSession _targeting = new();
        private readonly IActorTargetResolver _actorPicker = new RendererScreenActorTargetResolver();

        private void BeginAllyCure()
        {
            var source = GetCombatTargetActor();
            if (CharacterSheetAuthorityHelper.TryGetMutableAuthority(source)
                is not ICureWoundsCaster caster || !caster.CanRequestCast) return;
            _encounterModeManager?.DisableMovementMode();
            _targeting.BeginActor(source, _actorPicker, target =>
            {
                _view.HideInteraction();
                caster.RequestCureWounds(target, ShowCastResult);
            });
            // In exploration the open sheet keeps the cursor unlocked. In an encounter
            // the tactical cursor stays available while we expose the ally and popup.
            if (IsEncounterModeActive()) Model.SetCharacterSheetOpen(false);
            ShowCombatPick(CombatProp.CureWounds, "Cure Wounds", 5);
        }

        private void ShowCastResult(string message)
        {
            if (_view != null) _view.AddLogEntry(_gameLogService.FormatAction("Cure Wounds", message));
        }

        private void BeginWorldInteraction()
        {
            if (IsLocalPlayerDungeonMaster) return;
            _encounterModeManager?.DisableMovementMode();
            _targeting.Begin<IWorldInteraction>(PickObject, target => target.Root, InspectObject);
            _view.ShowInteraction("Select an object in the world", _targeting.Cancel);
        }

        private static IWorldInteraction PickObject(Camera camera, Vector2 point) =>
            ScreenTargetPicker.Closest(camera, point, WorldInteractions.Active, target => target.Root,
                ScreenSpacePickSettings.Default, PickableRendererFilters.ExcludeCombatOverlays);

        private void InspectObject(IWorldInteraction target)
        {
            int revision = _targeting.Revision;
            if (!target.Available)
            {
                _view.ShowInteraction(target.Prompt, _targeting.Cancel);
                return;
            }
            void Request(System.Action<System.Action<string>> send)
            {
                if (target.Root == null) { _targeting.Cancel(); return; }
                _view.ShowInteraction("Waiting for the host…", _targeting.Cancel);
                send(result =>
                {
                    if (_view != null && _targeting.Revision == revision)
                        _view.ShowInteraction(result, _targeting.Cancel);
                });
            }
            _view.ShowInteraction(target.Root.name, _targeting.Cancel, target.Prompt,
                () => Request(target.RequestUse),
                target is IWeaponPickup weapon ? () => Request(weapon.RequestHold) : null);
        }
    }
}
