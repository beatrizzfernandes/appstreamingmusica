using CreatorPlatform.Maui.Models;


namespace CreatorPlatform.Maui.Data
{
    public interface IPlaylistRepository
    {
        Task<Playlist?> GetByIdAsync(int id);
        Task<IEnumerable<Playlist>> GetByCreatorAsync(int creatorId);
        Task<int> CreateAsync(Playlist playlist);
        Task UpdateAsync(Playlist playlist);
        Task DeleteAsync(int id);

        Task AddItemAsync(int playlistId, int contentId, int orderIndex);
        Task RemoveItemAsync(int playlistId, int contentId);
        Task<IEnumerable<Content>> GetItemsAsync(int playlistId);
    }
}
