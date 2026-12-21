namespace Core.Utils;

// Jednostavne provere formata koje koriste servisi
public static class Provera
{
    // E-mejl mora da ima nesto pre @, a posle @ mora da postoji tacka (npr. marko@gmail.com)
    public static bool JeIspravanEmail(string email)
    {
        int pozicijaEt = email.IndexOf('@');
        int pozicijaTacke = email.LastIndexOf('.');

        return pozicijaEt > 0 &&
               pozicijaTacke > pozicijaEt + 1 &&
               pozicijaTacke < email.Length - 1 &&
               !email.Contains(' ');
    }

    // Telefon sme da sadrzi cifre i znakove + - / i razmak, a mora imati bar 6 cifara
    public static bool JeIspravanTelefon(string telefon)
    {
        int brojCifara = 0;

        foreach (char znak in telefon)
        {
            if (char.IsDigit(znak))
            {
                brojCifara++;
            }
            else if (znak != '+' && znak != '-' && znak != '/' && znak != ' ')
            {
                return false;
            }
        }

        return brojCifara >= 6;
    }
}
