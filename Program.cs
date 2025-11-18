using System;
namespace Workshop4;


class Program
{
    static void Main(string[] args)
    {
        // Task 1
        // Create first object
        Student s1 = new Student();
        s1.name = "Sumit";
        s1.age = 21;
        s1.course = "Computer Science";
        
        // Create second object
        Student s2 = new Student();
        s2.name = "Neo";
        s2.age = 22;
        s2.course = "Information Technology";
        
        // Display values of first object
        Console.WriteLine("Student 1 Details:");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Course: " + s1.course);
        
        Console.WriteLine();
        
        // Display values of second object
        Console.WriteLine("Student 2 Details:");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Course: " + s2.course);
        
        
        // Print static field
        Console.WriteLine("College: " + Student.college);
        
        // Task 2
        Calculator calc = new Calculator();
        calc.PrintWelcome();
        calc.Add(1, 2);
        calc.Multiply(10);
        
        // Task 3
        ParameterDemo demo = new ParameterDemo();
        
        //  Using ref
        int num = 20;
        demo.Increase(ref num);
        Console.WriteLine("Value after Increase: " + num);
        
        // Using out 
        string fullName;
        demo.GetFullName(out fullName);
        Console.WriteLine("Full Name: " + fullName);
        
        //  Using params 
        int result = demo.SumAll(5, 10, 15, 20);
        Console.WriteLine("Sum of all numbers: " + result);
        
        // Task 4
        
        // Object using default constructor
        Player p1 = new Player();
        Console.WriteLine("Player 1 Details:");
        Console.WriteLine("Name: " + p1.playerName);
        Console.WriteLine("Level: " + p1.level);
        Console.WriteLine("Health: " + p1.health);
        Console.WriteLine();
        
        // Object using parameterized constructor
        Player p2 = new Player("Sumit", 5, 100);
        Console.WriteLine("Player 2 Details:");
        Console.WriteLine("Name: " + p2.playerName);
        Console.WriteLine("Level: " + p2.level);
        Console.WriteLine("Health: " + p2.health);
        
        //Task 5
        Console.WriteLine("Enter a day");
        string day = Console.ReadLine().Trim().ToLower();
        
        DayType type;
        
        if (day == "friday" || day == "saturday")
        {
            type = DayType.Weekend;
        }
        else
        {
            type = DayType.Weekday;
        }
        
        Console.WriteLine("It is: " + type);
        Console.WriteLine();
        
        
        Book book1 = new Book("C# Basics", "Sumit Adhikari", 499.99);
        
        // Second book using with expression (change title & price)
        Book book2 = book1 with { title = "Advanced C#", price = 699.99 };
        
        // Print first object
        Console.WriteLine("Book 1 Details:");
        Console.WriteLine(book1);
        Console.WriteLine();
        
        // Deconstruct second object
        var (title, author, price) = book2;
        
        Console.WriteLine("Book 2 (Deconstructed):");
        Console.WriteLine("Title: " + title);
        Console.WriteLine("Author: " + author);
        Console.WriteLine("Price: " + price);
        
        //Task 6
        Task6 p = new Task6();
        p.Percent();
        
        





    }
}
    
