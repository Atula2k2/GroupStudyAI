namespace GroupStudyAI.Models
{
    public class Group
    {
        public int Id { get; set; }

        public string GroupName { get; set; }

        public int LeaderId { get; set; }

        public User Leader { get; set; }
    }
}