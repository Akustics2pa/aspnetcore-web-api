using Microsoft.AspNetCore.Mvc;
using my_books.Data;
using my_books.Data.Models;
using my_books.Features.Authors.Dtos;

namespace my_books.Features.Authors
{
    public class AuthorsService
    {
        private AppDbContext _context;

        public AuthorsService(AppDbContext context)
        {
            _context = context;
        }

        public void AddAuthor(CreateAuthorDto authorDto)
        {
            Author author = new Author()
            {
                FullName = authorDto.FullName
            };

            _context.Authors.Add(author);
            _context.SaveChanges();
        }
    }
}
