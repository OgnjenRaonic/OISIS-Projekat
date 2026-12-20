using Core.DAO;
using Core.Interfaces;
using Core.Services;
using WpfClient.Controllers;
using WpfClient.Views;

namespace WpfClient;

public static class Program
{
    [STAThread]
    public static void Main()
    {
        // Ovde se povezuju zavisnosti: DAO -> Service -> Controller -> View
        IUserDao userDao = new UserDao();
        IAdresaDao adresaDao = new AdresaDao();
        IAutorDao autorDao = new AutorDao(); 
        IKnjigaDao knjigaDao = new KnjigaDao();
        
        var userService = new UserService(userDao);
        var adresaService = new AdresaService(adresaDao);
        var autorService = new AutorService(autorDao); 
        var knjigaService = new KnjigaService(knjigaDao);

        // posetioci, kupovine i izdavaci (student 1)
        // isti posetilacDao koriste oba servisa, da bi radili nad istom listom
        IPosetilacDao posetilacDao = new PosetilacDao();
        IKupovinaDao kupovinaDao = new KupovinaDao();
        IIzdavacDao izdavacDao = new IzdavacDao();

        PosetilacService posetilacService = new PosetilacService(posetilacDao, kupovinaDao);
        KupovinaService kupovinaService = new KupovinaService(kupovinaDao, posetilacDao);
        IzdavacService izdavacService = new IzdavacService(izdavacDao);

        var controller = new MainController(userService, adresaService, autorService, knjigaService,
                                            posetilacService, kupovinaService, izdavacService);

        var app = new App();
        // poziv aplikacije
        app.Run(new MainWindow(controller));
    }
}
