using Library.Models;
using Library.RequestModels;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers
{
    /// <summary>
    /// API controller for managing books.
    /// Provides endpoints to retrieve, create, update, delete, and search books.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController(
        IRepository<Book> repository,
        ILogger<BooksController> logger) : ControllerBase
    {
        private readonly IRepository<Book> _repository = repository;
        private readonly ILogger<BooksController> _logger = logger;

        /// <summary>
        /// Retrieves all books from the repository.
        /// </summary>
        /// <returns>List of all books.</returns>
        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            var books = await _repository.GetAllAsync();

            _logger.LogInformation("Retrieved {Count} books from the repository.", books.Count);

            return Ok(books);
        }

        /// <summary>
        /// Retrieves a specific book by its ID.
        /// </summary>
        /// <param name="id">The ID of the book to retrieve. Must be greater than zero.</param>
        /// <returns>The requested book if found; otherwise, NotFound or BadRequest.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookById(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid book ID.");
            }

            Book? book = await _repository.GetByIdAsync(id);

            if (book == null)
            {
                return NotFound($"Book with ID {id} not found.");
            }

            return Ok(book);
        }

        /// <summary>
        /// Adds a new book to the repository.
        /// </summary>
        /// <param name="request">The data for the new book.</param>
        /// <returns>The created book with its generated ID.</returns>
        [HttpPost]
        public async Task<IActionResult> AddBook([FromBody] BookRequestModel request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var newBook = new Book
            {
                Id = await _repository.GetNextIdAsync(),
                Title = request.Title,
                Author = request.Author,
                YearPublished = request.YearPublished,
                Pages = request.Pages,
                Rating = request.Rating ?? 0
            };

            try
            {
                await _repository.AddAsync(newBook);

                _logger.LogInformation("Book added: {Title} by {Author}", newBook.Title, newBook.Author);

                return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding book: {Title} by {Author}", newBook.Title, newBook.Author);

                return StatusCode(500, $"Internal server error: {ex.InnerException?.Message}");
            }
        }

        /// <summary>
        /// Updates an existing book identified by ID.
        /// </summary>
        /// <param name="id">The ID of the book to update. Must be greater than zero.</param>
        /// <param name="request">The updated book data.</param>
        /// <returns>NoContent on success; otherwise, appropriate error status.</returns>
        [HttpPut("{id}")] 
        public async Task<IActionResult> UpdateBookAsync(int id, 
            [FromBody] BookRequestModel request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id <= 0)
            {
                return BadRequest("Invalid book ID.");
            }

            var existingBook = await _repository.GetByIdAsync(id);

            if (existingBook == null)
            {
                return NotFound($"Book with ID {id} not found.");
            }

            existingBook.Title = request.Title;
            existingBook.Author = request.Author;
            existingBook.YearPublished = request.YearPublished;
            existingBook.Pages = request.Pages;
            existingBook.Rating = request.Rating ?? existingBook.Rating;

            try
            {
                await _repository.UpdateAsync(existingBook);

                _logger.LogInformation("Book updated: ID {Id}", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.InnerException?.Message}");
            }
        }

        /// <summary>
        /// Updates only the rating of an existing book.
        /// </summary>
        /// <param name="id">The ID of the book to update rating for.</param>
        /// <param name="updateRequest">The rating update data.</param>
        /// <returns>NoContent on success; otherwise, appropriate error status.</returns>
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateBooksRating(int id, 
            [FromBody] RateUpdateModel updateRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingBook = await _repository.GetByIdAsync(id);

            if (existingBook == null)
            {
                return NotFound($"Book with ID {id} not found.");
            }

            if (updateRequest.Rating < 0 || updateRequest.Rating > 5)
            {
                return BadRequest("Rating must be between 0 and 5.");
            }

            existingBook.Rating = updateRequest.Rating;

            try
            {
                await _repository.UpdateAsync(existingBook);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.InnerException?.Message}");
            }
        }

        /// <summary>
        /// Deletes a book by its ID.
        /// </summary>
        /// <param name="id">The ID of the book to delete. Must be greater than zero.</param>
        /// <returns>NoContent on success; otherwise, appropriate error status.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id <= 0)
            {
                return BadRequest("Invalid book ID.");
            }

            var book = await _repository.GetByIdAsync(id);

            if (book == null)
            {
                return NotFound($"Book with ID {id} not found.");
            }

            try
            {
                await _repository.DeleteAsync(book);

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.InnerException?.Message}");
            }
        }

        /// <summary>
        /// Searches for books matching given criteria.
        /// </summary>
        /// <param name="searchRequest">The search parameters.</param>
        /// <returns>Books that match the search criteria or NotFound if none found.</returns>
        [HttpGet("search")]
        public async Task<IActionResult> SearchBooks([FromQuery] BookSearchModel searchRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var books = await _repository.GetAllAsync();

            if (!string.IsNullOrEmpty(searchRequest.Title))
            {
                books = books
                    .Where(b => b.Title.Contains(searchRequest.Title, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(searchRequest.Author))
            {
                books = books
                    .Where(b => b.Author.Contains(searchRequest.Author, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (searchRequest.YearPublished.HasValue)
            {
                books = books
                    .Where(b => b.YearPublished == searchRequest.YearPublished.Value)
                    .ToList();
            }

            if (!books.Any())
            {
                return NotFound("No books found matching the search criteria.");
            }

            return Ok(books);
        }
    }
}
