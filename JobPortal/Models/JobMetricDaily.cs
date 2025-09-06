namespace JobPortal.Models
{
    public class JobMetricDaily
    {
        public int Id { get; set; }

        public int JobId { get; set; }
        public Job Job { get; set; }

        public DateTime Date { get; set; } // فقط تاریخ (UTC)

        // شمارنده‌ها
        public int Impressions { get; set; }        // تعداد نمایش در لیست
        public int DetailClicks { get; set; }       // ورود به صفحه جزئیات
        public int ApplyStarts { get; set; }        // ورود به صفحه Apply (GET)
        public int ApplicationsSubmitted { get; set; } // ارسال نهایی اپلیکیشن (POST)
    }

}
