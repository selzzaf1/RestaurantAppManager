using System;

namespace Entities.TableModels
{
    public class Reservation
    {
        public int Id { get; set; }
        public string? CustomerName { get; set; }
        public DateTime ReservationDate { get; set; }
        public int NumberOfGuests { get; set; }
        public string? TableNumber { get; set; }
        public string? Status { get; set; } // Pending, Confirmed, Cancelled
    }
}
