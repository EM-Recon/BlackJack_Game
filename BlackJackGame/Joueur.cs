namespace BlackJack.BlackJackGame
{
    public class Joueur
    {
        public string Nom { get; set; }
        public List<Carte> Main { get; set; }
        public int Score { get; set; }
        public Joueur(string nom)
        {
            Nom = nom;
            Main = new List<Carte>();
            Score = 0;
        }
        public void AjouterCarte(Carte carte)
        {
            Main.Add(carte);
            // Logique pour mettre à jour le score en fonction de la carte ajoutée
        }
    }
}
