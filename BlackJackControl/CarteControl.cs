using BlackJackControl;
using BlackJackGame;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BlackJackControl
{
    public partial class CarteControl : UserControl
    {
        private CarteAvecImage _Card;
        private Bitmap _back;
        private Bitmap _face;
        public CarteControl()
        {
            //Card = null;
            InitializeComponent();
            //var size = new Size(this._back.Width, this._back.Height);
            //this.Size = size;
            Carte = null;
        }

        public new void OnPaint(PaintEventArgs e)
        {





        }

        public new Size Size
        {
            get
            {
                var s = new Size(GestionnaireImages.Instance.CardWidth, GestionnaireImages.Instance.CardHeight);
                base.Size = s;
                return s;
            }

            set
            {
                var s = new Size(GestionnaireImages.Instance.CardWidth, GestionnaireImages.Instance.CardHeight);
                base.Size = s;
            }
        }


        public CarteAvecImage Carte
        {
            get
            {
                return _Card;
            }

            set
            {
                _Card = value;
                _back = GestionnaireImages.Instance.BackFace;
                _face = GestionnaireImages.Instance.GetFace(_Card);
                ShowBack();
            }
        }

        public void ShowBack()
        {
            if (_back != null)
                this.pictureBoxCard.Image = _back;
        }

        public void ShowFace()
        {
            if (_face != null)
                this.pictureBoxCard.Image = _face;
        }
        
    }
}
