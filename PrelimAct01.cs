/*
 * Prelim Activity 1: Codac Logistics – Delivery & Fuel Auditor
 * Description:
 * This program collects driver information,
 * tracks 5-day fuel expenses, calculates efficiency,
 * and checks if the driver stayed within budget.
 */
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Codac Logistics: Delivery & Fuel Auditor ===\n");

        // TASK 1: DRIVER PROFILE

        Console.Write("Enter Driver's Full Name: ");   // Store driver's name (text input).
        string driverName = Console.ReadLine();

        Console.Write("Enter Weekly Fuel Budget: ");  // Use decimal for money to keep calculations accurate.
        decimal weeklyBudget = Convert.ToDecimal(Console.ReadLine());

        double totalDistance;  // Distance can have decimals, so double is appropriate.

        while (true)  // Keep asking until the distance is valid.
        {
            Console.Write("Enter Total Distance (1.0 - 5000.0 km): ");
            totalDistance = Convert.ToDouble(Console.ReadLine());

            if (totalDistance >= 1.0 && totalDistance <= 5000.0)
                break;

            Console.WriteLine("Invalid input. Please enter a value within range.\n");
        }

        // TASK 2: FUEL TRACKING

        decimal[] fuelExpenses = new decimal[5];  // Array to store 5 days of fuel expenses.

        decimal totalFuelSpent = 0m;

        for (int i = 0; i < fuelExpenses.Length; i++)  // Loop runs exactly 5 times (Day 1 to Day 5).
        {
            Console.Write($"Enter fuel expense for Day {i + 1}: ");
            fuelExpenses[i] = Convert.ToDecimal(Console.ReadLine());

            totalFuelSpent += fuelExpenses[i];   // Add each day's expense to the total.
        }

        // TASK 3: PERFORMANCE ANALYSIS

        decimal averageFuel = totalFuelSpent / fuelExpenses.Length;  // Calculate average fuel cost per day.

        double efficiency = totalDistance / (double)totalFuelSpent;  // Efficiency = distance divided by total fuel.

        string efficiencyRating;

        if (efficiency > 15)  // Determine efficiency category.
            efficiencyRating = "High Efficiency";
        else if (efficiency >= 10)
            efficiencyRating = "Standard Efficiency";
        else
            efficiencyRating = "Low Efficiency / Maintenance Required";

        bool stayedUnderBudget = totalFuelSpent <= weeklyBudget;  // Check if total fuel is within budget.

        // TASK 4: FINAL REPORT 

        Console.WriteLine("\n===== WEEKLY AUDIT REPORT =====");
        Console.WriteLine($"Driver Name: {driverName}");
        Console.WriteLine($"Total Distance: {totalDistance} km\n");

        Console.WriteLine("Fuel Expenses (5 Days):");
        for (int i = 0; i < fuelExpenses.Length; i++)
        {
            Console.WriteLine($"Day {i + 1}: {fuelExpenses[i]:F2}");
        }

        Console.WriteLine($"\nTotal Fuel Spent: {totalFuelSpent:F2}");
        Console.WriteLine($"Average Daily Fuel Expense: {averageFuel:F2}");
        Console.WriteLine($"Fuel Efficiency: {efficiency:F2} km per currency unit");
        Console.WriteLine($"Efficiency Rating: {efficiencyRating}");
        Console.WriteLine($"Stayed Within Budget: {stayedUnderBudget}");

        Console.WriteLine("\n=== End of Report ===");
    }
}
