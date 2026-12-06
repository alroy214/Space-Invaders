using System;

namespace C20_Ex03_Lior_REDACTED_Eitan_REDACTED
{
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            using Invaders game = new Invaders();
            game.Run();
        }
    }
}
