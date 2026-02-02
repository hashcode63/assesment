
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Problem 2: Word Counter ===\n");
        
        Console.Write("Enter a sentence: ");
        string sentence = Console.ReadLine();
        
        Dictionary<string, int> wordCounts = CountWords(sentence);
        
        Console.WriteLine("\n--- Word Count Results ---");
        foreach (var pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key} → {pair.Value}");
        }
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
    
    static Dictionary<string, int> CountWords(string text)
    {
        Dictionary<string, int> counts = new Dictionary<string, int>();
        
        text = text.Replace(".", "");
        text = text.Replace(",", "");
        text = text.Replace("!", "");
        text = text.Replace("?", "");
        
        string lowerText = text.ToLower();
        string[] words = lowerText.Split(' ');
        
        for (int i = 0; i < words.Length; i++)
        {
            string word = words[i];
            
            if (word.Length > 0)
            {
                if (counts.ContainsKey(word))
                {
                    counts[word] = counts[word] + 1;
                }
                else
                {
                    counts[word] = 1;
                }
            }
        }
        
        return counts;
    }
}
