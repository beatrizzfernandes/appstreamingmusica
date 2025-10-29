namespace CreatorPlatform.Api.Models
{
    public class Playlist
    {
        public int Id { get; set; }
        public int CreatorId { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<PlaylistItem> Items { get; set; } = new List<PlaylistItem>();
    }
}
