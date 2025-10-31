using Extensions;

namespace hometask7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 67;
            Console.WriteLine(a.IsOdd());
            Console.WriteLine(a.IsEven()); 

            string word = "azmiu321";
            Console.WriteLine(word.HasDigit()); 

            string pass = "firudinM2006";
            Console.WriteLine(pass.CheckPassword()); 

            Console.WriteLine("firudin".Capitalize()); 

            string cumle = "Asiman muellim universtet muellimlerinden qat-qat ustundur";
            Console.WriteLine(cumle.CustomSubstring(7, 7)); 
            Console.WriteLine(cumle.CustomContains("alma")); 
        }
    }
}
