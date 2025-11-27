namespace MusicStore.Models
{
    public class Sale
    {
        public int SaleId { get; set; }
        public int RecordId { get; set; }
        public string RecordName { get; set; } = string.Empty;
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal SalePrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal FinalPrice { get; set; }
        public DateTime SaleDate { get; set; }
    }
}

