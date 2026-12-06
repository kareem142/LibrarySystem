using LibrarySystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Helpers
{
    internal static class DataSeeder
    {
        public static LibraryBranch Seed()
        {
            // ── Librarian ────────────────────────────────────────────
            Librarian manager = new("LIB-01", "Sara Ahmed", salary: 8500m,"01012345678", hireDate: new DateOnly(2019, 3, 15));


            // ── Branch ───────────────────────────────────────────────
            LibraryBranch branch = new("BR-01", "City Library — Nasr City Branch", "15 Nasr Road, Nasr City, Cairo",
                                        "01012345678", "Sat–Thu: 09:00 AM – 09:00 PM", manager);


            branch.RegisterMember("Ahmed Kamal",
                new DateOnly(1998, 5, 10), "ahmed@email.com",
                "01098765432", new DateOnly(2023, 1, 20));

            branch.RegisterMember("Nour Hassan",
                new DateOnly(2001, 8, 22), "nour@email.com",
                "01155556677", new DateOnly(2024, 3, 5));

            branch.RegisterMember("Omar Samir", "01234567890");

            // ── Books ────────────────────────────────────────────────
            Book b1 = new("978-0-13-468599-1", "Clean Code",
                               "Robert C. Martin", "Software Engineering", 2008);

            Book b2 = new("978-0-13-235088-4", "The Pragmatic Programmer",
                               "David Thomas", "Software Engineering", 1999);

            Book b3 = new("978-0-06-112008-4", "To Kill a Mockingbird");

            // ── Book Copies ──────────────────────────────────────────
            BookCOPY c1 = new("COPY-001", b1, "Good");
            BookCOPY c2 = new("COPY-002", b1, "Fair");
            BookCOPY c3 = new("COPY-003", b2, "Excellent");
            BookCOPY c4 = new("COPY-004", b3, "Good");

            branch.AddBookcopy(c1);
            branch.AddBookcopy(c2);
            branch.AddBookcopy(c3);
            branch.AddBookcopy(c4);
            

            return branch;
        }
    }
}
