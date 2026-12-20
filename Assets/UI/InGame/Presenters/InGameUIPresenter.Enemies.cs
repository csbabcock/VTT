using GameCore.Actors;
using GameCore.DmTools;
using GameCore.EncounterMode;
using UnityEngine;

namespace GameCore.UI.InGame
{
    public partial class InGameUIPresenter
    {
        private ulong _controlledEnemyId;
        private IEnemyRosterAuthority EnemyRoster => EncounterSessionLocator.Authority as IEnemyRosterAuthority;
        private bool IsControllingInspectedEnemy => IsLocalPlayerDungeonMaster && _controlledEnemyId != 0
            && _inspectedActor?.ActorId == _controlledEnemyId && ActorRegistry.LocalActor?.ActorId == _controlledEnemyId
            && EnemyRoster?.CanControlEnemy(_controlledEnemyId) == true;

        private void OnEnemySpawnRequested(EnemyDefinition definition)
        {
            var authority = EnemyRoster;
            if (authority == null) { _view.DmPanel.Enemies.ShowStatus("Start a host session to add enemies."); return; }
            Camera camera = Camera.main;
            if (camera == null) { _view.DmPanel.Enemies.ShowStatus("No scene camera is available."); return; }
            Ray ray = camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            Vector3 position;
            if (Physics.Raycast(ray, out var hit, 1000f, ~0, QueryTriggerInteraction.Ignore)) position = hit.point;
            else if (new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float distance)) position = ray.GetPoint(distance);
            else { _view.DmPanel.Enemies.ShowStatus("Aim the camera at the ground before adding an enemy."); return; }

            bool added = authority.TrySpawnEnemy(definition, position, out string error);
            _view.DmPanel.Enemies.ShowStatus(added ? $"Added {definition.Name.Trim()}. Select it, then choose Control." : error);
            RefreshDmPanelUi();
        }

        private void OnEnemyControlRequested()
        {
            if (_inspectedActor == null || EnemyRoster?.CanControlEnemy(_inspectedActor.ActorId) != true) return;
            _combatController?.CancelTargeting();
            ExitPlayerSpectate();
            if (!ActorRegistry.TrySelectLocalActor(_inspectedActor.ActorId)) return;
            _controlledEnemyId = _inspectedActor.ActorId;
            _encounterModeManager ??= FindAnyObjectByType<EncounterModeManager>();
            _encounterModeManager?.RefreshControlledActor();
            _view.SetMoveButtonVisible(true);
            _view.DmPanel.Enemies.ShowStatus($"Controlling {_inspectedActor.DisplayName}. Use its sheet actions and Move on its turn.");
            RefreshEnemyControls();
        }

        private void OnEnemyRemoveRequested()
        {
            if (EnemyRoster == null || _inspectedActor == null) return;
            bool removed = EnemyRoster.TryRemoveEnemy(_inspectedActor.ActorId, out string error);
            _view.DmPanel.Enemies.ShowStatus(removed ? "Enemy removed." : error);
        }

        private void OnEnemyResetRequested()
        {
            if (EnemyRoster == null) return;
            bool reset = EnemyRoster.TryResetEncounter(out string error);
            _controlledEnemyId = 0;
            _combatController?.CancelTargeting();
            _encounterModeManager?.DisableMovementMode();
            _view.DmPanel.Enemies.ShowStatus(reset ? "Enemies restored to their starting stats and positions. Player HP is unchanged." : error);
            RefreshDmPanelUi();
        }

        private static bool IsDmEnemy(IActor actor) =>
            actor is PlayerActor player && player.IsLocalPlayer && !player.UsesLocalPlayerSheet;

        private void RefreshEnemyControls()
        {
            var authority = EnemyRoster;
            bool canManage = authority?.CanManageEnemies == true;
            bool ownedEnemy = IsDmEnemy(_inspectedActor);
            _view.DmPanel.Enemies.SetState(canManage, ownedEnemy && authority?.CanControlEnemy(_selectedActorId) == true,
                canManage && ownedEnemy, IsControllingInspectedEnemy, _selectedActorId, _inspectedActor?.DisplayName);
            if (!IsControllingInspectedEnemy)
            {
                _combatController?.CancelTargeting();
                _view.SetMoveButtonVisible(false);
            }
        }
    }
}
