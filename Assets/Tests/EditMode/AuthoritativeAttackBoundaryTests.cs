using System;
using System.Linq;
using System.Reflection;
using GameCore.Actors;
using GameCore.Combat;
using GameCore.Combat.Definitions;
using GameCore.Combat.Models;
using GameCore.Combat.Targeting;
using GameCore.Networking;
using GameCore.PlayerData;
using GameCore.UI.InGame;
using NUnit.Framework;
using UnityEngine;

namespace GameCore.Tests.EditMode
{
    public class AuthoritativeAttackBoundaryTests
    {
        [TestCase(1.5f, 0f, true)]
        [TestCase(3f, 0f, false)]
        [TestCase(0f, 3f, false)]
        [TestCase(0f, -3f, false)]
        public void HostReachQuery_RejectsDistantTargetsIncludingVerticalDistance(float x, float y, bool expected)
        {
            var attacker = new GameObject("Attacker");
            var target = new GameObject("Target");
            try
            {
                target.transform.position = new Vector3(x, y, 0);
                Assert.AreEqual(expected, MeleeRangeQuery.IsWithinMeleeReach(attacker.transform,
                    target.transform, null, 1.524f));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(attacker);
                UnityEngine.Object.DestroyImmediate(target);
            }
        }

        [Test]
        public void AttackRpcContract_AcceptsOnlyIntent_RequiresOwner()
        {
            var method = typeof(NetworkCharacterIdentity).GetMethod("RequestAttackServerRpc",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(method);
            CollectionAssert.AreEqual(new[] { "requestId", "targetId", "attackId", "rpcParams" },
                method.GetParameters().Select(p => p.Name).ToArray());
            AssertRpcPermission(method, "Owner");
            Assert.IsNull(typeof(NetworkCharacterIdentity).GetMethod("ApplyCombatDamageServerRpc",
                BindingFlags.Instance | BindingFlags.NonPublic), "Client-provided damage must have no RPC endpoint");
        }

        [Test]
        public void AttackResultRpcContract_OnlyServerCanPublishOutcomes()
        {
            var method = typeof(NetworkCharacterIdentity).GetMethod("AttackResultOwnerRpc",
                BindingFlags.Instance | BindingFlags.NonPublic);
            AssertRpcPermission(method, "Server");
        }

        [Test]
        public void SwingCue_OnlyServerCanPublish()
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            AssertRpcPermission(typeof(OwnerNetworkAnimator).GetMethod("PresentSwingRpc", flags), "Server");
            Assert.IsNull(typeof(OwnerNetworkAnimator).GetMethod("PresentOutcomeRpc", flags));
            Assert.IsNull(typeof(OwnerNetworkAnimator).GetMethod("RequestHitReactionRpc", flags));
        }

        [Test]
        public void NonMeleeDamageFlash_OnlyServerCanPublish()
        {
            AssertRpcPermission(typeof(NetworkCharacterIdentity).GetMethod("PresentDamageFlashRpc",
                BindingFlags.Instance | BindingFlags.NonPublic), "Server");
        }

        [Test]
        public void HealingCue_OnlyServerCanPublish()
        {
            AssertRpcPermission(typeof(NetworkCharacterIdentity).GetMethod("PresentHealingRpc",
                BindingFlags.Instance | BindingFlags.NonPublic), "Server");
        }

        private static void AssertRpcPermission(MethodInfo method, string expected)
        {
            Assert.IsNotNull(method);
            var attribute = method.GetCustomAttributes(false).Single(a => a.GetType().Name == "RpcAttribute");
            Assert.AreEqual(expected, attribute.GetType().GetField("InvokePermission").GetValue(attribute).ToString());
        }

        [Test]
        public void ClientTargetClick_SubmitsIntentWithoutLocalRollDamageOrOptimisticResult()
        {
            var attackerObject = new GameObject("Attacker");
            var targetObject = new GameObject("Target");
            try
            {
                var attacker = attackerObject.AddComponent<PlayerActor>();
                var client = attackerObject.AddComponent<PendingAttackClient>();
                var target = targetObject.AddComponent<PlayerActor>();
                var sheet = new DnD5eCharacterData { maxHitPoints = 20, currentHitPoints = 20 };
                target.SetDataService(new InMemoryPlayerDataService(sheet));
                var controller = new InGameCombatController(null, null, () => attacker,
                    () => new EncounterContext(true, true), () => null, () => 1.524f,
                    randomSource: new NeverRoll());
                controller.BeginUnarmedStrikeTargeting();
                controller.CompleteAttackAgainstTarget(target);

                Assert.AreEqual(UnarmedStrikeAttackDefinition.AttackIdValue, client.AttackId);
                Assert.AreSame(target, client.Target);
                Assert.IsNotNull(client.Completed, "UI must wait for authoritative completion");
                Assert.AreEqual(20, sheet.currentHitPoints);
                Assert.IsFalse(controller.IsTargeting);
                Assert.IsFalse(controller.CanBeginEncounterAttack(), "Pending request blocks a second UI submission");
                var bypass = controller.ExecuteAgainstActor(UnarmedStrikeAttackDefinition.Instance, attacker, target);
                Assert.IsFalse(bypass.Succeeded, "Synchronous API must not bypass network authority");
                Assert.AreEqual(20, sheet.currentHitPoints);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(attackerObject);
                UnityEngine.Object.DestroyImmediate(targetObject);
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ResultEnvelope_PreservesAuthoritativeOutcome(bool hit)
        {
            var outcome = hit ? AttackOutcome.Hit(5, true, 20, 23, 18) : AttackOutcome.Miss(1, 4, 18);
            var result = CombatActionResultNetwork.FromCore(
                CombatActionResult.Completed(outcome, "Attacker", "Target", "Unarmed Strike")).ToCore();
            Assert.IsTrue(result.Succeeded);
            Assert.AreEqual(outcome.DamageAmount, result.AttackOutcome.DamageAmount);
            Assert.AreEqual(outcome.IsCritical, result.AttackOutcome.IsCritical);
            Assert.AreEqual(outcome.AttackRollNatural, result.AttackOutcome.AttackRollNatural);
            Assert.AreEqual(outcome.AttackRollTotal, result.AttackOutcome.AttackRollTotal);
            Assert.AreEqual(outcome.TargetArmorClass, result.AttackOutcome.TargetArmorClass);
            Assert.AreEqual(hit, result.AttackOutcome.DidHit);
            Assert.AreEqual("Attacker", result.AttackerName);
            Assert.AreEqual("Target", result.TargetName);
        }

        [Test]
        public void ResultEnvelope_PreservesRejection()
        {
            var result = CombatActionResultNetwork.FromCore(CombatActionResult.Failed(
                CombatFailureReason.DuplicateRequest, "Attacker", "Target", "Unarmed Strike")).ToCore();
            Assert.IsFalse(result.Succeeded);
            Assert.AreEqual(CombatFailureReason.DuplicateRequest, result.FailureReason);
            Assert.AreEqual(0, result.AttackOutcome.DamageAmount);
        }

        private sealed class NeverRoll : IRandomSource
        {
            public int RollDie(int sides) => throw new AssertionException("Network client must not roll attacks");
        }
    }

    public sealed class PendingAttackClient : MonoBehaviour, ICombatAttackClient
    {
        public string AttackId;
        public IActor Target;
        public Action<CombatActionResult> Completed;
        public bool IsNetworkCombatActive => true;
        public bool IsAttackPending => Completed != null;
        public bool IsActionAvailable => true;
        public void RequestAttack(string attackId, IActor target, Action<CombatActionResult> completed)
        {
            AttackId = attackId;
            Target = target;
            Completed = completed;
        }
    }
}
