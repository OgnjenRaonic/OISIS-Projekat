using Core.DAO;
using Core.Interfaces;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace WpfClient.Controllers
{
    public class KnjigaController
    {
        private readonly IKnjigaDao _knjigaDAO;
        private readonly List<Action> _observers = new();

        public KnjigaController(IKnjigaDao knjigaDAO)
        {
            _knjigaDAO = knjigaDAO;
        }

        public List<Knjiga> GetAllKnjige() => _knjigaDAO.GetAll();

        public Knjiga? GetKnjigaById(int id) => _knjigaDAO.GetById(id);

        public List<Knjiga> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return GetAllKnjige();

            query = query.Trim().ToLower();
            return _knjigaDAO.GetAll()
                .Where(k => k.Naziv.ToLower().Contains(query) || k.ISBN.ToLower().Contains(query))
                .ToList();
        }

        public void Add(Knjiga knjiga)
        {
            _knjigaDAO.Add(knjiga);
            NotifyObservers();
        }

        public void Update(Knjiga knjiga)
        {
            _knjigaDAO.Update(knjiga);
            NotifyObservers();
        }

        public void Delete(int id)
        {
            _knjigaDAO.Delete(id);
            NotifyObservers();
        }

        public void Subscribe(Action observer) => _observers.Add(observer);
        public void Unsubscribe(Action observer) => _observers.Remove(observer);
        private void NotifyObservers() => _observers.ForEach(o => o.Invoke());
    }
}