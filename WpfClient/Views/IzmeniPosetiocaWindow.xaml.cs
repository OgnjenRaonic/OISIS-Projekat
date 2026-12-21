using System.Windows;
using Core.Models;
using Core.Services;
using WpfClient.Controllers;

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

        PopuniFormu();
        PrikaziKupljene();
        PrikaziListuZelja();
        Proveri();
    }

    // ===================== Tab Informacije =====================

    // Upisuje trenutne podatke posetioca u polja forme
    private void PopuniFormu()
    {
        txtBrojKarte.Text = _posetilac.BrojClanskeKarte;
        txtIme.Text = _posetilac.Ime;
        txtPrezime.Text = _posetilac.Prezime;
        dpDatumRodjenja.SelectedDate = _posetilac.DatumRodjenja;
        txtTelefon.Text = _posetilac.KontaktTelefon;
        txtEmail.Text = _posetilac.Email;
        txtGodinaClanstva.Text = _posetilac.TrenutnaGodinaClanstva.ToString();
        txtUlica.Text = _posetilac.Adresa.Ulica;
        txtBroj.Text = _posetilac.Adresa.Broj;
        txtGrad.Text = _posetilac.Adresa.Grad;
        txtDrzava.Text = _posetilac.Adresa.Drzava;

        if (_posetilac.Status == StatusPosetioca.V)
        {
            cmbStatus.SelectedIndex = 1;
        }
        else
        {
            cmbStatus.SelectedIndex = 0;
        }
    }

    private void Polje_Promenjeno(object sender, RoutedEventArgs e)
    {
        Proveri();
    }

    // Dugme Potvrdi je aktivno samo kada su svi podaci ispravni
    private void Proveri()
    {
        // dok se prozor jos pravi, servis i neka polja jos ne postoje
        if (btnPotvrdi == null || txtGreska == null || _posetilacController == null)
        {
            return;
        }

        // _posetilac.Id se preskace, da ne bi prijavilo da njegov broj karte vec postoji
        string greska = _posetilacController.ProveriPodatke(NapraviPosetiocaIzForme(), _posetilac.Id);
        txtGreska.Text = greska;
        btnPotvrdi.IsEnabled = greska == "";
    }

    // Pravi privremenog posetioca od onoga sto pise u formi (za proveru)
    private Posetilac NapraviPosetiocaIzForme()
    {
        Posetilac posetilac = new Posetilac();
        posetilac.BrojClanskeKarte = txtBrojKarte.Text.Trim();
        posetilac.Ime = txtIme.Text.Trim();
        posetilac.Prezime = txtPrezime.Text.Trim();
        posetilac.KontaktTelefon = txtTelefon.Text.Trim();
        posetilac.Email = txtEmail.Text.Trim();
        posetilac.Adresa.Ulica = txtUlica.Text.Trim();
        posetilac.Adresa.Broj = txtBroj.Text.Trim();
        posetilac.Adresa.Grad = txtGrad.Text.Trim();
        posetilac.Adresa.Drzava = txtDrzava.Text.Trim();

        if (dpDatumRodjenja.SelectedDate != null)
        {
            posetilac.DatumRodjenja = dpDatumRodjenja.SelectedDate.Value;
        }

        int godina;
        if (int.TryParse(txtGodinaClanstva.Text.Trim(), out godina))
        {
            posetilac.TrenutnaGodinaClanstva = godina;
        }

        if (cmbStatus.SelectedIndex == 1)
        {
            posetilac.Status = StatusPosetioca.V;
        }
        else
        {
            posetilac.Status = StatusPosetioca.R;
        }

        return posetilac;
    }

    // Tek na Potvrdi se novi podaci prepisuju u pravog posetioca.
    // Ako se pritisne Odustani, posetilac ostaje nepromenjen.
    private void BtnPotvrdi_Click(object sender, RoutedEventArgs e)
    {
        Posetilac izForme = NapraviPosetiocaIzForme();

        _posetilac.BrojClanskeKarte = izForme.BrojClanskeKarte;
        _posetilac.Ime = izForme.Ime;
        _posetilac.Prezime = izForme.Prezime;
        _posetilac.DatumRodjenja = izForme.DatumRodjenja;
        _posetilac.KontaktTelefon = izForme.KontaktTelefon;
        _posetilac.Email = izForme.Email;
        _posetilac.Adresa = izForme.Adresa;
        _posetilac.TrenutnaGodinaClanstva = izForme.TrenutnaGodinaClanstva;
        _posetilac.Status = izForme.Status;

        DialogResult = true;
    }

    private void BtnOdustani_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    // ===================== Tab Kupljene =====================

    private void PrikaziKupljene()
    {
        List<RedKupljeneKnjige> redovi = new List<RedKupljeneKnjige>();
        decimal potroseno = 0;

        foreach (Kupovina kupovina in _kupovinaController.GetZaPosetioca(_posetilac.Id))
        {
            RedKupljeneKnjige red = new RedKupljeneKnjige();
            red.Datum = kupovina.DatumKupovine.ToString("dd.MM.yyyy.");
            red.Ocena = kupovina.Ocena;

            Knjiga? knjiga = _knjigaService.GetById(kupovina.KnjigaId);
            if (knjiga != null)
            {
                red.Isbn = knjiga.ISBN;
                red.Naziv = knjiga.Naziv;
                red.Cena = knjiga.Cena;
                potroseno = potroseno + knjiga.Cena;
            }
            else
            {
                red.Naziv = "nepoznata knjiga (ID " + kupovina.KnjigaId + ")";
            }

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
