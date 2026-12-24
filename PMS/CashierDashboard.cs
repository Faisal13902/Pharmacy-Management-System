using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMS_Cashier
{
    public partial class frmCashierDashboard : Form
    {
        public frmCashierDashboard()
        {
            InitializeComponent();
        }

        private void ShowCheckout()
        {
            pnlCheckout.Visible = true;
            pnlProfile.Visible = false;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            ShowCheckout();

            if (cmbPaymentMethod.Items.Count > 0)
                cmbPaymentMethod.SelectedIndex = 0;

            txtDiscount.Text = "0";
            UpdateBill();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Log out?", "Logout", MessageBoxButtons.YesNo) == DialogResult.Yes)
                this.Close();
        }

        private void propertyGrid1_Click(object sender, EventArgs e)
        {

        }

        private void btnFind_Click(object sender, EventArgs e)
        {

        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlBill_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlMedicineSearch_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlHost_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblPaymentMethod_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtSearchMedicine_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnPosCheck_Click(object sender, EventArgs e)
        {
            ShowCheckout();
        }

        private void btnMedicineSearch_Click(object sender, EventArgs e)
        {
            ShowCheckout();
            txtSearchMedicine.Focus();
        }

        private void btnMyProfile_Click(object sender, EventArgs e)
        {
            pnlCheckout.Visible = false;
            pnlProfile.Visible = true;
            LoadProfile();
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            UpdateBill();
        }

        private void UpdateBill()
        {
            decimal subtotal = 0;
            foreach (DataGridViewRow row in dgvCurrentCart.Rows)
            {
                if (row.IsNewRow) continue;
                subtotal += Convert.ToDecimal(row.Cells["LineTotal"].Value ?? 0);
            }

            decimal.TryParse(txtDiscount.Text, out decimal disc);
            if (disc < 0) disc = 0;
            if (disc > 100) disc = 100;

            decimal discountAmt = subtotal * (disc / 100);
            decimal total = subtotal - discountAmt;

            lblSubTotal.Text = subtotal.ToString("0.00");
            lblDiscountAmount.Text = discountAmt.ToString("0.00");
            lblTotalAmount.Text = total.ToString("0.00");
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            dgvCurrentCart.Rows.Clear();
            txtDiscount.Text = "0";
            if (cmbPaymentMethod.Items.Count > 0) cmbPaymentMethod.SelectedIndex = 0;
            UpdateBill();
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            dgvCurrentCart.Rows.Clear();
            UpdateBill();
        }

        string userName = "Deen";
        string userPhone = "01700000000";
        string userEmail = "deen@deenpharma.local";

        private void LoadProfile()
        {
            lblWelcomeName.Text = userName;
            txtProfName.Text = userName;
            txtProfPhone.Text = userPhone;
            txtProfEmail.Text = userEmail;
        }

        private void btnProfSave_Click(object sender, EventArgs e)
        {
            userName = txtProfName.Text.Trim();
            userPhone = txtProfPhone.Text.Trim();
            userEmail = txtProfEmail.Text.Trim();
            lblWelcomeName.Text = userName;
            MessageBox.Show("Saved.");
        }
    }
}
