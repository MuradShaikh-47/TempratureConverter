namespace TempratureConverter
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Operations op = new Operations();
            int choice;
            double temp;

            do
            {
                Console.WriteLine("Choose Operation: ");
                Console.WriteLine("1.Convert to Celsius: ");
                Console.WriteLine("2.Convert to Fahrenheit: ");
                Console.WriteLine("3.Convert to Kelvin: ");
                Console.WriteLine("4.Exit");

                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter Temprature: ");
                        temp = double.Parse(Console.ReadLine());
                  
                        
                        Console.WriteLine($"Kelvin to Celsius: {double.Round(op.KelvinToCelsius(temp), 2)} degree celsius");//double.Round method to truncate the excessive floating points

                        Console.WriteLine($"Fahrenheit to Celsius: {double.Round(op.FahrenheitToCelsius(temp), 2)} degree celsius");
                        Console.WriteLine();
                        break;

                    case 2:
                        Console.WriteLine("Enter Temprature: ");
                        temp = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Kelvin to Fahrenheit: {double.Round(op.KelvinToFahrenheit(temp),2)} fahrenheit");

                        Console.WriteLine($"Celsius to Fahrenheit: {double.Round(op.CelsiusToFahrenheit(temp), 2)} fahrenheit");
                        Console.WriteLine();
                        break;

                    case 3:
                        Console.WriteLine("Enter Temprature: ");
                        temp = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Celsius to Kelvin: {double.Round(op.CelsiusToKelvin(temp), 2)} kelvin");

                        Console.WriteLine($"Fahrenheit to Kelvin: {double.Round(op.FahrenheitToKelvin(temp), 2)} kelvin");
                        Console.WriteLine();
                        break;

                    case 4:
                        Console.WriteLine("Operation Cancelled...!");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice...");
                        break;

                }
            } while (choice != 4);
        }
    }
}
