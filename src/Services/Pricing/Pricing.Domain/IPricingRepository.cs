using System.Collections.Generic;
using System.Threading.Tasks;

namespace Pricing.Domain
{
    public interface IPricingRepository
    {
        Task<PricingRecord?> GetByIdAsync(int id);
        Task<(IEnumerable<PricingRecord> Items, int TotalCount)> SearchAsync(
            string storeId, 
            string sku, 
            string productName,
            decimal? minPrice,
            decimal? maxPrice,
            string userRegion,
            int page,
            int pageSize);
        Task UpdateAsync(PricingRecord record);
        Task AddRangeAsync(IEnumerable<PricingRecord> records);
        Task BulkInsertAsync(IEnumerable<PricingRecord> records);
        Task SaveChangesAsync();
    }
}
