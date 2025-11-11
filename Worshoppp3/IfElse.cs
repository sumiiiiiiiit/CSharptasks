class IfElse
{
    public void Check(int age)
    {
        string username = null;
        if (age < 13)
        {
            Console.WriteLine(" is child");
        }
        else if (age >= 13 && age <= 19)
        {
            Console.WriteLine(" is teenager");
        }
        else
        {
            Console.WriteLine(" is adult");
        }
    }
}