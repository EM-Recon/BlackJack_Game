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
        /// <summary>
        /// Position dans la suite de carte de 1 à Roi
        /// 1 - As
        /// ...
        /// </summary>
        public int Position { get; private set; }

        public Bitmap Face { get; private set; }
        public Bitmap Back {  get; private set; }

        public CarteAvecImage( int posInSet, Couleur s, int val) : base(val, s)
        {
            Position = posInSet;
            Back = GestionnaireImages.Instance.BackFace;
            Face = GestionnaireImages.Instance.GetFace(this);
        }
    }
}
