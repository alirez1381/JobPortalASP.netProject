namespace JobPortal.ViewModels
{
    public class JobDtailVM
    {
        public int jobid { get; set; }
        public string jobtitel { get; set; }
        public string ContractType { get; set; }
        public float maxSalary { get; set; }
        public float minSalary { get; set; }
        public DateTime date {  get; set; }
        public  string ExprinceLevel {  get; set; }
        public string aboutjob { get; set; }
        public string email { get; set; }
        public string location { get; set; }
        public byte[] logo { get; set; }
    }
}
