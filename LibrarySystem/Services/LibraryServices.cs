using LibrarySystem.Helpers;
using LibrarySystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Services
{
    public class LibraryServices
    {
        private readonly LibraryBranch _branch;
        private readonly DisplayService  _displayservices;

        public LibraryServices(LibraryBranch branch, DisplayService displayservices)
        {
            _branch = branch;
            _displayservices = displayservices;
        }

            public void HandelBorrow()
        {
            string memberId = ThemeHelper.Prompt("Member ID");
            Member member = _branch.FindMember(memberId);
            _displayservices.ShowAvailableCopies(_branch);
            string copyId = ThemeHelper.Prompt("Copy ID To Borrow ");
            BookCOPY book =_branch.FindCopy(copyId);
            book.Borrow(member);
            _displayservices.ShowBorrowSuccess(book,member);
        }

        public void handelReturn()
        {
            string coptId = ThemeHelper.Prompt("Copy Id To Return ");
            BookCOPY book =_branch.FindCopy(coptId);
            decimal fine =book.Return();
            _displayservices.ShowReturnSuccess(book,fine);
        }

        public void HandelRegisterMember()
        {


            string name = ThemeHelper.Prompt("Full Name");
            string phone = ThemeHelper.Prompt("Phone Number");
            string email = ThemeHelper.Prompt("Email");


            Member member =_branch.RegisterMember(name, null, email, phone, DateOnly.FromDateTime(DateTime.Today));
_displayservices.ShowRegisterSuccess(member);


        }

        public void HandleHistory()
        {
            string memberId = ThemeHelper.Prompt("Member ID");
            Member member = _branch.FindMember(memberId);
            _displayservices.PrintSectiontitles(member);
        }
    }
}
