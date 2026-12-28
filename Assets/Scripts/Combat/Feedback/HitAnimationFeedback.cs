using UnityEngine;

namespace GameCore.Combat.Feedback
{
    public static class HitAnimationFeedback
    {
        public const string TriggerName = "Hit";

        public static void PlayIfHit(Transform target, bool didHit, Vector3? source = null)
        {
            if (target == null || !didHit)
                return;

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
