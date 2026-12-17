namespace Lecture15
{
    public partial class Form1 : Form
    {
        string selectedGame = "";
        int cardPlayer = 0;
        int cardComputer = 0;
        int balance = 100;
        int bet = 10;

        Random random = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            selectedGame = "higher";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            selectedGame = "lower";
        }

        private void same_CheckedChanged(object sender, EventArgs e)
        {
            selectedGame = "same";
        }

        private void rollButton_Click(object sender, EventArgs e)
        {
            balance -= bet;

            long rollCount = random.NextInt64(5, 15);

            for (int i = 0; i < rollCount; i++)
            {
                // do the roll
            }

            if (cardPlayer == cardComputer && selectedGame == "same")
            {
                balance += bet * 10;
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            ((NumericUpDown)sender).Maximum = balance;
            bet = (int) ((NumericUpDown)sender).Value;

            if (bet > balance)
            {
                ((NumericUpDown)sender).Value = balance;
            }
        }
    }
}
