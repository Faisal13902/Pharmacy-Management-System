using System;
using System.Diagnostics.Eventing.Reader;
using System.Windows.Forms;

namespace PMS

{
    public partial class supplierdashboard : Form
    {

        public supplierdashboard()
        {
            InitializeComponent();
            lblWelcome.Text = "Welcome";

        }

        /*public supplierdashboard(string name)
        {
            InitializeComponent();
            lblwelcome.Text = "Welcome, " + name;
        }*/



        private void supplierdashboard_Load(object sender, EventArgs e)
        {

        }

        private void btnprofile_Click(object sender, EventArgs e)
        {
            supplierprofile sp = new supplierprofile();
            sp.Show();
            this.Hide();
        }

        private void btnmedicines_Click(object sender, EventArgs e)
        {
            suppliermedicines sm = new suppliermedicines();
            sm.Show();
            this.Hide();
        }

        private void btnorders_Click(object sender, EventArgs e)
        {
            supplierorders so = new supplierorders();
            so.Show();
            this.Hide();
        }

        private void btnpayments_Click(object sender, EventArgs e)
        {
            supplierpayments sp = new supplierpayments();
            sp.Show();
            this.Hide();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {

            LogIn log = new LogIn();
            log.Show();
            this.Hide();

        }

        private void lblwelcome_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}