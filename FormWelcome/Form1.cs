namespace FormWelcome
{
    public partial class frmWelcome : Form
    {
        public frmWelcome()
        {
            InitializeComponent();
        }

        private void frmWelcome_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(string.Format("Bienvenue {0} {1} \n votre mail est : {2}",txtPrenom.Text,txtNom.Text,txtEmail.Text));
            txtEmail.Text=String.Empty;
            txtNom.Text=String.Empty;
            txtPrenom.Text=String.Empty;
            txtNom.Focus();
        }
    }
}
