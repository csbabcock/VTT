using UnityEngine;

namespace GameCore.Content
{
    public enum ContentTargetingMode { Self, Ally, Enemy, Point, Area }
    public enum ContentEffectKind { None, Fire, Healing, Slash, Frost, Lightning, Poison }

    /// <summary>Presentation-only references shared by weapons, spells and items.</summary>
    [CreateAssetMenu(fileName = "PresentationProfile", menuName = "VTT/Content/Presentation Profile")]
    public sealed class ContentPresentationProfile : ScriptableObject
    {
        [Header("Identity")]
        public string id = "presentation.example";
        public string displayName = "Example presentation";

        [Header("Visuals")]
        public GameObject modelPrefab;
        public GameObject projectilePrefab;
        public GameObject impactEffectPrefab;
        public GameObject castEffectPrefab;

        [Header("Animation")]
        public AnimationClip castAnimation;
        public AnimationClip attackAnimation;
        [Min(0)] public float releaseNormalized = .35f;

        [Header("Effect")]
        public ContentEffectKind effect = ContentEffectKind.None;
        public Color effectColor = Color.white;
        [Min(0)] public float effectDuration = .5f;
    }
}
