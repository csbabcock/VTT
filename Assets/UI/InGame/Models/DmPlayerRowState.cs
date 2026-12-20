namespace GameCore.UI.InGame.Models
{
    /// <summary>Compact player row data for the DM player list.</summary>
    public struct DmPlayerRowState
    {
        public ulong ActorId;
        public string DisplayName;
        public int CurrentHp;
        public int MaxHp;
        public int TemporaryHp;
        public bool IsEnemy;
        public string StatusSummary;
        public bool IsSelected;
        public bool IsCurrentTurn;
    }
}
