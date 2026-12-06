using System;

namespace LibrarySystem.Helpers
{
    /// <summary>
    /// Console look-and-feel helpers. Plain Console colors so the project builds
    /// on any machine with no external DLL.
    /// </summary>
    public static class ThemeHelper
    {
        private const int Width = 44;

        public static void PrintHeader(string title)
        {
            string text = title.Trim();
            int pad = Math.Max(0, (Width - text.Length) / 2);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(new string('=', Width));
            Console.WriteLine(new string(' ', pad) + text);
            Console.WriteLine(new string('=', Width));
            Console.ResetColor();
        }

        public static void PrintSectionTitle(string title)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(new string('-', Width));
            Console.WriteLine("  " + title.Trim());
            Console.WriteLine(new string('-', Width));
            Console.ResetColor();
        }

        public static void PrintOption(string text)
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("  " + text);
            Console.ResetColor();
        }

        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  [OK] " + message);
            Console.ResetColor();
        }

        public static void PrintWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  [!] " + message);
            Console.ResetColor();
        }

        public static string Prompt(string label)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("  " + label.TrimEnd() + ": ");
            Console.ResetColor();
            return Console.ReadLine()?.Trim() ?? string.Empty;
        }
    }
}
