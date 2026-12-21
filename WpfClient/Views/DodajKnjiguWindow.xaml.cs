using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Core.Models;

namespace WpfClient.Views;

public partial class DodajKnjiguWindow : Window
{
    public Knjiga? KreiranaKnjiga { get; private set; }

    // izdavaci koji se nude u padajucoj listi (istim redom kao u listi)
    private readonly List<Izdavac> _izdavaci;

    // ID izabranog izdavaca, 0 ako knjiga nema izdavaca
    public int IzabraniIzdavacId { get; private set; }

    public DodajKnjiguWindow(List<Izdavac> izdavaci)
    {
        InitializeComponent();
        _izdavaci = izdavaci;
        PopuniIzdavace();
        ValidateForm(null, null!);
    }

    // Prva stavka je "nema izdavaca", a posle nje idu nazivi svih izdavaca
    private void PopuniIzdavace()
    {
        cmbIzdavac.Items.Add("(nema izdavača)");
        foreach (Izdavac izdavac in _izdavaci)
        {
            cmbIzdavac.Items.Add(izdavac.Naziv);
        }
        cmbIzdavac.SelectedIndex = 0;
    }

    private void ValidateForm(object? sender, TextChangedEventArgs e)
    {
        bool validIsbn = !string.IsNullOrWhiteSpace(txtIsbn.Text);
        bool validNaziv = !string.IsNullOrWhiteSpace(txtNaziv.Text);
        bool validZanr = !string.IsNullOrWhiteSpace(txtZanr.Text);
        bool validGodina = int.TryParse(txtGodinaIzdanja.Text.Trim(), out int godina) && godina > 0 && godina <= DateTime.Now.Year + 1;
        bool validCena = decimal.TryParse(
            txtCena.Text.Trim().Replace(',', '.'),
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            out decimal cena) && cena >= 0;
        bool validStrane = int.TryParse(txtBrojStrana.Text.Trim(), out int strane) && strane > 0;

        if (btnPotvrdi != null)
        {
            btnPotvrdi.IsEnabled = validIsbn && validNaziv && validZanr && validGodina && validCena && validStrane;
        }
    }

    private void BtnPotvrdi_Click(object sender, RoutedEventArgs e)
    {
        int.TryParse(txtGodinaIzdanja.Text.Trim(), out int godina);
        decimal.TryParse(
            txtCena.Text.Trim().Replace(',', '.'),
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            out decimal cena);
        int.TryParse(txtBrojStrana.Text.Trim(), out int strane);

        KreiranaKnjiga = new Knjiga
        {
            ISBN = txtIsbn.Text.Trim(),
            Naziv = txtNaziv.Text.Trim(),
            Zanr = txtZanr.Text.Trim(),
            GodinaIzdanja = godina,
            Cena = cena,
            BrojStrana = strane
        };

        // stavka 0 je "nema izdavaca", pa je izdavac na mestu i u listi _izdavaci na mestu i - 1
        IzabraniIzdavacId = 0;
        if (cmbIzdavac.SelectedIndex > 0)
        {
            IzabraniIzdavacId = _izdavaci[cmbIzdavac.SelectedIndex - 1].Id;
        }

        DialogResult = true;
        Close();
    }

    private void BtnOdustani_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}