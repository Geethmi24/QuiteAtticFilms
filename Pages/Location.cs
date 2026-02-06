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
    public partial class Location : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-N6TJ38C\SQLEXPRESS;Initial Catalog=""Geethmi QAF"";Integrated Security=True;Encrypt=False");
        SqlCommand cm = new SqlCommand();
        SqlDataAdapter adpt;
        DataTable Dt;

        public Location()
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
                    cm = new SqlCommand("INSERT INTO tbLocation(Location_Name, Location_ID, Location_Address) VALUES(@Location_Name, @Location_ID, @Location_Address)", con);
                    cm.Parameters.AddWithValue("@Location_Name", txtloname.Text);
                    cm.Parameters.AddWithValue("@Location_ID", txtloid.Text);
                    cm.Parameters.AddWithValue("@Location_Address", txtladd.Text);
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
            txtloid.Clear();
            txtloname.Clear();
            txtladd.Clear();
        }


        public void showdata()

        {
            adpt = new SqlDataAdapter("select * from tbLocation", con);
            Dt = new DataTable();
            adpt.Fill(Dt);
            dataGridView2.DataSource = Dt;


        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                if (MessageBox.Show("Are you sure you want to Update this Data ?", "Updating Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) ;
                string query = ("Update tbLocation set Location_Name = @Location_Name, Location_ID = @Location_ID, Location_Address = @Location_Address");
                SqlCommand cm = new SqlCommand(query, con);

                cm.Parameters.AddWithValue("@Location_Name", txtloname.Text);
                cm.Parameters.AddWithValue("@Location_ID", txtloid.Text);
                cm.Parameters.AddWithValue("@Location_Address", txtladd.Text);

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
            int selectedRowIndex = dataGridView2.CurrentRow.Index;
            if (selectedRowIndex >= 0)
            {
                string locationname = dataGridView2.Rows[selectedRowIndex].Cells["Location_Name"].Value.ToString();

                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("delete from tbLocation where Location_Name = @Location_Name", con);
                    cmd.Parameters.AddWithValue("@Location_Name", locationname);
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

        private void Location_Load(object sender, EventArgs e)
        {

        }
    }
}


