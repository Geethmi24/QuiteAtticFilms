using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;

namespace QuiteAtticFilms.Pages
{
    public partial class Production : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-N6TJ38C\SQLEXPRESS;Initial Catalog=""Geethmi QAF"";Integrated Security=True;Encrypt=False");
        SqlCommand cm = new SqlCommand();
        SqlDataAdapter adpt;
        DataTable Dt;

        public Production()
        {
            InitializeComponent();
            showdata();
        }

        private void btninsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure you want to save this Data ?", "Saving Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) ;
                {
                    cm = new SqlCommand("INSERT INTO tbProduction(Production_Name, Production_ID, Production_Type, Production_Number_of_Days) VALUES(@Production_Name, @Production_ID, @Production_Type, @Production_Number_of_Days)", con);
                    cm.Parameters.AddWithValue("@Production_Name", txtprodn.Text);
                    cm.Parameters.AddWithValue("@Production_ID", txtprodid.Text);
                    cm.Parameters.AddWithValue("@Production_Type", txtprodtype.Text);
                    cm.Parameters.AddWithValue("@Number_of_Days", txtprodnod.Text);
                    con.Open();
                    cm.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Data has been Successfully Updated");
                    showdata();


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            txtprodn.Clear();
            txtprodid.Clear();
            txtprodnod.Clear();
            txtprodtype.Clear();
        }

        public void showdata()

        {
            adpt = new SqlDataAdapter("select * from tbProduction", con);
            Dt = new DataTable();
            adpt.Fill(Dt);
            dataGridView4.DataSource = Dt;


        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                if (MessageBox.Show("Are you sure you want to Update this Data ?", "Updating Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) ;
                string query = ("Update tbProduction set Production_Name = @Production_Name, Production_ID = @Production_ID, Production_Type = @Production_Type, Production_Number_of_Days = @Production_Number_of_Days");
                SqlCommand cm = new SqlCommand(query, con);

                cm.Parameters.AddWithValue("@Production_Name", txtprodn.Text);
                cm.Parameters.AddWithValue("@Production_ID", txtprodid.Text);
                cm.Parameters.AddWithValue("@Production_Type", txtprodtype.Text);
                cm.Parameters.AddWithValue("@Number_of_Days", txtprodnod.Text);


                cm.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Data has been Successfully Updated");
                showdata();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int selectedRowIndex = dataGridView4.CurrentRow.Index;
            if (selectedRowIndex >= 0)
            {
                string production = dataGridView4.Rows[selectedRowIndex].Cells["Production_Name"].Value.ToString();

                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("delete from tbProduction where Production_Name = @Production_Name", con);
                    cmd.Parameters.AddWithValue("@Production_Name", production);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data Deleted");
                    con.Close();


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Admin admin = new Admin();
            this.Hide();
            admin.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Location location = new Location();
            this.Hide();
            location.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Order order = new Order();
            this.Hide();
            order.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Production production = new Production();
            this.Hide();
            production.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Property property = new Property();
            this.Hide();
            property.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff();
            this.Hide();
            staff.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Client client = new Client();
            this.Hide();
            client.Show();
        }

        private void Production_Load(object sender, EventArgs e)
        {

        }
    }
}
