namespace Palindrome
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 3A7
            Console.Write("Enter a number: ");
            int num = int.Parse(Console.ReadLine());        //get input
            int original = num;                             //store original number
            int reverse = 0;                                //initialize reverse variable
            while (num > 0)                                 //loop until num is greater than 0
            {
                int digit = num % 10;                       //get last digit
                reverse = reverse * 10 + digit;             //build reverse number
                num = num / 10;                             //remove last digit
            }
            if (original == reverse)                        //check if original number equals reverse number
                Console.WriteLine("Palindrome Number");
            else
                Console.WriteLine("Not a Palindrome Number");
            Console.ReadKey();                              //hold console  

            #endregion
        }
    }
}
