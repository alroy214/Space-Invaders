using System;

namespace SpaceInvaders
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
