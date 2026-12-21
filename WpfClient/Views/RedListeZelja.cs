namespace WpfClient.Views;

// Jedan red u tabeli "Želje" (knjiga sa imenom autora i nazivom izdavaca)
public class RedListeZelja
{
    public string Isbn { get; set; } = "";
    public string Naziv { get; set; } = "";
    public string Autor { get; set; } = "";
    public string Izdavac { get; set; } = "";
    public decimal Cena { get; set; }
}
