using System;
using Npgsql;

public static class Database
{
    public static string ConnectionString =
        "Host=localhost;Port=5432;Username=postgres;Password=Selman2005;Database=vtys_proje;";

    public static NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(ConnectionString);
    }
    public static void LogEkle(string islem, string aciklama)
    {
        using (var conn = GetConnection())
        {
            conn.Open();

            string sql = @"INSERT INTO logkayit (islem, aciklama, tarih)
                       VALUES (@i, @a, NOW())";

            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@i", islem);
                cmd.Parameters.AddWithValue("@a", aciklama);
                cmd.ExecuteNonQuery();
            }
        }
    }

}
