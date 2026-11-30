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
    public partial class Statistics : Form
    {
        string connectionString = @"Data Source=DESKTOP-3UDJODU;Initial Catalog=Student;Integrated Security=True";

        public Statistics()
        {
            InitializeComponent();
        }

        private void Statistics_Load(object sender, EventArgs e)
        {
            LoadDashboardStatistics();
        }

        private void LoadDashboardStatistics()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Get total students
                    string queryTotalStudents = "SELECT COUNT(*) FROM Registration_Table";
                    SqlCommand cmdTotalStudents = new SqlCommand(queryTotalStudents, conn);
                    int totalStudents = (int)cmdTotalStudents.ExecuteScalar();
                    lblTotalStudents.Text = $"Total Students: {totalStudents}";

                    // Get total male students
                    string queryMaleStudents = "SELECT COUNT(*) FROM Registration_Table WHERE Gender = 'Male'";
                    SqlCommand cmdMaleStudents = new SqlCommand(queryMaleStudents, conn);
                    int maleStudents = (int)cmdMaleStudents.ExecuteScalar();
                    lblMaleStudents.Text = $"Male Students: {maleStudents}";

                    // Get total female students
                    string queryFemaleStudents = "SELECT COUNT(*) FROM Registration_Table WHERE Gender = 'Female'";
                    SqlCommand cmdFemaleStudents = new SqlCommand(queryFemaleStudents, conn);
                    int femaleStudents = (int)cmdFemaleStudents.ExecuteScalar();
                    lblFemaleStudents.Text = $"Female Students: {femaleStudents}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading dashboard: {ex.Message}");
                }
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashForm = new Dashboard();
            dashForm.Show();
            this.Hide();
        }

        private void linkLabelExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var result = MessageBox.Show("Do You Really want to Exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
