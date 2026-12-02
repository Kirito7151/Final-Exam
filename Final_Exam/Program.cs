using System.Xml;

Question1();
System.Console.WriteLine();
Question2();
System.Console.WriteLine();
Question3();
System.Console.WriteLine();
Question4();
System.Console.WriteLine();




static void Question1()
{
    System.Console.WriteLine("Good luck on the final exam!");
    System.Console.WriteLine("Remember: \"Read every question carefully.\"");
    System.Console.WriteLine("Do your best work.");
}

static void Question2()
{
    string movieTitle = "Space Quest";
    int year = 2024;
    double rating = 4.5;
    bool isAvailable = false;

    System.Console.WriteLine("Title: " + movieTitle);
    System.Console.WriteLine("Year: " + year);
    System.Console.WriteLine("Rating: " + rating);
    System.Console.WriteLine("Available: " + isAvailable);
}
static void Question3()
{
    System.Console.Write("What is your Name? ");
    string name = Console.ReadLine();
    System.Console.Write("What is your favorite number? ");
    int num = Convert.ToInt32(Console.ReadLine());
    int numbd = num * 2;
    System.Console.Write($"Hello, " + name + " ! Your favrite number Doubled is " + numbd + "."  );
}
static void Question4()
{
    System.Console.Write("How many batches of cookies did you make?");
    int batch = Convert.ToInt32(Console.ReadLine());
     System.Console.Write("How many cookies per batch?");
    int cookies = Convert.ToInt32(Console.ReadLine());
     System.Console.Write("How many students?");
    int people = Convert.ToInt32(Console.ReadLine());
    int mul = batch * cookies;
    int divide = mul / people;
    int rem = divide % mul;
    System.Console.WriteLine("Number of batches: " + batch);
}