using Microsoft.AspNetCore.Mvc;
using Pricing.Domain;
using Pricing.Application;
using Pricing.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Pricing.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PricingController : ControllerBase
    {
        private readonly IPricingRepository _repository;
        private readonly IJobRepository _jobRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICsvParser _csvParser;

        public PricingController(IPricingRepository repository, 
            IJobRepository jobRepository, 
            IUserRepository userRepository,
            ICsvParser csvParser)
        {
            _repository = repository;
            _jobRepository = jobRepository;
            _userRepository = userRepository;
            _csvParser = csvParser;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<PricingRecord>>> GetPrices(
            [FromQuery] string? storeId, 
            [FromQuery] string? sku, 
            [FromQuery] string? productName,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            // Fetch User Region from Identity (Simplification: using a default if not found)
            var userEmail = User.Identity?.Name ?? "admin@retailpricing.com";
            var user = await _userRepository.GetByEmailAsync(userEmail);
            var userRegion = user?.Region ?? "Global";

            var (items, totalCount) = await _repository.SearchAsync(
                storeId ?? "", 
                sku ?? "", 
                productName ?? "",
                minPrice,
                maxPrice,
                userRegion,
                page,
                pageSize);

            return Ok(new PagedResult<PricingRecord>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PricingRecord>> GetPrice(int id)
        {
            var record = await _repository.GetByIdAsync(id);
            if (record == null) return NotFound();
            return Ok(record);
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var job = new UploadJob
            {
                FileName = file.FileName,
                FilePath = filePath,
                Status = "Pending"
            };

            await _jobRepository.AddAsync(job);

            return Ok(new { jobId = job.Id, status = job.Status });
        }

        [HttpGet("jobs")]
        public async Task<ActionResult<IEnumerable<UploadJob>>> GetJobs()
        {
            var jobs = await _jobRepository.GetAllAsync();
            return Ok(jobs);
        }

        [HttpGet("jobs/{id}")]
        public async Task<ActionResult<UploadJob>> GetJobStatus(Guid id)
        {
            var job = await _jobRepository.GetByIdAsync(id);
            if (job == null) return NotFound();
            return Ok(job);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePrice(int id, [FromBody] PricingRecord record)
        {
            if (id != record.Id) return BadRequest();
            
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return NotFound();

            try 
            {
                var previousPrice = existing.Price;
                existing.Price = record.Price;
                existing.UpdatedAt = DateTime.UtcNow;
                existing.RowVersion = record.RowVersion; 

                await _repository.UpdateAsync(existing);
                await _repository.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict("The data has been modified by another user. Please refresh and try again.");
            }
        } 
    }
}
