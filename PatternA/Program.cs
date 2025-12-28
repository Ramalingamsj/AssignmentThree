namespace PatternA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 3A12
            for (int i = 0; i <= 8; i++)        //outer loop for rows
            {
                for (int j = 0; j <= 5; j++)   //inner loop for columns
                {
                    if (i == 0 && j > 0 && j < 5)   //top horizontal line (*)
                    {
                        Console.Write("*");
                    }
                    else if (i == 3)                //Middle horizontal line(*)
                    {
                        Console.Write("*");
                    }
                    else if ((j == 0 || j == 5) && i != 0)  //vertical lines (*)
                    {
                        Console.Write("*");
                    }

                    else
                    {
                        Console.Write(" ");                 //spaces
                    }
                }
                Console.WriteLine();
            }
            Console.ReadKey();
            #endregion

        }
    }
}
