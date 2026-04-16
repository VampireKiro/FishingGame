using System.Drawing.Text;

namespace PresentationLayer
{
    public partial class Form1 : Form
    {
        int i = 0;
        int money = 0;
        public Form1()
        {
            InitializeComponent();



        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (prgFishBar.Value == 100)
            {
                lblCaughtFish.Text = "You Caught A Salmon!";
                picCaughtFish.Image = PresentationLayer.Fish.Salmon;

                i++;
                lblFishCaught.Text = "Fish Caught: " + i.ToString();
                prgFishBar.Value = 0;
            } else
            {
                prgFishBar.PerformStep();
            }
        }

        private void btnSellFish_Click(object sender, EventArgs e)
        { 
            money = money + (i * 3);
            i = 0;
            lblFishCaught.Text = "Fish Caught: " + i.ToString();
            lblMoney.Text = "Total Money: " + money;
        }
    }
}
