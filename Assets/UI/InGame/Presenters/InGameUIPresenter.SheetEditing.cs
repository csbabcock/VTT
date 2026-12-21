using GameCore.Actors;
using GameCore.PlayerData;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    public partial class InGameUIPresenter
    {
        private SheetEditView _sheetEditor;
        private Button _editButton, _inventoryButton, _spellButton;

        private void BindEditButton(VisualElement root)
        {
            var button = root.Q<Button>("portrait-button");
            var inventory = root.Q<Button>("inventory-edit");
            var spells = root.Q<Button>("spell-edit");
            if (_editButton != button || _inventoryButton != inventory || _spellButton != spells)
            {
                UnbindEditButton();
                _spellButton = spells;
                if (spells != null) spells.clicked += OpenSpells;
                _inventoryButton = inventory;
                if (inventory != null) inventory.clicked += OpenInventory;
                _editButton = button;
                if (button != null)
                {
                    button.text = "Edit";
                    button.tooltip = "Edit character sheet";
                    button.clicked += OpenSheetEditor;
                }
            }
            bool canEdit = CanEdit(GetCombatTargetActor());
            button?.SetEnabled(canEdit);
            if (spells != null) spells.style.display = canEdit ? DisplayStyle.Flex : DisplayStyle.None;
            if (inventory != null) inventory.style.display = canEdit ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void UnbindEditButton()
        {
            CloseSheetEditor();
            if (_editButton != null) _editButton.clicked -= OpenSheetEditor;
            _editButton = null;
            if (_inventoryButton != null) _inventoryButton.clicked -= OpenInventory;
            _inventoryButton = null;
            if (_spellButton != null) _spellButton.clicked -= OpenSpells;
            _spellButton = null;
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

        private void OpenSheetEditor() => OpenEditor(SheetEditSection.Character);
        private void OpenInventory() => OpenEditor(SheetEditSection.Inventory);
        private void OpenSpells() => OpenEditor(SheetEditSection.Spells);

        private void OpenEditor(SheetEditSection section)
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
            }, CloseSheetEditor, ((DnD5eCharacterData)actor.Sheet).proficiencyBonus, section);
        }

        private void CloseSheetEditor()
        {
            _sheetEditor?.Close();
            _sheetEditor = null;
        }
    }
}
