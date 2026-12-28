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

        public void PlayAttack(Transform target, bool didHit = false, int damageAmount = 0)
        {
            var sheet = GetComponent<PlayerActor>()?.DataService?.GetCharacterSheet() as DnD5eCharacterData;
            bool sword = DnD5eWeaponCalculator.HasLongswordEquipped(sheet);
            bool shield = CombatGear.Wears(sheet, CombatProp.Shield);
            if (!IsSpawned)
            {
                PresentSwing(target, didHit, damageAmount, sword, shield);
                return;
            }

            if (IsServer && target != null && target.TryGetComponent<NetworkObject>(out var victim)
                && victim.IsSpawned)
                PresentSwingRpc(victim.NetworkObjectId, didHit, damageAmount, sword, shield);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        private void PresentSwingRpc(ulong targetId, bool didHit, int damageAmount, bool sword, bool shield)
        {
            if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var victim))
                PresentSwing(victim.transform, didHit, damageAmount, sword, shield);
        }

        private void PresentSwing(Transform target, bool didHit, int damageAmount, bool sword, bool shield)
        {
            if (target == null)
                return;

            if (Animator != null && Animator.isActiveAndEnabled && Animator.runtimeAnimatorController != null)
            {
                float contact = MeleeStandoff.GetBodyRadius(transform) + MeleeStandoff.GetBodyRadius(target) + 0.02f;
                if (TryGetComponent<AttackMotionPresentation>(out var motion)
                    && motion.Begin(target.position, contact, () => TriggerAttack(target, sword, shield),
                        () => PresentImpact(target, didHit, damageAmount, sword)))
                    return;

                TriggerAttack(target, sword, shield);
            }

            PresentImpact(target, didHit, damageAmount, sword);
        }

        private static void PresentImpact(Transform target, bool didHit, int damageAmount, bool sword)
        {
            if (target == null)
                return;

            if (didHit) CombatEffect.Burst(target, false, sword);
            HitAnimationFeedback.PlayIfHit(target, didHit);
            CombatTextPopup.ShowAbove(target, didHit, damageAmount);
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

        private void TriggerAttack(Transform target, bool sword, bool shield)
        {
            CombatGesture.Play(transform, sword ? CombatProp.Sword : CombatProp.None, shield, target);
            if (!IsSpawned)
                Animator.SetTrigger(AttackAnimationFeedback.TriggerName);
            else if (IsOwner)
                SetTrigger(AttackAnimationFeedback.TriggerName);
        }
        public override void OnNetworkDespawn()
        {
            GetComponent<AttackMotionPresentation>().Restore();
            base.OnNetworkDespawn();
        }
    }
}
