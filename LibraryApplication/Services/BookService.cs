using AutoMapper;
using LibraryApplication.DTOs;
using LibraryApplication.Interfaces;
using LibraryDomain.Entities;
using LibraryDomain.Enums;
using LibraryDomain.Exceptions;
using LibraryDomain.Interfaces;
using LibraryDomain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryApplication.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly List<BookItem> _bookItems = new();
        public virtual ICollection<BookItem> BookItems => _bookItems.AsReadOnly();
        private readonly IPublisherRepository _publisherRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ISupplierRepository _supplierRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BookService(IBookRepository bookRepository, IPublisherRepository publisherRepository, ICategoryRepository categoryRepository, ISupplierRepository supplierRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _bookRepository = bookRepository;
            _publisherRepository = publisherRepository;
            _categoryRepository = categoryRepository;
            _supplierRepository = supplierRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        /*GetBookByIdAsync*/

        public async Task<BookResponse?> GetBookByIdAsync(Guid id)
        {
            var book = await _bookRepository.GetByIdAsync(id);

            if (book == null) throw new EntityNotFoundException("Book", id);
            
            return _mapper.Map<BookResponse>(book);
        }
        
        public async Task<IEnumerable<BookResponse>> GetAllBooksAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<BookResponse>>(books);
        }

        public async Task<BookItemResponse?> GetAvailableItemAsync(Guid bookId, string? barcode = null)
        {
            var item = await _bookRepository.GetAvailableItemAsync(bookId, barcode);

            return _mapper.Map<BookItemResponse?>(item);
        }

        public async Task<IEnumerable<BookResponse>> SearchBooksAsync(string keyword)
        {
            var books = await _bookRepository.SearchAsync(keyword);
            return _mapper.Map<IEnumerable<BookResponse>>(books);
        }

        public async Task<BookResponse> CreateBookAsync(CreateBookRequest request)
        {
            var existingBook = await _bookRepository.GetByIsbnAsync(request.Isbn);
            if (existingBook != null)
                throw new DomainException($"Sách với ISBN {request.Isbn} đã tồn tại.");

            var publisher = await _publisherRepository.GetByIdAsync(request.PublisherId)
                ?? throw new EntityNotFoundException("Publisher", request.PublisherId);

            var category = await _categoryRepository.GetByIdAsync(request.CategoryId)
                ?? throw new EntityNotFoundException("Category", request.CategoryId);

            var supplier = await _supplierRepository.GetByIdAsync(request.SupplierId)
                ?? throw new EntityNotFoundException("Supplier", request.SupplierId);

            var isbn = new Isbn(request.Isbn);
            var book = new Book(request.Title, new Isbn(request.Isbn), publisher, supplier, category, false);
            book.Description = request.Description;
            book.Author = request.Author;


            if (request.IsDigital)
            {
                book.MarkAsDigital(request.DigitalUrl ?? "", DateTime.Now.AddYears(1));
            }
            else
            {
                for (int i = 1; i <= request.InitialCopies; i++)
                {
                    string barcode = $"{request.Isbn}-{i:D3}";  book.AddBookItem(barcode, request.DefaultShelf ?? "Kệ chờ");
                }
            }

            await _bookRepository.AddAsync(book);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<BookResponse>(book);
        }

        public async Task UpdateBookAsync(Guid id, UpdateBookRequest request)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null) throw new EntityNotFoundException("Book", id);

            _mapper.Map(request, book);

            _bookRepository.Update(book);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteBookAsync(Guid id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null)
                throw new EntityNotFoundException("Book", id);

            if (book.BookItems.Any(bi =>
                bi.Status == BookStatus.Loaned ||
                bi.Status == BookStatus.Reserved))
            {
                throw new DomainException("Cannot delete book while it is in use.");
            }
            book.SoftDelete();

            _bookRepository.Update(book);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RestoreBookAsync(Guid id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null)
                throw new EntityNotFoundException("Book", id);

            if (!book.IsDeleted)
                throw new DomainException("Book is not deleted.");

            book.Restore();

            _bookRepository.Update(book);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> IsBookAvailableAsync(Guid bookId)
        {
            var book = await _bookRepository.GetByIdAsync(bookId);
            if (book == null) return false;

            return await _bookRepository.HasAvailableCopyAsync(bookId);
        }
    }
}