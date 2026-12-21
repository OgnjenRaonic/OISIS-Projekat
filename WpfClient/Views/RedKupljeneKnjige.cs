namespace WpfClient.Views;

// Jedan red u tabeli "Kupljene" (spaja podatke iz kupovine i iz knjige)
public class RedKupljeneKnjige
{
    public string Isbn { get; set; } = "";
    public string Naziv { get; set; } = "";
    public string Datum { get; set; } = "";
    public int Ocena { get; set; }
    public decimal Cena { get; set; }
}
