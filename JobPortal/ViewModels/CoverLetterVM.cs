namespace JobPortal.ViewModels
{
    public class CoverLetterVM
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserPhoneNumber { get; set; }
        public string UserLocation { get; set; }
        public string Email { get; set; }
        public string Letter { get; set; }
        public string ResumePath { get; set; }
        public byte[] image { get; set; }

        // اطلاعات شغل هم میتونی نمایش بدی
        public string JobTitle { get; set; }
        public string CompanyName { get; set; }


    }
}
