using System.ComponentModel.DataAnnotations;

namespace my_books.Features.Books.Dtos
{
    public class UpdateBookDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime? DateRead { get; set; }

        [Range(1,5)]
        public int? Rate { get; set; }
        public string Genre { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string CoverUrl { get; set; } = string.Empty;
    }

}
