# First playable combat encounter

Planning date: 2026-11-14. This is the active short-term delivery plan; the broader roadmap remains the long-term backlog.

## Finish line

Christian can host a build, his main D&D group can join from their actual computers, and the group can finish one prepared combat encounter. Players can identify their characters, see the battlefield, move, take turns, and communicate actions. The DM can control enemies and apply or correct outcomes without opening the Unity Editor. Unsupported rules can be adjudicated using existing character sheets, dice, and voice chat.

The first release is a useful combat tabletop. Full automation can grow after a real session identifies what saves the most time.

## Starting evidence

- README and source show host/join, networked player spawning, grid movement, initiative, turns, character state, and DM sheet adjustment foundations.
- Current player attack UI is wired to unarmed strike. Weapon, ranged, and spell support must not be assumed complete.
- Imported idle, locomotion, strike, and hit clips exist. AttackMotion and AttackMotionPresentation already add procedural facing and visual approach/return.
- September health notes record focused test passes, including combat outcomes. They explicitly leave live multiplayer visual playback unverified. No tests or builds were run for this planning pass.
- MainMenu and Playground are enabled in EditorBuildSettings. Editor version is 6000.7.0a6; prove build viability early. An editor upgrade is only justified by a concrete blocker.
- Existing local change: Assets/Animations/Base/Stand--Idle.anim.fbx.meta. Preserve it.
- DECISIONS.md and TASKS.md referenced by older documentation are absent. This plan is the task checklist for this delivery.
- DM-controlled enemy spawning/selection, party-ready character loading, external connectivity, and actual player platforms still need verification. Player spawning alone does not prove enemy support.

## Scope rules

1. Work on one prepared battlefield and the actual party first. Use existing models or simple labeled stand-ins for missing creatures.
2. Prepare character files and enemy data ahead of time. Finish character creation only where it blocks using those files.
3. Resolve unsupported actions with manual rolls and DM-applied HP/conditions. Make this path usable before adding individual automated abilities.
4. Keep the current camera if it makes combat readable; add a simple tactical view only if playtesting exposes a blocker.
5. Defer map authoring, full spell catalogs, custom animations per weapon/monster, exploration systems, extra rulesets, Rust/C++ integration, and architecture expansion.
6. Fix any bug that prevents completing the encounter. Cosmetic improvements get a separate backlog unless they obscure gameplay.

## Ordered milestones

Each milestone is an outcome, not a promise to finish in one sitting. Start each sitting with one checkbox sized for roughly 30–60 minutes; split it further if necessary.

### 1. Prove the build and connection

- [ ] Launch MainMenu and record compile/runtime blockers.
- [ ] Run the existing EditMode suite and record the actual result; distinguish startup failures from failing assertions.
- [ ] Produce a standalone build and exercise host/join with two instances.
- [ ] Connect one actual player from another computer using the intended connection method. Verify target OS and reachability before choosing any new networking service.
- [ ] Move both characters, start an encounter, advance a turn, perform an attack, and compare HP/state on both machines.

Done: a second person joins a build and both views agree on movement, turn, and HP state. Record defects with reproduction steps. Fix connection or state blockers before polish.

### 2. Let the DM run both sides

- [ ] Verify existing actor and turn registration can include a non-player creature; document the smallest missing path.
- [ ] Prepare one battlefield with two distinguishable enemies. Scene placement is sufficient for this release.
- [ ] Let the DM select and move each enemy, include it in initiative, and end its turn through host-validated actions.
- [ ] Apply/correct HP, temporary HP, and relevant conditions on players and enemies; verify clients see changes.
- [ ] Verify defeat/removal and encounter end/reset. Preserve authority: a player cannot control another player's actor or an enemy.

Done: the DM runs two enemies through three rounds without editor interaction. AI and a general-purpose creature editor are deferred.

### 3. Support the real party through a manual fallback

- [ ] List the party's characters, starting HP/AC/speed, and common attacks/abilities. Import or prepare just the necessary data.
- [ ] Verify loading and actor assignment in a build; use prepared character files if creation persistence is incomplete.
- [ ] Demonstrate one melee attack, one ranged attack, and one spell/save using manual resolution where automation is missing.
- [ ] Make the chosen outcome visible to everyone through the existing feedback/log where possible; add a minimal manual result entry only if needed.
- [ ] Verify a DM correction can bypass automated action/resource restrictions for an adjudicated exception without granting players unrestricted mutation.

Done: every party member can resolve a representative turn, even when their exact ability has no dedicated button or animation. Existing sheets can remain the source for unimplemented resources.

### 4. Make turns readable

- [ ] Verify players can identify themselves, the selected target, the current turn, and remaining movement.
- [ ] Verify the current camera supports selecting a creature and judging positions around obstacles. Add only the smallest camera improvement needed.
- [ ] Make blocked movement/actions understandable and ensure UI does not swallow combat input unexpectedly.
- [ ] Perform three rounds with a non-developer tester; capture each place they need verbal instructions.

Done: the tester can move, resolve an action, and end a turn after one short introduction. Presentation cannot leave turns stuck.

### 5. Give combat a bounded presentation pass

- [ ] Check the current strike on host and client: idle -> approach -> strike -> reaction/miss -> return. Identify the observed visual fault before changing clips or code.
- [ ] Check avatar mapping, root motion/import settings, movement speed versus clip speed, facing, blends, and contact distance as candidate causes. These are hypotheses until reproduced.
- [ ] Choose one acceptable generic melee presentation. If contact choreography remains unreliable, shorten or remove the visual lunge and retain clear targeting/result feedback.
- [ ] Reuse hit feedback. Represent ranged/cast actions with a generic gesture or simple projectile/target effect; a visible manual result is sufficient for unsupported actions.
- [ ] Represent defeat with a clear marker, tint, or hidden model if a death clip is unavailable.

Done: viewers can tell who acted, who was targeted, and what happened. Missing clips, interrupted animation, or disabled presentation cannot block authoritative combat resolution or the next turn.

Animation work limit: one focused initial pass, then defer cosmetic defects. No new animation framework or procedural walking system before the playtest.

### 6. Rehearse and play

- [ ] Package a clearly labeled build for the actual player platforms, prepared data, and short connection/control instructions.
- [ ] Run a 15–20 minute rehearsal with one player outside the editor, including enemy control and a manual spell result.
- [ ] Verify the fallback for a dropped client: reconnect if supported; otherwise rehost/rejoin and restore the small encounter from recorded state. Record which path actually works.
- [ ] Record initial actor positions, HP, conditions, and initiative so a restart is recoverable without building full session persistence.
- [ ] Run one complete encounter with the main group. Use existing voice chat/dice/sheets as needed.

Done: the group completes the fight. Afterwards, choose the three most disruptive problems for the next release.

## Animation approach

Use authored clips for body mechanics and procedural adjustments for context. Idle/walk, a generic attack, and a hit reaction cover the initial humanoid presentation. Cast/ranged gestures can follow only where needed; spell effects and outcome feedback can carry the action meanwhile.

Procedural code can produce facing, restrained visual lunges, recoil, projectile arcs, area markers, and later hand/foot IK. Generating convincing full-body locomotion and every weapon attack from scratch is a separate animation project and is outside this first playable release.

Keep the existing IAttackAnimationPlayer/IHitAnimationPlayer presentation boundaries. Gameplay owns position, permissions, rolls, HP, and turn state. Presentation consumes confirmed outcomes; it must not determine whether an attack succeeds. A visual skeleton offset must not change the occupied grid cell. Reuse the existing networking adapter rather than making gameplay depend on new rigging packages.

## Session rhythm

Before starting: choose one observable result and its check. During the session: change only what is needed for it. At the end: record what worked, what was actually tested, and the exact next action. Keep one task in progress. New ideas go to the backlog unless they block the next encounter.

Progress means a completed player or DM action: joining, moving an enemy, correcting HP, finishing a turn, or completing a fight. A refactor or nicer clip counts toward this release only when it enables one of those actions.

## Next sitting

Target: one standalone host and one client enter Playground and finish one round.

Start with milestone 1. Keep a short blocker list: reproduction, expected result, observed result, and whether it prevents the encounter. Do not begin by replacing animations.
