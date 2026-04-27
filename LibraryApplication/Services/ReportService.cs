using LibraryApplication.DTOs.Reports;
using LibraryApplication.Interfaces;
using LibraryDomain.Entities;
using LibraryDomain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApplication.Services
{
    public class ReportService : IReportService
    {
        private readonly IBookRepository _bookRepository;
        private readonly ILoanRepository _loanRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IReaderRepository _readerRepository;

        public ReportService(
            IBookRepository bookRepository,
            ILoanRepository loanRepository,
            IPaymentRepository paymentRepository,
            IReaderRepository readerRepository,
            IUnitOfWork unitOfWork)
        {
            _bookRepository = bookRepository;
            _loanRepository = loanRepository;
            _paymentRepository = paymentRepository;
            _readerRepository = readerRepository;
        }

        public async Task<DashboardResponse> GetDashboardSummaryAsync()
        {
            var revenueMoney = await _paymentRepository.GetTotalRevenueAsync(DateTime.MinValue, DateTime.Now);

            return new DashboardResponse
            {
                TotalBooks = await _bookRepository.CountAsync(),
                TotalReaders = await _readerRepository.CountAsync(),
                ActiveLoans = await _loanRepository.CountActiveLoansAsync(),
                OverdueLoans = await _loanRepository.CountOverdueLoansAsync(),
                TotalRevenue = revenueMoney.Amount
            };
        }

        public async Task<IEnumerable<BookRankingResponse>> GetTopBorrowedBooksAsync(int top)
        {
            var rawData = await _loanRepository.GetTopBorrowedBookIdsAsync(top);
            var results = new List<BookRankingResponse>();

            foreach (var item in rawData)
            {
                var book = await _bookRepository.GetByIdAsync(item.BookId);
                results.Add(new BookRankingResponse
                {
                    BookId = item.BookId,
                    BorrowCount = item.Count,
                    Title = book?.Title ?? "N/A",
                    Author = book?.Author ?? "Unknown"
                });
            }

            return results;
        }

        public async Task<RevenueReportResponse> GetRevenueReportAsync(DateTime fromDate, DateTime toDate)
        {
            var totalRevenueMoney = await _paymentRepository.GetTotalRevenueAsync(DateTime.MinValue, DateTime.Now);
            decimal amountValue = totalRevenueMoney.Amount;

            return new RevenueReportResponse
            {
                FromDate = fromDate,
                ToDate = toDate,
                TotalCollected = amountValue,
                
                TotalPending = 0
            };
        }

        public async Task<IEnumerable<ReaderRankingDto>> GetHighRiskReadersAsync(int top)
        {
            var readerIds = await _readerRepository.GetTopRiskReaderIdsAsync(top);

            return readerIds.Select(id => new ReaderRankingDto
            {
                ReaderId = id,
                FullName = "Fetching..."
            }).ToList();
        }

        public async Task<decimal> GetCirculationRateAsync()
        {
            var totalCopies = await _bookRepository.CountTotalCopiesAsync();
            var loanedCopies = await _loanRepository.CountActiveLoansAsync();

            if (totalCopies == 0) return 0;
            return Math.Round((decimal)loanedCopies / totalCopies * 100, 2);
        }
    }
}