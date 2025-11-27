namespace MusicStore.Models
{
    public class Promotion
    {
        public int PromotionId { get; set; }
        public string PromotionName { get; set; } = string.Empty;
        public int? GenreId { get; set; }
        public string GenreName { get; set; } = string.Empty;
        public decimal DiscountPercent { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
    }
}

