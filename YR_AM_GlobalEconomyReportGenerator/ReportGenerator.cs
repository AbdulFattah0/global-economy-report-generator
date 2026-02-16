/**
 * Class Name: ReportGenerator
 * Purpose: Generates economic data reports by region or by metric using XML DOM and XPath.
 * Coder: Youssef Rajeh, Abdul Marouf
 * Date: July 15th, 2025
 */

using System;
using System.Collections.Generic;
using System.Xml.XPath;

namespace YR_AM_GlobalEconomyReportGenerator
{
    public static class ReportGenerator
    {
        /* Method Name: GenerateRegionalReport
         * Purpose: Displays a menu of regions and generates a full economic report for the selected region.
         * Accepts: None
         * Returns: void
         */
        public static void GenerateRegionalReport()
        {
            if (DataLoader.Navigator == null) return;

            try
            {
                XPathNodeIterator regions = DataLoader.Navigator.Select("//region/@rname");
                var regionNames = new List<string>();

                while (regions.MoveNext())
                {
                    if (regions.Current?.Value != null)
                        regionNames.Add(regions.Current.Value);
                }

                Console.WriteLine("\nSelect a region by number as shown below...\n");
                for (int i = 0; i < regionNames.Count; i++)
                    Console.WriteLine($"{i + 1,3}. {regionNames[i]}");

                int selection = MenuHandler.GetValidSelection("Enter a region #: ", 1, regionNames.Count);
                GenerateRegionReport(regionNames[selection - 1]);
            }
            catch (XPathException ex)
            {
                Console.WriteLine($"XPath error: {ex.Message}");
            }
        }

        /* Method Name: GenerateRegionReport
         * Purpose: Displays all economic metrics for a specific region over the selected year range.
         * Accepts: region name
         * Returns: void
         */
        public static void GenerateRegionReport(string regionName)
        {
            if (DataLoader.Navigator == null) return;

            try
            {
                Console.WriteLine($"\nEconomic Information for {regionName}");
                Console.WriteLine(new string('-', $"Economic Information for {regionName}".Length));
                Console.WriteLine();

                Console.Write($"{"Economic Metric",25}");
                for (int year = DataLoader.StartYear; year <= DataLoader.EndYear; year++)
                    Console.Write($"{year,9}");
                Console.WriteLine("\n");

                var metricLabels = new List<string>();
                var metricXPaths = new List<string>();

                AddMetricsFromLabels(metricLabels, metricXPaths);

                for (int metricIndex = 0; metricIndex < metricLabels.Count; metricIndex++)
                {
                    Console.Write($"{metricLabels[metricIndex],25}");

                    for (int year = DataLoader.StartYear; year <= DataLoader.EndYear; year++)
                    {
                        string xpath = $"//region[@rname={Utils.EscapeXPathString(regionName)}]/year[@yid='{year}']/{metricXPaths[metricIndex]}";
                        XPathNavigator? dataNode = DataLoader.Navigator.SelectSingleNode(xpath);

                        if (dataNode != null && double.TryParse(dataNode.Value, out double value))
                            Console.Write($"{value,9:F2}");
                        else
                            Console.Write($"{"-",9}");
                    }
                    Console.WriteLine();
                }
            }
            catch (XPathException ex)
            {
                Console.WriteLine($"XPath error: {ex.Message}");
            }
        }

        /* Method Name: GenerateMetricReport
         * Purpose: Displays a list of all economic metrics and generates a report for a selected metric across regions.
         * Accepts: None
         * Returns: void
         */
        public static void GenerateMetricReport()
        {
            if (DataLoader.Navigator == null) return;

            try
            {
                var metricNames = new List<string>();
                AddMetricsFromLabels(metricNames, new List<string>());

                Console.WriteLine("\nSelect a metric by number as shown below...");
                for (int i = 0; i < metricNames.Count; i++)
                    Console.WriteLine($"{i + 1,3}. {metricNames[i]}");

                int selection = MenuHandler.GetValidSelection("Enter a metric #: ", 1, metricNames.Count);
                GenerateMetricByRegionReport(metricNames[selection - 1], selection - 1);
            }
            catch (XPathException ex)
            {
                Console.WriteLine($"XPath error: {ex.Message}");
            }
        }

        /* Method Name: GenerateMetricByRegionReport
         * Purpose: Generates a table showing the selected metric over the years for all regions.
         * Accepts: metric name and index
         * Returns: void
         */
        public static void GenerateMetricByRegionReport(string metricName, int metricIndex)
        {
            if (DataLoader.Navigator == null) return;

            try
            {
                Console.WriteLine($"\n{metricName} By Region");
                Console.WriteLine(new string('-', $"{metricName} By Region".Length));
                Console.WriteLine();

                Console.Write($"{"Region",50}");
                for (int year = DataLoader.StartYear; year <= DataLoader.EndYear; year++)
                    Console.Write($"{year,9}");
                Console.WriteLine("\n");

                var metricXPaths = new List<string>();
                AddMetricsFromLabels(new List<string>(), metricXPaths);
                string selectedMetricXPath = metricXPaths[metricIndex];

                XPathNodeIterator regions = DataLoader.Navigator.Select("//region");

                while (regions.MoveNext())
                {
                    string regionName = regions.Current?.GetAttribute("rname", "") ?? "";
                    string displayName = regionName.Length > 50 ? regionName.Substring(0, 47) + "..." : regionName;
                    Console.Write($"{displayName,50}");

                    for (int year = DataLoader.StartYear; year <= DataLoader.EndYear; year++)
                    {
                        string xpath = $"//region[@rname={Utils.EscapeXPathString(regionName)}]/year[@yid='{year}']/{selectedMetricXPath}";
                        XPathNavigator? dataNode = DataLoader.Navigator.SelectSingleNode(xpath);

                        if (dataNode != null && double.TryParse(dataNode.Value, out double value))
                            Console.Write($"{value,9:F2}");
                        else
                            Console.Write($"{"-",9}");
                    }
                    Console.WriteLine();
                }
            }
            catch (XPathException ex)
            {
                Console.WriteLine($"XPath error: {ex.Message}");
            }
        }

        /* Method Name: AddMetricsFromLabels
         * Purpose: Utility method to extract metric labels and XPath paths from the <labels> section.
         * Accepts: List<string> for labels, List<string> for xpaths
         * Returns: void
         */
        private static void AddMetricsFromLabels(List<string> labels, List<string> xpaths)
        {
            var nav = DataLoader.Navigator;

            // Inflation
            var node = nav?.SelectSingleNode("//labels/inflation");
            if (node != null)
            {
                string cpi = node.GetAttribute("consumer_prices_percent", "");
                string gdp = node.GetAttribute("gdp_deflator_percent", "");
                if (!string.IsNullOrEmpty(cpi)) { labels.Add(cpi); xpaths.Add("inflation/@consumer_prices_percent"); }
                if (!string.IsNullOrEmpty(gdp)) { labels.Add(gdp); xpaths.Add("inflation/@gdp_deflator_percent"); }
            }

            // Interest
            node = nav?.SelectSingleNode("//labels/interest");
            if (node != null)
            {
                string real = node.GetAttribute("real", "");
                string lend = node.GetAttribute("lending", "");
                string depo = node.GetAttribute("deposit", "");
                if (!string.IsNullOrEmpty(real)) { labels.Add(real); xpaths.Add("interest_rates/@real"); }
                if (!string.IsNullOrEmpty(lend)) { labels.Add(lend); xpaths.Add("interest_rates/@lending"); }
                if (!string.IsNullOrEmpty(depo)) { labels.Add(depo); xpaths.Add("interest_rates/@deposit"); }
            }

            // Unemployment
            node = nav?.SelectSingleNode("//labels/unemployment");
            if (node != null)
            {
                string national = node.GetAttribute("national_estimate", "");
                string ilo = node.GetAttribute("modeled_ILO_estimate", "");
                if (!string.IsNullOrEmpty(national)) { labels.Add(national); xpaths.Add("unemployment_rates/@national_estimate"); }
                if (!string.IsNullOrEmpty(ilo)) { labels.Add(ilo); xpaths.Add("unemployment_rates/@modeled_ILO_estimate"); }
            }
        }
    }
}
