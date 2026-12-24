using PMS;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PMS
{
    public partial class supplierpayments : Form
    {



        public supplierpayments()
        {
            InitializeComponent();

        }

        private void supplierpayments_Load(object sender, EventArgs e)
        {


            //Refresh();
        }











        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lbltotalpaid_Click(object sender, EventArgs e)
        {

        }

        private void lbltotaldue_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            supplierdashboard back1 = new supplierdashboard();
            back1.Show();
            this.Hide();
        }
        /*private void Refresh(){

         *SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-OCNS2DA\SQLEXPRESS;Initial Catalog=NHMSDb;Integrated Security=True;");
         conn.Open();
         string query = "Select * from PAYMENTS";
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