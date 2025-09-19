class CompteCourant : CompteBancaire
{
    public double DecouvertAutorise { get; set; }

    public CompteCourant(string numero, double soldeInitial, double decouvert)
        : base(numero, soldeInitial)
    {
        DecouvertAutorise = decouvert;
    }

    public override void Retrait(double montant)
    {
        try
        {
            if (Solde - montant >= -DecouvertAutorise)
                throw new InvalidOperationException("Dépassement de découvert !");
            Solde -= Math.Min(montant, Solde + DecouvertAutorise);
            Notifier($"Retrait de {montant} effectué. Nouveau solde : {Solde}");
        }
        catch (InvalidOperationException e)
        {
            Notifier(e.Message);
        }
    }
}