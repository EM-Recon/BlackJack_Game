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
        pictureBoxCard.Location = new Point(3, 3);
        pictureBoxCard.Name = "pictureBoxCard";
        pictureBoxCard.Size = new Size(202, 201);
        pictureBoxCard.TabIndex = 0;
        pictureBoxCard.TabStop = false;
        // 
        // CarteControl
        // 
        Controls.Add(pictureBoxCard);
        Name = "CarteControl";
        Size = new Size(205, 204);
        ((ISupportInitialize)pictureBoxCard).EndInit();
        ResumeLayout(false);

    }
}