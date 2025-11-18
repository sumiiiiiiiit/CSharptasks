using System;

class Task6
{
   public void Percent()
    {
        Console.Write("Enter marks: ");
        string marksInput = Console.ReadLine();

        Console.Write("Enter total marks: ");
        string totalInput = Console.ReadLine();

        // TryParse the inputs
        if (int.TryParse(marksInput, out int marks) && 
            int.TryParse(totalInput, out int total))
        {
            // BREAKPOINT 1 → Before calculation
           // using this only will give incorrect ouput because of integer division(double percentage = marks / total * 100)
           double percentage = (double)marks / (double)total * 100;      // fixing the error

            // BREAKPOINT 2 → After calculation
            Console.WriteLine("Percentage = " + percentage);
        }
        else
        {
            Console.WriteLine("Invalid input! Please enter integers only.");
        }
    }
}