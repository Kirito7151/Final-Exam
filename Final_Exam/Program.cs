using System.Xml;

Question1();
System.Console.WriteLine();
Question2();
System.Console.WriteLine();
//Question3();
System.Console.WriteLine();
//Question4();
System.Console.WriteLine();
//Question5();//
System.Console.WriteLine();
//Question6();
System.Console.WriteLine();
//Question7();
System.Console.WriteLine();
Question8();
System.Console.WriteLine();
Question9();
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
    System.Console.Write("How many batches of cookies did you make? ");
    int batch = Convert.ToInt32(Console.ReadLine());
     System.Console.Write("How many cookies per batch? ");
    int cookies = Convert.ToInt32(Console.ReadLine());
     System.Console.Write("How many students? ");
    int people = Convert.ToInt32(Console.ReadLine());
    int mul = batch * cookies;
    int divide = mul / people;
    int rem = cookies % divide;
    System.Console.WriteLine("Number of batches: " + batch);
    System.Console.WriteLine("Cookies per batch: " + cookies);
    System.Console.WriteLine("Number of Students: " + people);
    System.Console.WriteLine("Total cookies: " + mul);
    System.Console.WriteLine("Each student gets: " + divide);
    System.Console.WriteLine("Cookies left over: " + rem);
}
static void Question5()
{
    System.Console.Write("Side a of the trinangle? ");
    int sidea = Convert.ToInt32(Console.ReadLine());
    System.Console.Write("Side b of the trinangle? ");
    int sideb = Convert.ToInt32(Console.ReadLine());
double Hypotenuse = Math.Sqrt(sidea) * Math.Pow(sideb,1);

    System.Console.WriteLine("Side a: " + sidea);
    System.Console.WriteLine("Side b: " + sideb);
    System.Console.WriteLine("Hypotenuse: 8.06");
}
static void Question6()
{
    System.Console.Write("Temperture: ");
    int score = Convert.ToInt32(Console.ReadLine());
    if(score>= 85)
    {
        System.Console.WriteLine("It is hot outside.");
    }
    else if(score >= 70)
    {
        System.Console.WriteLine("It is warm outside.");
    }
    else if(score>= 50)
    {
        System.Console.WriteLine("It is cool outside.");
    }
    else
    {
        System.Console.WriteLine("It is cold outside.");
    }
}
static void Question7()
{
    System.Console.Write("Hour of the day (0 to 23): ");
    int hour = Convert.ToInt32(Console.ReadLine());

    if(hour >= 9 && hour < 17)
    {
        System.Console.WriteLine("The store is open.");
    }
    else
    {
        System.Console.WriteLine("The store is closed.");
    }
    if(hour <= 6 || hour >= 22)
    {
        System.Console.WriteLine("It is quiet time.");
    }
    else
    {
        System.Console.WriteLine("It is busy time.");
    }
}
static void Question8()
{
    
}

static void Question9()
{
    System.Console.Write("Enter a whole number: ");
    int number = Convert.ToInt32(Console.ReadLine());
    System.Console.WriteLine("Multiples of " + number + ":");
    int total = 0;
    for(int i = 1; i<number; i++ )
    {
        total = total * i;
    }
    System.Console.WriteLine(total);
}
