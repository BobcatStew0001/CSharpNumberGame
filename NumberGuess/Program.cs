namespace NumberGuess;

class Program
{

    static void Main(string[] args)
    {
        Random number = new Random();
        int target = number.Next(1, 11);
        
       
        
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine("Guess a number between 1 and 10");
            int guess = Convert.ToInt32(Console.ReadLine());
            
            if (guess == target)
            {
                Console.WriteLine("Congrats! You won the game!");
                break;
            }
            else
            {
                Console.WriteLine("Wrong guess, try again");
            }

            
        }
        Console.WriteLine("Sorry, better luck next time");
    }
}