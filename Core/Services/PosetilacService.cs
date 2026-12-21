using Core.Interfaces;
using Core.Models;
using Core.Observer;
using Core.Utils;

namespace Core.Services;

public class PosetilacService
{
    private readonly IPosetilacDao _posetilacDao;
    private readonly IKupovinaDao _kupovinaDao;

    public PosetilacService(IPosetilacDao posetilacDao, IKupovinaDao kupovinaDao)
    {
        _posetilacDao = posetilacDao;
        _kupovinaDao = kupovinaDao;
    }

    public Posetilac? GetById(int id)
    {
        return _posetilacDao.GetById(id);
    }

    public List<Posetilac> GetAll()
    {
        return _posetilacDao.GetAll();
    }

    public void Add(Posetilac posetilac)
    {
        // novi posetilac jos nema kupovina
        posetilac.KupovinaIds = new List<int>();
        posetilac.ProsecnaOcena = 0;
        _posetilacDao.Add(posetilac);
    }

    public void Update(Posetilac posetilac)
    {
        _posetilacDao.Update(posetilac);
    }

    // Observer: prijavljuje posmatraca da dobija obavestenja o promenama posetilaca
    public void Subscribe(IObserver observer)
    {
        _posetilacDao.PosetilacSubject.Subscribe(observer);
    }

    // cuva trenutno stanje u fajl (koristi se za File -> Save)
    public void Sacuvaj()
    {
        _posetilacDao.Sacuvaj();
    }

    // Brise posetioca, a zajedno sa njim i sve njegove kupovine
    public void Delete(int id)
    {
        List<Kupovina> kupovine = _kupovinaDao.GetAll();
        foreach (Kupovina kupovina in kupovine)
        {
            if (kupovina.PosetilacId == id)
            {
                _kupovinaDao.Delete(kupovina.Id);
            }
        }

        _posetilacDao.Delete(id);
    }

    // Proverava sve podatke posetioca.
    // Vraca poruku o prvoj gresci, ili "" ako je sve ispravno.
    // preskociId: ID posetioca koji se menja (0 kod dodavanja), da se ne poredi sam sa sobom.
    public string ProveriPodatke(Posetilac posetilac, int preskociId)
    {
        if (posetilac.BrojClanskeKarte == "")
        {
            return "Unesite broj članske karte.";
        }
        if (PostojiBrojClanskeKarte(posetilac.BrojClanskeKarte, preskociId))
        {
            return "Posetilac sa tim brojem članske karte već postoji.";
        }
        if (posetilac.Ime == "")
        {
            return "Unesite ime.";
        }
        if (posetilac.Prezime == "")
        {
            return "Unesite prezime.";
        }
        if (posetilac.DatumRodjenja == DateTime.MinValue)
        {
            return "Izaberite datum rođenja.";
        }
        if (posetilac.DatumRodjenja > DateTime.Today)
        {
            return "Datum rođenja ne može biti u budućnosti.";
        }
        if (!Provera.JeIspravanTelefon(posetilac.KontaktTelefon))
        {
            return "Telefon sme da sadrži samo cifre i + - / i mora imati bar 6 cifara.";
        }
        if (!Provera.JeIspravanEmail(posetilac.Email))
        {
            return "Neispravan e-mejl (primer: marko@gmail.com).";
        }
        if (posetilac.Adresa.Ulica == "" || posetilac.Adresa.Broj == "" ||
            posetilac.Adresa.Grad == "" || posetilac.Adresa.Drzava == "")
        {
            return "Popunite celu adresu (ulica, broj, grad, država).";
        }
        if (posetilac.TrenutnaGodinaClanstva < 1900 || posetilac.TrenutnaGodinaClanstva > DateTime.Today.Year)
        {
            return "Godina članstva mora biti broj od 1900 do " + DateTime.Today.Year + ".";
        }
        return "";
    }

    // Proverava da li vec postoji posetilac sa datim brojem clanske karte.
    // Posetilac sa ID-jem "preskociId" se ne racuna (koristi se kod izmene).
    public bool PostojiBrojClanskeKarte(string brojClanskeKarte, int preskociId)
    {
        foreach (Posetilac posetilac in _posetilacDao.GetAll())
        {
            if (posetilac.Id != preskociId &&
                posetilac.BrojClanskeKarte.ToLower() == brojClanskeKarte.ToLower())
            {
                return true;
            }
        }
        return false;
    }
}
