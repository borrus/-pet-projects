using System;
using System.Collections.Generic;

namespace MonopolyGame
{
    class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game();
            game.Initialize();
            game.Start();
        }
    }
}