using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Pricing.Domain;

namespace Pricing.Infrastructure
{
    public class JobRepository : IJobRepository
    {
        private readonly PricingDbContext _context;

        public JobRepository(PricingDbContext context)
        {
            _context = context;
        }

        public async Task<UploadJob?> GetByIdAsync(Guid id)
        {
            return await _context.UploadJobs.FindAsync(id);
        }

        public async Task<IEnumerable<UploadJob>> GetAllAsync()
        {
            return await _context.UploadJobs.OrderByDescending(j => j.CreatedAt).ToListAsync();
        }

        public async Task AddAsync(UploadJob job)
        {
            await _context.UploadJobs.AddAsync(job);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(UploadJob job)
        {
            _context.UploadJobs.Update(job);
            await _context.SaveChangesAsync();
        }

        public async Task<UploadJob?> GetNextPendingJobAsync()
        {
            return await _context.UploadJobs
                .Where(j => j.Status == "Pending")
                .OrderBy(j => j.CreatedAt)
                .FirstOrDefaultAsync();
        }
    }
}
