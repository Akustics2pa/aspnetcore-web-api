namespace my_books.Data.Models
{
    public class Publisher
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        //Navigation Properties
        public List<Book>? Books { get; set; }
    }
}
