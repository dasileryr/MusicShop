namespace MusicStore.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string UserType { get; set; } = string.Empty; // Employee или Customer
        public decimal TotalSpent { get; set; }
        public decimal DiscountPercent { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

