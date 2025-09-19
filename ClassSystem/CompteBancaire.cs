namespace ClassSystem;

public class CompteBancaire
{
    private double solde;
    // reference de read only => équivalent de get
    public double Solde => solde;

    public CompteBancaire(double soldeInitial)
    {
        solde = soldeInitial;
    }

    public void Depot(double montant)
    {
        solde += montant;
        Console.WriteLine($"+{montant} euros ajouté.");
        Console.WriteLine($"Nouveau solde : {solde} euros.");
    }

    public void Retrait(double montant)
    {
        if (montant <= solde)
        {
            solde -= montant;
            Console.WriteLine($"-{montant} euros retiré.");
            Console.WriteLine($"Nouveau solde : {solde} euros.");
        }
        else
        {
            Console.WriteLine("Fonds insuffisants !");
        }
    }
}