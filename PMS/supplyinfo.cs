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
    public partial class supplyinfo : Form
    {
        public supplyinfo()
        {
            InitializeComponent();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            admindashboard adb = new admindashboard();
            adb.Show();
            this.Hide();
        }
    }
}
