namespace AlphabetPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 3A10
            string[] a1 = { "B", "C", "D" };        //arrays to hold letters
            string[] a2 = { "A", "B", "C" };        
            Console.WriteLine("A");                 //print first line
            for (int i = 0; i < a1.Length; i++)     //loop through arrays
            {
                Console.Write("A");                 //print first A
                for (int j = 0; j <= i; j++)        //loop to print letters from a1
                {
                    Console.Write(a1[j]);           //print letters from a1
                }
                for (int k = 0; k <= i; k++)        //loop to print letters from a2
                {
                    Console.Write(a2[k]);           //print letters from a2
                }
                Console.WriteLine();
            }

            Console.ReadKey();
            #endregion

        }
    }
}
