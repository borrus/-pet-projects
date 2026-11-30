using System;

namespace MonopolyGame
{
    public class Dice
    {
        private Random random;

        public Dice()
        {
            random = new Random();
        }

        public int Roll()
        {
            int die1 = random.Next(1, 7);
            int die2 = random.Next(1, 7);
            return die1 + die2;
        }
    }
}