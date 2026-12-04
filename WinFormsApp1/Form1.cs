namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private object txtFullName;

        public Form1()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnFullName_Click(object sender, EventArgs e)
        {

        }

        private void btnFullName_Click_1(object sender, EventArgs e)
        {
            string fname = txtFirstName.Text;
            string lname = txtLastName.Text;
            string fullname = $"{fname} {lname}";
            txtFullName1.Text = fullname;
            MessageBox.Show($"Full Name: {txtFirstName.Text} {txtLastName.Text}", "Full Name", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void label1_Click(object sender, EventArgs e)
      
        {
           
        }
    }
   }

