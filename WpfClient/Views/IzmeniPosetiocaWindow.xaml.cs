using System.ComponentModel;
using System.Windows;
using Core.Models;
using Core.Services;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.Views;

// Dijalog za izmenu posetioca (#izmena_posetioca)
// Tabovi: Informacije (forma), Kupljene (kupljene knjige), Zelje (lista zelja)
public partial class IzmeniPosetiocaWindow : Window
{
    private readonly Posetilac _posetilac;
    private readonly PosetilacController _posetilacController;
    private readonly KupovinaController _kupovinaController;
    private readonly KnjigaService _knjigaService;
    private readonly AutorService _autorService;
    private readonly IzdavacController _izdavacController;

    // DTO (kopija podataka posetioca) sa kojim su povezana polja na tabu Informacije
    public PosetilacDTO Posetilac { get; set; }

    public IzmeniPosetiocaWindow(Posetilac posetilac,
                                 PosetilacController posetilacController,
                                 KupovinaController kupovinaController,
                                 KnjigaService knjigaService,
                                 AutorService autorService,
                                 IzdavacController izdavacController)
    {
        InitializeComponent();

        _posetilac = posetilac;
        _posetilacController = posetilacController;
        _kupovinaController = kupovinaController;
        _knjigaService = knjigaService;
        _autorService = autorService;
        _izdavacController = izdavacController;

        // forma dobija kopiju podataka (DTO), a ne samog posetioca
        Posetilac = new PosetilacDTO(posetilac);
        DataContext = this;
        Posetilac.PropertyChanged += Posetilac_PropertyChanged;

        PrikaziKupljene();
        PrikaziListuZelja();
        Proveri();
    }

    // ===================== Tab Informacije =====================

    private void Posetilac_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        Proveri();
    }

    // Dugme Potvrdi je aktivno samo kada su svi podaci ispravni
    private void Proveri()
    {
        // _posetilac.Id se preskace, da ne bi prijavilo da njegov broj karte vec postoji
        string greska = _posetilacController.ProveriPodatke(Posetilac.ToPosetilac(), _posetilac.Id);
        txtGreska.Text = greska;
        btnPotvrdi.IsEnabled = greska == "";
    }

    // Forma menja samo DTO (kopiju), a pravi posetilac se menja tek ovde.
    // Ako se pritisne Odustani, posetilac ostaje nepromenjen.
    private void BtnPotvrdi_Click(object sender, RoutedEventArgs e)
    {
        // kontroler menja posetioca; DAO zatim obavesti glavni prozor (Observer)
        _posetilacController.Update(Posetilac.ToPosetilac());
        DialogResult = true;
    }

    private void BtnOdustani_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    // ===================== Tab Kupljene =====================

    private void PrikaziKupljene()
    {
        List<KupovinaDTO> redovi = new List<KupovinaDTO>();
        decimal potroseno = 0;

        foreach (Kupovina kupovina in _kupovinaController.GetZaPosetioca(_posetilac.Id))
        {
            Knjiga? knjiga = _knjigaService.GetById(kupovina.KnjigaId);

            // DTO spaja podatke kupovine i knjige u jedan red tabele
            KupovinaDTO red = new KupovinaDTO(kupovina, knjiga);
            potroseno = potroseno + red.Cena;
            redovi.Add(red);
        }

        dgKupljene.ItemsSource = redovi;
        txtProsecnaOcena.Text = "Prosečna ocena: " + _posetilac.ProsecnaOcena.ToString("0.00");
        txtPotroseno.Text = "Potrošeno: " + potroseno.ToString("N0") + " RSD";
    }

    // ===================== Tab Zelje =====================

    private void PrikaziListuZelja()
    {
        List<RedListeZelja> redovi = new List<RedListeZelja>();

        foreach (int knjigaId in _posetilac.ListaZeljaIds)
        {
            RedListeZelja red = new RedListeZelja();

            Knjiga? knjiga = _knjigaService.GetById(knjigaId);
            if (knjiga == null)
            {
                red.Naziv = "nepoznata knjiga (ID " + knjigaId + ")";
                redovi.Add(red);
                continue;
            }

            red.Isbn = knjiga.ISBN;
            red.Naziv = knjiga.Naziv;
            red.Cena = knjiga.Cena;
            red.Autor = ImenaAutora(knjiga);

            if (knjiga.IzdavacId != null)
            {
                Izdavac? izdavac = _izdavacController.GetById(knjiga.IzdavacId.Value);
                if (izdavac != null)
                {
                    red.Izdavac = izdavac.Naziv;
                }
            }

            redovi.Add(red);
        }

        dgZelje.ItemsSource = redovi;
    }

    // Vraca imena svih autora knjige odvojena zarezom
    private string ImenaAutora(Knjiga knjiga)
    {
        string tekst = "";
        foreach (int autorId in knjiga.AutorIds)
        {
            Autor? autor = _autorService.GetById(autorId);
            if (autor == null)
            {
                continue;
            }
            if (tekst != "")
            {
                tekst = tekst + ", ";
            }
            tekst = tekst + autor.Ime + " " + autor.Prezime;
        }
        return tekst;
    }
}
