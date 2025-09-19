// See https://aka.ms/new-console-template for more information

// include CompteBancaire

using ClassSystem;

CompteBancaire compte = new CompteBancaire(100);

compte.Depot(50);
compte.Retrait(30);
compte.Retrait(200);

Console.WriteLine($"Solde final = {compte.Solde} euros");


Player player1 = new Player("John");
player1.GagnerPoints(10);
player1.PerdrePoints(3);

Console.WriteLine($"Score final de {player1.Nom} : {player1.Score}");