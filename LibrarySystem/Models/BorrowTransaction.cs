using LibrarySystem.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class BorrowTransaction : IDisplayable
    {

        public int TransactionID { get; private set; }
        public DateOnly BorrowDate { get; private set; }
        public DateOnly DueDate { get; private set; }
        public DateOnly? ReturnDate { get; private set; }
        public Member Member { get; private set; }
        public BookCOPY BookCOPY { get; private set; }

        private static int Counter = 1000;
        private const decimal _finePerDay=10m;
        public BorrowTransaction(Member member , BookCOPY bookCOPY,int LoanDays)
        {
            TransactionID = ++Counter;

            Member = member;
            BookCOPY = bookCOPY;
            BorrowDate = DateOnly.FromDateTime(DateTime.Today);
            DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(LoanDays));
            ReturnDate = null;
        }
        public bool IsReturned() => ReturnDate.HasValue;

        public decimal CalculateFine() {
            DateOnly effDate = ReturnDate ?? DateOnly.FromDateTime(DateTime.Today);
           int OverDueDate =effDate.DayNumber - DueDate.DayNumber;

            return OverDueDate > 0 ? OverDueDate * _finePerDay : 0;

        }

        public decimal CalculateFine(DateOnly returnday)
        {
            int overDueDay=returnday.DayNumber - DueDate.DayNumber;
            return overDueDay > 0 ? overDueDay * _finePerDay : 0;
        }
        public void markreturned(DateOnly returndate) => ReturnDate = returndate;

        public string ToDisplay()
        {
            string statues = ReturnDate.HasValue ? "Returned" : "Active";
            decimal Fine = CalculateFine();
            string fineLine = Fine > 0 ? $"{Fine:f2} EGP" : "None";
            string returninfo = ReturnDate.HasValue ? ReturnDate.Value.ToString("dd/MM/yyyy") : "Not Returned Yet";

            return $@"---Transaction {TransactionID}
Book : {BookCOPY.Book.Title}
Copy ID : {BookCOPY.CopyId}
Due : {DueDate.ToString("dd/MM/yyyy")}
Returned:{returninfo}
statues : {statues}
Fine : {fineLine}s

";
         
        }
    }
}
