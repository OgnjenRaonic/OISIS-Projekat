using System.ComponentModel;
using System.Runtime.CompilerServices;
using Core.Models;

namespace WpfClient.DTO
{
    public class KnjigeDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _isbn = string.Empty;
        public string ISBN
        {
            get => _isbn;
            set { if (_isbn != value) { _isbn = value; OnPropertyChanged(); } }
        }

        private string _naziv = string.Empty;
        public string Naziv
        {
            get => _naziv;
            set { if (_naziv != value) { _naziv = value; OnPropertyChanged(); } }
        }

        private string _zanr = string.Empty;
        public string Zanr
        {
            get => _zanr;
            set { if (_zanr != value) { _zanr = value; OnPropertyChanged(); } }
        }

        private int _godinaIzdanja;
        public int GodinaIzdanja
        {
            get => _godinaIzdanja;
            set { if (_godinaIzdanja != value) { _godinaIzdanja = value; OnPropertyChanged(); } }
        }

        private decimal _cena;
        public decimal Cena
        {
            get => _cena;
            set { if (_cena != value) { _cena = value; OnPropertyChanged(); } }
        }

        private int _brojStrana;
        public int BrojStrana
        {
            get => _brojStrana;
            set { if (_brojStrana != value) { _brojStrana = value; OnPropertyChanged(); } }
        }

        private int? _izdavacId;
        public int? IzdavacId
        {
            get => _izdavacId;
            set { if (_izdavacId != value) { _izdavacId = value; OnPropertyChanged(); } }
        }

        public KnjigeDTO() { }

        public KnjigeDTO(Knjiga knjiga)
        {
            Id = knjiga.Id;
            ISBN = knjiga.ISBN;
            Naziv = knjiga.Naziv;
            Zanr = knjiga.Zanr;
            GodinaIzdanja = knjiga.GodinaIzdanja;
            Cena = knjiga.Cena;
            BrojStrana = knjiga.BrojStrana;
            IzdavacId = knjiga.IzdavacId;
        }

        public Knjiga ToKnjiga()
        {
            return new Knjiga
            {
                Id = Id,
                ISBN = ISBN,
                Naziv = Naziv,
                Zanr = Zanr,
                GodinaIzdanja = GodinaIzdanja,
                Cena = Cena,
                BrojStrana = BrojStrana,
                IzdavacId = IzdavacId
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}