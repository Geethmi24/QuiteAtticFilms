using QuiteAtticFilms.Pages;

namespace QuiteAtticFilms
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtun.Text == "Admin" && txtpass.Text == "1")
            {
                Dashboard dashboard = new Dashboard();
                this.Hide();
                dashboard.Show();
            }
            else
            {
                MessageBox.Show("incorrect username or password", "Massege Box!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void txtun_TextChanged(object sender, EventArgs e)
        {

        }
    }
}