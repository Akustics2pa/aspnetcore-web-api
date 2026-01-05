using System.ComponentModel.DataAnnotations;

namespace my_books.Features.Publishers.Dtos
{
    public class CreatePublisherDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
    }
}
