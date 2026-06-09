using Microsoft.AspNetCore.Mvc;
using BooksApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace BooksApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private static readonly List<Book> _booksList = new List<Book>
        {
            new Book { Id = 1, Title = "Title01", Author = "Author01", Year = 2026 },
            new Book { Id = 2, Title = "Title02", Author = "Author02", Year = 2026 },
            new Book { Id = 3, Title = "Title03", Author = "Author03", Year = 2026 }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Book>> GetAllBooks()
        {
            return Ok(_booksList);
        }

        [HttpGet("{id}")]
        public ActionResult<Book> GetBookById(int id)
        {
            var foundBook = _booksList.FirstOrDefault(b => b.Id == id);

            if (foundBook == null)
            {
                return NotFound();
            }

            return Ok(foundBook);
        }

        [HttpPost]
        public ActionResult<Book> CreateBook([FromBody] Book bookToCreate)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            bookToCreate.Id = _booksList.Any() ? _booksList.Max(b => b.Id) + 1 : 1;
            _booksList.Add(bookToCreate);

            return CreatedAtAction(nameof(GetBookById), new { id = bookToCreate.Id }, bookToCreate);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, [FromBody] Book incomingBook)
        {
            if (id != incomingBook.Id)
            {
                return BadRequest("ID книги в URL и в теле запроса не совпадают.");
            }

            var targetBook = _booksList.FirstOrDefault(b => b.Id == id);
            if (targetBook == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            targetBook.Title = incomingBook.Title;
            targetBook.Author = incomingBook.Author;
            targetBook.Year = incomingBook.Year;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            var bookToDelete = _booksList.FirstOrDefault(b => b.Id == id);
            if (bookToDelete == null)
            {
                return NotFound();
            }

            _booksList.Remove(bookToDelete);

            return NoContent();
        }
    }
}