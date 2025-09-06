namespace JobPortal.IService
{
    public interface IJobAnalyticsService
    {

        Task AddImpressionsAsync(IEnumerable<int> jobIds);
        Task AddDetailClickAsync(int jobId);
        Task AddApplyStartAsync(int jobId);
        Task AddApplicationSubmittedAsync(int jobId);
    }
}
