namespace JobPortal.ViewModels
{
    public class JobWithMetricsVM
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }
        public string CompanyStutus { get; set; }
        public DateTime Created { get; set; }

        // آمار
        public int Impressions { get; set; }
        public int DetailClicks { get; set; }
        public int ApplyStarts { get; set; }
        public int ApplicationsSubmitted { get; set; }

        public double CTR => Impressions == 0 ? 0 : (double)DetailClicks / Impressions * 100;
    }
}
