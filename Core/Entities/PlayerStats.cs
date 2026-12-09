namespace Core.Entities;

public class PlayerStats
{
    public int Vit { get; set; }
    public int Dex { get; set; }
    public int For { get; set; }
    public int Int { get; set; }
    public int Agi { get; set; }
    public int Luk { get; set; }

    public int Level { get; set; } = 1;
    public int CurrentXp { get; set; }
    public int XpToNextLevel { get; set; } = 100;

    public int MaxStamina => Vit * 5;
    public int MaxMana => Int * 5;
}
