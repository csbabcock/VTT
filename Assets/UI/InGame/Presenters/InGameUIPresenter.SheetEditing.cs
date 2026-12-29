using GameCore.Actors;
using GameCore.Interaction;
using GameCore.PlayerData;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    public partial class InGameUIPresenter
    {
        private SheetEditView _sheetEditor;
        private Button _editButton, _inventoryButton, _spellButton;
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
                (name, equip) => ChangeStack(actor, name, 0, equip),
                actor?.IsLocalPlayer == true && NetworkEditor(actor) is IWeaponDropper dropper
                    ? name => ConfirmDrop(actor, dropper, name) : null);
        }

        private void ConfirmDrop(IActor actor, IWeaponDropper dropper, string name)
        {
            _targeting.Cancel();
            _view.ShowInteraction($"Drop {name}? This saves your inventory. Pick it up before the host ends the session or it will be lost.",
                _targeting.Cancel, "Drop one", () =>
                {
                    _targeting.Cancel();
                    DropWeapon(actor, dropper, name);
                });
        }

        private void DropWeapon(IActor actor, IWeaponDropper dropper, string name)
        {
            if (_savingPack || !ReferenceEquals(actor, GetCombatTargetActor()) || !CanEdit(actor)) return;
            _savingPack = true;
            BindInventory(actor);
            dropper.DropWeapon(name, message =>
            {
                _savingPack = false;
                if (_view?.Root == null) return;
                if (ReferenceEquals(actor, GetCombatTargetActor())) _packMessage = message;
                BindInventory(GetCombatTargetActor());
            });
        }

        private void OnItemUseRequested(string name)
        {
            var actor = GetCombatTargetActor();
            if (!string.Equals(name, PotionOfHealingRules.ItemName, System.StringComparison.OrdinalIgnoreCase)) return;
            if (CharacterSheetAuthorityHelper.GetAuthority(actor) is not IPotionOfHealingUser user || !user.CanRequestUse) return;
            user.RequestPotionOfHealing(message =>
            {
                _view.AddLogEntry(_gameLogService.FormatAction(PotionOfHealingRules.ItemName, message));
                BindInventory(actor);
            });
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
            _targeting.Cancel();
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
            _targeting.Cancel();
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
            }, CloseSheetEditor, ((DnD5eCharacterData)actor.Sheet).proficiencyBonus, section);
        }

        private void CloseSheetEditor()
        {
            _sheetEditor?.Close();
            _sheetEditor = null;
        }
    }
}
