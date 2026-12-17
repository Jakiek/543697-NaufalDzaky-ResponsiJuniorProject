using Npgsql;
using NpgsqlTypes;
using Responsi.Models;

namespace Responsi.Data;

public class DeveloperRepository(string connectionString)
{
    public async Task<List<Developer>> GetAllAsync()
    {
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            """
            SELECT d.id_dev, d.nama_dev, d.status_kontrak, d.fitur_selesai,
                   d.jumlah_bug, d.id_proyek, p.nama_proyek
            FROM developer d
            LEFT JOIN proyek p ON p.id_proyek = d.id_proyek
            ORDER BY d.id_dev
            """, conn);
        await using var reader = await cmd.ExecuteReaderAsync();

        var developers = new List<Developer>();
        while (await reader.ReadAsync())
        {
            var developer = Developer.Create(reader.GetString(2));
            developer.IdDeveloper = reader.GetInt32(0);
            developer.NamaDeveloper = reader.GetString(1);
            developer.FiturSelesai = reader.GetInt32(3);
            developer.JumlahBug = reader.GetInt32(4);
            developer.IdProyek = reader.IsDBNull(5) ? null : reader.GetInt32(5);
            developer.NamaProyek = reader.IsDBNull(6) ? "-" : reader.GetString(6);
            developers.Add(developer);
        }
        return developers;
    }

    public Task<bool> InsertAsync(Developer developer) => ExecuteAsync(
        """
        INSERT INTO developer (nama_dev, status_kontrak, fitur_selesai, jumlah_bug, id_proyek)
        VALUES (@nama, @status_kontrak, @fitur_selesai, @jumlah_bug, @proyek)
        """,
        DeveloperParameters(developer));

    public Task<bool> UpdateAsync(Developer developer) => ExecuteAsync(
        """
        UPDATE developer
        SET nama_dev       = @nama,
            status_kontrak = @status_kontrak,
            fitur_selesai  = @fitur_selesai,
            jumlah_bug     = @jumlah_bug,
            id_proyek      = @proyek
        WHERE id_dev = @id
        """,
        [new("id", developer.IdDeveloper), .. DeveloperParameters(developer)]);

    public Task<bool> DeleteAsync(int id) => ExecuteAsync("DELETE FROM developer WHERE id_dev = @id", [new("id", id)]);

    private static NpgsqlParameter[] DeveloperParameters(Developer developer) =>
    [
        new("nama", developer.NamaDeveloper),
        new("status_kontrak", developer.StatusKontrak),
        new("fitur_selesai", developer.FiturSelesai),
        new("jumlah_bug", developer.JumlahBug),
        new("proyek", NpgsqlDbType.Integer) { Value = (object?)developer.IdProyek ?? DBNull.Value }
    ];

    private async Task<bool> ExecuteAsync(string sql, NpgsqlParameter[] parameters)
    {
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddRange(parameters);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}
