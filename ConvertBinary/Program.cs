namespace ConvertBinary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 3A9
            Console.Write("Enter a number: ");
            int num = int.Parse(Console.ReadLine());    //get input

            int binary = 0;                             //initialize binary variable
            int place = 1;                              //initialize place variable

            for (int i = num; i > 0; i = i / 2)         //loop until i is greater than 0
            {
                int rem = i % 2;                        //get remainder
                binary = binary + rem * place;          //build binary number
                place = place * 10;                     //update place value    
            }

            Console.WriteLine("Binary number: " + binary);      //print binary number
            Console.ReadKey();
            #endregion

        }
    }
}
