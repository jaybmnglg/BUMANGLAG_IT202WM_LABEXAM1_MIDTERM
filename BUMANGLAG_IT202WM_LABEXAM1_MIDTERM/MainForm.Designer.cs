namespace BUMANGLAG_IT202WM_LABEXAM1_MIDTERM
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.mainMenuStrip = new System.Windows.Forms.MenuStrip();
            this.pOSCashierMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.fourJeePOSIncCashierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fourJeePOSOrderingCashierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.simplePOSCashierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pOSAdminMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.fourJeePOSIncAdminToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fourJeePOSOrderingAdminToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userAccountMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.userAccountPageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeeInfoMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.employeeRegistrationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.salesReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeesReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.windowMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.tileVerticalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileHorizontalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cascadeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mainToolStrip = new System.Windows.Forms.ToolStrip();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mainMenuStrip.SuspendLayout();
            this.SuspendLayout();

            // mainMenuStrip
            this.mainMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pOSCashierMenu,
            this.pOSAdminMenu,
            this.userAccountMenu,
            this.payrollMenu,
            this.employeeInfoMenu,
            this.reportsMenu,
            this.windowMenu});
            this.mainMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.mainMenuStrip.Name = "mainMenuStrip";
            this.mainMenuStrip.Size = new System.Drawing.Size(800, 24);
            this.mainMenuStrip.TabIndex = 0;
            this.mainMenuStrip.Text = "menuStrip1";

            // pOSCashierMenu
            this.pOSCashierMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fourJeePOSIncCashierToolStripMenuItem,
            this.fourJeePOSOrderingCashierToolStripMenuItem,
            this.simplePOSCashierToolStripMenuItem,
            this.logoutToolStripMenuItem});
            this.pOSCashierMenu.Name = "pOSCashierMenu";
            this.pOSCashierMenu.Size = new System.Drawing.Size(86, 20);
            this.pOSCashierMenu.Text = "POS Cashier";

            // fourJeePOSIncCashierToolStripMenuItem
            this.fourJeePOSIncCashierToolStripMenuItem.Name = "fourJeePOSIncCashierToolStripMenuItem";
            this.fourJeePOSIncCashierToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.fourJeePOSIncCashierToolStripMenuItem.Text = "4Jee POS Inc.";
            this.fourJeePOSIncCashierToolStripMenuItem.Click += new System.EventHandler(this.fourJeePOSIncCashierToolStripMenuItem_Click);

            // fourJeePOSOrderingCashierToolStripMenuItem
            this.fourJeePOSOrderingCashierToolStripMenuItem.Name = "fourJeePOSOrderingCashierToolStripMenuItem";
            this.fourJeePOSOrderingCashierToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.fourJeePOSOrderingCashierToolStripMenuItem.Text = "4Jee POS Ordering";
            this.fourJeePOSOrderingCashierToolStripMenuItem.Click += new System.EventHandler(this.fourJeePOSOrderingCashierToolStripMenuItem_Click);

            // simplePOSCashierToolStripMenuItem
            this.simplePOSCashierToolStripMenuItem.Name = "simplePOSCashierToolStripMenuItem";
            this.simplePOSCashierToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.simplePOSCashierToolStripMenuItem.Text = "Simple POS";
            this.simplePOSCashierToolStripMenuItem.Click += new System.EventHandler(this.simplePOSCashierToolStripMenuItem_Click);

            // logoutToolStripMenuItem
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);

            // pOSAdminMenu
            this.pOSAdminMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fourJeePOSIncAdminToolStripMenuItem,
            this.fourJeePOSOrderingAdminToolStripMenuItem});
            this.pOSAdminMenu.Name = "pOSAdminMenu";
            this.pOSAdminMenu.Size = new System.Drawing.Size(120, 20);
            this.pOSAdminMenu.Text = "POS Administrator";

            // fourJeePOSIncAdminToolStripMenuItem
            this.fourJeePOSIncAdminToolStripMenuItem.Name = "fourJeePOSIncAdminToolStripMenuItem";
            this.fourJeePOSIncAdminToolStripMenuItem.Size = new System.Drawing.Size(171, 22);
            this.fourJeePOSIncAdminToolStripMenuItem.Text = "4Jee POS Inc.";
            this.fourJeePOSIncAdminToolStripMenuItem.Click += new System.EventHandler(this.fourJeePOSIncToolStripMenuItem_Click);

            // fourJeePOSOrderingAdminToolStripMenuItem
            this.fourJeePOSOrderingAdminToolStripMenuItem.Name = "fourJeePOSOrderingAdminToolStripMenuItem";
            this.fourJeePOSOrderingAdminToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.fourJeePOSOrderingAdminToolStripMenuItem.Text = "4Jee POS Ordering";
            this.fourJeePOSOrderingAdminToolStripMenuItem.Click += new System.EventHandler(this.fourJeePOSOrderingAdminToolStripMenuItem_Click);

            // userAccountMenu
            this.userAccountMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.userAccountPageToolStripMenuItem});
            this.userAccountMenu.Name = "userAccountMenu";
            this.userAccountMenu.Size = new System.Drawing.Size(90, 20);
            this.userAccountMenu.Text = "User Account";
            this.userAccountMenu.Click += new System.EventHandler(this.userAccountToolStripMenuItem_Click);

            // userAccountPageToolStripMenuItem
            this.userAccountPageToolStripMenuItem.Name = "userAccountPageToolStripMenuItem";
            this.userAccountPageToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.userAccountPageToolStripMenuItem.Text = "User Account Page";
            this.userAccountPageToolStripMenuItem.Click += new System.EventHandler(this.userAccountPageToolStripMenuItem_Click);

            // payrollMenu
            this.payrollMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.payrollApplicationToolStripMenuItem});
            this.payrollMenu.Name = "payrollMenu";
            this.payrollMenu.Size = new System.Drawing.Size(55, 20);
            this.payrollMenu.Text = "Payroll";

            // payrollApplicationToolStripMenuItem
            this.payrollApplicationToolStripMenuItem.Name = "payrollApplicationToolStripMenuItem";
            this.payrollApplicationToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.payrollApplicationToolStripMenuItem.Text = "Payroll Application";

            // employeeInfoMenu
            this.employeeInfoMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.employeeRegistrationToolStripMenuItem});
            this.employeeInfoMenu.Name = "employeeInfoMenu";
            this.employeeInfoMenu.Size = new System.Drawing.Size(137, 20);
            this.employeeInfoMenu.Text = "Employee Information";

            // employeeRegistrationToolStripMenuItem
            this.employeeRegistrationToolStripMenuItem.Name = "employeeRegistrationToolStripMenuItem";
            this.employeeRegistrationToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.employeeRegistrationToolStripMenuItem.Text = "Employee Registration Page";
            this.employeeRegistrationToolStripMenuItem.Click += new System.EventHandler(this.employeeRegistrationToolStripMenuItem_Click);

            // reportsMenu
            this.reportsMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salesReportsToolStripMenuItem,
            this.productReportsToolStripMenuItem,
            this.employeesReportsToolStripMenuItem,
            this.payrollReportsToolStripMenuItem});
            this.reportsMenu.Name = "reportsMenu";
            this.reportsMenu.Size = new System.Drawing.Size(59, 20);
            this.reportsMenu.Text = "Reports";

            // salesReportsToolStripMenuItem
            this.salesReportsToolStripMenuItem.Name = "salesReportsToolStripMenuItem";
            this.salesReportsToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.salesReportsToolStripMenuItem.Text = "Sales Reports";

            // productReportsToolStripMenuItem
            this.productReportsToolStripMenuItem.Name = "productReportsToolStripMenuItem";
            this.productReportsToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.productReportsToolStripMenuItem.Text = "Product Reports";

            // employeesReportsToolStripMenuItem
            this.employeesReportsToolStripMenuItem.Name = "employeesReportsToolStripMenuItem";
            this.employeesReportsToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.employeesReportsToolStripMenuItem.Text = "Employees Reports";

            // payrollReportsToolStripMenuItem
            this.payrollReportsToolStripMenuItem.Name = "payrollReportsToolStripMenuItem";
            this.payrollReportsToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.payrollReportsToolStripMenuItem.Text = "Payroll Reports";

            // windowMenu
            this.windowMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tileVerticalToolStripMenuItem,
            this.tileHorizontalToolStripMenuItem,
            this.cascadeToolStripMenuItem});
            this.windowMenu.Name = "windowMenu";
            this.windowMenu.Size = new System.Drawing.Size(63, 20);
            this.windowMenu.Text = "Window";

            // tileVerticalToolStripMenuItem
            this.tileVerticalToolStripMenuItem.Name = "tileVerticalToolStripMenuItem";
            this.tileVerticalToolStripMenuItem.Size = new System.Drawing.Size(151, 22);
            this.tileVerticalToolStripMenuItem.Text = "Tile Vertical";
            this.tileVerticalToolStripMenuItem.Click += new System.EventHandler(this.tileVerticalToolStripMenuItem_Click);

            // tileHorizontalToolStripMenuItem
            this.tileHorizontalToolStripMenuItem.Name = "tileHorizontalToolStripMenuItem";
            this.tileHorizontalToolStripMenuItem.Size = new System.Drawing.Size(151, 22);
            this.tileHorizontalToolStripMenuItem.Text = "Tile Horizontal";
            this.tileHorizontalToolStripMenuItem.Click += new System.EventHandler(this.tileHorizontalToolStripMenuItem_Click);

            // cascadeToolStripMenuItem
            this.cascadeToolStripMenuItem.Name = "cascadeToolStripMenuItem";
            this.cascadeToolStripMenuItem.Size = new System.Drawing.Size(151, 22);
            this.cascadeToolStripMenuItem.Text = "Cascade";
            this.cascadeToolStripMenuItem.Click += new System.EventHandler(this.cascadeToolStripMenuItem_Click);

            // mainToolStrip
            this.mainToolStrip.Location = new System.Drawing.Point(0, 24);
            this.mainToolStrip.Name = "mainToolStrip";
            this.mainToolStrip.Size = new System.Drawing.Size(800, 25);
            this.mainToolStrip.TabIndex = 1;
            this.mainToolStrip.Text = "toolStrip1";

            // contextMenuStrip1
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.mainToolStrip);
            this.Controls.Add(this.mainMenuStrip);
            this.MainMenuStrip = this.mainMenuStrip;
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.mainMenuStrip.ResumeLayout(false);
            this.mainMenuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip mainMenuStrip;
        private System.Windows.Forms.ToolStrip mainToolStrip;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem pOSCashierMenu;
        private System.Windows.Forms.ToolStripMenuItem fourJeePOSIncCashierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fourJeePOSOrderingCashierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pOSAdminMenu;
        private System.Windows.Forms.ToolStripMenuItem userAccountMenu;
        private System.Windows.Forms.ToolStripMenuItem payrollMenu;
        private System.Windows.Forms.ToolStripMenuItem employeeInfoMenu;
        private System.Windows.Forms.ToolStripMenuItem reportsMenu;
        private System.Windows.Forms.ToolStripMenuItem windowMenu;
        private System.Windows.Forms.ToolStripMenuItem simplePOSCashierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fourJeePOSIncAdminToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fourJeePOSOrderingAdminToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userAccountPageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem payrollApplicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employeeRegistrationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salesReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employeesReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem payrollReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileVerticalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileHorizontalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cascadeToolStripMenuItem;
    }
}