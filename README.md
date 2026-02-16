# Global Economy Report Generator

A C# console application that generates structured economic reports from XML data using DOM and XPath.

This project allows users to explore world economic indicators by region or by metric within a customizable year range.

---

## Features

- Generate regional economic summaries
- Generate metric comparisons across all regions
- Adjustable year range (saved to preferences.xml)
- XML DOM for structured data loading
- XPath for efficient data querying
- Exception handling for IO, XML, and XPath errors

---

## Technologies

- C#
- .NET Console Application
- XML DOM
- XPath Navigation

---

## How It Works

- Economic data is loaded from `global_economies.xml`
- User preferences (year range) are stored in `preferences.xml`
- Reports are generated dynamically using XPath queries
- Results are formatted into structured console tables

---

## How to Run

1. Open the solution in Visual Studio
2. Ensure `global_economies.xml` exists in the project directory
3. Run the application
4. Choose from:
   - Regional summary
   - Metric comparison
   - Adjust year range
