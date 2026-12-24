using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMS
{
    public partial class admindashboard : Form
    {
        public admindashboard()
        {
            InitializeComponent();
        }

        private void btnmquantity_Click(object sender, EventArgs e)
        {
            medicinequantity mq = new medicinequantity();
            mq.Show();
            this.Hide();
        }

        private void btnsupply_Click(object sender, EventArgs e)
        {
            supplyinfo si = new supplyinfo();
            si.Show();
            this.Hide();
        }

        private void btntrans_Click(object sender, EventArgs e)
        {
            Transaction t = new Transaction();
            t.Show();
            this.Hide();
        }

        private void btnuserlist_Click(object sender, EventArgs e)
        {
            userlist ul = new userlist();
            ul.Show();
            this.Hide();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            LogIn log = new LogIn();
            log.Show();
            this.Hide();
        }
    }
}
