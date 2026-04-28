/****
Tran Hoang Phat - 49.01.104.107
****/

using LibraryDomain.Entities;
using LibraryDomain.Enums;
using System.Diagnostics.CodeAnalysis;

namespace LibraryDomain.Entities
{
    public class Loan
    {
        public Guid Id { get; private set; }
        public DateTime LoanDate { get; private set; }
        public Guid ReaderId { get; private set; }
        public virtual Reader Reader { get; private set; } = null!;
        public Guid IssuedByStaffId { get; private set; }
        public virtual Staff IssuedByStaff { get; private set; } = null!;

        private readonly List<LoanDetail> _details = new();
        public virtual ICollection<LoanDetail> Details => _details.AsReadOnly();

        private Loan() { } 

        [SetsRequiredMembers]
        public Loan(Reader reader, Staff staff)
        {
            Id = Guid.NewGuid();
            ReaderId = reader.Id;
            IssuedByStaffId = staff.Id;
            LoanDate = DateTime.Now;
        }

        public void AddPhysicalItem(BookItem bookItem, int loanDays)
        {
            if (bookItem.Status != BookStatus.Available)
                throw new InvalidOperationException($"This book {bookItem.Barcode} is not available!");

            var detail = new LoanDetail(this.Id, bookItem.Id, LoanDate.AddDays(loanDays));
            _details.Add(detail);

            bookItem.MarkAsLoaned(); 
        }

        public void AddDigitalBook(Guid bookId, string token, int loanDays)
        {
            var dueDate = LoanDate.AddDays(loanDays);

            var detail = new LoanDetail(this.Id, bookId, dueDate, token);
            _details.Add(detail);
        }
    }
}