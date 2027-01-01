using GameCore.Combat.Feedback;
using GameCore.Combat.Targeting;
using GameCore.Actors;
using GameCore.PlayerData;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace GameCore.Networking
{
    /// <summary>Server-confirmed impacts with owner-driven animator state.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AttackMotionPresentation))]
    public class OwnerNetworkAnimator : NetworkAnimator, IAttackAnimationPlayer, IHitAnimationPlayer
    {
        protected override bool OnIsServerAuthoritative() => false;

        public void PlayAttack(Transform target, bool didHit, int damageAmount, bool lostHitPoints)
        {
            var sheet = GetComponent<PlayerActor>()?.DataService?.GetCharacterSheet() as DnD5eCharacterData;
            CombatProp prop = CombatGear.Weapon(DnD5eWeaponCalculator.GetEquippedWeaponName(sheet));
            bool shield = CombatGear.Wears(sheet, CombatProp.Shield);
            if (!IsSpawned)
            {
                PresentSwing(target, didHit, damageAmount, lostHitPoints, prop, shield, 0);
                return;
            }

            if (IsServer && target != null && target.TryGetComponent<NetworkObject>(out var victim)
                && victim.IsSpawned)
                PresentSwingRpc(victim.NetworkObjectId, didHit, damageAmount, lostHitPoints, prop, shield);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        private void PresentSwingRpc(ulong targetId, bool didHit, int damageAmount, bool lostHitPoints, CombatProp prop, bool shield)
        {
            if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var victim))
                PresentSwing(victim.transform, didHit, damageAmount, lostHitPoints, prop, shield, targetId);
        }

        private void PresentSwing(Transform target, bool didHit, int damageAmount, bool lostHitPoints, CombatProp prop, bool shield, ulong targetId)
        {
            if (target == null)
                return;

            bool longWeapon = prop is CombatProp.Sword or CombatProp.Axe or CombatProp.Hammer or CombatProp.Trident;
            bool slash = prop is CombatProp.Sword or CombatProp.Axe;
            void PresentImpact() => AttackAnimationFeedback.PresentImpact(
                target, didHit, damageAmount, lostHitPoints, transform.position, slash);

            if (Animator != null && Animator.isActiveAndEnabled && Animator.runtimeAnimatorController != null)
            {
                // Stop the visual skeleton at striking distance. The grid and legal range
                // still use the original colliders and melee rules.
                float radius = MeleeStandoff.GetBodyRadius(target);
                float contact = AttackMotion.ContactDistance(radius, longWeapon);
                float phase = .35f;
                if (longWeapon && TryGetComponent<EquipmentPresentation>(out var equipment)
                    && equipment.UsesMeleeMotion(prop))
                {
                    contact = AttackMotion.MeleeContactDistance(radius, prop);
                    phase = AttackMotion.MeleeImpactPhase(prop);
                }
                if (prop == CombatProp.None && !shield)
                {
                    if (!IsSpawned && !TryGetComponent<EquipmentPresentation>(out _))
                        EquipmentPresentation.Apply(transform, 0);
                    bool kick = AttackMotion.UseKick(targetId, damageAmount);
                    if (TryGetComponent<EquipmentPresentation>(out var view) && view.PrepareUnarmedStrike(kick))
                        contact = AttackMotion.UnarmedContactDistance(radius, kick);
                }
                if (TryGetComponent<AttackMotionPresentation>(out var motion)
                    && motion.Begin(target.position, contact, () => TriggerAttack(target, prop, shield),
                        PresentImpact, remoteObserver: IsSpawned && !IsOwner, impactPhase: phase))
                    return;

                TriggerAttack(target, prop, shield);
            }

            PresentImpact();
        }

        public void PlayHit()
        {
            // Each observer gets the same cue. Only the owner publishes animator state.
            if (IsSpawned && !IsOwner)
                return;
            if (Animator == null || !Animator.isActiveAndEnabled)
                return;

            // A trigger echoed by NetworkAnimator can remain pending while Hit is active,
            // then replay after its exit. Replicate a direct crossfade as state only.
            if (Animator.GetCurrentAnimatorStateInfo(0).IsName(HitAnimationFeedback.TriggerName)
                || (Animator.IsInTransition(0)
                    && Animator.GetNextAnimatorStateInfo(0).IsName(HitAnimationFeedback.TriggerName)))
                return;

            Animator.ResetTrigger(HitAnimationFeedback.TriggerName);
            Animator.CrossFadeInFixedTime(
                Animator.StringToHash("Base Layer." + HitAnimationFeedback.TriggerName), 0.08f, 0, 0f);
        }

        private void TriggerAttack(Transform target, CombatProp prop, bool shield)
        {
            CombatGesture.Play(transform, prop, shield, target);
            // PresentSwingRpc already delivers the confirmed swing to every peer.
            // Start the local transition at contact. Sending another trigger through
            // NetworkAnimator can restart Attack partway through its anticipation.
            Animator.SetTrigger(AttackAnimationFeedback.TriggerName);
        }
        public override void OnNetworkDespawn()
        {
            GetComponent<AttackMotionPresentation>().Restore();
            base.OnNetworkDespawn();
        }
    }
}
