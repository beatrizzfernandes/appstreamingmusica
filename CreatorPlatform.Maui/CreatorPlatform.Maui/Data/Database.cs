using Microsoft.Data.Sqlite;
using System.IO;

namespace CreatorPlatform.Maui.Data;

public static class Database
{
    public static string DbPath { get; } =
   Path.Combine(FileSystem.AppDataDirectory, "creator.db");

    public static SqliteConnection Open() => new($"Data Source={DbPath}");

    public static void EnsureCreated()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DbPath)!);
        using var cn = Open();
        cn.Open();

        var cmd = cn.CreateCommand();
        cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Playlists(
  Id INTEGER PRIMARY KEY AUTOINCREMENT,
  CreatorId INTEGER NOT NULL,
  Title TEXT NOT NULL,
  Description TEXT,
  CreatedAt TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS Contents(
  Id INTEGER PRIMARY KEY AUTOINCREMENT,
  CreatorId INTEGER NOT NULL,
  Title TEXT NOT NULL,
  Description TEXT,
  Url TEXT,
  DurationSeconds INTEGER NOT NULL DEFAULT 0,
  PublishedAt TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS PlaylistItems(
  PlaylistId INTEGER NOT NULL,
  ContentId INTEGER NOT NULL,
  OrderIndex INTEGER NOT NULL,
  PRIMARY KEY(PlaylistId, ContentId)
);
";
        cmd.ExecuteNonQuery();
    }
}
