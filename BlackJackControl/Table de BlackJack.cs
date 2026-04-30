using BlackJack.BlackJackGame;
using BlackJackControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BlackJack
{
    public partial class TableDeBlackJack : Form
    {
        private PaquetDeCarte paquet;
        private int x;
        public TableDeBlackJack()
        {
            InitializeComponent();
            paquet = new PaquetDeCarte(52);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            CarteAvecImage uneCarte = new CarteAvecImage(5, Couleur.Pique, 5);
            Carte1.Carte = uneCarte;
            Carte1.ShowFace();

            CarteAvecImage uneCarte2 = new CarteAvecImage(11, Couleur.Coeur, 11);
            Carte2.Carte = uneCarte2;
            Carte2.ShowFace();
        }


        private void carteControl1_Load(object sender, EventArgs e)
        {

        }

        private void carteControl1_Load_1(object sender, EventArgs e)
        {

        }

        private void carteControl1_Load_2(object sender, EventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
