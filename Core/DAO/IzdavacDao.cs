using Core.Interfaces;
using Core.Models;
using Core.Observer;
using Core.Utils;

namespace Core.DAO;

public class IzdavacDao : IIzdavacDao
{
    private readonly string _putanja;
    private List<Izdavac> _izdavaci;

    // Observer: posmatraci (npr. glavni prozor) se ovde prijavljuju
    // i dobijaju obavestenje posle svakog dodavanja, izmene i brisanja izdavaca
    public Subject IzdavacSubject { get; }

    public IzdavacDao()
    {
        _putanja = Serijalizacija.Putanja("izdavaci.json");
        _izdavaci = Serijalizacija.Ucitaj<Izdavac>(_putanja);
        IzdavacSubject = new Subject();
    }

    public Izdavac? GetById(int id)
    {
        foreach (Izdavac izdavac in _izdavaci)
        {
            if (izdavac.Id == id)
            {
                return izdavac;
            }
        }
        return null;
    }

    public List<Izdavac> GetAll()
    {
        return new List<Izdavac>(_izdavaci);
    }

    public void Add(Izdavac izdavac)
    {
        izdavac.Id = SledeciId();
        _izdavaci.Add(izdavac);
        Sacuvaj();
        IzdavacSubject.NotifyObservers();
    }

    public void Update(Izdavac izdavac)
    {
        for (int i = 0; i < _izdavaci.Count; i++)
        {
            if (_izdavaci[i].Id == izdavac.Id)
            {
                _izdavaci[i] = izdavac;
                Sacuvaj();
                IzdavacSubject.NotifyObservers();
                return;
            }
        }
    }

    public void Delete(int id)
    {
        Izdavac? izdavac = GetById(id);
        if (izdavac != null)
        {
            _izdavaci.Remove(izdavac);
            Sacuvaj();
            IzdavacSubject.NotifyObservers();
        }
    }

    public void Sacuvaj()
    {
        Serijalizacija.Sacuvaj(_izdavaci, _putanja);
    }

    private int SledeciId()
    {
        int max = 0;
        foreach (Izdavac izdavac in _izdavaci)
        {
            if (izdavac.Id > max)
            {
                max = izdavac.Id;
            }
        }
        return max + 1;
    }
}
