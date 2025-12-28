namespace Armstrong
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 3A3
            Console.Write("Enter a Number:");
            string number = Console.ReadLine();         //get input in string format
            int length = number.Length;                 //find length of number
            int validate = 0;                           //initialize validate variable
            int validate1 = 0;                          //initialize validate1 variable
            for (int i = 0; i < length; i++)            //loop through each digit
            {
                int digit = int.Parse(number[i].ToString());    //convert each character to integer
                int power = 1;                                  //initialize power variable
                for (int j = 0; j < length; j++)                //loop to calculate power
                {
                    power = power * digit;                      //calculate power
                    validate = power;                           //assign power to validate
                }
                validate1 += validate;                          //sum up the powers
                Console.WriteLine("Power of " + digit + " is " + power);    //print power of each digit
            }
            if (validate1 == int.Parse(number))             //check if sum of powers equals original number
            {
                Console.WriteLine(number + " is an Armstrong Number"); //print if it is an Armstrong number 
            }
            else
            {
                Console.WriteLine(number + " is not an Armstrong Number"); //print if it is not an Armstrong number
            }

            Console.ReadKey();      //hold console
            #endregion
        }
    }
}
