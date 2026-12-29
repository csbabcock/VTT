using System;
using GameCore.Actors;
using GameCore.Combat.Feedback;
using GameCore.EncounterMode;
using GameCore.EncounterMode.Services;
using GameCore.PlayerData;
using Unity.Netcode;

namespace GameCore.Networking
{
    public partial class NetworkCharacterIdentity
    {
        private Action<string> _castResult;
        public bool CanRequestCast => IsSpawned && IsOwner && NetworkObject.IsPlayerObject;
        public bool HasCastAction => IsActionAvailable;
        public bool HasCastBonusAction => IsBonusActionAvailable;

        public void RequestCureWounds(IActor target, Action<string> completed)
        {
            var recipient = target?.Transform?.GetComponent<NetworkCharacterIdentity>();
            if (!CanRequestCast || recipient == null || !recipient.IsSpawned || _castResult != null)
            {
                completed?.Invoke("No available target or cast already pending.");
                return;
            }
            _castResult = completed;
            CastCureWoundsRpc(recipient.NetworkObjectId);
        }

        public void RequestHealingWord(IActor target, Action<string> completed)
        {
            var recipient = target?.Transform?.GetComponent<NetworkCharacterIdentity>();
            if (!CanRequestCast || recipient == null || !recipient.IsSpawned || _castResult != null)
            {
                completed?.Invoke("No available target or cast already pending.");
                return;
            }
            _castResult = completed;
            CastHealingWordRpc(recipient.NetworkObjectId);
        }

        public void RequestMagicMissile(IActor target, Action<string> completed)
        {
            var recipient = target?.Transform?.GetComponent<NetworkCharacterIdentity>();
            if (!CanRequestCast || recipient == null || recipient == this || !recipient.IsSpawned || _castResult != null)
            {
                completed?.Invoke("No available target or cast already pending.");
                return;
            }
            _castResult = completed;
            CastMagicMissileRpc(recipient.NetworkObjectId);
        }

        public void RequestGuidingBolt(IActor target, Action<string> completed)
        {
            var recipient = target?.Transform?.GetComponent<NetworkCharacterIdentity>();
            if (!CanRequestCast || recipient == null || recipient == this || !recipient.IsSpawned || _castResult != null)
            {
                completed?.Invoke("No available target or cast already pending.");
                return;
            }
            _castResult = completed;
            CastGuidingBoltRpc(recipient.NetworkObjectId);
        }

        public void RequestInflictWounds(IActor target, Action<string> completed)
        {
            var recipient = target?.Transform?.GetComponent<NetworkCharacterIdentity>();
            if (!CanRequestCast || recipient == null || recipient == this || !recipient.IsSpawned || _castResult != null)
            {
                completed?.Invoke("No available target or cast already pending.");
                return;
            }
            _castResult = completed;
            CastInflictWoundsRpc(recipient.NetworkObjectId);
        }

        public void RequestSpareTheDying(IActor target, Action<string> completed)
        {
            var recipient = target?.Transform?.GetComponent<NetworkCharacterIdentity>();
            if (!CanRequestCast || recipient == null || recipient == this || !recipient.IsSpawned || _castResult != null)
            {
                completed?.Invoke("No available target or cast already pending.");
                return;
            }
            _castResult = completed;
            CastSpareTheDyingRpc(recipient.NetworkObjectId);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void CastCureWoundsRpc(ulong targetId)
        {
            if (IsServer) CastResultRpc(ResolveCureWounds(targetId));
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void CastHealingWordRpc(ulong targetId)
        {
            if (IsServer) CastResultRpc(ResolveHealingWord(targetId));
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void CastMagicMissileRpc(ulong targetId)
        {
            if (IsServer) CastResultRpc(ResolveMagicMissile(targetId));
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void CastGuidingBoltRpc(ulong targetId)
        {
            if (IsServer) CastResultRpc(ResolveGuidingBolt(targetId));
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void CastInflictWoundsRpc(ulong targetId)
        {
            if (IsServer) CastResultRpc(ResolveInflictWounds(targetId));
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void CastSpareTheDyingRpc(ulong targetId)
        {
            if (IsServer) CastResultRpc(ResolveSpareTheDying(targetId));
        }

        private string ResolveCureWounds(ulong targetId)
        {
            var session = EncounterSessionLocator.Authority;
            if (session == null || !NetworkObject.IsPlayerObject || _playerActor == null ||
                !NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var obj) ||
                !obj.IsPlayerObject || !obj.TryGetComponent<NetworkCharacterIdentity>(out var target) ||
                target.GetSheetData() == null) return "Choose a player character.";
            if (target != this && !WithinReach(target.transform)) return "Move within 5 ft.";

            bool active = session.IsEncounterActive;
            bool onTurn = EncounterTurnPolicy.CanAct(active, session.CurrentTurnActorId, _playerActor.ActorId);
            var caster = CombatState;
            var recipient = target.CombatState;
            int before = recipient.CurrentHitPoints;
            string error = CureWoundsRules.Resolve(GetSheetData(), ref caster, ref recipient, target.MaxHitPoints,
                onTurn, !active || Attacks.ActionAvailable, new Combat.UnityRandomSource().RollDie);
            if (error != null) return error;
            if (active && !TrySpendActionServer()) return "Action already used";
            if (target == this) recipient.Features = caster.Features;
            else ApplyCombatStateAuthoritative(caster);
            target.ApplyCombatStateAuthoritative(recipient);
            int restored = recipient.CurrentHitPoints - before;
            if (restored > 0) target.PresentHealingRpc(restored, NetworkObjectId, CombatGear.Focus(GetSheetData()),
                CombatGear.Wears(GetSheetData(), CombatProp.Shield), cureWounds: true, healingWord: false);
            return $"{target.ReplicatedDisplayName} recovered {restored} HP.";
        }

        private string ResolveHealingWord(ulong targetId)
        {
            var session = EncounterSessionLocator.Authority;
            if (session == null || !NetworkObject.IsPlayerObject || _playerActor == null ||
                !NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var obj) ||
                !obj.IsPlayerObject || !obj.TryGetComponent<NetworkCharacterIdentity>(out var target) ||
                target.GetSheetData() == null) return "Choose a player character.";

            float feet = EncounterSessionLocator.Manager?.GridCellSize ?? 1.524f;
            if (target != this && !HealingWordInRange(target.transform, feet)) return "Choose a target within 60 ft.";

            bool active = session.IsEncounterActive;
            bool onTurn = EncounterTurnPolicy.CanAct(active, session.CurrentTurnActorId, _playerActor.ActorId);
            var caster = CombatState;
            var recipient = target.CombatState;
            int before = recipient.CurrentHitPoints;
            string error = HealingWordRules.Resolve(GetSheetData(), ref caster, ref recipient, target.MaxHitPoints,
                onTurn, !active || IsBonusActionAvailable, new Combat.UnityRandomSource().RollDie);
            if (error != null) return error;
            if (active && !TrySpendBonusActionServer()) return "Bonus action already used";
            if (target == this) recipient.Features = caster.Features;
            else ApplyCombatStateAuthoritative(caster);
            target.ApplyCombatStateAuthoritative(recipient);
            int restored = recipient.CurrentHitPoints - before;
            if (restored > 0) target.PresentHealingRpc(restored, NetworkObjectId, CombatGear.Focus(GetSheetData()),
                CombatGear.Wears(GetSheetData(), CombatProp.Shield), cureWounds: false, healingWord: true);
            return $"{target.ReplicatedDisplayName} recovered {restored} HP.";
        }

        private string ResolveMagicMissile(ulong targetId)
        {
            var session = EncounterSessionLocator.Authority;
            if (session == null || !NetworkObject.IsPlayerObject || _playerActor == null ||
                !NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var obj) ||
                !obj.TryGetComponent<NetworkCharacterIdentity>(out var target) || target == this ||
                target.GetSheetData() == null) return "Choose a creature target.";

            float feet = EncounterSessionLocator.Manager?.GridCellSize ?? 1.524f;
            if (!MagicMissileInRange(target.transform, feet)) return "Choose a target within 120 ft.";

            bool active = session.IsEncounterActive;
            bool onTurn = EncounterTurnPolicy.CanAct(active, session.CurrentTurnActorId, _playerActor.ActorId);
            var caster = CombatState;
            var recipient = target.CombatState;
            string error = MagicMissileRules.Resolve(GetSheetData(), ref caster, ref recipient, target.MaxHitPoints,
                onTurn, !active || IsActionAvailable, new Combat.UnityRandomSource().RollDie, out int damage,
                target.GetSheetData());
            if (error != null) return error;
            if (active && !TrySpendActionServer()) return "Action already used";
            ApplyCombatStateAuthoritative(caster);
            target.ApplyCombatStateAuthoritative(recipient);
            target.PresentMagicMissileRpc(damage, NetworkObjectId, CombatGear.Focus(GetSheetData()),
                CombatGear.Wears(GetSheetData(), CombatProp.Shield));
            return $"{target.ReplicatedDisplayName} took {damage} force damage.";
        }

        private string ResolveGuidingBolt(ulong targetId)
        {
            var session = EncounterSessionLocator.Authority;
            if (session == null || !NetworkObject.IsPlayerObject || _playerActor == null ||
                !NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var obj) ||
                !obj.TryGetComponent<NetworkCharacterIdentity>(out var target) || target == this ||
                target.GetSheetData() == null) return "Choose a creature target.";

            float feet = EncounterSessionLocator.Manager?.GridCellSize ?? 1.524f;
            if (!GuidingBoltInRange(target.transform, feet)) return "Choose a target within 120 ft.";

            bool active = session.IsEncounterActive;
            bool onTurn = EncounterTurnPolicy.CanAct(active, session.CurrentTurnActorId, _playerActor.ActorId);
            var caster = CombatState;
            var recipient = target.CombatState;
            string error = GuidingBoltRules.Resolve(GetSheetData(), ref caster, ref recipient,
                target.MaxHitPoints, target.GetSheetData().armorClass, onTurn, !active || IsActionAvailable,
                new Combat.UnityRandomSource().RollDie, out int natural, out int total, out bool hit,
                out int damage, target.GetSheetData());
            if (error != null) return error;
            if (active && !TrySpendActionServer()) return "Action already used";
            ApplyCombatStateAuthoritative(caster);
            target.ApplyCombatStateAuthoritative(recipient);
            target.PresentGuidingBoltRpc(hit, damage, NetworkObjectId, CombatGear.Focus(GetSheetData()),
                CombatGear.Wears(GetSheetData(), CombatProp.Shield));
            return hit
                ? $"{target.ReplicatedDisplayName} took {damage} radiant damage (attack {total} vs AC {target.GetSheetData().armorClass})."
                : $"Guiding Bolt missed {target.ReplicatedDisplayName} (attack {total} vs AC {target.GetSheetData().armorClass}).";
        }

        private string ResolveInflictWounds(ulong targetId)
        {
            var session = EncounterSessionLocator.Authority;
            if (session == null || !NetworkObject.IsPlayerObject || _playerActor == null ||
                !NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var obj) ||
                !obj.TryGetComponent<NetworkCharacterIdentity>(out var target) || target == this ||
                target.GetSheetData() == null) return "Choose a creature target.";

            float feet = EncounterSessionLocator.Manager?.GridCellSize ?? 1.524f;
            if (!InflictWoundsInRange(target.transform, feet)) return "Move within 5 ft.";

            bool active = session.IsEncounterActive;
            bool onTurn = EncounterTurnPolicy.CanAct(active, session.CurrentTurnActorId, _playerActor.ActorId);
            var caster = CombatState;
            var recipient = target.CombatState;
            string error = InflictWoundsRules.Resolve(GetSheetData(), ref caster, ref recipient,
                target.MaxHitPoints, target.GetSheetData().armorClass, onTurn, !active || IsActionAvailable,
                new Combat.UnityRandomSource().RollDie, out int natural, out int total, out bool hit,
                out int damage, target.GetSheetData());
            if (error != null) return error;
            if (active && !TrySpendActionServer()) return "Action already used";
            ApplyCombatStateAuthoritative(caster);
            target.ApplyCombatStateAuthoritative(recipient);
            target.PresentInflictWoundsRpc(hit, damage, NetworkObjectId, CombatGear.Focus(GetSheetData()),
                CombatGear.Wears(GetSheetData(), CombatProp.Shield));
            return hit
                ? $"{target.ReplicatedDisplayName} took {damage} necrotic damage (attack {total} vs AC {target.GetSheetData().armorClass})."
                : $"Inflict Wounds missed {target.ReplicatedDisplayName} (attack {total} vs AC {target.GetSheetData().armorClass}).";
        }

        private string ResolveSpareTheDying(ulong targetId)
        {
            var session = EncounterSessionLocator.Authority;
            if (session == null || !NetworkObject.IsPlayerObject || _playerActor == null ||
                !NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var obj) ||
                !obj.IsPlayerObject || !obj.TryGetComponent<NetworkCharacterIdentity>(out var target) ||
                target.GetSheetData() == null) return "Choose a player character.";
            if (target != this && !WithinReach(target.transform)) return "Move within 5 ft.";

            bool active = session.IsEncounterActive;
            bool onTurn = EncounterTurnPolicy.CanAct(active, session.CurrentTurnActorId, _playerActor.ActorId);
            var caster = CombatState;
            var recipient = target.CombatState;
            string error = SpareTheDyingRules.Resolve(GetSheetData(), ref caster, ref recipient,
                target.MaxHitPoints, onTurn, !active || IsActionAvailable);
            if (error != null) return error;
            if (active && !TrySpendActionServer()) return "Action already used";
            ApplyCombatStateAuthoritative(caster);
            target.ApplyCombatStateAuthoritative(recipient);
            target.PresentSpareTheDyingRpc(NetworkObjectId, CombatGear.Focus(GetSheetData()),
                CombatGear.Wears(GetSheetData(), CombatProp.Shield));
            return $"{target.ReplicatedDisplayName} is stable at 0 HP.";
        }

        private bool HealingWordInRange(UnityEngine.Transform target, float cellSize)
        {
            if (target == null || cellSize <= 0) return false;
            return UnityEngine.Vector3.Distance(transform.position, target.position) <= 12f * cellSize + .001f;
        }

        private bool MagicMissileInRange(UnityEngine.Transform target, float cellSize)
        {
            if (target == null || cellSize <= 0) return false;
            return UnityEngine.Vector3.Distance(transform.position, target.position) <= 24f * cellSize + .001f;
        }

        private bool GuidingBoltInRange(UnityEngine.Transform target, float cellSize)
        {
            if (target == null || cellSize <= 0) return false;
            return UnityEngine.Vector3.Distance(transform.position, target.position) <= 24f * cellSize + .001f;
        }

        private bool InflictWoundsInRange(UnityEngine.Transform target, float cellSize)
        {
            if (target == null || cellSize <= 0) return false;
            return UnityEngine.Vector3.Distance(transform.position, target.position) <= cellSize + .001f;
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        private void PresentHealingRpc(int restored, ulong casterId, CombatProp focus, bool shield,
            bool cureWounds, bool healingWord)
        {
            if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(casterId, out var caster))
                CombatGesture.Play(caster.transform, focus, shield, transform, casting: true);
            CombatEffect.Burst(transform, true, cureWounds: cureWounds, healingWord: healingWord);
            CombatTextPopup.ShowHealingAbove(transform, restored);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        private void PresentMagicMissileRpc(int damage, ulong casterId, CombatProp focus, bool shield)
        {
            if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(casterId, out var caster))
                CombatGesture.Play(caster.transform, focus, shield, transform, casting: true);
            CombatEffect.Burst(transform, false, magicMissile: true);
            CombatTextPopup.ShowAbove(transform, true, damage);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        private void PresentGuidingBoltRpc(bool hit, int damage, ulong casterId, CombatProp focus, bool shield)
        {
            if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(casterId, out var caster))
                CombatGesture.Play(caster.transform, focus, shield, transform, casting: true);
            if (hit) CombatEffect.Burst(transform, false, guidingBolt: true);
            CombatTextPopup.ShowAbove(transform, hit, damage);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        private void PresentInflictWoundsRpc(bool hit, int damage, ulong casterId, CombatProp focus, bool shield)
        {
            if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(casterId, out var caster))
                CombatGesture.Play(caster.transform, focus, shield, transform, casting: true);
            if (hit) CombatEffect.Burst(transform, false, inflictWounds: true);
            CombatTextPopup.ShowAbove(transform, hit, damage);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        private void PresentSpareTheDyingRpc(ulong casterId, CombatProp focus, bool shield)
        {
            if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(casterId, out var caster))
                CombatGesture.Play(caster.transform, focus, shield, transform, casting: true);
            CombatEffect.Burst(transform, true, spareTheDying: true);
        }

        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        private void CastResultRpc(string result)
        {
            var callback = _castResult;
            _castResult = null;
            callback?.Invoke(result);
        }
    }
}
