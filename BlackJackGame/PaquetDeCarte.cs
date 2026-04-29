namespace BlackJack.BlackJackGame
{
    public class PaquetDeCarte
    {
        private List<Carte> lesCartes;

        public int Taille => lesCartes.Count;

        // Sabot de Blackjack : 6 jeux de 52 cartes
        public PaquetDeCarte(int v)
        {
            lesCartes = new List<Carte>();
            RemplirSabot(6);
            MelangerUnPaquet();
        }

        // Remplit le sabot avec N jeux de 52 cartes
        private void RemplirSabot(int nombreDeJeux)
        {
            for (int n = 0; n < nombreDeJeux; n++)
            {
                foreach (Couleur c in Enum.GetValues(typeof(Couleur)))
                {
                    for (int valeur = 2; valeur <= 14; valeur++)
                    {
                        lesCartes.Add(new Carte(valeur, c));
                    }
                }
            }
        }

        // Mélange du sabot
        private void MelangerUnPaquet()
        {
            Random rnd = new Random();
            lesCartes = lesCartes.OrderBy(c => rnd.Next()).ToList();
        }

        // Tire une carte du dessus
        public Carte PrendreUneCarte()
        {
            if (lesCartes.Count == 0)
                throw new InvalidOperationException("Le sabot est vide !");

            Carte c = lesCartes[^1];
            lesCartes.RemoveAt(lesCartes.Count - 1);
            return c;
        }
    }
}
