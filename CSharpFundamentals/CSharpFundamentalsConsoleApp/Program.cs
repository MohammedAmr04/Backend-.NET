using System;

namespace CSharpFundamentalsConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Define a string variable
            string hello = "hello";

            // Change console text and background colors
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.BackgroundColor = ConsoleColor.Red;

            // Print the string value
            Console.WriteLine($"1) The value of hello is: {hello}");

            // Define a boolean variable
            bool isLogin = false;
            Console.WriteLine($"2) Is user logged in? {isLogin}");

            // Print the text without a new line
            Console.Write($"3) Printing again without newline: {hello}");

            // Read user input and convert it to ASCII
            Console.WriteLine("\n\n4) Type any key to see its ASCII code:");
            int c = Console.Read(); // Reads one character and returns its ASCII value
            Console.WriteLine($"   The ASCII value of the key you pressed is: {c}");

            // Define a character variable
            char character = 'c';
            Console.WriteLine($"\n5) The character is: {character}");
            Console.WriteLine($"   The ASCII code of '{character}' is: {(int)character}");

            // Check if the character is a digit
            bool isDigit = char.IsDigit(character);
            Console.WriteLine($"\n6) Is '{character}' a digit? {isDigit}");

            // Check if the character is a letter
            Console.WriteLine($"7) Is '{character}' a letter? {char.IsLetter(character)}");

            // Reset console colors to default
            Console.ResetColor();

            // Indicate that the program finished
            Console.WriteLine("\nProgram finished successfully!");

            // Wait for user to press a key before closing
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
