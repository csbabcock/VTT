using UnityEngine;

namespace GameCore.Content
{
    /// <summary>Authoring data for a weapon. Mutable quantity/equipped state stays on the sheet.</summary>
    [CreateAssetMenu(fileName = "WeaponDefinition", menuName = "VTT/Content/Weapon Definition")]
    public sealed class WeaponContentDefinition : ScriptableObject
    {
        public string id = "weapon.example";
        public string displayName = "Example Weapon";
        [TextArea] public string description;
        public string sourceRowId;
        public string sourceReference;
        public string disposition = "Tracked";
        public string runtimeActionId;
        public string rulesWeaponName = "Longsword";
        public string damageType = "Slashing";
        public bool ranged;
        [Min(5)] public int rangeFeet = 5;
        public int damageDice = 1;
        public int damageDie = 8;
        public ContentPresentationProfile presentation;
        public GameObject modelPrefab;
    }
}
