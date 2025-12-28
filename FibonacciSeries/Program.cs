namespace FibonacciSeries
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 3A6
            Console.Write("Enter a Number: ");
            int num = int.Parse(Console.ReadLine());        //get input
            int n1 = 0;                                     //initialize first number
            int n2 = 1;                                     //initialize second number
            Console.WriteLine(n1);                          //print first number
            Console.WriteLine(n2);                          //print second number
            for (int i = 2; i < num; i++)                   //loop from 2 to num
            {
                int temp = n1 + n2;                         //calculate next number
                n1 = n2;                                    //update first number
                n2 = temp;                                  //update second number
                Console.WriteLine(n2);                      //print next number
            }
            Console.ReadKey();                              //hold console
            #endregion
        }
    }
}
