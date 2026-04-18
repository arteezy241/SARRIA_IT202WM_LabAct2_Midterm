namespace SARRIA_IT202WM_LabAct2_Midterm
{
    partial class HospitalDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newPatientMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newDoctorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newBillingMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.windowCascadeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cascadeMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileHorizontalMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileVerticalMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeAllWindowsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.openPatientFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openDoctorFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openBillingFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeAllWindowsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.patientFormButton = new System.Windows.Forms.ToolStripButton();
            this.doctorFormButton = new System.Windows.Forms.ToolStripButton();
            this.billingFormButton = new System.Windows.Forms.ToolStripButton();
            this.arrangeWindowsButton = new System.Windows.Forms.ToolStripButton();
            this.menuStrip.SuspendLayout();
            this.contextMenuStrip.SuspendLayout();
            this.toolStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.windowCascadeToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(882, 28);
            this.menuStrip.TabIndex = 1;
            this.menuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newPatientMenuItem,
            this.newDoctorMenuItem,
            this.newBillingMenuItem,
            this.exitMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(46, 24);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // newPatientMenuItem
            // 
            this.newPatientMenuItem.Name = "newPatientMenuItem";
            this.newPatientMenuItem.Size = new System.Drawing.Size(172, 26);
            this.newPatientMenuItem.Text = "New Patient";
            this.newPatientMenuItem.Click += new System.EventHandler(this.newPatientMenuItem_Click);
            // 
            // newDoctorMenuItem
            // 
            this.newDoctorMenuItem.Name = "newDoctorMenuItem";
            this.newDoctorMenuItem.Size = new System.Drawing.Size(172, 26);
            this.newDoctorMenuItem.Text = "New Doctor";
            this.newDoctorMenuItem.Click += new System.EventHandler(this.newDoctorMenuItem_Click);
            // 
            // newBillingMenuItem
            // 
            this.newBillingMenuItem.Name = "newBillingMenuItem";
            this.newBillingMenuItem.Size = new System.Drawing.Size(172, 26);
            this.newBillingMenuItem.Text = "New Billing";
            this.newBillingMenuItem.Click += new System.EventHandler(this.newBillingMenuItem_Click);
            // 
            // exitMenuItem
            // 
            this.exitMenuItem.Name = "exitMenuItem";
            this.exitMenuItem.Size = new System.Drawing.Size(172, 26);
            this.exitMenuItem.Text = "Exit";
            this.exitMenuItem.Click += new System.EventHandler(this.exitMenuItem_Click);
            // 
            // windowCascadeToolStripMenuItem
            // 
            this.windowCascadeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cascadeMenuItem,
            this.tileHorizontalMenuItem,
            this.tileVerticalMenuItem,
            this.closeAllWindowsMenuItem});
            this.windowCascadeToolStripMenuItem.Name = "windowCascadeToolStripMenuItem";
            this.windowCascadeToolStripMenuItem.Size = new System.Drawing.Size(78, 24);
            this.windowCascadeToolStripMenuItem.Text = "Window";
            // 
            // cascadeMenuItem
            // 
            this.cascadeMenuItem.Name = "cascadeMenuItem";
            this.cascadeMenuItem.Size = new System.Drawing.Size(215, 26);
            this.cascadeMenuItem.Text = "Cascade";
            this.cascadeMenuItem.Click += new System.EventHandler(this.cascadeMenuItem_Click);
            // 
            // tileHorizontalMenuItem
            // 
            this.tileHorizontalMenuItem.Name = "tileHorizontalMenuItem";
            this.tileHorizontalMenuItem.Size = new System.Drawing.Size(215, 26);
            this.tileHorizontalMenuItem.Text = "Tile Horizontal";
            this.tileHorizontalMenuItem.Click += new System.EventHandler(this.tileHorizontalMenuItem_Click);
            // 
            // tileVerticalMenuItem
            // 
            this.tileVerticalMenuItem.Name = "tileVerticalMenuItem";
            this.tileVerticalMenuItem.Size = new System.Drawing.Size(215, 26);
            this.tileVerticalMenuItem.Text = "Tile Vertical";
            this.tileVerticalMenuItem.Click += new System.EventHandler(this.tileVerticalMenuItem_Click);
            // 
            // closeAllWindowsMenuItem
            // 
            this.closeAllWindowsMenuItem.Name = "closeAllWindowsMenuItem";
            this.closeAllWindowsMenuItem.Size = new System.Drawing.Size(215, 26);
            this.closeAllWindowsMenuItem.Text = "Close All Windows";
            this.closeAllWindowsMenuItem.Click += new System.EventHandler(this.closeAllWindowsMenuItem_Click);
            // 
            // contextMenuStrip
            // 
            this.contextMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openPatientFormToolStripMenuItem,
            this.openDoctorFormToolStripMenuItem,
            this.openBillingFormToolStripMenuItem,
            this.closeAllWindowsToolStripMenuItem});
            this.contextMenuStrip.Name = "contextMenuStrip";
            this.contextMenuStrip.Size = new System.Drawing.Size(203, 100);
            // 
            // openPatientFormToolStripMenuItem
            // 
            this.openPatientFormToolStripMenuItem.Name = "openPatientFormToolStripMenuItem";
            this.openPatientFormToolStripMenuItem.Size = new System.Drawing.Size(202, 24);
            this.openPatientFormToolStripMenuItem.Text = "Open Patient Form";
            this.openPatientFormToolStripMenuItem.Click += new System.EventHandler(this.openPatientFormToolStripMenuItem_Click);
            // 
            // openDoctorFormToolStripMenuItem
            // 
            this.openDoctorFormToolStripMenuItem.Name = "openDoctorFormToolStripMenuItem";
            this.openDoctorFormToolStripMenuItem.Size = new System.Drawing.Size(202, 24);
            this.openDoctorFormToolStripMenuItem.Text = "Open Doctor Form";
            this.openDoctorFormToolStripMenuItem.Click += new System.EventHandler(this.openDoctorFormToolStripMenuItem_Click);
            // 
            // openBillingFormToolStripMenuItem
            // 
            this.openBillingFormToolStripMenuItem.Name = "openBillingFormToolStripMenuItem";
            this.openBillingFormToolStripMenuItem.Size = new System.Drawing.Size(202, 24);
            this.openBillingFormToolStripMenuItem.Text = "Open Billing Form";
            this.openBillingFormToolStripMenuItem.Click += new System.EventHandler(this.openBillingFormToolStripMenuItem_Click);
            // 
            // closeAllWindowsToolStripMenuItem
            // 
            this.closeAllWindowsToolStripMenuItem.Name = "closeAllWindowsToolStripMenuItem";
            this.closeAllWindowsToolStripMenuItem.Size = new System.Drawing.Size(202, 24);
            this.closeAllWindowsToolStripMenuItem.Text = "Close All Windows";
            this.closeAllWindowsToolStripMenuItem.Click += new System.EventHandler(this.closeAllWindowsToolStripMenuItem_Click);
            // 
            // toolStrip
            // 
            this.toolStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.patientFormButton,
            this.doctorFormButton,
            this.billingFormButton,
            this.arrangeWindowsButton});
            this.toolStrip.Location = new System.Drawing.Point(0, 28);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(882, 27);
            this.toolStrip.TabIndex = 3;
            this.toolStrip.Text = "toolStrip1";
            // 
            // patientFormButton
            // 
            this.patientFormButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.patientFormButton.Image = global::SARRIA_IT202WM_LabAct2_Midterm.Properties.Resources.patient1;
            this.patientFormButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.patientFormButton.Name = "patientFormButton";
            this.patientFormButton.Size = new System.Drawing.Size(29, 24);
            this.patientFormButton.Text = "patientFormButton";
            this.patientFormButton.Click += new System.EventHandler(this.patientFormButton_Click);
            // 
            // doctorFormButton
            // 
            this.doctorFormButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.doctorFormButton.Image = global::SARRIA_IT202WM_LabAct2_Midterm.Properties.Resources.doctor;
            this.doctorFormButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.doctorFormButton.Name = "doctorFormButton";
            this.doctorFormButton.Size = new System.Drawing.Size(29, 24);
            this.doctorFormButton.Text = "doctorFormButton";
            this.doctorFormButton.Click += new System.EventHandler(this.doctorFormButton_Click);
            // 
            // billingFormButton
            // 
            this.billingFormButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.billingFormButton.Image = global::SARRIA_IT202WM_LabAct2_Midterm.Properties.Resources.billing;
            this.billingFormButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.billingFormButton.Name = "billingFormButton";
            this.billingFormButton.Size = new System.Drawing.Size(29, 24);
            this.billingFormButton.Text = "billingFormButton";
            this.billingFormButton.Click += new System.EventHandler(this.billingFormButton_Click);
            // 
            // arrangeWindowsButton
            // 
            this.arrangeWindowsButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.arrangeWindowsButton.Image = global::SARRIA_IT202WM_LabAct2_Midterm.Properties.Resources.layout;
            this.arrangeWindowsButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.arrangeWindowsButton.Name = "arrangeWindowsButton";
            this.arrangeWindowsButton.Size = new System.Drawing.Size(29, 24);
            this.arrangeWindowsButton.Text = "arrangeWindowsButton";
            this.arrangeWindowsButton.Click += new System.EventHandler(this.arrangeWindowsButton_Click);
            // 
            // HospitalDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(882, 553);
            this.ContextMenuStrip = this.contextMenuStrip;
            this.Controls.Add(this.toolStrip);
            this.Controls.Add(this.menuStrip);
            this.IsMdiContainer = true;
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "HospitalDashboard";
            this.Text = "Hospital Dashboard";
            this.Load += new System.EventHandler(this.HospitalDashboard_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.contextMenuStrip.ResumeLayout(false);
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem windowCascadeToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem newPatientMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newDoctorMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newBillingMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileHorizontalMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileVerticalMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openPatientFormToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openDoctorFormToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openBillingFormToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem closeAllWindowsToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton patientFormButton;
        private System.Windows.Forms.ToolStripButton doctorFormButton;
        private System.Windows.Forms.ToolStripButton billingFormButton;
        private System.Windows.Forms.ToolStripButton arrangeWindowsButton;
        private System.Windows.Forms.ToolStripMenuItem cascadeMenuItem;
        private System.Windows.Forms.ToolStripMenuItem closeAllWindowsMenuItem;
    }
}