namespace BlackJack
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public TableDeBlackJack TableDeBlackJack { get; private set; }

        private void button1_Click(object sender, EventArgs e)
        {
            TableDeBlackJack = new TableDeBlackJack();
            TableDeBlackJack.Show();
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
