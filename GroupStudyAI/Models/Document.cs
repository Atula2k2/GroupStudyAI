namespace GroupStudyAI.Models
{
    public class Document
    {
        public int Id { get; set; }

        public string FileName { get; set; } = "";

        public string FilePath { get; set; } = "";

        public int GroupId { get; set; }

        public Group Group { get; set; }
    }
}