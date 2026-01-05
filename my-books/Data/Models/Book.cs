using System.ComponentModel.DataAnnotations;

namespace my_books.Data.Models
{
    public class Book
    {
        [Required]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime? DateRead { get; set; }

        [Range(1,5,ErrorMessage ="Invalid rate")]
        public int? Rate { get; set; }
        public string Genre { get; set; } = string.Empty;
        public string CoverUrl { get; set; } = string.Empty;
        public DateTime DateAdded { get; set; }

        //Navigation Properties
        public int PublisherId { get; set; }
        public Publisher? Publisher { get; set; }
        public List<Book_Author>? Book_Authors { get; set; }


    }
}
