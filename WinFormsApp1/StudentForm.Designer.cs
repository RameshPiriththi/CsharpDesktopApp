
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    partial class StudentForm
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblStudentRegistration = new Label();
            lblFirstname = new Label();
            lblLastname = new Label();
            lblDob = new Label();
            lblAddress = new Label();
            lblTelephoneNo = new Label();
            lblGender = new Label();
            lblNic = new Label();
            BtnFilldata = new Button();
            txtFirstname1 = new TextBox();
            txtLastname1 = new TextBox();
            txtAddress1 = new TextBox();
            txtTelephoneNo1 = new TextBox();
            txtNic1 = new TextBox();
            txtFirstname2 = new TextBox();
            txtLastname2 = new TextBox();
            txtAddress2 = new TextBox();
            txtTelephoneNo2 = new TextBox();
            txtNic2 = new TextBox();
            dtpDob1 = new DateTimePicker();
            dtpDob2 = new DateTimePicker();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton4 = new RadioButton();
            SuspendLayout();
            // 
            // lblStudentRegistration
            // 
            lblStudentRegistration.BackColor = SystemColors.ActiveCaption;
            lblStudentRegistration.Dock = DockStyle.Top;
            lblStudentRegistration.Font = new Font("Times New Roman", 18F, FontStyle.Bold | FontStyle.Underline);
            lblStudentRegistration.Location = new Point(0, 0);
            lblStudentRegistration.Name = "lblStudentRegistration";
            lblStudentRegistration.Size = new Size(1012, 90);
            lblStudentRegistration.TabIndex = 0;
            lblStudentRegistration.Text = "Student Registration";
            lblStudentRegistration.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFirstname
            // 
            lblFirstname.AutoSize = true;
            lblFirstname.Font = new Font("Times New Roman", 14F);
            lblFirstname.Location = new Point(121, 95);
            lblFirstname.Name = "lblFirstname";
            lblFirstname.Size = new Size(138, 33);
            lblFirstname.TabIndex = 1;
            lblFirstname.Text = "First Name";
            // 
            // lblLastname
            // 
            lblLastname.AutoSize = true;
            lblLastname.Font = new Font("Times New Roman", 14F);
            lblLastname.Location = new Point(121, 164);
            lblLastname.Name = "lblLastname";
            lblLastname.Size = new Size(133, 33);
            lblLastname.TabIndex = 2;
            lblLastname.Text = "Last Name";
            // 
            // lblDob
            // 
            lblDob.AutoSize = true;
            lblDob.Font = new Font("Times New Roman", 14F);
            lblDob.Location = new Point(121, 232);
            lblDob.Name = "lblDob";
            lblDob.Size = new Size(74, 33);
            lblDob.TabIndex = 3;
            lblDob.Text = "DOB";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Times New Roman", 14F);
            lblAddress.Location = new Point(121, 298);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(105, 33);
            lblAddress.TabIndex = 4;
            lblAddress.Text = "Address";
            // 
            // lblTelephoneNo
            // 
            lblTelephoneNo.AutoSize = true;
            lblTelephoneNo.Font = new Font("Times New Roman", 14F);
            lblTelephoneNo.Location = new Point(121, 362);
            lblTelephoneNo.Name = "lblTelephoneNo";
            lblTelephoneNo.Size = new Size(170, 33);
            lblTelephoneNo.TabIndex = 5;
            lblTelephoneNo.Text = "Telephone No";
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Font = new Font("Times New Roman", 14F);
            lblGender.Location = new Point(121, 428);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(95, 33);
            lblGender.TabIndex = 6;
            lblGender.Text = "Gender";
            // 
            // lblNic
            // 
            lblNic.AutoSize = true;
            lblNic.Font = new Font("Times New Roman", 14F);
            lblNic.Location = new Point(121, 494);
            lblNic.Name = "lblNic";
            lblNic.Size = new Size(62, 33);
            lblNic.TabIndex = 7;
            lblNic.Text = "NIC";
            // 
            // BtnFilldata
            // 
            BtnFilldata.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnFilldata.Location = new Point(710, 581);
            BtnFilldata.Name = "BtnFilldata";
            BtnFilldata.Size = new Size(193, 34);
            BtnFilldata.TabIndex = 8;
            BtnFilldata.Text = "Fill Data";
            BtnFilldata.UseVisualStyleBackColor = true;
            BtnFilldata.Click += BtnFilldata_Click;
            // 
            // txtFirstname1
            // 
            txtFirstname1.Location = new Point(288, 98);
            txtFirstname1.Name = "txtFirstname1";
            txtFirstname1.Size = new Size(265, 31);
            txtFirstname1.TabIndex = 9;
            // 
            // txtLastname1
            // 
            txtLastname1.Location = new Point(288, 167);
            txtLastname1.Name = "txtLastname1";
            txtLastname1.Size = new Size(265, 31);
            txtLastname1.TabIndex = 10;
            // 
            // txtAddress1
            // 
            txtAddress1.Location = new Point(288, 310);
            txtAddress1.Name = "txtAddress1";
            txtAddress1.Size = new Size(265, 31);
            txtAddress1.TabIndex = 12;
            // 
            // txtTelephoneNo1
            // 
            txtTelephoneNo1.Location = new Point(288, 365);
            txtTelephoneNo1.Name = "txtTelephoneNo1";
            txtTelephoneNo1.Size = new Size(256, 31);
            txtTelephoneNo1.TabIndex = 13;
            // 
            // txtNic1
            // 
            txtNic1.Location = new Point(288, 494);
            txtNic1.Name = "txtNic1";
            txtNic1.Size = new Size(256, 31);
            txtNic1.TabIndex = 14;
            // 
            // txtFirstname2
            // 
            txtFirstname2.Location = new Point(622, 98);
            txtFirstname2.Name = "txtFirstname2";
            txtFirstname2.Size = new Size(281, 31);
            txtFirstname2.TabIndex = 16;
            // 
            // txtLastname2
            // 
            txtLastname2.Location = new Point(622, 164);
            txtLastname2.Name = "txtLastname2";
            txtLastname2.Size = new Size(281, 31);
            txtLastname2.TabIndex = 17;
            // 
            // txtAddress2
            // 
            txtAddress2.Location = new Point(622, 310);
            txtAddress2.Name = "txtAddress2";
            txtAddress2.Size = new Size(281, 31);
            txtAddress2.TabIndex = 19;
            // 
            // txtTelephoneNo2
            // 
            txtTelephoneNo2.Location = new Point(622, 362);
            txtTelephoneNo2.Name = "txtTelephoneNo2";
            txtTelephoneNo2.Size = new Size(281, 31);
            txtTelephoneNo2.TabIndex = 20;
            // 
            // txtNic2
            // 
            txtNic2.Location = new Point(622, 497);
            txtNic2.Name = "txtNic2";
            txtNic2.Size = new Size(281, 31);
            txtNic2.TabIndex = 21;
            // 
            // dtpDob1
            // 
            dtpDob1.Location = new Point(288, 234);
            dtpDob1.Name = "dtpDob1";
            dtpDob1.Size = new Size(265, 31);
            dtpDob1.TabIndex = 22;
            // 
            // dtpDob2
            // 
            dtpDob2.Location = new Point(622, 232);
            dtpDob2.Name = "dtpDob2";
            dtpDob2.Size = new Size(281, 31);
            dtpDob2.TabIndex = 23;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("Times New Roman", 12F);
            radioButton1.Location = new Point(297, 428);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(86, 31);
            radioButton1.TabIndex = 24;
            radioButton1.TabStop = true;
            radioButton1.Text = "Male";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Font = new Font("Times New Roman", 12F);
            radioButton2.Location = new Point(434, 428);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(107, 31);
            radioButton2.TabIndex = 25;
            radioButton2.TabStop = true;
            radioButton2.Text = "Female";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Font = new Font("Times New Roman", 12F);
            radioButton3.Location = new Point(622, 431);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(86, 31);
            radioButton3.TabIndex = 26;
            radioButton3.TabStop = true;
            radioButton3.Text = "Male";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioButton4.Location = new Point(762, 429);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(107, 31);
            radioButton4.TabIndex = 27;
            radioButton4.TabStop = true;
            radioButton4.Text = "Female";
            radioButton4.UseVisualStyleBackColor = true;
            // 
            // StudentForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1012, 627);
            Controls.Add(radioButton4);
            Controls.Add(radioButton3);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(dtpDob2);
            Controls.Add(dtpDob1);
            Controls.Add(txtNic2);
            Controls.Add(txtTelephoneNo2);
            Controls.Add(txtAddress2);
            Controls.Add(txtLastname2);
            Controls.Add(txtFirstname2);
            Controls.Add(txtNic1);
            Controls.Add(txtTelephoneNo1);
            Controls.Add(txtAddress1);
            Controls.Add(txtLastname1);
            Controls.Add(txtFirstname1);
            Controls.Add(BtnFilldata);
            Controls.Add(lblNic);
            Controls.Add(lblGender);
            Controls.Add(lblTelephoneNo);
            Controls.Add(lblAddress);
            Controls.Add(lblDob);
            Controls.Add(lblLastname);
            Controls.Add(lblFirstname);
            Controls.Add(lblStudentRegistration);
            Name = "StudentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StudentForm";
            Load += StudentForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // Labels
        private Label lblStudentRegistration;
        private Label lblFirstname;
        private Label lblLastname;
        private Label lblDob;
        private Label lblAddress;
        private Label lblTelephoneNo;
        private Label lblGender;
        private Label lblNic;

        // Button
        private Button BtnFilldata;

        // TextBoxes
        private TextBox txtFirstname1;
        private TextBox txtLastname1;
        private TextBox txtAddress1;
        private TextBox txtTelephoneNo1;
        private TextBox txtNic1;

        private TextBox txtFirstname2;
        private TextBox txtLastname2;
        private TextBox txtAddress2;
        private TextBox txtTelephoneNo2;
        private TextBox txtNic2;

        // DateTimePickers
        private DateTimePicker dtpDob1;
        private DateTimePicker dtpDob2;

        // RadioButtons
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private RadioButton radioButton4;
    }
}
