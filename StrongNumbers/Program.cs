namespace StrongNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 3A11
            Console.Write("Enter From number: ");
            int from = int.Parse(Console.ReadLine());
                                                                    //get input
            Console.Write("Enter To number: ");
            int to = int.Parse(Console.ReadLine());
            for (int i = from; i <= to; i++)                        //loop from from to to
            {
                int sum = 0;                                        //initialize sum variable
                int temp = i;                                       //initialize temp variable

                while (temp > 0)                                    //loop until temp is greater than 0
                {
                    int digit = temp % 10;                          //get last digit

                    int factorial = 1;                              //initialize factorial variable
                    for (int j = 1; j <= digit; j++)                //loop from 1 to digit
                    {
                        factorial *= j;                             //calculate factorial
                    }

                    sum += factorial;                               //add factorial to sum
                    temp = temp / 10;                               //remove last digit
                }

                if (sum == i)
                {
                    Console.WriteLine(i + " is a Strong Number");
                }
            }

            Console.ReadKey();

            #endregion

        }
    }
}
