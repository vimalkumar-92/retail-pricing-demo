using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using FastMember;
using Pricing.Domain;
using System.Data;

namespace Pricing.Infrastructure
{
    public class PricingRepository : IPricingRepository
    {
        private readonly PricingDbContext _context;

        public PricingRepository(PricingDbContext context)
        {
            _context = context;
        }

        public async Task<PricingRecord?> GetByIdAsync(int id)
        {
            return await _context.PricingRecords.FindAsync(id);
        }

        public async Task<(IEnumerable<PricingRecord> Items, int TotalCount)> SearchAsync(
            string storeId, 
            string sku, 
            string productName,
            decimal? minPrice,
            decimal? maxPrice,
            string userRegion,
            int page,
            int pageSize)
        {
            var query = _context.PricingRecords.AsQueryable();

            if (userRegion != "Global")
            {
                query = query.Where(p => p.Region == userRegion);
            }


            if (!string.IsNullOrEmpty(storeId))
                query = query.Where(p => p.StoreId.Contains(storeId));

            if (!string.IsNullOrEmpty(sku))
                query = query.Where(p => p.SKU.Contains(sku));

            if (!string.IsNullOrEmpty(productName))
                query = query.Where(p => p.ProductName.Contains(productName));

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);


            var totalCount = await query.CountAsync();
            
            var items = await query
                .OrderByDescending(p => p.Date)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task UpdateAsync(PricingRecord record)
        {
            _context.PricingRecords.Update(record);
            await Task.CompletedTask;
        }

        public async Task AddRangeAsync(IEnumerable<PricingRecord> records)
        {
            await _context.PricingRecords.AddRangeAsync(records);
        }

        public async Task BulkInsertAsync(IEnumerable<PricingRecord> records)
        {
            var connectionString = _context.Database.GetConnectionString();
            if (string.IsNullOrEmpty(connectionString)) return;

            using var bcp = new SqlBulkCopy(connectionString);
            bcp.DestinationTableName = "PricingRecords";
            
            bcp.ColumnMappings.Add("StoreId", "StoreId");
            bcp.ColumnMappings.Add("SKU", "SKU");
            bcp.ColumnMappings.Add("ProductName", "ProductName");
            bcp.ColumnMappings.Add("Price", "Price");
            bcp.ColumnMappings.Add("Date", "Date");
            bcp.ColumnMappings.Add("CreatedAt", "CreatedAt");
            bcp.ColumnMappings.Add("UpdatedAt", "UpdatedAt");
            bcp.ColumnMappings.Add("Region", "Region");

            using var reader = ObjectReader.Create(records, "StoreId", "SKU", "ProductName", "Price", "Date", "CreatedAt", "UpdatedAt", "Region");
            await bcp.WriteToServerAsync(reader);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
