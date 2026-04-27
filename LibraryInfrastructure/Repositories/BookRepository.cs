using LibraryDomain.Entities;
using LibraryDomain.Enums;
using LibraryDomain.Interfaces;
using LibraryDomain.ValueObjects;
using LibraryInfrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Threading.Tasks;

namespace LibraryInfrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;
        public DbSet<Book> Books { get; set; }
        public BookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<Book?> GetByIdAsync(Guid id)
        {
            return await _context.Books
                .Include(b => b.BookItems)
                .Include(b => b.Publisher)
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Book?> GetByUsernameAsync(string username) => null;
        public async Task<Book?> GetByEmailAsync(string email) => null;
        public async Task<bool> ExistsAsync(string username) => false;

        public async Task<IEnumerable<Book>> GetAllActiveAsync()
        {
            return await _context.Books
                .Include(b => b.BookItems)
                .Include(b => b.Category)
                .Where(b => !b.IsDeleted)
                .ToListAsync();
        }

        public async Task<Book?> GetByIsbnAsync(string isbn)
        {
            return await _context.Books.FirstOrDefaultAsync(b => b.Isbn == new Isbn(isbn));
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Publisher)
                .Include(b => b.BookItems) 
                .ToListAsync();
        }

        public async Task AddAsync(Book book)
        {
            await _context.Books.AddAsync(book);
        }

        public void Update(Book book)
        {
            _context.Books.Update(book);
        }

        public void Delete(Book book)
        {
            _context.Entry(book).Property("IsDeleted").CurrentValue = true;
            _context.Books.Update(book);
        }

        public async Task<IEnumerable<Book>> SearchAsync(string keyword)
        {
            return await _context.Books
                .Include(b => b.Category)    
                .Include(b => b.Publisher)   
                .Include(b => b.BookItems)   
                .Where(b => !b.IsDeleted && (b.Title.Contains(keyword) || b.Author.Contains(keyword)))
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> SearchByTitleAsync(string title)
        {
            return await _context.Books
                .Where(b => b.Title.Contains(title) && !b.IsDeleted)
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetByAuthorAsync(string author)
        {
            return await _context.Books
                .Where(b => b.Author != null && b.Author.Contains(author))
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetByCategoryAsync(Guid categoryId)
        {
            return await _context.Books
                .Where(b => b.CategoryId == categoryId)
                .ToListAsync();
        }

        public async Task<bool> HasAvailableItemsAsync(Guid bookId)
        {
            return await _context.BookItems
                .AnyAsync(bi => bi.BookId == bookId && bi.Status == BookStatus.Available);
        }

        public async Task<bool> HasAvailableCopyAsync(Guid bookId)
        {
            return await HasAvailableItemsAsync(bookId);
        }

        public async Task<BookItem?> GetAvailableItemAsync(Guid bookId, string? barcode = null)
        {
            var query = _context.BookItems
                .Where(bi => bi.BookId == bookId && bi.Status == BookStatus.Available);

            if (!string.IsNullOrEmpty(barcode))
                query = query.Where(bi => bi.Barcode == barcode);

            return await query.FirstOrDefaultAsync();
        }

        public async Task<BookItem?> GetAvailableItemByIdAsync(Guid itemId)
        {
            return await _context.BookItems
                .FirstOrDefaultAsync(bi => bi.Id == itemId && bi.Status == BookStatus.Available && !bi.IsDeleted);
        }

        public async Task<IEnumerable<BookItem>> GetBookItemsAsync(Guid bookId)
        {
            return await _context.BookItems.Where(bi => bi.BookId == bookId).ToListAsync();
        }

        public async Task<int> GetTotalCountAsync() => await _context.Books.CountAsync();

        public async Task<int> CountAsync() => await _context.Books.CountAsync(b => !b.IsDeleted);

        public async Task<int> CountTotalCopiesAsync() => await _context.BookItems.CountAsync();
    }
}