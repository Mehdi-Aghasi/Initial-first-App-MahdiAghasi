
using System.Drawing;

Console.WriteLine("----------------------------Welcome to the number guessing game.----------------------------\n\n");
int number = 8;
bool isGameRunning = true;
Console.Write("Guess a number between 1 and 10 : ");
int guess=int.Parse(Console.ReadLine());

while (isGameRunning)
{
    for (int i = 1; i < 5; i++)
    {

        if (guess == number)
        {
            Console.ForegroundColor =ConsoleColor.Green;
            Console.WriteLine("\n\n\tWell done, good boy\n\n");
            Console.ResetColor();
            isGameRunning=false;
            break;
        }
        else
        {
            Console.WriteLine("Your guess is incorrect, try again.");
            Console.Write($"What is your {i + 1} guess?");
            guess = int.Parse(Console.ReadLine());

        }
    }
    if (isGameRunning)
    {
        Console.ForegroundColor=ConsoleColor.Red;
        Console.WriteLine("\n\nYou lost. The integer was 8\n\n");
        Console.ResetColor();
        isGameRunning=false;
       
    }
}
