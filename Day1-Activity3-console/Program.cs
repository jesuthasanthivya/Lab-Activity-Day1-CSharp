namespace Day1_Activity3_console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a Temperature in Celsius: ");
            string TemperatureCelsius=Console.ReadLine();
            double Celsius=double.Parse(TemperatureCelsius);

            double fahrenheit = (Celsius * 9 / 5) + 32;
            Console.WriteLine($"{Celsius} °C is equal to {fahrenheit}°F");
        }
    }
}
