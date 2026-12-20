using System.Collections.Generic;
using System.Linq;
using Core.Interfaces;
using Core.Models;
using Core.Utils;

namespace Core.DAO;

public class AutorDao : IAutorDao
{
    private readonly string _putanja = Serijalizacija.Putanja("autori.json");
    private readonly List<Autor> _autori;

    public AutorDao()
    {
        _autori = Serijalizacija.Ucitaj<Autor>(_putanja);
    }

    public List<Autor> GetAll() => _autori;

    public Autor? GetById(int id) => _autori.FirstOrDefault(a => a.Id == id);

    public void Add(Autor autor)
    {
        autor.Id = _autori.Count > 0 ? _autori.Max(a => a.Id) + 1 : 1;
        _autori.Add(autor);
        Save();
    }

    public void Update(Autor autor)
    {
        int index = _autori.FindIndex(a => a.Id == autor.Id);
        if (index != -1)
        {
            _autori[index] = autor;
            Save();
        }
    }

    public void Delete(int id)
    {
        var autor = GetById(id);
        if (autor != null)
        {
            _autori.Remove(autor);
            Save();
        }
    }

    public void Save()
    {
        Serijalizacija.Sacuvaj(_autori, _putanja);
    }
}