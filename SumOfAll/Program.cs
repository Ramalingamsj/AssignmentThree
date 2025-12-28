namespace SumOfAll
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 3A8
            int count = 0;                      //initialize count variable
            int sum = 0;                        //initialize sum variable
            for (int i = 100; i <= 200; i++)    //loop from 100 to 200
            {
                if (i % 9 == 0)                 //check if i is divisible by 9
                {
                    Console.Write(i + " ");     //print the number
                    count++;                    //increment count
                    sum += i;                   //add to sum
                }
            }
            Console.WriteLine();
            Console.WriteLine("Count of numbers divisible by 9: " + count); //print count
            Console.WriteLine("Sum of numbers divisible by 9: " + sum);     //print sum
            Console.ReadKey();
            #endregion
        }
    }
}
