using Core.Models;
using Core.Observer;
using Core.Services;

namespace WpfClient.Controllers;

// Controller (MVC) za kupovine
public class KupovinaController
{
    private readonly KupovinaService _kupovinaService;

    public KupovinaController(KupovinaService kupovinaService)
    {
        _kupovinaService = kupovinaService;
    }

    public List<Kupovina> GetAll()
    {
        return _kupovinaService.GetAll();
    }

    // vraca samo kupovine jednog posetioca
    public List<Kupovina> GetZaPosetioca(int posetilacId)
    {
        List<Kupovina> rezultat = new List<Kupovina>();
        foreach (Kupovina kupovina in _kupovinaService.GetAll())
        {
            if (kupovina.PosetilacId == posetilacId)
            {
                rezultat.Add(kupovina);
            }
        }
        return rezultat;
    }

    public void Sacuvaj()
    {
        _kupovinaService.Sacuvaj();
    }

    // Observer: prijava posmatraca za promene kupovina
    public void Subscribe(IObserver observer)
    {
        _kupovinaService.Subscribe(observer);
    }
}
