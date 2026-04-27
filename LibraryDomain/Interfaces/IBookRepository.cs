using LibraryDomain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryDomain.ValueObjects;
namespace LibraryDomain.Interfaces
{
    public interface IBookRepository : IGenericRepository<Book>
    {
        Task<Book?> GetByIdAsync(Guid id);
        Task<Book?> GetByUsernameAsync(string username);
        Task<Book?> GetByEmailAsync(string email);

        Task<IEnumerable<Book>> GetAllActiveAsync();
        Task AddAsync(Book book);
        void Update(Book book);
        void Delete(Book book);
        Task<bool> ExistsAsync(string username);

        Task<Book?> GetByIsbnAsync(string isbn);
        Task<IEnumerable<Book>> GetAllAsync();

        Task<IEnumerable<Book>> SearchAsync(string keyword);
        Task<bool> HasAvailableCopyAsync(Guid bookId);

        Task<IEnumerable<Book>> SearchByTitleAsync(string title);
        Task<IEnumerable<Book>> GetByAuthorAsync(string author);
        Task<IEnumerable<Book>> GetByCategoryAsync(Guid categoryId);


        Task<bool> HasAvailableItemsAsync(Guid bookId);

        Task<BookItem?> GetAvailableItemAsync(Guid bookId, string? barcode = null);
        Task<BookItem?> GetAvailableItemByIdAsync(Guid itemId);
        Task<IEnumerable<BookItem>> GetBookItemsAsync(Guid bookId);

        Task<int> GetTotalCountAsync();
        Task<int> CountAsync();
        Task<int> CountTotalCopiesAsync();
    }
}