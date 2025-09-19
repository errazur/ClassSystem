namespace ClassSystem;

public class Player
{
    public string Nom { get; private set; }
    public int Score { get; private set; }

    public Player(string nom)
    {
        Nom = nom;
        Score = 0;
    }

    public void GagnerPoints(int points)
    {
        Score += points;
        Console.WriteLine($"{Nom} a gagné {points} points. Score actuel : {Score}");
    }

    public void PerdrePoints(int points)
    {
        Score -= points;
        Console.WriteLine($"{Nom} a perdu {points} points. Score actuel : {Score}");
    }
}