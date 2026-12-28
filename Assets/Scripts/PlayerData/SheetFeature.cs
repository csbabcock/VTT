using System;

namespace GameCore.PlayerData
{
    /// <summary>Immutable-at-runtime content copied from an authored party sheet.</summary>
    [Serializable]
    public sealed class SheetFeature
    {
        public string id = "";
        public string name = "";
        public string source = "";
        public string disposition = "";
        public bool trait;
    }
}
