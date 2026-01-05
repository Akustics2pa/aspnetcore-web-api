using my_books.Data.Models;

namespace my_books.Data
{
    public class AppDbInitializer
    {
        public static void Seed(IApplicationBuilder applicationBuilder)
        {
            using (var serviceScope = applicationBuilder.ApplicationServices.CreateScope())
            {
                var context = serviceScope.ServiceProvider.GetRequiredService<AppDbContext>();

         

                if (!context.Books.Any())
                {
                    context.Books.AddRange(
                        new Book
                        {
                            Title = "Harry Potter and the Prisoner of Azkaban",
                            Description = "Harry returns to Hogwarts for his third year while a dangerous prisoner escapes from Azkaban.",
                            IsRead = true,
                            DateRead = new DateTime(2020, 6, 15),
                            Rate = 5,
                            Genre = "Fantasy",
                            CoverUrl = "https://example.com/hp3.jpg",
                            DateAdded = DateTime.Now
                        },
                        new Book
                        {
                            Title = "The Hobbit",
                            Description = "Bilbo Baggins goes on an unexpected journey with a group of dwarves.",
                            IsRead = true,
                            DateRead = new DateTime(2019, 9, 10),
                            Rate = 5,
                            Genre = "Fantasy",
                            CoverUrl = "https://example.com/hobbit.jpg",
                            DateAdded = DateTime.Now
                        },
                        new Book
                        {
                            Title = "Clean Code",
                            Description = "A handbook of agile software craftsmanship.",
                            IsRead = false,
                            DateRead = null,
                            Rate = null,
                            Genre = "Software Development",
                            CoverUrl = "https://example.com/cleancode.jpg",
                            DateAdded = DateTime.Now
                        }
                    );

                    context.SaveChanges();
                }
            }
            
        }
    }
}
