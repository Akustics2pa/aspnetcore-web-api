using my_books.Data;
using my_books.Data.Models;
using my_books.Features.Books.Dtos;

namespace my_books.Features.Books
{
    public class BooksService
    {
        private AppDbContext _context;

        public BooksService(AppDbContext context)
        {
            _context = context;
        }

        public void CreateBook(CreateBookDto createBookDto)
        {
            var _book = new Book()
            {
                Title = createBookDto.Title,
                Description = createBookDto.Description,
                IsRead = createBookDto.IsRead,
                DateRead = createBookDto.IsRead ? createBookDto.DateRead : null,
                Rate = createBookDto.IsRead ? createBookDto.Rate : null,
                Genre = createBookDto.Genre,
                CoverUrl = createBookDto.CoverUrl,
                DateAdded = DateTime.Now,
                PublisherId = createBookDto.PublisherId
            };

            _context.Books.Add(_book);
            _context.SaveChanges();

            foreach (var authorId in createBookDto.AuthorIds)
            {
                var book_Author = new Book_Author()
                {
                    BookId = _book.Id,
                    AuthorId = authorId
                };

                _context.Books_Authors.Add(book_Author);
                _context.SaveChanges();
            }
        }

        public List<BookDto> GetAllBooks()
        {
            return _context.Books
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Description = b.Description,
                    IsRead = b.IsRead,
                    DateRead = b.DateRead,
                    Rate = b.Rate,
                    Genre = b.Genre,
                    CoverUrl = b.CoverUrl,
                    DateAdded = b.DateAdded
                })
                .ToList();

        }

        public BookDto? GetBookByID(int id)
        {
            return _context.Books
                .Where(b => id == b.Id)
                .Select(b => new BookDto()
                {
                    Id = b.Id,
                    Title = b.Title,
                    Description = b.Description,
                    IsRead = b.IsRead,
                    DateRead = b.DateRead,
                    Rate = b.Rate,
                    Genre = b.Genre,
                    CoverUrl = b.CoverUrl,
                    DateAdded = b.DateAdded
                })
                .FirstOrDefault();
        }

        public void UpdateBook(int id, UpdateBookDto updateBookDto)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);

            if (book == null || updateBookDto == null)
            {
                return;
            }

            book.Title = updateBookDto.Title;
            book.Description = updateBookDto.Description;
            book.IsRead = updateBookDto.IsRead;
            book.DateRead = updateBookDto.DateRead;
            book.Rate = updateBookDto.Rate;
            book.Genre = updateBookDto.Genre;
            book.CoverUrl = updateBookDto.CoverUrl;

            _context.Update(book);
            _context.SaveChanges();
            
        }

        public BookDto? RemoveBook(int id)
        {
            Book? book = _context.Books.FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return null;
            }

            BookDto? bookDto = _context.Books
                .Where(b => b.Id == id)
                .Select(b => new BookDto()
                {
                    Id = b.Id,
                    Title = b.Title,
                    Description = b.Description,
                    IsRead = b.IsRead,
                    DateRead = b.DateRead,
                    Rate = b.Rate,
                    Genre = b.Genre,
                    CoverUrl = b.CoverUrl,
                    DateAdded = b.DateAdded

                })
                .FirstOrDefault();


            _context.Remove(book);
            _context.SaveChanges();

            return bookDto;

            
            
        }
    }
}
