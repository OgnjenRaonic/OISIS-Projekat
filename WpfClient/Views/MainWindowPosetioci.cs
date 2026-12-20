using Core.Services;

namespace WpfClient.Views;

// Deo glavnog prozora koji radi student 1: posetioci, kupovine i izdavaci.
// "partial" znaci da je ovo ista klasa MainWindow, samo napisana u vise fajlova.
public partial class MainWindow
{
    private readonly PosetilacService _posetilacService;
    private readonly KupovinaService _kupovinaService;
    private readonly IzdavacService _izdavacService;
}
