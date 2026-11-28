using System;

Console.WriteLine("=== Celsius to Fahrenheit Converter ===");
Console.Write("Enter temperature in Celsius: ");

if (double.TryParse(Console.ReadLine(), out double celsius))
{
    double fahrenheit = ConvertCelsiusToFahrenheit(celsius);
    Console.WriteLine($"{celsius}°C = {fahrenheit:F2}°F");
}
else
{
    Console.WriteLine("Error: Please enter a valid numeric value.");
}

// Reusable method to handle the conversion
static double ConvertCelsiusToFahrenheit(double celsius)
{
    return (celsius * 9.0 / 5.0) + 32.0;
}
