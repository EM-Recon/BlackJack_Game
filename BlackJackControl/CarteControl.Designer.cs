using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace BlackJackControl;

public partial class CarteControl : UserControl
{
    private PictureBox pictureBoxCard;

    private void InitializeComponent()
    {
        pictureBoxCard = new PictureBox();
        ((ISupportInitialize)pictureBoxCard).BeginInit();
        SuspendLayout();
        // 
        // pictureBoxCard
        // 
        pictureBoxCard.Location = new Point(0, 0);
        pictureBoxCard.Name = "pictureBoxCard";
        pictureBoxCard.Size = new Size(187, 245);
        pictureBoxCard.TabIndex = 0;
        pictureBoxCard.TabStop = false;
        // 
        // CarteControl
        // 
        Controls.Add(pictureBoxCard);
        Name = "CarteControl";
        Size = new Size(212, 274);
        ((ISupportInitialize)pictureBoxCard).EndInit();
        ResumeLayout(false);

    }
}