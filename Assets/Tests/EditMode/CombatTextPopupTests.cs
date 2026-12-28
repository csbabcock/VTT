using GameCore.Combat.Feedback;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace GameCore.Tests.EditMode
{
    public sealed class CombatTextPopupTests
    {
        [Test]
        public void Healing_ShowsOnlyPositiveRecoveryAboveRecipient()
        {
            var target = new GameObject("Recipient");
            target.transform.position = Vector3.right * 5f;
            CombatTextPopup popup = null;
            try
            {
                Assert.IsNull(CombatTextPopup.ShowHealingAbove(null, 3));
                Assert.IsNull(CombatTextPopup.ShowHealingAbove(target.transform, 0));
                popup = CombatTextPopup.ShowHealingAbove(target.transform, 3);
                Assert.AreEqual("+3 HP", popup.GetComponent<TextMeshPro>().text);
                Assert.AreEqual(CombatTextPopup.GetPositionAbove(target.transform), popup.transform.position);
            }
            finally
            {
                if (popup != null) Object.DestroyImmediate(popup.gameObject);
                Object.DestroyImmediate(target);
            }
        }

        private static void TickAttack(AttackMotionPresentation motion, float deltaTime)
        {
            typeof(AttackMotionPresentation).GetMethod("Tick",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Invoke(motion, new object[] { deltaTime });
        }

        [TestCase(false, 0, false)]
        [TestCase(true, 0, false)]
        [TestCase(true, 7, false)] // All damage absorbed by temporary HP.
        [TestCase(true, 7, true)]
        [TestCase(true, 23, true)]
        public void Impact_ShowsOneOutcomePopup_AndFlashesOnlyForHpLoss(bool didHit, int damageAmount, bool lostHitPoints)
        {
            var attacker = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerArmature.prefab"));
            var target = new GameObject("Target");
            target.transform.position = Vector3.forward * 2f;
            var reaction = target.AddComponent<RecordingHitAnimationPlayer>();
            try
            {
                var animator = attacker.GetComponent<Animator>();
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                animator.Rebind();
                var motion = attacker.GetComponent<AttackMotionPresentation>();
                attacker.GetComponent<IAttackAnimationPlayer>().PlayAttack(target.transform, didHit, damageAmount, lostHitPoints);
                Assert.IsEmpty(Object.FindObjectsByType<CombatTextPopup>());
                Assert.IsNull(target.GetComponent<EntityCombatOverlay>());
                TickAttack(motion, 1f);
                animator.ResetTrigger("Attack");
                animator.Play("Attack", 0, 0.349f);
                animator.Update(0f);
                TickAttack(motion, 0.01f);
                Assert.IsEmpty(Object.FindObjectsByType<CombatTextPopup>());
                Assert.AreEqual(0, reaction.PlayCount);
                Assert.IsNull(target.GetComponent<EntityCombatOverlay>(), "No flash during anticipation");

                animator.Play("Attack", 0, 0.35f);
                animator.Update(0f);
                TickAttack(motion, 0.01f);
                Assert.AreEqual(lostHitPoints, target.GetComponent<EntityCombatOverlay>() != null, "Flash on contact");
                TickAttack(motion, 0.01f);
                var popups = Object.FindObjectsByType<CombatTextPopup>();
                Assert.AreEqual(1, popups.Length);
                Assert.AreEqual(didHit ? 1 : 0, reaction.PlayCount);
                {
                    Assert.AreEqual(didHit ? $"{damageAmount}" : "Miss", popups[0].GetComponent<TextMeshPro>().text);
                    Assert.Greater(popups[0].transform.position.y, target.transform.position.y);
                    Assert.AreEqual(target.transform.position.x, popups[0].transform.position.x);
                    Assert.AreEqual(target.transform.position.z, popups[0].transform.position.z);
                }
            }
            finally
            {
                Object.DestroyImmediate(attacker);
                Object.DestroyImmediate(target);
                foreach (var popup in Object.FindObjectsByType<CombatTextPopup>())
                    Object.DestroyImmediate(popup.gameObject);
            }
        }

        [Test]
        public void Popup_RisesFacesCameraFadesAndExpires()
        {
            var cameraObject = new GameObject("Popup Camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.transform.rotation = Quaternion.Euler(15f, 70f, 0f);
            Vector3 origin = new Vector3(3f, 2f, 5f);
            var popup = CombatTextPopup.ShowAt(origin);
            try
            {
                var advance = typeof(CombatTextPopup).GetMethod("Advance",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                Assert.IsFalse((bool)advance.Invoke(popup, new object[] { 0.6f, camera }));
                Assert.Greater(popup.transform.position.y, origin.y);
                Assert.AreEqual(origin.x, popup.transform.position.x);
                Assert.Less(Quaternion.Angle(camera.transform.rotation, popup.transform.rotation), 0.01f);
                Assert.That(popup.GetComponent<TextMeshPro>().alpha, Is.InRange(0.01f, 0.99f));
                Assert.IsTrue((bool)advance.Invoke(popup, new object[] { 0.6f, camera }));
                Assert.AreEqual(0f, popup.GetComponent<TextMeshPro>().alpha);
                Assert.AreEqual(2, popup.gameObject.layer);
            }
            finally
            {
                Object.DestroyImmediate(popup.gameObject);
                Object.DestroyImmediate(cameraObject);
            }
        }
    }
}
