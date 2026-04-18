using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GANAC_IT202NS_ASSIGNMENT3_MIDTERM
{
    public partial class NewBilling : Form
    {
        public NewBilling()
        {
            InitializeComponent();

        }

        private void NewBilling_Load(object sender, EventArgs e)
        {
            statusbox.Items.Add("Active");
            statusbox.Items.Add("Paid");
            statusbox.Items.Add("Overdue");
        }
    }
}
