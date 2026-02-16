/**
 * Class Name: MenuHandler
 * Purpose: Manages user interaction and menu options in the console application.
 * Coder: Youssef Rajeh, Abdul Marouf
 * Date: July 15th, 2025
 */

using System;

namespace YR_AM_GlobalEconomyReportGenerator
{
    public static class MenuHandler
    {
        /* Method Name: DisplayMainMenu
         * Purpose: Displays the interactive console menu and processes user commands.
         * Accepts: None
         * Returns: void
         */
        public static void DisplayMainMenu()
        {
            while (true)
            {
                Console.WriteLine("\n\t\t\tWorld Economic Data");
                Console.WriteLine("\t\t\t===================");
                Console.WriteLine();
                Console.WriteLine($"'Y' to adjust the range of years (currently {DataLoader.StartYear} to {DataLoader.EndYear})");
                Console.WriteLine("'R' to print a regional summary");
                Console.WriteLine("'M' to print a specific metric for all regions");
                Console.WriteLine("'X' to exit the program");
                Console.Write("Your selection: ");

                string? input = Console.ReadLine();
                if (input == null)
                {
                    Console.WriteLine("\nAll done!");
                    return;
                }

                string choice = input.ToUpper();

                switch (choice)
                {
                    case "Y":
                        SetYearRange();
                        break;
                    case "R":
                        ReportGenerator.GenerateRegionalReport();
                        break;
                    case "M":
                        ReportGenerator.GenerateMetricReport();
                        break;
                    case "X":
                        Console.WriteLine("\nAll done!");
                        return;
                    default:
                        Console.WriteLine("Invalid selection. Please try again.");
                        break;
                }
            }
        }

        /* Method Name: SetYearRange
         * Purpose: Prompts the user to set new start and end years for report generation.
         * Accepts: None
         * Returns: void
         */
        public static void SetYearRange()
        {
            Console.WriteLine();

            int newStartYear = GetValidYear("Starting year (1970 to 2021): ", 1970, 2021);
            int maxEndYear = Math.Min(2021, newStartYear + 4);
            int newEndYear = GetValidYear($"Ending year ({newStartYear} to {maxEndYear}): ", newStartYear, maxEndYear);

            DataLoader.StartYear = newStartYear;
            DataLoader.EndYear = newEndYear;

            DataLoader.SavePreferences();
        }

        /* Method Name: GetValidYear
         * Purpose: Validates and returns a year input from the user within a specified range.
         * Accepts: prompt message, min year, max year
         * Returns: int (valid year)
         */
        public static int GetValidYear(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    Environment.Exit(0);
                }

                if (!string.IsNullOrEmpty(input) && int.TryParse(input, out int year))
                {
                    if (year >= min && year <= max)
                    {
                        return year;
                    }
                }

                if (prompt.Contains("Ending year"))
                {
                    Console.WriteLine($"ERROR: Ending year must be an integer between {min} and {max}.");
                }
                else
                {
                    Console.WriteLine($"ERROR: Starting year must be an integer between {min} and {max}.");
                }
            }
        }

        /* Method Name: GetValidSelection
         * Purpose: Validates a numeric selection input (e.g. region or metric selection).
         * Accepts: prompt message, min value, max value
         * Returns: int (valid selection)
         */
        public static int GetValidSelection(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    Environment.Exit(0);
                }

                if (!string.IsNullOrEmpty(input) && int.TryParse(input, out int selection))
                {
                    if (selection >= min && selection <= max)
                    {
                        return selection;
                    }
                }

                Console.WriteLine($"ERROR: Selection must be an integer between {min} and {max}.");
            }
        }
    }
}
