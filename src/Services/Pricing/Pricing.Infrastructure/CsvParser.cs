using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using Pricing.Application;
using Pricing.Domain;

namespace Pricing.Infrastructure
{
    public class CsvParser : ICsvParser
    {
        public async Task<IEnumerable<PricingRecord>> ParsePricingCsvAsync(Stream stream)
        {
            using var reader = new StreamReader(stream);
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                HeaderValidated = null,
                BadDataFound = null,
                Mode = CsvMode.NoEscape
            };
            using var csv = new CsvReader(reader, config);
            
            var records = new List<PricingRecord>();
            await foreach (var record in csv.GetRecordsAsync<PricingCsvModel>())
            {
                records.Add(new PricingRecord
                {
                    StoreId = record.StoreId,
                    SKU = record.SKU,
                    ProductName = record.ProductName,
                    Price = record.Price,
                    Date = record.Date,
                    Region = record.Region ?? "Unknown"
                });
            }
            return records;
        }
    }

    public class PricingCsvModel
    {
        public required string StoreId { get; set; }
        public required string SKU { get; set; }
        public required string ProductName { get; set; }
        public decimal Price { get; set; }
        public DateTime Date { get; set; }
        public string? Region { get; set; }
    }
}
