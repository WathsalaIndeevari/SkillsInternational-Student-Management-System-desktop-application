namespace SkillsInternational
{
    partial class StudentsLists
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.studentDataSet = new SkillsInternational.StudentDataSet();
            this.registrationTableBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.registration_TableTableAdapter = new SkillsInternational.StudentDataSetTableAdapters.Registration_TableTableAdapter();
            this.dataGridViewStudents = new System.Windows.Forms.DataGridView();
            this.lblFilter = new System.Windows.Forms.Label();
            this.btnFilter = new System.Windows.Forms.Button();
            this.cmbGenderFilter = new System.Windows.Forms.ComboBox();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.linkLabelExit = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.studentDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.registrationTableBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStudents)).BeginInit();
            this.SuspendLayout();
            // 
            // studentDataSet
            // 
            this.studentDataSet.DataSetName = "StudentDataSet";
            this.studentDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // registrationTableBindingSource
            // 
            this.registrationTableBindingSource.DataMember = "Registration_Table";
            this.registrationTableBindingSource.DataSource = this.studentDataSet;
            // 
            // registration_TableTableAdapter
            // 
            this.registration_TableTableAdapter.ClearBeforeFill = true;
            // 
            // dataGridViewStudents
            // 
            this.dataGridViewStudents.AllowUserToAddRows = false;
            this.dataGridViewStudents.AllowUserToDeleteRows = false;
            this.dataGridViewStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewStudents.Location = new System.Drawing.Point(12, 69);
            this.dataGridViewStudents.Name = "dataGridViewStudents";
            this.dataGridViewStudents.ReadOnly = true;
            this.dataGridViewStudents.Size = new System.Drawing.Size(739, 299);
            this.dataGridViewStudents.TabIndex = 0;
            // 
            // lblFilter
            // 
            this.lblFilter.BackColor = System.Drawing.Color.SteelBlue;
            this.lblFilter.Location = new System.Drawing.Point(85, 9);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(329, 57);
            this.lblFilter.TabIndex = 1;
            this.lblFilter.Text = " ";
            // 
            // btnFilter
            // 
            this.btnFilter.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFilter.Location = new System.Drawing.Point(279, 12);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(109, 46);
            this.btnFilter.TabIndex = 5;
            this.btnFilter.Text = "Search";
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // cmbGenderFilter
            // 
            this.cmbGenderFilter.FormattingEnabled = true;
            this.cmbGenderFilter.Items.AddRange(new object[] {
            "All",
            "Male",
            "Female"});
            this.cmbGenderFilter.Location = new System.Drawing.Point(108, 27);
            this.cmbGenderFilter.Name = "cmbGenderFilter";
            this.cmbGenderFilter.Size = new System.Drawing.Size(121, 21);
            this.cmbGenderFilter.TabIndex = 6;
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnDashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.Location = new System.Drawing.Point(516, 12);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(144, 46);
            this.btnDashboard.TabIndex = 7;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.button1_Click);
            // 
            // linkLabelExit
            // 
            this.linkLabelExit.AutoSize = true;
            this.linkLabelExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabelExit.Location = new System.Drawing.Point(712, 387);
            this.linkLabelExit.Name = "linkLabelExit";
            this.linkLabelExit.Size = new System.Drawing.Size(39, 20);
            this.linkLabelExit.TabIndex = 8;
            this.linkLabelExit.TabStop = true;
            this.linkLabelExit.Text = "Exit";
            this.linkLabelExit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelExit_LinkClicked);
            // 
            // StudentsLists
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::SkillsInternational.Properties.Resources.IMG_20241230_WA0134;
            this.ClientSize = new System.Drawing.Size(763, 416);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.linkLabelExit);
            this.Controls.Add(this.btnDashboard);
            this.Controls.Add(this.cmbGenderFilter);
            this.Controls.Add(this.lblFilter);
            this.Controls.Add(this.dataGridViewStudents);
            this.Name = "StudentsLists";
            this.Text = "StudentsLists";
            this.Load += new System.EventHandler(this.StudentsLists_Load);
            ((System.ComponentModel.ISupportInitialize)(this.studentDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.registrationTableBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private StudentDataSet studentDataSet;
        private System.Windows.Forms.BindingSource registrationTableBindingSource;
        private StudentDataSetTableAdapters.Registration_TableTableAdapter registration_TableTableAdapter;
        private System.Windows.Forms.DataGridView dataGridViewStudents;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.ComboBox cmbGenderFilter;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.LinkLabel linkLabelExit;
    }
}