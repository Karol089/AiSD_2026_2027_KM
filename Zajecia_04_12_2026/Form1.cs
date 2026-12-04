namespace Zajecia_04_12_2026
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btTestApp_Click(object sender, EventArgs e)
        {
            Knot knot1 = new Knot(5);

            rtbDisplay.Text = knot1.ToString();
        }

        private void rtbDisplay_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
