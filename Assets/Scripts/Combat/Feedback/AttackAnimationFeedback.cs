using GameCore.Combat.Models;
using UnityEngine;

namespace GameCore.Combat.Feedback
{
    /// <summary>Routes completed attacks to the actor's presentation adapter.</summary>
    public static class AttackAnimationFeedback
    {
        public const string TriggerName = "Attack";

        public static void PlayIfCompleted(Transform attacker, CombatActionResult result, Transform target,
            bool lostHitPoints)
        {
            // A completed miss still swings. Rejected actions do not.
            if (!result.Succeeded || attacker == null)
                return;

            var outcome = result.AttackOutcome;
            var player = attacker.GetComponent<IAttackAnimationPlayer>();
            if (player != null)
                player.PlayAttack(target, outcome.DidHit, outcome.DamageAmount, lostHitPoints);
            else
                PresentImpact(target, outcome.DidHit, outcome.DamageAmount, lostHitPoints);
        }

        public static void PresentImpact(Transform target, bool didHit, int damageAmount, bool lostHitPoints,
            Vector3? source = null, bool sword = false)
        {
            if (target == null) return;

            if (didHit && source.HasValue) CombatEffect.Burst(target, false, sword);
            if (didHit && damageAmount > 0 && lostHitPoints) DamageFlashIndicator.Flash(target);
            HitAnimationFeedback.PlayIfHit(target, didHit, source);
            CombatTextPopup.ShowAbove(target, didHit, damageAmount);
        }
    }
}
