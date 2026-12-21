using Core.Models;

namespace WpfClient.DTO;

// DTO za jedan red u tabeli izdavaca (prozor File -> Open -> Izdavaci).
// Umesto ID-jeva prikazuje ime sefa i broj autora i knjiga.
// Samo se prikazuje (ne menja se kroz formu), pa mu ne treba INotifyPropertyChanged.
public class IzdavacDTO
{
    public int Id { get; set; }
    public string Sifra { get; set; } = "";
    public string Naziv { get; set; } = "";
    public string Sef { get; set; } = "";
    public int BrojAutora { get; set; }
    public int BrojKnjiga { get; set; }

    public IzdavacDTO(Izdavac izdavac, string imeSefa)
    {
        Id = izdavac.Id;
        Sifra = izdavac.Sifra;
        Naziv = izdavac.Naziv;
        Sef = imeSefa;
        BrojAutora = izdavac.AutorIds.Count;
        BrojKnjiga = izdavac.KnjigaIds.Count;
    }
}
