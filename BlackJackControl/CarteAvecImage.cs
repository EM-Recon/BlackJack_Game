using BlackJack;
using System;
using BlackJackControl;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlackJack.BlackJackGame;

namespace BlackJackControl
{
    public class CarteAvecImage : Carte
    {
        public int Position { get; private set; }

        public Bitmap Face { get; private set; }
        public Bitmap Back { get; private set; }

        public CarteAvecImage(int posInSet, Couleur s, int val) : base(val, s)
        {
            // Correction : si la valeur est 14 (As), la position doit être 1
            if (posInSet == 14)
                Position = 1;
            else
                Position = posInSet;

            Back = GestionnaireImages.Instance.BackFace;
            Face = GestionnaireImages.Instance.GetFace(this);
        }
    }

}
