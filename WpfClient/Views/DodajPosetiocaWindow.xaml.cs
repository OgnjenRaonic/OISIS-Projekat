using System.Windows;
using Core.Models;
using WpfClient.Controllers;

namespace WpfClient.Views;

// Dijalog za dodavanje novog posetioca (#dodavanje_posetioca)
public partial class DodajPosetiocaWindow : Window
{
    private readonly PosetilacController _posetilacController;

    // posetilac napravljen kada se pritisne Potvrdi (null ako se odustane)
    public Posetilac? NoviPosetilac { get; private set; }

    public DodajPosetiocaWindow(PosetilacController posetilacController)
    {
        InitializeComponent();
        _posetilacController = posetilacController;

        cmbStatus.SelectedIndex = 0;
        Proveri();
    }

    // poziva se na svaku promenu bilo kog polja
    private void Polje_Promenjeno(object sender, RoutedEventArgs e)
    {
        Proveri();
    }

    // Dugme Potvrdi je aktivno samo kada su sva polja ispravna
    private void Proveri()
    {
        // dok se prozor jos pravi, neka polja ne postoje
        if (btnPotvrdi == null || txtGreska == null)
        {
            return;
        }

        string greska = _posetilacController.ProveriPodatke(NapraviPosetioca(), 0);
        txtGreska.Text = greska;
        btnPotvrdi.IsEnabled = greska == "";
    }

    // Pravi posetioca od onoga sto je upisano u formu
    private Posetilac NapraviPosetioca()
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

        // ako datum nije izabran, ostaje DateTime.MinValue pa servis javi gresku
        if (dpDatumRodjenja.SelectedDate != null)
        {
            posetilac.DatumRodjenja = dpDatumRodjenja.SelectedDate.Value;
        }

        // ako nije upisan broj, ostaje 0 pa servis javi gresku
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

    private void BtnPotvrdi_Click(object sender, RoutedEventArgs e)
    {
        NoviPosetilac = NapraviPosetioca();
        DialogResult = true;
    }

    private void BtnOdustani_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
