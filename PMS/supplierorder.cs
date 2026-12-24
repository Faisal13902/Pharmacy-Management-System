using PMS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PMS

{
    public partial class supplierorders : Form
    {


        private string status;

        public supplierorders()
        {
            InitializeComponent();

        }

        private void supplierorders_Load(object sender, EventArgs e)
        {


            //Refresh();
        }







        private void btnaccept_Click(object sender, EventArgs e)
        {
            if (status == "Accepted")
            {
                MessageBox.Show("Order already accepted.");
            }


            if (status == "Rejected")
            {
                MessageBox.Show("Order was previously rejected.");
            }



            if (status == "Processing")
            {
                status = "Accepted";
            }

            /*SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-OCNS2DA\SQLEXPRESS;Initial Catalog=NHMSDb;Integrated Security=True;");
            conn.Open();
            string query = "UPDATE ORDER SET STATUS='" + status + "';
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            Refresh();
            }
            */


        }


        private void btnreject_Click(object sender, EventArgs e)
        {



            if (status == "Rejected")
            {
                MessageBox.Show("Order already rejected.");
            }


            if (status == "Accepted")
            {
                MessageBox.Show("Order was previously accepted.");
            }

            if (status == "Processing")
            {
                status = "Accepted";
            }

            /*SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-OCNS2DA\SQLEXPRESS;Initial Catalog=NHMSDb;Integrated Security=True;");
            conn.Open();
            string query = "UPDATE ORDER SET STATUS='" + status + "';
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            Refresh();
            }

            */




        }


        private void btninvoice_Click(object sender, EventArgs e)
        {
            /*SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-OCNS2DA\SQLEXPRESS;Initial Catalog=NHMSDb;Integrated Security=True;");
            conn.Open();
           
            string query = "INSERT INTO PAYMENTS (Name,Email,Password,DOB,Gender,Degree,DeptID,Address) VALUES('" + name + "','" + email + "','" + pass + "','" + dob + "','" + gender + "','" + degree + "'," + deptID + ",'" + address + "')";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();*/
        }

        private void btnstatus_Click(object sender, EventArgs e)
        {
            if (status == "Rejected")
            {
                MessageBox.Show("Order was rejected. Cannot be shipped.");
            }


            if (status == "Shipped")
            {
                MessageBox.Show("Order already shipped.");
            }

            if (status == "Accepted")
            {
                status = "Shipped";
            }




            /*SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-OCNS2DA\SQLEXPRESS;Initial Catalog=NHMSDb;Integrated Security=True;");
            conn.Open();
            string query = "UPDATE ORDER SET STATUS='" + status + "';
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            Refresh();
            }

            */
        }










        private void supplierorders_FormClosed(object sender, FormClosedEventArgs e)
        {
            supplierdashboard d2 = new supplierdashboard();
            d2.Show();
            this.Hide();
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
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