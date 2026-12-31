using UnityEngine;
using UnityEngine.Rendering;

namespace GameCore.Combat.Feedback
{
    // A presentation of a completed action. No collision or damage callbacks.
    [DefaultExecutionOrder(160)]
    public sealed class ProjectileFlight : MonoBehaviour
    {
        public const float Release = .58f * 1.05f;
        private Vector3 _origin, _destination;
        private Transform _target, _model;
        private CombatGesture _gesture;
        private Vector3 _ground, _normal;
        private bool _hasGround, _launched;
        private float _duration;
        private bool _hit, _fire, _cold, _chillTouch;
        private Transform[] _trail;
        private int _damage;
        private string _preview;
        private System.Func<double> _elapsed;

        public static float Duration(Vector3 start, Vector3 end) =>
            Mathf.Clamp(Vector3.Distance(start,end)/22f, .18f, 1.4f);

        // Both host and observers use the accepted positions, independent of pose or local floor geometry.
        public static float TravelTime(Vector3 from, Vector3 to) =>
            Duration(from + Vector3.up*1.35f + (to-from).normalized*.55f, to + Vector3.up*1.18f);

        public static Vector3 Position(Vector3 start, Vector3 end, float progress)
        {
            float t = Mathf.Clamp01(progress);
            float lift = Mathf.Min(.85f,Vector3.Distance(start,end)*.035f);
            return Vector3.Lerp(start,end,t) + Vector3.up*(4*lift*t*(1-t));
        }

        public static void Play(Transform shooter, Transform victim, Vector3 from, Vector3 to,
            bool hit, int damage, System.Func<double> elapsed, bool fire = false,
            CombatProp focus = CombatProp.None, bool cold = false, bool chillTouch = false, string preview = null)
        {
            if (!victim || !Application.isPlaying || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            var flight = new GameObject("Projectile flight").AddComponent<ProjectileFlight>();
            var forward = (to-from).normalized;
            flight._origin = from + Vector3.up*1.35f + forward*.55f;
            flight._destination = to + Vector3.up*1.18f;
            if (!hit)
            {
                var landing = to + Vector3.Cross(Vector3.up,forward).normalized*.85f + forward*1.25f;
                flight.FindGround(landing);
                flight._destination = flight._hasGround ? flight._ground : landing;
            }
            flight._target = victim;
            flight._hit = hit;
            flight._fire = fire;
            flight._cold = cold;
            flight._chillTouch = chillTouch;
            flight._damage = damage;
            flight._preview = preview;
            flight._duration = TravelTime(from,to);
            flight._elapsed = elapsed;
            if (shooter && elapsed() < Release)
            {
                // Fire Bolt gets a visible cast flare at the caster as well as its
                // authoritative impact burst. This is presentation-only; damage and
                // release timing remain server-owned.
                if (fire) CombatEffect.Burst(shooter, false, fire: true);
                bool casting = fire || cold || chillTouch;
                CombatGesture.Play(shooter, casting ? focus : CombatProp.Bow, target:victim,
                    casting:casting, clock:elapsed, fire:fire, bowDraw:!casting && focus == CombatProp.Bow);
                shooter.TryGetComponent(out flight._gesture);
            }
        }

        private void FindGround(Vector3 landing)
        {
            // Ignore bodies when finding a floor for a miss or the scorch below a hit.
            float nearest = float.PositiveInfinity;
            foreach (var surface in Physics.RaycastAll(landing + Vector3.up*.75f, Vector3.down, 4,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (surface.distance >= nearest || surface.normal.y < .45f ||
                    surface.collider.GetComponentInParent<Animator>() || surface.collider is CharacterController) continue;
                nearest = surface.distance;
                _ground = surface.point;
                _normal = surface.normal;
                _hasGround = true;
            }
        }

        public static Vector3 AimPoint(bool hit, Vector3 landing, Vector3 currentTarget) =>
            hit ? currentTarget + Vector3.up*1.18f : landing;

        private void LateUpdate()
        {
            float progress = ((float)_elapsed()-Release)/_duration;
            if (progress < 0) return;
            if (!_launched)
            {
                // Keep the server-timed duration, even when rigs differ between observers.
                if (_gesture && _gesture.TryLaunch(_elapsed, out var release)) _origin = release;
                _launched = true;
            }
            if (_target) _destination = AimPoint(_hit, _destination, _target.position);
            if (progress >= 1)
            {
                if (_target)
                {
                    if (_hit) CombatEffect.Burst(_target,false,fire:_fire,chillTouch:_chillTouch,rayOfFrost:_cold);
                    if (_preview != null) CombatTextPopup.ShowPreview(_destination, _preview);
                    else
                    {
                        HitAnimationFeedback.PlayIfHit(_target, _hit, _origin);
                        CombatTextPopup.ShowAbove(_target,_hit,_damage);
                    }
                }
                if (_preview != null) { Destroy(gameObject); return; }
                if (_fire && _hit && _target) FindGround(_target.position);
                if (_fire && _hasGround)
                    ProjectileResidue.Scorch(_ground, _normal, _hit ? .63f : .39f);
                else if (!_fire && !_cold && !_chillTouch && ((_hit && _target) || (!_hit && _hasGround)))
                    ProjectileResidue.Arrow(_destination, _destination - Position(_origin, _destination, .97f),
                        _hit ? _target : null);
                Destroy(gameObject);
                return;
            }
            if (!_model)
            {
                _model = CombatEffect.Make(_fire ? CombatProp.FireBolt : _cold ? CombatProp.RayOfFrost :
                    _chillTouch ? CombatProp.ChillTouch : CombatProp.Arrow,transform);
                if (_fire)
                {
                    _trail = new Transform[12];
                    for (int i=0;i<_trail.Length;i++) _trail[i] = CombatEffect.Make(CombatProp.Ember,transform);
                }
            }
            var p = Position(_origin,_destination,progress);
            var tangent = Position(_origin,_destination,progress+.01f)-p;
            _model.SetPositionAndRotation(p,Quaternion.FromToRotation(Vector3.up,tangent));
            if (!_fire) return;
            _model.Rotate(Vector3.up,progress*920);
            for (int i=0;i<_trail.Length;i++)
            {
                float age = (i+1f)/_trail.Length;
                float t = Mathf.Max(0,progress-age*.13f/_duration);
                float twist = i*2.4f+progress*14;
                var ripple = new Vector3(Mathf.Sin(twist),0,Mathf.Cos(twist))*.13f;
                _trail[i].position = Position(_origin,_destination,t) + ripple + Vector3.up*(age*.18f);
                _trail[i].localScale = Vector3.one*(.078f*(1-age));
            }
        }
    }
}
