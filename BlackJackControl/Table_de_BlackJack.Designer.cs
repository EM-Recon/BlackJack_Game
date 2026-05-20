namespace BlackJack
{
    partial class TableDeBlackJack
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TableDeBlackJack));
            Exit = new Button();
            ButtonHit = new Button();
            Carte1 = new BlackJackControl.CarteControl();
            Carte2 = new BlackJackControl.CarteControl();
            CarteCroupier1 = new BlackJackControl.CarteControl();
            CarteCroupier2 = new BlackJackControl.CarteControl();
            CarteCroupier3 = new BlackJackControl.CarteControl();
            CarteCroupier4 = new BlackJackControl.CarteControl();
            CarteCroupier5 = new BlackJackControl.CarteControl();
            CarteCroupier6 = new BlackJackControl.CarteControl();
            Carte3 = new BlackJackControl.CarteControl();
            Carte4 = new BlackJackControl.CarteControl();
            Carte5 = new BlackJackControl.CarteControl();
            Carte6 = new BlackJackControl.CarteControl();
            ButtonSplit = new Button();
            ButtonStand = new Button();
            ButtonDouble = new Button();
            ButtonSurrender = new Button();
            carteControl1 = new BlackJackControl.CarteControl();
            carteControl2 = new BlackJackControl.CarteControl();
            carteControl3 = new BlackJackControl.CarteControl();
            button_jeton_1 = new Button();
            button_jeton_5 = new Button();
            button_jeton_10 = new Button();
            button_jeton_25 = new Button();
            soldes = new TextBox();
            Mise = new TextBox();
            Carte7 = new BlackJackControl.CarteControl();
            Carte8 = new BlackJackControl.CarteControl();
            Carte9 = new BlackJackControl.CarteControl();
            Carte10 = new BlackJackControl.CarteControl();
            textboxJoueur = new TextBox();
            button_miser = new Button();
            CarteCroupier7 = new BlackJackControl.CarteControl();
            CarteCroupier8 = new BlackJackControl.CarteControl();
            CarteCroupier9 = new BlackJackControl.CarteControl();
            CarteCroupier10 = new BlackJackControl.CarteControl();
            textboxCroupier = new TextBox();
            pictureBox2 = new PictureBox();
            button_croix = new Button();
            button_all_in = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            SPLITcarte4 = new BlackJackControl.CarteControl();
            SPLITcarte1 = new BlackJackControl.CarteControl();
            SPLITcarte5 = new BlackJackControl.CarteControl();
            SPLITcarte6 = new BlackJackControl.CarteControl();
            SPLITcarte2 = new BlackJackControl.CarteControl();
            SPLITcarte3 = new BlackJackControl.CarteControl();
            textboxsplit = new TextBox();
            SPLITcarte7 = new BlackJackControl.CarteControl();
            SPLITcarte8 = new BlackJackControl.CarteControl();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // Exit
            // 
            Exit.BackColor = Color.Transparent;
            Exit.BackgroundImage = (Image)resources.GetObject("Exit.BackgroundImage");
            Exit.BackgroundImageLayout = ImageLayout.Zoom;
            Exit.FlatStyle = FlatStyle.Popup;
            Exit.Location = new Point(955, 774);
            Exit.Name = "Exit";
            Exit.Size = new Size(113, 70);
            Exit.TabIndex = 0;
            Exit.UseVisualStyleBackColor = false;
            Exit.Click += button1_Click;
            // 
            // ButtonHit
            // 
            ButtonHit.BackColor = Color.Transparent;
            ButtonHit.BackgroundImage = (Image)resources.GetObject("ButtonHit.BackgroundImage");
            ButtonHit.BackgroundImageLayout = ImageLayout.Zoom;
            ButtonHit.FlatStyle = FlatStyle.Popup;
            ButtonHit.Location = new Point(194, 757);
            ButtonHit.Name = "ButtonHit";
            ButtonHit.Size = new Size(115, 54);
            ButtonHit.TabIndex = 2;
            ButtonHit.UseVisualStyleBackColor = false;
            ButtonHit.Click += button1_Click_1;
            // 
            // Carte1
            // 
            Carte1.Carte = null;
            Carte1.Location = new Point(502, 399);
            Carte1.Name = "Carte1";
            Carte1.Size = new Size(79, 123);
            Carte1.TabIndex = 3;
            Carte1.Load += carteControl1_Load_2;
            // 
            // Carte2
            // 
            Carte2.Carte = null;
            Carte2.Location = new Point(535, 419);
            Carte2.Name = "Carte2";
            Carte2.Size = new Size(79, 123);
            Carte2.TabIndex = 4;
            Carte2.Load += Carte2_Load;
            // 
            // CarteCroupier1
            // 
            CarteCroupier1.Carte = null;
            CarteCroupier1.Location = new Point(285, 115);
            CarteCroupier1.Name = "CarteCroupier1";
            CarteCroupier1.Size = new Size(79, 123);
            CarteCroupier1.TabIndex = 5;
            // 
            // CarteCroupier2
            // 
            CarteCroupier2.Carte = null;
            CarteCroupier2.Location = new Point(327, 84);
            CarteCroupier2.Name = "CarteCroupier2";
            CarteCroupier2.Size = new Size(79, 123);
            CarteCroupier2.TabIndex = 6;
            CarteCroupier2.Load += CarteCroupier2_Load;
            // 
            // CarteCroupier3
            // 
            CarteCroupier3.Carte = null;
            CarteCroupier3.Location = new Point(442, 66);
            CarteCroupier3.Name = "CarteCroupier3";
            CarteCroupier3.Size = new Size(79, 123);
            CarteCroupier3.TabIndex = 7;
            CarteCroupier3.Load += CarteCroupier3_Load;
            // 
            // CarteCroupier4
            // 
            CarteCroupier4.Carte = null;
            CarteCroupier4.Location = new Point(492, 12);
            CarteCroupier4.Name = "CarteCroupier4";
            CarteCroupier4.Size = new Size(79, 123);
            CarteCroupier4.TabIndex = 8;
            CarteCroupier4.Load += CarteCroupier4_Load;
            // 
            // CarteCroupier5
            // 
            CarteCroupier5.Carte = null;
            CarteCroupier5.Location = new Point(577, 66);
            CarteCroupier5.Name = "CarteCroupier5";
            CarteCroupier5.Size = new Size(79, 123);
            CarteCroupier5.TabIndex = 9;
            CarteCroupier5.Load += CarteCroupier5_Load;
            // 
            // CarteCroupier6
            // 
            CarteCroupier6.Carte = null;
            CarteCroupier6.Location = new Point(610, 12);
            CarteCroupier6.Name = "CarteCroupier6";
            CarteCroupier6.Size = new Size(79, 123);
            CarteCroupier6.TabIndex = 10;
            CarteCroupier6.Load += CarteCroupier6_Load;
            // 
            // Carte3
            // 
            Carte3.Carte = null;
            Carte3.Location = new Point(213, 548);
            Carte3.Name = "Carte3";
            Carte3.Size = new Size(79, 123);
            Carte3.TabIndex = 11;
            Carte3.Load += Carte3_Load;
            // 
            // Carte4
            // 
            Carte4.Carte = null;
            Carte4.Location = new Point(327, 548);
            Carte4.Name = "Carte4";
            Carte4.Size = new Size(79, 123);
            Carte4.TabIndex = 12;
            Carte4.Load += Carte4_Load;
            // 
            // Carte5
            // 
            Carte5.Carte = null;
            Carte5.Location = new Point(442, 548);
            Carte5.Name = "Carte5";
            Carte5.Size = new Size(79, 123);
            Carte5.TabIndex = 13;
            Carte5.Load += Carte5_Load;
            // 
            // Carte6
            // 
            Carte6.Carte = null;
            Carte6.Location = new Point(561, 548);
            Carte6.Name = "Carte6";
            Carte6.Size = new Size(79, 123);
            Carte6.TabIndex = 14;
            Carte6.Load += Carte6_Load;
            // 
            // ButtonSplit
            // 
            ButtonSplit.BackColor = Color.Transparent;
            ButtonSplit.BackgroundImage = (Image)resources.GetObject("ButtonSplit.BackgroundImage");
            ButtonSplit.BackgroundImageLayout = ImageLayout.Zoom;
            ButtonSplit.FlatStyle = FlatStyle.Popup;
            ButtonSplit.Location = new Point(502, 757);
            ButtonSplit.Name = "ButtonSplit";
            ButtonSplit.Size = new Size(115, 54);
            ButtonSplit.TabIndex = 15;
            ButtonSplit.UseVisualStyleBackColor = false;
            ButtonSplit.Click += button1_Click_2;
            // 
            // ButtonStand
            // 
            ButtonStand.BackColor = Color.Transparent;
            ButtonStand.BackgroundImage = (Image)resources.GetObject("ButtonStand.BackgroundImage");
            ButtonStand.BackgroundImageLayout = ImageLayout.Zoom;
            ButtonStand.Enabled = false;
            ButtonStand.FlatStyle = FlatStyle.Popup;
            ButtonStand.Location = new Point(327, 755);
            ButtonStand.Name = "ButtonStand";
            ButtonStand.Size = new Size(115, 54);
            ButtonStand.TabIndex = 16;
            ButtonStand.UseVisualStyleBackColor = false;
            ButtonStand.Click += button2_Click;
            // 
            // ButtonDouble
            // 
            ButtonDouble.BackColor = Color.Transparent;
            ButtonDouble.BackgroundImage = (Image)resources.GetObject("ButtonDouble.BackgroundImage");
            ButtonDouble.BackgroundImageLayout = ImageLayout.Zoom;
            ButtonDouble.FlatStyle = FlatStyle.Popup;
            ButtonDouble.Location = new Point(640, 757);
            ButtonDouble.Name = "ButtonDouble";
            ButtonDouble.Size = new Size(115, 54);
            ButtonDouble.TabIndex = 17;
            ButtonDouble.UseVisualStyleBackColor = false;
            ButtonDouble.Click += ButtonDouble_Click;
            // 
            // ButtonSurrender
            // 
            ButtonSurrender.BackColor = Color.Transparent;
            ButtonSurrender.BackgroundImage = (Image)resources.GetObject("ButtonSurrender.BackgroundImage");
            ButtonSurrender.BackgroundImageLayout = ImageLayout.Zoom;
            ButtonSurrender.FlatStyle = FlatStyle.Popup;
            ButtonSurrender.Location = new Point(777, 753);
            ButtonSurrender.Name = "ButtonSurrender";
            ButtonSurrender.Size = new Size(126, 58);
            ButtonSurrender.TabIndex = 18;
            ButtonSurrender.UseVisualStyleBackColor = false;
            ButtonSurrender.Click += ButtonSurrender_Click;
            // 
            // carteControl1
            // 
            carteControl1.Carte = null;
            carteControl1.Location = new Point(20, 50);
            carteControl1.Name = "carteControl1";
            carteControl1.Size = new Size(79, 123);
            carteControl1.TabIndex = 23;
            // 
            // carteControl2
            // 
            carteControl2.Carte = null;
            carteControl2.Location = new Point(29, 50);
            carteControl2.Name = "carteControl2";
            carteControl2.Size = new Size(79, 123);
            carteControl2.TabIndex = 24;
            // 
            // carteControl3
            // 
            carteControl3.Carte = null;
            carteControl3.Location = new Point(39, 50);
            carteControl3.Name = "carteControl3";
            carteControl3.Size = new Size(79, 123);
            carteControl3.TabIndex = 25;
            // 
            // button_jeton_1
            // 
            button_jeton_1.BackColor = Color.Transparent;
            button_jeton_1.BackgroundImage = (Image)resources.GetObject("button_jeton_1.BackgroundImage");
            button_jeton_1.BackgroundImageLayout = ImageLayout.Stretch;
            button_jeton_1.FlatStyle = FlatStyle.Popup;
            button_jeton_1.ForeColor = SystemColors.InfoText;
            button_jeton_1.Image = (Image)resources.GetObject("button_jeton_1.Image");
            button_jeton_1.Location = new Point(39, 488);
            button_jeton_1.Name = "button_jeton_1";
            button_jeton_1.Size = new Size(79, 69);
            button_jeton_1.TabIndex = 23;
            button_jeton_1.UseVisualStyleBackColor = false;
            button_jeton_1.Click += button_jeton_1_Click;
            // 
            // button_jeton_5
            // 
            button_jeton_5.BackColor = Color.Transparent;
            button_jeton_5.BackgroundImage = (Image)resources.GetObject("button_jeton_5.BackgroundImage");
            button_jeton_5.BackgroundImageLayout = ImageLayout.Zoom;
            button_jeton_5.FlatStyle = FlatStyle.Popup;
            button_jeton_5.ForeColor = SystemColors.InactiveCaptionText;
            button_jeton_5.Location = new Point(39, 428);
            button_jeton_5.Name = "button_jeton_5";
            button_jeton_5.Size = new Size(79, 69);
            button_jeton_5.TabIndex = 24;
            button_jeton_5.UseVisualStyleBackColor = false;
            button_jeton_5.Click += button_jeton_5_Click;
            // 
            // button_jeton_10
            // 
            button_jeton_10.BackColor = Color.Transparent;
            button_jeton_10.BackgroundImage = (Image)resources.GetObject("button_jeton_10.BackgroundImage");
            button_jeton_10.BackgroundImageLayout = ImageLayout.Zoom;
            button_jeton_10.FlatStyle = FlatStyle.Popup;
            button_jeton_10.Location = new Point(39, 360);
            button_jeton_10.Name = "button_jeton_10";
            button_jeton_10.Size = new Size(79, 69);
            button_jeton_10.TabIndex = 25;
            button_jeton_10.UseVisualStyleBackColor = false;
            button_jeton_10.Click += button_jeton_10_Click;
            // 
            // button_jeton_25
            // 
            button_jeton_25.BackColor = Color.Transparent;
            button_jeton_25.BackgroundImage = (Image)resources.GetObject("button_jeton_25.BackgroundImage");
            button_jeton_25.BackgroundImageLayout = ImageLayout.Zoom;
            button_jeton_25.FlatStyle = FlatStyle.Popup;
            button_jeton_25.Location = new Point(39, 296);
            button_jeton_25.Name = "button_jeton_25";
            button_jeton_25.Size = new Size(79, 69);
            button_jeton_25.TabIndex = 26;
            button_jeton_25.UseVisualStyleBackColor = false;
            button_jeton_25.Click += button_jeton_25_Click;
            // 
            // soldes
            // 
            soldes.BackColor = Color.DarkGreen;
            soldes.BorderStyle = BorderStyle.None;
            soldes.ForeColor = SystemColors.Window;
            soldes.Location = new Point(955, 374);
            soldes.Name = "soldes";
            soldes.Size = new Size(97, 16);
            soldes.TabIndex = 27;
            soldes.Text = "300";
            soldes.TextChanged += soldes_TextChanged;
            // 
            // Mise
            // 
            Mise.BackColor = Color.DarkGreen;
            Mise.BorderStyle = BorderStyle.None;
            Mise.ForeColor = Color.White;
            Mise.Location = new Point(955, 340);
            Mise.Name = "Mise";
            Mise.Size = new Size(97, 16);
            Mise.TabIndex = 28;
            Mise.Text = "Mise";
            Mise.TextChanged += Mise_TextChanged;
            // 
            // Carte7
            // 
            Carte7.Carte = null;
            Carte7.Location = new Point(676, 548);
            Carte7.Name = "Carte7";
            Carte7.Size = new Size(79, 123);
            Carte7.TabIndex = 31;
            Carte7.Load += Carte7_Load;
            // 
            // Carte8
            // 
            Carte8.Carte = null;
            Carte8.Location = new Point(788, 548);
            Carte8.Name = "Carte8";
            Carte8.Size = new Size(79, 123);
            Carte8.TabIndex = 32;
            Carte8.Load += Carte8_Load;
            // 
            // Carte9
            // 
            Carte9.Carte = null;
            Carte9.Location = new Point(273, 609);
            Carte9.Name = "Carte9";
            Carte9.Size = new Size(79, 123);
            Carte9.TabIndex = 33;
            Carte9.Load += Carte9_Load;
            // 
            // Carte10
            // 
            Carte10.Carte = null;
            Carte10.Location = new Point(372, 609);
            Carte10.Name = "Carte10";
            Carte10.Size = new Size(79, 123);
            Carte10.TabIndex = 34;
            Carte10.Load += Carte10_Load;
            // 
            // textboxJoueur
            // 
            textboxJoueur.Location = new Point(203, 459);
            textboxJoueur.Name = "textboxJoueur";
            textboxJoueur.Size = new Size(117, 23);
            textboxJoueur.TabIndex = 35;
            textboxJoueur.Visible = false;
            textboxJoueur.TextChanged += textBox1_TextChanged;
            // 
            // button_miser
            // 
            button_miser.BackColor = Color.Transparent;
            button_miser.BackgroundImage = (Image)resources.GetObject("button_miser.BackgroundImage");
            button_miser.BackgroundImageLayout = ImageLayout.Zoom;
            button_miser.FlatStyle = FlatStyle.Popup;
            button_miser.Location = new Point(29, 613);
            button_miser.Name = "button_miser";
            button_miser.Size = new Size(98, 51);
            button_miser.TabIndex = 36;
            button_miser.UseVisualStyleBackColor = false;
            button_miser.Click += button1_Click_3;
            // 
            // CarteCroupier7
            // 
            CarteCroupier7.Carte = null;
            CarteCroupier7.Location = new Point(695, 66);
            CarteCroupier7.Name = "CarteCroupier7";
            CarteCroupier7.Size = new Size(79, 123);
            CarteCroupier7.TabIndex = 37;
            CarteCroupier7.Load += CarteCroupier7_Load;
            // 
            // CarteCroupier8
            // 
            CarteCroupier8.Carte = null;
            CarteCroupier8.Location = new Point(716, 12);
            CarteCroupier8.Name = "CarteCroupier8";
            CarteCroupier8.Size = new Size(79, 123);
            CarteCroupier8.TabIndex = 38;
            CarteCroupier8.Load += CarteCroupier8_Load;
            // 
            // CarteCroupier9
            // 
            CarteCroupier9.Carte = null;
            CarteCroupier9.Location = new Point(801, 66);
            CarteCroupier9.Name = "CarteCroupier9";
            CarteCroupier9.Size = new Size(79, 123);
            CarteCroupier9.TabIndex = 39;
            CarteCroupier9.Load += CarteCroupier9_Load;
            // 
            // CarteCroupier10
            // 
            CarteCroupier10.Carte = null;
            CarteCroupier10.Location = new Point(824, 12);
            CarteCroupier10.Name = "CarteCroupier10";
            CarteCroupier10.Size = new Size(79, 123);
            CarteCroupier10.TabIndex = 40;
            CarteCroupier10.Load += CarteCroupier10_Load;
            // 
            // textboxCroupier
            // 
            textboxCroupier.Location = new Point(858, 236);
            textboxCroupier.Name = "textboxCroupier";
            textboxCroupier.Size = new Size(117, 23);
            textboxCroupier.TabIndex = 41;
            textboxCroupier.Visible = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox2.Enabled = false;
            pictureBox2.InitialImage = (Image)resources.GetObject("pictureBox2.InitialImage");
            pictureBox2.Location = new Point(870, 296);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(211, 150);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 43;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // button_croix
            // 
            button_croix.BackColor = Color.Transparent;
            button_croix.BackgroundImage = (Image)resources.GetObject("button_croix.BackgroundImage");
            button_croix.BackgroundImageLayout = ImageLayout.Zoom;
            button_croix.FlatStyle = FlatStyle.Popup;
            button_croix.Location = new Point(55, 670);
            button_croix.Name = "button_croix";
            button_croix.Size = new Size(53, 50);
            button_croix.TabIndex = 44;
            button_croix.UseVisualStyleBackColor = false;
            button_croix.Click += button1_Click_4;
            // 
            // button_all_in
            // 
            button_all_in.BackColor = Color.Transparent;
            button_all_in.BackgroundImage = (Image)resources.GetObject("button_all_in.BackgroundImage");
            button_all_in.BackgroundImageLayout = ImageLayout.Zoom;
            button_all_in.FlatStyle = FlatStyle.Popup;
            button_all_in.Location = new Point(29, 563);
            button_all_in.Name = "button_all_in";
            button_all_in.Size = new Size(98, 44);
            button_all_in.TabIndex = 45;
            button_all_in.UseVisualStyleBackColor = false;
            button_all_in.Click += button_all_in_Click;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // SPLITcarte4
            // 
            SPLITcarte4.Carte = null;
            SPLITcarte4.Location = new Point(285, 488);
            SPLITcarte4.Name = "SPLITcarte4";
            SPLITcarte4.Size = new Size(79, 123);
            SPLITcarte4.TabIndex = 46;
            SPLITcarte4.Load += SPLITcarte4_Load;
            // 
            // SPLITcarte1
            // 
            SPLITcarte1.Carte = null;
            SPLITcarte1.Location = new Point(372, 399);
            SPLITcarte1.Name = "SPLITcarte1";
            SPLITcarte1.Size = new Size(79, 123);
            SPLITcarte1.TabIndex = 47;
            SPLITcarte1.Load += SPLITcarte1_Load;
            // 
            // SPLITcarte5
            // 
            SPLITcarte5.Carte = null;
            SPLITcarte5.Location = new Point(676, 399);
            SPLITcarte5.Name = "SPLITcarte5";
            SPLITcarte5.Size = new Size(79, 123);
            SPLITcarte5.TabIndex = 48;
            SPLITcarte5.Load += SPLITcarte5_Load;
            // 
            // SPLITcarte6
            // 
            SPLITcarte6.Carte = null;
            SPLITcarte6.Location = new Point(703, 434);
            SPLITcarte6.Name = "SPLITcarte6";
            SPLITcarte6.Size = new Size(79, 123);
            SPLITcarte6.TabIndex = 49;
            SPLITcarte6.Load += SPLITcarte6_Load;
            // 
            // SPLITcarte2
            // 
            SPLITcarte2.Carte = null;
            SPLITcarte2.Location = new Point(345, 434);
            SPLITcarte2.Name = "SPLITcarte2";
            SPLITcarte2.Size = new Size(79, 123);
            SPLITcarte2.TabIndex = 50;
            SPLITcarte2.Load += SPLITcarte2_Load;
            // 
            // SPLITcarte3
            // 
            SPLITcarte3.Carte = null;
            SPLITcarte3.Location = new Point(311, 459);
            SPLITcarte3.Name = "SPLITcarte3";
            SPLITcarte3.Size = new Size(79, 123);
            SPLITcarte3.TabIndex = 51;
            SPLITcarte3.Load += SPLITcarte3_Load;
            // 
            // textboxsplit
            // 
            textboxsplit.Location = new Point(816, 452);
            textboxsplit.Name = "textboxsplit";
            textboxsplit.Size = new Size(117, 23);
            textboxsplit.TabIndex = 52;
            textboxsplit.Visible = false;
            textboxsplit.TextChanged += textboxsplit_TextChanged;
            // 
            // SPLITcarte7
            // 
            SPLITcarte7.Carte = null;
            SPLITcarte7.Location = new Point(741, 459);
            SPLITcarte7.Name = "SPLITcarte7";
            SPLITcarte7.Size = new Size(79, 123);
            SPLITcarte7.TabIndex = 53;
            SPLITcarte7.Load += SPLITcarte7_Load;
            // 
            // SPLITcarte8
            // 
            SPLITcarte8.Carte = null;
            SPLITcarte8.Location = new Point(777, 488);
            SPLITcarte8.Name = "SPLITcarte8";
            SPLITcarte8.Size = new Size(79, 123);
            SPLITcarte8.TabIndex = 55;
            SPLITcarte8.Load += SPLITcarte8_Load;
            // 
            // TableDeBlackJack
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Green;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1080, 876);
            Controls.Add(SPLITcarte8);
            Controls.Add(SPLITcarte4);
            Controls.Add(SPLITcarte7);
            Controls.Add(textboxsplit);
            Controls.Add(SPLITcarte3);
            Controls.Add(SPLITcarte2);
            Controls.Add(SPLITcarte6);
            Controls.Add(SPLITcarte5);
            Controls.Add(SPLITcarte1);
            Controls.Add(button_all_in);
            Controls.Add(button_croix);
            Controls.Add(textboxCroupier);
            Controls.Add(CarteCroupier10);
            Controls.Add(CarteCroupier9);
            Controls.Add(CarteCroupier8);
            Controls.Add(CarteCroupier7);
            Controls.Add(button_miser);
            Controls.Add(textboxJoueur);
            Controls.Add(Carte10);
            Controls.Add(Carte9);
            Controls.Add(Carte8);
            Controls.Add(Carte7);
            Controls.Add(Mise);
            Controls.Add(soldes);
            Controls.Add(carteControl3);
            Controls.Add(carteControl2);
            Controls.Add(carteControl1);
            Controls.Add(ButtonSurrender);
            Controls.Add(ButtonDouble);
            Controls.Add(ButtonStand);
            Controls.Add(ButtonSplit);
            Controls.Add(Carte6);
            Controls.Add(Carte5);
            Controls.Add(Carte4);
            Controls.Add(Carte3);
            Controls.Add(CarteCroupier6);
            Controls.Add(CarteCroupier5);
            Controls.Add(CarteCroupier4);
            Controls.Add(CarteCroupier3);
            Controls.Add(CarteCroupier2);
            Controls.Add(CarteCroupier1);
            Controls.Add(Carte2);
            Controls.Add(Carte1);
            Controls.Add(ButtonHit);
            Controls.Add(Exit);
            Controls.Add(button_jeton_25);
            Controls.Add(button_jeton_10);
            Controls.Add(button_jeton_5);
            Controls.Add(button_jeton_1);
            Controls.Add(pictureBox2);
            ForeColor = SystemColors.WindowText;
            Name = "TableDeBlackJack";
            Text = "Table de Blackjack";
            Load += TableDeBlackJack_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Exit;
        private Button ButtonHit;
        private BlackJackControl.CarteControl Carte1;
        private BlackJackControl.CarteControl Carte2;
        private BlackJackControl.CarteControl CarteCroupier1;
        private BlackJackControl.CarteControl CarteCroupier2;
        private BlackJackControl.CarteControl CarteCroupier3;
        private BlackJackControl.CarteControl CarteCroupier4;
        private BlackJackControl.CarteControl CarteCroupier5;
        private BlackJackControl.CarteControl CarteCroupier6;
        private BlackJackControl.CarteControl Carte3;
        private BlackJackControl.CarteControl Carte4;
        private BlackJackControl.CarteControl Carte5;
        private BlackJackControl.CarteControl Carte6;
        private Button ButtonSplit;
        private Button ButtonStand;
        private Button ButtonDouble;
        private Button ButtonSurrender;
        private Button button_jeton_1;
        private Button button_jeton_5;
        private Button button_jeton_10;
        private Button button_jeton_25;
        private TextBox soldes;
        private TextBox Mise;
        private BlackJackControl.CarteControl carteControl1;
        private BlackJackControl.CarteControl carteControl2;
        private BlackJackControl.CarteControl carteControl3;
        private BlackJackControl.CarteControl Carte7;
        private BlackJackControl.CarteControl Carte8;
        private BlackJackControl.CarteControl Carte9;
        private BlackJackControl.CarteControl Carte10;
        private TextBox textboxJoueur;
        int monArgent = 300;
        int maMise = 0;
        private Button button_miser;
        private BlackJackControl.CarteControl CarteCroupier7;
        private BlackJackControl.CarteControl CarteCroupier8;
        private BlackJackControl.CarteControl CarteCroupier9;
        private BlackJackControl.CarteControl CarteCroupier10;
        private TextBox textboxCroupier;
        private PictureBox pictureBox2;
        private Button button_croix;
        private Button button_all_in;
        private System.Windows.Forms.Timer timer1;
        private BlackJackControl.CarteControl SPLITcarte4;
        private BlackJackControl.CarteControl SPLITcarte1;
        private BlackJackControl.CarteControl SPLITcarte5;
        private BlackJackControl.CarteControl SPLITcarte6;
        private BlackJackControl.CarteControl SPLITcarte2;
        private BlackJackControl.CarteControl SPLITcarte3;

        private TextBox textBox1;
   
        private TextBox textBoxsplit;
        private BlackJackControl.CarteControl SPLITcarte7;
        private BlackJackControl.CarteControl SPLITcarte8;
        private TextBox textboxsplit;
    }
   
  }