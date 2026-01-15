using System;
using System.Collections.Generic;
using System.Text;

namespace Mission02
{
    internal class RollDice
    {
        //Create roller method
        public int[] Roller(int number)
        {
            //initialize array to hold counts for each possible dice total (2-12)
            int[] counts = new int[11];
            Random rand = new Random();
            for (int i=0; i<number; i++)
            {
                int roll1 = rand.Next(1, 7);
                int roll2 = rand.Next(1, 7);
                int dice = roll1 + roll2;
                int index = dice - 2;
                counts[index]++;
            }
            return counts;
        }
    }
}



