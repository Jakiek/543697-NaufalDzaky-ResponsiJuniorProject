namespace Responsi.Models;

public class Proyek
{
    private string _namaProyek = string.Empty;
    private long _budget;

    public int IdProyek { get; set; }
    public string Client { get; set; } = string.Empty;

    public string NamaProyek
    {
        get => _namaProyek;
        set => _namaProyek = value?.Trim() ?? string.Empty;
    }

    public long Budget
    {
        get => _budget;
        set => _budget = value >= 0 ? value : throw new ArgumentException("Budget tidak boleh negatif.");
    }

    public override string ToString() => NamaProyek;
}
