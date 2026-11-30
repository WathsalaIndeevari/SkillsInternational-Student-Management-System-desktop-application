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
using System.Windows.Markup;

namespace SkillsInternational
{
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }

        string connectionString = @"Data Source=DESKTOP-3UDJODU;Initial Catalog=Student;Integrated Security=True";

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxRegNo.SelectedIndex >= 0)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Registration_Table WHERE regNo = @regNo";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@regNo", comboBoxRegNo.SelectedItem.ToString());
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        comboBoxRegNo.Text = reader["regNo"].ToString();
                        txtboxFName.Text = reader["firstName"].ToString();
                        txtBoxLaName.Text = reader["lastName"].ToString();
                        dateTimePicker1.Value = Convert.ToDateTime(reader["dateOfBirth"]);
                        if (reader["gender"].ToString() == "Male")
                        {
                            radioButtonMale.Checked = true;
                        }
                        else
                        {
                            radioButtonFemale.Checked = true;
                        }
                        txtBoxAddress.Text = reader["address"].ToString();
                        txtBoxEmail.Text = reader["email"].ToString();
                        txtBoxMPhone.Text = reader["mobilePhone"].ToString();
                        txtBoxHphone.Text = reader["homePhone"].ToString();
                        txtBoxParentNme.Text = reader["parentName"].ToString();
                        txtBoxNIC.Text = reader["nic"].ToString();
                        txtBoxContactNo.Text = reader["contactNo"].ToString();
                    }
                    reader.Close();
                }
            }
        }
        //Clear button click
        private void button2_Click(object sender, EventArgs e)
        {
            comboBoxRegNo.Text = " ";
            txtboxFName.Clear();
            txtBoxLaName.Clear();
            txtBoxAddress.Clear();
            txtBoxEmail.Clear();
            txtBoxMPhone.Clear();
            txtBoxHphone.Clear();
            txtBoxParentNme.Clear();
            txtBoxNIC.Clear();
            txtBoxContactNo.Clear();
            radioButtonMale.Checked = false;
            radioButtonFemale.Checked = false;
            dateTimePicker1.Value = DateTime.Now;
            comboBoxRegNo.Focus();
        }

        //Register button click
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Registration_Table (regNo, firstName, lastName, dateOfBirth, Gender, Address, Email, mobilePhone, homePhone, parentName, NIC, contactNo)" +
                        "VALUES (@regNo, @firstName, @lastName, @dateOfBirth, @Gender, @Address, @Email, @mobilePhone, @homePhone, @parentName, @NIC, @contactNo)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@regNo", comboBoxRegNo.Text);
                    cmd.Parameters.AddWithValue("@firstName", txtboxFName.Text);
                    cmd.Parameters.AddWithValue("@lastName", txtBoxLaName.Text);
                    cmd.Parameters.AddWithValue("@dateOfBirth", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@Gender", radioButtonMale.Checked ? "Male" : "Female");
                    cmd.Parameters.AddWithValue("@Address", txtBoxAddress.Text);
                    cmd.Parameters.AddWithValue("@Email", txtBoxEmail.Text);
                    cmd.Parameters.AddWithValue("@mobilePhone", txtBoxMPhone.Text);
                    cmd.Parameters.AddWithValue("@homePhone", txtBoxHphone.Text);
                    cmd.Parameters.AddWithValue("@parentName", txtBoxParentNme.Text);
                    cmd.Parameters.AddWithValue("@NIC", txtBoxNIC.Text);
                    cmd.Parameters.AddWithValue("@contactNo", txtBoxContactNo.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Registered Successfully!", "Regisgter Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    LoadRegisterNumbers();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void grpBoxContact_Enter(object sender, EventArgs e)
        {
            
        }
        //Update button click
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {  
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Registration_Table SET firstName=@firstName, lastName=@lastName, dateOfBirth=@dateOfBirth, Gender=@Gender, " +
                        "Address=@Address, Email=@Email, mobilePhone=@mobilePhone, homePhone=@homePhone, parentName=@parentName, NIC=@NIC, contactNo=@contactNo " +
                        "WHERE regNo=@regNo";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@regNo", comboBoxRegNo.Text);
                    cmd.Parameters.AddWithValue("@firstName", txtboxFName.Text);
                    cmd.Parameters.AddWithValue("@lastName", txtBoxLaName.Text);
                    cmd.Parameters.AddWithValue("@dateOfBirth", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@Gender", radioButtonMale.Checked ? "Male" : "Female");
                    cmd.Parameters.AddWithValue("@Address", txtBoxAddress.Text);
                    cmd.Parameters.AddWithValue("@Email", txtBoxEmail.Text);
                    cmd.Parameters.AddWithValue("@mobilePhone", txtBoxMPhone.Text);
                    cmd.Parameters.AddWithValue("@homePhone", txtBoxHphone.Text);
                    cmd.Parameters.AddWithValue("@parentName", txtBoxParentNme.Text);
                    cmd.Parameters.AddWithValue("@NIC", txtBoxNIC.Text);
                    cmd.Parameters.AddWithValue("@contactNo", txtBoxContactNo.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Record Updated Successfully!", "Update Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("No record found with the given regNo!");
                    }

                    LoadRegisterNumbers();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: { ex.Message}");
            }
        }
        //Delete button click
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                var result = MessageBox.Show("Are you sure, Do you really want to delete this?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM Registration_Table WHERE regNo=@regNo";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@regNo", comboBoxRegNo.Text);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record Deleted Successfully!", "Delete Student", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadRegisterNumbers();
                    }
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void Registration_Load(object sender, EventArgs e)
        {
            LoadRegisterNumbers();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void linkLblExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void linkLblLogout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            formLogin loginForm = new formLogin();
            loginForm.Show();
            this.Hide();
        }

        private void LoadRegisterNumbers()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT regNo FROM Registration_Table";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                comboBoxRegNo.Items.Clear(); // Clear existing items to avoid duplicates
                while (reader.Read())
                {
                    comboBoxRegNo.Items.Add(reader["regNo"].ToString());
                }
                reader.Close();
            }
        }
        private void btnDashboard_Click_1(object sender, EventArgs e)
        {
            Dashboard dashForm = new Dashboard();
            dashForm.Show();
            this.Hide();
        }
    }
}
