
using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("   C# Assessment - Problem Launcher");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine("Choose a problem to run:");
            Console.WriteLine();
            Console.WriteLine("  1. Student Score Checker");
            Console.WriteLine("  2. Word Counter");
            Console.WriteLine("  3. Simple Shopping Cart");
            Console.WriteLine("  4. Exit");
            Console.WriteLine();
            Console.Write("Enter your choice (1-4): ");
            
            string choice = Console.ReadLine();
            
            if (choice == "4")
            {
                Console.WriteLine();
                Console.WriteLine("Goodbye!");
                break;
            }
            
            Console.WriteLine();
            
            string projectPath = "";
            
            if (choice == "1")
            {
                projectPath = "../Problem1_StudentScores/Problem1_StudentScores.csproj";
            }
            else if (choice == "2")
            {
                projectPath = "../Problem2_WordCounter/Problem2_WordCounter.csproj";
            }
            else if (choice == "3")
            {
                projectPath = "../Problem3_ShoppingCart/Problem3_ShoppingCart.csproj";
            }
            else
            {
                Console.WriteLine("Invalid choice! Press any key to try again...");
                Console.ReadKey();
                continue;
            }
            
            RunProject(projectPath);
            
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
        }
    }
    
    static void RunProject(string projectPath)
    {
        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = "run --project " + projectPath,
            UseShellExecute = false
        };
        
        Process process = Process.Start(startInfo);
        process.WaitForExit();
    }
}
