namespace Responsi.Models;

public class FullTimeDeveloper : Developer
{
    private const long GAJI_POKOK = 5_000_000;
    private const long BONUS_PER_SKOR = 20_000;

    public override string StatusKontrak => FULLTIME;

    public override double HitungSkor() => Math.Max(0, (10 * FiturSelesai) - (5 * JumlahBug));

    public override long HitungTotalGaji() => GAJI_POKOK + (long)Math.Round(HitungSkor() * BONUS_PER_SKOR);
}
