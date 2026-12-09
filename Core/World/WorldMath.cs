namespace Core.World;

public static class WorldMath
{
    public static int FloorDiv(int value, int size)
    {
        return value >= 0
            ? value / size
            : ((value + 1) / size) - 1;
    }

    public static int Mod(int value, int size)
    {
        int m = value % size;
        return m < 0 ? m + size : m;
    }
}
