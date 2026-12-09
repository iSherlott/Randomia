using System;

namespace Randomia;

public static class Program
{
    [STAThread]
    static void Main()
    {
        using var game = new RandomiaGame();
        game.Run();
    }
}
