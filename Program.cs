// See https://aka.ms/new-console-template for more information
using System.ComponentModel.Design;
Console.WriteLine("The following items are available:");
Console.WriteLine(" 1 - Rope");
Console.WriteLine(" 2 - Torches");
Console.WriteLine(" 3 - Climbing equipment");
Console.WriteLine(" 4 - Clean Water");
Console.WriteLine(" 5 - Machete");
Console.WriteLine(" 6 - Canoe");
Console.WriteLine(" 7 - Food Supplies");
Console.Write("What number do you want to see the price of? ");


int choiceNumber = Convert.ToInt32(Console.ReadLine());


string item = choiceNumber switch
{
     1 => "Rope",
     2 => "Torches",
     3 => "Climbing",
     4 => "Clean Water",
     5 => "Machete",
     6 => "Canoe",
     7 => "Food Supplies",
    };

int price = item switch
{
    "Rope" => 10,
    "Torches" => 16,
    "Climbing Equipment" => 24,
    "Clean Water" => 2,
    "Machete" => 20,
    "Canoe" => 200,
    "Food Supplies" => 2,
};

Console.Write("What is your name? ");
string userName = Console.ReadLine();

if (userName == "rell") price /= 2;

Console.WriteLine($"{item} costs {price} gold.");








