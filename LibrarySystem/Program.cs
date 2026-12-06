using LibrarySystem.Helpers;
using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //seeding data
            LibraryBranch branch = DataSeeder.Seed();
            DisplayService display = new DisplayService();
            LibraryServices libraryService = new(branch,display);
            bool running = true;
            while (running)
            {
                try
                {
                    ConsolHealper.ShowMenu();
                    string? choice = Console.ReadLine()?.Trim();
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1": display.BranchInfo(branch); break;
                        case "2": display.ShowAllUsers(branch); break;
                        case "3": display.ShowAvailableCopies(branch); break;
                        case "4": display.ShowAllBookCopies(branch); break;
                        case "5": libraryService.HandelBorrow(); break;
                        case "6": libraryService.handelReturn(); break;
                        case "7": libraryService.HandleHistory(); break;
                        case "8": libraryService.HandelRegisterMember(); break;
                        case "0":
                            Console.WriteLine("  Goodbye!");
                            running = false;
                            break;
                        default:
                            Console.WriteLine("  Invalid option. Try again.");
                            break;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }

                Console.WriteLine("\n  Press Enter to continue...");
                Console.ReadLine();

                Console.Clear();



            }    }
    }
}
