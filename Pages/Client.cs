using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuiteAtticFilms.Pages
{
    public partial class Client : Form
    {
        SqlConnection con = new SqlConnection(
        @"Data Source=DESKTOP-N6TJ38C\SQLEXPRESS;
        Initial Catalog=Geethmi QAF;
        Integrated Security=True;
        Encrypt=False");

        SqlDataAdapter adpt;
        DataTable Dt;

        public Client()
        {
            InitializeComponent();
            showdata();
        }

        // ================= INSERT =================
        private void btninsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Save data?", "Confirm",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    con.Open();

                    string add = "INSERT INTO tbClients " +
                                 "(Client_ID, Client_Name, Client_Address, Contact_Number) " +
                                 "VALUES (@id,@name,@address,@contact)";

                    SqlCommand cmd = new SqlCommand(add, con);
                    cmd.Parameters.AddWithValue("@id", txtcid.Text);
                    cmd.Parameters.AddWithValue("@name", txtcn.Text);
                    cmd.Parameters.AddWithValue("@address", txtcadress.Text);
                    cmd.Parameters.AddWithValue("@contact", txtccn.Text);

                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Inserted!");
                    showdata();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }

        // ================= LOAD GRID =================
        public void showdata()
        {
            adpt = new SqlDataAdapter("select * from tbClients", con);
            Dt = new DataTable();
            adpt.Fill(Dt);
            dataGridView7.DataSource = Dt;
        }

        // ================= UPDATE =================
        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Update data?", "Confirm",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    con.Open();

                    string query = "update tbClients set " +
                                   "Client_Name=@name, Client_Address=@address, Contact_Number=@contact " +
                                   "where Client_ID=@id";

                    SqlCommand cm = new SqlCommand(query, con);
                    cm.Parameters.AddWithValue("@id", txtcid.Text);
                    cm.Parameters.AddWithValue("@name", txtcn.Text);
                    cm.Parameters.AddWithValue("@address", txtcadress.Text);
                    cm.Parameters.AddWithValue("@contact", txtccn.Text);

                    cm.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Updated!");
                    showdata();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }

        // ================= DELETE =================
        private void btndelete_Click(object sender, EventArgs e)
        {
            if (dataGridView7.CurrentRow == null) return;

            string id = dataGridView7.CurrentRow.Cells["Client_ID"].Value.ToString();

            try
            {
                if (MessageBox.Show("Delete record?", "Confirm",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "delete from tbClients where Client_ID=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    con.Close();
                    MessageBox.Show("Deleted");
                    showdata();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }

        // ================= CLEAR =================
        private void btnclear_Click(object sender, EventArgs e)
        {
            txtcid.Clear();
            txtcn.Clear();
            txtcadress.Clear();
            txtccn.Clear();
        }

        // (Designer errors avoid)
        private void Client_Load(object sender, EventArgs e) { }
        private void txtccn_TextChanged(object sender, EventArgs e) { }
    }
}