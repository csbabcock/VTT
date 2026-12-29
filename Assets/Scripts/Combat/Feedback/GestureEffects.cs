using UnityEngine;

namespace GameCore.Combat.Feedback
{
    // Attached to the gesture lifetime. These cues never imply a confirmed hit.
    internal sealed class GestureEffects
    {
        private readonly Transform[] _lights;
        private readonly CombatProp _kind;
        private readonly bool _casting;
        private readonly Vector3[] _history;
        private readonly float[] _times;
        private int _count;

        public static GestureEffects Create(Transform root, CombatProp kind, bool casting, bool fire)
        {
            if (!casting && kind != CombatProp.Sword && kind != CombatProp.Axe) return null;
            return new GestureEffects(root, kind, casting, fire);
        }

        private GestureEffects(Transform root, CombatProp kind, bool casting, bool fire)
        {
            _kind = kind;
            _casting = casting;
            _lights = new Transform[casting ? 12 : 7];
            for (int i = 0; i < _lights.Length; i++)
                _lights[i] = CombatEffect.Make(fire ? CombatProp.Ember : CombatProp.Spark, root);
            if (!casting)
            {
                _history = new Vector3[32];
                _times = new float[32];
            }
        }

        public void Draw(float time, Transform prop, Vector3 tip, Quaternion facing)
        {
            if (_casting)
            {
                float phase = Mathf.Clamp01(time / ProjectileFlight.Release);
                float intensity = Mathf.SmoothStep(0,1,phase*4) * Mathf.Clamp01((1-phase)*10);
                for (int i = 0; i < _lights.Length; i++)
                {
                    var spin = facing * Quaternion.Euler(0,0,phase*430 + i*30);
                    float radius = Mathf.Lerp(.32f,.035f,phase) * (i%2 == 0 ? 1 : .65f);
                    _lights[i].SetPositionAndRotation(tip + spin*Vector3.up*radius, spin);
                    _lights[i].localScale = new Vector3(.022f,.043f,.022f)*intensity;
                }
                return;
            }

            // Sample the moving edge at fixed time offsets, independent of render rate.
            var edge = prop.TransformPoint(_kind == CombatProp.Axe
                ? CombatPropMesh.AxeEdge : CombatPropMesh.SwordTip);
            int slot = _count++ % _history.Length;
            _times[slot] = time;
            _history[slot] = edge;
            int oldest = Mathf.Max(0, _count-_history.Length);
            int current = _count-1;
            Vector3 previous = edge;
            for (int i = 0; i < _lights.Length; i++)
            {
                float sample = time - (i+1)*.016f;
                while (current > oldest && _times[current % _history.Length] > sample) current--;
                int a = current % _history.Length;
                int b = (current+1) % _history.Length;
                Vector3 point = current == _count-1 ? edge : Vector3.Lerp(_history[a], _history[b],
                    Mathf.InverseLerp(_times[a], _times[b], sample));
                var delta = previous-point;
                float width = .036f*(1-i/(float)_lights.Length);
                // The sword tip can travel nearly half a metre per sample at
                // contact. Keep the fast arc continuous, but omit recovery.
                bool swinging = _kind == CombatProp.Sword
                    ? sample > .24f && time < .55f
                    : sample > .12f && time < .68f;
                bool visible = swinging && delta.sqrMagnitude > .0001f && delta.sqrMagnitude < .36f;
                var light = _lights[i];
                light.localScale = visible ? new Vector3(width,delta.magnitude*.43f,width) : Vector3.zero;
                if (visible) light.SetPositionAndRotation(point+delta*.4f,Quaternion.FromToRotation(Vector3.up,delta));
                previous = point;
            }
        }
    }
}
