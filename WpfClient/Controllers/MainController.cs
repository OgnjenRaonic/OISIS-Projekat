using Core.Services;
using Core.Models;
using Core.Utils;

namespace WpfClient.Controllers;

public class MainController
{
    private readonly UserService _userService;
    public UserService UserService { get; }
    public AdresaService AdresaService { get; }
    public AutorService AutorService { get; }
    public KnjigaService KnjigaService { get; }

    // servisi studenta 1 (posetioci, kupovine, izdavaci)
    public PosetilacService PosetilacService { get; }
    public KupovinaService KupovinaService { get; }
    public IzdavacService IzdavacService { get; }

    public MainController(UserService userService, AdresaService adresaService, AutorService autorService, KnjigaService knjigaService,
                          PosetilacService posetilacService, KupovinaService kupovinaService, IzdavacService izdavacService)
    {
        _userService = userService;
        UserService = userService;
        AdresaService = adresaService;
        AutorService = autorService;
        KnjigaService = knjigaService;
        PosetilacService = posetilacService;
        KupovinaService = kupovinaService;
        IzdavacService = izdavacService;
    }

    public List<Autor> GetAllAutore() => AutorService.GetAll();
    public List<Knjiga> GetAllKnjige() => KnjigaService.GetAll();
    public List<Adresa> GetAllAdrese() => AdresaService.GetAll();

    public bool Login(string username, string password)
    {
        return _userService.Login(username, password);
    }
}
