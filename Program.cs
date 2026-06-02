using System;

namespace UnitConverter
{
    // Project 4 — Unit Converter
    // Goal: write your own METHODS (functions) with parameters and a return value,
    //       and use a 'switch expression' that returns a result directly.
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Unit Converter ===");
            Console.WriteLine("1) Celsius -> Fahrenheit");
            Console.WriteLine("2) Fahrenheit -> Celsius");
            Console.WriteLine("3) Kilometers -> Miles");
            Console.WriteLine("4) Miles -> Kilometers");
            Console.Write("Choose an option (1-4): ");
            string choice = Console.ReadLine() ?? "";

            Console.Write("Enter the value: ");
            double value = double.Parse(Console.ReadLine() ?? "0");

            // A 'switch expression' RETURNS a value (note the => arrows and the final ;).
            string result = choice switch
            {
                "1" => $"{value} C = {CelsiusToFahrenheit(value)} F",
                "2" => $"{value} F = {FahrenheitToCelsius(value)} C",
                "3" => $"{value} km = {KmToMiles(value)} miles",
                "4" => $"{value} miles = {MilesToKm(value)} km",
                _   => "Invalid option."   // '_' means "anything else" (the default)
            };

            Console.WriteLine(result);
        }

        // Each conversion is its own method: a number goes in, a number comes out.
        // "=> expression" is a short way to write a method with a single return value.
        static double CelsiusToFahrenheit(double c) => c * 9 / 5 + 32;
        static double FahrenheitToCelsius(double f) => (f - 32) * 5 / 9;
        static double KmToMiles(double km) => km * 0.621371;
        static double MilesToKm(double miles) => miles / 0.621371;
    }
}
