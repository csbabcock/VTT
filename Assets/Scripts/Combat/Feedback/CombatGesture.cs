using UnityEngine;
using UnityEngine.Rendering;

namespace GameCore.Combat.Feedback
{
    // Overlays hands after AttackMotionPresentation has placed the skeleton.
    [DefaultExecutionOrder(150)]
    public sealed class CombatGesture : MonoBehaviour
    {
        private Transform _root, _prop, _shield, _arrow, _target;
        private Transform _upperString, _lowerString;
        private GestureEffects _effects;
        private AttackMotionPresentation _motion;
        private Animator _animator;
        private Arm _right, _left;
        private CombatProp _kind;
        private float _time;
        private double _castStarted;
        private bool _casting, _manual, _clipDriven;
        private Vector3 _launch, _direction;
        private bool _released, _carried, _shieldCarried;
        private System.Func<double> _clock;
        private Transform _spine, _head;
        private Quaternion _spineRest, _headRest;
        private bool _turned;
        private Transform _aimSkeleton;
        private Quaternion _aimRest;
        internal Transform CastSkeleton => _casting ? _aimSkeleton : null;
        internal bool IsAiming => _aimSkeleton && isActiveAndEnabled;
        private int _castExit;
        private float _exitPhase;

        internal sealed class Arm
        {
            private readonly Transform _upper, _lower;
            private Quaternion _shoulder, _elbow;
            private bool _posed;
            public readonly Transform Hand;

            private readonly Transform _knuckle, _index, _little, _middle;
            private Quaternion _wrist;
            private bool _aligned;
            public Vector3 Shoulder => _upper.position;
            public Vector3 Forearm => Hand.position - _lower.position;
            public Vector3 Grip => _knuckle ? Vector3.Lerp(Hand.position,_knuckle.position,.78f) : Hand.position;

            public Arm(Animator animator, bool right)
            {
                Hand = animator.GetBoneTransform(right ? HumanBodyBones.RightHand : HumanBodyBones.LeftHand);
                _knuckle = animator.GetBoneTransform(right ? HumanBodyBones.RightMiddleProximal : HumanBodyBones.LeftMiddleProximal);
                _middle = animator.GetBoneTransform(right ? HumanBodyBones.RightMiddleIntermediate : HumanBodyBones.LeftMiddleIntermediate);
                _index = animator.GetBoneTransform(right ? HumanBodyBones.RightIndexProximal : HumanBodyBones.LeftIndexProximal);
                _little = animator.GetBoneTransform(right ? HumanBodyBones.RightLittleProximal : HumanBodyBones.LeftLittleProximal);
                _lower = Hand.parent;
                _upper = _lower.parent;
            }

            // Approximate the shaft through the curled fingers, limiting wrist deviation.
            public Vector3 Hold(Vector3 shaft)
            {
                if (!_index || !_little || !_middle) return Grip;
                var across = _index.position - _little.position;
                if (across.sqrMagnitude < .00001f) return Grip;
                float alignment = Vector3.Dot(across.normalized, shaft);
                if (alignment < 0) shaft = -shaft;
                _wrist = Hand.localRotation;
                _aligned = true;
                var correction = Quaternion.FromToRotation(across,shaft);
                // Fade through perpendicular instead of flipping the wrist by 64 degrees.
                float limit = 32f * Mathf.SmoothStep(0, 1, Mathf.Abs(alignment) / .32f);
                Hand.rotation = Quaternion.RotateTowards(Quaternion.identity, correction, limit) * Hand.rotation;
                return Vector3.Lerp(Grip, _middle.position, .48f);
            }

            public void PlaceShield(Transform shield, Quaternion facing, float guard, float action)
            {
                // Bend the elbow out so the forearm crosses the ribs. The back of
                // the shield lies along the forearm, with the fist at the far grip.
                var carry = Vector3.Lerp(new Vector3(-.04f, -.32f, .27f), new Vector3(.055f, -.09f, .22f), guard);
                var goal = Vector3.Lerp(carry, new Vector3(-.04f, -.13f, .23f), action);
                Reach(Shoulder + facing * goal, 1f, facing * new Vector3(-.85f, -1f, .12f));
                AttachShield(shield, facing);
            }

            public void AttachMelee(Transform weapon, Quaternion facing, CombatProp kind, float phase)
            {
                var axis = _index && _little ? (_index.position - _little.position).normalized : facing * Vector3.up;
                if (kind == CombatProp.Trident)
                {
                    // The library has no spear thrust. Level the shaft as the punching arm extends.
                    float thrust = Mathf.SmoothStep(0, 1, phase / .24f)
                        * Mathf.SmoothStep(1, 0, (phase - .55f) / .38f);
                    axis = facing * Quaternion.Euler(Mathf.Lerp(25, 90, thrust), -3, 0) * Vector3.up;
                }
                var normal = Vector3.ProjectOnPlane(facing * Vector3.right, axis);
                if (normal.sqrMagnitude < .001f) normal = Vector3.ProjectOnPlane(facing * Vector3.forward, axis);
                var rotation = Quaternion.LookRotation(normal, axis);
                if (kind is CombatProp.Sword or CombatProp.Axe or CombatProp.Hammer)
                    rotation = SwordGrip(rotation, Forearm);
                if (kind == CombatProp.Trident) rotation *= Quaternion.Euler(0, 90, 0);
                weapon.SetPositionAndRotation(Hold(axis), rotation);
            }

            public void AttachShield(Transform shield, Quaternion facing)
            {
                var across = (Hand.position - _lower.position).normalized;
                var outward = facing * new Vector3(-.72f, 0, 1);
                var normal = Vector3.ProjectOnPlane(outward, across).normalized;
                var up = Vector3.Cross(normal, across);
                var rotation = Quaternion.LookRotation(normal, up);
                shield.SetPositionAndRotation(Hold(up) - rotation * CombatPropMesh.ShieldGrip, rotation);
            }

            // Two-bone reach, preserving the rig's segment lengths and favouring a low elbow.
            public void Reach(Vector3 goal, float weight, Vector3? pole = null)
            {
                if (!_upper || !_lower || !Hand) return;
                _shoulder = _upper.localRotation;
                _elbow = _lower.localRotation;
                _posed = true;
                Vector3 a = _upper.position;
                Vector3 ray = goal-a;
                float x = Vector3.Distance(a,_lower.position);
                float y = Vector3.Distance(Hand.position,_lower.position);
                if (x*y < .0001f || ray.sqrMagnitude < .0001f) return;
                float d = Mathf.Clamp(ray.magnitude,Mathf.Abs(x-y)+.001f,x+y-.001f);
                Vector3 dir = ray.normalized;
                float along = (x*x-y*y+d*d)/(2*d);
                Vector3 bend = Vector3.ProjectOnPlane(pole ?? Vector3.down,dir).normalized;
                Vector3 mid = dir*along + bend*Mathf.Sqrt(Mathf.Max(0,x*x-along*along));
                _upper.rotation = Quaternion.FromToRotation(_lower.position-a,mid)*_upper.rotation;
                _lower.rotation = Quaternion.FromToRotation(Hand.position-_lower.position,dir*d-mid)*_lower.rotation;
                _upper.localRotation = Quaternion.Slerp(_shoulder,_upper.localRotation,weight);
                _lower.localRotation = Quaternion.Slerp(_elbow,_lower.localRotation,weight);
            }

            public void Restore()
            {
                if (_aligned && Hand) Hand.localRotation = _wrist;
                _aligned = false;
                if (!_posed) return;
                if (_upper) _upper.localRotation = _shoulder;
                if (_lower) _lower.localRotation = _elbow;
                _posed = false;
            }
        }

        public static void Play(Transform actor, CombatProp kind, bool shield = false,
            Transform target = null, bool manual = false, bool casting = false, System.Func<double> clock = null,
            bool fire = false, bool bowDraw = false, bool potion = false)
        {
            if (!actor || !actor.gameObject.activeInHierarchy || !Application.isPlaying || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            var animator = actor.GetComponent<Animator>();
            if (!animator || !animator.isActiveAndEnabled || !animator.isHuman) return;
            bool useCast = casting && !potion && animator.runtimeAnimatorController &&
                animator.HasState(0, Animator.StringToHash("Base Layer.Cast Right Enter"));
            if (casting && !useCast && EquipmentPresentation.PlayShieldAction(actor, "Casting")) return;
            var right = animator.GetBoneTransform(HumanBodyBones.RightHand);
            var left = animator.GetBoneTransform(HumanBodyBones.LeftHand);
            if (!right || !left) return;
            if (!actor.TryGetComponent<CombatGesture>(out var g)) g = actor.gameObject.AddComponent<CombatGesture>();
            if (manual && g._root) return;
            g.Clear();
            g._root = new GameObject("Combat gesture").transform;
            g._left = new Arm(animator, false);
            g._right = new Arm(animator, true);
            g._time = 0;
            g._animator = animator;
            g._spine = animator.GetBoneTransform(HumanBodyBones.Spine);
            g._head = animator.GetBoneTransform(HumanBodyBones.Head);
            actor.TryGetComponent<EquipmentPresentation>(out var equipment);
            g._clipDriven = !manual && !casting && clock == null && equipment && equipment.UsesMeleeMotion(kind);
            if (!manual && !casting && clock == null && (g._clipDriven || kind is CombatProp.Sword or CombatProp.None)
                && actor.TryGetComponent<AttackMotionPresentation>(out var motion) && motion.IsPlaying)
                g._motion = motion;
            g._clock = clock;
            g._kind = kind;
            g._carried = equipment && equipment.Carries(kind);
            g._shieldCarried = equipment && equipment.Carries(CombatProp.Shield);
            // Projectile RPCs supply the focus. The shield comes from replicated gear.
            if (useCast) shield |= g._shieldCarried;
            g._manual = manual;
            g._target = target;
            g._casting = casting;
            g._released = false;
            if (kind != CombatProp.None) g._prop = CombatEffect.Make(kind,g._root);
            if (kind == CombatProp.Bow)
            {
                g._arrow = CombatEffect.Make(CombatProp.Arrow,g._root);
                g._upperString = CombatEffect.Make(CombatProp.Bowstring,g._root);
                g._lowerString = CombatEffect.Make(CombatProp.Bowstring,g._root);
            }
            else if (shield) g._shield = CombatEffect.Make(CombatProp.Shield,g._root);
            if (useCast || (g._arrow && bowDraw && clock != null &&
                animator.HasState(0, Animator.StringToHash("Base Layer.Bow Draw"))))
            {
                g._aimSkeleton = actor.Find("Skeleton");
                if (g._aimSkeleton)
                {
                    g._aimRest = g._aimSkeleton.localRotation;
                    float elapsed = clock == null ? 0 : (float)clock();
                    if (useCast)
                    {
                        g._castStarted = Time.timeAsDouble;
                        StartCast(animator, kind, shield, elapsed);
                    }
                    else StartBowDraw(animator, elapsed);
                }
            }
            g._effects = GestureEffects.Create(g._root, kind, casting, fire);
            g.enabled = true;
        }

        internal bool TryLaunch(System.Func<double> clock, out Vector3 origin)
        {
            origin = _launch;
            return _root && _released && ReferenceEquals(clock, _clock);
        }

        private void Update()
        {
            if (_aimSkeleton) _aimSkeleton.localRotation = _aimRest;
            RestoreTurn();
            _right?.Restore();
            _left?.Restore();
        }

        private void LateUpdate()
        {
            // Only targeted melee follows the observed Attack state, including its
            // entry blend. Projectiles retain their shared server release clock.
            if (_motion)
            {
                if (!_motion.IsPlaying) { enabled = false; return; }
                _time = _motion.StrikeProgress * 1.05f;
            }
            else if (_clock != null) _time = (float)_clock();
            // A spell can start partway through a long frame. Don't count that
            // frame's previous time against the new cast.
            else if (CastSkeleton) _time = (float)(Time.timeAsDouble - _castStarted);
            else _time += Time.deltaTime;
            if (!_root || _right == null || !_right.Hand || !_left.Hand || _time >= 1.05f) { enabled=false; return; }
            float t = _time/1.05f;
            float weight = Mathf.SmoothStep(0,1,Mathf.Min(t*5,(1-t)*5));
            Vector3 origin = transform.position+Vector3.up*1.35f;
            Vector3 forward = transform.forward;
            if (_target && _target != transform)
                forward = Vector3.ProjectOnPlane(_target.position-transform.position,Vector3.up).normalized;
            if (forward.sqrMagnitude < .01f) forward=transform.forward;
            var right = Vector3.Cross(Vector3.up,forward).normalized;
            var facing = _motion ? _motion.VisualFacing : Quaternion.LookRotation(forward);
            float size = _carried ? 1 : weight;
            if (_clipDriven)
            {
                _right.AttachMelee(_prop, facing, _kind, t);
                if (_shield) _left.PlaceShield(_shield, facing, 1, weight);
                _effects?.Draw(_time, _prop, _prop.position, facing);
                return;
            }
            if (_aimSkeleton)
            {
                if (_casting) KeepCastRecovery();
                // Rotate only the visual rig. Leave the actor and collider in place.
                _aimSkeleton.rotation = Quaternion.Slerp(transform.rotation, facing, weight) * _aimRest;
                if (_casting) PoseCast(facing, weight);
                else PoseBow(facing, weight);
                return;
            }
            PoseTorso(facing, t, weight);
            if (_arrow)
            {
                float draw = Mathf.SmoothStep(0,1,t*1.9f);
                float release = Mathf.SmoothStep(0,1,(t-.58f)*9);
                float recover = Mathf.SmoothStep(0,1,(t-.72f)*4);
                // Anchor beside the jaw so the rear of the arrow clears the raised guard.
                ReachFromCarry(_left, origin + forward * .56f + right * .08f - Vector3.up * (recover * .17f),
                    facing, weight);
                _right.Reach(origin + forward * (.34f - .24f * draw - .09f * release)
                    + right * (.16f + .16f * release) + Vector3.up * .015f, weight);
                var centre = _prop.position - _prop.forward * (.24f * size);
                var half = _prop.up * (.67f * size);
                var pulled = Vector3.Lerp(_right.Grip, centre, Mathf.SmoothStep(0, 1, (t - .58f) * 18));
                var nock = Vector3.Lerp(centre, pulled, weight);
                SetString(_upperString, centre + half, nock, size);
                SetString(_lowerString, centre - half, nock, size);
                if (!_released)
                {
                    _direction = (_prop.position+Vector3.up*.05f-_right.Grip).normalized;
                    _launch = _right.Grip+_direction*.61f;
                    _released = _time >= ProjectileFlight.Release;
                }
                if (_clock != null && _released) _arrow.gameObject.SetActive(false);
                _arrow.SetPositionAndRotation(_launch+_direction*(Mathf.Max(0,t-.58f)*13),
                    Quaternion.FromToRotation(Vector3.up,_direction));
                _arrow.localScale = Vector3.one*weight;
            }
            else if (_casting || (_manual && _kind != CombatProp.Sword))
            {
                float windup = Mathf.Sin(Mathf.PI*Mathf.Clamp01(t/.34f));
                float recover = Mathf.SmoothStep(0,1,(t-.67f)*3.5f);
                float stroke = Mathf.SmoothStep(0,1,(t-.24f)*(_kind==CombatProp.Axe ? 2.55f : 3.1f))
                    - .32f*recover;
                var goal = _casting
                    ? origin+right*.19f+forward*.45f+Vector3.up*(.28f-.33f*stroke)
                    : origin+right*(.41f-.45f*stroke)+forward*(.41f-.24f*windup+.15f*stroke)+Vector3.up*(.38f-.58f*stroke);
                var rotation = facing * Quaternion.Euler(
                    _casting ? (_kind == CombatProp.Staff ? 12 : 55) * stroke : 110 * stroke - 31 * windup, 0, -14);
                ReachFromCarry(_right, goal, rotation, weight);
            }
            else if (_prop)
            {
                PoseSword(_right, _prop, facing, GuardWeight(_animator), t);
            }
            if (_shield)
            {
                PoseShield(_left, _shield, facing, GuardWeight(_animator), weight);
            }
            if (_kind == CombatProp.Axe && _prop) _prop.Rotate(0,-90,0);
            if (_prop) _prop.localScale = Vector3.one*size;
            var tip = _casting && _prop
                ? _prop.TransformPoint(Vector3.up * (_kind == CombatProp.Staff ? .98f : .42f))
                : _right.Grip + facing * Vector3.forward * .1f;
            if (_casting) CaptureRelease(tip);
            _effects?.Draw(_time, _prop, tip, facing);
            if (_shield) _shield.localScale = Vector3.one*(_shieldCarried ? 1 : weight);
        }

        public static void StartCast(Animator animator, CombatProp focus, bool shield, float elapsed) =>
            StartAimedState(animator, focus == CombatProp.None && !shield
                ? "Base Layer.Cast Both Enter" : "Base Layer.Cast Right Enter", elapsed, 1f);

        // Bow_Notch holds full draw from halfway through the clip.
        public static void StartBowDraw(Animator animator, float elapsed) =>
            StartAimedState(animator, "Base Layer.Bow Draw", elapsed, .5f);

        private static void StartAimedState(Animator animator, string state, float elapsed, float exitPhase)
        {
            // Keep late observers before the exit point, even on a slow frame.
            float offset = exitPhase * Mathf.Clamp(elapsed / ProjectileFlight.Release, 0, .999f);
            if (ProjectileFlight.Release - elapsed < .1f)
                animator.Play(state, 0, offset);
            else
                animator.CrossFade(state, .04f, 0, offset);
        }

        // A slow owner's NetworkAnimator can publish Release after the observer
        // has already reached Exit on the shared clock. Only correct that rewind
        // within this cast. Hits and other interruptions remain authoritative.
        private void KeepCastRecovery()
        {
            var state = _animator.GetCurrentAnimatorStateInfo(0);
            if (state.IsName("Cast Both Exit") || state.IsName("Cast Right Exit"))
            {
                _castExit = state.fullPathHash;
                _exitPhase = state.normalizedTime;
            }
            else if (_castExit != 0 && !_animator.IsInTransition(0) &&
                (state.IsName("Cast Both Release") || state.IsName("Cast Right Release")))
            {
                _animator.Play(_castExit, 0, _exitPhase);
                _animator.Update(0);
            }
        }

        private void PoseCast(Quaternion facing, float weight)
        {
            // The mirrored Simple clip frees the left arm for a shield.
            if (_shield)
            {
                _left.PlaceShield(_shield, facing, 1, weight);
                _shield.localScale = Vector3.one * (_shieldCarried ? 1 : weight);
            }
            Vector3 tip;
            if (_prop)
            {
                bool staff = _kind == CombatProp.Staff;
                float extend = Mathf.SmoothStep(0, 1, (_time - .16f) / .38f)
                    * Mathf.SmoothStep(1, 0, (_time - .8f) / .22f);
                var rotation = facing * Quaternion.Euler(Mathf.Lerp(staff ? 20 : 54,
                    staff ? 24 : 82, extend), 0, -12);
                _prop.SetPositionAndRotation(_right.Hold(rotation * Vector3.up), rotation);
                _prop.localScale = Vector3.one * (_carried ? 1 : weight);
                tip = _prop.TransformPoint(Vector3.up * (staff ? .98f : .42f));
            }
            else
            {
                var hands = _shield ? _right.Grip : (_left.Grip + _right.Grip) * .5f;
                tip = hands + facing * Vector3.forward * .1f;
            }
            CaptureRelease(tip);
            // Let the hands rise before the two-handed charge becomes visible.
            float charge = !_shield && !_prop
                ? Mathf.InverseLerp(.24f, ProjectileFlight.Release, _time) * ProjectileFlight.Release
                : _time;
            _effects?.Draw(charge, _prop, tip, facing);
        }

        private void CaptureRelease(Vector3 tip)
        {
            if (!_released && _time >= ProjectileFlight.Release)
            {
                _launch = tip;
                _released = true;
            }
        }

        private void PoseBow(Quaternion facing, float weight)
        {
            float draw = Mathf.SmoothStep(0, 1, (_time - .19f) / .13f);
            var rotation = Quaternion.Slerp(transform.rotation * Quaternion.Euler(30, -13, 16), facing, weight);
            _prop.SetPositionAndRotation(_left.Hold(rotation * Vector3.up), rotation);
            var centre = _prop.position - _prop.forward * .24f;
            var half = _prop.up * .67f;
            var grip = _right.Grip;
            // Match the flight's nominal 22 m/s while the string catches up to the limbs.
            var nock = Vector3.MoveTowards(Vector3.Lerp(centre, grip, draw), centre,
                Mathf.Max(0, _time - ProjectileFlight.Release) * 22f);
            SetString(_upperString, centre + half, nock, 1);
            SetString(_lowerString, centre - half, nock, 1);
            if (!_released)
            {
                _direction = (_prop.position + _prop.up * .05f - grip).normalized;
                _launch = grip + _direction * .61f;
                _released = _time >= ProjectileFlight.Release;
            }
            _arrow.gameObject.SetActive(!_released && draw > 0);
            _arrow.SetPositionAndRotation(_launch, Quaternion.FromToRotation(Vector3.up, _direction));
            _prop.localScale = Vector3.one * (_carried ? 1 : weight);
        }

        private void PoseTorso(Quaternion facing, float t, float weight)
        {
            if (!_spine || !_head || (_kind == CombatProp.None && !_casting)) return;
            // Layer only above the planted pelvis. The chest starts the cut
            // while the hand is still travelling back. Keep eyes on the target.
            float load = Mathf.SmoothStep(0, 1, t / .17f);
            float end = _kind == CombatProp.Axe ? .61f : _manual && _kind == CombatProp.Staff ? .55f : .38f;
            float drive = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.175f, end, t));
            float settle = Mathf.SmoothStep(1, 0, Mathf.InverseLerp(end + .07f, .92f, t));
            float coil = load * (1 - drive);
            float finish = drive * settle;
            Vector3 turn;
            if (_arrow)
                turn = new Vector3(-3, 28, 2) * Mathf.SmoothStep(0, 1, t / .5f) * weight;
            else if (_casting)
            {
                float cast = Mathf.SmoothStep(0, 1, (t - .29f) / .29f);
                turn = Vector3.Lerp(new Vector3(-7, 18, 5), new Vector3(9, -15, -4), cast) * weight;
            }
            else
                turn = new Vector3(-12, _motion ? 23 : 37, 12) * coil
                    + new Vector3(7, _motion ? -8 : -29, -8) * finish;

            _spineRest = _spine.localRotation;
            _headRest = _head.localRotation;
            _turned = true;
            var gaze = _head.rotation;
            _spine.rotation = facing * Quaternion.Euler(turn) * Quaternion.Inverse(facing) * _spine.rotation;
            _head.rotation = Quaternion.Slerp(_head.rotation, gaze, .82f);
        }

        private void RestoreTurn()
        {
            if (!_turned) return;
            if (_spine) _spine.localRotation = _spineRest;
            if (_head) _head.localRotation = _headRest;
            _turned = false;
        }

        private void ReachFromCarry(Arm arm, Vector3 goal, Quaternion rotation, float weight)
        {
            float reach = weight;
            if (_carried && _prop)
            {
                EquipmentPresentation.CarryPose(arm, _kind, transform.rotation, _animator,
                    out var carry, out var rest, out float bias);
                goal = Vector3.Lerp(carry, goal, weight);
                rotation = Quaternion.Slerp(rest, rotation, weight);
                reach = Mathf.Lerp(bias, 1f, weight);
            }
            arm.Reach(goal, reach);
            if (_prop) _prop.SetPositionAndRotation(arm.Hold(rotation * Vector3.up), rotation);
        }

        internal static float GuardWeight(Animator animator) =>
            animator.GetFloat("EncounterIdle") * Mathf.Clamp01(1f - animator.GetFloat("Speed"));

        // Keep the blade axis (Y), aligning the guard and cutting edges (X) with the forearm.
        public static Quaternion SwordGrip(Quaternion pose, Vector3 forearm)
        {
            var shaft = pose * Vector3.up;
            var edge = Vector3.ProjectOnPlane(forearm, shaft);
            if (edge.sqrMagnitude < .000001f) return pose;
            return Quaternion.LookRotation(Vector3.Cross(edge, shaft), shaft);
        }

        internal static void PoseSword(Arm arm, Transform sword, Quaternion facing, float guard, float t)
        {
            // Lead with the hilt. Let the edge trail the hand, then pass through
            // horizontal at contact and finish low on the opposite side.
            float lift = Mathf.SmoothStep(0, 1, t / .20f);
            float drive = Mathf.SmoothStep(0, 1, (t - .196f) / .235f);
            float cut = Mathf.SmoothStep(0, 1, (t - .21f) / .204f);
            float recover = Mathf.SmoothStep(0, 1, (t - .47f) / .44f);
            var carry = Vector3.Lerp(new Vector3(.19f, -.41f, .31f), new Vector3(.205f, -.16f, .34f), guard);
            var angles = Vector3.Lerp(new Vector3(68, 13, -16), new Vector3(39, 5, -13), guard);
            var chamber = Vector3.Lerp(carry, new Vector3(.30f, .28f, -.16f), lift);
            var sweep = Vector3.Lerp(chamber, new Vector3(.035f, -.24f, .255f), drive);
            sweep.x += .21f * Mathf.Sin(Mathf.PI * drive);
            sweep.z += .12f * Mathf.Sin(Mathf.PI * drive);
            var offset = Vector3.Lerp(sweep, carry, recover);
            // Pass the crossguard outside the shield rim on the way back.
            offset.x += .185f * Mathf.SmoothStep(0, 1, (t - .38f) / .10f) * (1 - recover);
            float action = lift * (1 - recover);
            arm.Reach(arm.Shoulder + facing * offset, Mathf.Lerp(.82f, 1, action),
                facing * new Vector3(.55f * action, -1, -.15f));
            var arc = Vector3.Lerp(angles, new Vector3(-60, -15, -32), lift);
            arc = Vector3.Lerp(arc, new Vector3(135, -15, 10), cut);
            arc.y -= 16 * Mathf.SmoothStep(0, 1, (t - .35f) / .10f);
            var returnArc = Vector3.Lerp(arc, angles, recover);
            returnArc.y += 40 * Mathf.Sin(Mathf.PI * recover);
            var rotation = SwordGrip(facing * Quaternion.Euler(returnArc), arm.Forearm);
            sword.SetPositionAndRotation(arm.Hold(rotation * Vector3.up), rotation);
        }

        internal static void PoseShield(Arm arm, Transform shield, Quaternion facing, float guard, float action)
        {
            arm.PlaceShield(shield, facing, guard, action);
        }

        internal static void SetString(Transform segment, Vector3 tip, Vector3 nock, float weight)
        {
            var offset = nock-tip;
            segment.SetPositionAndRotation(tip,Quaternion.FromToRotation(Vector3.up,offset));
            segment.localScale = new Vector3(weight,offset.magnitude,weight);
        }

        private void Clear()
        {
            if (_aimSkeleton) _aimSkeleton.localRotation = _aimRest;
            _aimSkeleton = null;
            _castExit = 0;
            RestoreTurn();
            _right?.Restore();
            _left?.Restore();
            if (_root)
            {
                _root.gameObject.SetActive(false);
                Destroy(_root.gameObject);
            }
            _effects = null;
            _motion = null;
            _clock = null;
            _root = _prop = _shield = _arrow = null;
        }

        private void OnDisable() => Clear();
    }
}
