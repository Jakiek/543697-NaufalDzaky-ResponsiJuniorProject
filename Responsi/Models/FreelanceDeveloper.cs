namespace Responsi.Models;

public class FreelanceDeveloper : Developer
{
    public override string StatusKontrak => FREELANCE;

    public override double HitungSkor() => FiturSelesai == 0
        ? 0
        : Math.Max(0, 100 * (1 - (2.0 * JumlahBug) / (3.0 * FiturSelesai)));

    public override long HitungTotalGaji() => FiturSelesai * TarifPerFitur(HitungSkor());

    private static long TarifPerFitur(double skor) => skor switch
    {
        >= 80 => 500_000,
        >= 50 => 400_000,
        _ => 250_000
    };
}
