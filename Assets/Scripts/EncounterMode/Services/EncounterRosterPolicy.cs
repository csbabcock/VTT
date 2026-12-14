namespace GameCore.EncounterMode.Services
{
    public static class EncounterRosterPolicy
    {
        // Player turns remain available at zero HP for death-save/adjudication workflows.
        public static bool CanParticipate(bool isPlayer, bool hasSheet, int hitPoints) =>
            hasSheet && (isPlayer || hitPoints > 0);
    }
}
