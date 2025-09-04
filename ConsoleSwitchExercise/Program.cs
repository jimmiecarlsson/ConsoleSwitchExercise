// See https://aka.ms/new-console-template for more information
using System;
using System.Diagnostics.CodeAnalysis;

int app = 2;
//1 = Assignment version of Switch, 2 = Normal Switch Statement

bool running = true;

Console.Clear();

//Assignment version of Switch
while (running == true && app == 1)
{
    Console.WriteLine("Enter a number between 1 and 15:");

    int number = 0;

    bool isValid = int.TryParse(Console.ReadLine(), out number);

    if (!isValid)
    {
        Console.WriteLine("Invalid input, please enter a valid number.");
        continue;
    }

    string result = (number, isValid) switch
    {
        ( <= 0, true) => "Zero and below",
        (1, true) => "One",
        ( >= 2 and <= 12, true) => "Bigger than two smaller then twelve",
        (13 or 14, true) => "Thirteen or Fourteen",
        (15, true) => Quit(),
        ( > 15, true) => "Too high",
        (_, _) => "Unknown"
    };



    Console.WriteLine(result);

    Console.WriteLine("Press Enter to exit");
    Console.ReadLine();
    Console.Clear();
}

//Normal Switch Statement in a method
while (running == true && app == 2)
{
    int num = 0;
    Console.WriteLine("Enter a number between 1 and 4:");

    bool isValid = int.TryParse(Console.ReadLine(), out num);

    if (!isValid)
    {
        Console.WriteLine("Invalid input, please enter a valid number.");
        continue;
    }
    else
    {
        string result = resultToText(num, isValid);
        Console.WriteLine(result);

        Console.WriteLine("Press Enter to exit");
        Console.ReadLine();
        Console.Clear();
    }

    string resultToText(int num, bool isValid) => (num, isValid) switch
    {
        ( <= 0, true) => "Zero and below",
        (1, true) => "One",
        (2, true) => "Two",
        (3, true) => "Three",
        (4, true) => Quit(),
        (_, false) => "Invalid input"
    };

    

    
}

string Quit()
{
    running = false;
    return "Quitting";
}




//End of Assignment version of Switch

