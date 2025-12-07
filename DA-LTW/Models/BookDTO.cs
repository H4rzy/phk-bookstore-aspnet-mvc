using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DA_LTW.Models
{
    /// <summary>
    /// Data Transfer Object for Book to prevent JSON circular references in API
    /// </summary>
    public class BookDTO
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public int Stock { get; set; }
        public DateTime PublicationDate { get; set; }
        public string ISBN { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public int AuthorID { get; set; }
        public string AuthorName { get; set; }
        public int? GenreID { get; set; }

        // Constructor for easy mapping
        public BookDTO() { }

        public BookDTO(Book book)
        {
            BookID = book.BookID;
            Title = book.Title;
            Price = book.Price;
            Image = book.Image;
            Description = book.Description;
            Stock = book.Stock;
            PublicationDate = book.PublicationDate;
            ISBN = book.ISBN;
            CategoryID = book.CategoryId;
            CategoryName = book.Category?.Name;
            AuthorID = book.AuthorID;
            AuthorName = book.Author?.Name;
            GenreID = book.GenreId;
        }
    }
}
