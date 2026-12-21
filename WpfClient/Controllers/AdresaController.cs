using System;
using System.Collections.Generic;
using Core.DAO;
using Core.Interfaces;
using Core.Models;

namespace WpfClient.Controllers
{
    public class AdresaController
    {
        private readonly IAdresaDao _adresaDAO;
        private readonly List<Action> _observers = new();

        public AdresaController(IAdresaDao adresaDAO)
        {
            _adresaDAO = adresaDAO;
        }

        public List<Adresa> GetAllAdrese() => _adresaDAO.GetAll();

        public Adresa? GetAdresaById(int id) => _adresaDAO.GetById(id);

        public void Add(Adresa adresa)
        {
            _adresaDAO.Add(adresa);
            NotifyObservers();
        }

        public void Update(Adresa adresa)
        {
            _adresaDAO.Update(adresa);
            NotifyObservers();
        }

        public void Delete(int id)
        {
            _adresaDAO.Delete(id);
            NotifyObservers();
        }

        public void Subscribe(Action observer) => _observers.Add(observer);
        public void Unsubscribe(Action observer) => _observers.Remove(observer);
        private void NotifyObservers() => _observers.ForEach(o => o.Invoke());
    }
}