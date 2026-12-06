using LibrarySystem.Helpers;
using LibrarySystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Services
{
    public class DisplayService
    {

        public void BranchInfo(LibraryBranch branch)
        {
            ThemeHelper.PrintHeader("LIBRARY BRANCH INFO");
            Console.WriteLine(branch.ToDisplay());
        
        }
        public void ShowAllUsers(LibraryBranch branch)
        {
            ThemeHelper.PrintHeader("AA REGISTER USERS");
            IReadOnlyList<LibraryUser> users = branch.users;
            for (int i = 0; i < branch.users.Count; i++) {

                string header = users[i] is Librarian ? "LIBRARIAN PROFILE" : "MEMBER PROFILE";
                ThemeHelper.PrintHeader(header);

                Console.WriteLine(users[i].ToDisplay());
            
            }
           
        
        }


        public void ShowAvailableCopies(LibraryBranch branch) {


            ThemeHelper.PrintHeader("AVAILABLE BOOK COPIES");
            List<BookCOPY> books= branch.GetAvailableCopies();
            if (books.Count == 0)
            {
                ThemeHelper.PrintWarning("No Available Book Copies Found");
                return;

            }
            else
            {
                for (int i = 0; i < books.Count; i++)
                {


                    Console.WriteLine(books[i].ToDisplay());
                }
            }
        }
        public void ShowAllBookCopies(LibraryBranch branch) {


            ThemeHelper.PrintHeader("All BOOK COPIES");
           
            if (branch.BookCOPies.Count == 0)
            {
                ThemeHelper.PrintWarning("No  Book Copies Found");
                return;

            }
            else
            {
                for (int i = 0; i < branch.BookCOPies.Count; i++)
                {


                    Console.WriteLine(branch.BookCOPies[i].ToDisplay());
                }
            }
        }


        public void PrintSectiontitles(Member member)
        {

            ThemeHelper.PrintSectionTitle($"BORROWING HISTORY FOR {member.Name}");
            Console.WriteLine(member.GethistoryTransaction());

  }

        public void ShowBorrowSuccess(BookCOPY copy, Member member)
        {
            ThemeHelper.PrintSuccess($"Copy{copy.CopyId} : {copy.Book.Title} Borrowed By {member.Name}");
            ThemeHelper.PrintSuccess($"Due Date :{copy.ActiveTransaction!.DueDate:dd/MM/yyyy}");

        }

        public void ShowReturnSuccess(BookCOPY copy,decimal fine)
        {

            ThemeHelper.PrintSuccess($"Copy {copy.CopyId} -{copy.Book.Title} Returned");
            if (fine > 0)
                ThemeHelper.PrintWarning($"Late Return Fine : {fine:f2} EGP");
            else
                ThemeHelper.PrintSuccess($"Returned on time no fine");


        }


        public void ShowRegisterSuccess(Member member)
        {
    ThemeHelper.PrintSuccess ($"Member{member.Name} -{ member.MembershipId} registed" );   
        
        }

    }
}
