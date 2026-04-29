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
    public partial class MainControl : UserControl
    {
        private List<CarteControl> cards;
        public MainControl()
        {
            InitializeComponent();
            cards = new List<CarteControl>();
        }


        public int CardCount
        {
            get
            {
                return cards.Count;
            }

            set
            {
                if (value > 0)
                {
                    var ctrlWidth = this.Size.Width-2;
                    var cardWidth = GestionnaireImages.Instance.CardWidth;
                    var showWidth = cardWidth;
                    if ( value >1 )
                    {
                        showWidth = (ctrlWidth-cardWidth)/(value-1);
                        showWidth = Math.Min(showWidth, cardWidth);
                    }

                    if ( cards.Count > 0)
                    {
                        this.Controls.Clear();
                        cards.Clear();
                    }
                    for(int i = 0; i < value; i++)
                    {
                        var c = new CarteControl();
                        c.Size = new Size(0, 0);
                        c.Location = new Point(showWidth * i+2, 0 );
                        c.Click += new EventHandler(OnCardClick);
                        cards.Add(c);
                    }
                    for(int i = value -1; i>= 0; i--)
                    {
                        this.Controls.Add(cards[i] );
                    }
                }
                else
                {
                    this.Controls.Clear();
                    cards.Clear();
                }
            }
        }


        private void OnCardClick( object sender, EventArgs e)
        {

        }
    }
}
