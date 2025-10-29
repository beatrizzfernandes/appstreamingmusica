namespace CreatorPlatform.Maui.Models
{
    public class Content
    {
        public int Id { get; set; }
        public int CreatorId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Url { get; set; } = "";
        public int DurationSeconds { get; set; }
        public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
    }
}
