namespace ClassSystem;

public interface IOperation
{
    void Depot(double montant);
    void Retrait(double montant);
    double Solde { get; }
    string Numero { get; }
}