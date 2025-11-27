namespace MusicStore.Models
{
    public class Record
    {
        public int RecordId { get; set; }
        public string RecordName { get; set; } = string.Empty;
        public string ArtistName { get; set; } = string.Empty;
        public int PublisherId { get; set; }
        public string PublisherName { get; set; } = string.Empty;
        public int TrackCount { get; set; }
        public int GenreId { get; set; }
        public string GenreName { get; set; } = string.Empty;
        public int PublicationYear { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SalePrice { get; set; }
        public int Quantity { get; set; }
        public bool IsNewRelease { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

