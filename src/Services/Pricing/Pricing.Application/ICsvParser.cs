using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Pricing.Domain;

namespace Pricing.Application
{
    public interface ICsvParser
    {
        Task<IEnumerable<PricingRecord>> ParsePricingCsvAsync(Stream stream);
    }
}
