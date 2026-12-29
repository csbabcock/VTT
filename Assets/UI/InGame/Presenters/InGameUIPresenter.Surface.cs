using System.Collections;
using GameCore.Combat.Definitions;
using GameCore.Combat.Feedback;
using GameCore.Combat.Targeting;
using GameCore.PlayerData;
using UnityEngine;

namespace GameCore.UI.InGame
{
    public partial class InGameUIPresenter
    {
        private CombatProp _surfaceSpell;
        private int _surfaceFeet;
        private string _surfaceName;

        private void ShowCombatPick(CombatProp spell, string title, int feet)
        {
            _surfaceSpell = spell;
            _surfaceFeet = feet;
            _surfaceName = title;
            _view.ShowInteraction($"{title} · {feet} ft · Pick a creature or preview on scenery", _targeting.Cancel);
        }

        // Actor picking gets first refusal. World interactions never enter this path.
        private void TrySurfacePick(Camera camera, Vector2 point)
        {
            var source = GetCombatTargetActor();
            if (!camera || source?.Sheet is not DnD5eCharacterData sheet || !source.Transform) return;
            if (!Physics.Raycast(camera.ScreenPointToRay(point), out var hit, camera.farClipPlane,
                camera.cullingMask & Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return;
            if (hit.transform.IsChildOf(source.Transform)) return;
            if (!SurfaceRoll.InRange(source.Transform.position, hit.point, _surfaceFeet, GetFeetPerWorldUnit()))
            {
                _view.ShowInteraction($"Out of range · Pick within {_surfaceFeet} ft", _targeting.Cancel);
                return;
            }
            var attack = _combatController?.ActiveAttack;
            var spell = _surfaceSpell;
            var result = SurfaceRoll.Resolve(sheet, attack, spell, sides => Random.Range(1, sides + 1));
            if (result == null) return;
            _targeting.Cancel();
            _view.AddLogEntry(_gameLogService.FormatAction(_surfaceName,
                $"Scenery preview · {result} · No HP or resources changed"));
            var weapon = CombatGear.Weapon(attack?.WeaponName);
            bool healing = spell is CombatProp.CureWounds or CombatProp.HealingWord or CombatProp.SpareTheDying;
            var anchor = new GameObject("Surface preview").transform;
            anchor.position = hit.point - Vector3.up * (healing ? .08f : 1.19f);
            Destroy(anchor.gameObject, 4f);
            var focus = CombatGear.Focus(sheet);
            if (attack is RangedAttack ranged)
            {
                double start = Time.timeAsDouble;
                ProjectileFlight.Play(source.Transform, anchor, source.Transform.position, anchor.position,
                    true, 0, () => Time.timeAsDouble - start, ranged == RangedAttack.FireBolt,
                    focus, ranged == RangedAttack.RayOfFrost, ranged == RangedAttack.ChillTouch, result);
                return;
            }
            bool cast = spell != CombatProp.None;
            CombatGesture.Play(source.Transform, cast ? focus : weapon,
                CombatGear.Wears(sheet, CombatProp.Shield), anchor, manual: true, casting: cast);
            StartCoroutine(SurfaceImpact(anchor, hit.point, spell, healing, result));
        }

        private static IEnumerator SurfaceImpact(Transform anchor, Vector3 point, CombatProp spell,
            bool healing, string result)
        {
            yield return new WaitForSeconds(spell == CombatProp.None ? .38f : ProjectileFlight.Release);
            if (!anchor) yield break;
            CombatEffect.Burst(anchor, healing, slash: spell == CombatProp.None,
                magicMissile: spell == CombatProp.Missile, guidingBolt: spell == CombatProp.GuidingBolt,
                inflictWounds: spell == CombatProp.NecroticWounds, cureWounds: spell == CombatProp.CureWounds,
                healingWord: spell == CombatProp.HealingWord, spareTheDying: spell == CombatProp.SpareTheDying);
            CombatTextPopup.ShowPreview(point, result);
        }
    }
}
