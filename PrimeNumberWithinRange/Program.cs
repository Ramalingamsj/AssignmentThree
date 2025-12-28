namespace PrimeNumberWithinRange
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 3A5
            Console.Write("Enter From Number:");
            int from = int.Parse(Console.ReadLine());
            Console.Write("Enter To Number:");          //get input
            int to = int.Parse(Console.ReadLine());
            int prime = 0;                              //initialize prime variable
            for (int i = from; i < to; i++)             //loop from from to to
            {
                if (i <= 1)                             //check if number is less than or equal to 1
                {
                    Console.WriteLine(i + " is a Not Prime Number");    //print not a prime number
                }
                for (int j = 2; j < i; j++)             //loop from 2 to i
                {
                    if (i % j == 0)                     //check if i is divisible by j
                    {
                        prime = 0;                      //set prime to 0
                        break;                          //exit loop
                    }
                    else if (i % j != 0)                //check if i is not divisible by j
                    {
                        prime = 1;                      //set prime to 1
                    }

                }
                if (prime == 1)                         //check if prime is 1
                {
                    Console.WriteLine(i + " is a Not Prime Number");    //print is a prime number
                }
                prime = 0;                              //reset prime to 0

            }
            Console.ReadKey();                          //hold console
            #endregion
        }
    }
}
