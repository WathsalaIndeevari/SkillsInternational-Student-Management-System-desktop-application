namespace SkillsInternational
{
    partial class formWelcome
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
            this.lbl_welcome = new System.Windows.Forms.Label();
            this.lbl_to = new System.Windows.Forms.Label();
            this.lbl_skillsinternational = new System.Windows.Forms.Label();
            this.btnNext = new System.Windows.Forms.Button();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_welcome
            // 
            this.lbl_welcome.AutoSize = true;
            this.lbl_welcome.BackColor = System.Drawing.Color.Transparent;
            this.lbl_welcome.Font = new System.Drawing.Font("Segoe Print", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_welcome.Location = new System.Drawing.Point(329, 123);
            this.lbl_welcome.Name = "lbl_welcome";
            this.lbl_welcome.Size = new System.Drawing.Size(166, 57);
            this.lbl_welcome.TabIndex = 0;
            this.lbl_welcome.Text = "Welcome";
            // 
            // lbl_to
            // 
            this.lbl_to.AutoSize = true;
            this.lbl_to.BackColor = System.Drawing.Color.Transparent;
            this.lbl_to.Font = new System.Drawing.Font("Segoe Print", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_to.Location = new System.Drawing.Point(380, 180);
            this.lbl_to.Name = "lbl_to";
            this.lbl_to.Size = new System.Drawing.Size(58, 57);
            this.lbl_to.TabIndex = 1;
            this.lbl_to.Text = "to";
            this.lbl_to.Click += new System.EventHandler(this.label2_Click);
            // 
            // lbl_skillsinternational
            // 
            this.lbl_skillsinternational.AutoSize = true;
            this.lbl_skillsinternational.BackColor = System.Drawing.Color.Transparent;
            this.lbl_skillsinternational.Font = new System.Drawing.Font("Segoe Print", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_skillsinternational.Location = new System.Drawing.Point(258, 237);
            this.lbl_skillsinternational.Name = "lbl_skillsinternational";
            this.lbl_skillsinternational.Size = new System.Drawing.Size(328, 57);
            this.lbl_skillsinternational.TabIndex = 2;
            this.lbl_skillsinternational.Text = "Skills International";
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.Transparent;
            this.btnNext.Font = new System.Drawing.Font("Georgia", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.ForeColor = System.Drawing.Color.Teal;
            this.btnNext.Location = new System.Drawing.Point(429, 307);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(135, 48);
            this.btnNext.TabIndex = 3;
            this.btnNext.Text = "Next >>>";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.BackColor = System.Drawing.Color.Transparent;
            this.pictureBoxLogo.Image = global::SkillsInternational.Properties.Resources.IMG_20241230_WA0140;
            this.pictureBoxLogo.Location = new System.Drawing.Point(305, -11);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(221, 188);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxLogo.TabIndex = 4;
            this.pictureBoxLogo.TabStop = false;
            // 
            // formWelcome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::SkillsInternational.Properties.Resources.WhatsApp_Image_2025_01_02_at_11_39_12_9e6e898b;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(576, 367);
            this.Controls.Add(this.lbl_welcome);
            this.Controls.Add(this.pictureBoxLogo);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.lbl_skillsinternational);
            this.Controls.Add(this.lbl_to);
            this.Name = "formWelcome";
            this.Text = "welcome";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_welcome;
        private System.Windows.Forms.Label lbl_to;
        private System.Windows.Forms.Label lbl_skillsinternational;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
    }
}