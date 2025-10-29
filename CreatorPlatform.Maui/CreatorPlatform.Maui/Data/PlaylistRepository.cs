using CreatorPlatform.Maui.Models;
using Dapper;
using Microsoft.Data.Sqlite;

namespace CreatorPlatform.Maui.Data
{
    public class PlaylistRepository : IPlaylistRepository
    {
        private SqliteConnection Conn() => Database.Open();

        public async Task<Playlist?> GetByIdAsync(int id)
        {
            using var cn = Conn(); cn.Open();
            var p = await cn.QuerySingleOrDefaultAsync<Playlist>(
                "SELECT * FROM Playlists WHERE Id=@id", new { id });
            if (p is null) return null;
            p.Items = (await GetItemsAsync(id)).ToList();
            return p;
        }

        public async Task<IEnumerable<Playlist>> GetByCreatorAsync(int creatorId)
        {
            using var cn = Conn(); cn.Open();
            return await cn.QueryAsync<Playlist>(
                "SELECT * FROM Playlists WHERE CreatorId=@creatorId ORDER BY CreatedAt DESC",
                new { creatorId });
        }

        public async Task<int> CreateAsync(Playlist p)
        {
            using var cn = Conn(); cn.Open();
            var sql = @"INSERT INTO Playlists(CreatorId, Title, Description, CreatedAt)
                    VALUES(@CreatorId, @Title, @Description, @CreatedAt);
                    SELECT last_insert_rowid();";
            return await cn.ExecuteScalarAsync<int>(sql, p);
        }

        public async Task UpdateAsync(Playlist p)
        {
            using var cn = Conn(); cn.Open();
            await cn.ExecuteAsync(
                "UPDATE Playlists SET Title=@Title, Description=@Description WHERE Id=@Id", p);
        }

        public async Task DeleteAsync(int id)
        {
            using var cn = Conn(); cn.Open();
            using var tx = cn.BeginTransaction();
            await cn.ExecuteAsync("DELETE FROM PlaylistItems WHERE PlaylistId=@id", new { id }, tx);
            await cn.ExecuteAsync("DELETE FROM Playlists WHERE Id=@id", new { id }, tx);
            tx.Commit();
        }

        public async Task AddItemAsync(int playlistId, int contentId, int orderIndex)
        {
            using var cn = Conn(); cn.Open();
            await cn.ExecuteAsync(
                "INSERT INTO PlaylistItems(PlaylistId, ContentId, OrderIndex) VALUES(@playlistId,@contentId,@orderIndex)",
                new { playlistId, contentId, orderIndex });
        }

        public async Task RemoveItemAsync(int playlistId, int contentId)
        {
            using var cn = Conn(); cn.Open();
            await cn.ExecuteAsync(
                "DELETE FROM PlaylistItems WHERE PlaylistId=@playlistId AND ContentId=@contentId",
                new { playlistId, contentId });
        }

        public async Task<IEnumerable<Content>> GetItemsAsync(int playlistId)
        {
            using var cn = Conn(); cn.Open();
            var sql = @"SELECT c.* FROM Contents c
                    JOIN PlaylistItems pi ON pi.ContentId=c.Id
                    WHERE pi.PlaylistId=@playlistId
                    ORDER BY pi.OrderIndex ASC";
            return await cn.QueryAsync<Content>(sql, new { playlistId });
        }
    }
}

