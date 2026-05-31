using System;
string[] choices = { "rock", "paper", "scissor" };
Random random = new Random();

while (true) { 

     Console.WriteLine("=== Rock Paper Scissors Game ===");
     Console.WriteLine("Enter your choice (rock, paper, scissor) or 'exit' to quit:");

    string userChoice= Console.ReadLine().ToLower();

    if (userChoice == "exit")
    {
        Console.WriteLine("Thanks for playing! Goodbye!");
        break;
    }

    if (userChoice != "rock" && userChoice != "paper" && userChoice != "scissor")
    {
        Console.WriteLine("Invalid choice. Please try again.");
        continue;
    }
    string computerChoice = choices[random.Next(choices.Length)];

    Console.WriteLine($"You chose: {userChoice}");
    Console.WriteLine($"Computer chose: {computerChoice}");

    if (userChoice == computerChoice)
    {
        Console.WriteLine("It's a tie!");
    }
    else if ((userChoice == "rock" && computerChoice == "scissor") ||
             (userChoice == "paper" && computerChoice == "rock") ||
             (userChoice == "scissor" && computerChoice == "paper"))
    {
        Console.WriteLine("You win!");
    }
    else
    {
        Console.WriteLine("You lose!");
    }

}