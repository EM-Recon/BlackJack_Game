namespace BlackJack.BlackJackGame
{
    public class Carte
    {
        private int valeur;
        public int Valeur => valeur;

        private Couleur couleur;
        public Couleur Couleur => couleur;

        public Carte(int v, Couleur c)
        {
            if (v < 1 || v > 14)
                throw new Exception("Valeur de carte impossible");

            valeur = v;
            couleur = c;
        }


        public string Nom
        {
            get
            {
                if (valeur >= 2 && valeur <= 10)
                    return valeur.ToString();

                return valeur switch
                {
                    11 => "Valet",
                    12 => "Dame",
                    13 => "Roi",
                    14 => "As",
                    _ => "Inconnu"
                };
            }
        }

        // Valeur Blackjack
        public int ValeurBlackjack
        {
            get
            {
                if (valeur >= 2 && valeur <= 10)
                    return valeur;

                if (valeur >= 11 && valeur <= 13)
                    return 10;

                if (valeur == 14) // As
                    return 11;

                return 0;
            }
        }
        

        public override string ToString()
        {
            return $"{Nom} de {Couleur}";
        }

        // À implémenter selon ton interface graphique
        public void ShowFace()
        {
            // Exemple :
            // this.PictureBox.Image = Ressources.ImagesCartes[valeur][couleur];
            // Pour l'instant on laisse vide
        }
    }
}
