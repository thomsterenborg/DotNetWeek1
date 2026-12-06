namespace Week1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int number = new Random().Next(1, 5);

            Console.Write("choose a number between 1 and 5: ");
            string guess = Console.ReadLine();

            if (int.TryParse(guess, out int userGuess) && userGuess >= 1 && userGuess <= 5)
            {
                if (userGuess == number)
                {
                    Console.WriteLine("Congratulations! You guessed the correct number.");
                }
                else if (userGuess < number)
                {
                    Console.WriteLine("Too low! Try again.");
                }
                else
                {
                    Console.WriteLine("Too high! Try again.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid number between 1 and 5.");
            }
        }
    }
}
