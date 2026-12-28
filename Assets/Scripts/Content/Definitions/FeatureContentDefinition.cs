using UnityEngine;

namespace GameCore.Content
{
    /// <summary>Authored feature or species trait. A disposition records whether rules support exists.</summary>
    [CreateAssetMenu(fileName = "FeatureDefinition", menuName = "VTT/Content/Feature Definition")]
    public sealed class FeatureContentDefinition : ScriptableObject
    {
        public string id = "feature.example";
        public string displayName = "Example Feature";
        [TextArea] public string description;
        public string sourceRowId;
        public string sourceReference;
        public string disposition = "Tracked";
        public bool trait;
    }
}
