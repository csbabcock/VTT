using System;
using System.Collections.Generic;
using System.Linq;

namespace GameCore.PlayerData
{
    // Manual reference entries. Recording a spell never grants permission to cast.
    public enum SpellRecordStatus { Known, InBook, Prepared, AlwaysPrepared }

    [Serializable]
    public sealed class SheetSpell
    {
        public const int MaxEntries = 128;
        public const int MaxName = 64;
        public const int MaxSource = 40;
        public string definitionId = "";
        public string name = "";
        public string source = "";
        public int level;
        public SpellRecordStatus status;
        public bool IsPrepared => status == SpellRecordStatus.Prepared || status == SpellRecordStatus.AlwaysPrepared;

        public static List<SheetSpell> Copy(List<SheetSpell> spells) =>
            spells?.Select(s => s == null ? new SheetSpell() : new SheetSpell
            {
                definitionId = s.definitionId, name = s.name, level = s.level, source = s.source, status = s.status
            }).ToList() ?? new List<SheetSpell>();

        private static bool ValidText(string value, int limit) =>
            !string.IsNullOrWhiteSpace(value) && value == value.Trim() && value.Length <= limit && !value.Any(char.IsControl);

        public static bool Validate(List<SheetSpell> spells, out string error)
        {
            if (spells == null || spells.Count > MaxEntries)
            {
                error = $"Use up to {MaxEntries} spell entries.";
                return false;
            }

            for (int i = 0; i < spells.Count; i++)
            {
                var spell = spells[i];
                if (spell == null || !ValidText(spell.name, MaxName) || !ValidText(spell.source, MaxSource))
                    error = $"Enter a name and source for spell {i + 1}.";
                else if (spell.level < 0 || spell.level > 9 || !Enum.IsDefined(typeof(SpellRecordStatus), spell.status))
                    error = $"Check the status and level (0–9) of spell {i + 1}.";
                else if (spells.Take(i).Any(other => string.Equals(other.name, spell.name, StringComparison.OrdinalIgnoreCase) &&
                         string.Equals(other.source, spell.source, StringComparison.OrdinalIgnoreCase)))
                    error = $"Spell {i + 1} is already listed for that source.";
                else continue;
                return false;
            }

            error = null;
            return true;
        }
    }
}
