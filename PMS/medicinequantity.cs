using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMS
{
    public partial class medicinequantity : Form
    {
        public medicinequantity()
        {
            InitializeComponent();
        }

        private void tbmname_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnback_Click(object sender, EventArgs e)
        {
            admindashboard h = new admindashboard();
            h.Show();
            this.Hide();
        }
    }
}
