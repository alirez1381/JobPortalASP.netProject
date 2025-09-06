using JobPortal.Areas.Identity.Data;
using JobPortal.Models;
using System;
using Microsoft.EntityFrameworkCore;


namespace JobPortal.IService
{
    public class JobAnalyticsService : IJobAnalyticsService
    {
        private readonly JobPortalContext _db;

        public JobAnalyticsService(JobPortalContext db)
        {
            _db = db;
        }

        private async Task<JobMetricDaily> GetOrCreateTodayAsync(int jobId, DateTime utcToday)
        {
            var metric = await _db.JobMetricsDaily.FirstOrDefaultAsync(x => x.JobId == jobId && x.Date == utcToday);
               

            if (metric == null)
            {
                metric = new JobMetricDaily { JobId = jobId, Date = utcToday };
                _db.JobMetricsDaily.Add(metric);
                // عمداً SaveChanges را اینجا نمی‌زنیم؛ در متدهای اصلی یکجا ذخیره می‌کنیم
            }
            return metric;
        }

        public async Task AddImpressionsAsync(IEnumerable<int> jobIds)
        {
            var today = DateTime.UtcNow.Date;
            var ids = jobIds.Distinct().ToList();
            if (ids.Count == 0) return;

            foreach (var jobId in ids)
            {
                var m = await GetOrCreateTodayAsync(jobId, today);
                m.Impressions += 1;
            }
            await _db.SaveChangesAsync();
        }

        public async Task AddDetailClickAsync(int jobId)
        {
            var today = DateTime.UtcNow.Date;
            var m = await GetOrCreateTodayAsync(jobId, today);
            m.DetailClicks += 1;
            await _db.SaveChangesAsync();
        }

        public async Task AddApplyStartAsync(int jobId)
        {
            var today = DateTime.UtcNow.Date;
            var m = await GetOrCreateTodayAsync(jobId, today);
            m.ApplyStarts += 1;
            await _db.SaveChangesAsync();
        }

        public async Task AddApplicationSubmittedAsync(int jobId)
        {
            var today = DateTime.UtcNow.Date;
            var m = await GetOrCreateTodayAsync(jobId, today);
            m.ApplicationsSubmitted += 1;
            await _db.SaveChangesAsync();
        }
    }

}
