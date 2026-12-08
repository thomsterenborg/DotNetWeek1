namespace Week1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var game = new Game(new List<Level>
            { 
                new("Easy", 1, 5, 3),
                new("Medium", 1, 20, 5),
                new("Hard", 1, 50, 7),
                new("Genius", 1, 100, 10),
                new("Impossible", 1, 10000, 20)
            }, new Random());

            Console.WriteLine("-- Guess the number --");

            while (game.HasNextLevel && !game.IsGameOver)
            {
                Level level = game.StartLevel();
                Console.WriteLine($"Level: {level.Name}. Guess the number between {level.Min} and {level.Max - 1}");

                while (!level.IsOutOfAttempts && !level.hasWon)
                {
                    Console.Write($"Attempt {level.UsedAttempts + 1}: ");
                    string repsone = Console.ReadLine();

                    if (!int.TryParse(repsone, out int guess) || !level.IsInRange(guess)){
                        Console.WriteLine($"Invalid input. Make sure to provide a number between {level.Min} and {level.Max - 1}");
                        continue;
                    }

                    GuessResult result = level.Guess(guess);

                    Console.WriteLine(result switch
                    {
                        GuessResult.TooLow => "Too low.",
                        GuessResult.TooHigh => "Too high.",
                        GuessResult.Correct => "Correct! Let's level up.",
                        GuessResult.GameOver => $"Game over! The correct number was {level.randomNumber}",
                        _ => "Something went wrong while processing your attempt"
                    });
                }

 
                game.FinishLevel();
                if (!game.IsGameOver)
                {
                    Console.WriteLine($"Your score after the last level is: {game.Score}");
                }
            }

            Console.WriteLine($"End of the game. Your total score is: {game.Score}");
            Console.Write("Press enter to close the window");
            Console.ReadLine();

        }
    }
}
