using Microsoft.EntityFrameworkCore;

namespace Library.Models
{
    /// <summary>
    /// Provides methods for managing <see cref="Book"/> entities in the database.
    /// </summary>
    /// <remarks>This repository offers asynchronous operations for retrieving, adding, updating, and deleting
    /// <see cref="Book"/> entities, as well as generating the next available unique identifier for a book. All methods
    /// interact with the underlying database context (<see cref="LibraryContext"/>).</remarks>
    public class BookRepository(LibraryContext context) 
        : IRepository<Book>
    {
        /// <summary>
        /// The default ID value used when no books exist in the database.
        /// </summary>
        private const int DEFAULT_STARTING_ID = 1000;

        private readonly LibraryContext _context = context;

        /// <summary>
        /// Asynchronously retrieves all books from the database, ordered by their titles.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of  <see cref="Book"/>
        /// objects, ordered alphabetically by title. If no books are found, the list will be empty.</returns>
        public async Task<List<Book>> GetAllAsync()
        {
            return await _context.Books
                .OrderBy(b => b.Title)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves a book by its unique identifier asynchronously.
        /// </summary>
        /// <remarks>This method queries the database for a book with the specified identifier. If no
        /// matching book is found, the method returns <see langword="null"/>.</remarks>
        /// <param name="id">The unique identifier of the book to retrieve. Must be a positive integer.</param>
        /// <returns>A <see cref="Book"/> object if a book with the specified <paramref name="id"/> exists;  otherwise, <see
        /// langword="null"/>.</returns>
        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        /// <summary>
        /// Asynchronously adds a new book entity to the database context and saves the changes.
        /// </summary>
        /// <param name="entity">The <see cref="Book"/> entity to add. Cannot be <see langword="null"/>.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public async Task AddAsync(Book entity)
        {
            await _context.Books.AddAsync(entity);

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Updates the specified book entity in the database asynchronously.
        /// </summary>
        /// <remarks>This method updates the state of the provided book entity in the database context and
        /// saves the changes. Ensure that the entity being updated is tracked by the context or has a valid primary
        /// key.</remarks>
        /// <param name="entity">The book entity to update. Must not be <see langword="null"/>.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public async Task UpdateAsync(Book entity)
        {
            _context.Books.Update(entity);

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Deletes the specified book entity from the database asynchronously.
        /// </summary>
        /// <remarks>This method removes the specified book entity from the database context and persists
        /// the changes. Ensure that the provided entity is tracked by the context before calling this method.</remarks>
        /// <param name="entity">The book entity to delete. This parameter cannot be null.</param>
        /// <returns>A task that represents the asynchronous delete operation.</returns>
        public async Task DeleteAsync(Book entity)
        {
            _context.Books.Remove(entity);

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Asynchronously retrieves the next available unique identifier for a book.
        /// </summary>
        /// <remarks>This method calculates the next identifier by finding the maximum existing book ID in
        /// the database and incrementing it by one. If no books exist, the default starting ID is
        /// <c>DEFAULT_STARTING_ID</c> + 1.</remarks>
        /// <returns>A task that represents the asynchronous operation. The task result contains the next available unique
        /// identifier for a book.</returns>
        public async Task<int> GetNextIdAsync()
        {
            int nextId = await _context.Books
                .Select(b => b.Id)
                .DefaultIfEmpty(DEFAULT_STARTING_ID)
                .MaxAsync() + 1;

            return nextId;
        }
    }
}
