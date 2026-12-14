
namespace ulduztoplama
{
    public partial class Form1 : Form
    {
        int bal = 0;
        int saniye = 30;
        Random secim = new Random();

        public Form1()
        {
            InitializeComponent();

            button2.Hide();

            timer1.Interval = 1000;
            timer2.Interval = 800;

            label1.Text = "Bal: " + bal;
            label2.Text = "Qalan vaxt: " + saniye;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        void UlduzYerlestir()
        {
            int sol = secim.Next(10, Math.Max(20, ClientSize.Width - button2.Width - 10));
            int ust = secim.Next(70, Math.Max(80, ClientSize.Height - button2.Height - 10));

            button2.Location = new Point(sol, ust);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bal = 0;
            saniye = 30;

            label1.Text = "Bal: " + bal;
            label2.Text = "Qalan vaxt: " + saniye;

            button1.Enabled = false;
            button2.Show();

            UlduzYerlestir();

            timer1.Start();
            timer2.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!button2.Visible)
                return;

            bal = bal + 1;

            label1.Text = "Bal: " + bal;

            UlduzYerlestir();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            saniye = saniye - 1;

            label2.Text = "Qalan vaxt: " + saniye;

            if (saniye == 0)
            {
                timer1.Stop();
                timer2.Stop();

                button2.Hide();
                button1.Enabled = true;

                MessageBox.Show("Oyun başa çatdı! Topladığınız bal: " + bal);
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            UlduzYerlestir();
        }
    }
}
