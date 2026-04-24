using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BUMANGLAG_IT202WM_LABEXAM1_MIDTERM
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }

        private void fourJeePOSIncToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminPOSForm childForm = new AdminPOSForm();
            childForm.MdiParent = this;
            childForm.Show();
        }

        private void employeeRegistrationToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void fourJeePOSIncCashierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChildFormTemplate childForm = new ChildFormTemplate();
            childForm.MdiParent = this;
            childForm.Show();
        }

        private void fourJeePOSOrderingCashierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChildFormTemplate childForm = new ChildFormTemplate();
            childForm.MdiParent = this;
            childForm.Show();
        }

        private void simplePOSCashierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChildFormTemplate childForm = new ChildFormTemplate();
            childForm.MdiParent = this;
            childForm.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fourJeePOSOrderingAdminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OrderAdminForm childForm = new OrderAdminForm();
            childForm.MdiParent = this;
            childForm.Show();
        }

        private void userAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void userAccountPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserAccountForm childForm = new UserAccountForm();
            childForm.MdiParent = this;
            childForm.Show();
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }
    }
}