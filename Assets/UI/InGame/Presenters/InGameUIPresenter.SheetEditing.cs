using GameCore.Actors;
using GameCore.PlayerData;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    public partial class InGameUIPresenter
    {
        private SheetEditView _sheetEditor;
        private Button _editButton;

        private void BindEditButton(VisualElement root)
        {
            var button = root.Q<Button>("portrait-button");
            if (_editButton != button)
            {
                UnbindEditButton();
                _editButton = button;
                if (button != null)
                {
                    button.text = "Edit";
                    button.tooltip = "Edit character sheet";
                    button.clicked += OpenSheetEditor;
                }
            }
            if (button != null) button.SetEnabled(CanEdit(GetCombatTargetActor()));
        }

        private void UnbindEditButton()
        {
            CloseSheetEditor();
            if (_editButton != null) _editButton.clicked -= OpenSheetEditor;
            _editButton = null;
        }

        private static ISheetEditAuthority NetworkEditor(IActor actor) =>
            actor?.Transform != null && NetworkSessionProbe.IsNetworkListening()
                ? actor.Transform.GetComponent<ISheetEditAuthority>() : null;

        private static bool CanEdit(IActor actor)
        {
            if (!(actor?.Sheet is DnD5eCharacterData)) return false;
            var authority = NetworkEditor(actor);
            if (authority != null) return authority.CanEditSheet;
            return !NetworkSessionProbe.IsNetworkListening() && actor.IsLocalPlayer &&
                actor.DataService is JsonPlayerDataService &&
                ReferenceEquals(actor.DataService, PlayerDataServiceLocator.Service);
        }

        private void OpenSheetEditor()
        {
            var actor = GetCombatTargetActor();
            var panel = _view.Root.Q("character-sheet-panel");
            if (_sheetEditor != null || panel == null || !CanEdit(actor)) return;
            var draft = SheetEditData.FromSheet((DnD5eCharacterData)actor.Sheet);
            string original = draft.Serialize();
            _combatController?.CancelTargeting();
            _sheetEditor = new SheetEditView(panel, draft, edit =>
            {
                if (!ReferenceEquals(actor, GetCombatTargetActor()) || !CanEdit(actor))
                {
                    CloseSheetEditor();
                    return;
                }
                var editor = _sheetEditor;
                void Complete(string error)
                {
                    if (editor != _sheetEditor) return;
                    if (!string.IsNullOrEmpty(error)) { editor.SetBusy(false, error); return; }
                    CloseSheetEditor();
                    UpdateCharacterSheetUI(GetActiveSheet());
                }
                var authority = NetworkEditor(actor);
                if (authority != null) authority.RequestSheetEdit(original, edit, Complete);
                else
                {
                    var service = (JsonPlayerDataService)actor.DataService;
                    service.TrySaveEdit(original, edit, out string error);
                    Complete(error);
                }
            }, CloseSheetEditor, ((DnD5eCharacterData)actor.Sheet).proficiencyBonus);
        }

        private void CloseSheetEditor()
        {
            _sheetEditor?.Close();
            _sheetEditor = null;
        }
    }
}
