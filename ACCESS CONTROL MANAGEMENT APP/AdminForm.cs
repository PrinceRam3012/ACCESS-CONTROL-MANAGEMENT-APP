using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace ACCESS_CONTROL_MANAGEMENT_APP
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
          
        }
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            string conStr = ConfigurationManager.ConnectionStrings["conStr"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "INSERT INTO Users (Username, Password, Role) VALUES (@u, @p, @r)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                cmd.Parameters.AddWithValue("@p", txtPassword.Text.Trim());
                cmd.Parameters.AddWithValue("@r", cmbRole.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("User added successfully!");

                LoadUsers(); // Refresh table after adding
            }
        }
        private void LoadUsers()
        {
             string conStr = ConfigurationManager.ConnectionStrings["conStr"].ConnectionString;

             using (SqlConnection con = new SqlConnection(conStr))
             {
                 SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Users", con);
                 DataTable dt = new DataTable();
                 da.Fill(dt);
                 dataGridView1.DataSource = dt;
             }
        }

        private void labelPassword_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

