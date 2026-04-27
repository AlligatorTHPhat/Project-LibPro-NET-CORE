using AutoMapper;
using LibraryApplication.DTOs.Loans;
using LibraryApplication.Interfaces;
using LibraryDomain.Entities;
using LibraryDomain.Enums;
using LibraryDomain.Exceptions;
using LibraryDomain.Interfaces;
using LibraryDomain.ValueObjects;
using static LibraryApplication.DTOs.Loans.CreateLoanRequest;

namespace LibraryApplication.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IReaderRepository _readerRepository;
        private readonly IStaffRepository _staffRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IReservationRepository _reservationRepository;
        private readonly IPaymentService _paymentService;
        private readonly IAuditRepository _auditRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public LoanService(
            ILoanRepository loanRepository,
            IReaderRepository readerRepository,
            IStaffRepository staffRepository,
            IBookRepository bookRepository,
            IReservationRepository reservationRepository,
            IPaymentService paymentService,
            IAuditRepository auditRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _loanRepository = loanRepository;
            _readerRepository = readerRepository;
            _staffRepository = staffRepository;
            _bookRepository = bookRepository;
            _reservationRepository = reservationRepository;
            _paymentService = paymentService;
            _auditRepository = auditRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        private const string SYSTEM_STAFF_ID = "A559CD4B-58FC-44FF-877D-92662600955C";

        private decimal CalculateFine(LoanDetail detail)
        {
            if (!detail.IsOverdue()) return 0;

            var overdueDays = (DateTime.Now - detail.DueDate).Days;
            return overdueDays * 5000;
        }

        public async Task<LoanResponse> CreateOnlineLoanAsync(OnlineLoanRequest request, Guid readerAccountId)
        {
            //var reader = await _readerRepository.GetByIdAsync(readerId);
            var reader = await _readerRepository.GetByAccountIdAsync(readerAccountId);
            var staff = await _staffRepository.GetByIdAsync(Guid.Parse(SYSTEM_STAFF_ID));

            if (reader == null) throw new Exception($"Không tìm thấy Độc giả với ID: {readerAccountId}");
            if (staff == null) throw new Exception($"Cant found system Librarian yet");
            var loan = new Loan(reader, staff);

            foreach (var item in request.BookItemsId)
            {
                if (item.IsDigital)
                {
                    // Logic sách số...
                    loan.AddDigitalBook(item.BookId, Guid.NewGuid().ToString(), request.LoanDays);
                }
                else
                {
                    // Logic sách vật lý...
                    var bookItem = await _bookRepository.GetAvailableItemAsync(item.BookId, item.Barcode);
                    loan.AddPhysicalItem(bookItem, request.LoanDays);
                }
            }

            await _loanRepository.AddAsync(loan);
            await _unitOfWork.SaveChangesAsync();

            var loanWithData = await _loanRepository.GetByIdAsync(loan.Id);
            return _mapper.Map<LoanResponse>(loanWithData);
        }

        public async Task<LoanResponse> CreateDirectLoanAsync(DirectLoanRequest request, Guid staffAccountId)
        {
            var reader = await _readerRepository.GetByIdAsync(request.ReaderId);
            if (reader == null) throw new Exception($"Độc giả với ID {request.ReaderId} không tồn tại.");

            var staff = await _staffRepository.GetByAccountIdAsync(staffAccountId);
            if (staff == null) throw new Exception("Không xác định được nhân viên thực hiện giao dịch.");

            var loan = new Loan(reader, staff);

            foreach (var item in request.BookItemsId) 
            {
                if (item.IsDigital)
                {
                    loan.AddDigitalBook(item.BookId, Guid.NewGuid().ToString(), request.LoanDays);
                }
                else
                {
                    var bookItem = await _bookRepository.GetAvailableItemAsync(item.BookId, item.Barcode);

                    if (bookItem == null)
                        throw new Exception($"Sách với Barcode {item.Barcode} hiện không sẵn sàng để mượn.");
                    loan.AddPhysicalItem(bookItem, request.LoanDays);
                }
            }

            await _loanRepository.AddAsync(loan);
            await _unitOfWork.SaveChangesAsync();

            var loanWithData = await _loanRepository.GetByIdAsync(loan.Id);
            return _mapper.Map<LoanResponse>(loanWithData);
        }
        public async Task<LoanResponse> CreateLoanAsync(CreateLoanRequest request)
        {
            var reader = await _readerRepository.GetByIdAsync(request.ReaderId);
            var staff = await _staffRepository.GetByIdAsync(request.StaffId);

            if (reader == null) throw new EntityNotFoundException("Reader", request.ReaderId);
            if (staff == null) throw new EntityNotFoundException("Staff", request.StaffId);

            var loan = new Loan(reader, staff);

            foreach (var item in request.BookItemsId)
            {
                if (item.IsDigital)
                {
                    var book = await _bookRepository.GetByIdAsync(item.BookId);
                    if (book == null || string.IsNullOrEmpty(book.DigitalFilePath))
                        throw new DomainException($"Sách số {item.BookId} không khả dụng.");

                    var accessToken = Guid.NewGuid().ToString();
                    loan.AddDigitalBook(item.BookId, accessToken, request.LoanDays);
                }
                else
                {
                    var bookItem = await _bookRepository.GetAvailableItemAsync(item.BookId, item.Barcode);

                    if (bookItem == null)
                        throw new DomainException($"Book with Barcode {item.Barcode} is not available or does not exist.");

                    loan.AddPhysicalItem(bookItem, request.LoanDays);

                    var readyReservation = await _reservationRepository.GetReadyReservationByBookItemAsync(bookItem.Id);
                    if (readyReservation != null)
                    {
                        readyReservation.Complete();
                        _reservationRepository.Update(readyReservation);
                    }
                }
            }

            await _loanRepository.AddAsync(loan);
            await _unitOfWork.SaveChangesAsync();
            var loanWithData = await _loanRepository.GetByIdAsync(loan.Id);
            return _mapper.Map<LoanResponse>(loanWithData);
        }

        public async Task UpdateStatusAsync(UpdateLoanStatusRequest request)
        {
            var detail = await _loanRepository.GetDetailByIdAsync(request.LoanDetailId);
            if (detail == null) throw new EntityNotFoundException("LoanDetail", request.LoanDetailId);

            detail.UpdateStatus(request.NewStatus); //, request.Note);

            if (request.NewStatus == LoanStatus.Returned)
                detail.BookItem.MarkAsAvailable();
            

            if (detail.IsOverdue())
                await _paymentService.CreateFineAsync(detail.Id, CalculateFine(detail));
            
            await _auditRepository.AddAsync(new AuditLog(
                Guid.Empty, "Librarian_A", "UpdateStatus", "LoanDetail",
                detail.Id.ToString(), "OldStatus", request.NewStatus.ToString()));
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task ReturnPhysicalBookAsync(Guid loanDetailId)
        {
            var detail = await _loanRepository.GetDetailByIdAsync(loanDetailId);
            if (detail == null) throw new Exception("Không tìm thấy thông tin mượn.");

            // Kiểm tra loại sách
            if (detail.AccessToken != null) // Hoặc dựa vào flag IsDigital nếu bạn có
                throw new Exception("Sách số không thể trả tại quầy theo cách này.");

            // Tính toán tiền phạt nếu quá hạn (Logic bạn đã có trong LoanDetail.cs)
            detail.ProcessReturn(dailyFineRate: 5000);

            // Quan trọng: Cập nhật trạng thái BookItem về Available
            if (detail.BookItem != null)
            {
                detail.BookItem.MarkAsAvailable();
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task ReturnDigitalBookAsync(Guid loanDetailId, Guid readerId)
        {
            var detail = await _loanRepository.GetDetailByIdAsync(loanDetailId);

            var loan = await _loanRepository.GetByIdAsync(detail.LoanId);
            if (loan.ReaderId != readerId) throw new Exception("Bạn không có quyền trả sách này.");

            if (string.IsNullOrEmpty(detail.AccessToken))
                throw new Exception("Đây không phải là sách số.");

            detail.ReturnBook(Money.Zero());

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task ReturnBookAsync(Guid loanDetailId)
        {
            var detail = await _unitOfWork.LoanDetails.GetByIdAsync(loanDetailId);
            if (detail == null) throw new Exception("Cant find loan detail.");

            var bookItem = await _unitOfWork.BookItems.GetByIdAsync(detail.BookItemId);
            if (bookItem != null)
            {
                bookItem.MarkAsAvailable();
            }

            detail.ProcessReturn(5000);

            if (detail.FineAmount.Amount > 0)
            {
                await _paymentService.CreateFineAsync(detail.Id, detail.FineAmount.Amount);
            }

            var reservation = await _reservationRepository.GetNextPendingReservationAsync(detail.BookItemId);
            if (reservation != null)
            {
                reservation.NotifyAvailable();
                _reservationRepository.Update(reservation);
            }


            var loan = await _loanRepository.GetByIdAsync(detail.LoanId);
            var reader = await _readerRepository.GetByIdAsync(loan.ReaderId);
            await _unitOfWork.CompleteAsync();
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<LoanResponse>> GetReaderLoanHistoryAsync(Guid readerId)
        {
            var loans = await _loanRepository.GetByReaderIdAsync(readerId);
            return _mapper.Map<IEnumerable<LoanResponse>>(loans);
        }

        public async Task ExtendLoanAsync(Guid loanDetailId, int extraDays)
        {
            var detail = await _loanRepository.GetDetailByIdAsync(loanDetailId);

            if (detail == null)
                throw new EntityNotFoundException("LoanDetail", loanDetailId);

            if (detail.IsOverdue())
                throw new DomainException("Book is overdue.");

            var readyRes = await _reservationRepository.GetReadyReservationByBookItemAsync(detail.BookItemId);
            if (readyRes != null)
                throw new DomainException("Cannot extend loan because there is a pending reservation for this book.");

            detail.ExtendDueDate(extraDays);

            await _auditRepository.AddAsync(new AuditLog(
                Guid.Empty, "System/Librarian", "ExtendLoan", "LoanDetail",
                detail.Id.ToString(), $"OldDueDate: {detail.DueDate.AddDays(-extraDays)}", $"NewDueDate: {detail.DueDate}"));

            //loanRepository.Update(detail.Loan);
            await _unitOfWork.CompleteAsync();
            await _unitOfWork.SaveChangesAsync();
        }
    }
}