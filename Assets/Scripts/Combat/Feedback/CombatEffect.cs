using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameCore.Combat.Feedback
{
    // Detached visuals never contribute to actor picking, collider bounds or network state.
    public sealed class CombatEffect : MonoBehaviour
    {
        private static readonly Dictionary<CombatProp, Mesh> Shapes = new();
        private static Material _surface;
        private Transform _recipient;
        private Transform _wave;
        private Transform[] _sparks;
        private bool _heal;
        private bool _magicMissile;
        private bool _guidingBolt;
        private bool _inflictWounds;
        private bool _chillTouch;
        private bool _rayOfFrost;
        private float _age;

        internal static Transform Make(CombatProp shape, Transform parent)
        {
            if (!Shapes.TryGetValue(shape, out var mesh) || !mesh)
                Shapes[shape] = mesh = CombatPropMesh.Build(shape);
            if (!_surface) _surface = new Material(Resources.Load<Shader>("CombatFacet"));
            var go = new GameObject(shape.ToString(), typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = _surface;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return go.transform;
        }

        public static void Burst(Transform target, bool healing, bool slash = false, bool fire = false,
            bool magicMissile = false, bool guidingBolt = false, bool inflictWounds = false,
            bool chillTouch = false, bool rayOfFrost = false, bool cureWounds = false,
            bool healingWord = false, bool spareTheDying = false, bool potionOfHealing = false)
        {
            if (!target || !Application.isPlaying || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            var fx = new GameObject(healing ? "Restoration" : "Contact").AddComponent<CombatEffect>();
            fx._recipient = target;
            fx._heal = healing;
            fx._magicMissile = magicMissile;
            fx._guidingBolt = guidingBolt;
            fx._inflictWounds = inflictWounds;
            fx._chillTouch = chillTouch;
            fx._rayOfFrost = rayOfFrost;
            if (healing || slash)
                fx._wave = Make(healing ? cureWounds ? CombatProp.CureWounds :
                    healingWord ? CombatProp.HealingWord : spareTheDying ? CombatProp.SpareTheDying :
                    potionOfHealing ? CombatProp.PotionOfHealing : CombatProp.Ring : CombatProp.Slash, fx.transform);
            fx._sparks = new Transform[healing ? 18 : magicMissile ? 3 : guidingBolt ? 1 : inflictWounds ? 3 : chillTouch ? 4 : rayOfFrost ? 2 : fire ? 24 : 9];
            for (int i=0;i<fx._sparks.Length;i++)
                fx._sparks[i] = Make(magicMissile ? CombatProp.Missile : guidingBolt ? CombatProp.GuidingBolt :
                    inflictWounds ? CombatProp.NecroticWounds : chillTouch ? CombatProp.ChillTouch :
                    rayOfFrost ? CombatProp.RayOfFrost :
                    fire && i%3 != 0 ? CombatProp.Ember : CombatProp.Spark,fx.transform);
            fx.Draw(0);
        }

        private void LateUpdate()
        {
            _age += Time.deltaTime;
            float t = _age / (_heal ? 1.25f : .29f);
            if (!_recipient || t >= 1) { Destroy(gameObject); return; }
            Draw(t);
        }

        private void Draw(float t)
        {
            transform.position = _recipient.position + Vector3.up * (_heal ? .08f : 1.19f);
            if (_wave)
            {
                _wave.localPosition = Vector3.up * (_heal ? 1.48f*t*t : 0);
                _wave.localRotation = _heal ? Quaternion.identity : Quaternion.Euler(28,165+110*t,32);
                _wave.localScale = Vector3.one * (_heal ? .51f*Mathf.Sin(Mathf.PI*Mathf.Pow(t,.54f)) : .64f*(1-t*t));
            }
            for(int i=0;i<_sparks.Length;i++)
            {
                var spark = _sparks[i];
                float u = _heal ? (t+i*.37f)%1 : t;
                var dir = Quaternion.Euler(0,i*137.5f+(_heal ? 124*t : 0),0)*Vector3.forward;
                if (_heal)
                {
                    spark.localPosition = dir*(.42f-.16f*u)+Vector3.up*(1.89f*u);
                    spark.localScale = Vector3.one*(.048f*Mathf.Sin(Mathf.PI*u)*Mathf.Sin(Mathf.PI*t));
                }
                else
                {
                    dir += Vector3.up * (_magicMissile ? Mathf.Sin(i * 2.1f) * .25f :
                        _guidingBolt ? 0 : _inflictWounds ? Mathf.Cos(i * 2.3f) * .18f :
                        _chillTouch ? Mathf.Sin(i * 1.7f) * .28f : _rayOfFrost ? Mathf.Cos(i * 2.4f) * .12f :
                        Mathf.Sin(i*4.1f));
                    spark.up = dir;
                    spark.localPosition = dir * (_magicMissile ? .34f + .22f * t :
                        _guidingBolt ? .38f + .12f * t : _inflictWounds ? .34f + .08f * t :
                        _chillTouch ? .3f + .16f * t : _rayOfFrost ? .36f + .1f * t : .18f + .46f * t)
                        - Vector3.up * (_magicMissile ? .05f * t * t :
                            _guidingBolt ? 0 : _inflictWounds ? .05f * t * t : _chillTouch ? 0 :
                            _rayOfFrost ? 0 : .22f * t * t);
                    spark.localScale = Vector3.one * (_magicMissile ? .12f * (1 - t) :
                        _guidingBolt ? .22f * (1 - t) : _inflictWounds ? .28f * (1 - t) :
                        _chillTouch ? .16f * (1 - t) : _rayOfFrost ? .14f * (1 - t) : .085f * (1-t));
                }
            }
        }
    }
}
