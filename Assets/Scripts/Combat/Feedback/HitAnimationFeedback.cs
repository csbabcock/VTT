using UnityEngine;

namespace GameCore.Combat.Feedback
{
    public static class HitAnimationFeedback
    {
        public const string TriggerName = "Hit";

        public static void PlayIfHit(Transform target, bool didHit, Vector3? source = null)
        {
            if (target == null) return;
            if (!didHit)
            {
                if (source.HasValue) EquipmentPresentation.PlayShieldAction(target, "Block");
                return;
            }
            if (source.HasValue && Vector3.Dot(source.Value - target.position, target.forward) < 0 &&
                EquipmentPresentation.PlayShieldAction(target, "Impact Back")) return;

            target.GetComponent<IHitAnimationPlayer>()?.PlayHit();
            if (source.HasValue && Application.isPlaying)
                HitDirection.Apply(target, source.Value);
        }

        public static void PlayIfDamaged(Transform target, int damageAmount)
        {
            PlayIfHit(target, damageAmount > 0);
        }
    }
}
