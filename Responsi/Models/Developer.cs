namespace Responsi.Models;

public class Developer
{
    public const string FULLTIME = "Full Time";
    public const string FREELANCE = "Freelance";

    private string _namaDeveloper = string.Empty;
    private int _fiturSelesai;
    private int _jumlahBug;

    public int IdDeveloper { get; set; }
    public int? IdProyek { get; set; }
    public string NamaProyek { get; set; } = "-";
    public string StatusKontrak { get; protected set; } = string.Empty;

    public string NamaDeveloper
    {
        get => _namaDeveloper;
        set => _namaDeveloper = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Nama developer wajib diisi.")
            : value.Trim();
    }

    public int FiturSelesai
    {
        get => _fiturSelesai;
        set => _fiturSelesai = value >= 0 ? value : throw new ArgumentException("Fitur Selesai tidak boleh negatif.");
    }

    public int JumlahBug
    {
        get => _jumlahBug;
        set => _jumlahBug = value >= 0 ? value : throw new ArgumentException("Jumlah Bug tidak boleh negatif.");
    }

    public static Developer Create(string statusKontrak) => statusKontrak switch
    {
        FULLTIME => new FullTimeDeveloper(),
        FREELANCE => new FreelanceDeveloper(),
        _ => throw new ArgumentException($"Status kontrak tidak dikenal: {statusKontrak}")
    };
}
