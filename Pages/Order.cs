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
    public partial class Order : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-N6TJ38C\SQLEXPRESS;Initial Catalog=""Geethmi QAF"";Integrated Security=True;Encrypt=False");
        SqlCommand cm = new SqlCommand();
        SqlDataAdapter adpt;
        DataTable Dt;
        public Order()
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
                    cm = new SqlCommand("INSERT INTO tborder(Order_Name, Order_ID, Order_Type) VALUES(@Order_Name, @Order_ID, @Order_Type)", con);
                    cm.Parameters.AddWithValue("@Order_Name", txtoname.Text);
                    cm.Parameters.AddWithValue("@Order_ID", txtoid.Text);
                    cm.Parameters.AddWithValue("@Order_Type", txtotype.Text);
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
            txtoid.Clear();
            txtoname.Clear();
            txtotype.Clear();
        }

        public void showdata()

        {
            adpt = new SqlDataAdapter("select * from tborder", con);
            Dt = new DataTable();
            adpt.Fill(Dt);
            dataGridView3.DataSource = Dt;


        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                if (MessageBox.Show("Are you sure you want to Update this Data ?", "Updating Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) ;
                string query = ("Update tborder set Order_Name = @Order_Name, Order_ID = @Order_ID, Order_Type = @Order_Type");
                SqlCommand cm = new SqlCommand(query, con);

                cm.Parameters.AddWithValue("@Order_Name", txtoname.Text);
                cm.Parameters.AddWithValue("@Order_ID", txtoid.Text);
                cm.Parameters.AddWithValue("@Order_Type", txtotype.Text);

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
            int selectedRowIndex = dataGridView3.CurrentRow.Index;
            if (selectedRowIndex >= 0)
            {
                string order = dataGridView3.Rows[selectedRowIndex].Cells["Order_Name"].Value.ToString();

                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("delete from tborder where Order_Name = @Order_Name", con);
                    cmd.Parameters.AddWithValue("@Order_Name", order);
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

        private void Order_Load(object sender, EventArgs e)
        {

        }
    }
}

