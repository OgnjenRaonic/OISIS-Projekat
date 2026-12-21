using System.ComponentModel;
using System.Windows;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.Views;

// Dijalog za dodavanje novog posetioca (#dodavanje_posetioca)
public partial class DodajPosetiocaWindow : Window
{
    private readonly PosetilacController _posetilacController;

    // DTO sa kojim su povezana (Binding) sva polja forme
    public PosetilacDTO Posetilac { get; set; }

    public DodajPosetiocaWindow(PosetilacController posetilacController)
    {
        InitializeComponent();

        _posetilacController = posetilacController;
        Posetilac = new PosetilacDTO();

        // DataContext = this: Binding "Posetilac.Ime" u XAML-u trazi svojstvo Posetilac u ovoj klasi
        DataContext = this;

        // kad god se promeni neko polje u DTO-u, ponovo proveravamo podatke
        Posetilac.PropertyChanged += Posetilac_PropertyChanged;
        Proveri();
    }

    private void Posetilac_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        Proveri();
    }

    // Dugme Potvrdi je aktivno samo kada su sva polja ispravna
    private void Proveri()
    {
        string greska = _posetilacController.ProveriPodatke(Posetilac.ToPosetilac(), 0);
        txtGreska.Text = greska;
        btnPotvrdi.IsEnabled = greska == "";
    }

    private void BtnPotvrdi_Click(object sender, RoutedEventArgs e)
    {
        // kontroler dodaje posetioca; DAO zatim obavesti glavni prozor (Observer)
        _posetilacController.Add(Posetilac.ToPosetilac());
        DialogResult = true;
    }

    private void BtnOdustani_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
