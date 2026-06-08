int guessed_number;

Random random = new Random();
int real_number= random.Next(1,11);


Console.WriteLine("Welcome to the number guessing game \n Guess a number between 1 and 10");

int i =0;
while (i < 5) 
{
    i++;

    Console.Write("Guess the number ");
    guessed_number = Convert.ToInt32(Console.ReadLine());

    if (guessed_number > real_number)
    {
        Console.WriteLine ("Your guess is higher");
    } else if (guessed_number < real_number)
    {
        Console.WriteLine ("Your guess is lower");
    } else
    {
        Console.WriteLine("Correct guess, you win!");
        break;
    }
}
Console.WriteLine("Game over");
Thread.Sleep(3000);
Console.Clear();