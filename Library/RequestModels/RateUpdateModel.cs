namespace Library.RequestModels
{
    /// <summary>
    /// Represents a model for updating the rating of a book.
    /// </summary>
    public class RateUpdateModel
    {
        public required double Rating { get; set; }
    }
}
