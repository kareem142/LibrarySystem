using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Helpers
{
    public static class ConsolHealper
    {

        public static void ShowMenu()
        {
            ThemeHelper.PrintHeader("      CITY LIBRARY - MAIN MENU         ");
            ThemeHelper.PrintOption("1. Branch Information");
            ThemeHelper.PrintOption("2. Show All Users");
            ThemeHelper.PrintOption("3. Show Available Books");
            ThemeHelper.PrintOption("4. Show All Book Copies");
            ThemeHelper.PrintOption("5. Borrow a Book");
            ThemeHelper.PrintOption("6. Return a Book");
            ThemeHelper.PrintOption("7. Member Borrowing History");
            ThemeHelper.PrintOption("8. Register New Member");
            Console.WriteLine(new string('-', 40));
            ThemeHelper.PrintOption("0. Exit");
            Console.WriteLine(new string('=', 40));
            Console.Write("Enter your choice: ");
        }
    }
}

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
