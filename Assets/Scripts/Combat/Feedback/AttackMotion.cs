using UnityEngine;

namespace GameCore.Combat.Feedback
{
    /// <summary>Geometry for a visual-only melee approach.</summary>
    public static class AttackMotion
    {
        // At 35% the knuckles are 0.91 m forward. Aim the working edge of the
        // blade farther out and allow for the gap between capsule and chest.
        public static float ContactDistance(float targetRadius, bool sword) =>
            targetRadius + (sword ? 1.28f : .81f);

        // Use the same confirmed swing inputs on every peer, including late joiners.
        // This only chooses a visual variant after the attack has resolved.
        public static bool UseKick(ulong targetId, int damageAmount) =>
            ((targetId ^ (ulong)damageAmount) & 1UL) != 0;

        // PlayerArmature knuckle and toe reach at the existing 35% impact cue.
        public static float UnarmedContactDistance(float targetRadius, bool kick) =>
            targetRadius + (kick ? .87f : .56f);

        // The first standing cut crosses the target before the follow-through.
        public static float MeleeImpactPhase(CombatProp weapon) =>
            weapon == CombatProp.Trident ? .35f : .28f;

        public static float MeleeContactDistance(float targetRadius, CombatProp weapon) =>
            targetRadius + (weapon switch
            {
                CombatProp.Trident => 1.84f,
                CombatProp.Axe => 1.08f,
                CombatProp.Hammer => 1.16f,
                _ => 1.28f
            });

        public static Vector3 CalculateOffset(Vector3 origin, Vector3 target, float contactDistance)
        {
            Vector3 direction = target - origin;
            direction.y = 0f;
            float distance = direction.magnitude;
            if (distance <= 0.0001f)
                return Vector3.zero;

            return direction / distance * Mathf.Max(0f, distance - Mathf.Max(0f, contactDistance));
        }

        public static Quaternion FacingRotation(Vector3 origin, Vector3 target, Quaternion fallback)
        {
            Vector3 direction = target - origin;
            direction.y = 0f;
            return direction.sqrMagnitude > 0.0001f
                ? Quaternion.LookRotation(direction)
                : fallback;
        }
    }
}
