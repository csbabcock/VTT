using UnityEngine;
using UnityEngine.Rendering;

namespace GameCore.Combat.Feedback
{
    // Pose after locomotion, yielding both hands to action gestures.
    [DefaultExecutionOrder(160)]
    public sealed class EquipmentPresentation : MonoBehaviour
    {
        private static readonly int Speed = Animator.StringToHash("Speed");
        private Animator _animator;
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
            _left = new CombatGesture.Arm(left, _animator.GetBoneTransform(HumanBodyBones.LeftMiddleProximal));
            _right = new CombatGesture.Arm(right, _animator.GetBoneTransform(HumanBodyBones.RightMiddleProximal));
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

            var facing = transform.rotation;
            float stride = Mathf.Clamp01(_animator.GetFloat(Speed) / 5.335f);
            if (_weapon)
            {
                bool bow = _kind == CombatProp.Bow;
                var arm = bow ? _left : _right;
                float side = bow ? -1 : 1;
                float pitch = _kind switch
                {
                    CombatProp.Staff => 20,
                    CombatProp.Bow => 30,
                    CombatProp.Wand => 54,
                    _ => 68
                };
                // Keep the clip's hand swing while biasing the elbow away from the hip.
                var goal = arm.Shoulder + facing * new Vector3(side*(bow ? .32f : .19f), -.41f + .12f*stride, .31f);
                arm.Reach(goal, .82f - .19f*stride);
                var rotation = facing * Quaternion.Euler(pitch - 12*stride, side*13, -side*16);
                if (_kind == CombatProp.Axe) rotation *= Quaternion.Euler(0,-90,0);
                _weapon.SetPositionAndRotation(arm.Grip, rotation);
                if (bow)
                {
                    var centre = arm.Grip - rotation * Vector3.forward * .24f;
                    var half = rotation * Vector3.up * .67f;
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
            if (_shield)            {
                if (_kind == CombatProp.Bow)
                {
                    var spine = _animator.GetBoneTransform(HumanBodyBones.Chest)
                        ?? _animator.GetBoneTransform(HumanBodyBones.Spine);
                    _shield.SetPositionAndRotation(spine.position - transform.forward*.22f, facing*Quaternion.Euler(0,180,0));
                    return;
                }
                _left.Reach(_left.Shoulder + facing * new Vector3(-.19f,-.29f,.34f), .86f);
                var grip = Vector3.Lerp(_left.Grip, _left.Hand.parent.position, .33f);
                _shield.SetPositionAndRotation(grip + facing * new Vector3(-.08f,0,.09f), facing*Quaternion.Euler(0,-43,0));
            }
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
