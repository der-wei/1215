namespace WorkExchange.ViewModels
{
    public class WorkerProfileViewModel
    {
        public int Id { get; set; } //User Id

        public string Name { get; set; } // User Name

        public int WorkerId { get; set; }

        public string Country { get; set; }

        public string SelfIntro { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string WorkerLanguages { get; set; }

        public string WorkerSkills { get; set; }

    }
}
