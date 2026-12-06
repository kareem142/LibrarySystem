using LibrarySystem.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class LibraryBranch : IDisplayable
    {
        public string BranchId { get; private set; }
        public string BranchName { get; private set; }
        public string Address { get; private set; }
        public string Phone { get; private set; }
        public string openingHours { get; private set; }
        public Librarian Manager { get; private set; }

        private readonly List<BookCOPY> _bookCOPies = new List<BookCOPY>();
        private readonly List<Member>   _members = new List<Member>();

        public LibraryBranch(string branchId, string branchName, string address, string phone, string openingHours, Librarian manager)
        {
            BranchId = branchId;
            BranchName = branchName;
            Address = address;
            Phone = phone;
            this.openingHours = openingHours;
            Manager = manager;
        }

        public IReadOnlyList<BookCOPY> BookCOPies => _bookCOPies;
        public IReadOnlyList<Member> Members => _members;
        public IReadOnlyList<LibraryUser> users {


            get
            {
               List<LibraryUser> users = new List<LibraryUser>();
                users.Add(Manager);
                users.AddRange(Members);
                return users;


            }
        }
        public Member RegisterMember (string name , string phone)
        {
            var Member = new Member(name, phone);
            _members.Add(Member);
            return Member;
        }
        public Member RegisterMember(string name, DateOnly? dateofbirth, string email, string phone, DateOnly membershipdate)
        {
            var Member = new Member(name,email,dateofbirth, phone, membershipdate);
            _members.Add(Member);
            return Member;
        }
        public Member FindMember(string memberID) {

            for (int i = 0; i < _members.Count; i++)
            {

                if (_members[i].MembershipId == memberID.ToUpperInvariant())
                    return _members[i];
            }
            throw new InvalidOperationException("Member Not Found");
            
            }
        public BookCOPY FindCopy(string copyID) {
            for (int i = 0; i < _bookCOPies.Count; i++)
            {

                if (_members[i].MembershipId == copyID.ToUpperInvariant())
                    return _bookCOPies[i];
            }
            throw new InvalidOperationException("Copy Not Found");


        }

        public void AddBookcopy(BookCOPY bookCOPY) { 
        
        _bookCOPies.Add(bookCOPY);
        
        }
        public List<BookCOPY> GetAvailableCopies()
        {
            List<BookCOPY> books = new List<BookCOPY>();
            for( int i = 0; i < _bookCOPies.Count; i++)
            {
                if (_bookCOPies[i].IsAvailable()) 
                        books.Add(_bookCOPies[i]);

            }
            return books;

        }

        public string ToDisplay()
        {
            return $@"ID:{BranchId}

Name: {BranchName}
phone:{Phone}
Opening Hours:{openingHours}
Manager:{Manager}
Total Member{_members.Count}
Total Book Copies {_bookCOPies.Count}


";





        }
    }
}
