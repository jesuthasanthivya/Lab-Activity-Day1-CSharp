namespace day1_Activity4_console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the first number: ");
            int number1=int.Parse(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Enter the second number:");
            int number2=int.Parse(Console.ReadLine());
            Console.WriteLine();

            int sum=number1 + number2;
            int difference=number1-number2;
            int product = number1 * number2;
            double quotient=number2/number1;
          
            Console.WriteLine($"sum:{sum}\n difference:{difference}\nproduct:{product}\nquotient:{quotient}");

        }
    }
}
