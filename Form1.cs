namespace MyBusinessCard
{
    public partial class Form1 : Form
    {
        List<Image> images = new List<Image>
        {
            Properties.Resources.cat1,
            Properties.Resources.cat2
        };
        int i = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rd = new Random();
            this.BackColor = Color.FromArgb(rd.Next(256), rd.Next(256), rd.Next(256));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo("https://github.com/kdy06187") 
                { UseShellExecute = true }
            );
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = images[i%images.Count];
            i++;
            if( i == images.Count )
            {
                i = 0;
            }

        }

   
        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
        }
        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            pictureBox1.BorderStyle = BorderStyle.None;
        }
    }
}
