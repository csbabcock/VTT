using GameCore.PlayerData;

namespace GameCore.DmTools
{
    /// <summary>Authored encounter creature stats for the current unarmed combat slice.</summary>
    public sealed class EnemyDefinition
    {
        public string Name = "Enemy";
        public int HitPoints = 10;
        public int ArmorClass = 10;
        public int Strength = 10;
        public int Dexterity = 10;
        public int SpeedFeet = 30;

        public bool TryValidate(out string error)
        {
            if (string.IsNullOrWhiteSpace(Name) || Name.Trim().Length > 60)
                error = "Enter an enemy name of 1–60 characters.";
            else if (HitPoints < 1 || HitPoints > 10000)
                error = "Hit points must be between 1 and 10000.";
            else if (ArmorClass < 1 || ArmorClass > 40)
                error = "Armor class must be between 1 and 40.";
            else if (Strength < 1 || Strength > 30)
                error = "Strength must be between 1 and 30.";
            else if (Dexterity < 1 || Dexterity > 30)
                error = "Dexterity must be between 1 and 30.";
            else if (SpeedFeet < 0 || SpeedFeet > 300 || SpeedFeet % 5 != 0)
                error = "Speed must be a multiple of 5, between 0 and 300 feet.";
            else { error = null; return true; }
            return false;
        }

        public DnD5eCharacterData CreateSheet() => new()
        {
            characterName = Name.Trim(), level = 1, maxHitPoints = HitPoints, useAuthoredMaxHitPoints = true,
            currentHitPoints = HitPoints, armorClass = ArmorClass, strength = Strength,
            dexterity = Dexterity, walkingSpeed = SpeedFeet
        };
    }
}
