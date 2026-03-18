// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter a string:");
        string str = Console.ReadLine();
        char result = FirstNonRepeatingCharacter(str);
        Console.WriteLine(result);
    }
    public static char FirstNonRepeatingCharacter(string str)
    {
        Dictionary<char, int> charCount = new Dictionary<char, int>();
        // Count the occurrences of each character
        foreach (char c in str)
        {
            if (charCount.ContainsKey(c))
            {
                charCount[c]++;
            }
            else
            {
                charCount[c] = 1;
            }
        }
        // Find the first non-repeating character
        foreach (char c in str)
        {
            if (charCount[c] == 1)
            {
                return c;
            }
        }
        return '\0'; // Return null character if no non-repeating character is found
    }
}


