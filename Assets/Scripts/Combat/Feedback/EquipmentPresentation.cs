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
        private bool _held;
        private bool _dead, _drawn;
        private float _heading;
        private AnimatorOverrideController _meleeSet, _unarmed, _kick, _activeSet;
        private bool _kicking;
        private const string Locomotion = "Idle Walk Run Blend";

        public void SetDead(bool dead)
        {
            _dead = dead;
            UpdateController();
        }

        private bool Stowed => ShouldStow(GameCore.EncounterMode.EncounterSessionLocator.Authority?.IsEncounterActive == true, _held);

        private void UpdateController()
        {
            if (!_animator) return;
            AnimatorOverrideController next = null;
            if (isActiveAndEnabled)
            {
                if (_gear == 0) next = _kicking && _kick ? _kick : _unarmed;
                else if (_meleeSet && (!Stowed || _dead)) next = _meleeSet;
            }
            if (next == _activeSet) return;
            // Rebinding an override during a shot resets its animated hands to idle.
            // The normal Update will pick up the latest equipment after recovery.
            if (!_dead && isActiveAndEnabled && TryGetComponent<CombatGesture>(out var gesture)
                && gesture.IsAiming) return;
            var current = _animator.runtimeAnimatorController;
            var original = _activeSet ? _activeSet.runtimeAnimatorController : current;
            if (_activeSet && current != _activeSet || next && next.runtimeAnimatorController != original) return;
            _activeSet = next;
            _drawn = next && next == _meleeSet;
            SyncHeading();
            _animator.runtimeAnimatorController = next ? next : original;
        }

        internal void SyncHeading() => _heading = transform.eulerAngles.y;

        public bool PrepareUnarmedStrike(bool kick)
        {
            if (_gear != 0 || !isActiveAndEnabled || _dead || !_unarmed || (kick && !_kick)) return false;
            _kicking = kick;
            UpdateController();
            return _activeSet == (kick ? _kick : _unarmed);
        }

        public bool UsesMeleeMotion(CombatProp weapon) =>
            _drawn && !_dead && _kind == weapon && _animator.runtimeAnimatorController == _meleeSet;

        internal static bool PlayShieldAction(Transform actor, string action)
        {
            if (!actor.TryGetComponent<EquipmentPresentation>(out var view) || !view._drawn ||
                !CombatGear.Includes(view._gear, CombatProp.Shield)) return false;
            if (!view._dead && view._animator.isActiveAndEnabled)
                view._animator.CrossFadeInFixedTime("Base Layer.Shield " + action, .08f, 0, 0f);
            return true;
        }

        private void UpdateCombatPose()
        {
            UpdateController();
            if (!_animator || !_animator.isActiveAndEnabled) return;
            var state = _animator.GetCurrentAnimatorStateInfo(0);
            if (_animator.IsInTransition(0)) return;
            if (state.IsName("Shield Death"))
            {
                if (!_dead || !_activeSet) _animator.CrossFadeInFixedTime(Locomotion, .15f);
                return;
            }
            if (_dead && _activeSet)
            {
                _animator.CrossFadeInFixedTime("Base Layer.Shield Death", .1f, 0, 0f);
                return;
            }
            if (!_drawn) return;
            // Observer interpolation may briefly restore the pre-attack yaw.
            // Keep the completed swing's heading until the visual facing settles.
            if (_motion && _motion.IsReleasingFacing) return;
            float yaw = transform.eulerAngles.y;
            float delta = Mathf.DeltaAngle(_heading, yaw);
            if (state.IsName(Locomotion) && _animator.GetFloat("Speed") < .1f)
            {
                if (Mathf.Abs(delta) < 40f) return;
                var turn = Mathf.Abs(delta) > 135f ? "Turn" : delta > 0 ? "Right Turn" : "Left Turn";
                _animator.CrossFadeInFixedTime("Base Layer.Shield " + turn, .08f, 0, 0f);
            }
            _heading = yaw;
        }

        public static bool ShouldStow(bool encounter, bool held) => !encounter && !held;

        public static void SetHeld(Transform actor, bool held)
        {
            if (!actor.TryGetComponent<EquipmentPresentation>(out var view)) return;
            view._held = held;
            view.UpdateController();
        }

        public static void Apply(Transform actor, byte gear)
        {
            if (!actor || !Application.isPlaying || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            if (!actor.TryGetComponent<EquipmentPresentation>(out var view))
            {
                if (!actor.TryGetComponent<Animator>(out var animator) || !animator.isHuman) return;
                view = actor.gameObject.AddComponent<EquipmentPresentation>();
                view._animator = animator;
                actor.TryGetComponent(out view._motion);
            }
            view.Clear();
            view._gear = gear;
            view._kicking = false;
            if (gear == 0 && !view._unarmed)
            {
                view._unarmed = Resources.Load<AnimatorOverrideController>("Unarmed");
                view._kick = Resources.Load<AnimatorOverrideController>("UnarmedKick");
            }
            view._kind = CombatGear.Primary(gear);
            var resource = CombatGear.MeleeSet(gear);
            view._meleeSet = resource == null ? null : Resources.Load<AnimatorOverrideController>(resource);
            view.enabled = true;
            view.UpdateController();
        }

        private void Bind()
        {
            var left = _animator.GetBoneTransform(HumanBodyBones.LeftHand);
            var right = _animator.GetBoneTransform(HumanBodyBones.RightHand);
            if (!left || !right) return;
            _left = new CombatGesture.Arm(_animator, false);
            _right = new CombatGesture.Arm(_animator, true);
            _rack = new GameObject("Equipped gear").transform;
            if (_kind != CombatProp.None) _weapon = CombatEffect.Make(_kind, _rack);
            if (_kind == CombatProp.Bow) _string = CombatEffect.Make(CombatProp.Bowstring, _rack);
            _stowed = CombatGear.Includes(_gear, CombatProp.Wand) ? CombatProp.Wand :
                CombatGear.Includes(_gear, CombatProp.Staff) ? CombatProp.Staff : CombatProp.None;
            if (_stowed != CombatProp.None && _stowed != _kind)
                _focus = CombatEffect.Make(_stowed, _rack);
            if (CombatGear.Includes(_gear, CombatProp.Shield)) _shield = CombatEffect.Make(CombatProp.Shield, _rack);
        }

        internal bool Carries(CombatProp prop) => isActiveAndEnabled &&
            (prop == _kind || (prop == CombatProp.Shield && CombatGear.Includes(_gear, prop)));

        private void Update()
        {
            UpdateCombatPose();
            _left?.Restore();
            _right?.Restore();
        }

        private void LateUpdate()
        {
            if (_gear == 0) return;
            if (!_animator || !_animator.isActiveAndEnabled) { Clear(); return; }
            if (!_rack) Bind();
            if (!_rack) return;
            bool busy = TryGetComponent<CombatGesture>(out var gesture) && gesture.isActiveAndEnabled;
            bool casting = busy && gesture.CastSkeleton && CombatGear.IsWeapon(_kind);
            _rack.gameObject.SetActive(!busy || casting);
            if (busy && !casting) return;
            // The casting gesture supplies its own focus and shield. Keep the
            // regular weapon on the hip or back while the casting hand is free.
            if (_shield) _shield.gameObject.SetActive(!casting);
            if (_focus) _focus.gameObject.SetActive(!casting);

            if (casting || (Stowed && !_drawn))
            {
                Stow(casting ? gesture.CastSkeleton.rotation : transform.rotation);
                return;
            }

            var facing = _motion ? _motion.VisualFacing : transform.rotation;
            float guard = CombatGesture.GuardWeight(_animator);
            if (_drawn && _weapon)
            {
                var state = _animator.GetCurrentAnimatorStateInfo(0);
                bool attack = state.IsName("Attack");
                _right.AttachMelee(_weapon, facing, _kind, attack ? state.normalizedTime : 0);
                if (_shield)
                {
                    if (attack || state.IsName("Shield Left Turn") || state.IsName("Shield Right Turn")
                        || state.IsName("Shield Turn") || state.IsName("Hit") || state.IsName("Shield Impact Back"))
                        _left.PlaceShield(_shield, facing, 1, 1);
                    else _left.AttachShield(_shield, facing);
                }
            }
            else if (_weapon && _kind == CombatProp.Sword && guard > 0)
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
                    var centre = _weapon.position - rotation * Vector3.forward * .24f;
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
            if (_shield && !_drawn)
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

        private void Stow(Quaternion facing)
        {
            var hips = _animator.GetBoneTransform(HumanBodyBones.Hips);
            var spine = _animator.GetBoneTransform(HumanBodyBones.Spine) ?? hips;
            if (_weapon)
            {
                bool hip = _kind is CombatProp.Sword or CombatProp.Axe or CombatProp.Hammer or CombatProp.Wand;
                var rotation = facing * (hip ? Quaternion.Euler(-125, 0, 8) : Quaternion.Euler(0, 0, -29));
                var position = hip ? hips.position + facing * new Vector3(-.23f, .02f, .09f)
                    : spine.position + facing * (_kind == CombatProp.Trident
                        ? new Vector3(-.24f, -.4f, -.22f) : new Vector3(.035f, .13f, -.22f));
                _weapon.SetPositionAndRotation(position, rotation);
                if (_string)
                {
                    var centre = position - rotation * Vector3.forward * .24f;
                    var half = rotation * Vector3.up * .67f;
                    CombatGesture.SetString(_string, centre + half, centre - half, 1);
                }
            }
            if (_shield) _shield.SetPositionAndRotation(spine.position + facing * new Vector3(0,.14f,-.34f),
                facing * Quaternion.Euler(0,180,0));
            if (_focus) _focus.SetPositionAndRotation(spine.position + facing * new Vector3(.18f,.08f,-.18f),
                facing * Quaternion.Euler(0,0,25));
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

        private void OnDisable() { UpdateController(); Clear(); }
    }
}
