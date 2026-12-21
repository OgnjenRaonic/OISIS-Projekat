using Core.Models;
using Core.Observer;
using Core.Services;

namespace WpfClient.Controllers;

// Controller (MVC) za izdavace
public class IzdavacController
{
    private readonly IzdavacService _izdavacService;

    public IzdavacController(IzdavacService izdavacService)
    {
        _izdavacService = izdavacService;
    }

    public List<Izdavac> GetAll()
    {
        return _izdavacService.GetAll();
    }

    public Izdavac? GetById(int id)
    {
        return _izdavacService.GetById(id);
    }

    // povezuje knjigu sa izdavacem (0 = knjiga nema izdavaca)
    public void PostaviIzdavacaKnjige(Knjiga knjiga, int izdavacId)
    {
        _izdavacService.PostaviIzdavacaKnjige(knjiga, izdavacId);
    }

    public void Sacuvaj()
    {
        _izdavacService.Sacuvaj();
    }

    // Observer: prijava posmatraca za promene izdavaca
    public void Subscribe(IObserver observer)
    {
        _izdavacService.Subscribe(observer);
    }
}
