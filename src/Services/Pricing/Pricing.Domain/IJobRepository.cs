using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Pricing.Domain
{
    public interface IJobRepository
    {
        Task<UploadJob?> GetByIdAsync(Guid id);
        Task<IEnumerable<UploadJob>> GetAllAsync();
        Task AddAsync(UploadJob job);
        Task UpdateAsync(UploadJob job);
        Task<UploadJob?> GetNextPendingJobAsync();
    }
}
