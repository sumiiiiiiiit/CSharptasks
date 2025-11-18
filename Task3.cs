namespace Workshop4;
public class ParameterDemo
{
    public void Increase(ref int num)
    {
        num = num + 10;
    }
       public void GetFullName(out string fullname)
       {
           fullname = "Sumit Adhikari";
           
       }
    public int SumAll(params int[] numbers)
        {
            int sum = 0;
    
            foreach (int n in numbers)
            {
                sum += n;
            }
    
            return sum;
        }
       
}