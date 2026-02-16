/**
 * Class Name: DataLoader
 * Purpose: Handles loading/saving XML economic data and user preferences (year range) using XML DOM and XPath.
 * Coder: Youssef Rajeh, Abdul Marouf
 * Date: July 15th, 2025
 */

using System;
using System.IO;
using System.Xml;
using System.Xml.XPath;

namespace YR_AM_GlobalEconomyReportGenerator
{
    public static class DataLoader
    {
        private static readonly string preferencesFile = "../../../preferences.xml";
        private static readonly string dataFile = "../../../global_economies.xml";

        // Loaded XML document for economic data
        public static XmlDocument? DataDoc { get; private set; }

        // XPath navigator used to query the XML data
        public static XPathNavigator? Navigator { get; private set; }

        // Selected start and end year for reports
        public static int StartYear { get; set; } = 2017;
        public static int EndYear { get; set; } = 2021;

        /* Method Name: LoadXMLData
         * Purpose: Loads the global economic data from XML and initializes the XPathNavigator.
         * Accepts: None
         * Returns: void
         */
        public static void LoadXMLData()
        {
            DataDoc = new XmlDocument();
            DataDoc.Load(dataFile);
            Navigator = DataDoc.CreateNavigator();
            if (Navigator == null)
            {
                throw new InvalidOperationException("Failed to create XML navigator");
            }
        }

        /* Method Name: LoadPreferences
         * Purpose: Loads the saved start and end year preferences from a separate config XML file.
         * Accepts: None
         * Returns: void
         */
        public static void LoadPreferences()
        {
            try
            {
                if (File.Exists(preferencesFile))
                {
                    var prefDoc = new XmlDocument();
                    prefDoc.Load(preferencesFile);

                    XPathNavigator? prefNav = prefDoc.CreateNavigator();
                    if (prefNav != null)
                    {
                        XPathNavigator? startNode = prefNav.SelectSingleNode("//StartYear");
                        XPathNavigator? endNode = prefNav.SelectSingleNode("//EndYear");

                        if (startNode != null && endNode != null &&
                            !string.IsNullOrEmpty(startNode.Value) && !string.IsNullOrEmpty(endNode.Value))
                        {
                            StartYear = int.Parse(startNode.Value);
                            EndYear = int.Parse(endNode.Value);
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Use default values if preferences can't be loaded
                StartYear = 2017;
                EndYear = 2021;
            }
        }

        /* Method Name: SavePreferences
         * Purpose: Saves the currently selected start and end year into the preferences XML file.
         * Accepts: None
         * Returns: void
         */
        public static void SavePreferences()
        {
            try
            {
                var prefDoc = new XmlDocument();
                XmlElement root = prefDoc.CreateElement("Preferences");
                prefDoc.AppendChild(root);

                XmlElement startElement = prefDoc.CreateElement("StartYear");
                startElement.InnerText = StartYear.ToString();
                root.AppendChild(startElement);

                XmlElement endElement = prefDoc.CreateElement("EndYear");
                endElement.InnerText = EndYear.ToString();
                root.AppendChild(endElement);

                prefDoc.Save(preferencesFile);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not save preferences: {ex.Message}");
            }
        }
    }
}
