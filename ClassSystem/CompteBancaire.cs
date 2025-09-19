using ClassSystem;

abstract class CompteBancaire : IOperation
{
    public string Numero { get; protected set; }
    public double Solde { get; protected set; }
    public event Action<string> Notification;
    
    public CompteBancaire(string numero, double soldeInitial)
    {
        Numero = numero;
        Solde = soldeInitial;
    }

    public abstract void Retrait(double montant);

    public virtual void Depot(double montant)
    {
        Solde += montant;
        Console.WriteLine($"+{montant} euros ajouté. Nouveau solde : {Solde} euros");
        
        Notification?.Invoke($"Dépôt de {montant} euros effectué. Nouveau solde : {Solde}");
    }
    
    protected void Notifier(string message)
    {
        Console.WriteLine(message); // affiche directement
        Notification?.Invoke(message); // prévient les abonnés
    }
}