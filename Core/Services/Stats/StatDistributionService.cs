using Core.Entities;
using System;

namespace Core.Services.Stats;

public class StatDistributionService
{
    private const int TotalPoints = 100;
    private const int MinStat = 5;
    private const int SoftCap = 16;

    private readonly Random _rnd = new();

    public PlayerStats Generate()
    {
        var stats = new PlayerStats
        {
            Vit = MinStat,
            Dex = MinStat,
            For = MinStat,
            Int = MinStat,
            Agi = MinStat,
            Luk = MinStat,
            Level = 1
        };

        int remaining = TotalPoints - (MinStat * 6); // 70

        while (remaining > 0)
        {
            int index = _rnd.Next(6);
            if (TryAdd(stats, index))
                remaining--;
        }

        return stats;
    }

    private bool TryAdd(PlayerStats s, int index)
    {
        int target = GetStatValue(s, index);
        int opposite = GetOppositeValue(s, index);

        if (target >= SoftCap)
        {
            int excess = target - SoftCap;
            int maxOpposite = SoftCap - excess;

            if (opposite > maxOpposite)
                return false;
        }

        SetStatValue(s, index, target + 1);
        return true;
    }

    private static int GetStatValue(PlayerStats s, int index)
    {
        return index switch
        {
            0 => s.Vit,
            1 => s.Dex,
            2 => s.For,
            3 => s.Int,
            4 => s.Agi,
            _ => s.Luk
        };
    }

    private static int GetOppositeValue(PlayerStats s, int index)
    {
        return index switch
        {
            0 => s.Dex, // Vit ↔ Dex
            1 => s.Vit,
            2 => s.Int, // For ↔ Int
            3 => s.For,
            4 => s.Luk, // Agi ↔ Luk
            _ => s.Agi
        };
    }

    private static void SetStatValue(PlayerStats s, int index, int value)
    {
        switch (index)
        {
            case 0: s.Vit = value; break;
            case 1: s.Dex = value; break;
            case 2: s.For = value; break;
            case 3: s.Int = value; break;
            case 4: s.Agi = value; break;
            default: s.Luk = value; break;
        }
    }
}
