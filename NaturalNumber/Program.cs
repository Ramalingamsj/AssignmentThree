namespace NaturalNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 3A1
            Console.Write("Enter a Number:");
            sbyte limit5 = sbyte.Parse(Console.ReadLine());     //get input
            int sum = 0;
            for (int i = 1; i <= limit5; i++)                   //loop to find n terms of square
            {
                Console.WriteLine("Square of " + i + " = " + i * i);    //print Square of each number
                sum += i * i;                                   //calculate sum upto the user input
            }
            Console.Write("Sum of square is " + sum);           //print sum of n square number
            #endregion
        }
    }
}
