using LibraryApplication.DTOs.Reservevations;
using LibraryDomain.Exceptions;
using LibraryDomain.Interfaces;
using LibraryApplication.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApplication.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IReaderRepository _readerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ReservationService(
        IReservationRepository reservationRepository,
        IBookRepository bookRepository,
        IReaderRepository readerRepository,
        IUnitOfWork unitOfWork)
        {
            _reservationRepository = reservationRepository;
            _bookRepository = bookRepository;
            _readerRepository = readerRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task ReserveBookAsync(ReserveBookRequest request)
        {
            var reader = await _readerRepository.GetByIdAsync(request.ReaderId)
                ?? throw new EntityNotFoundException("Reader", request.ReaderId);

            if (reader.HasOverdueLoans())
                throw new DomainException("Cant reserve books with overdue loans.");

            var bookItem = await _bookRepository.GetAvailableItemAsync(request.BookId, request.Barcode);

            if (bookItem == null)
                throw new DomainException("No available copies of the book.");

            var reservation = new Reservation(reader, bookItem);

            await _reservationRepository.AddAsync(reservation);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task CancelReservationAsync(Guid reservationId)
        {
            var res = await _reservationRepository.GetByIdAsync(reservationId)
                ?? throw new EntityNotFoundException("Reservation", reservationId);

            res.Cancel();
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
