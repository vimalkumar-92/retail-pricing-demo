using System;
using System.ComponentModel.DataAnnotations;

namespace Pricing.Domain
{
    public class PricingRecord
    {
        public int Id { get; set; }
        public required string StoreId { get; set; }
        public required string SKU { get; set; }
        public required string ProductName { get; set; }
        public decimal Price { get; set; }
        public DateTime Date { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public required string Region { get; set; } // e.g., "North America", "Europe"

        [Timestamp]
        public byte[] RowVersion { get; set; } = System.Array.Empty<byte>();
    }
}
