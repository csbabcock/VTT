using UnityEngine;

namespace GameCore.Combat.Feedback
{
    // Recoil is authored for a frontal hit. Redirect its first impulse above
    // the pelvis, before the carried gear is placed on the animated shoulders.
    [DefaultExecutionOrder(120)]
    internal sealed class HitDirection : MonoBehaviour
    {
        private Animator _animator;
        private Transform _spine;
        private Vector3 _away;
        private Quaternion _rest;
        private bool _posed;
        private float _deadline;

        internal static void Apply(Transform target, Vector3 source)
        {
            Vector3 away = Vector3.ProjectOnPlane(target.position - source, Vector3.up);
            if (away.sqrMagnitude < .0001f || !target.TryGetComponent<Animator>(out var animator)
                || !animator.isActiveAndEnabled || !animator.isHuman)
                return;

            if (!target.TryGetComponent<HitDirection>(out var view))
                view = target.gameObject.AddComponent<HitDirection>();
            view._animator = animator;
            view._spine = animator.GetBoneTransform(HumanBodyBones.Spine);
            view._away = away.normalized;
            view._deadline = Time.time + 1f;
            view.enabled = true;
        }

        private void LateUpdate()
        {
            if (!_spine || !_animator || !_animator.isActiveAndEnabled || Time.time >= _deadline)
            {
                enabled = false;
                return;
            }

            // The owner publishes Hit. A remote observer may still be waiting for it.
            var state = _animator.GetCurrentAnimatorStateInfo(0);
            if (!state.IsName(HitAnimationFeedback.TriggerName) && _animator.IsInTransition(0))
                state = _animator.GetNextAnimatorStateInfo(0);
            if (!state.IsName(HitAnimationFeedback.TriggerName)) return;

            float t = state.normalizedTime;
            if (t >= .58f)
            {
                enabled = false;
                return;
            }

            float impulse = Mathf.SmoothStep(0, 1, t / .20f) * Mathf.SmoothStep(1, 0, (t - .23f) / .35f);
            Vector3 axis = Vector3.Cross(Vector3.up, _away + transform.forward);
            _rest = _spine.localRotation;
            _posed = true;
            if (axis.sqrMagnitude > .0001f)
                _spine.rotation = Quaternion.AngleAxis(30f * axis.magnitude * impulse, axis) * _spine.rotation;
        }

        private void Update() => Restore();
        private void OnDisable() => Restore();

        private void Restore()
        {
            if (_posed && _spine) _spine.localRotation = _rest;
            _posed = false;
        }
    }
}
