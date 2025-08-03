namespace Library.RequestModels
{
    /// <summary>
    /// Represents the data required to create or update a book.
    /// </summary>
    public class BookRequestModel
    {
        public required string Title { get; set; }
        public required string Author { get; set; }
        public required int YearPublished { get; set; }
        public required int Pages { get; set; }

        public double? Rating { get; set; }
    }
}
