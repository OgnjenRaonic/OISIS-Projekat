using Core.Models;
using Core.Observer;
using Core.Services;

namespace WpfClient.Controllers;

// Controller (MVC) za posetioce.
// View (prozori) poziva samo kontroler, a kontroler prosledjuje posao modelu (servis -> DAO).
public class PosetilacController
{
    private readonly PosetilacService _posetilacService;

    public PosetilacController(PosetilacService posetilacService)
    {
        _posetilacService = posetilacService;
    }

    public List<Posetilac> GetAll()
    {
        return _posetilacService.GetAll();
    }

    public Posetilac? GetById(int id)
    {
        return _posetilacService.GetById(id);
    }

    public void Add(Posetilac posetilac)
    {
        _posetilacService.Add(posetilac);
    }

    public void Update(Posetilac posetilac)
    {
        _posetilacService.Update(posetilac);
    }

    // brise posetioca i sve njegove kupovine
    public void Delete(int id)
    {
        _posetilacService.Delete(id);
    }

    // vraca poruku o prvoj gresci, ili "" ako su podaci ispravni
    public string ProveriPodatke(Posetilac posetilac, int preskociId)
    {
        return _posetilacService.ProveriPodatke(posetilac, preskociId);
    }

    public void Sacuvaj()
    {
        _posetilacService.Sacuvaj();
    }

    // Observer: prozor se prijavljuje da dobija obavestenja o promenama posetilaca
    public void Subscribe(IObserver observer)
    {
        _posetilacService.Subscribe(observer);
    }
}
