using System.Windows;
using Core.Models;
using Core.Services;
using WpfClient.Controllers;
using WpfClient.Utils;

namespace WpfClient.Views;

// Prozor za upravljanje izdavacima (File -> Open -> Izdavaci).
// Za sada prikazuje sve izdavace u tabeli.
public partial class IzdavaciWindow : Window
{
    private readonly IzdavacController _izdavacController;
    private readonly AutorService _autorService;

    public IzdavaciWindow(IzdavacController izdavacController, AutorService autorService)
    {
        InitializeComponent();

        _izdavacController = izdavacController;
        _autorService = autorService;

        Prevedi();
        PrikaziIzdavace();
    }

    // Za svakog izdavaca pravimo jedan red tabele
    private void PrikaziIzdavace()
    {
        List<RedIzdavaca> redovi = new List<RedIzdavaca>();

        foreach (Izdavac izdavac in _izdavacController.GetAll())
        {
            RedIzdavaca red = new RedIzdavaca();
            red.Sifra = izdavac.Sifra;
            red.Naziv = izdavac.Naziv;
            red.Sef = ImeSefa(izdavac.SefId);
            red.BrojAutora = izdavac.AutorIds.Count;
            red.BrojKnjiga = izdavac.KnjigaIds.Count;
            redovi.Add(red);
        }

        dgIzdavaci.ItemsSource = redovi;
    }

    // Vraca ime i prezime sefa, ili "-" ako sef nije postavljen
    private string ImeSefa(int sefId)
    {
        if (sefId == 0)
        {
            return "-";
        }

        Autor? sef = _autorService.GetById(sefId);
        if (sef == null)
        {
            return "-";
        }

        return sef.Ime + " " + sef.Prezime;
    }

    // Natpisi u prozoru na izabranom jeziku (#lokalizacija)
    private void Prevedi()
    {
        Title = LocalizationManager.Get("TabPublishers");
        dgIzdavaci.Columns[0].Header = LocalizationManager.Get("ColCode");
        dgIzdavaci.Columns[1].Header = LocalizationManager.Get("ColName");
        dgIzdavaci.Columns[2].Header = LocalizationManager.Get("ColChief");
        dgIzdavaci.Columns[3].Header = LocalizationManager.Get("ColAuthorCount");
        dgIzdavaci.Columns[4].Header = LocalizationManager.Get("ColBookCount");
        btnZatvori.Content = LocalizationManager.Get("BtnClose");
    }

    private void BtnZatvori_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
