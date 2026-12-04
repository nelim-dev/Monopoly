namespace Monopoly
{
    public partial class Start : Form
    {
        private GameMap newForm;
        public Start()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(newForm != null)
            {
                newForm.Close();
                newForm.Dispose();
            }
            newForm = new GameMap(this);
            newForm.Show();
        }

        public int getCheckedRadiobuttonNumber()
        {
            if (radioButton2.Checked)
            {
                return 2;
            }
            else
            {
                if (radioButton3.Checked)
                {
                    return 3;
                }
                else
                {
                    return 4;
                }
            }
        }
    }
}