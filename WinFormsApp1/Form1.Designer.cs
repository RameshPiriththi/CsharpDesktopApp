namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblFullname = new Label();
            lblFirstname = new Label();
            lblLastname = new Label();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            btnFullName = new Button();
            txtFullName1 = new TextBox();
            lblFullName1 = new Label();
            SuspendLayout();
            // 
            // lblFullname
            // 
            lblFullname.BackColor = SystemColors.ActiveCaption;
            lblFullname.Dock = DockStyle.Top;
            lblFullname.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            lblFullname.Location = new Point(0, 0);
            lblFullname.Name = "lblFullname";
            lblFullname.Size = new Size(800, 91);
            lblFullname.TabIndex = 0;
            lblFullname.Text = "Full Name";
            lblFullname.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblFirstname
            // 
            lblFirstname.AutoSize = true;
            lblFirstname.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFirstname.Location = new Point(102, 155);
            lblFirstname.Name = "lblFirstname";
            lblFirstname.Size = new Size(129, 32);
            lblFirstname.TabIndex = 1;
            lblFirstname.Text = "First Name";
            // 
            // lblLastname
            // 
            lblLastname.AutoSize = true;
            lblLastname.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLastname.Location = new Point(102, 206);
            lblLastname.Name = "lblLastname";
            lblLastname.Size = new Size(126, 32);
            lblLastname.TabIndex = 2;
            lblLastname.Text = "Last Name";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(307, 158);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(173, 31);
            txtFirstName.TabIndex = 3;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(307, 209);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(173, 31);
            txtLastName.TabIndex = 4;
            // 
            // btnFullName
            // 
            btnFullName.Location = new Point(331, 335);
            btnFullName.Name = "btnFullName";
            btnFullName.Size = new Size(149, 34);
            btnFullName.TabIndex = 5;
            btnFullName.Text = "Show FullName";
            btnFullName.UseVisualStyleBackColor = true;
            btnFullName.Click += btnFullName_Click_1;
            // 
            // txtFullName1
            // 
            txtFullName1.Location = new Point(307, 259);
            txtFullName1.Name = "txtFullName1";
            txtFullName1.Size = new Size(173, 31);
            txtFullName1.TabIndex = 6;
            // 
            // lblFullName1
            // 
            lblFullName1.AutoSize = true;
            lblFullName1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFullName1.Location = new Point(102, 265);
            lblFullName1.Name = "lblFullName1";
            lblFullName1.Size = new Size(123, 32);
            lblFullName1.TabIndex = 7;
            lblFullName1.Text = "Full Name";
            lblFullName1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblFullName1);
            Controls.Add(txtFullName1);
            Controls.Add(btnFullName);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(lblLastname);
            Controls.Add(lblFirstname);
            Controls.Add(lblFullname);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFullname;
        private Label lblFirstname;
        private Label lblLastname;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private Button btnFullName;
        private TextBox txtFullName1;
        private Label lblFullName1;
    }
}
