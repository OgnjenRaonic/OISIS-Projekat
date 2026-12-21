using Core.Interfaces;
using Core.Models;
using Core.Observer;

namespace Core.Services;

public class IzdavacService
{
    private readonly IIzdavacDao _izdavacDao;

    public IzdavacService(IIzdavacDao izdavacDao)
    {
        _izdavacDao = izdavacDao;
    }

    public Izdavac? GetById(int id)
    {
        return _izdavacDao.GetById(id);
    }

    public List<Izdavac> GetAll()
    {
        return _izdavacDao.GetAll();
    }

    public void Add(Izdavac izdavac)
    {
        DodajSefaUAutore(izdavac);
        _izdavacDao.Add(izdavac);
    }

    public void Update(Izdavac izdavac)
    {
        DodajSefaUAutore(izdavac);
        _izdavacDao.Update(izdavac);
    }

    // Observer: prijavljuje posmatraca da dobija obavestenja o promenama izdavaca
    public void Subscribe(IObserver observer)
    {
        _izdavacDao.IzdavacSubject.Subscribe(observer);
    }

    // cuva trenutno stanje u fajl (koristi se za File -> Save)
    public void Sacuvaj()
    {
        _izdavacDao.Sacuvaj();
    }

    public void Delete(int id)
    {
        _izdavacDao.Delete(id);
    }

    // Proverava da li vec postoji izdavac sa datom sifrom.
    // Izdavac sa ID-jem "preskociId" se ne racuna (koristi se kod izmene).
    public bool PostojiSifra(string sifra, int preskociId)
    {
        foreach (Izdavac izdavac in _izdavacDao.GetAll())
        {
            if (izdavac.Id != preskociId && izdavac.Sifra.ToLower() == sifra.ToLower())
            {
                return true;
            }
        }
        return false;
    }

    // Postavlja izdavaca knjige (izdavacId = 0 znaci da knjiga nema izdavaca).
    // Knjigu prvo sklanjamo sa spiska starog izdavaca, pa je dodajemo novom.
    // Posle ovoga treba sacuvati i knjigu (KnjigaService.Update).
    public void PostaviIzdavacaKnjige(Knjiga knjiga, int izdavacId)
    {
        foreach (Izdavac izdavac in _izdavacDao.GetAll())
        {
            if (izdavac.KnjigaIds.Contains(knjiga.Id))
            {
                izdavac.KnjigaIds.Remove(knjiga.Id);
                _izdavacDao.Update(izdavac);
            }
        }

        if (izdavacId == 0)
        {
            knjiga.IzdavacId = null;
            return;
        }

        Izdavac? noviIzdavac = _izdavacDao.GetById(izdavacId);
        if (noviIzdavac != null)
        {
            noviIzdavac.KnjigaIds.Add(knjiga.Id);
            _izdavacDao.Update(noviIzdavac);
            knjiga.IzdavacId = izdavacId;
        }
    }

    // Sef izdavaca je jedan od autora tog izdavaca, pa mora biti i u spisku autora
    private void DodajSefaUAutore(Izdavac izdavac)
    {
        if (izdavac.SefId != 0 && !izdavac.AutorIds.Contains(izdavac.SefId))
        {
            izdavac.AutorIds.Add(izdavac.SefId);
        }
    }
}
