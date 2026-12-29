using UnityEngine;
using UnityEngine.Rendering;

namespace GameCore.Combat.Feedback
{
    // Pose after locomotion, yielding both hands to action gestures.
    [DefaultExecutionOrder(160)]
    public sealed class EquipmentPresentation : MonoBehaviour
    {
        private Animator _animator;
        private AttackMotionPresentation _motion;
        private CombatGesture.Arm _left, _right;
        private Transform _rack, _weapon, _shield, _string, _focus;
        private CombatProp _stowed;
        private CombatProp _kind;
        private byte _gear;

        public static void Apply(Transform actor, byte gear)
        {
            if (!actor || !Application.isPlaying || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            if (!actor.TryGetComponent<EquipmentPresentation>(out var view))
            {
                if (gear == 0 || !actor.TryGetComponent<Animator>(out var animator) || !animator.isHuman) return;
                view = actor.gameObject.AddComponent<EquipmentPresentation>();
                view._animator = animator;
                actor.TryGetComponent(out view._motion);
            }
            view.Clear();
            view._gear = gear;
            view.enabled = gear != 0;
        }

        private void Bind()
        {
            var left = _animator.GetBoneTransform(HumanBodyBones.LeftHand);
            var right = _animator.GetBoneTransform(HumanBodyBones.RightHand);
            if (!left || !right) return;
            _left = new CombatGesture.Arm(_animator, false);
            _right = new CombatGesture.Arm(_animator, true);
            _rack = new GameObject("Equipped gear").transform;
            _kind = CombatGear.Primary(_gear);
            if (_kind != CombatProp.None) _weapon = CombatEffect.Make(_kind, _rack);
            if (_kind == CombatProp.Bow) _string = CombatEffect.Make(CombatProp.Bowstring, _rack);
            _stowed = CombatGear.Includes(_gear, CombatProp.Wand) ? CombatProp.Wand :
                CombatGear.Includes(_gear, CombatProp.Staff) ? CombatProp.Staff : CombatProp.None;
            if (_stowed != CombatProp.None && _stowed != _kind)
                _focus = CombatEffect.Make(_stowed, _rack);
            if (CombatGear.Includes(_gear, CombatProp.Shield)) _shield = CombatEffect.Make(CombatProp.Shield, _rack);
        }

        internal bool Carries(CombatProp prop) => isActiveAndEnabled &&
            (prop == _kind || (prop == CombatProp.Shield && _shield));

        private void Update()
        {
            _left?.Restore();
            _right?.Restore();
        }

        private void LateUpdate()
        {
            if (!_animator || !_animator.isActiveAndEnabled) { Clear(); return; }
            if (!_rack) Bind();
            if (!_rack) return;
            bool busy = TryGetComponent<CombatGesture>(out var gesture) && gesture.isActiveAndEnabled;
            _rack.gameObject.SetActive(!busy);
            if (busy) return;

            var facing = _motion ? _motion.VisualFacing : transform.rotation;
            float guard = CombatGesture.GuardWeight(_animator);
            if (_weapon && _kind == CombatProp.Sword && guard > 0)
                CombatGesture.PoseSword(_right, _weapon, facing, guard, 0);
            else if (_weapon)
            {
                bool bow = _kind == CombatProp.Bow;
                var arm = bow ? _left : _right;
                CarryPose(arm, _kind, facing, _animator, out var goal, out var rotation, out float weight);
                arm.Reach(goal, weight);
                if (_kind == CombatProp.Sword) rotation = CombatGesture.SwordGrip(rotation, arm.Forearm);
                if (_kind == CombatProp.Axe) rotation *= Quaternion.Euler(0,-90,0);
                _weapon.SetPositionAndRotation(arm.Hold(rotation * Vector3.up), rotation);
                if (bow)
                {
                    var centre = _weapon.position - rotation * Vector3.forward * CombatPropMesh.BowDepth;
                    var half = rotation * Vector3.up * CombatPropMesh.BowHalfHeight;
                    CombatGesture.SetString(_string, centre + half, centre - half, 1);
                }
            }
            if (_focus)
            {
                bool wand = _stowed == CombatProp.Wand;
                var bone = _animator.GetBoneTransform(wand ? HumanBodyBones.Hips : HumanBodyBones.Spine);
                var offset = wand ? new Vector3(.21f,0,-.12f) : new Vector3(0,0,-.19f);
                _focus.SetPositionAndRotation(bone.position + facing*offset, facing*Quaternion.Euler(0,0,wand ? -12 : -34));
            }
            if (_shield)
            {
                if (_kind == CombatProp.Bow)
                {
                    var spine = _animator.GetBoneTransform(HumanBodyBones.Chest)
                        ?? _animator.GetBoneTransform(HumanBodyBones.Spine);
                    _shield.SetPositionAndRotation(spine.position - transform.forward*.22f, facing*Quaternion.Euler(0,180,0));
                    return;
                }
                CombatGesture.PoseShield(_left, _shield, facing, guard, 0);
            }
        }

        // Gestures start and finish at this same grip, including stride bias.
        internal static void CarryPose(CombatGesture.Arm arm, CombatProp kind, Quaternion facing, Animator animator,
            out Vector3 goal, out Quaternion rotation, out float weight)
        {
            float stride = Mathf.Clamp01(animator.GetFloat("Speed") / 5.335f);
            bool bow = kind == CombatProp.Bow;
            float side = bow ? -1 : 1;
            float pitch = kind switch
            {
                CombatProp.Staff => 20,
                CombatProp.Bow => 30,
                CombatProp.Wand => 54,
                _ => 68
            };
            goal = arm.Shoulder + facing * new Vector3(bow ? -.32f : .19f, -.41f + .12f * stride, .31f);
            rotation = facing * Quaternion.Euler(pitch - 12 * stride, side * 13, -side * 16);
            weight = .82f - .19f * stride;
        }

        private void Clear()
        {
            _left?.Restore();
            _right?.Restore();
            if (_rack)
            {
                _rack.gameObject.SetActive(false);
                Destroy(_rack.gameObject);
            }
            _rack = _weapon = _shield = _string = _focus = null;
            _left = _right = null;
        }

        private void OnDisable() => Clear();
    }
}
