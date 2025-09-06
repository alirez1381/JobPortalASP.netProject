namespace JobPortal.ViewModels
{
    public class EmployerDashboardVM
    {
        public List<JobWithMetricsVM> Jobs { get; set; }
        public JobWithMetricsVM TopByApplications { get; set; }
        public JobWithMetricsVM TopByDetailClicks { get; set; }
        public JobWithMetricsVM TopByCtr { get; set; }
    }
}
