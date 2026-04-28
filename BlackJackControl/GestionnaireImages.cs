using BlackJack;
using BlackJack.BlackJackGame;
using BlackJackControl;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace BlackJackControl
{

    /// <summary>
    /// Gestionnaire des Images des faces de chaque carte.
    /// !!! ATTENTION !!! L'AS est en premier
    /// </summary>
    public class GestionnaireImages
    {
        private static GestionnaireImages _instance;
        public static GestionnaireImages Instance
        {
            get
            {
                if (GestionnaireImages._instance == null)
                {
                    GestionnaireImages._instance = new GestionnaireImages();
                }
                return GestionnaireImages._instance;
            }

            private set
            {
                GestionnaireImages._instance = value;
            }

        }


        private Bitmap _source;
        private int _cardsPerRow;
        private int _rowCount;
        private int _cardCount;
        private int _cardWidth;
        private int _cardHeight;

        public List<Bitmap> ClubFaces { get; private set; }
        public List<Bitmap> DiamondFaces { get; private set; }
        public List<Bitmap> HeartFaces { get; private set; }
        public List<Bitmap> SpadeFaces { get; private set; }
        public List<Bitmap> JokerFaces { get; private set; }
        public Bitmap BackFace { get; private set; }

        public int CardWidth { get => _cardWidth; }
        public int CardHeight {  get => _cardHeight; }


        private GestionnaireImages()
        {
            // Asset
            _source = BlackJackControl.Resources.Cards;
            _cardsPerRow = 13;
            _rowCount = 5;
            _cardCount = _cardsPerRow * _rowCount;
#pragma warning disable CA1416 // Validate platform compatibility
            _cardWidth = _source.Width / _cardsPerRow;
            _cardHeight = _source.Height / _rowCount;
            // Card Faces
            // Club, Diamond, Heart, Spade
            ClubFaces = new List<Bitmap>();
            for (int i = 0; i < 13; i++)
            {
                ClubFaces.Add(this.CropCard(i, 0));
            }
            DiamondFaces = new List<Bitmap>();
            for (int i = 0; i < 13; i++)
            {
                DiamondFaces.Add(this.CropCard(i, 1));
            }
            HeartFaces = new List<Bitmap>();
            for (int i = 0; i < 13; i++)
            {
                HeartFaces.Add(this.CropCard(i, 2));
            }
            SpadeFaces = new List<Bitmap>();
            for (int i = 0; i < 13; i++)
            {
                SpadeFaces.Add(this.CropCard(i, 3));
            }
            JokerFaces = new List<Bitmap>();
            JokerFaces.Add(this.CropCard(0, 4));
            JokerFaces.Add(this.CropCard(1, 4));
            //
            BackFace = this.CropCard(2, 4);
#pragma warning restore CA1416 // Validate platform compatibility
        }


        private Bitmap[,] CropCards()
        {
            var cards = new Bitmap[_rowCount, _cardsPerRow];

            for (int y = 0; y < _rowCount; y++)
            {
                for (int x = 0; x < _cardsPerRow; x++)
                {
                    cards[y, x] = CropCard(x, y);
                }
            }

            return cards;
        }

        private Bitmap CropCard(int x, int y)
        {
            var rect = new Rectangle(x * _cardWidth, y * _cardHeight, _cardWidth, _cardHeight);
#pragma warning disable CA1416 // Validate platform compatibility
            return _source.Clone(rect, _source.PixelFormat);
#pragma warning restore CA1416 // Validate platform compatibility
        }

        internal Bitmap GetFace(CarteAvecImage card)
        {
            Bitmap result = this.BackFace;
            List<Bitmap> faces = null;
            if (card != null)
            {
                switch (card.Couleur)
                {
                    case Couleur.Trefle:
                        faces = this.ClubFaces; break;
                    case Couleur.Carreau:
                        faces = this.DiamondFaces; break;
                    case Couleur.Coeur:
                        faces = this.HeartFaces; break;
                    case Couleur.Pique:
                        faces = this.SpadeFaces; break;
                    case Couleur.Joker:
                        faces = this.JokerFaces; break;
                }
                if (faces != null)
                {
                    result = faces[card.Position - 1];
                }
            }
            //
            return result;
        }
    }
}
