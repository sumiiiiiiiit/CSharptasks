class Looping
{
    public void loop(int n)
    {
        int sum=0; 
        for (int i = 1; i <= n; i++)
        {
           
            sum = sum + i;
        }
      Console.WriteLine(sum);
       
      for (int i = 1; i <= 20; i++)
      {
          if (i % 4 == 0)
              continue;   

          if (i == 15)
              break;     

          Console.WriteLine(i);
      }
      //array
      int[] numbers = { 5, 10, 15, 20, 25 };
      int summ = 0;

      foreach (int num in numbers)
      {
          summ += num;
      }

      Console.WriteLine("Sum = " + summ);


    }
}