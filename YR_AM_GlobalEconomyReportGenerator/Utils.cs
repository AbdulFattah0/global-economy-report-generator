using System;

namespace YR_AM_GlobalEconomyReportGenerator
{
    public static class Utils
    {
        /// <summary>
        /// Escapes a string value for safe use in XPath expressions
        /// Handles single quotes by using double quotes, and vice versa
        /// </summary>
        public static string EscapeXPathString(string value)
        {
            if (value.Contains('\''))
            {
                if (value.Contains('"'))
                {
                    // If the string contains both single and double quotes, we need to concatenate
                    return "concat('" + value.Replace("'", "', \"'\", '") + "')";
                }
                else
                {
                    // Use double quotes if the string contains single quotes
                    return $"\"{value}\"";
                }
            }
            else
            {
                // Use single quotes if no single quotes in the string
                return $"'{value}'";
            }
        }
    }
}