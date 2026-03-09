using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Pricing.Application;
using Pricing.Domain;

namespace Pricing.Infrastructure
{
    public class PricingBackgroundWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<PricingBackgroundWorker> _logger;

        public PricingBackgroundWorker(IServiceProvider serviceProvider, ILogger<PricingBackgroundWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Pricing Background Worker is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var jobRepo = scope.ServiceProvider.GetRequiredService<IJobRepository>();
                        var pricingRepo = scope.ServiceProvider.GetRequiredService<IPricingRepository>();
                        var csvParser = scope.ServiceProvider.GetRequiredService<ICsvParser>();

                        var job = await jobRepo.GetNextPendingJobAsync();

                        if (job != null)
                        {
                            _logger.LogInformation($"Processing job {job.Id}: {job.FileName}");
                            job.Status = "Processing";
                            await jobRepo.UpdateAsync(job);

                            try
                            {
                                if (File.Exists(job.FilePath))
                                {
                                    using var stream = File.OpenRead(job.FilePath);
                                    var records = await csvParser.ParsePricingCsvAsync(stream);
                                    var recordList = records.ToList();
                                    
                                    job.TotalRecords = recordList.Count;
                                    await jobRepo.UpdateAsync(job);

                                    await pricingRepo.BulkInsertAsync(recordList);

                                    job.Status = "Completed";
                                    job.ProcessedRecords = recordList.Count;
                                    job.CompletedAt = DateTime.UtcNow;
                                }
                                else
                                {
                                    job.Status = "Failed";
                                    job.ErrorMessage = "Source file not found.";
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, $"Error processing job {job.Id}");
                                job.Status = "Failed";
                                job.ErrorMessage = ex.Message;
                            }

                            await jobRepo.UpdateAsync(job);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in background worker loop.");
                }

                await Task.Delay(5000, stoppingToken); // Wait 5 seconds before next poll
            }

            _logger.LogInformation("Pricing Background Worker is stopping.");
        }
    }
}
