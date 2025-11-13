namespace TempratureConverter
{
    internal class Operations
    {
        //converts temprature in celsius to kelvin.
        public double CelsiusToKelvin(double celsius) => celsius + 273.15;

        //Converts temprature in kelvin to celsius
        public double KelvinToCelsius(double kelvin) => kelvin - 273.15;

        //Converts temprature in celsius to fahrenheit
        public double CelsiusToFahrenheit(double celsius) => ((celsius * 9.0 / 5.0) + 32);

        //Converts temprature in fahrenheit to celsius
        public double FahrenheitToCelsius(double fahrenheit) => ((fahrenheit - 32) * (5.0/9.0));

        //Converts temprature in fahrenheit to kelvin
        public double FahrenheitToKelvin(double fahrenheit) => FahrenheitToCelsius(fahrenheit) + 273.15;

        //Converts temprature in Kelvin to farhenheit
        public double KelvinToFahrenheit(double kelvin) => ((kelvin - 273.15) * (9.0 / 5.0) + 32);


    }
}
