using my_books.Data;
using my_books.Data.Models;
using my_books.Features.Publishers.Dtos;

namespace my_books.Features.Publishers
{
    public class PublishersService
    {
        private AppDbContext _context;

        public PublishersService(AppDbContext context)
        {
            _context = context;
        }

        public void AddPublisher(CreatePublisherDto createPublisherDto)
        {
            Publisher publisher = new Publisher()
            {
                Name = createPublisherDto.Name
            };

            _context.Publishers.Add(publisher);
            _context.SaveChanges();
        }
    }
}
