namespace BlackJack.BlackJackGame
{

    public class Carte
    {

        private int valeur;

        public int Valeur { get => valeur; }

        private Couleur couleur;

        public Couleur Couleur { get => couleur; }

        public Carte(int v, Couleur c)
        {
            if (v >= 2 && v <= 14)
            {
                valeur = v;
                couleur = c;
            }
            else
            {
                throw new Exception("Valeur de carte impossible");
            }

        }


        public string Nom
        {
            get
            {
                string nomDeLaCarte = "";
                if (valeur >= 2 && valeur <= 10)
                {
                    nomDeLaCarte = Convert.ToString(valeur);
                }
                else
                {
                    switch (valeur)
                    {
                        case 11:
                            nomDeLaCarte = "Valet";
                            break;
                        case 12:
                            nomDeLaCarte = "Dame";
                            break;
                        case 13:
                            nomDeLaCarte = "Roi";
                            break;
                        case 14:
                            nomDeLaCarte = "As";
                            break;
                    }
                }
                return nomDeLaCarte;
            }
        }

        public override string ToString()
        {
            string nomDeLaCarte = "";
            nomDeLaCarte = Nom;
            //
            nomDeLaCarte += " de ";
            nomDeLaCarte += couleur.ToString();
            return nomDeLaCarte;
        }

        public void ShowFace()
        {
            throw new NotImplementedException();
        }
    }
}