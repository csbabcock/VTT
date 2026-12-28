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
        private float _duration;
        private bool _hit, _fire;
        private Transform[] _trail;
        private int _damage;
        private System.Func<double> _elapsed;

        public static float Duration(Vector3 start, Vector3 end) =>
            Mathf.Clamp(Vector3.Distance(start,end)/22f, .18f, 1.4f);

        public static Vector3 Position(Vector3 start, Vector3 end, float progress)
        {
            float t = Mathf.Clamp01(progress);
            float lift = Mathf.Min(.85f,Vector3.Distance(start,end)*.035f);
            return Vector3.Lerp(start,end,t) + Vector3.up*(4*lift*t*(1-t));
        }

        public static void Play(Transform shooter, Transform victim, Vector3 from, Vector3 to,
            bool hit, int damage, System.Func<double> elapsed, bool fire = false, CombatProp focus = CombatProp.None)
        {
            if (!victim || !Application.isPlaying || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            var flight = new GameObject("Projectile flight").AddComponent<ProjectileFlight>();
            var forward = (to-from).normalized;
            flight._origin = from + Vector3.up*1.35f + forward*.55f;
            flight._destination = to + Vector3.up*1.18f;
            if (!hit) flight._destination += Vector3.Cross(Vector3.up,forward).normalized*.85f + forward*.75f;
            flight._target = victim;
            flight._hit = hit;
            flight._fire = fire;
            flight._damage = damage;
            flight._duration = Duration(flight._origin,flight._destination);
            flight._elapsed = elapsed;
            if (elapsed() < Release)
                CombatGesture.Play(shooter,fire ? focus : CombatProp.Bow,target:victim,casting:fire,clock:elapsed,fire:fire);
        }

        private void LateUpdate()
        {
            float progress = ((float)_elapsed()-Release)/_duration;
            if (progress < 0) return;
            if (progress >= 1)
            {
                if (_target)
                {
                    if (_hit) CombatEffect.Burst(_target,false,fire:_fire);
                    HitAnimationFeedback.PlayIfHit(_target,_hit);
                    CombatTextPopup.ShowAbove(_target,_hit,_damage);
                }
                Destroy(gameObject);
                return;
            }
            if (!_model)
            {
                _model = CombatEffect.Make(_fire ? CombatProp.Bolt : CombatProp.Arrow,transform);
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
