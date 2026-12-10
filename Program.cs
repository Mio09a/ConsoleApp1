using System.Diagnostics;
using System.Net.Security;
using System.Runtime.InteropServices;

//if (6 >= 3)

//{
   // Console.WriteLine("Hello, World!");
//}

//Console.ReadLine();


//Console.WriteLine("Hello what is you username?");
//string name = Console.ReadLine();
//if (name == "Kalleanka")
//{
//    Console.WriteLine("Welcome!");
//}
//else
//{
  //  Console.WriteLine("Not welcome");
//}
//Console.ReadLine();



//Console.WriteLine("Hello what is you username?");
//string name = Console.ReadLine();
//Console.WriteLine("What is your password");
//string code = Console.ReadLine();
//if (name == "Kalleanka" && code == "mio123")

//{
 //   Console.WriteLine("Welcome!");
//}
//else
//{
//    Console.WriteLine("Not welcome");
//}
//Console.ReadLine();



//int a = 0;

//while (a < 32)
//{
 //  Console.WriteLine("Hej varlden"); 
  //  a++;
//}

//string password = "";

//while (password != "12345")
//{
//    Console.WriteLine("Enter your password:");
//    password = Console.ReadLine();
//}

//Console.WriteLine("Welcome!");

//Console.WriteLine("Skriv in ett tal!");
//string text = Console.ReadLine();
//if (int.TryParse (text,out int tal))
//{
 // int resultat = tal * 2;
 // Console.WriteLine(resultat);
//}
//else
//{
//  Console.WriteLine("ogiltigt tal");
//}
//Console.ReadLine();

//Console.WriteLine("Skriv in ett tal!");
//string text = Console.ReadLine();

//if (int.TryParse(text, out int tal))
//{
//int resultat = tal * 2;
//Console.WriteLine(resultat);
//}
//else
//{
// Console.WriteLine("det där är inte en siffra!");
//}
//Console.ReadLine();

// int a = 0;

// while (a < 5)
// {
//   Console.WriteLine("Skriv in ett tal!");
//   int.TryParse(Console.ReadLine(), out int tal);
//   if (tal > 5)
//   {
//   Console.WriteLine("högre än 5!");
//   }

//   a++;
// }

// string input;

// while (!int.TryParse(input = Console.ReadLine(), out int tal))
// {
//     Console.WriteLine("Skriv in ett giltigt heltal:");
// }

int rättTal = 7;
int gissning = 0;

while (gissning != rättTal)
{
    Console.WriteLine("Gissa ett tal mellan 1 och 10:");

    if (!int.TryParse(Console.ReadLine(), out gissning))
    {
     Console.WriteLine("Du måste skriva ett heltal!");
    }
    else if (gissning > rättTal)
    {
        Console.WriteLine("För högt!");
    }
    else if (gissning < rättTal)
    {
     Console.WriteLine("För lågt!");
  }
    else
    {
   Console.WriteLine("Rätt! Du gissade talet!");
    }
}
Console.WriteLine("Tryck Enter för att avsluta");
Console.ReadLine();




    