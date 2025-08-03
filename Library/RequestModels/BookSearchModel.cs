namespace Library.RequestModels
{
    /// <summary>
    /// Represents the search criteria for filtering books.
    /// </summary>
    public class BookSearchModel
    {
        public string? Title { get; set; }
        public string? Author { get; set; }
        public int? YearPublished { get; set; }
    }
}
