namespace DiamondPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Diamond Pattern
            Console.Write("Enter a Number:");
            sbyte limit1 = sbyte.Parse(Console.ReadLine());  //get input
            for (int i = 1; i <= limit1; i++)                //loop for upper half
            {
                for (int j = limit1; j > i; j--)             //loop for space
                {
                    Console.Write(" ");
                }
                for (int k = 1; k <= i; k++)                //loop for star
                {
                    Console.Write(" *");
                }
                Console.WriteLine();

            }
            for (int h = 1; h <= limit1; h++)               //loop for lower half
            {
                for (int k = 1; k <= h; k++)                //loop for space
                {
                    Console.Write(" ");
                }
                for (int j = limit1; j >= h; j--)           //loop for star
                {
                    Console.Write("* ");
                }

                Console.WriteLine();

            }
            Console.ReadKey();                              //hold console
            #endregion
        }
    }
}
