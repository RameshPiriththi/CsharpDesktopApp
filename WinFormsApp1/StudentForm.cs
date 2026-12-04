using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
          
        }

        private void BtnFilldata_Click(object sender, EventArgs e)
        {
            txtFirstname2.Text = txtFirstname1.Text;
            txtLastname2.Text = txtLastname1.Text;
            dtpDob2.Value = dtpDob1.Value;
            txtAddress2.Text = txtAddress1.Text;
            txtTelephoneNo2.Text = txtTelephoneNo1.Text;
            radioButton3.Checked = radioButton1.Checked;
            radioButton4.Checked = radioButton2.Checked;
            txtNic2.Text = txtNic1.Text;
        }
    }
}
