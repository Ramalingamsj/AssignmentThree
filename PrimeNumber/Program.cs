namespace PrimeNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 3A4
            Console.Write("Enter a Number:");           //get input
            int num = int.Parse(Console.ReadLine());    
            if (num <= 1)                               //check if number is less than or equal to 1
            {
                Console.WriteLine(num + " is not a Prime Number");  //print not a prime number
                Console.ReadKey();                                  //hold console
                return;                                             //exit
            }

            for (int i = 2; i < num; i++)                           //loop from 2 to num
            {
                if (num % i == 0)                                   //check if num is divisible by i
                {
                    Console.WriteLine(num + " is not a Prime Number");  //print not a prime number
                    break;                                              //exit loop
                }
                else
                {
                    Console.WriteLine(num + " is a Prime Number");      //print is a prime number
                    break;

                }
            }
            Console.ReadKey();                                          //hold console
            #endregion
        }
    }
}
