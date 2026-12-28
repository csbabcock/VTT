using UnityEngine;

namespace GameCore.Content
{
    /// <summary>Authoring data for a spell. Preparation, slots and learned state stay on the sheet.</summary>
    [CreateAssetMenu(fileName = "SpellDefinition", menuName = "VTT/Content/Spell Definition")]
    public sealed class SpellContentDefinition : ScriptableObject
    {
        public string id = "spell.example";
        public string displayName = "Example Spell";
        [TextArea] public string description;
        public string sourceRowId;
        public string sourceReference;
        public string disposition = "Tracked";
        public bool sourceOnly;
        public string castingSource;
        public string runtimeActionId;
        [Range(0, 9)] public int level;
        public string school = "Evocation";
        public ContentTargetingMode targeting = ContentTargetingMode.Enemy;
        [Min(5)] public int rangeFeet = 60;
        public bool requiresAttackRoll = true;
        public bool requiresSavingThrow;
        public string savingThrowAbility = "DEX";
        public int damageDice = 1;
        public int damageDie = 10;
        public string damageType = "Fire";
        public ContentPresentationProfile presentation;
    }
}
