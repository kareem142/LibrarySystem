using LibrarySystem.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class Book : IDisplayable
    {
        public Book(string iSBN, string title, string authorName, string categort, int publicationYear)
        {
            ISBN = iSBN;
            Title = title;
            AuthorName = authorName;
            Category = categort;
            PublicationYear = publicationYear;
        }

        public Book(string isbn, string title) : this(isbn, title, "Unknown","General",0)
        {
            
        }
        public string ISBN { get; private set; }

        public string Title { get; private set; }
        public string AuthorName { get; private set; }
        public string Category { get; private set; }

        public int PublicationYear { get; set; }

        public string ToDisplay() => $"[{ISBN}] - {Title} by {AuthorName} ({PublicationYear}) - {Category}";
    }
}
