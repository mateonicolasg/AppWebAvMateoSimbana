using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using WebApiPoliMusicRestXMLV4.Models;

namespace WebApiPoliMusicRestXMLV4.Repositories
{
    public class SongRepository
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        public List<Song> GetAll()
        {
            const string sql = @"SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS
                                 FROM dbo.TBL_SONG ORDER BY ID_SONG";
            var songs = new List<Song>();

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        songs.Add(ReadSong(reader));
                    }
                }
            }

            return songs;
        }

        public Song GetById(int id)
        {
            const string sql = @"SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS
                                 FROM dbo.TBL_SONG WHERE ID_SONG = @Id";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? ReadSong(reader) : null;
                }
            }
        }

        public int Create(Song song)
        {
            const string sql = @"INSERT INTO dbo.TBL_SONG (SONG_NAME, SONG_PATH, PLAYS)
                                 VALUES (@Name, @Path, @Plays);
                                 SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                AddSongParameters(command, song);
                connection.Open();
                return (int)command.ExecuteScalar();
            }
        }

        public bool Update(int id, Song song)
        {
            const string sql = @"UPDATE dbo.TBL_SONG
                                 SET SONG_NAME = @Name, SONG_PATH = @Path, PLAYS = @Plays
                                 WHERE ID_SONG = @Id;
                                 SELECT @@ROWCOUNT;";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                AddSongParameters(command, song);
                connection.Open();
                return (int)command.ExecuteScalar() > 0;
            }
        }

        public bool Delete(int id)
        {
            const string sql = @"DELETE FROM dbo.TBL_SONG WHERE ID_SONG = @Id;
                                 SELECT @@ROWCOUNT;";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                connection.Open();
                return (int)command.ExecuteScalar() > 0;
            }
        }

        private static Song ReadSong(SqlDataReader reader)
        {
            return new Song
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Path = reader.GetString(2),
                Plays = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3)
            };
        }

        private static void AddSongParameters(SqlCommand command, Song song)
        {
            command.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = song.Name;
            command.Parameters.Add("@Path", SqlDbType.VarChar, 255).Value = song.Path;
            command.Parameters.Add("@Plays", SqlDbType.Int).Value = (object)song.Plays ?? DBNull.Value;
        }
    }
}
