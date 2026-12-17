using System.Globalization;

namespace Responsi.Models;

public abstract class Developer
{
    public const string FULLTIME = "Full Time";
    public const string FREELANCE = "Freelance";

    private static readonly CultureInfo Indonesia = new("id-ID");

    private string _namaDeveloper = string.Empty;
    private int _fiturSelesai;
    private int _jumlahBug;

    public int IdDeveloper { get; set; }
    public int? IdProyek { get; set; }
    public string NamaProyek { get; set; } = "-";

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

    public abstract string StatusKontrak { get; }

    public abstract double HitungSkor();

    public abstract long HitungTotalGaji();

    public string SkorText => HitungSkor().ToString("0.##", Indonesia);

    public string TotalGajiText => Rupiah(HitungTotalGaji());

    public static string Rupiah(long nilai) => "Rp " + nilai.ToString("N0", Indonesia);

    public static Developer Create(string statusKontrak) => statusKontrak switch
    {
        FULLTIME => new FullTimeDeveloper(),
        FREELANCE => new FreelanceDeveloper(),
        _ => throw new ArgumentException($"Status kontrak tidak dikenal: {statusKontrak}")
    };
}
