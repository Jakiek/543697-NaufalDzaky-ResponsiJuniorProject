using Npgsql;
using Responsi.Models;

namespace Responsi.Data;

public class ProyekRepository(string connectionString)
{
    public async Task<List<Proyek>> GetAllAsync()
    {
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT id_proyek, nama_proyek, client, budget FROM proyek ORDER BY id_proyek", conn);
        await using var reader = await cmd.ExecuteReaderAsync();

        var proyekList = new List<Proyek>();
        while (await reader.ReadAsync())
        {
            proyekList.Add(new Proyek
            {
                IdProyek = reader.GetInt32(0),
                NamaProyek = reader.GetString(1),
                Client = reader.GetString(2),
                Budget = reader.GetInt64(3)
            });
        }
        return proyekList;
    }
}
