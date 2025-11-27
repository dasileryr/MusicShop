namespace MusicStore.Models
{
    public class Reservation
    {
        public int ReservationId { get; set; }
        public int RecordId { get; set; }
        public string RecordName { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime ReservationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsActive { get; set; }
    }
}

