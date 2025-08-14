
int n;
int sum = 0;

while (true)
{
    Console.Write("Please Enter Number: ");
    bool isValid = int.TryParse(Console.ReadLine(), out n);

    if (!isValid || n < 1)
    {
        Console.WriteLine("Invalid input! Please enter a positive integer greater than 1.");
        continue;
    }
    else
    {
        for (int i = 1; i <= n; i += 2)
        {
            sum += i;
        }
    }
    Console.WriteLine($"\nThe sum of odd numbers between 1 and {n} is: {sum}");
    break;
}


