using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PMS
{
    public partial class LogIn : Form
    {
        private string name = "", pass = "";
        public LogIn()
        {
            InitializeComponent();
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lnknew_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Registration r = new Registration();
            r.Show();
            this.Hide();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            lblerrorpass.Text = lblerroruname.Text = "";
            if (txtuname.Text == "" && txtpass.Text == "")
            {
                lblerroruname.Text = "Please enter your username !";
                lblerrorpass.Text = "Please enter your password !";
            }
            else if (txtuname.Text == "")
            {
                lblerroruname.Text = "Please enter your username !";
            }
            else if (txtpass.Text == "")
            {
                lblerrorpass.Text = "Please enter your password !";
            }
            else
                MessageBox.Show(txtuname.Text + '\n' + txtpass.Text);


            //add database user check query here;

            


            home h = new home();
            h.Show();
            this.Hide();
        }
    }
}
