namespace WpfClient.Views;

// Jedan red u tabeli izdavaca (umesto ID-jeva prikazujemo ime sefa i brojeve)
public class RedIzdavaca
{
    public string Sifra { get; set; } = "";
    public string Naziv { get; set; } = "";
    public string Sef { get; set; } = "";
    public int BrojAutora { get; set; }
    public int BrojKnjiga { get; set; }
}
