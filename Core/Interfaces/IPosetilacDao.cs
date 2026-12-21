using Core.Models;
using Core.Observer;

namespace Core.Interfaces;

public interface IPosetilacDao
{
    Posetilac? GetById(int id);

    List<Posetilac> GetAll();

    void Add(Posetilac posetilac);

    void Update(Posetilac posetilac);

    void Delete(int id);

    void Sacuvaj();

    // subjekat kod koga se prijavljuju posmatraci (Observer sablon)
    Subject PosetilacSubject { get; }
}
