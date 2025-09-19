class CompteEpargne : CompteBancaire
{
    public double TauxInteret { get; set; }

    public CompteEpargne(string numero, double soldeInitial, double taux)
        : base(numero, soldeInitial)
    {
        TauxInteret = taux;
    }

    public override void Retrait(double montant)
    {
        try
        {
            if (montant > Solde)
                throw new InvalidOperationException("Fonds insuffisants !");
            Solde -= montant;
            Notifier($"Retrait de {montant} effectué. Nouveau solde : {Solde}");
        }
        catch (InvalidOperationException e)
        {
            Notifier(e.Message);
        }
    }

    public void AjouterInterets()
    {
        Solde += Solde * TauxInteret / 100;
        Console.WriteLine($"Intérêts ajoutés. Nouveau solde : {Solde} euros");
    }
}