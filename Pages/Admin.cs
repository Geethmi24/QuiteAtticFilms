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
    public partial class Admin : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-N6TJ38C\SQLEXPRESS;Initial Catalog=""Geethmi QAF"";Integrated Security=True;Encrypt=False");
        SqlCommand cm = new SqlCommand();
        SqlDataAdapter adpt;
        DataTable Dt;
        public Admin()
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
                    cm = new SqlCommand("INSERT INTO tbAdmin(First_Name,  Admin_ID, Address, Contact_Number) VALUES(@First_Name,  @Admin_ID, @Address, @Contact_Number)", con);
                    cm.Parameters.AddWithValue("@First_Name", txtfname.Text);
                   
                    cm.Parameters.AddWithValue("@Admin_ID", txtaid.Text);
                    cm.Parameters.AddWithValue("@Address", txtaadd.Text);
                    cm.Parameters.AddWithValue("@Contact_Number", txtacn.Text);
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
            int selectedRowIndex = dataGridView1.CurrentRow.Index;
            if (selectedRowIndex >= 0)
            {
                string firstname = dataGridView1.Rows[selectedRowIndex].Cells["First_Name"].Value.ToString();

                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("delete from tbAdmin where First_Name = @First_Name", con);
                    cmd.Parameters.AddWithValue("@First_Name", firstname);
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

        public void showdata()

        {
            adpt = new SqlDataAdapter("select * from tbAdmin", con);
            Dt = new DataTable();
            adpt.Fill(Dt);
            dataGridView1.DataSource = Dt;


        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                if (MessageBox.Show("Are you sure you want to Update this Data ?", "Updating Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) ;
                string query = ("Update tbAdmin set First_Name = @First_Name,  Admin_ID = @Admin_ID, Address = @Address, Contact_Number = @Contact_Number");
                SqlCommand cm = new SqlCommand(query, con);

                cm.Parameters.AddWithValue("@First_Name", txtfname.Text);

                cm.Parameters.AddWithValue("@Admin_ID", txtaid.Text);
                cm.Parameters.AddWithValue("@Address", txtaadd.Text);
                cm.Parameters.AddWithValue("@Contact_Number", txtacn.Text);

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

        private void Admin_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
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

        private void txtaid_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void txtlname_TextChanged(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void txtfname_TextChanged(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}
/*  
               
*/


