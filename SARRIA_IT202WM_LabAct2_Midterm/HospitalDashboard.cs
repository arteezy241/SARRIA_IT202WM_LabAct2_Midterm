using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SARRIA_IT202WM_LabAct2_Midterm.Forms;

namespace SARRIA_IT202WM_LabAct2_Midterm
{
    public partial class HospitalDashboard : Form
    {
        public int layoutIndex = 0;

        public HospitalDashboard()
        {
            InitializeComponent();
        }

        private void HospitalDashboard_Load(object sender, EventArgs e)
        {
            
        }

        // Helper method to load forms based on menu item and buttom clicks
        // Show patient form
        private void LoadPatientForm()
        {
            PatientForm pf = new PatientForm();
            pf.MdiParent = this;
            pf.Show();
        }

        // Show doctor form
        private void LoadDoctorForm()
        {
            DoctorForm df = new DoctorForm();
            df.MdiParent = this;
            df.Show();
        }

        // Show billing form
        private void LoadBillingForm()
        {
            BillingForm bf = new BillingForm();
            bf.MdiParent = this;
            bf.Show();
        }

        // Close all child forms
        private void CloseAllChildForms()
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }

        // ========== Tool strip buttons ==========
        private void patientFormButton_Click(object sender, EventArgs e)
        {
            LoadPatientForm();
        }

        private void doctorFormButton_Click(object sender, EventArgs e)
        {
            LoadDoctorForm();
        }

        private void billingFormButton_Click(object sender, EventArgs e)
        {
            LoadBillingForm();
        }

        private void arrangeWindowsButton_Click(object sender, EventArgs e)
        {
            layoutIndex += 1;

            switch (layoutIndex % 3)
            {
                case 0:
                    this.LayoutMdi(MdiLayout.Cascade);
                    break;
                case 1:
                    this.LayoutMdi(MdiLayout.TileHorizontal);
                    break;
                case 2:
                    this.LayoutMdi(MdiLayout.TileVertical);
                    break;
            }
        }

        // ========== Menu strip buttons ==========
        private void newPatientMenuItem_Click(object sender, EventArgs e)
        {
            LoadPatientForm();
        }

        private void newDoctorMenuItem_Click(object sender, EventArgs e)
        {
            LoadDoctorForm();
        }

        private void newBillingMenuItem_Click(object sender, EventArgs e)
        {
            LoadBillingForm();
        }

        private void exitMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void cascadeMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void closeAllWindowsMenuItem_Click(object sender, EventArgs e)
        {
            CloseAllChildForms();
        }

        // ========== Context menu strip buttons ==========
        private void openPatientFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadPatientForm();
        }

        private void openDoctorFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadDoctorForm();
        }

        private void openBillingFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadBillingForm();
        }

        private void closeAllWindowsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseAllChildForms();
        }
    }
}
