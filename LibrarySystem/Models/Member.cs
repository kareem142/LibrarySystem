using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class Member : LibraryUser

    {
        public string MembershipId { get;  private set; }
        public DateOnly?  DateOfBirth { get;  private set; }
        public string?  Email { get;  private set; }
        public DateOnly  MembershipDate { get;  private set; }
        private readonly List<BorrowTransaction> _transactions = new List<BorrowTransaction>();
        private static int Counter =1;
        public Member(string name,string phone, DateOnly? dateOfBirth, string? email, DateOnly membershipDate):base (name,phone)
        {
            MembershipId = $"MEM-{Counter++:D3}";
            DateOfBirth = dateOfBirth;
            Email = email;
            MembershipDate = membershipDate;
        }
        public Member(string name, string phone) : this(name, phone, null, null, DateOnly.FromDateTime(DateTime.Today))
        { }      
        

        public IReadOnlyList<BorrowTransaction> Transactions => _transactions;
        //add transaction
        public void AddTransaction(BorrowTransaction transaction)
        {
            _transactions.Add(transaction);
        }
        //GetHistoryDisblay
        public String GethistoryTransaction()
        {
            if (_transactions.Count == 0)
                return "No Transaction Found";
           StringBuilder result = new StringBuilder();
            for (int i = 0; i < Transactions.Count; i++)
            {
                result.Append(Transactions[i].ToDisplay());
            }
            return result.ToString();
        }
        public override string ToDisplay()
        
          => $@"ID      : {MembershipId}
Name    : {Name}
Phone   : {Phone}
Email   : {Email ?? "N/A"}
Joined  : {MembershipDate:dd/MM/yyyy}
Borrows : {Transactions.Count}";

        
    }
}
