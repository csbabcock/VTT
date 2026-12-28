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
        private Arm _right, _left;
        private CombatProp _kind;
        private float _time;
        private bool _casting, _manual;
        private Vector3 _launch, _direction;
        private bool _released, _carried, _shieldCarried;
        private System.Func<double> _clock;

        internal sealed class Arm
        {
            private readonly Transform _upper, _lower;
            private Quaternion _shoulder, _elbow;
            private bool _posed;
            public readonly Transform Hand;

            private readonly Transform _knuckle;
            public Vector3 Shoulder => _upper.position;
            public Vector3 Grip => _knuckle ? Vector3.Lerp(Hand.position,_knuckle.position,.78f) : Hand.position;

            public Arm(Transform hand, Transform knuckle)
            {
                Hand = hand;
                _knuckle = knuckle;
                _lower = hand.parent;
                _upper = _lower.parent;
            }

            // Two-bone reach, preserving the rig's segment lengths and favouring a low elbow.
            public void Reach(Vector3 goal, float weight)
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
                Vector3 bend = Vector3.ProjectOnPlane(Vector3.down,dir).normalized;
                Vector3 mid = dir*along + bend*Mathf.Sqrt(Mathf.Max(0,x*x-along*along));
                _upper.rotation = Quaternion.FromToRotation(_lower.position-a,mid)*_upper.rotation;
                _lower.rotation = Quaternion.FromToRotation(Hand.position-_lower.position,dir*d-mid)*_lower.rotation;
                _upper.localRotation = Quaternion.Slerp(_shoulder,_upper.localRotation,weight);
                _lower.localRotation = Quaternion.Slerp(_elbow,_lower.localRotation,weight);
            }

            public void Restore()
            {
                if (!_posed) return;
                if (_upper) _upper.localRotation = _shoulder;
                if (_lower) _lower.localRotation = _elbow;
                _posed = false;
            }
        }

        public static void Play(Transform actor, CombatProp kind, bool shield = false,
            Transform target = null, bool manual = false, bool casting = false, System.Func<double> clock = null, bool fire = false)
        {
            if (!actor || !actor.gameObject.activeInHierarchy || !Application.isPlaying || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            var animator = actor.GetComponent<Animator>();
            if (!animator || !animator.isActiveAndEnabled || !animator.isHuman) return;
            var right = animator.GetBoneTransform(HumanBodyBones.RightHand);
            var left = animator.GetBoneTransform(HumanBodyBones.LeftHand);
            if (!right || !left) return;
            if (!actor.TryGetComponent<CombatGesture>(out var g)) g = actor.gameObject.AddComponent<CombatGesture>();
            if (manual && g._root) return;
            g.Clear();
            g._root = new GameObject("Combat gesture").transform;
            g._left = new Arm(left,animator.GetBoneTransform(HumanBodyBones.LeftMiddleProximal));
            g._right = new Arm(right,animator.GetBoneTransform(HumanBodyBones.RightMiddleProximal));
            g._time = 0;
            g._clock = clock;
            g._kind = kind;
            actor.TryGetComponent<EquipmentPresentation>(out var equipment);
            g._carried = equipment && equipment.Carries(kind);
            g._shieldCarried = equipment && equipment.Carries(CombatProp.Shield);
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
            g._effects = GestureEffects.Create(g._root, kind, casting, fire);
            g.enabled = true;
        }

        private void Update()
        {
            _right?.Restore();
            _left?.Restore();
        }

        private void LateUpdate()
        {
            _time = _clock == null ? _time + Time.deltaTime : (float)_clock();
            if (!_root || _right == null || !_right.Hand || !_left.Hand || _time >= 1.05f) { enabled=false; return; }
            float t = _time/1.05f;
            float weight = Mathf.SmoothStep(0,1,Mathf.Min(t*5,(1-t)*5));
            Vector3 origin = transform.position+Vector3.up*1.35f;
            Vector3 forward = transform.forward;
            if (_target && _target != transform)
                forward = Vector3.ProjectOnPlane(_target.position-transform.position,Vector3.up).normalized;
            if (forward.sqrMagnitude < .01f) forward=transform.forward;
            var right = Vector3.Cross(Vector3.up,forward).normalized;
            var facing = Quaternion.LookRotation(forward);
            float size = _carried ? 1 : weight;
            if (_arrow)
            {
                float draw = Mathf.SmoothStep(0,1,t*1.9f);
                float release = Mathf.SmoothStep(0,1,(t-.58f)*9);
                float recover = Mathf.SmoothStep(0,1,(t-.72f)*4);
                _left.Reach(origin+forward*.53f-right*.06f-Vector3.up*(recover*.17f),weight);
                _right.Reach(origin+forward*(.32f-.39f*draw-.11f*release)+right*(.053f+.15f*release)+Vector3.up*.04f,weight);
                _prop.SetPositionAndRotation(_left.Grip,facing);
                Vector3 nock = Vector3.Lerp(_right.Grip,_prop.position-forward*.24f,
                    Mathf.SmoothStep(0,1,(t-.58f)*18));
                SetString(_upperString, _prop.position+(Vector3.up*.67f-forward*.24f)*size,nock,size);
                SetString(_lowerString, _prop.position-(Vector3.up*.67f+forward*.24f)*size,nock,size);
                if (!_released)
                {
                    _direction = (_prop.position+Vector3.up*.05f-_right.Grip).normalized;
                    _launch = _right.Grip+_direction*.61f;
                    _released = t >= .58f;
                }
                if (_clock != null && _released) _arrow.gameObject.SetActive(false);
                _arrow.SetPositionAndRotation(_launch+_direction*(Mathf.Max(0,t-.58f)*13),
                    Quaternion.FromToRotation(Vector3.up,_direction));
                _arrow.localScale = Vector3.one*weight;
            }
            else if (_casting || _manual)
            {
                float windup = Mathf.Sin(Mathf.PI*Mathf.Clamp01(t/.34f));
                float recover = Mathf.SmoothStep(0,1,(t-.67f)*3.5f);
                float stroke = Mathf.SmoothStep(0,1,(t-.24f)*(_kind==CombatProp.Axe ? 2.55f : 3.1f))
                    - .32f*recover;
                var goal = _casting
                    ? origin+right*.19f+forward*.45f+Vector3.up*(.28f-.33f*stroke)
                    : origin+right*(.41f-.45f*stroke)+forward*(.41f-.24f*windup+.15f*stroke)+Vector3.up*(.38f-.58f*stroke);
                _right.Reach(goal,weight);
                if (_prop) _prop.SetPositionAndRotation(_right.Grip,
                    facing*Quaternion.Euler(_casting ? (_kind==CombatProp.Staff ? 12 : 55)*stroke : 110*stroke-31*windup,0,-14));
            }
            else if (_prop)
            {
                // The existing attack clip supplies the fist path. Sweep the blade through contact.
                float sweep = Mathf.SmoothStep(0,1,(t-.09f)*2.9f) - .48f*Mathf.SmoothStep(0,1,(t-.58f)*3);
                _prop.SetPositionAndRotation(_right.Grip,
                    facing*Quaternion.Euler(20+99*sweep,0,25-54*sweep));
            }
            if (_shield)
            {
                // The attack clip offsets the visual skeleton independently of the network root.
                _left.Reach(_left.Shoulder-right*.12f+forward*.32f-Vector3.up*.22f,weight);
                _shield.SetPositionAndRotation(Vector3.Lerp(_left.Grip,_left.Hand.parent.position,.33f)+forward*.08f,facing*Quaternion.Euler(0,-24,0));
            }
            if (_kind == CombatProp.Axe && _prop) _prop.Rotate(0,-90,0);
            if (_prop) _prop.localScale = Vector3.one*size;
            _effects?.Draw(_time, _prop, _right.Grip, facing);
            if (_shield) _shield.localScale = Vector3.one*(_shieldCarried ? 1 : weight);
        }

        internal static void SetString(Transform segment, Vector3 tip, Vector3 nock, float weight)
        {
            var offset = nock-tip;
            segment.SetPositionAndRotation(tip,Quaternion.FromToRotation(Vector3.up,offset));
            segment.localScale = new Vector3(weight,offset.magnitude,weight);
        }

        private void Clear()
        {
            _right?.Restore();
            _left?.Restore();
            if (_root)
            {
                _root.gameObject.SetActive(false);
                Destroy(_root.gameObject);
            }
            _effects = null;
            _clock = null;
            _root = _prop = _shield = _arrow = null;
        }

        private void OnDisable() => Clear();
    }
}
