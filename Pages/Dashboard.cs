using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuiteAtticFilms.Pages
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Admin admin = new Admin();
            this.Close();
            admin.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Order order = new Order();
            this.Close();
            order.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff();
            this.Close();
            staff.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Client client = new Client();
            this.Close();
            client.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Property property = new Property();
            this.Close();
            property.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Production production = new Production();
            this.Close();
            production.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Location location = new Location();
            this.Close();
            location.Show();
        }
    }
}
