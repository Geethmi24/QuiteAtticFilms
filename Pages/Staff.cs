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
    public partial class Staff : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-N6TJ38C\SQLEXPRESS;Initial Catalog=""Geethmi QAF"";Integrated Security=True;Encrypt=False");
        SqlCommand cm = new SqlCommand();
        SqlDataAdapter adpt;
        DataTable Dt;

        public Staff()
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
                    cm = new SqlCommand("INSERT INTO [tbStaff](Staff_Name, Staff_ID, Staff_Type, Contact_Number, Address) VALUES(@Staff_Name, @Staff_ID, @Staff_Type, @Contact_Number, @Address)", con);
                    cm.Parameters.AddWithValue("@Staff_Name", txtsn.Text);
                    cm.Parameters.AddWithValue("@Staff_ID", txtsid.Text);
                    cm.Parameters.AddWithValue("@Staff_Type", txtst.Text);
                    cm.Parameters.AddWithValue("@Contact_Number", txtscn.Text);
                    cm.Parameters.AddWithValue("@Address", txtsdob.Text);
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
            txtsn.Clear();
            txtsid.Clear();
            txtscn.Clear();
            txtst.Clear();
        }

        public void showdata()

        {
            adpt = new SqlDataAdapter("select * from [tbStaff]", con);
            Dt = new DataTable();
            adpt.Fill(Dt);
            dataGridView6.DataSource = Dt;


        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                if (MessageBox.Show("Are you sure you want to Update this Data ?", "Updating Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) ;
                string query = ("Update tbStaff set Staff_Name = @Staff_Name, Staff_ID = @Staff_ID, Staff_Type = @Staff_Type , Contact_Number = @Contact_Number, Address = @Address ");
                SqlCommand cm = new SqlCommand(query, con);

                cm.Parameters.AddWithValue("@Staff_Name", txtsn.Text);
                cm.Parameters.AddWithValue("@Staff_ID", txtsid.Text);
                cm.Parameters.AddWithValue("@Staff_Type", txtst.Text);
                cm.Parameters.AddWithValue("@Contact_Number", txtscn.Text);
                cm.Parameters.AddWithValue("@Address", txtsdob.Text);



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
            int selectedRowIndex = dataGridView6.CurrentRow.Index;
            if (selectedRowIndex >= 0)
            {
                string staff = dataGridView6.Rows[selectedRowIndex].Cells["Staff_ID"].Value.ToString();

                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("delete from tbStaff where Staff_ID = @Staff_ID", con);
                    cmd.Parameters.AddWithValue("@Staff_ID", staff);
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

        private void txtscn_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void txtst_TextChanged(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void txtsid_TextChanged(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void txtsn_TextChanged(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void Staff_Load(object sender, EventArgs e)
        {

        }
    }
}
