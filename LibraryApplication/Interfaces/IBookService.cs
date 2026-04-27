using LibraryApplication.DTOs;
using LibraryDomain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryApplication.Interfaces
{
    public interface IBookService
    {
        Task<BookResponse?> GetBookByIdAsync(Guid id);
        Task<IEnumerable<BookResponse>> GetAllBooksAsync();
        Task<BookItemResponse?> GetAvailableItemAsync(Guid bookId, string? barcode = null);

        Task<IEnumerable<BookResponse>> SearchBooksAsync(string keyword);
        Task<BookResponse> CreateBookAsync(CreateBookRequest request);
        Task UpdateBookAsync(Guid id, UpdateBookRequest request);
        Task DeleteBookAsync(Guid id);
        Task RestoreBookAsync(Guid id);
        Task<bool> IsBookAvailableAsync(Guid bookId);
    }
}