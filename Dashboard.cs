using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SkillsInternational
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void btnAvgScore_Click(object sender, EventArgs e)
        {

        }

        private void btnManageCourse_Click(object sender, EventArgs e)
        {

        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            Statistics statForm = new Statistics();
            statForm.Show();
            this.Hide();
        }

        private void btnManageScore_Click(object sender, EventArgs e)
        {

        }

        private void btnCourseList_Click(object sender, EventArgs e)
        {

        }

        private void btnAddScore_Click(object sender, EventArgs e)
        {

        }

        private void BtnAddCourse_Click(object sender, EventArgs e)
        {

        }

        private void btnStuList_Click(object sender, EventArgs e)
        {
            StudentsLists stlist = new StudentsLists();
            stlist.Show();
            this.Hide();
        }

        //New students = Registration form
        private void btnAddNewStu_Click(object sender, EventArgs e)
        {
            Registration regForm = new Registration();
            regForm.Show();
            this.Hide();
        }

        //logout linklabel click
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            formLogin loginForm = new formLogin();
            loginForm.Show();
            this.Hide();
        }

        private void linkLabelExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure? Do you really want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
