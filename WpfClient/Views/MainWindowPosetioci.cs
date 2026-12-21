using System.Windows;
using System.Windows.Input;
using Core.Models;
using Core.Services;
using WpfClient.Utils;

namespace WpfClient.Views;

// Deo glavnog prozora koji radi student 1: posetioci, kupovine i izdavaci.
// "partial" znaci da je ovo ista klasa MainWindow, samo napisana u vise fajlova.
public partial class MainWindow
{
    private readonly PosetilacService _posetilacService;
    private readonly KupovinaService _kupovinaService;
    private readonly IzdavacService _izdavacService;

    // trenutna strana u tabeli posetilaca (paginacija, 16 po strani)
    private int _posetiociStrana = 1;

    // ===================== #prikaz_posetilaca =====================

    // Puni tabelu posetilaca, ali samo onima koji staju na trenutnu stranu
    private void PrikaziPosetioce()
    {
        List<Posetilac> svi = _posetilacService.GetAll();

        int brojStrana = BrojStranaPosetilaca();
        if (_posetiociStrana > brojStrana)
        {
            _posetiociStrana = brojStrana;
        }

        List<Posetilac> naStrani = new List<Posetilac>();
        int pocetak = (_posetiociStrana - 1) * PageSize;
        for (int i = pocetak; i < svi.Count && i < pocetak + PageSize; i++)
        {
            naStrani.Add(svi[i]);
        }

        dgPosetioci.ItemsSource = naStrani;
        AzurirajPaginacijuPosetilaca();
    }

    private int BrojStranaPosetilaca()
    {
        int brojPosetilaca = _posetilacService.GetAll().Count;
        int brojStrana = (brojPosetilaca + PageSize - 1) / PageSize;
        if (brojStrana < 1)
        {
            brojStrana = 1;
        }
        return brojStrana;
    }

    private void AzurirajPaginacijuPosetilaca()
    {
        if (mainTabControl.SelectedItem != tabPosetioci)
        {
            return;
        }

        int brojStrana = BrojStranaPosetilaca();
        txtPageInfo.Text = LocalizationManager.Get("PageFormat", _posetiociStrana, brojStrana);
        btnPrevPage.IsEnabled = _posetiociStrana > 1;
        btnNextPage.IsEnabled = _posetiociStrana < brojStrana;
    }

    private void PrethodnaStranaPosetilaca()
    {
        if (_posetiociStrana > 1)
        {
            _posetiociStrana--;
            PrikaziPosetioce();
        }
    }

    private void SledecaStranaPosetilaca()
    {
        if (_posetiociStrana < BrojStranaPosetilaca())
        {
            _posetiociStrana++;
            PrikaziPosetioce();
        }
    }

    // ===================== #dodavanje_posetioca =====================

    private void DodajPosetioca()
    {
        DodajPosetiocaWindow dijalog = new DodajPosetiocaWindow(_posetilacService);
        dijalog.Owner = this;

        // ShowDialog: prozor je modalan, glavni prozor ceka dok se on ne zatvori
        if (dijalog.ShowDialog() == true && dijalog.NoviPosetilac != null)
        {
            _posetilacService.Add(dijalog.NoviPosetilac);

            // idemo na poslednju stranu, da se odmah vidi novi posetilac
            _posetiociStrana = BrojStranaPosetilaca();
            PrikaziPosetioce();
        }
    }

    // ===================== #izmena_posetioca =====================

    private void IzmeniPosetioca()
    {
        // SelectedItem je red koji je oznacen u tabeli (null ako nista nije oznaceno)
        Posetilac? posetilac = dgPosetioci.SelectedItem as Posetilac;
        if (posetilac == null)
        {
            MessageBox.Show(this, LocalizationManager.Get("SelectVisitorWarning"), LocalizationManager.Get("MenuEdit"),
                            MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        IzmeniPosetiocaWindow dijalog = new IzmeniPosetiocaWindow(posetilac, _posetilacService, _kupovinaService,
                                                                  _knjigaService, _autorService, _izdavacService);
        dijalog.Owner = this;

        if (dijalog.ShowDialog() == true)
        {
            _posetilacService.Update(posetilac);
            PrikaziPosetioce();
        }
    }

    // dvoklik na red u tabeli otvara izmenu
    private void DgPosetioci_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (dgPosetioci.SelectedItem != null)
        {
            IzmeniPosetioca();
        }
    }

    // ===================== #brisanje_posetioca =====================

    private void ObrisiPosetioca()
    {
        Posetilac? posetilac = dgPosetioci.SelectedItem as Posetilac;
        if (posetilac == null)
        {
            MessageBox.Show(this, LocalizationManager.Get("SelectVisitorWarning"), LocalizationManager.Get("DeleteVisitorTitle"),
                            MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // pitamo korisnika da potvrdi brisanje (Da / Ne)
        string imePrezime = posetilac.Ime + " " + posetilac.Prezime;
        MessageBoxResult odgovor = MessageBox.Show(this,
                                                   LocalizationManager.Get("DeleteVisitorConfirm", imePrezime),
                                                   LocalizationManager.Get("DeleteVisitorTitle"),
                                                   MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (odgovor == MessageBoxResult.Yes)
        {
            // servis brise i sve kupovine tog posetioca
            _posetilacService.Delete(posetilac.Id);
            PrikaziPosetioce();
        }
    }

    // ===================== #dodavanje_knjige, #izmena_knjige =====================

    // Poziva se posle dodavanja ili izmene knjige: povezuje knjigu sa izabranim izdavacem
    private void PostaviIzdavacaKnjige(Knjiga knjiga, int izdavacId)
    {
        _izdavacService.PostaviIzdavacaKnjige(knjiga, izdavacId);
        _knjigaService.Update(knjiga);
    }

    // ===================== #menu_bar =====================

    // File -> Open -> Izdavaci: otvara prozor sa svim izdavacima
    private void OtvoriIzdavace()
    {
        IzdavaciWindow prozor = new IzdavaciWindow(_izdavacService, _autorService);
        prozor.Owner = this;
        prozor.ShowDialog();
    }

    // Help -> About: verzija, kratak opis aplikacije i biografije autora
    private void PrikaziOAplikaciji()
    {
        string tekst = LocalizationManager.Get("AboutVersion") + "\n\n"
                       + LocalizationManager.Get("AboutDescription") + "\n\n"
                       + LocalizationManager.Get("AboutAuthors") + "\n"
                       + LocalizationManager.Get("AboutStudent1") + "\n\n"
                       + LocalizationManager.Get("AboutStudent2");

        // iz naslova "_O aplikaciji" brisemo donju crtu (ona sluzi samo za meni)
        string naslov = LocalizationManager.Get("MenuAbout").Replace("_", "");

        MessageBox.Show(this, tekst, naslov, MessageBoxButton.OK, MessageBoxImage.Information);
    }

    // Prevodi stavke menija koje nisu prevedene u ApplyLocalization (#lokalizacija)
    private void PrevediMeni()
    {
        menuEditItem.Header = LocalizationManager.Get("MenuEdit");
        menuOpenPosetioci.Header = LocalizationManager.Get("TabVisitors");
        menuOpenAutori.Header = LocalizationManager.Get("TabAuthors");
        menuOpenKnjige.Header = LocalizationManager.Get("TabBooks");
    }

    // Prevodi zaglavlja kolona u tabeli posetilaca (#lokalizacija)
    private void PrevediTabeluPosetilaca()
    {
        dgPosetioci.Columns[0].Header = LocalizationManager.Get("ColCardNumber");
        dgPosetioci.Columns[1].Header = LocalizationManager.Get("ColFirstName");
        dgPosetioci.Columns[2].Header = LocalizationManager.Get("ColLastName");
        dgPosetioci.Columns[3].Header = LocalizationManager.Get("ColAddress");
        dgPosetioci.Columns[4].Header = LocalizationManager.Get("ColStatus");
    }
}
