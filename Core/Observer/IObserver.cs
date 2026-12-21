namespace Core.Observer;

// Posmatrac (Observer): objekat koji zeli da bude obavesten kada se podaci promene.
// Npr. glavni prozor, da bi osvezio tabelu posetilaca.
public interface IObserver
{
    void Update();
}
