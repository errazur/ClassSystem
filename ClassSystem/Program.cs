// See https://aka.ms/new-console-template for more information
using ClassSystem;

Player player1 = new Player("John");
player1.GagnerPoints(10);
player1.PerdrePoints(3);

Console.WriteLine($"Score final de {player1.Nom} : {player1.Score}");

// Liste des comptes
List<IOperation> comptes = new List<IOperation> {
    new CompteCourant("CC123", 500, 200),
    new CompteEpargne("CE456", 1000, 3)
};

// S'abonner à l'événement pour chaque compte
foreach (var compte in comptes)
{
    if (compte is CompteBancaire cb)
    {
        cb.Notification += msg => Console.WriteLine($"Notification : {msg}");
    }
}

// Création du dictionnaire pour recherche par numéro
Dictionary<string, IOperation> comptesDict = new Dictionary<string, IOperation>();
foreach (var compte in comptes) {
    comptesDict[compte.Numero] = compte;
}

// Affichage et opérations
foreach (var compte in comptes) {
    Console.WriteLine($"Solde avant opérations ({compte.Numero}) : {compte.Solde} euros");
    compte.Depot(100);
    compte.Retrait(50);
    Console.WriteLine($"Solde après opérations ({compte.Numero}) : {compte.Solde} euros\n");
}

// Recherche par numéro
Console.WriteLine("Recherche d'un compte par numéro : CC123");
if (comptesDict.TryGetValue("CC123", out IOperation compteTrouve)) {
    Console.WriteLine($"Compte trouvé : {compteTrouve.Numero}, Solde actuel : {compteTrouve.Solde} euros");
}
else {
    Console.WriteLine("Compte non trouvé !");
}

