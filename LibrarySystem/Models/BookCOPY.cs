using LibrarySystem.Contracts;
using LibrarySystem.Models.Enums;

namespace LibrarySystem.Models
{
    public class BookCOPY : IBorrowable, IDisplayable
    {
        public string CopyId { get; private set; }
        public string Condition { get; private set; }
        public CopyStatus Satues { get; private set; }
        public Book Book { get; private set; }
        public BorrowTransaction? ActiveTransaction { get; private set; }
        public BookCOPY(string copyid, Book book, string condition = "Good")
        {
            CopyId = copyid;
            Condition = condition;
            Book = book;
            Satues = CopyStatus.Available;

        }

        public void Borrow(Member member, int LoanDay = 14)
        {
            if (!IsAvailable())
                throw new InvalidOperationException($"Copy {CopyId} Is Not Available [{Satues}] ");
            Satues= CopyStatus.Borrowed;

            ActiveTransaction = new BorrowTransaction(member, this, LoanDay);

            member.AddTransaction(ActiveTransaction);
        }

        public decimal Return()
        {
            if (ActiveTransaction == null)
                throw new InvalidOperationException("No Active Transaction for This Copy");
            if (Satues != CopyStatus.Borrowed)
                throw new InvalidOperationException($"Copy{CopyId} is Not Borrowed");
            ActiveTransaction.markreturned(DateOnly.FromDateTime(DateTime.Today ));
            decimal Fine = ActiveTransaction.CalculateFine();
            Satues = CopyStatus.Available;
            ActiveTransaction = null;
            return Fine;

        }

        public bool IsAvailable()=>Satues == CopyStatus.Available;

        public string ToDisplay()
        {
            return $"Copy {CopyId} - {Book.Title} | Condation: {Condition} | {Satues} ";
        }
    }
}