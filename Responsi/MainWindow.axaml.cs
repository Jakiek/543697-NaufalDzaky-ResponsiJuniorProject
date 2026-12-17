using Avalonia.Controls;
using Avalonia.Interactivity;
using Responsi.Data;
using Responsi.Models;

namespace Responsi;

public partial class MainWindow : Window
{
    private readonly DeveloperRepository _developerRepo = new(DatabaseConfig.ConnectionString);
    private readonly ProyekRepository _proyekRepo = new(DatabaseConfig.ConnectionString);
    private List<Proyek> _proyekList = [];
    private Developer? _selected;

    public MainWindow()
    {
        InitializeComponent();
        CmbStatusKontrak.ItemsSource = new[] { Developer.FULLTIME, Developer.FREELANCE };
        Opened += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            _proyekList = await _proyekRepo.GetAllAsync();
            CmbProyek.ItemsSource = _proyekList;
            var developers = await _developerRepo.GetAllAsync();
            DgDeveloper.ItemsSource = developers;
            TxtStatus.Text = $"{developers.Count} developer · {_proyekList.Count} proyek";
        }
        catch (Exception ex)
        {
            TxtStatus.Text = $"Gagal terhubung ke database: {ex.Message}";
        }
    }

    private async void BtnInsert_Click(object? sender, RoutedEventArgs e)
    {
        var developer = await ReadFormAsync();
        if (developer is null || !await EnsureWithinBudgetAsync(developer)) return;

        await ExecuteAsync(() => _developerRepo.InsertAsync(developer), "Data berhasil ditambahkan.");
    }

    private async void BtnUpdate_Click(object? sender, RoutedEventArgs e)
    {
        if (!await EnsureSelectedAsync()) return;
        var developer = await ReadFormAsync();
        if (developer is null) return;

        developer.IdDeveloper = _selected!.IdDeveloper;
        if (!await EnsureWithinBudgetAsync(developer)) return;

        await ExecuteAsync(() => _developerRepo.UpdateAsync(developer), "Data berhasil diupdate.");
    }

    private async void BtnDelete_Click(object? sender, RoutedEventArgs e)
    {
        if (!await EnsureSelectedAsync()) return;
        var id = _selected!.IdDeveloper;
        if (!await Dialog.ShowAsync(this, "Konfirmasi", $"Hapus developer \"{_selected.NamaDeveloper}\"?", confirm: true)) return;

        await ExecuteAsync(() => _developerRepo.DeleteAsync(id), "Data berhasil dihapus.");
    }

    private void BtnClear_Click(object? sender, RoutedEventArgs e) => ClearForm();

    private void DgDeveloper_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _selected = DgDeveloper.SelectedItem as Developer;
        if (_selected is null) return;

        TxtNama.Text = _selected.NamaDeveloper;
        CmbProyek.SelectedItem = _proyekList.FirstOrDefault(p => p.IdProyek == _selected.IdProyek);
        CmbStatusKontrak.SelectedItem = _selected.StatusKontrak;
        TxtFiturSelesai.Text = _selected.FiturSelesai.ToString();
        TxtJumlahBug.Text = _selected.JumlahBug.ToString();
    }

    private async Task ExecuteAsync(Func<Task<bool>> action, string successMessage)
    {
        try
        {
            var success = await action();
            await LoadAsync();
            ClearForm();
            await Dialog.ShowAsync(this, success ? "Sukses" : "Gagal", success ? successMessage : "Data tidak ditemukan.");
        }
        catch (Exception ex)
        {
            await Dialog.ShowAsync(this, "Error", ex.Message);
        }
    }

    private async Task<bool> EnsureSelectedAsync()
    {
        if (_selected is not null) return true;
        await Dialog.ShowAsync(this, "Peringatan", "Pilih data di tabel terlebih dahulu.");
        return false;
    }

    private async Task<bool> EnsureWithinBudgetAsync(Developer developer)
    {
        try
        {
            var proyek = _proyekList.First(p => p.IdProyek == developer.IdProyek);
            var developers = await _developerRepo.GetAllAsync();
            var totalGaji = developers
                .Where(d => d.IdProyek == proyek.IdProyek && d.IdDeveloper != developer.IdDeveloper)
                .Sum(d => d.HitungTotalGaji()) + developer.HitungTotalGaji();

            if (totalGaji <= proyek.Budget) return true;
            await Dialog.ShowAsync(this, "Underbudget",
                $"Total gaji proyek {proyek.NamaProyek} menjadi {Developer.Rupiah(totalGaji)}, melebihi budget {Developer.Rupiah(proyek.Budget)}.");
        }
        catch (Exception ex)
        {
            await Dialog.ShowAsync(this, "Error", ex.Message);
        }
        return false;
    }

    private async Task<Developer?> ReadFormAsync()
    {
        var error =
            string.IsNullOrWhiteSpace(TxtNama.Text) ? "Nama developer wajib diisi." :
            CmbProyek.SelectedItem is not Proyek ? "Pilih proyek." :
            CmbStatusKontrak.SelectedItem is not string ? "Pilih status kontrak." :
            !TryParseCount(TxtFiturSelesai.Text, out _) ? "Fitur Selesai harus angka >= 0." :
            !TryParseCount(TxtJumlahBug.Text, out _) ? "Jumlah Bug harus angka >= 0." :
            null;

        if (error is not null)
        {
            await Dialog.ShowAsync(this, "Validasi", error);
            return null;
        }

        var developer = Developer.Create((string)CmbStatusKontrak.SelectedItem!);
        developer.NamaDeveloper = TxtNama.Text!;
        developer.FiturSelesai = int.Parse(TxtFiturSelesai.Text!);
        developer.JumlahBug = int.Parse(TxtJumlahBug.Text!);
        developer.IdProyek = ((Proyek)CmbProyek.SelectedItem!).IdProyek;
        return developer;
    }

    private void ClearForm()
    {
        _selected = null;
        DgDeveloper.SelectedItem = null;
        TxtNama.Text = string.Empty;
        CmbProyek.SelectedItem = null;
        CmbStatusKontrak.SelectedItem = null;
        TxtFiturSelesai.Text = string.Empty;
        TxtJumlahBug.Text = string.Empty;
    }

    private static bool TryParseCount(string? text, out int value) => int.TryParse(text, out value) && value >= 0;
}
