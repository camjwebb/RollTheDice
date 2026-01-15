//Cameron Webb - IS413 - Mission #2 Assignment Push
namespace Mission02
{
internal class Program
{
    private static void Main(string[] args)
    {
        //initialize variables, get the number of rolls from user
        int num = 0;
        Console.WriteLine("Welcome to the dice throwing simulator!");
        Console.WriteLine("How many dice rolls would you like to simulate?");
        num = int.Parse(Console.ReadLine());

        //create RollDice object instance
        RollDice rd = new RollDice();

        //create output summary text
        Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
        Console.WriteLine($"Total number of rolls = {num}.\n");

        //call roller method from RollDice object
        int[] results = rd.Roller(num);

        //create for loop to find percentage and print results
        for(int i=0; i<results.Length; i++)
        {
            int range = i + 2;
            double percentage = (double)results[i] / num * 100;
            int stars = (int)Math.Round(percentage);

            Console.Write($"{range}: ");
            for(int j=0; j<stars; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
    }
}
}

