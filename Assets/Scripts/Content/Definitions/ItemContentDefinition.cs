using UnityEngine;

namespace GameCore.Content
{
    /// <summary>Generic item authoring data. Runtime stacks and charges remain mutable instances.</summary>
    [CreateAssetMenu(fileName = "ItemDefinition", menuName = "VTT/Content/Item Definition")]
    public sealed class ItemContentDefinition : ScriptableObject
    {
        public string id = "item.example";
        public string displayName = "Example Item";
        [TextArea] public string description;
        public string sourceRowId;
        public string sourceReference;
        public string disposition = "Tracked";
        public bool sourceOnly;
        public string runtimeActionId;
        public string category = "Adventuring Gear";
        [Min(1)] public int stackLimit = 1;
        [Min(0)] public float weight;
        public bool equippable;
        public WeaponContentDefinition weapon;
        public ContentPresentationProfile presentation;
        public GameObject modelPrefab;
    }
}
