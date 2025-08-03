using Library.Models;

namespace Library
{
    /// <summary>
    /// Responsible for initializing the database with seed data.
    /// </summary>
    public static class DbInitializer
    {
        /// <summary>
        /// Seeds the database with initial book records if the Books table is empty.
        /// </summary>
        /// <remarks>This method checks if there are any books in the database. If none exist, 
        /// it adds a predefined list of books and saves the changes.</remarks>
        /// <param name="applicationBuilder">The <see cref="IApplicationBuilder"/> 
        /// instance used to get the database context.</param>
        public static void Seed(IApplicationBuilder applicationBuilder)
        {
            LibraryContext context = applicationBuilder.ApplicationServices
                .CreateScope().ServiceProvider.GetRequiredService<LibraryContext>();

            if (!context.Books.Any())
            {
                context.Books.AddRange(
                    new Book
                    {
                        Id = 1001,
                        Title = "The Hobbit",
                        Author = "J.R.R. Tolkien",
                        YearPublished = 1937,
                        Pages = 310,
                        Rating = 4.8
                    },
                    new Book
                    {
                        Id = 1002,
                        Title = "1984",
                        Author = "George Orwell",
                        YearPublished = 1949,
                        Pages = 328
                    },
                    new Book
                    {
                        Id = 1003,
                        Title = "To Kill a Mockingbird",
                        Author = "Harper Lee",
                        YearPublished = 1960,
                        Pages = 281,
                        Rating = 4.5
                    },
                    new Book
                    {
                        Id = 1004,
                        Title = "Brave New World",
                        Author = "Aldous Huxley",
                        YearPublished = 1932,
                        Pages = 268
                    },
                    new Book
                    {
                        Id = 1005,
                        Title = "The Great Gatsby",
                        Author = "F. Scott Fitzgerald",
                        YearPublished = 1925,
                        Pages = 180,
                        Rating = 4.2
                    },
                    new Book
                    {
                        Id = 1006,
                        Title = "Moby Dick",
                        Author = "Herman Melville",
                        YearPublished = 1851,
                        Pages = 635
                    },
                    new Book
                    {
                        Id = 1007,
                        Title = "Zahar Berkut",
                        Author = "Ivan Franko",
                        YearPublished = 1883,
                        Pages = 420,
                        Rating = 4.4
                    },
                    new Book
                    {
                        Id = 1008,
                        Title = "Marusya Churai",
                        Author = "Lina Kostenko",
                        YearPublished = 1979,
                        Pages = 250
                    },
                    new Book
                    {
                        Id = 1009,
                        Title = "Pride and Prejudice",
                        Author = "Jane Austen",
                        YearPublished = 1813,
                        Pages = 279,
                        Rating = 4.6
                    },
                    new Book
                    {
                        Id = 1010,
                        Title = "The Catcher in the Rye",
                        Author = "J.D. Salinger",
                        YearPublished = 1951,
                        Pages = 277,
                        Rating = 3.9
                    },
                    new Book
                    {
                        Id = 1011,
                        Title = "The Lord of the Rings",
                        Author = "J.R.R. Tolkien",
                        YearPublished = 1954,
                        Pages = 1178
                    },
                    new Book
                    {
                        Id = 1012,
                        Title = "Harry Potter and the Sorcerer's Stone",
                        Author = "J.K. Rowling",
                        YearPublished = 1997,
                        Pages = 309,
                        Rating = 4.7
                    },
                    new Book
                    {
                        Id = 1013,
                        Title = "Fahrenheit 451",
                        Author = "Ray Bradbury",
                        YearPublished = 1953,
                        Pages = 194
                    },
                    new Book
                    {
                        Id = 1014,
                        Title = "The Alchemist",
                        Author = "Paulo Coelho",
                        YearPublished = 1988,
                        Pages = 208,
                        Rating = 4.0
                    },
                    new Book
                    {
                        Id = 1015,
                        Title = "Zapysky ukrains'koho samashedshoho",
                        Author = "Lina Kostenko",
                        YearPublished = 2010,
                        Pages = 300
                    },
                    new Book
                    {
                        Id = 1016,
                        Title = "Jane Eyre",
                        Author = "Charlotte Brontë",
                        YearPublished = 1847,
                        Pages = 500,
                        Rating = 4.3
                    },
                    new Book
                    {
                        Id = 1017,
                        Title = "The Picture of Dorian Gray",
                        Author = "Oscar Wilde",
                        YearPublished = 1890,
                        Pages = 254
                    },
                    new Book
                    {
                        Id = 1018,
                        Title = "Frankenstein",
                        Author = "Mary Shelley",
                        YearPublished = 1818,
                        Pages = 280,
                        Rating = 4.1
                    },
                    new Book
                    {
                        Id = 1019,
                        Title = "Dracula",
                        Author = "Bram Stoker",
                        YearPublished = 1897,
                        Pages = 418
                    },
                    new Book
                    {
                        Id = 1020,
                        Title = "Animal Farm",
                        Author = "George Orwell",
                        YearPublished = 1945,
                        Pages = 112,
                        Rating = 4.5
                    }
                    );
            }

            context.SaveChanges();
        }
    }
}
