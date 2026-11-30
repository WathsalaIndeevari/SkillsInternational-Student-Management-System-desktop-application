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
    public partial class StudentsLists : Form
    {
        string connectionString = @"Data Source=DESKTOP-3UDJODU;Initial Catalog=Student;Integrated Security=True";
        public StudentsLists()
        {
            InitializeComponent();
        }

        private void StudentsLists_Load(object sender, EventArgs e)
        {
            cmbGenderFilter.SelectedIndex = 0; // Default to "All"
            LoadStudentData();
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void LoadStudentData(string gender = "All")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query;

                    if (gender == "All")
                    {
                        query = "SELECT regNo, firstName, lastName, dateOfBirth, Gender, Address, Email, mobilePhone, homePhone, parentName, NIC, contactNo FROM Registration_Table";
                    }
                    else
                    {
                        query = "SELECT regNo, firstName, lastName, dateOfBirth, Gender, Address, Email, mobilePhone, homePhone, parentName, NIC, contactNo FROM Registration_Table WHERE Gender = @Gender";
                    }

                    SqlCommand cmd = new SqlCommand(query, conn);
                    if (gender != "All")
                    {
                        cmd.Parameters.AddWithValue("@Gender", gender);
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewStudents.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        //Search button click event
        private void btnFilter_Click(object sender, EventArgs e)
        {
            string selectedGender = cmbGenderFilter.SelectedItem.ToString();
            LoadStudentData(selectedGender);
        }

        private void linkLabelExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var result = MessageBox.Show("Do you really want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        //Dashboard button click event
        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard dashForm = new Dashboard();
            dashForm.Show();
            this.Hide();
        }
    }
}

