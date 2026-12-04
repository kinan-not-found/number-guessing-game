namespace NumberGuessingGame
{
    internal class Program
    {
        static int GenerateRandomNumber(int min, int max)
        {
            Random random = new();
            if (min >= max)
            {
                throw new ArgumentException("Minimum value must be less than maximum value.");
            }
            return random.Next(min, max);
        }
        static void Main(string[] args)
        {
            int randomNumber,
                userGuess,
                attempts = 0;
            Console.WriteLine("Welcome to the Number Guessing Game!");
            randomNumber = GenerateRandomNumber(1, 101);
            Console.WriteLine("Computer has selected a random number between 1 and 100. Try to guess it!");
            do
            {
                attempts++;
                do
                {
                    Console.Write("Enter your guess: ");
                } while (!int.TryParse(Console.ReadLine(), out userGuess));
                if (userGuess < randomNumber)
                {
                    Console.WriteLine("Too low!");
                }
                else if (userGuess > randomNumber)
                {
                    Console.WriteLine("Too high!");
                }
                else
                {
                    Console.WriteLine($"Congratulations! You've guessed the number {randomNumber} in {attempts} attempt{(attempts != 1 ? 's' : '.')}");
                    break;
                }
            } while(userGuess != randomNumber);

        }
    }
}
