
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Problem 1: Student Score Checker ===\n");
        
        Console.Write("How many students are there? ");
        int studentCount = int.Parse(Console.ReadLine());
        
        double[] scores = new double[studentCount];
        
        for (int i = 0; i < studentCount; i++)
        {
            double score;
            while (true)
            {
                Console.Write($"Enter score for student {i + 1}: ");
                score = double.Parse(Console.ReadLine());
                
                if (score >= 0 && score <= 100)
                {
                    break;
                }
                
                Console.WriteLine("Invalid score! Please enter a number between 0 and 100.");
            }
            scores[i] = score;
        }
        
        double highest = scores[0];
        double lowest = scores[0];
        double total = 0;
        int passCount = 0;
        int failCount = 0;
        
        for (int i = 0; i < scores.Length; i++)
        {
            double currentScore = scores[i];
            
            if (currentScore > highest)
            {
                highest = currentScore;
            }
            
            if (currentScore < lowest)
            {
                lowest = currentScore;
            }
            
            total += currentScore;
            
            if (currentScore >= 50)
            {
                passCount++;
            }
            else
            {
                failCount++;
            }
        }
        
        double average = total / studentCount;
        
        Console.WriteLine("\n--- Results ---");
        Console.WriteLine($"Highest score: {highest}");
        Console.WriteLine($"Lowest score: {lowest}");
        Console.WriteLine($"Average score: {average:F2}");
        Console.WriteLine($"Students passed: {passCount}");
        Console.WriteLine($"Students failed: {failCount}");
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
