using System.Globalization;

namespace TestPluginFramework
{
    internal partial class Program
    {
        public static class InputHelper
        {
            public static int ReadInt(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    var s = Console.ReadLine();
                    if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
                    {
                        return value;
                    }

                    Console.WriteLine("Please enter a valid integer.");
                }
            }

            public static bool YesNo(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    var s = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                    if (s is "y" or "yes")
                    {
                        return true;
                    }

                    if (s is "n" or "no")
                    {
                        return false;
                    }

                    Console.WriteLine("Please answer y/n.");
                }
            }
        }
    }
}
