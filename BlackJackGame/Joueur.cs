namespace BlackJack.BlackJackGame
{
    public class Joueur
    {
        public string Nom { get; set; }
        public List<Carte> Main { get; set; }
        public int Score { get; private set; }

        public Joueur(string nom)
        {
            Nom = nom;
            Main = new List<Carte>();
            Score = 0;
        }

        public void AjouterCarte(Carte carte)
        {
            Main.Add(carte);
            CalculerScore();
        }

        private void CalculerScore()
        {
            int total = 0;
            int nbAs = 0;

            foreach (var carte in Main)
            {
                if (carte != null)
                {
                    total += carte.ValeurBlackjack;

                    if (carte.Valeur == 14) // As
                        nbAs++;
                }

            // Ajustement des As si on dépasse 21
            while (total > 21 && nbAs > 0)
            {
                total -= 10; // un As passe de 11 à 1
                nbAs--;
            }
            Score = total;
        }
    }
                // Ajustement des As si on dépasse 21
                while (total > 21 && nbAs > 0)
                {
                    total -= 10; // un As passe de 11 à 1
                    nbAs--;
                }

                Score = total;
            }
        }
            public void ViderMain()
        {
            Main.Clear();
            Score = 0;
        }
    }
}

