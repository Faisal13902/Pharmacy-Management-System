using PMS;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PMS

{
    public partial class supplierprofile : Form
    {



        private string name;
        private string mail;
        private string address;
        private string phoneText;
        private int phone;
        public supplierprofile()
        {
            InitializeComponent();

        }

        private void supplierprofile_Load(object sender, EventArgs e)
        {
            Refresh();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            lblerrorName.Text = "";
            lblerrorPhone.Text = "";
            lblerrorMail.Text = "";
            lblerrorAddress.Text = "";


            name = txtName.Text;
            phoneText = txtPhone.Text;
            mail = txtMail.Text;
            address = txtAddress.Text;

            if (name == "")
            {
                lblerrorName.Text = "Please enter medicine name";
            }

            if (mail == "")
            {
                lblerrorMail.Text = "Please enter a valid email";
            }
            if (address == "")
            {
                lblerrorAddress.Text = "Please enter a valid address";

            }

            if (phoneText == "")
            {
                lblerrorPhone.Text = "Please enter a phone no";
                return;
            }

            for (int i = 0; i < phoneText.Length; i++)
            {
                if (phoneText[i] < '0' || phoneText[i] > '9')
                {
                    lblerrorPhone.Text = "Please enter digits only";
                    return;
                }
            }




            /*SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-OCNS2DA\SQLEXPRESS;Initial Catalog=NHMSDb;Integrated Security=True;");
            conn.Open();
            string query = "UPDATE PROFILE SET COMPANY='" + company + "',PHONE='" + phone + "',MAIL='" + mail + "',ADDRESS='" + address;
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            Refresh();
            */

            //MessageBox.Show("Profile updated successfully!");
        }








        private void supplierprofile_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblMail_Click(object sender, EventArgs e)
        {

        }

        private void lblerrorPhone_Click(object sender, EventArgs e)
        {

        }

        private void lblerrorName_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            supplierdashboard back1 = new supplierdashboard();
            back1.Show();
            this.Hide();



        }

        /*private void Refresh()
        {
            txtid.Text = tbprice.Text = "";
            
            SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-OCNS2DA\SQLEXPRESS;Initial Catalog=NHMSDb;Integrated Security=True;");
            conn.Open();
            string query = "Select * from MEDICINE";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            adp.Fill(ds);
            DataTable dt = ds.Tables[0];
            dataGridView1.DataSource = dt;
            dataGridView1.AutoGenerateColumns = true;
        }*/
    }
}