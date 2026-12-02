using System.Xml;

Question1();
System.Console.WriteLine();
Question2();
System.Console.WriteLine();
Question3();
System.Console.WriteLine();
Question4();
System.Console.WriteLine();
Question5();
System.Console.WriteLine();
Question6();
System.Console.WriteLine();
Question7();
System.Console.WriteLine();
Question8();
System.Console.WriteLine();
Question9();
System.Console.WriteLine();
Question10();
System.Console.WriteLine();
Question11();
System.Console.WriteLine();
Question12();
System.Console.WriteLine();
Question13();
System.Console.WriteLine();
Question14();
System.Console.WriteLine();
Question15();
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
    Console.Write("Side a: ");
    double sideA = Convert.ToDouble(Console.ReadLine());
    Console.Write("Side b: ");
    double sideB = Convert.ToDouble(Console.ReadLine());
    double hypotenuse = Math.Sqrt(Math.Pow(sideA, 2) + Math.Pow(sideB, 2));
    double roundedHypotenuse = Math.Round(hypotenuse, 2);
    Console.WriteLine("Hypotenuse: " + roundedHypotenuse);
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
    int total = 0;
    int count = 0;

    while (total < 100)
    {
     Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine());

        total += number;
         count++;
    }

        Console.WriteLine($"You reached {total} after {count} numbers.");
}

static void Question9()
{
    Console.Write("Enter a whole number: ");
    int number = int.Parse(Console.ReadLine());
    Console.WriteLine($"Multiples of {number}:");
    for (int i = 1; i <= 5; i++)
    {
        Console.WriteLine(number * i);
    }
}

static void Question10()
{
    string choice;
    do 
    {
        Console.Write("Enter a name: ");
        string name = Console.ReadLine();
        Console.WriteLine($"Hello, {name}!");
        Console.Write("Another name? (y/n): ");
        choice = Console.ReadLine();
    }while (choice?.ToLower() == "y");

    Console.WriteLine("Done!");
}

static void Question11()
{
    Console.Write("Rows: ");
    int rows = int.Parse(Console.ReadLine());
    Console.Write("Columns: ");
    int columns = int.Parse(Console.ReadLine());

    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < columns; j++)
        {
            Console.Write("#");
        }
        Console.WriteLine();
    }
}

static void Question12()
{
    {
        Console.Write("Distance in miles: ");
        double miles = Convert.ToDouble(Console.ReadLine());
        double kilometers = MilesToKilometers(miles);
        Console.WriteLine($"{miles} miles is {kilometers:F1} kilometers.");
    }
}
static double MilesToKilometers(double miles)
    {
        return miles * 1.609;
    }

static void Question13()
{
   int[] scores = new int[5];
    for (int i = 0; i < scores.Length; i++)
        {
            Console.Write($"Enter score {i + 1}: ");
            scores[i] = int.Parse(Console.ReadLine());
        }
        int highest = scores[0]; 
        for (int i = 1; i < scores.Length; i++)
        {
            if (scores[i] > highest)
            {
                highest = scores[i];
            }
        }
        Console.WriteLine($"Highest score: {highest}");
}

static void Question14()
{
    {
    Console.Write("First name: ");
    string firstName = Console.ReadLine();
    Console.Write("Last name: ");
    string lastName = Console.ReadLine();
    string initials = $"{firstName[0]}{lastName[0]}".ToUpper();
    string fullName = $"{firstName} {lastName}".ToUpper();
    int letterCount = firstName.Length + lastName.Length;
    Console.WriteLine($"Initials: {initials}");
    Console.WriteLine($"Full name: {fullName}");
    Console.WriteLine($"Letters in name: {letterCount}");
    }
}

static void Question15()
{
   string fileName = "scores.txt";

    using (StreamWriter writer = new StreamWriter(fileName))
        {
        for (int i = 1; i <= 3; i++)
        {
            Console.Write($"Score {i}: ");
            string input = Console.ReadLine();
            writer.WriteLine(input);
        }
        }
        int total = 0;
        Console.WriteLine($"Saved to {fileName}. Here is what the file contains:");

        using (StreamReader reader = new StreamReader(fileName))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine(line);
                total += int.Parse(line);
            }
        }

        Console.WriteLine($"Total: {total}");
}