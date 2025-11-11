
class Calculator
{
    public int Add(int a , int b)
    {
        Console.WriteLine(a+b);
        return a + b;
    }
    public int Substract(int a , int b)
    {
        Console.WriteLine(a-b);
        return a - b;
    }
    public int Multiply(int a , int b)
    {
        Console.WriteLine(a*b);
        return a * b;
    }
    public int Divide(int a , int b)
    {
        Console.WriteLine(a*b);
        return a/b;
    }
   
}

class OddEvenFinder
{
    public void OddEven(int num)
    {
        string result = (num % 2 == 0) ? "even" : "odd";
        Console.WriteLine(result);
    }
}
