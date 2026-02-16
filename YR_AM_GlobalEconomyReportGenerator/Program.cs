/*
 * Global Economy Report Generator
 * INFO3138 Programming with Declarative Languages - The Second Project
 * 
 * This C# console application generates economic reports from XML data using DOM and XPath.
 * Features include regional summaries, metric comparisons, and user-customizable year ranges.
 * 
 * Author: Youssef Rajeh25, Abdul Marouf
 * Date: July 15th, 2025
 *  
 * Requirements implemented:
 * - XML DOM for data loading and preferences storage
 * - XPath for data retrieval and navigation
 * - Exception handling for IO, XML, and XPath errors
 * - User input validation and formatted report generation
 */

using System;
using System.IO;
using System.Xml;
using System.Xml.XPath;

#nullable enable

namespace YR_AM_GlobalEconomyReportGenerator
{
    /**
     * Class Name: Program
     * Purpose: Main entry point of the application. Initializes data, loads preferences, and launches the menu.
     * Coder: Youssef Rajeh
     * Date: July 15th, 2025
     */
    class Program
    {
        /* Method Name: Main
         * Purpose: Entry method that starts the application, handles data loading, and manages error reporting.
         * Accepts: None
         * Returns: void
         */
        static void Main()
        {
            try
            {
                DataLoader.LoadXMLData();
                DataLoader.LoadPreferences();
                MenuHandler.DisplayMainMenu();
            }
            catch (IOException ex)
            {
                Console.WriteLine("═══════════════════════════════════════");
                Console.WriteLine("           FILE ACCESS ERROR");
                Console.WriteLine("═══════════════════════════════════════");
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine();
                Console.WriteLine("Please ensure:");
                Console.WriteLine("• The 'global_economies.xml' file exists in the program directory");
                Console.WriteLine("• You have permission to read the file");
                Console.WriteLine("• The file is not corrupted or locked by another program");
                Console.WriteLine();
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
            catch (XmlException ex)
            {
                Console.WriteLine("═══════════════════════════════════════");
                Console.WriteLine("           XML FORMAT ERROR");
                Console.WriteLine("═══════════════════════════════════════");
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine();
                Console.WriteLine("The XML file appears to be corrupted or invalid.");
                Console.WriteLine("Please ensure you're using the original 'global_economies.xml' file.");
                Console.WriteLine();
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
            catch (XPathException ex)
            {
                Console.WriteLine("═══════════════════════════════════════");
                Console.WriteLine("           DATA ACCESS ERROR");
                Console.WriteLine("═══════════════════════════════════════");
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine();
                Console.WriteLine("Unable to navigate the XML data structure.");
                Console.WriteLine("The file format may have changed or be incompatible.");
                Console.WriteLine();
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }
    }
}
