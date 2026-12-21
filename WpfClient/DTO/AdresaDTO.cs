using System.ComponentModel;
using System.Runtime.CompilerServices;
using Core.Models;

namespace WpfClient.DTO
{
    public class AdresaDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _ulica = string.Empty;
        public string Ulica
        {
            get => _ulica;
            set { if (_ulica != value) { _ulica = value; OnPropertyChanged(); } }
        }

        private string _broj = string.Empty;
        public string Broj
        {
            get => _broj;
            set { if (_broj != value) { _broj = value; OnPropertyChanged(); } }
        }

        private string _grad = string.Empty;
        public string Grad
        {
            get => _grad;
            set { if (_grad != value) { _grad = value; OnPropertyChanged(); } }
        }

        private string _drzava = string.Empty;
        public string Drzava
        {
            get => _drzava;
            set { if (_drzava != value) { _drzava = value; OnPropertyChanged(); } }
        }

        public AdresaDTO() { }

        public AdresaDTO(Adresa adresa)
        {
            Id = adresa.Id;
            Ulica = adresa.Ulica;
            Broj = adresa.Broj;
            Grad = adresa.Grad;
            Drzava = adresa.Drzava;
        }

        public Adresa ToAdresa()
        {
            return new Adresa
            {
                Id = Id,
                Ulica = Ulica,
                Broj = Broj,
                Grad = Grad,
                Drzava = Drzava
            };
        }

        public override string ToString() => $"{Ulica} {Broj}, {Grad}, {Drzava}";

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}