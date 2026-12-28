using UnityEngine;
using UnityEngine.Rendering;

namespace GameCore.Combat.Feedback
{
    // Short-lived local visuals. No colliders or children on the network actor.
    public sealed class ProjectileResidue : MonoBehaviour
    {
        private static Material _ash;
        private static Mesh _quad;
        private static readonly int Heat = Shader.PropertyToID("_Heat");
        private static readonly int Opacity = Shader.PropertyToID("_Opacity");
        private MeshRenderer _mark;
        private MaterialPropertyBlock _properties;
        private Transform _body;
        private Vector3 _offset;
        private Quaternion _rotation;
        private float _age;
        private bool _attached;

        public static float Fade(float age) => 1 - Mathf.SmoothStep(0, 1, (age - 2) / 6);

        internal static void Scorch(Vector3 point, Vector3 normal, float radius)
        {
            if (!_ash) _ash = new Material(Resources.Load<Shader>("ScorchedGround"));
            if (!_quad)
            {
                _quad = new Mesh { name = "Scorch surface" };
                _quad.vertices = new[] { new Vector3(-1,0,-1), new Vector3(-1,0,1),
                    new Vector3(1,0,1), new Vector3(1,0,-1) };
                _quad.triangles = new[] { 0,1,2, 0,2,3 };
            }
            var go = new GameObject("Scorch", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetPositionAndRotation(point + normal*.009f, Quaternion.FromToRotation(Vector3.up, normal));
            go.transform.localScale = Vector3.one * radius;
            go.GetComponent<MeshFilter>().sharedMesh = _quad;
            var effect = go.AddComponent<ProjectileResidue>();
            effect._mark = go.GetComponent<MeshRenderer>();
            effect._mark.sharedMaterial = _ash;
            effect._mark.shadowCastingMode = ShadowCastingMode.Off;
            effect._properties = new MaterialPropertyBlock();
            effect.DrawMark();
        }

        internal static void Arrow(Vector3 point, Vector3 tangent, Transform body)
        {
            var root = new GameObject("Landed arrow").transform;
            var arrow = CombatEffect.Make(CombatProp.Arrow, root);
            arrow.localPosition = Vector3.down * .14f;
            root.SetPositionAndRotation(point, Quaternion.FromToRotation(Vector3.up, tangent.normalized));
            var effect = root.gameObject.AddComponent<ProjectileResidue>();
            if (!body) return;
            effect._attached = true;
            effect._body = body;
            effect._offset = body.InverseTransformPoint(point);
            effect._rotation = Quaternion.Inverse(body.rotation) * root.rotation;
        }

        private void DrawMark()
        {
            _properties.SetFloat(Heat, Mathf.Exp(-_age*1.65f));
            _properties.SetFloat(Opacity, Fade(_age));
            _mark.SetPropertyBlock(_properties);
        }

        private void LateUpdate()
        {
            _age += Time.deltaTime;
            if (_age >= 8 || (_attached && !_body)) { Destroy(gameObject); return; }
            if (_mark) DrawMark();
            else
            {
                if (_body) transform.SetPositionAndRotation(_body.TransformPoint(_offset), _body.rotation * _rotation);
                transform.localScale = Vector3.one * (1 - Mathf.SmoothStep(0,1,_age-7));
            }
        }
    }
}
