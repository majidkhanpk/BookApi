using BookApi.Model;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private Book[] _books = new Book[]
        {
            new Book { Id = 1, Author = "Author one", Title = "Book one" },
            new Book { Id = 2, Author = "Author two", Title = "Book two" },
            new Book { Id = 3, Author = "Author three", Title = "Book three" },
            new Book { Id = 4, Author = "Author four", Title = "Book four" },
            new Book { Id = 5, Author = "Author five", Title = "Book five" }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Book>> GetBooks()
        {
            return Ok(_books);
        }
    }
}
