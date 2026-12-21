using System.ComponentModel;
using Core.Models;

namespace WpfClient.DTO;

// DTO (Data Transfer Object) za posetioca.
// Prozori ne rade direktno sa modelom Posetilac, nego sa ovom klasom:
//  - polja forme su povezana (Binding) sa svojstvima DTO-a
//  - INotifyPropertyChanged javlja prozoru kada se neko svojstvo promeni
//  - ToPosetilac() pravi model od DTO-a, a konstruktor pravi DTO od modela
public class PosetilacDTO : INotifyPropertyChanged
{
    public int Id { get; set; }

    private string brojClanskeKarte = "";
    public string BrojClanskeKarte
    {
        get
        {
            return brojClanskeKarte;
        }
        set
        {
            if (value != brojClanskeKarte)
            {
                brojClanskeKarte = value;
                OnPropertyChanged("BrojClanskeKarte");
            }
        }
    }

    private string ime = "";
    public string Ime
    {
        get
        {
            return ime;
        }
        set
        {
            if (value != ime)
            {
                ime = value;
                OnPropertyChanged("Ime");
            }
        }
    }

    private string prezime = "";
    public string Prezime
    {
        get
        {
            return prezime;
        }
        set
        {
            if (value != prezime)
            {
                prezime = value;
                OnPropertyChanged("Prezime");
            }
        }
    }

    // DateTime? (moze biti null) jer DatePicker nema izabran datum dok korisnik ne izabere
    private DateTime? datumRodjenja;
    public DateTime? DatumRodjenja
    {
        get
        {
            return datumRodjenja;
        }
        set
        {
            if (value != datumRodjenja)
            {
                datumRodjenja = value;
                OnPropertyChanged("DatumRodjenja");
            }
        }
    }

    private string kontaktTelefon = "";
    public string KontaktTelefon
    {
        get
        {
            return kontaktTelefon;
        }
        set
        {
            if (value != kontaktTelefon)
            {
                kontaktTelefon = value;
                OnPropertyChanged("KontaktTelefon");
            }
        }
    }

    private string email = "";
    public string Email
    {
        get
        {
            return email;
        }
        set
        {
            if (value != email)
            {
                email = value;
                OnPropertyChanged("Email");
            }
        }
    }

    // 0 = Redovan, 1 = VIP (redni broj izabrane stavke u ComboBox-u)
    private int statusIndex;
    public int StatusIndex
    {
        get
        {
            return statusIndex;
        }
        set
        {
            if (value != statusIndex)
            {
                statusIndex = value;
                OnPropertyChanged("StatusIndex");
            }
        }
    }

    // string, a ne int, da bi korisnik mogao da kuca slobodno; proverava se u servisu
    private string godinaClanstva = "";
    public string GodinaClanstva
    {
        get
        {
            return godinaClanstva;
        }
        set
        {
            if (value != godinaClanstva)
            {
                godinaClanstva = value;
                OnPropertyChanged("GodinaClanstva");
            }
        }
    }

    private string ulica = "";
    public string Ulica
    {
        get
        {
            return ulica;
        }
        set
        {
            if (value != ulica)
            {
                ulica = value;
                OnPropertyChanged("Ulica");
            }
        }
    }

    private string broj = "";
    public string Broj
    {
        get
        {
            return broj;
        }
        set
        {
            if (value != broj)
            {
                broj = value;
                OnPropertyChanged("Broj");
            }
        }
    }

    private string grad = "";
    public string Grad
    {
        get
        {
            return grad;
        }
        set
        {
            if (value != grad)
            {
                grad = value;
                OnPropertyChanged("Grad");
            }
        }
    }

    private string drzava = "";
    public string Drzava
    {
        get
        {
            return drzava;
        }
        set
        {
            if (value != drzava)
            {
                drzava = value;
                OnPropertyChanged("Drzava");
            }
        }
    }

    // ----- samo za prikaz u tabeli glavnog prozora -----

    public string AdresaTekst
    {
        get { return Ulica + " " + Broj + ", " + Grad; }
    }

    public string StatusTekst
    {
        get
        {
            if (StatusIndex == 1)
            {
                return "VIP";
            }
            return "Redovan";
        }
    }

    // podaci koje forma ne menja, ali ne smeju da se izgube pri izmeni
    private List<int> kupovinaIds = new List<int>();
    private List<int> listaZeljaIds = new List<int>();
    private double prosecnaOcena;

    // prazan DTO (za dodavanje novog posetioca)
    public PosetilacDTO()
    {
    }

    // DTO napravljen od postojeceg posetioca (za prikaz i izmenu)
    public PosetilacDTO(Posetilac posetilac)
    {
        Id = posetilac.Id;
        brojClanskeKarte = posetilac.BrojClanskeKarte;
        ime = posetilac.Ime;
        prezime = posetilac.Prezime;
        datumRodjenja = posetilac.DatumRodjenja;
        kontaktTelefon = posetilac.KontaktTelefon;
        email = posetilac.Email;
        godinaClanstva = posetilac.TrenutnaGodinaClanstva.ToString();
        ulica = posetilac.Adresa.Ulica;
        broj = posetilac.Adresa.Broj;
        grad = posetilac.Adresa.Grad;
        drzava = posetilac.Adresa.Drzava;

        if (posetilac.Status == StatusPosetioca.V)
        {
            statusIndex = 1;
        }
        else
        {
            statusIndex = 0;
        }

        kupovinaIds = new List<int>(posetilac.KupovinaIds);
        listaZeljaIds = new List<int>(posetilac.ListaZeljaIds);
        prosecnaOcena = posetilac.ProsecnaOcena;
    }

    // Pravi model Posetilac od podataka iz DTO-a
    public Posetilac ToPosetilac()
    {
        Posetilac posetilac = new Posetilac();
        posetilac.Id = Id;
        posetilac.BrojClanskeKarte = BrojClanskeKarte.Trim();
        posetilac.Ime = Ime.Trim();
        posetilac.Prezime = Prezime.Trim();
        posetilac.KontaktTelefon = KontaktTelefon.Trim();
        posetilac.Email = Email.Trim();
        posetilac.Adresa.Ulica = Ulica.Trim();
        posetilac.Adresa.Broj = Broj.Trim();
        posetilac.Adresa.Grad = Grad.Trim();
        posetilac.Adresa.Drzava = Drzava.Trim();

        // ako datum nije izabran, ostaje DateTime.MinValue pa servis javi gresku
        if (DatumRodjenja != null)
        {
            posetilac.DatumRodjenja = DatumRodjenja.Value;
        }

        // ako nije upisan broj, ostaje 0 pa servis javi gresku
        int godina;
        if (int.TryParse(GodinaClanstva.Trim(), out godina))
        {
            posetilac.TrenutnaGodinaClanstva = godina;
        }

        if (StatusIndex == 1)
        {
            posetilac.Status = StatusPosetioca.V;
        }
        else
        {
            posetilac.Status = StatusPosetioca.R;
        }

        posetilac.KupovinaIds = new List<int>(kupovinaIds);
        posetilac.ListaZeljaIds = new List<int>(listaZeljaIds);
        posetilac.ProsecnaOcena = prosecnaOcena;

        return posetilac;
    }

    // ----- INotifyPropertyChanged (isto kao u primeru sa vezbi) -----

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string name)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(name));
        }
    }
}
