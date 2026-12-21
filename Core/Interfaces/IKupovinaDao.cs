using Core.Models;
using Core.Observer;

namespace Core.Interfaces;

public interface IKupovinaDao
{
    Kupovina? GetById(int id);

    List<Kupovina> GetAll();

    void Add(Kupovina kupovina);

    void Update(Kupovina kupovina);

    void Delete(int id);

    void Sacuvaj();

    // subjekat kod koga se prijavljuju posmatraci (Observer sablon)
    Subject KupovinaSubject { get; }
}
