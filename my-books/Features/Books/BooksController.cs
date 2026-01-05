using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using my_books.Features.Books.Dtos;

namespace my_books.Features.Books
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private BooksService _booksService;

        public BooksController(BooksService booksService)
        {
            _booksService = booksService;
        }


        [HttpGet]
        public IActionResult GetBooks()
        {
            var books = _booksService.GetAllBooks();

            if (books.ToList().IsNullOrEmpty())
            {
                return BadRequest();
            }

            return Ok(books);
        }

        [HttpGet("{id}")]
        public IActionResult GetBookByID(int id)
        {
            var book = _booksService.GetBookByID(id);

            if (book == null)
            {
                return NotFound();
            }

            return Ok(book);
        }

        [HttpPost("add-book")]
        public IActionResult AddBook([FromBody] CreateBookDto book)
        {
            if (book == null)
            {
                return BadRequest();
            }

            _booksService.CreateBook(book);
            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, [FromBody] UpdateBookDto bookDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var book = _booksService.GetBookByID(id);

            if (book == null)
            {
                return NoContent();
            }

            _booksService.UpdateBook(id, bookDto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            var bookDto = _booksService.RemoveBook(id);

            if (bookDto == null)
            {
                return NotFound();
            }

            return Ok(bookDto);
        }

    }
}
