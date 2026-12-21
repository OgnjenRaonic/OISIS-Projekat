namespace Core.Observer;

// Subjekat (Subject): cuva listu posmatraca i obavestava ih kada se nesto promeni.
// Svaki DAO ima svoj Subject i poziva NotifyObservers() posle dodavanja, izmene i brisanja.
public class Subject
{
    private List<IObserver> _observers;

    public Subject()
    {
        _observers = new List<IObserver>();
    }

    // posmatrac se prijavljuje da zeli obavestenja
    public void Subscribe(IObserver observer)
    {
        _observers.Add(observer);
    }

    // posmatrac se odjavljuje
    public void Unsubscribe(IObserver observer)
    {
        _observers.Remove(observer);
    }

    // javlja svim prijavljenim posmatracima da su se podaci promenili
    public void NotifyObservers()
    {
        foreach (IObserver observer in _observers)
        {
            observer.Update();
        }
    }
}
