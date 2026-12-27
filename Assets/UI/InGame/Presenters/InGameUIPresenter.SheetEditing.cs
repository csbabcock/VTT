using GameCore.Actors;
using GameCore.PlayerData;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    public partial class InGameUIPresenter
    {
        private SheetEditView _sheetEditor;
        private Button _editButton;
        private IActor _packActor;
        private bool _savingPack;
        private string _packMessage;

        private void BindInventory(IActor actor)
        {
            if (!ReferenceEquals(_packActor, actor))
            {
                _packActor = actor;
                _packMessage = null;
                _view.ResetPackEntry();
            }
            var sheet = actor?.Sheet as DnD5eCharacterData;
            _view.BindInventory(sheet?.inventory, CanEdit(actor), _savingPack, _packMessage,
                (name, delta) => ChangeStack(actor, name, delta),
                (name, equip) => ChangeStack(actor, name, 0, equip));
        }

        private void ChangeStack(IActor actor, string name, int delta, bool? equipped = null)
        {
            if (_savingPack || !ReferenceEquals(actor, GetCombatTargetActor()) || !CanEdit(actor)) return;
            var draft = SheetEditData.FromSheet((DnD5eCharacterData)actor.Sheet);
            string original = draft.Serialize();
            bool changed = equipped.HasValue
                ? draft.TryEquip(name, equipped.Value, out _packMessage)
                : draft.TryChangeStack(name, delta, out _packMessage);
            if (!changed)
            {
                BindInventory(actor);
                return;
            }
            _savingPack = true;
            _combatController?.CancelTargeting();
            BindInventory(actor);
            SaveDraft(actor, original, draft, error =>
            {
                _savingPack = false;
                if (_view == null || _view.Root == null) return;
                if (ReferenceEquals(actor, GetCombatTargetActor()))
                {
                    _packMessage = error;
                    if (string.IsNullOrEmpty(error)) _view.ResetPackEntry();
                }
                BindInventory(GetCombatTargetActor());
            });
        }

        private static void SaveDraft(IActor actor, string original, SheetEditData edit, System.Action<string> complete)
        {
            var authority = NetworkEditor(actor);
            if (authority != null) authority.RequestSheetEdit(original, edit, complete);
            else
            {
                var service = (JsonPlayerDataService)actor.DataService;
                service.TrySaveEdit(original, edit, out string error);
                complete(error);
            }
        }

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
                SaveDraft(actor, original, edit, Complete);
            }, CloseSheetEditor, ((DnD5eCharacterData)actor.Sheet).proficiencyBonus);
        }

        private void CloseSheetEditor()
        {
            _sheetEditor?.Close();
            _sheetEditor = null;
        }
    }
}
