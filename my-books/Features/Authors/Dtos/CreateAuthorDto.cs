using System.ComponentModel.DataAnnotations;

namespace my_books.Features.Authors.Dtos
{
    public class CreateAuthorDto
    {
        [Required]
        public string FullName { get; set; } = string.Empty;
    }
}
