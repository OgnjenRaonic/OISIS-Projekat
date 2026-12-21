using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Core.Models;

namespace WpfClient.DTO
{
    public class AutorDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _ime = string.Empty;
        public string Ime
        {
            get => _ime;
            set { if (_ime != value) { _ime = value; OnPropertyChanged(); OnPropertyChanged(nameof(ImeIPrezime)); } }
        }

        private string _prezime = string.Empty;
        public string Prezime
        {
            get => _prezime;
            set { if (_prezime != value) { _prezime = value; OnPropertyChanged(); OnPropertyChanged(nameof(ImeIPrezime)); } }
        }

        private DateTime _datumRodjenja = DateTime.Now;
        public DateTime DatumRodjenja
        {
            get => _datumRodjenja;
            set { if (_datumRodjenja != value) { _datumRodjenja = value; OnPropertyChanged(); } }
        }

        private Adresa? _adresa;
        public Adresa? Adresa
        {
            get => _adresa;
            set { if (_adresa != value) { _adresa = value; OnPropertyChanged(); } }
        }

        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set { if (_email != value) { _email = value; OnPropertyChanged(); } }
        }

        private string _brojLicneKarte = string.Empty;
        public string BrojLicneKarte
        {
            get => _brojLicneKarte;
            set { if (_brojLicneKarte != value) { _brojLicneKarte = value; OnPropertyChanged(); } }
        }

        private int _godineIskustva;
        public int GodineIskustva
        {
            get => _godineIskustva;
            set { if (_godineIskustva != value) { _godineIskustva = value; OnPropertyChanged(); } }
        }

        public string ImeIPrezime => $"{Ime} {Prezime}";

        public AutorDTO() { }

        public AutorDTO(Autor autor)
        {
            Id = autor.Id;
            Ime = autor.Ime;
            Prezime = autor.Prezime;
            DatumRodjenja = autor.DatumRodjenja;
            Adresa = autor.Adresa;
            Email = autor.Email;
            BrojLicneKarte = autor.BrojLicneKarte;
            GodineIskustva = autor.GodineIskustva;
        }

        public Autor ToAutor()
        {
            return new Autor
            {
                Id = Id,
                Ime = Ime,
                Prezime = Prezime,
                DatumRodjenja = DatumRodjenja,
                Adresa = Adresa,
                Email = Email,
                BrojLicneKarte = BrojLicneKarte,
                GodineIskustva = GodineIskustva
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}