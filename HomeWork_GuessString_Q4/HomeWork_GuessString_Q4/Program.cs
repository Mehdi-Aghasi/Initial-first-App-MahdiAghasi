
Console.WriteLine("-------------------------------------------Welcome to the word guessing game-------------------------------------------");
string secretWord = "csharp";
string userguess = "";
int countGuess = 0;
bool isGameRunning=true;

Console.Write("Please guess a word: ");
userguess = Console.ReadLine();

while (isGameRunning)
{
    countGuess++;
    if (userguess != secretWord)
    {
        Console.WriteLine("You guessed wrong. Try again.");
        Console.Write($"Try again for the {countGuess + 1} time: ");
        userguess = Console.ReadLine();
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n\n\tWell done, you guessed it right.");
        Console.WriteLine($"\tNumber of repetitions:{countGuess}\n\n");
        Console.ResetColor();
        isGameRunning = false;
    }

}



