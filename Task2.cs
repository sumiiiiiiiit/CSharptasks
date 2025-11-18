namespace Workshop4;

public class Calculator
{
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the calculator");
    }

    public int Add(int num1, int num2)
    {
        Console.WriteLine($"Sum is {num1 + num2}");
        return num1 + num2;
    }
    public int Multiply(int num1, int num2=1) // making optional paramenter value 1
    {
        Console.WriteLine($"Multiplication  is {num1 * num2}");
        return num1 * num2;
    }
}