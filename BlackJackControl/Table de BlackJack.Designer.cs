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
            ButtonCarte = new Button();
            Carte1 = new BlackJackControl.CarteControl();
            Carte2 = new BlackJackControl.CarteControl();
            carteControl1 = new BlackJackControl.CarteControl();
            carteControl2 = new BlackJackControl.CarteControl();
            carteControl3 = new BlackJackControl.CarteControl();
            carteControl4 = new BlackJackControl.CarteControl();
            carteControl5 = new BlackJackControl.CarteControl();
            carteControl6 = new BlackJackControl.CarteControl();
            carteControl7 = new BlackJackControl.CarteControl();
            carteControl8 = new BlackJackControl.CarteControl();
            carteControl9 = new BlackJackControl.CarteControl();
            carteControl10 = new BlackJackControl.CarteControl();
            SuspendLayout();
            // 
            // Exit
            // 
            Exit.Location = new Point(12, 415);
            Exit.Name = "Exit";
            Exit.Size = new Size(75, 23);
            Exit.TabIndex = 0;
            Exit.Text = "Exit";
            Exit.UseVisualStyleBackColor = true;
            Exit.Click += button1_Click;
            // 
            // ButtonCarte
            // 
            ButtonCarte.Location = new Point(254, 373);
            ButtonCarte.Name = "ButtonCarte";
            ButtonCarte.Size = new Size(168, 23);
            ButtonCarte.TabIndex = 2;
            ButtonCarte.Text = "Tirer une carte";
            ButtonCarte.UseVisualStyleBackColor = true;
            ButtonCarte.Click += button1_Click_1;
            // 
            // Carte1
            // 
            Carte1.Carte = null;
            Carte1.Location = new Point(136, 229);
            Carte1.Name = "Carte1";
            Carte1.Size = new Size(79, 123);
            Carte1.TabIndex = 3;
            Carte1.Load += carteControl1_Load_2;
            // 
            // Carte2
            // 
            Carte2.Carte = null;
            Carte2.Location = new Point(221, 229);
            Carte2.Name = "Carte2";
            Carte2.Size = new Size(79, 123);
            Carte2.TabIndex = 4;
            // 
            // carteControl1
            // 
            carteControl1.Carte = null;
            carteControl1.Location = new Point(136, 26);
            carteControl1.Name = "carteControl1";
            carteControl1.Size = new Size(79, 123);
            carteControl1.TabIndex = 5;
            // 
            // carteControl2
            // 
            carteControl2.Carte = null;
            carteControl2.Location = new Point(221, 26);
            carteControl2.Name = "carteControl2";
            carteControl2.Size = new Size(79, 123);
            carteControl2.TabIndex = 6;
            // 
            // carteControl3
            // 
            carteControl3.Carte = null;
            carteControl3.Location = new Point(382, 26);
            carteControl3.Name = "carteControl3";
            carteControl3.Size = new Size(79, 123);
            carteControl3.TabIndex = 7;
            // 
            // carteControl4
            // 
            carteControl4.Carte = null;
            carteControl4.Location = new Point(467, 26);
            carteControl4.Name = "carteControl4";
            carteControl4.Size = new Size(79, 123);
            carteControl4.TabIndex = 8;
            // 
            // carteControl5
            // 
            carteControl5.Carte = null;
            carteControl5.Location = new Point(552, 26);
            carteControl5.Name = "carteControl5";
            carteControl5.Size = new Size(79, 123);
            carteControl5.TabIndex = 9;
            // 
            // carteControl6
            // 
            carteControl6.Carte = null;
            carteControl6.Location = new Point(637, 26);
            carteControl6.Name = "carteControl6";
            carteControl6.Size = new Size(79, 123);
            carteControl6.TabIndex = 10;
            // 
            // carteControl7
            // 
            carteControl7.Carte = null;
            carteControl7.Location = new Point(382, 229);
            carteControl7.Name = "carteControl7";
            carteControl7.Size = new Size(79, 123);
            carteControl7.TabIndex = 11;
            // 
            // carteControl8
            // 
            carteControl8.Carte = null;
            carteControl8.Location = new Point(467, 229);
            carteControl8.Name = "carteControl8";
            carteControl8.Size = new Size(79, 123);
            carteControl8.TabIndex = 12;
            // 
            // carteControl9
            // 
            carteControl9.Carte = null;
            carteControl9.Location = new Point(552, 229);
            carteControl9.Name = "carteControl9";
            carteControl9.Size = new Size(79, 123);
            carteControl9.TabIndex = 13;
            // 
            // carteControl10
            // 
            carteControl10.Carte = null;
            carteControl10.Location = new Point(637, 229);
            carteControl10.Name = "carteControl10";
            carteControl10.Size = new Size(79, 123);
            carteControl10.TabIndex = 14;
            // 
            // TableDeBlackJack
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(carteControl10);
            Controls.Add(carteControl9);
            Controls.Add(carteControl8);
            Controls.Add(carteControl7);
            Controls.Add(carteControl6);
            Controls.Add(carteControl5);
            Controls.Add(carteControl4);
            Controls.Add(carteControl3);
            Controls.Add(carteControl2);
            Controls.Add(carteControl1);
            Controls.Add(Carte2);
            Controls.Add(Carte1);
            Controls.Add(ButtonCarte);
            Controls.Add(Exit);
            Name = "TableDeBlackJack";
            Text = "Table de Blackjack";
            ResumeLayout(false);
        }

        #endregion

        private Button Exit;
        private Button ButtonCarte;
        private BlackJackControl.CarteControl Carte1;
        private BlackJackControl.CarteControl Carte2;
        private BlackJackControl.CarteControl carteControl1;
        private BlackJackControl.CarteControl carteControl2;
        private BlackJackControl.CarteControl carteControl3;
        private BlackJackControl.CarteControl carteControl4;
        private BlackJackControl.CarteControl carteControl5;
        private BlackJackControl.CarteControl carteControl6;
        private BlackJackControl.CarteControl carteControl7;
        private BlackJackControl.CarteControl carteControl8;
        private BlackJackControl.CarteControl carteControl9;
        private BlackJackControl.CarteControl carteControl10;
    }
}