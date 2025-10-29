namespace CreatorPlatform.Api.Models
{
    public class PlaylistItem
    {
        public int PlaylistId { get; set; }
        public int ContentId { get; set; }
        public int OrderIndex { get; set; }

        public Playlist? Playlist { get; set; }
        public Content? Content { get; set; }
    }
}
