
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Problem 3: Simple Shopping Cart ===\n");
        
        List<string> itemNames = new List<string>();
        List<double> itemPrices = new List<double>();
        
        Console.WriteLine("Enter items for your shopping cart.");
        Console.WriteLine("Type 'done' as the item name when finished.\n");
        
        while (true)
        {
            Console.Write("Item name: ");
            string itemName = Console.ReadLine();
            
            if (itemName.ToLower() == "done")
            {
                break;
            }
            
            Console.Write("Item price: ");
            double itemPrice = double.Parse(Console.ReadLine());
            
            itemNames.Add(itemName);
            itemPrices.Add(itemPrice);
            
            Console.WriteLine();
        }
        
        if (itemNames.Count == 0)
        {
            Console.WriteLine("\nNo items in cart.");
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
            return;
        }
        
        double totalCost = CalculateTotal(itemPrices);
        double mostExpensive = FindMostExpensive(itemPrices);
        double cheapest = FindCheapest(itemPrices);
        
        Console.WriteLine("\n--- Shopping Cart Summary ---");
        Console.WriteLine($"Total items: {itemNames.Count}");
        Console.WriteLine($"Total cost: ${totalCost:F2}");
        Console.WriteLine($"Most expensive item: ${mostExpensive:F2}");
        Console.WriteLine($"Cheapest item: ${cheapest:F2}");
        
        if (totalCost > 10000)
        {
            double discountAmount = totalCost * 0.05;
            double finalCost = totalCost - discountAmount;
            Console.WriteLine($"\nDiscount applied (5%): -${discountAmount:F2}");
            Console.WriteLine($"Final cost after discount: ${finalCost:F2}");
        }
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
    
    static double CalculateTotal(List<double> prices)
    {
        double sum = 0;
        for (int i = 0; i < prices.Count; i++)
        {
            sum += prices[i];
        }
        return sum;
    }
    
    static double FindMostExpensive(List<double> prices)
    {
        double max = prices[0];
        for (int i = 1; i < prices.Count; i++)
        {
            if (prices[i] > max)
            {
                max = prices[i];
            }
        }
        return max;
    }
    
    static double FindCheapest(List<double> prices)
    {
        double min = prices[0];
        for (int i = 1; i < prices.Count; i++)
        {
            if (prices[i] < min)
            {
                min = prices[i];
            }
        }
        return min;
    }
}
