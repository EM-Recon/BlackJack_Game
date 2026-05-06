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
            Jeton_1 = new PictureBox();
            Jeton_5 = new PictureBox();
            Jeton_10 = new PictureBox();
            Jeton_25 = new PictureBox();
            carteControl1 = new BlackJackControl.CarteControl();
            carteControl2 = new BlackJackControl.CarteControl();
            carteControl3 = new BlackJackControl.CarteControl();
            button_jeton_1 = new Button();
            button_jeton_5 = new Button();
            button_jeton_10 = new Button();
            button_jeton_25 = new Button();
            soldes = new TextBox();
            Mise = new TextBox();
            Mise1 = new TextBox();
            Soldes1 = new TextBox();
            Carte7 = new BlackJackControl.CarteControl();
            Carte8 = new BlackJackControl.CarteControl();
            Carte9 = new BlackJackControl.CarteControl();
            Carte10 = new BlackJackControl.CarteControl();
            textBox1 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)Jeton_1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Jeton_5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Jeton_10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Jeton_25).BeginInit();
            SuspendLayout();
            // 
            // Exit
            // 
            Exit.Location = new Point(792, 708);
            Exit.Name = "Exit";
            Exit.Size = new Size(75, 23);
            Exit.TabIndex = 0;
            Exit.Text = "Exit";
            Exit.UseVisualStyleBackColor = true;
            Exit.Click += button1_Click;
            // 
            // ButtonHit
            // 
            ButtonHit.Location = new Point(129, 708);
            ButtonHit.Name = "ButtonHit";
            ButtonHit.Size = new Size(79, 23);
            ButtonHit.TabIndex = 2;
            ButtonHit.Text = "Hit";
            ButtonHit.UseVisualStyleBackColor = true;
            ButtonHit.Click += button1_Click_1;
            // 
            // Carte1
            // 
            Carte1.Carte = null;
            Carte1.Location = new Point(133, 501);
            Carte1.Name = "Carte1";
            Carte1.Size = new Size(79, 123);
            Carte1.TabIndex = 3;
            Carte1.Load += carteControl1_Load_2;
            // 
            // Carte2
            // 
            Carte2.Carte = null;
            Carte2.Location = new Point(173, 447);
            Carte2.Name = "Carte2";
            Carte2.Size = new Size(79, 123);
            Carte2.TabIndex = 4;
            Carte2.Load += Carte2_Load;
            // 
            // CarteCroupier1
            // 
            CarteCroupier1.Carte = null;
            CarteCroupier1.Location = new Point(133, 179);
            CarteCroupier1.Name = "CarteCroupier1";
            CarteCroupier1.Size = new Size(79, 123);
            CarteCroupier1.TabIndex = 5;
            // 
            // CarteCroupier2
            // 
            CarteCroupier2.Carte = null;
            CarteCroupier2.Location = new Point(173, 117);
            CarteCroupier2.Name = "CarteCroupier2";
            CarteCroupier2.Size = new Size(79, 123);
            CarteCroupier2.TabIndex = 6;
            // 
            // CarteCroupier3
            // 
            CarteCroupier3.Carte = null;
            CarteCroupier3.Location = new Point(258, 117);
            CarteCroupier3.Name = "CarteCroupier3";
            CarteCroupier3.Size = new Size(79, 123);
            CarteCroupier3.TabIndex = 7;
            // 
            // CarteCroupier4
            // 
            CarteCroupier4.Carte = null;
            CarteCroupier4.Location = new Point(343, 117);
            CarteCroupier4.Name = "CarteCroupier4";
            CarteCroupier4.Size = new Size(79, 123);
            CarteCroupier4.TabIndex = 8;
            // 
            // CarteCroupier5
            // 
            CarteCroupier5.Carte = null;
            CarteCroupier5.Location = new Point(428, 117);
            CarteCroupier5.Name = "CarteCroupier5";
            CarteCroupier5.Size = new Size(79, 123);
            CarteCroupier5.TabIndex = 9;
            // 
            // CarteCroupier6
            // 
            CarteCroupier6.Carte = null;
            CarteCroupier6.Location = new Point(513, 117);
            CarteCroupier6.Name = "CarteCroupier6";
            CarteCroupier6.Size = new Size(79, 123);
            CarteCroupier6.TabIndex = 10;
            // 
            // Carte3
            // 
            Carte3.Carte = null;
            Carte3.Location = new Point(258, 447);
            Carte3.Name = "Carte3";
            Carte3.Size = new Size(79, 123);
            Carte3.TabIndex = 11;
            Carte3.Load += Carte3_Load;
            // 
            // Carte4
            // 
            Carte4.Carte = null;
            Carte4.Location = new Point(343, 447);
            Carte4.Name = "Carte4";
            Carte4.Size = new Size(79, 123);
            Carte4.TabIndex = 12;
            Carte4.Load += Carte4_Load;
            // 
            // Carte5
            // 
            Carte5.Carte = null;
            Carte5.Location = new Point(428, 447);
            Carte5.Name = "Carte5";
            Carte5.Size = new Size(79, 123);
            Carte5.TabIndex = 13;
            Carte5.Load += Carte5_Load;
            // 
            // Carte6
            // 
            Carte6.Carte = null;
            Carte6.Location = new Point(513, 447);
            Carte6.Name = "Carte6";
            Carte6.Size = new Size(79, 123);
            Carte6.TabIndex = 14;
            Carte6.Load += Carte6_Load;
            // 
            // ButtonSplit
            // 
            ButtonSplit.Location = new Point(375, 708);
            ButtonSplit.Name = "ButtonSplit";
            ButtonSplit.Size = new Size(79, 23);
            ButtonSplit.TabIndex = 15;
            ButtonSplit.Text = "Split";
            ButtonSplit.UseVisualStyleBackColor = true;
            ButtonSplit.Click += button1_Click_2;
            // 
            // ButtonStand
            // 
            ButtonStand.BackColor = Color.Transparent;
            ButtonStand.Enabled = false;
            ButtonStand.FlatStyle = FlatStyle.Flat;
            ButtonStand.Location = new Point(214, 708);
            ButtonStand.Name = "ButtonStand";
            ButtonStand.Size = new Size(79, 23);
            ButtonStand.TabIndex = 16;
            ButtonStand.Text = "Stand";
            ButtonStand.UseVisualStyleBackColor = false;
            ButtonStand.Click += button2_Click;
            // 
            // ButtonDouble
            // 
            ButtonDouble.Location = new Point(461, 708);
            ButtonDouble.Name = "ButtonDouble";
            ButtonDouble.Size = new Size(78, 23);
            ButtonDouble.TabIndex = 17;
            ButtonDouble.Text = "Double";
            ButtonDouble.UseVisualStyleBackColor = true;
            // 
            // ButtonSurrender
            // 
            ButtonSurrender.Location = new Point(549, 708);
            ButtonSurrender.Name = "ButtonSurrender";
            ButtonSurrender.Size = new Size(75, 23);
            ButtonSurrender.TabIndex = 18;
            ButtonSurrender.Text = "Surrender";
            ButtonSurrender.UseVisualStyleBackColor = true;
            ButtonSurrender.Click += ButtonSurrender_Click;
            // 
            // Jeton_1
            // 
            Jeton_1.BackColor = Color.Green;
            Jeton_1.Image = BlackJackControl.Resources.jeton_1_euro;
            Jeton_1.Location = new Point(65, 419);
            Jeton_1.Name = "Jeton_1";
            Jeton_1.Size = new Size(47, 48);
            Jeton_1.SizeMode = PictureBoxSizeMode.Zoom;
            Jeton_1.TabIndex = 19;
            Jeton_1.TabStop = false;
            Jeton_1.Click += pictureBox1_Click;
            // 
            // Jeton_5
            // 
            Jeton_5.BackColor = Color.Green;
            Jeton_5.Image = BlackJackControl.Resources.jeton_5_euros;
            Jeton_5.Location = new Point(65, 368);
            Jeton_5.Name = "Jeton_5";
            Jeton_5.Size = new Size(47, 45);
            Jeton_5.SizeMode = PictureBoxSizeMode.Zoom;
            Jeton_5.TabIndex = 20;
            Jeton_5.TabStop = false;
            // 
            // Jeton_10
            // 
            Jeton_10.Image = BlackJackControl.Resources.jeton_10_euros;
            Jeton_10.Location = new Point(65, 316);
            Jeton_10.Name = "Jeton_10";
            Jeton_10.Size = new Size(47, 46);
            Jeton_10.SizeMode = PictureBoxSizeMode.Zoom;
            Jeton_10.TabIndex = 21;
            Jeton_10.TabStop = false;
            // 
            // Jeton_25
            // 
            Jeton_25.Image = BlackJackControl.Resources.jeton_25_euros;
            Jeton_25.Location = new Point(65, 262);
            Jeton_25.Name = "Jeton_25";
            Jeton_25.Size = new Size(47, 48);
            Jeton_25.SizeMode = PictureBoxSizeMode.Zoom;
            Jeton_25.TabIndex = 22;
            Jeton_25.TabStop = false;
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
            button_jeton_1.Location = new Point(12, 419);
            button_jeton_1.Name = "button_jeton_1";
            button_jeton_1.Size = new Size(47, 48);
            button_jeton_1.TabIndex = 23;
            button_jeton_1.Text = "button1";
            button_jeton_1.UseVisualStyleBackColor = true;
            button_jeton_1.Click += button_jeton_1_Click;
            // 
            // button_jeton_5
            // 
            button_jeton_5.Location = new Point(12, 368);
            button_jeton_5.Name = "button_jeton_5";
            button_jeton_5.Size = new Size(47, 45);
            button_jeton_5.TabIndex = 24;
            button_jeton_5.Text = "button1";
            button_jeton_5.UseVisualStyleBackColor = true;
            button_jeton_5.Click += button_jeton_5_Click;
            // 
            // button_jeton_10
            // 
            button_jeton_10.Location = new Point(13, 316);
            button_jeton_10.Name = "button_jeton_10";
            button_jeton_10.Size = new Size(47, 46);
            button_jeton_10.TabIndex = 25;
            button_jeton_10.Text = "button1";
            button_jeton_10.UseVisualStyleBackColor = true;
            button_jeton_10.Click += button_jeton_10_Click;
            // 
            // button_jeton_25
            // 
            button_jeton_25.Location = new Point(14, 262);
            button_jeton_25.Name = "button_jeton_25";
            button_jeton_25.Size = new Size(46, 48);
            button_jeton_25.TabIndex = 26;
            button_jeton_25.Text = "button1";
            button_jeton_25.UseVisualStyleBackColor = true;
            button_jeton_25.Click += button_jeton_25_Click;
            // 
            // soldes
            // 
            soldes.Location = new Point(826, 358);
            soldes.Name = "soldes";
            soldes.Size = new Size(56, 23);
            soldes.TabIndex = 27;
            soldes.Text = "Soldes";
            // 
            // Mise
            // 
            Mise.Location = new Point(826, 329);
            Mise.Name = "Mise";
            Mise.Size = new Size(56, 23);
            Mise.TabIndex = 28;
            Mise.Text = "Mise";
            Mise.TextChanged += Mise_TextChanged;
            // 
            // Mise1
            // 
            Mise1.Location = new Point(768, 329);
            Mise1.Name = "Mise1";
            Mise1.Size = new Size(52, 23);
            Mise1.TabIndex = 29;
            Mise1.Text = "Mise :";
            // 
            // Soldes1
            // 
            Soldes1.Location = new Point(768, 358);
            Soldes1.Name = "Soldes1";
            Soldes1.Size = new Size(52, 23);
            Soldes1.TabIndex = 30;
            Soldes1.Text = "Soldes :";
            // 
            // Carte7
            // 
            Carte7.Carte = null;
            Carte7.Location = new Point(296, 518);
            Carte7.Name = "Carte7";
            Carte7.Size = new Size(79, 123);
            Carte7.TabIndex = 31;
            // 
            // Carte8
            // 
            Carte8.Carte = null;
            Carte8.Location = new Point(381, 518);
            Carte8.Name = "Carte8";
            Carte8.Size = new Size(79, 123);
            Carte8.TabIndex = 32;
            // 
            // Carte9
            // 
            Carte9.Carte = null;
            Carte9.Location = new Point(466, 518);
            Carte9.Name = "Carte9";
            Carte9.Size = new Size(79, 123);
            Carte9.TabIndex = 33;
            // 
            // Carte10
            // 
            Carte10.Carte = null;
            Carte10.Location = new Point(551, 518);
            Carte10.Name = "Carte10";
            Carte10.Size = new Size(79, 123);
            Carte10.TabIndex = 34;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(258, 380);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(117, 23);
            textBox1.TabIndex = 35;
            // 
            // TableDeBlackJack
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Green;
            ClientSize = new Size(894, 761);
            Controls.Add(textBox1);
            Controls.Add(Carte10);
            Controls.Add(Carte9);
            Controls.Add(Carte8);
            Controls.Add(Carte7);
            Controls.Add(Soldes1);
            Controls.Add(Mise1);
            Controls.Add(Mise);
            Controls.Add(soldes);
            Controls.Add(button_jeton_25);
            Controls.Add(button_jeton_10);
            Controls.Add(button_jeton_5);
            Controls.Add(carteControl3);
            Controls.Add(carteControl2);
            Controls.Add(carteControl1);
            Controls.Add(Jeton_5);
            Controls.Add(Jeton_1);
            Controls.Add(Jeton_25);
            Controls.Add(Jeton_10);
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
            Controls.Add(button_jeton_1);
            Name = "TableDeBlackJack";
            Text = "Table de Blackjack";
            ((System.ComponentModel.ISupportInitialize)Jeton_1).EndInit();
            ((System.ComponentModel.ISupportInitialize)Jeton_5).EndInit();
            ((System.ComponentModel.ISupportInitialize)Jeton_10).EndInit();
            ((System.ComponentModel.ISupportInitialize)Jeton_25).EndInit();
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
        private PictureBox Jeton_1;
        private PictureBox Jeton_5;
        private PictureBox Jeton_10;
        private PictureBox Jeton_25;
        private Button button_jeton_1;
        private Button button_jeton_5;
        private Button button_jeton_10;
        private Button button_jeton_25;
        private TextBox soldes;
        private TextBox Mise;
        private BlackJackControl.CarteControl carteControl1;
        private BlackJackControl.CarteControl carteControl2;
        private BlackJackControl.CarteControl carteControl3;
        private TextBox Mise1;
        private TextBox Soldes1;
        private BlackJackControl.CarteControl Carte7;
        private BlackJackControl.CarteControl Carte8;
        private BlackJackControl.CarteControl Carte9;
        private BlackJackControl.CarteControl Carte10;
        private TextBox textBox1;
    }
}