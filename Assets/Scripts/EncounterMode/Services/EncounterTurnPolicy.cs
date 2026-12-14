namespace GameCore.EncounterMode.Services
{
    /// <summary>Turn authorization is per actor; sharing an owner does not share a turn.</summary>
    public static class EncounterTurnPolicy
    {
        public static bool CanAct(bool encounterActive, ulong currentActorId, ulong actorId) =>
            actorId != 0 && (!encounterActive || currentActorId == actorId);
    }
}
