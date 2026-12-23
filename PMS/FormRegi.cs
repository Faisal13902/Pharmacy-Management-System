using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace PMS
{


    public partial class Registration : Form
    {
        private string name = "", phone = "", email = "", gender = "", role = "", education = "", address = "", uname = "", pass = "", cpass = "";

        private void lblerroremail_Click(object sender, EventArgs e)
        {

        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            LogIn log = new LogIn();
            log.Show();
            this.Hide();
        }

        private void lblerroraddress_Click(object sender, EventArgs e)
        {

        }

        private void rbmale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private DateTime dob;
        private int deptID;
        public Registration()
        {
            InitializeComponent();
        }

        private void cbrole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lnkBackToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LogIn log = new LogIn();
            log.Show();
            this.Hide();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            lblerrorname.Text = lblerrorphone.Text = lblerroremail.Text = lblerrordob.Text = lblerrorgender.Text = lblerrorrole.Text = lblerroreducation.Text = lblerroraddress.Text = lblerroruname.Text = lblerrorpass.Text = lblerrorcpass.Text = "";


            if (txtname.Text == "")
                lblerrorname.Text = "Please enter your name !";
            else
                name = txtname.Text;


            if (txtphone.Text == "")
                lblerrorphone.Text = "Please enter your phone number !";
            else
                phone = txtphone.Text;

            //email validation
            if (txtemail.Text.Trim() == "")
            {
                lblerroremail.Text = "Please enter your email !";

            }
            else if (!IsValidEmail(txtemail.Text.Trim()))
            {
                lblerroremail.Text = "Please enter a valid email !";

            }
            else
            {
                email = txtemail.Text.Trim();
            }


            DateTime dob = Convert.ToDateTime(dateTimePicker1.Text);
            if (dob.Equals(DateTime.Today))
                lblerrordob.Text = "Please enter your date of birth !";
            else
                dob = Convert.ToDateTime(dateTimePicker1.Text);


            if (rbmale.Checked == false && rbfemale.Checked == false)
                lblerrorgender.Text = "Please enter your gender !";
            else
            {
                if (rbmale.Checked)
                    gender = "Male";
                else
                    gender = "Female";
            }


            if (cbrole.Text == "")
                lblerrorrole.Text = "Please enter your Role !";
            else
            {
                if (cbrole.Text == "Pharmacist")
                    deptID = 2;
                else if (cbrole.Text == "Admin")
                    deptID = 1;
                else if (cbrole.Text == "Cashier")
                    deptID = 3;
                else if (cbrole.Text == "Supplier")
                    deptID = 4;
                else
                    deptID = 0;
            }


            if (ckhsc.Checked == false && ckba.Checked == false && ckma.Checked == false)
                lblerroreducation.Text = "Please enter your Education !";
            else
            {
                if (ckhsc.Checked)
                    education = "HSC";
                if (ckba.Checked)
                    education += ",BA";
                if (ckma.Checked)
                    education += ",MA";
            }


            if (richTextBox1.Text.Trim() == "")
                lblerroraddress.Text = "Please enter your address !";
            else
                address = richTextBox1.Text.Trim();




            if (txtuname.Text == "")
                lblerroruname.Text = "Please enter your user name !";
            else
                uname = txtuname.Text;


            if (txtpass.Text == "")
                lblerrorpass.Text = "Please enter your password !";
            else
                pass = txtpass.Text;


            if (txtcpass.Text == "")
                lblerrorcpass.Text = "Please enter your password twice !";
            else if
                (txtcpass.Text != txtpass.Text)
                lblerrorcpass.Text = "Your password didn't match!";
            else
                cpass = txtpass.Text;



            MessageBox.Show(name + "\n" + phone + "\n" + email + "\n" + dob + "\n" + gender + "\n" + role + "\n" + deptID + "\n" + education + "\n" + address + "\n" + uname + "\n" + pass);

            home h = new home();
            h.Show();
            this.Hide();
        }
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            return Regex.IsMatch(email, pattern);
        }



    }
}
