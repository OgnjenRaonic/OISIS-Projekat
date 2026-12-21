using Core.Models;

namespace WpfClient.DTO;

// DTO za jedan red u tabeli "Kupljene" (dijalog za izmenu posetioca).
// Spaja podatke iz kupovine (datum, ocena) i iz knjige (ISBN, naziv, cena),
// jer kupovina u sebi cuva samo ID knjige.
// Samo se prikazuje (ne menja se kroz formu), pa mu ne treba INotifyPropertyChanged.
public class KupovinaDTO
{
    public int Id { get; set; }
    public string Isbn { get; set; } = "";
    public string Naziv { get; set; } = "";
    public string Datum { get; set; } = "";
    public int Ocena { get; set; }
    public decimal Cena { get; set; }

    public KupovinaDTO(Kupovina kupovina, Knjiga? knjiga)
    {
        Id = kupovina.Id;
        Datum = kupovina.DatumKupovine.ToString("dd.MM.yyyy.");
        Ocena = kupovina.Ocena;

        if (knjiga != null)
        {
            Isbn = knjiga.ISBN;
            Naziv = knjiga.Naziv;
            Cena = knjiga.Cena;
        }
        else
        {
            Naziv = "nepoznata knjiga (ID " + kupovina.KnjigaId + ")";
        }
    }
}
