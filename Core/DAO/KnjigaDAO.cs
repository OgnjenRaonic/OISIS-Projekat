using System.Collections.Generic;
using System.Linq;
using Core.Interfaces;
using Core.Models;
using Core.Utils;

namespace Core.DAO;

public class KnjigaDao : IKnjigaDao
{
    private readonly string _putanja = Serijalizacija.Putanja("knjige.json");
    private readonly List<Knjiga> _knjige;

    public KnjigaDao()
    {
        _knjige = Serijalizacija.Ucitaj<Knjiga>(_putanja);
    }

    public List<Knjiga> GetAll() => _knjige;

    public Knjiga? GetById(int id) => _knjige.FirstOrDefault(k => k.Id == id);

    public void Add(Knjiga knjiga)
    {
        knjiga.Id = _knjige.Count > 0 ? _knjige.Max(k => k.Id) + 1 : 1;
        _knjige.Add(knjiga);
        Save();
    }

    public void Update(Knjiga knjiga)
    {
        int index = _knjige.FindIndex(k => k.Id == knjiga.Id);
        if (index != -1)
        {
            _knjige[index] = knjiga;
            Save();
        }
    }

    public void Delete(int id)
    {
        var knjiga = GetById(id);
        if (knjiga != null)
        {
            _knjige.Remove(knjiga);
            Save();
        }
    }

    public void Save()
    {
        Serijalizacija.Sacuvaj(_knjige, _putanja);
    }
}