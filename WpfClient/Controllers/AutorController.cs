using System;
using System.Collections.Generic;
using System.Linq;
using Core.DAO;
using Core.Interfaces;
using Core.Models;

namespace WpfClient.Controllers
{
    public class AutorController
    {
        private readonly IAutorDao _autorDAO;
        private readonly List<Action> _observers = new();

        public AutorController(IAutorDao autorDAO)
        {
            _autorDAO = autorDAO;
        }

        public List<Autor> GetAllAutori() => _autorDAO.GetAll();

        public Autor? GetAutorById(int id) => _autorDAO.GetById(id);

        public List<Autor> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return GetAllAutori();

            query = query.Trim().ToLower();
            return _autorDAO.GetAll()
                .Where(a => a.Ime.ToLower().Contains(query) || a.Prezime.ToLower().Contains(query))
                .ToList();
        }

        public void Add(Autor autor)
        {
            _autorDAO.Add(autor);
            NotifyObservers();
        }

        public void Update(Autor autor)
        {
            _autorDAO.Update(autor);
            NotifyObservers();
        }

        public void Delete(int id)
        {
            _autorDAO.Delete(id);
            NotifyObservers();
        }

        public void Subscribe(Action observer) => _observers.Add(observer);
        public void Unsubscribe(Action observer) => _observers.Remove(observer);
        private void NotifyObservers() => _observers.ForEach(o => o.Invoke());
    }
}