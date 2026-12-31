using GameCore.Combat.Feedback;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GameCore.Tests.EditMode
{
    public class AttackMotionTests
    {
        [TestCase("Cast Both")]
        [TestCase("Cast Right")]
        public void LateRelease_DoesNotReplayAfterRecoveryOrReplaceAHit(string cast)
        {
            var actor = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerArmature.prefab"));
            try
            {
                var animator = actor.GetComponent<Animator>();
                animator.Rebind();
                animator.SetBool("Grounded", true);
                var gesture = actor.AddComponent<CombatGesture>();
                const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic;
                typeof(CombatGesture).GetField("_animator", flags).SetValue(gesture, animator);
                var keep = typeof(CombatGesture).GetMethod("KeepCastRecovery", flags);
                void Receive(string state, float phase)
                {
                    animator.Play("Base Layer." + state, 0, phase);
                    animator.Update(0);
                    keep.Invoke(gesture, null);
                }
                Receive(cast + " Exit", .32f);
                Receive(cast + " Release", .45f);
                Assert.True(animator.GetCurrentAnimatorStateInfo(0).IsName(cast + " Exit"));
                Assert.That(animator.GetCurrentAnimatorStateInfo(0).normalizedTime, Is.EqualTo(.32f).Within(.01f));
                Receive("Hit", .1f);
                Assert.True(animator.GetCurrentAnimatorStateInfo(0).IsName("Hit"));
                typeof(CombatGesture).GetMethod("Clear", flags).Invoke(gesture, null);
                Receive(cast + " Release", .1f);
                Assert.True(animator.GetCurrentAnimatorStateInfo(0).IsName(cast + " Release"));
            }
            finally { Object.DestroyImmediate(actor); }
        }

        [TestCase(CombatProp.None, false, "Unarmed", 0f, "Both")]
        [TestCase(CombatProp.None, false, "Unarmed", .605f, "Both")]
        [TestCase(CombatProp.None, true, "MeleeShield", 0f, "Right")]
        [TestCase(CombatProp.Wand, false, null, .32f, "Right")]
        [TestCase(CombatProp.Staff, true, null, .605f, "Right")]
        public void Cast_ReleasesOnceThenExits(CombatProp focus, bool shield, string resource,
            float elapsed, string style)
        {
            var actor = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerArmature.prefab"));
            try
            {
                var animator = actor.GetComponent<Animator>();
                if (resource != null) animator.runtimeAnimatorController = Resources.Load<AnimatorOverrideController>(resource);
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                animator.Rebind();
                animator.SetBool("Grounded", true);
                animator.SetFloat("MotionSpeed", 1);
                animator.Update(.5f);
                CombatGesture.StartCast(animator, focus, shield, elapsed);
                const float dt = 1f / 120;
                int releases = 0;
                bool inRelease = false, recovered = false;
                for (; elapsed < 1.4f; elapsed += dt)
                {
                    animator.Update(dt);
                    var state = animator.GetCurrentAnimatorStateInfo(0);
                    bool shooting = state.IsName("Cast " + style + " Release");
                    recovered |= state.IsName("Cast " + style + " Exit");
                    if (shooting) Assert.Less(state.normalizedTime, 1f);
                    if (shooting && !inRelease)
                    {
                        releases++;
                        Assert.That(elapsed, Is.EqualTo(ProjectileFlight.Release).Within(.04f));
                        var left = animator.GetBoneTransform(HumanBodyBones.LeftHand);
                        var right = animator.GetBoneTransform(HumanBodyBones.RightHand);
                        Assert.Greater(right.position.y, 1.3f);
                        if (style == "Right") Assert.Greater(right.position.z - left.position.z, .7f);
                        else Assert.Greater(left.position.y, 1.3f);
                    }
                    inRelease = shooting;
                }
                Assert.AreEqual(1, releases);
                Assert.True(recovered);
                Assert.True(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle Walk Run Blend"));
            }
            finally { Object.DestroyImmediate(actor); }
        }

        [TestCase(0f)]
        [TestCase(.32f)]
        [TestCase(.605f)]
        public void BowDraw_ReleasesOnProjectileClockAndRecovers(float elapsed)
        {
            var actor = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerArmature.prefab"));
            try
            {
                var animator = actor.GetComponent<Animator>();
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                animator.Rebind();
                animator.SetBool("Grounded", true);
                animator.SetFloat("MotionSpeed", 1);
                animator.Update(.5f);
                CombatGesture.StartBowDraw(animator, elapsed);
                const float dt = 1f / 120;
                float release = -1;
                for (; elapsed < 1.3f; elapsed += dt)
                {
                    animator.Update(dt);
                    if (release < 0 && animator.GetCurrentAnimatorStateInfo(0).IsName("Bow Shoot"))
                    {
                        release = elapsed;
                        var left = animator.GetBoneTransform(HumanBodyBones.LeftHand);
                        var right = animator.GetBoneTransform(HumanBodyBones.RightHand);
                        Assert.That(left.position.z - right.position.z, Is.InRange(.64f, .87f));
                        Assert.That(left.position.y, Is.EqualTo(right.position.y).Within(.09f));
                    }
                }
                Assert.That(release, Is.EqualTo(ProjectileFlight.Release).Within(.04f));
                Assert.True(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle Walk Run Blend"));
            }
            finally { Object.DestroyImmediate(actor); }
        }

        [TestCase(CombatProp.Sword, "MeleeShield")]
        [TestCase(CombatProp.Axe, "Melee")]
        [TestCase(CombatProp.Hammer, "MeleeShield")]
        [TestCase(CombatProp.Trident, "Trident")]
        [TestCase(CombatProp.Trident, "TridentShield")]
        public void EquippedStrike_ReachesTargetOnceAndReturns(CombatProp kind, string resource)
        {
            var actor = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerArmature.prefab"));
            var weapon = new GameObject(kind.ToString());
            try
            {
                var animator = actor.GetComponent<Animator>();
                var set = Resources.Load<AnimatorOverrideController>(resource);
                Assert.AreSame(animator.runtimeAnimatorController, set.runtimeAnimatorController);
                Assert.AreEqual(kind == CombatProp.Trident ? "Armature|Punch_Cross" : "Armature|Sword_Attack_Standing",
                    set["Strike"].name);
                if (resource.EndsWith("Shield"))
                {
                    Assert.AreEqual("Armature|Shield_OneShot", set["Sword And Shield Block"].name);
                    Assert.AreEqual("Armature|Idle_Shield_Loop", set["Ready"].name);
                    Assert.AreEqual("Sword And Shield Walk", set["Walk_N"].name);
                    Assert.AreEqual("Sword And Shield Run", set["Run_N"].name);
                }
                else
                {
                    Assert.AreEqual("Walk_N", set["Walk_N"].name);
                    Assert.AreEqual("Run_N", set["Run_N"].name);
                }
                animator.runtimeAnimatorController = set;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                animator.Rebind();
                animator.SetBool("Grounded", true);
                animator.SetFloat("MotionSpeed", 1);
                animator.SetFloat("EncounterIdle", 1);
                animator.Update(.5f);
                var arm = System.Activator.CreateInstance(typeof(CombatGesture).GetNestedType("Arm",
                    System.Reflection.BindingFlags.NonPublic), animator, true);
                var motion = actor.GetComponent<AttackMotionPresentation>();
                InvokeLifecycle(motion, "Awake");
                var origin = actor.transform.position;
                var phase = AttackMotion.MeleeImpactPhase(kind);
                var contact = AttackMotion.MeleeContactDistance(.25f, kind);
                int count = 0;
                Vector3 edge = default;
                Assert.True(motion.Begin(origin + Vector3.forward * contact, contact,
                    () => animator.SetTrigger("Attack"), () =>
                    {
                        count++;
                        arm.GetType().GetMethod("AttachMelee").Invoke(arm,
                            new object[] { weapon.transform, actor.transform.rotation, kind, phase });
                        var point = kind switch
                        {
                            CombatProp.Axe => new Vector3(.24f, .57f, 0),
                            CombatProp.Hammer => new Vector3(.16f, .7f, 0),
                            CombatProp.Trident => Vector3.up * 1.36f,
                            _ => Vector3.up * .9f
                        };
                        edge = actor.transform.InverseTransformPoint(weapon.transform.TransformPoint(point));
                    }, impactPhase: phase));
                for (int i = 0; i < 155; i++)
                {
                    animator.Update(1f / 60);
                    Tick(motion, 1f / 60);
                }
                Assert.AreEqual(1, count);
                Assert.That(edge.z, Is.EqualTo(contact).Within(.26f), edge.ToString());
                Assert.That(Mathf.Abs(edge.x), Is.LessThan(.45f), edge.ToString());
                Assert.False(motion.IsPlaying);
                Assert.AreEqual(origin, actor.transform.position);
                Assert.True(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle Walk Run Blend"));
            }
            finally
            {
                Object.DestroyImmediate(weapon);
                Object.DestroyImmediate(actor);
            }
        }

        [TestCase(2)]
        [TestCase(6)]
        public void RapidCutsAtTenFps_PresentEachConfirmedImpactOnce(int framesBeforeRepeat)
        {
            var actor = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerArmature.prefab"));
            try
            {
                var animator = actor.GetComponent<Animator>();
                animator.runtimeAnimatorController = Resources.Load<AnimatorOverrideController>("MeleeShield");
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                animator.Rebind();
                animator.SetBool("Grounded", true);
                animator.SetFloat("MotionSpeed", 1);
                animator.Update(.5f);
                var motion = actor.GetComponent<AttackMotionPresentation>();
                InvokeLifecycle(motion, "Awake");
                var rest = actor.transform.Find("Skeleton").localPosition;
                int[] impacts = new int[2];
                for (int swing = 0; swing < 2; swing++)
                {
                    int index = swing;
                    Assert.True(motion.Begin(actor.transform.position + Vector3.forward, 1f,
                        () => animator.SetTrigger("Attack"), () => impacts[index]++,
                        impactPhase: AttackMotion.MeleeImpactPhase(CombatProp.Sword)));
                    bool sawCut = false;
                    for (int frame = 0; frame < (index == 0 ? framesBeforeRepeat : 40); frame++)
                    {
                        animator.Update(.1f);
                        Tick(motion, .1f);
                        sawCut |= animator.GetCurrentAnimatorStateInfo(0).IsName("Attack")
                            || animator.GetNextAnimatorStateInfo(0).IsName("Attack");
                    }
                    Assert.True(sawCut);
                }
                CollectionAssert.AreEqual(new[] { 1, 1 }, impacts);
                Assert.False(motion.IsPlaying);
                Assert.AreEqual(rest, actor.transform.Find("Skeleton").localPosition);
                Assert.True(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle Walk Run Blend"));
            }
            finally { Object.DestroyImmediate(actor); }
        }

        [TestCase(false, "Unarmed", "Punch_Cross")]
        [TestCase(true, "UnarmedKick", "Kick")]
        public void UnarmedSet_HoldsGuardContactsOnceAndPreservesBase(bool kick, string resource, string strike)
        {
            var actor = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerArmature.prefab"));
            try
            {
                var animator = actor.GetComponent<Animator>();
                var set = Resources.Load<AnimatorOverrideController>(resource);
                Assert.AreSame(animator.runtimeAnimatorController, set.runtimeAnimatorController);
                Assert.AreEqual("Armature|" + strike, set["Strike"].name);
                Assert.AreEqual("Armature|PunchKick_Enter", set["Ready"].name);
                Assert.AreEqual("Armature|Hit_Chest", set["Recoil"].name);
                Assert.AreEqual("Armature|Death01", set["Sword And Shield Death"].name);
                foreach (var clip in set.runtimeAnimatorController.animationClips)
                    if (AssetDatabase.GetAssetPath(clip).StartsWith("Assets/Animations/Base/"))
                        CollectionAssert.Contains(set.animationClips, clip);

                animator.runtimeAnimatorController = set;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                animator.Rebind();
                animator.SetBool("Grounded", true);
                animator.SetFloat("MotionSpeed", 1f);
                animator.SetFloat("EncounterIdle", 1f);
                Vector3 Point(HumanBodyBones bone) =>
                    actor.transform.InverseTransformPoint(animator.GetBoneTransform(bone).position);
                for (int i = 0; i < 150; i++)
                {
                    animator.Update(1f / 60);
                    if (i > 45) Assert.Greater(Point(HumanBodyBones.LeftHand).y, 1.25f);
                }

                var motion = actor.GetComponent<AttackMotionPresentation>();
                InvokeLifecycle(motion, "Awake");
                var origin = actor.transform.position;
                var contact = AttackMotion.UnarmedContactDistance(.25f, kick);
                int impacts = 0;
                float reach = 0;
                Assert.True(motion.Begin(origin + Vector3.forward * contact, contact,
                    () => animator.SetTrigger("Attack"), () =>
                    {
                        impacts++;
                        reach = Point(kick ? HumanBodyBones.RightToes : HumanBodyBones.RightMiddleProximal).z;
                    }));
                for (int i = 0; i < 160; i++)
                {
                    animator.Update(1f / 60);
                    Tick(motion, 1f / 60);
                }
                Assert.AreEqual(1, impacts);
                Assert.That(contact - reach, Is.InRange(.04f, .24f));
                Assert.False(motion.IsPlaying);
                Assert.AreEqual(origin, actor.transform.position);
                Assert.Greater(Point(HumanBodyBones.LeftHand).y, 1.25f);
            }
            finally { Object.DestroyImmediate(actor); }
        }

        [TestCase(0f)]
        [TestCase(.2f)]
        [TestCase(.35f)]
        [TestCase(.58f)]
        public void Shield_StrapsFollowForearmThroughCut(float phase)
        {
            var actor = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerArmature.prefab"));
            var shield = new GameObject("Shield");
            try
            {
                var animator = actor.GetComponent<Animator>();
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                animator.Rebind();
                animator.Play("Attack", 0, phase);
                animator.Update(0);
                var arm = System.Activator.CreateInstance(typeof(CombatGesture).GetNestedType("Arm",
                    System.Reflection.BindingFlags.NonPublic), animator, false);
                typeof(CombatGesture).GetMethod("PoseShield", System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Static).Invoke(null, new object[] {
                        arm, shield.transform, Quaternion.identity, 1f, phase == 0 ? 0f : 1f });
                var elbow = shield.transform.InverseTransformPoint(animator.GetBoneTransform(HumanBodyBones.LeftLowerArm).position);
                var wrist = shield.transform.InverseTransformPoint(animator.GetBoneTransform(HumanBodyBones.LeftHand).position);
                Assert.That(elbow.x, Is.LessThan(-.095f));
                Assert.That(wrist.x, Is.GreaterThan(0));
                Assert.That(elbow.y, Is.InRange(-.055f, .055f));
                Assert.That(elbow.z, Is.InRange(-.16f, -.065f));
                Assert.That(wrist.z, Is.EqualTo(elbow.z).Within(.002f));
            }
            finally
            {
                Object.DestroyImmediate(shield);
                Object.DestroyImmediate(actor);
            }
        }

        private static void InvokeLifecycle(AttackMotionPresentation motion, string method)
        {
            typeof(AttackMotionPresentation).GetMethod(method,
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Invoke(motion, null);
        }

        [Test]
        public void Offset_StopsAtBodyContact_AndPreservesHeight()
        {
            Vector3 origin = new Vector3(0f, 2f, 0f);
            Vector3 target = new Vector3(3f, 7f, 4f);
            Vector3 offset = AttackMotion.CalculateOffset(origin, target, 0.5f);
            Assert.AreEqual(4.5f, offset.magnitude, 0.0001f);
            Assert.AreEqual(0f, offset.y);
            Assert.AreEqual(0.5f, Vector3.Distance(origin + offset, new Vector3(3f, 2f, 4f)), 0.0001f);
        }

        [Test]
        public void Offset_AlreadyTouching_DoesNotPushBackward()
        {
            Assert.AreEqual(Vector3.zero, AttackMotion.CalculateOffset(Vector3.zero, Vector3.right * 0.2f, 0.5f));
            Assert.AreEqual(Vector3.zero, AttackMotion.CalculateOffset(Vector3.zero, Vector3.up, 0.5f));
        }

        [Test]
        public void Facing_LooksAtTargetWithoutPitch()
        {
            Quaternion facing = AttackMotion.FacingRotation(Vector3.zero, new Vector3(-2f, 10f, 0f), Quaternion.identity);
            Assert.Less(Vector3.Distance(Vector3.left, facing * Vector3.forward), 0.0001f);
            Assert.AreEqual(Quaternion.identity, AttackMotion.FacingRotation(Vector3.zero, Vector3.up, Quaternion.identity));
        }

        private static void Tick(AttackMotionPresentation motion, float deltaTime)
        {
            typeof(AttackMotionPresentation).GetMethod("Tick",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Invoke(motion, new object[] { deltaTime });
        }

        [Test]
        public void MissingAttackTrigger_DeliversConfirmedImpactOnceAndReturns()
        {
            var actor = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerArmature.prefab"));
            try
            {
                var motion = actor.GetComponent<AttackMotionPresentation>();
                actor.GetComponent<Animator>().Rebind();
                actor.GetComponent<Animator>().Update(0f);
                InvokeLifecycle(motion, "Awake");
                int impacts = 0;
                Assert.IsTrue(motion.Begin(actor.transform.position + Vector3.right, 0.5f, null, () => impacts++));
                Tick(motion, 0.5f);
                Tick(motion, 1.1f);
                Tick(motion, 0.5f);
                Assert.AreEqual(1, impacts);
                Assert.IsFalse(motion.IsPlaying);
            }
            finally
            {
                Object.DestroyImmediate(actor);
            }
        }

        [TestCase(3f)]
        [TestCase(6f)]
        public void GameplayPrefab_RunsAtConfiguredSpeed_AndReturnsOnlyAfterAttackExits(float runSpeed)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerArmature.prefab");
            var actor = Object.Instantiate(prefab);
            try
            {
                var motion = actor.GetComponent<AttackMotionPresentation>();
                var animator = actor.GetComponent<Animator>();
                Transform visual = actor.transform.Find("Skeleton");
                Vector3 origin = actor.transform.position;
                Vector3 rest = visual.localPosition;
                Quaternion restRotation = visual.localRotation;
                Assert.NotNull(motion);

                actor.GetComponent<GameCore.PlayerController>().SprintSpeed = runSpeed;
                float travelDuration = 1.5f / runSpeed;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                animator.Rebind();
                int triggerCount = 0;
                Assert.IsTrue(motion.Begin(origin + Vector3.right * 2f, 0.5f, () =>
                {
                    Assert.AreEqual(1.5f, (visual.localPosition - rest).magnitude, 0.01f);
                    triggerCount++;
                }));
                animator.Update(0.01f);
                Assert.IsTrue(animator.IsInTransition(0));
                Assert.IsTrue(animator.GetNextAnimatorStateInfo(0).IsName("Combat Approach"));
                animator.Update(0.15f);
                Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Combat Approach"));
                Assert.Greater(animator.GetCurrentAnimatorStateInfo(0).normalizedTime, 0f);
                Tick(motion, 0.1f);
                Assert.AreEqual(0, triggerCount);
                Assert.AreEqual(runSpeed * 0.1f, (visual.localPosition - rest).magnitude, 0.001f);
                Tick(motion, travelDuration - 0.1f + 0.0001f);
                Assert.AreEqual(1, triggerCount);
                animator.Play("Attack", 0, 0.4f);
                animator.Update(0f);
                Tick(motion, 0.01f);

                Assert.IsTrue(motion.IsPlaying);
                Assert.AreEqual(origin, actor.transform.position);
                Assert.AreEqual(1.5f, (visual.localPosition - rest).magnitude, 0.01f);

                animator.Play("Attack", 0, 0.9f);
                animator.Update(0f);
                Tick(motion, 0.01f);
                Assert.AreEqual(1.5f, (visual.localPosition - rest).magnitude, 0.01f);
                Assert.IsTrue(motion.IsPlaying);
                Assert.AreEqual(1, triggerCount);

                // Advance across the exit threshold; seeking directly to 1 skips its crossing.
                float attackLength = animator.GetCurrentAnimatorClipInfo(0)[0].clip.length;
                animator.Update(attackLength * 0.12f);
                Assert.IsTrue(animator.IsInTransition(0));
                Assert.IsTrue(animator.GetNextAnimatorStateInfo(0).IsName("Combat Return"));
                Tick(motion, 0.01f);
                Assert.AreEqual(1.5f, (visual.localPosition - rest).magnitude, 0.01f);
                animator.Update(0.15f);
                Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Combat Return"));
                Assert.AreEqual(-1f, animator.GetCurrentAnimatorStateInfo(0).speed);
                Transform leg = animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
                Quaternion returnPose = leg.localRotation;
                animator.Update(0.05f);
                Assert.Greater(Quaternion.Angle(returnPose, leg.localRotation), 0.01f);
                Tick(motion, travelDuration / 2f);
                Assert.Less(Quaternion.Angle(visual.rotation, Quaternion.LookRotation(Vector3.right)), 0.01f);
                Assert.That((visual.localPosition - rest).magnitude, Is.InRange(0.7f, 0.8f));
                Tick(motion, travelDuration / 2f);
                Assert.IsFalse(motion.IsPlaying);
                animator.Update(0.01f);
                Assert.IsTrue(animator.IsInTransition(0));
                Assert.IsTrue(animator.GetNextAnimatorStateInfo(0).IsName("Idle Walk Run Blend"));
                animator.Update(0.15f);
                Tick(motion, 0f);
                Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle Walk Run Blend"));
                Assert.Less(Quaternion.Angle(visual.rotation, Quaternion.LookRotation(Vector3.right)), 0.01f);
                Assert.IsFalse(animator.GetBool("CombatMotion"));
                Assert.AreEqual(rest, visual.localPosition);
                Assert.AreEqual(restRotation, visual.localRotation);
                Assert.AreEqual(origin, actor.transform.position);
            }
            finally { Object.DestroyImmediate(actor); }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void EquippedReturn_ConsumesAttackFacingButAllowsNextStandingTurn(bool observer)
        {
            var actor = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerArmature.prefab"));
            try
            {
                var animator = actor.GetComponent<Animator>();
                var set = Resources.Load<AnimatorOverrideController>("MeleeShield");
                animator.runtimeAnimatorController = set;
                animator.Rebind();
                animator.SetBool("Grounded", true);
                animator.Update(.2f);
                var view = actor.AddComponent<EquipmentPresentation>();
                const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic;
                void Set(string name, object value) => typeof(EquipmentPresentation).GetField(name, flags).SetValue(view, value);
                Set("_animator", animator);
                Set("_held", true);
                Set("_gear", (byte)130);
                Set("_meleeSet", set);
                Set("_activeSet", set);
                Set("_drawn", true);
                var update = typeof(EquipmentPresentation).GetMethod("UpdateCombatPose", flags);
                var motion = actor.GetComponent<AttackMotionPresentation>();
                Set("_motion", motion);
                InvokeLifecycle(motion, "Awake");
                Assert.True(motion.Begin(actor.transform.position + Vector3.right, 1f,
                    () => animator.SetTrigger("Attack"), remoteObserver: observer));
                int returnedFrames = 0;
                for (int i = 0; i < 180; i++)
                {
                    if (observer && !motion.IsPlaying)
                    {
                        // Simulate old network samples while the owner's 90-degree
                        // facing catches up to the observer after a slow frame.
                        if (++returnedFrames <= 10) actor.transform.rotation = Quaternion.identity;
                        else actor.transform.rotation = Quaternion.LookRotation(Vector3.right);
                    }
                    update.Invoke(view, null);
                    animator.Update(1f / 60);
                    Tick(motion, 1f / 60);
                    Assert.False(animator.GetCurrentAnimatorStateInfo(0).IsName("Shield Right Turn"));
                    Assert.False(animator.GetCurrentAnimatorStateInfo(0).IsName("Shield Left Turn"));
                }
                Assert.False(motion.IsPlaying);
                Assert.That(actor.transform.eulerAngles.y, Is.EqualTo(90f).Within(.1f));
                actor.transform.rotation = Quaternion.identity;
                update.Invoke(view, null);
                animator.Update(.12f);
                Assert.True(animator.GetCurrentAnimatorStateInfo(0).IsName("Shield Left Turn"));
            }
            finally { Object.DestroyImmediate(actor); }
        }

        [Test]
        public void AdjacentSwing_BlendsVisualTurn_AndMasksStaleObserverFacingAfterReturn()
        {
            var actor = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerArmature.prefab"));
            try
            {
                var animator = actor.GetComponent<Animator>();
                animator.Rebind();
                animator.Update(0);
                var motion = actor.GetComponent<AttackMotionPresentation>();
                Transform skeleton = actor.transform.Find("Skeleton");
                Vector3 origin = actor.transform.position;
                var facing = Quaternion.LookRotation(Vector3.right);
                Assert.IsTrue(motion.Begin(origin + Vector3.right * 1.524f,
                    AttackMotion.ContactDistance(.25f, true), remoteObserver: true));
                Tick(motion, .02f);
                Assert.That(Quaternion.Angle(skeleton.rotation, facing), Is.InRange(5f, 89f));
                Tick(motion, .15f);
                Assert.Less(Quaternion.Angle(skeleton.rotation, facing), .01f);
                // Simulate missing trigger timeout and an older network sample.
                Tick(motion, 1f);
                Tick(motion, .02f);
                Assert.IsFalse(motion.IsPlaying);
                actor.transform.rotation = Quaternion.identity;
                Tick(motion, .05f);
                Assert.Less(Quaternion.Angle(skeleton.rotation, facing), .01f);
                Assert.AreEqual(Quaternion.identity, actor.transform.rotation);
                Tick(motion, .4f);
                Assert.Less(Quaternion.Angle(skeleton.localRotation, Quaternion.identity), .01f);
                Assert.AreEqual(origin, actor.transform.position);
            }
            finally { Object.DestroyImmediate(actor); }
        }

        [Test]
        public void Presentation_InterruptedOrRepeated_RestoresOriginalPose()
        {
            var root = new GameObject("Actor");
            var skeleton = new GameObject("Skeleton").transform;
            skeleton.SetParent(root.transform, false);
            skeleton.localPosition = Vector3.up;
            root.AddComponent<Animator>();
            var motion = root.AddComponent<AttackMotionPresentation>();
            try
            {
                InvokeLifecycle(motion, "Awake");
                int triggerCount = 0;
                motion.Begin(Vector3.forward * 2f, 0.5f, () => triggerCount++);
                skeleton.localPosition += Vector3.forward;
                motion.Begin(Vector3.right * 2f, 0.5f);
                Assert.AreEqual(Vector3.up, skeleton.localPosition);
                skeleton.localPosition += Vector3.right;
                InvokeLifecycle(motion, "OnDisable");
                Tick(motion, 1f);
                Assert.AreEqual(0, triggerCount);
                Assert.IsFalse(motion.IsPlaying);
                Assert.AreEqual(Vector3.up, skeleton.localPosition);
            }
            finally { Object.DestroyImmediate(root); }
        }
    }
}
