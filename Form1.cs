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
    public partial class HospitalDashboard : Form
    {
        MdiLayout currentLayout = MdiLayout.Cascade;

        public HospitalDashboard()
        {
            InitializeComponent();
        }

        private void OpenChildForm(Form childForm)
        {
            foreach (Form openForm in this.MdiChildren)
            {
                if (openForm.GetType() == childForm.GetType())
                {
                    openForm.Activate();
                    openForm.WindowState = FormWindowState.Normal; 
                    return; 
                }
            }

            childForm.MdiParent = this;
            childForm.Show();

            this.LayoutMdi(currentLayout);
        }

        // MENUSTRIP

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void dailyPlannerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new NewPatient());
        }

        private void habitTrackerToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new NewDoctor());
        }

        private void notesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new NewBilling());
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // TOOLSTRIP

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            OpenChildForm(new NewPatient());
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            OpenChildForm(new NewDoctor());
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            OpenChildForm(new NewBilling());
        }

        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // LAYOUT

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentLayout = MdiLayout.Cascade;
            this.LayoutMdi(currentLayout);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentLayout = MdiLayout.TileHorizontal;
            this.LayoutMdi(currentLayout);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentLayout = MdiLayout.TileVertical;
            this.LayoutMdi(currentLayout);
        }

        // CONTEXT MENU

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void openPatientFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new NewPatient());
        }

        private void openDoctorFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new NewDoctor());
        }

        private void closeAllForrmsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }

        }

        // LAYOUT TOOL STRIP

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            currentLayout = MdiLayout.Cascade;
            this.LayoutMdi(currentLayout);
        }

        private void toolStripButton7_Click(object sender, EventArgs e)
        {
            currentLayout = MdiLayout.TileVertical;
            this.LayoutMdi(currentLayout);
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            currentLayout = MdiLayout.TileHorizontal;
            this.LayoutMdi(currentLayout);
        }
    }
}
