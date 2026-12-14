namespace ulduz
{
    public partial class Form1 : Form
    {
        int xal = 0;
        int vaxt = 30;
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
            button2.Visible = false;
            timer1.Interval = 1000;
            timer2.Interval = 800;
            label1.Text = "Xal: 0";
            label2.Text = "Vaxt: 30";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        void YerDeyis()
        {
            int x = rnd.Next(10, Math.Max(20, this.ClientSize.Width - button2.Width - 10));
            int y = rnd.Next(70, Math.Max(80, this.ClientSize.Height - button2.Height - 10));
            button2.Location = new Point(x, y);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            xal = 0;
            vaxt = 30;
            label1.Text = "Xal: " + xal;
            label2.Text = "Vaxt: " + vaxt;

            button1.Enabled = false;
            button2.Visible = true;
            YerDeyis();

            timer1.Start();
            timer2.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (button2.Visible == false)
            {
                return;
            }

            xal++;
            label1.Text = "Xal: " + xal;
            YerDeyis();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            vaxt--;
            label2.Text = "Vaxt: " + vaxt;

            if (vaxt <= 0)
            {
                timer1.Stop();
                timer2.Stop();
                button2.Visible = false;
                button1.Enabled = true;

                MessageBox.Show("Oyun bitdi! Xalınız: " + xal);
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            YerDeyis();
        }
    }
}