using System.ComponentModel.DataAnnotations;

namespace Library.Models
{
    /// <summary>
    /// Represents a book with details such as title, author, publication year, number of pages, and rating.
    /// </summary>
    /// <remarks>This class is typically used to store and manage information about books in a library or
    /// catalog system.</remarks>
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = null!;
        [Required]
        public string Author { get; set; } = null!;
        [Required]
        public int YearPublished { get; set; }
        [Required]
        public int Pages { get; set; }

        public double Rating { get; set; }
    }
}
