

using BlackJack.BlackJackGame;
using BlackJackControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BlackJack
{
    public partial class TableDeBlackJack : Form
    {
        Joueur joueur1 = new Joueur("Player1");
        Joueur croupier = new Joueur("Croupier");

        private PaquetDeCarte paquet;
        public TableDeBlackJack()
        {
            InitializeComponent();
            paquet = new PaquetDeCarte(52);
            ButtonHit.Visible = false;
            ButtonStand.Visible = false;
            ButtonSplit.Visible = false;
            ButtonDouble.Visible = false;
            ButtonSurrender.Visible = false;
            timer1.Interval = 800;
            _userGuard = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private Random rnd = new Random();
        int nbCartesTirees = 0;
        private int _etapeTirageCarte;
        private bool _userGuard;
        private int _etapeTirageCarteCroupier;

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (!_userGuard)
                return;

            textboxJoueur.Visible = true;
            textboxJoueur.Enabled.ToString();
            textboxJoueur.Font = new Font(textboxJoueur.Font.FontFamily, 30, FontStyle.Bold);
            textboxJoueur.TextAlign = HorizontalAlignment.Center;
            textboxJoueur.Size = new Size(60, 60);

            TirerCarte();
            textboxJoueur.Text = joueur1.Score.ToString();
            verifierDefaite();



        }
        private void TirerCarte()
        {
            // Premier clic → tirer 2 cartes
            if (nbCartesTirees == 0)
            {
                ButtonStand.Enabled = true;
                ButtonStand.BackColor = Color.White;
                ButtonStand.FlatStyle = FlatStyle.Standard;

                timer1.Start();
                _userGuard = false;
                _etapeTirageCarte = 0;
                _etapeTirageCarteCroupier = 0;
                TirerCarteEnEtapes(_etapeTirageCarte);


                return;

            }
            if (nbCartesTirees == 2)
            {
                Carte3.Show();
                Carte3.ShowBack();
                Carte3.Carte = TirerCarteAleatoire();
                Thread.Sleep(300);
                Carte3.ShowFace();
                nbCartesTirees++;
                joueur1.AjouterCarte(Carte3.Carte);
                return;
            }

            if (nbCartesTirees == 3)
            {
                Carte4.Show();
                Carte4.Carte = TirerCarteAleatoire();
                Thread.Sleep(300);
                Carte4.ShowFace();
                nbCartesTirees++;
                joueur1.AjouterCarte(Carte4.Carte);
                return;
            }

            if (nbCartesTirees == 4)
            {
                Carte5.Show();
                Carte5.Carte = TirerCarteAleatoire();
                Thread.Sleep(300);
                Carte5.ShowFace();
                nbCartesTirees++;
                joueur1.AjouterCarte(Carte5.Carte);
                return;
            }

            if (nbCartesTirees == 5)
            {
                Carte6.Show();
                Carte6.Carte = TirerCarteAleatoire();
                Thread.Sleep(300);
                Carte6.ShowFace();
                nbCartesTirees++;
                joueur1.AjouterCarte(Carte6.Carte);
                return;
            }
            if (nbCartesTirees == 6)
            {
                Carte7.Show();
                Carte7.Carte = TirerCarteAleatoire();
                Thread.Sleep(300);
                Carte7.ShowFace();
                nbCartesTirees++;
                joueur1.AjouterCarte(Carte7.Carte);
                return;
            }
            if (nbCartesTirees == 7)
            {
                Carte8.Show();
                Carte8.Carte = TirerCarteAleatoire();
                Thread.Sleep(300);
                Carte8.ShowFace();
                nbCartesTirees++;
                joueur1.AjouterCarte(Carte8.Carte);
                return;
            }
            if (nbCartesTirees == 8)
            {
                Carte9.Show();
                Carte9.Carte = TirerCarteAleatoire();
                Thread.Sleep(300);
                Carte9.ShowFace();
                nbCartesTirees++;
                joueur1.AjouterCarte(Carte9.Carte);
                return;
            }
            if (nbCartesTirees == 9)
            {
                Carte10.Show();
                Carte10.Carte = TirerCarteAleatoire();
                Thread.Sleep(300);
                Carte10.ShowFace();
                nbCartesTirees++;
                joueur1.AjouterCarte(Carte10.Carte);
                return;
            }
        }

        private void TirerCarteEnEtapes(int etape)
        {
            switch (etape)
            {
                case 0:
                    Carte1.Carte = TirerCarteAleatoire();
                    joueur1.AjouterCarte(Carte1.Carte);
                    textboxJoueur.Text = joueur1.Score.ToString();
                    Carte1.ShowFace();

                    _etapeTirageCarte++;
                    break;

                case 1:
                    textboxCroupier.Visible = true;
                    textboxCroupier.Enabled.ToString();
                    textboxCroupier.Font = new Font(textboxJoueur.Font.FontFamily, 30, FontStyle.Bold);
                    textboxCroupier.TextAlign = HorizontalAlignment.Center;
                    textboxCroupier.Size = new Size(60, 60);
                    CarteCroupier1.Carte = TirerCarteAleatoire();
                    croupier.AjouterCarte(CarteCroupier1.Carte);
                    textboxCroupier.Text = croupier.Score.ToString();
                    CarteCroupier1.ShowFace();

                    _etapeTirageCarte++;
                    break;


                case 2:
                    Carte2.Carte = TirerCarteAleatoire();
                    joueur1.AjouterCarte(Carte2.Carte);
                    textboxJoueur.Text = joueur1.Score.ToString();
                    Carte2.ShowFace();

                    nbCartesTirees = 2;
                    textboxJoueur.Text = joueur1.Score.ToString();

                    timer1.Stop(); // Arrêter le timer après les 3 premières cartes
                    _etapeTirageCarte = 0; // Réinitialiser pour les prochains tirages
                    _userGuard = true; // Permettre à l'utilisateur d'interagir à nouveau

                    if (joueur1.Score == 21 && joueur1.Main.Count == 2)
                    {
                        MessageBox.Show("Blackjack ! Vous gagnez 1,5x votre mise !");
                        monArgent += (int)(maMise * 2.5); // gain classique : mise + 1,5x mise
                        maMise = 0;

                        joueur1.ViderMain();
                        croupier.ViderMain();
                        ResetToInitialState();
                        MettreAJourAffichage();
                        return;
                    }
                    break;
            }
            return;
        }

        private void TirerCarteCroupier(int etape)
        {
                switch (etape)
                {
                    case 0:
                        CarteCroupier2.Show();
                        CarteCroupier2.Carte = TirerCarteAleatoire();
                        CarteCroupier2.ShowFace();
                        croupier.AjouterCarte(CarteCroupier2.Carte);
                        textboxCroupier.Text = croupier.Score.ToString();
                        _etapeTirageCarteCroupier++;
                        break;

                    case 1:
                        CarteCroupier3.Show();
                        CarteCroupier3.Carte = TirerCarteAleatoire();
                        CarteCroupier3.ShowFace();
                        croupier.AjouterCarte(CarteCroupier3.Carte);
                        textboxCroupier.Text = croupier.Score.ToString();
                        _etapeTirageCarteCroupier++;
                        break;

                    case 2:
                        CarteCroupier4.Show();
                        CarteCroupier4.Carte = TirerCarteAleatoire();
                        CarteCroupier4.ShowFace();
                        croupier.AjouterCarte(CarteCroupier4.Carte);
                        textboxCroupier.Text = croupier.Score.ToString();
                        _etapeTirageCarteCroupier++;
                        break;

                    case 3:
                        CarteCroupier5.Show();
                        CarteCroupier5.Carte = TirerCarteAleatoire();
                        CarteCroupier5.ShowFace();
                        croupier.AjouterCarte(CarteCroupier5.Carte);
                        textboxCroupier.Text = croupier.Score.ToString();

                        // Fin du tirage automatique du croupier

                        break;
                }
            if (croupier.Score >= 17)
            {
                timer1.Stop();
                _etapeTirageCarteCroupier = 0; // Réinitialiser pour les prochains tirages
            }
            return;
        }






        private CarteAvecImage TirerCarteAleatoire()
        {
            int valeur = rnd.Next(1, 14); // 1 à 13
            Couleur couleur = (Couleur)rnd.Next(0, 4);

            return new CarteAvecImage(valeur, couleur, valeur);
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
            if (!_userGuard)
                return;
            Cursor.Current = Cursors.Hand;
            timer1.Start();
            while (croupier.Score < 17)
            {
                TirerCarteCroupier(_etapeTirageCarteCroupier);
            }
            timer1.Stop();

            // HIT
            ButtonHit.Enabled = false;
            ButtonHit.Visible = false;



            // SPLIT
            ButtonSplit.Enabled = false;
            ButtonSplit.Visible = false;


            // DOUBLE
            ButtonDouble.Enabled = false;
            ButtonDouble.Visible = false;



            // SURRENDER

            ButtonSurrender.Enabled = false;
            ButtonSurrender.Visible = false;



            if (joueur1.Score > 21)
            {
                MessageBox.Show("Perdu ! Vous avez dépassé 21.");
                maMise = 0;
            }
            else if (croupier.Score > 21)
            {
                MessageBox.Show("Gagné ! Le croupier a dépassé 21.");
                monArgent += maMise * 2;
                maMise = 0;
            }
            else if (joueur1.Score > croupier.Score)
            {
                MessageBox.Show("Gagné ! Votre score est de " + joueur1.Score + ".");
                monArgent += maMise * 2;
                maMise = 0;
            }
            else if (joueur1.Score < croupier.Score)
            {
                MessageBox.Show("Perdu ! Votre score est de " + joueur1.Score + ".");
                maMise = 0;
            }
            else
            {
                MessageBox.Show("Égalité !");
                monArgent += maMise; // on rend la mise
                maMise = 0;
            }

            // Reset du jeu
            joueur1.ViderMain();
            croupier.ViderMain();
            ResetToInitialState();
            MettreAJourAffichage();
            timer1.Stop();
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Carte2_Load(object sender, EventArgs e)
        {

        }

        private void Carte3_Load(object sender, EventArgs e)
        {
            Carte3.Hide();
        }

        private void Carte4_Load(object sender, EventArgs e)
        {
            Carte4.Hide();
        }

        private void Carte5_Load(object sender, EventArgs e)
        {
            Carte5.Hide();
        }

        private void Carte6_Load(object sender, EventArgs e)
        {
            Carte6.Hide();
        }

        private void Mise_TextChanged(object sender, EventArgs e)
        {

        }

        private void ResetToInitialState()
        {
            nbCartesTirees = 0;

            // Réinitialiser le paquet
            paquet = new PaquetDeCarte(52);

            // Remettre toutes les cartes à null
            Carte1.Carte = null;
            Carte2.Carte = null;
            Carte3.Carte = null;
            Carte4.Carte = null;
            Carte5.Carte = null;
            Carte6.Carte = null;
            CarteCroupier1.Carte = null;

            // État initial : Carte1 et Carte2 visibles face cachée
            Carte1.Show();
            Carte1.ShowBack();

            Carte2.Show();
            Carte2.ShowBack();

            // Les autres cartes cachées comme au démarrage
            Carte3.Hide();
            Carte4.Hide();
            Carte5.Hide();
            Carte6.Hide();
            CarteCroupier1.ShowBack();

            // Boutons comme au début
            ButtonHit.Enabled = true;
            ButtonHit.BackColor = Color.White;
            ButtonHit.FlatStyle = FlatStyle.Standard;


            ButtonStand.Enabled = false;
            ButtonStand.BackColor = Color.Transparent;
            ButtonStand.FlatStyle = FlatStyle.Flat;

            ButtonSplit.Enabled = true;
            ButtonSplit.BackColor = Color.White;
            ButtonSplit.FlatStyle = FlatStyle.Standard;

            ButtonDouble.Enabled = true;
            ButtonDouble.BackColor = Color.White;
            ButtonDouble.FlatStyle = FlatStyle.Standard;

            ButtonSurrender.Enabled = true;
            ButtonSurrender.BackColor = Color.White;
            ButtonSurrender.FlatStyle = FlatStyle.Standard;

            monArgent = monArgent + (maMise / 2);
            soldes.Text = monArgent.ToString();
            maMise = 0;
            Mise.Text = maMise.ToString();

            textboxJoueur.Visible = false;
            textboxCroupier.Visible = false;

        }


        private void ButtonSurrender_Click(object sender, EventArgs e)
        {
            if (!_userGuard)
                return;
            ResetToInitialState();
            MettreAJourAffichage();
            ResetToInitialState();
        }

        private void button_jeton_1_Click(object sender, EventArgs e)
        {
            if (!_userGuard)
                return;
            if (monArgent >= 1)
            {
                maMise = maMise + 1;
                monArgent = monArgent - 1;
                Mise.Text = maMise.ToString();
                soldes.Text = monArgent.ToString();


            }
            else
            {
                MessageBox.Show("Vous n'avez plus d'argent pour miser !");
            }
        }

        private void button_jeton_5_Click(object sender, EventArgs e)
        {
            if (!_userGuard)
                return;
            if (monArgent >= 5)
            {
                maMise = maMise + 5;
                monArgent = monArgent - 5;
                Mise.Text = maMise.ToString();
                soldes.Text = monArgent.ToString();


            }
            else
            {
                MessageBox.Show("Vous n'avez plus d'argent pour miser !");
            }

        }

        private void button_jeton_10_Click(object sender, EventArgs e)
        {
            if (!_userGuard)
                return;
            if (monArgent >= 10)
            {
                maMise = maMise + 10;
                monArgent = monArgent - 10;
                Mise.Text = maMise.ToString();
                soldes.Text = monArgent.ToString();
            }
            else
            {
                MessageBox.Show("Vous n'avez plus d'argent pour miser !");
            }

        }

        private void button_jeton_25_Click(object sender, EventArgs e)
        {
            if (!_userGuard)
                return;
            if (monArgent >= 25)
            {
                maMise = maMise + 25;
                monArgent = monArgent - 25;
                Mise.Text = maMise.ToString();
                soldes.Text = monArgent.ToString();

            }
            else
            {
                MessageBox.Show("Vous n'avez plus d'argent pour miser !");
            }
        }

        private void Carte7_Load(object sender, EventArgs e)
        {
            Carte7.Hide();
        }

        private void Carte8_Load(object sender, EventArgs e)
        {
            Carte8.Hide();
        }

        private void Carte9_Load(object sender, EventArgs e)
        {
            Carte9.Hide();
        }

        private void Carte10_Load(object sender, EventArgs e)
        {
            Carte10.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }





        private void soldes_TextChanged(object sender, EventArgs e)
        {
        }
        public TableDeBlackJack(int soldeInitial)
        {
            InitializeComponent();
            ButtonHit.Visible = false;
            ButtonStand.Visible = false;
            ButtonSplit.Visible = false;
            ButtonDouble.Visible = false;
            ButtonSurrender.Visible = false;

            this.monArgent = soldeInitial;
            this.maMise = 0;
            MettreAJourAffichage();
        }

        private void button1_Click_3(object sender, EventArgs e)
        {
            if (!_userGuard)
                return;

            // On cache aussi le bouton Miser et les jetons
            button_miser.Visible = false;
            button_jeton_1.Visible = false;
            if (maMise > 0)
            {
                ButtonHit.Visible = true;
                ButtonStand.Visible = true;
                ButtonSplit.Visible = true;
                ButtonDouble.Visible = true;
                ButtonSurrender.Visible = true;

                button_jeton_1.Visible = false;
                button_jeton_5.Visible = false;
                button_jeton_10.Visible = false;
                button_jeton_25.Visible = false;
                button_all_in.Visible = false;
                button_croix.Visible = false;
                button_miser.Visible = false;

            }
            else
            {
                MessageBox.Show("Veuillez placer une mise avant de commencer la partie !");
            }
        }

        private void MettreAJourAffichage()
        {
            Mise.Text = maMise.ToString();
            soldes.Text = monArgent.ToString();
            ButtonHit.Visible = false;
            ButtonStand.Visible = false;
            ButtonSplit.Visible = false;
            ButtonDouble.Visible = false;
            ButtonSurrender.Visible = false;

            button_jeton_1.Visible = true;
            button_jeton_5.Visible = true;
            button_jeton_10.Visible = true;
            button_jeton_25.Visible = true;
            button_all_in.Visible = true;
            button_croix.Visible = true;
            button_miser.Visible = true;

            Carte1.ShowBack();
            Carte2.ShowBack();
            Carte3.Hide();
            Carte4.Hide();
            Carte5.Hide();
            Carte6.Hide();
            Carte7.Hide();
            Carte8.Hide();
            Carte9.Hide();
            Carte10.Hide();
            CarteCroupier1.ShowBack();
            CarteCroupier2.Hide();
            CarteCroupier3.Hide();
            CarteCroupier4.Hide();
            CarteCroupier5.Hide();
            CarteCroupier6.Hide();
            CarteCroupier7.Hide();
            CarteCroupier8.Hide();
            CarteCroupier9.Hide();
            CarteCroupier10.Hide();

            nbCartesTirees = 0;
            joueur1.Main.Clear();
            croupier.Main.Clear();
            textboxJoueur.Text = joueur1.Score.ToString();
            textboxCroupier.Text = croupier.Score.ToString();
        }

        private void verifierDefaite()
        {
            if (joueur1.Score > 21)
            {
                MessageBox.Show("Vous avez perdu votre score est de " + joueur1.Score + " c'est supérieur à 21");
                maMise = 0;
                joueur1.ViderMain();
                croupier.ViderMain();
                MettreAJourAffichage();
            }
            if (croupier.Score > 21)
            {
                monArgent = monArgent + (maMise * 2);
                maMise = 0;
                joueur1.ViderMain();
                croupier.ViderMain();
                MettreAJourAffichage();
            }
        }

        private void ButtonDouble_Click(object sender, EventArgs e)
        {
        
            if (!_userGuard)
            return;
            if (monArgent < maMise)
            {
                MessageBox.Show("Vous n'avez pas assez d'argent pour doubler votre mise !");
                return;
            }

            Mise.Text = (maMise * 2).ToString();
            monArgent = (monArgent - maMise);
            soldes.Text = monArgent.ToString();

            TirerCarte();
            textboxJoueur.Text = joueur1.Score.ToString();

            while (croupier.Score < 17)
            {
                TirerCarteCroupier(_etapeTirageCarteCroupier);
            }

            Cursor.Current = Cursors.Hand;

            // HIT
            ButtonHit.Enabled = false;
            ButtonHit.BackColor = Color.White;
            ButtonHit.FlatStyle = FlatStyle.Flat;
            ButtonHit.ForeColor = Color.Red;
            ButtonHit.Text = "...";


            // SPLIT
            ButtonSplit.Enabled = false;
            ButtonSplit.BackColor = Color.White;
            ButtonSplit.FlatStyle = FlatStyle.Flat;
            ButtonSplit.ForeColor = Color.Red;
            ButtonSplit.Text = "...";

            // DOUBLE
            ButtonDouble.Enabled = false;
            ButtonDouble.BackColor = Color.White;
            ButtonDouble.FlatStyle = FlatStyle.Flat;
            ButtonDouble.ForeColor = Color.Red;
            ButtonDouble.Text = "...";

            // SURRENDER

            ButtonSurrender.Enabled = false;
            ButtonSurrender.BackColor = Color.White;
            ButtonSurrender.FlatStyle = FlatStyle.Flat;
            ButtonSurrender.ForeColor = Color.Red;
            ButtonSurrender.Text = "...";

            // STAND

            ButtonStand.Enabled = false;
            ButtonStand.BackColor = Color.White;
            ButtonStand.FlatStyle = FlatStyle.Flat;
            ButtonStand.ForeColor = Color.Red;
            ButtonStand.Text = "...";

            if (joueur1.Score > 21)
            {
                MessageBox.Show("Perdu ! Vous avez dépassé 21.");
                maMise = 0;

            }
            else if (croupier.Score > 21)
            {
                MessageBox.Show("Gagné ! Le croupier a dépassé 21.");
                monArgent += maMise * 2;
                maMise = 0;

            }
            else if (joueur1.Score > croupier.Score)
            {
                MessageBox.Show("Gagné ! Votre score est de " + joueur1.Score + ".");
                monArgent += maMise * 2;
                maMise = 0;

            }
            else if (joueur1.Score < croupier.Score)
            {
                MessageBox.Show("Perdu ! Votre score est de " + joueur1.Score + ".");
                maMise = 0;

            }
            else
            {
                MessageBox.Show("Égalité !");
                monArgent += maMise; // on rend la mise
                maMise = 0;
            }

            // Reset du jeu
            joueur1.ViderMain();
            croupier.ViderMain();
            ResetToInitialState();
            MettreAJourAffichage();

        }

        private void CarteCroupier2_Load(object sender, EventArgs e)
        {
            CarteCroupier2.Hide();
        }

        private void CarteCroupier3_Load(object sender, EventArgs e)
        {
            CarteCroupier3.Hide();
        }

        private void CarteCroupier4_Load(object sender, EventArgs e)
        {
            CarteCroupier4.Hide();
        }

        private void CarteCroupier5_Load(object sender, EventArgs e)
        {
            CarteCroupier5.Hide();
        }

        private void CarteCroupier6_Load(object sender, EventArgs e)
        {
            CarteCroupier6.Hide();
        }
        private void CarteCroupier7_Load(object sender, EventArgs e)
        {
            CarteCroupier7.Hide();
        }

        private void CarteCroupier8_Load(object sender, EventArgs e)
        {
            CarteCroupier8.Hide();
        }

        private void CarteCroupier9_Load(object sender, EventArgs e)
        {
            CarteCroupier9.Hide();
        }

        private void CarteCroupier10_Load(object sender, EventArgs e)
        {
            CarteCroupier10.Hide();
        }

        private void TableDeBlackJack_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_4(object sender, EventArgs e)
        {
            if (!_userGuard)
                return;
            monArgent = monArgent + maMise;
            maMise = 0;
            MettreAJourAffichage();
        }

        private void button_all_in_Click(object sender, EventArgs e)
        {
            if (!_userGuard)
                return;
            if (monArgent > 0)
            {
                maMise += monArgent;
                monArgent = 0;
                MettreAJourAffichage();

            }
            else
            {
                MessageBox.Show("Vous n'avez plus d'argent pour ALL IN !");
            }
        }

        
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (_etapeTirageCarte > 0)
            {
                TirerCarteEnEtapes(_etapeTirageCarte);
            }
        }

        private void SPLITcarte1_Load(object sender, EventArgs e)
        {
            SPLITcarte1.Hide();
        }

        private void SPLITcarte2_Load(object sender, EventArgs e)
        {
            SPLITcarte2.Hide();
        }

        private void SPLITcarte3_Load(object sender, EventArgs e)
        {
            SPLITcarte3.Hide();
        }

        private void SPLITcarte4_Load(object sender, EventArgs e)
        {
            SPLITcarte4.Hide();
        }

        private void SPLITcarte5_Load(object sender, EventArgs e)
        {
            SPLITcarte5.Hide();
        }
        private void SPLITcarte6_Load(object sender, EventArgs e)
        {
            SPLITcarte6.Hide();
        }

        private void SPLITcarte7_Load(object sender, EventArgs e)
        {
            SPLITcarte7.Hide();
        }

        private void SPLITcarte8_Load(object sender, EventArgs e)
        {
            SPLITcarte8.Hide();
        }

        private void textboxsplit_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}

