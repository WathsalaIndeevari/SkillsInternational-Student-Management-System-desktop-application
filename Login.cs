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

namespace SkillsInternational
{
    public partial class formLogin : Form
    {
        string connectionString = @"Data Source=DESKTOP-3UDJODU;Initial Catalog=Student;Integrated Security=True";
        public formLogin()
        {
            InitializeComponent();
        }

        //Login form load click
        private void Form1_Load(object sender, EventArgs e)
        {
            txtBoxUsrnme.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtBoxUsrnme.Text;
            string password = txtBoxPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT 1 FROM Login_Table WHERE Username=@Username AND Password=@Password";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    object count = cmd.ExecuteScalar();

                    if (count != null)
                    {
                        MessageBox.Show("Login successful!");
                        Dashboard dashForm = new Dashboard();
                        dashForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Login credentials, Please check username and password and try again.", "Invalid Login Details", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBoxUsrnme.Clear();
            txtBoxPassword.Clear();
            txtBoxUsrnme.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure, Do you really want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
