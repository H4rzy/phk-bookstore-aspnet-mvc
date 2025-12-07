using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DA_LTW.Models;

namespace DA_LTW.ApiControllers
{
    public class BooksAPIController : ApiController
    {
        private BookstoreContext db = new BookstoreContext();

        // GET: api/BooksAPI
        // Lấy danh sách tất cả sách
        public IEnumerable<BookDTO> Get()
        {
            var books = db.Books
                .Include("Category")
                .Include("Author")
                .Include("Genre")
                .ToList()
                .Select(b => new BookDTO(b))
                .ToList();

            return books;
        }

        // GET: api/BooksAPI/5
        // Lấy thông tin một cuốn sách theo ID
        public IHttpActionResult Get(int id)
        {
            var book = db.Books
                .Include("Category")
                .Include("Author")
                .Include("Genre")
                .Where(b => b.BookID == id)
                .FirstOrDefault();

            if (book == null)
            {
                return NotFound();
            }

            return Ok(new BookDTO(book));
        }

        // POST: api/BooksAPI
        // Thêm mới sách
        [HttpPost]
        public IHttpActionResult Post(BookDTO bookDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var book = new Book
            {
                Title = bookDto.Title,
                Price = bookDto.Price,
                Image = bookDto.Image,
                Description = bookDto.Description,
                Stock = bookDto.Stock,
                PublicationDate = bookDto.PublicationDate,
                ISBN = bookDto.ISBN,
                CategoryId = bookDto.CategoryID,
                AuthorID = bookDto.AuthorID,
                GenreId = bookDto.GenreID
            };

            db.Books.Add(book);
            db.SaveChanges();

            bookDto.BookID = book.BookID;

            return CreatedAtRoute("DefaultApi", new { id = book.BookID }, bookDto);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
