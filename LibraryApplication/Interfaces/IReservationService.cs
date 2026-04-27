using LibraryApplication.DTOs.Reservevations;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApplication.Interfaces
{
    public interface IReservationService
    {
        Task ReserveBookAsync(ReserveBookRequest request);
        Task CancelReservationAsync(Guid reservationId);
    }
}
