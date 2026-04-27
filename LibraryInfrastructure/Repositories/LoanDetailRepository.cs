using LibraryDomain.Entities;
using LibraryDomain.Interfaces;
using LibraryInfrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryInfrastructure.Repositories
{
    public class LoanDetailRepository : GenericRepository<LoanDetail>, ILoanDetailRepository
    {
        public LoanDetailRepository(LibraryDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<LoanDetail>> GetOverdueDetailsAsync()
        {
            return await _context.LoanDetails
                .Include(d => d.BookItem)
                .Include(d => d.Loan)
                .Where(d => d.ReturnDate == null && DateTime.Now > d.DueDate)
                .ToListAsync();
        }
    }
}