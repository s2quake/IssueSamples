// See https://aka.ms/new-console-template for more information
using System.Globalization;

Console.WriteLine("Hello, World!");

var hex = "0123456789ABcdefABcdEfABcdEFabcDEFabCDEF";
if (hex.ToLower(CultureInfo.InvariantCulture) != hex)
{
    Console.WriteLine("The string contains uppercase letters.");
}