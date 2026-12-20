using System.Collections.Generic;
using System.Linq;
using Core.Interfaces;
using Core.Models;
using Core.Utils;

namespace Core.DAO;

public class AdresaDao : IAdresaDao
{
    private readonly string _putanja = Serijalizacija.Putanja("adrese.json");
    private readonly List<Adresa> _adrese;

    public AdresaDao()
    {
        _adrese = Serijalizacija.Ucitaj<Adresa>(_putanja);
    }

    public List<Adresa> GetAll() => _adrese;

    public Adresa? GetById(int id) => _adrese.FirstOrDefault(a => a.Id == id);

    public void Add(Adresa adresa)
    {
        adresa.Id = _adrese.Count > 0 ? _adrese.Max(a => a.Id) + 1 : 1;
        _adrese.Add(adresa);
        Save();
    }

    public void Update(Adresa adresa)
    {
        int index = _adrese.FindIndex(a => a.Id == adresa.Id);
        if (index != -1)
        {
            _adrese[index] = adresa;
            Save();
        }
    }

    public void Delete(int id)
    {
        var adresa = GetById(id);
        if (adresa != null)
        {
            _adrese.Remove(adresa);
            Save();
        }
    }

    public void Save()
    {
        Serijalizacija.Sacuvaj(_adrese, _putanja);
    }
}