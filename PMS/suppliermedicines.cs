using PMS;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PMS

{
    public partial class suppliermedicines : Form
    {
        private string name;
        private string priceText;
        private int price;




        public suppliermedicines()
        {
            InitializeComponent();

        }

        private void suppliermedicines_Load(object sender, EventArgs e)
        {


            //Refresh();
        }


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            txtMedicineName.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtSupplyPrice.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
        }


        private void btnadd_Click(object sender, EventArgs e)
        {

            lblerrorName.Text = "";
            lblerrorPrice.Text = "";

            name = txtMedicineName.Text;

            priceText = txtSupplyPrice.Text;

            if (name == "")
            {
                lblerrorName.Text = "Please enter name";
            }
            if (priceText == "")
            {
                lblerrorPrice.Text = "Please enter a valid price";
                return;
            }

            for (int i = 0; i < priceText.Length; i++)
            {
                if (priceText[i] < '0' || priceText[i] > '9')
                {
                    lblerrorPrice.Text = "Please enter digits only";
                    return;
                }
            }

            price = Convert.ToInt32(priceText);
            if (price <= 0)
            {
                lblerrorPrice.Text = "Please enter a valid price";

            }



            /*SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-OCNS2DA\SQLEXPRESS;Initial Catalog=NHMSDb;Integrated Security=True;");
            conn.Open();
            string query = "INSERT INTO MEDICINE (NAME,PRICE) VALUES('" + name + "','" + price+ "')";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();*/
        }

        private void btnremove_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a medicine to remove.");
                return;
            }

            /*SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-OCNS2DA\SQLEXPRESS;Initial Catalog=NHMSDb;Integrated Security=True;");
            conn.Open();
            string query = "Delete from MEDICINE where name=" + tbmname.Text;
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            Refresh();*/
        }

        /*private void ClearBoxes()
        {
            tbmname.Clear();
            tbprice.Clear();
        }*/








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

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {

            lblerrorName.Text = "";
            lblerrorPrice.Text = "";

            name = txtMedicineName.Text;

            priceText = txtSupplyPrice.Text;

            if (name == "")
            {
                lblerrorName.Text = "Please enter a valid medicine name";
            }
            if (priceText == "")
            {
                lblerrorPrice.Text = "Please enter a valid price";
                return;
            }

            for (int i = 0; i < priceText.Length; i++)
            {
                if (priceText[i] < '0' || priceText[i] > '9')
                {
                    lblerrorPrice.Text = "Please enter digits only";
                    return;
                }
            }

            price = Convert.ToInt32(priceText);
            if (price <= 0)
            {
                lblerrorPrice.Text = "Please enter a valid price";

            }

            /*SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-OCNS2DA\SQLEXPRESS;Initial Catalog=NHMSDb;Integrated Security=True;");
            conn.Open();
            string query = "UPDATE MEDICINE SET NAME='" + name + "',PRICE='" + price;
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            Refresh();
            */

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tbmname_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            supplierdashboard back1 = new supplierdashboard();
            back1.Show();
            this.Hide();
        }

        private void txtSupplyPrice_TextChanged(object sender, EventArgs e)
        {

        }
    }
}