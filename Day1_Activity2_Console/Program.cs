namespace Day1_Activity2_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("First name: ");
           string firstname= Console.ReadLine();
            Console.Write("Last name: ");
            string lastname=Console.ReadLine();
            Console.Write("Favourite color: ");
            string favouritecolor=Console.ReadLine();

            Console.WriteLine($"Name: {firstname}{lastname} favourite color is: {favouritecolor} ");
        }
    }
}
