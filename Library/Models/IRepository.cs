namespace Library.Models
{
    /// <summary>
    /// Defines a generic repository interface for managing entities of type <typeparamref name="T"/>.
    /// </summary>
    /// <remarks>This interface provides asynchronous methods for common data access operations, such as
    /// retrieving, adding, updating, and deleting entities. It also includes a method for obtaining the next available
    /// unique identifier.</remarks>
    /// <typeparam name="T">The type of entity managed by the repository. Must be a reference type.</typeparam>
    public interface IRepository<T> 
        where T : class
    {
        /// <summary>
        /// Asynchronously retrieves all items of type <typeparamref name="T"/>.
        /// </summary>
        /// <remarks>The returned list may be empty if no items are available.</remarks>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of all items of type
        /// <typeparamref name="T"/>.</returns>
        Task<List<T>> GetAllAsync();

        /// <summary>
        /// Retrieves an entity of type <typeparamref name="T"/> by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the entity to retrieve. Must be a positive integer.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the entity of type <typeparamref
        /// name="T"/>  if found; otherwise, <see langword="null"/>.</returns>
        Task<T?> GetByIdAsync(int id);

        /// <summary>
        /// Asynchronously adds the specified entity to the data store.
        /// </summary>
        /// <param name="entity">The entity to add. Cannot be <see langword="null"/>.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task AddAsync(T entity);

        /// <summary>
        /// Updates the specified entity asynchronously in the data store.
        /// </summary>
        /// <param name="entity">The entity to update. Cannot be <see langword="null"/>.</param>
        /// <returns>A task that represents the asynchronous update operation.</returns>
        Task UpdateAsync(T entity);

        /// <summary>
        /// Asynchronously deletes the specified entity from the data store.
        /// </summary>
        /// <param name="entity">The entity to delete. Cannot be <see langword="null"/>.</param>
        /// <returns>A task that represents the asynchronous delete operation.</returns>
        Task DeleteAsync(T entity);

        /// <summary>
        /// Asynchronously retrieves the next available unique identifier.
        /// </summary>
        /// <remarks>This method ensures that each call returns a unique identifier, which can be used for
        /// operations requiring distinct values.</remarks>
        /// <returns>A task that represents the asynchronous operation. The task result contains the next unique identifier as an
        /// integer.</returns>
        Task<int> GetNextIdAsync();
    }
}
