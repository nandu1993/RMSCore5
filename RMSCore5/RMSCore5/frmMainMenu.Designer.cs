using System.Windows.Forms;

namespace RMSCore5
{
    partial class frmMainMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainMenu));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.masterEntryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.restaurantInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.currencyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.categoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.printerSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.offersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.registrationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loginDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.customerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.profileEntryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.billingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ParcelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.customersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.billingInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.calculatorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.notepadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.wordpadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mSWordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.taskManagerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.backUpDBToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.StatusStrip1 = new System.Windows.Forms.StatusStrip();
            this.ToolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.ToolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.ToolStripStatusLabel4 = new System.Windows.Forms.ToolStripStatusLabel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btn16 = new System.Windows.Forms.Button();
            this.btn11 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn20 = new System.Windows.Forms.Button();
            this.btn19 = new System.Windows.Forms.Button();
            this.btn15 = new System.Windows.Forms.Button();
            this.btn18 = new System.Windows.Forms.Button();
            this.btn14 = new System.Windows.Forms.Button();
            this.btn10 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btn17 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn12 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn21 = new System.Windows.Forms.Button();
            this.btn22 = new System.Windows.Forms.Button();
            this.btn24 = new System.Windows.Forms.Button();
            this.btn23 = new System.Windows.Forms.Button();
            this.btn27 = new System.Windows.Forms.Button();
            this.btn26 = new System.Windows.Forms.Button();
            this.btn25 = new System.Windows.Forms.Button();
            this.btn29 = new System.Windows.Forms.Button();
            this.btn28 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Label13 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.StatusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.masterEntryToolStripMenuItem,
            this.usersToolStripMenuItem,
            this.customerToolStripMenuItem,
            this.billingToolStripMenuItem,
            this.ParcelToolStripMenuItem,
            this.reportsToolStripMenuItem,
            this.toolsToolStripMenuItem,
            this.aboutToolStripMenuItem,
            this.logoutToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(6, 3, 0, 3);
            this.menuStrip1.Size = new System.Drawing.Size(1627, 30);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // masterEntryToolStripMenuItem
            // 
            this.masterEntryToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.restaurantInfoToolStripMenuItem,
            this.currencyToolStripMenuItem,
            this.categoryToolStripMenuItem,
            this.productToolStripMenuItem,
            this.printerSettingsToolStripMenuItem,
            this.offersToolStripMenuItem});
            this.masterEntryToolStripMenuItem.Name = "masterEntryToolStripMenuItem";
            this.masterEntryToolStripMenuItem.Size = new System.Drawing.Size(105, 24);
            this.masterEntryToolStripMenuItem.Text = "Master Entry";
            // 
            // restaurantInfoToolStripMenuItem
            // 
            this.restaurantInfoToolStripMenuItem.Name = "restaurantInfoToolStripMenuItem";
            this.restaurantInfoToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt) 
            | System.Windows.Forms.Keys.R)));
            this.restaurantInfoToolStripMenuItem.Size = new System.Drawing.Size(272, 26);
            this.restaurantInfoToolStripMenuItem.Text = "Restaurant Info";
            this.restaurantInfoToolStripMenuItem.Click += new System.EventHandler(this.restaurantInfoToolStripMenuItem_Click);
            // 
            // currencyToolStripMenuItem
            // 
            this.currencyToolStripMenuItem.Name = "currencyToolStripMenuItem";
            this.currencyToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt) 
            | System.Windows.Forms.Keys.C)));
            this.currencyToolStripMenuItem.Size = new System.Drawing.Size(272, 26);
            this.currencyToolStripMenuItem.Text = "Currency";
            this.currencyToolStripMenuItem.Click += new System.EventHandler(this.currencyToolStripMenuItem_Click);
            // 
            // categoryToolStripMenuItem
            // 
            this.categoryToolStripMenuItem.Name = "categoryToolStripMenuItem";
            this.categoryToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.C)));
            this.categoryToolStripMenuItem.Size = new System.Drawing.Size(272, 26);
            this.categoryToolStripMenuItem.Text = "Category";
            this.categoryToolStripMenuItem.Click += new System.EventHandler(this.categoryToolStripMenuItem_Click);
            // 
            // productToolStripMenuItem
            // 
            this.productToolStripMenuItem.Name = "productToolStripMenuItem";
            this.productToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.P)));
            this.productToolStripMenuItem.Size = new System.Drawing.Size(272, 26);
            this.productToolStripMenuItem.Text = "Product";
            this.productToolStripMenuItem.Click += new System.EventHandler(this.productToolStripMenuItem_Click);
            // 
            // printerSettingsToolStripMenuItem
            // 
            this.printerSettingsToolStripMenuItem.Name = "printerSettingsToolStripMenuItem";
            this.printerSettingsToolStripMenuItem.Size = new System.Drawing.Size(272, 26);
            this.printerSettingsToolStripMenuItem.Text = "Printer Settings";
            this.printerSettingsToolStripMenuItem.Click += new System.EventHandler(this.printerSettingsToolStripMenuItem_Click);
            // 
            // offersToolStripMenuItem
            // 
            this.offersToolStripMenuItem.Name = "offersToolStripMenuItem";
            this.offersToolStripMenuItem.Size = new System.Drawing.Size(272, 26);
            this.offersToolStripMenuItem.Text = "Offers";
            this.offersToolStripMenuItem.Click += new System.EventHandler(this.offersToolStripMenuItem_Click);
            // 
            // usersToolStripMenuItem
            // 
            this.usersToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.registrationToolStripMenuItem,
            this.loginDetailsToolStripMenuItem});
            this.usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            this.usersToolStripMenuItem.Size = new System.Drawing.Size(58, 24);
            this.usersToolStripMenuItem.Text = "Users";
            // 
            // registrationToolStripMenuItem
            // 
            this.registrationToolStripMenuItem.Name = "registrationToolStripMenuItem";
            this.registrationToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.R)));
            this.registrationToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.registrationToolStripMenuItem.Text = "Registration";
            this.registrationToolStripMenuItem.Click += new System.EventHandler(this.registrationToolStripMenuItem_Click);
            // 
            // loginDetailsToolStripMenuItem
            // 
            this.loginDetailsToolStripMenuItem.Name = "loginDetailsToolStripMenuItem";
            this.loginDetailsToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.L)));
            this.loginDetailsToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.loginDetailsToolStripMenuItem.Text = "Login Details";
            this.loginDetailsToolStripMenuItem.Click += new System.EventHandler(this.loginDetailsToolStripMenuItem_Click);
            // 
            // customerToolStripMenuItem
            // 
            this.customerToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.profileEntryToolStripMenuItem});
            this.customerToolStripMenuItem.Name = "customerToolStripMenuItem";
            this.customerToolStripMenuItem.Size = new System.Drawing.Size(86, 24);
            this.customerToolStripMenuItem.Text = "Customer";
            // 
            // profileEntryToolStripMenuItem
            // 
            this.profileEntryToolStripMenuItem.Name = "profileEntryToolStripMenuItem";
            this.profileEntryToolStripMenuItem.Size = new System.Drawing.Size(172, 26);
            this.profileEntryToolStripMenuItem.Text = "Profile Entry";
            this.profileEntryToolStripMenuItem.Click += new System.EventHandler(this.profileEntryToolStripMenuItem_Click);
            // 
            // billingToolStripMenuItem
            // 
            this.billingToolStripMenuItem.Name = "billingToolStripMenuItem";
            this.billingToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.B)));
            this.billingToolStripMenuItem.Size = new System.Drawing.Size(65, 24);
            this.billingToolStripMenuItem.Text = "Billing";
            this.billingToolStripMenuItem.Visible = false;
            this.billingToolStripMenuItem.Click += new System.EventHandler(this.billingToolStripMenuItem_Click);
            // 
            // ParcelToolStripMenuItem
            // 
            this.ParcelToolStripMenuItem.Name = "ParcelToolStripMenuItem";
            this.ParcelToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.T)));
            this.ParcelToolStripMenuItem.Size = new System.Drawing.Size(88, 24);
            this.ParcelToolStripMenuItem.Text = "TakeAway";
            this.ParcelToolStripMenuItem.Click += new System.EventHandler(this.ParcelToolStripMenuItem_Click);
            // 
            // reportsToolStripMenuItem
            // 
            this.reportsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.customersToolStripMenuItem,
            this.salesToolStripMenuItem,
            this.billingInfoToolStripMenuItem});
            this.reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            this.reportsToolStripMenuItem.Size = new System.Drawing.Size(74, 24);
            this.reportsToolStripMenuItem.Text = "Reports";
            // 
            // customersToolStripMenuItem
            // 
            this.customersToolStripMenuItem.Name = "customersToolStripMenuItem";
            this.customersToolStripMenuItem.Size = new System.Drawing.Size(164, 26);
            this.customersToolStripMenuItem.Text = "Customers";
            this.customersToolStripMenuItem.Click += new System.EventHandler(this.customersToolStripMenuItem_Click);
            // 
            // salesToolStripMenuItem
            // 
            this.salesToolStripMenuItem.Name = "salesToolStripMenuItem";
            this.salesToolStripMenuItem.Size = new System.Drawing.Size(164, 26);
            this.salesToolStripMenuItem.Text = "Sales";
            this.salesToolStripMenuItem.Click += new System.EventHandler(this.salesToolStripMenuItem_Click);
            // 
            // billingInfoToolStripMenuItem
            // 
            this.billingInfoToolStripMenuItem.Name = "billingInfoToolStripMenuItem";
            this.billingInfoToolStripMenuItem.Size = new System.Drawing.Size(164, 26);
            this.billingInfoToolStripMenuItem.Text = "Billing Info";
            this.billingInfoToolStripMenuItem.Click += new System.EventHandler(this.billingInfoToolStripMenuItem_Click);
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.calculatorToolStripMenuItem,
            this.notepadToolStripMenuItem,
            this.wordpadToolStripMenuItem,
            this.mSWordToolStripMenuItem,
            this.taskManagerToolStripMenuItem,
            this.backUpDBToolStripMenuItem});
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(58, 24);
            this.toolsToolStripMenuItem.Text = "Tools";
            // 
            // calculatorToolStripMenuItem
            // 
            this.calculatorToolStripMenuItem.Name = "calculatorToolStripMenuItem";
            this.calculatorToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.calculatorToolStripMenuItem.Text = "Calculator";
            this.calculatorToolStripMenuItem.Click += new System.EventHandler(this.calculatorToolStripMenuItem_Click);
            // 
            // notepadToolStripMenuItem
            // 
            this.notepadToolStripMenuItem.Name = "notepadToolStripMenuItem";
            this.notepadToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.notepadToolStripMenuItem.Text = "Notepad";
            this.notepadToolStripMenuItem.Click += new System.EventHandler(this.notepadToolStripMenuItem_Click);
            // 
            // wordpadToolStripMenuItem
            // 
            this.wordpadToolStripMenuItem.Name = "wordpadToolStripMenuItem";
            this.wordpadToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.wordpadToolStripMenuItem.Text = "Wordpad";
            this.wordpadToolStripMenuItem.Click += new System.EventHandler(this.wordpadToolStripMenuItem_Click);
            // 
            // mSWordToolStripMenuItem
            // 
            this.mSWordToolStripMenuItem.Name = "mSWordToolStripMenuItem";
            this.mSWordToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.mSWordToolStripMenuItem.Text = "MS Word";
            this.mSWordToolStripMenuItem.Click += new System.EventHandler(this.mSWordToolStripMenuItem_Click);
            // 
            // taskManagerToolStripMenuItem
            // 
            this.taskManagerToolStripMenuItem.Name = "taskManagerToolStripMenuItem";
            this.taskManagerToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.taskManagerToolStripMenuItem.Text = "Task Manager";
            this.taskManagerToolStripMenuItem.Click += new System.EventHandler(this.taskManagerToolStripMenuItem_Click);
            // 
            // backUpDBToolStripMenuItem
            // 
            this.backUpDBToolStripMenuItem.Name = "backUpDBToolStripMenuItem";
            this.backUpDBToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.backUpDBToolStripMenuItem.Text = "BackUp DB";
            this.backUpDBToolStripMenuItem.Click += new System.EventHandler(this.backUpDBToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(64, 24);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(70, 24);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // StatusStrip1
            // 
            this.StatusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.StatusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripStatusLabel1,
            this.lblUser,
            this.ToolStripStatusLabel3,
            this.ToolStripStatusLabel4});
            this.StatusStrip1.Location = new System.Drawing.Point(0, 854);
            this.StatusStrip1.Name = "StatusStrip1";
            this.StatusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.StatusStrip1.Size = new System.Drawing.Size(1627, 27);
            this.StatusStrip1.TabIndex = 4;
            this.StatusStrip1.Text = "StatusStrip1";
            // 
            // ToolStripStatusLabel1
            // 
            this.ToolStripStatusLabel1.Font = new System.Drawing.Font("Palatino Linotype", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1";
            this.ToolStripStatusLabel1.Size = new System.Drawing.Size(108, 21);
            this.ToolStripStatusLabel1.Text = "Logged in As :";
            // 
            // lblUser
            // 
            this.lblUser.Font = new System.Drawing.Font("Palatino Linotype", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblUser.Image = ((System.Drawing.Image)(resources.GetObject("lblUser.Image")));
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(186, 21);
            this.lblUser.Text = "ToolStripStatusLabel2";
            // 
            // ToolStripStatusLabel3
            // 
            this.ToolStripStatusLabel3.Name = "ToolStripStatusLabel3";
            this.ToolStripStatusLabel3.Size = new System.Drawing.Size(1127, 21);
            this.ToolStripStatusLabel3.Spring = true;
            // 
            // ToolStripStatusLabel4
            // 
            this.ToolStripStatusLabel4.Font = new System.Drawing.Font("Palatino Linotype", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.ToolStripStatusLabel4.Image = ((System.Drawing.Image)(resources.GetObject("ToolStripStatusLabel4.Image")));
            this.ToolStripStatusLabel4.Name = "ToolStripStatusLabel4";
            this.ToolStripStatusLabel4.Size = new System.Drawing.Size(186, 21);
            this.ToolStripStatusLabel4.Text = "ToolStripStatusLabel4";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btn16
            // 
            this.btn16.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn16.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn16.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn16.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn16.Location = new System.Drawing.Point(3, 517);
            this.btn16.Margin = new System.Windows.Forms.Padding(5);
            this.btn16.Name = "btn16";
            this.btn16.Size = new System.Drawing.Size(180, 160);
            this.btn16.TabIndex = 16;
            this.btn16.Text = "16";
            this.btn16.UseVisualStyleBackColor = true;
            this.btn16.Click += new System.EventHandler(this.btn16_Click);
            // 
            // btn11
            // 
            this.btn11.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn11.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn11.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn11.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn11.Location = new System.Drawing.Point(570, 297);
            this.btn11.Margin = new System.Windows.Forms.Padding(5);
            this.btn11.Name = "btn11";
            this.btn11.Size = new System.Drawing.Size(180, 160);
            this.btn11.TabIndex = 11;
            this.btn11.Text = "11";
            this.btn11.UseVisualStyleBackColor = true;
            this.btn11.Click += new System.EventHandler(this.btn11_Click);
            // 
            // btn6
            // 
            this.btn6.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn6.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn6.Location = new System.Drawing.Point(950, 77);
            this.btn6.Margin = new System.Windows.Forms.Padding(5);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(180, 160);
            this.btn6.TabIndex = 6;
            this.btn6.Text = "6";
            this.btn6.UseVisualStyleBackColor = true;
            this.btn6.Click += new System.EventHandler(this.btn6_Click);
            // 
            // btn20
            // 
            this.btn20.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn20.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn20.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn20.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn20.Location = new System.Drawing.Point(760, 517);
            this.btn20.Margin = new System.Windows.Forms.Padding(5);
            this.btn20.Name = "btn20";
            this.btn20.Size = new System.Drawing.Size(180, 160);
            this.btn20.TabIndex = 20;
            this.btn20.Text = "20";
            this.btn20.UseVisualStyleBackColor = true;
            this.btn20.Click += new System.EventHandler(this.btn20_Click);
            // 
            // btn19
            // 
            this.btn19.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn19.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn19.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn19.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn19.Location = new System.Drawing.Point(570, 517);
            this.btn19.Margin = new System.Windows.Forms.Padding(5);
            this.btn19.Name = "btn19";
            this.btn19.Size = new System.Drawing.Size(180, 160);
            this.btn19.TabIndex = 19;
            this.btn19.Text = "19";
            this.btn19.UseVisualStyleBackColor = true;
            this.btn19.Click += new System.EventHandler(this.btn19_Click);
            // 
            // btn15
            // 
            this.btn15.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn15.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn15.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn15.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn15.Location = new System.Drawing.Point(1140, 297);
            this.btn15.Margin = new System.Windows.Forms.Padding(5);
            this.btn15.Name = "btn15";
            this.btn15.Size = new System.Drawing.Size(180, 160);
            this.btn15.TabIndex = 15;
            this.btn15.Text = "15";
            this.btn15.UseVisualStyleBackColor = true;
            this.btn15.Click += new System.EventHandler(this.btn15_Click);
            // 
            // btn18
            // 
            this.btn18.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn18.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn18.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn18.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn18.Location = new System.Drawing.Point(380, 517);
            this.btn18.Margin = new System.Windows.Forms.Padding(5);
            this.btn18.Name = "btn18";
            this.btn18.Size = new System.Drawing.Size(180, 160);
            this.btn18.TabIndex = 18;
            this.btn18.Text = "18";
            this.btn18.UseVisualStyleBackColor = true;
            this.btn18.Click += new System.EventHandler(this.btn18_Click);
            // 
            // btn14
            // 
            this.btn14.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn14.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn14.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn14.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn14.Location = new System.Drawing.Point(950, 297);
            this.btn14.Margin = new System.Windows.Forms.Padding(5);
            this.btn14.Name = "btn14";
            this.btn14.Size = new System.Drawing.Size(180, 160);
            this.btn14.TabIndex = 14;
            this.btn14.Text = "14";
            this.btn14.UseVisualStyleBackColor = true;
            this.btn14.Click += new System.EventHandler(this.btn14_Click);
            // 
            // btn10
            // 
            this.btn10.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn10.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn10.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn10.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn10.Location = new System.Drawing.Point(380, 297);
            this.btn10.Margin = new System.Windows.Forms.Padding(5);
            this.btn10.Name = "btn10";
            this.btn10.Size = new System.Drawing.Size(180, 160);
            this.btn10.TabIndex = 10;
            this.btn10.Text = "10";
            this.btn10.UseVisualStyleBackColor = true;
            this.btn10.Click += new System.EventHandler(this.btn10_Click);
            // 
            // btn9
            // 
            this.btn9.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn9.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn9.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn9.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn9.Location = new System.Drawing.Point(190, 297);
            this.btn9.Margin = new System.Windows.Forms.Padding(5);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(180, 160);
            this.btn9.TabIndex = 9;
            this.btn9.Text = "9";
            this.btn9.UseVisualStyleBackColor = true;
            this.btn9.Click += new System.EventHandler(this.btn9_Click);
            // 
            // btn17
            // 
            this.btn17.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn17.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn17.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn17.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn17.Location = new System.Drawing.Point(190, 517);
            this.btn17.Margin = new System.Windows.Forms.Padding(5);
            this.btn17.Name = "btn17";
            this.btn17.Size = new System.Drawing.Size(180, 160);
            this.btn17.TabIndex = 17;
            this.btn17.Text = "17";
            this.btn17.UseVisualStyleBackColor = true;
            this.btn17.Click += new System.EventHandler(this.btn17_Click);
            // 
            // btn8
            // 
            this.btn8.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn8.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn8.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn8.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn8.Location = new System.Drawing.Point(3, 297);
            this.btn8.Margin = new System.Windows.Forms.Padding(5);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(180, 160);
            this.btn8.TabIndex = 8;
            this.btn8.Text = "8";
            this.btn8.UseVisualStyleBackColor = true;
            this.btn8.Click += new System.EventHandler(this.btn8_Click);
            // 
            // btn5
            // 
            this.btn5.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn5.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn5.Location = new System.Drawing.Point(760, 77);
            this.btn5.Margin = new System.Windows.Forms.Padding(5);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(180, 160);
            this.btn5.TabIndex = 5;
            this.btn5.Text = "5";
            this.btn5.UseVisualStyleBackColor = true;
            this.btn5.Click += new System.EventHandler(this.btn5_Click);
            // 
            // btn12
            // 
            this.btn12.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn12.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn12.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn12.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn12.Location = new System.Drawing.Point(760, 297);
            this.btn12.Margin = new System.Windows.Forms.Padding(5);
            this.btn12.Name = "btn12";
            this.btn12.Size = new System.Drawing.Size(180, 160);
            this.btn12.TabIndex = 12;
            this.btn12.Text = "12";
            this.btn12.UseVisualStyleBackColor = true;
            this.btn12.Click += new System.EventHandler(this.btn12_Click);
            // 
            // btn4
            // 
            this.btn4.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn4.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn4.Location = new System.Drawing.Point(570, 77);
            this.btn4.Margin = new System.Windows.Forms.Padding(5);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(180, 160);
            this.btn4.TabIndex = 4;
            this.btn4.Text = "4";
            this.btn4.UseVisualStyleBackColor = true;
            this.btn4.Click += new System.EventHandler(this.btn4_Click);
            // 
            // btn7
            // 
            this.btn7.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn7.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn7.Location = new System.Drawing.Point(1140, 77);
            this.btn7.Margin = new System.Windows.Forms.Padding(5);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(180, 160);
            this.btn7.TabIndex = 7;
            this.btn7.Text = "7";
            this.btn7.UseVisualStyleBackColor = true;
            this.btn7.Click += new System.EventHandler(this.btn7_Click);
            // 
            // btn3
            // 
            this.btn3.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn3.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn3.Location = new System.Drawing.Point(380, 77);
            this.btn3.Margin = new System.Windows.Forms.Padding(5);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(180, 160);
            this.btn3.TabIndex = 3;
            this.btn3.Text = "3";
            this.btn3.UseVisualStyleBackColor = true;
            this.btn3.Click += new System.EventHandler(this.btn3_Click);
            // 
            // btn2
            // 
            this.btn2.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn2.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn2.Location = new System.Drawing.Point(190, 77);
            this.btn2.Margin = new System.Windows.Forms.Padding(5);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(180, 160);
            this.btn2.TabIndex = 2;
            this.btn2.Text = "2";
            this.btn2.UseVisualStyleBackColor = true;
            this.btn2.Click += new System.EventHandler(this.btn2_Click);
            // 
            // btn1
            // 
            this.btn1.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn1.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn1.Location = new System.Drawing.Point(3, 77);
            this.btn1.Margin = new System.Windows.Forms.Padding(5);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(180, 160);
            this.btn1.TabIndex = 1;
            this.btn1.Text = "1";
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            // 
            // btn21
            // 
            this.btn21.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn21.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn21.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn21.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn21.Location = new System.Drawing.Point(950, 517);
            this.btn21.Margin = new System.Windows.Forms.Padding(5);
            this.btn21.Name = "btn21";
            this.btn21.Size = new System.Drawing.Size(180, 160);
            this.btn21.TabIndex = 21;
            this.btn21.Text = "21";
            this.btn21.UseVisualStyleBackColor = true;
            this.btn21.Click += new System.EventHandler(this.btn21_Click);
            // 
            // btn22
            // 
            this.btn22.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn22.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn22.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn22.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn22.Location = new System.Drawing.Point(1140, 517);
            this.btn22.Margin = new System.Windows.Forms.Padding(5);
            this.btn22.Name = "btn22";
            this.btn22.Size = new System.Drawing.Size(180, 160);
            this.btn22.TabIndex = 22;
            this.btn22.Text = "22";
            this.btn22.UseVisualStyleBackColor = true;
            this.btn22.Click += new System.EventHandler(this.btn22_Click);
            // 
            // btn24
            // 
            this.btn24.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn24.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn24.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn24.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn24.Location = new System.Drawing.Point(190, 735);
            this.btn24.Margin = new System.Windows.Forms.Padding(5);
            this.btn24.Name = "btn24";
            this.btn24.Size = new System.Drawing.Size(180, 160);
            this.btn24.TabIndex = 24;
            this.btn24.Text = "24";
            this.btn24.UseVisualStyleBackColor = true;
            this.btn24.Click += new System.EventHandler(this.btn24_Click);
            // 
            // btn23
            // 
            this.btn23.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn23.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn23.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn23.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn23.Location = new System.Drawing.Point(3, 735);
            this.btn23.Margin = new System.Windows.Forms.Padding(5);
            this.btn23.Name = "btn23";
            this.btn23.Size = new System.Drawing.Size(180, 160);
            this.btn23.TabIndex = 23;
            this.btn23.Text = "23";
            this.btn23.UseVisualStyleBackColor = true;
            this.btn23.Click += new System.EventHandler(this.btn23_Click);
            // 
            // btn27
            // 
            this.btn27.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn27.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn27.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn27.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn27.Location = new System.Drawing.Point(760, 735);
            this.btn27.Margin = new System.Windows.Forms.Padding(5);
            this.btn27.Name = "btn27";
            this.btn27.Size = new System.Drawing.Size(180, 160);
            this.btn27.TabIndex = 27;
            this.btn27.Text = "27";
            this.btn27.UseVisualStyleBackColor = true;
            this.btn27.Click += new System.EventHandler(this.btn27_Click);
            // 
            // btn26
            // 
            this.btn26.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn26.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn26.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn26.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn26.Location = new System.Drawing.Point(570, 735);
            this.btn26.Margin = new System.Windows.Forms.Padding(5);
            this.btn26.Name = "btn26";
            this.btn26.Size = new System.Drawing.Size(180, 160);
            this.btn26.TabIndex = 26;
            this.btn26.Text = "26";
            this.btn26.UseVisualStyleBackColor = true;
            this.btn26.Click += new System.EventHandler(this.btn26_Click);
            // 
            // btn25
            // 
            this.btn25.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn25.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn25.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn25.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn25.Location = new System.Drawing.Point(380, 735);
            this.btn25.Margin = new System.Windows.Forms.Padding(5);
            this.btn25.Name = "btn25";
            this.btn25.Size = new System.Drawing.Size(180, 160);
            this.btn25.TabIndex = 25;
            this.btn25.Text = "25";
            this.btn25.UseVisualStyleBackColor = true;
            this.btn25.Click += new System.EventHandler(this.btn25_Click);
            // 
            // btn29
            // 
            this.btn29.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn29.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn29.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn29.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn29.Location = new System.Drawing.Point(1140, 735);
            this.btn29.Margin = new System.Windows.Forms.Padding(5);
            this.btn29.Name = "btn29";
            this.btn29.Size = new System.Drawing.Size(180, 160);
            this.btn29.TabIndex = 29;
            this.btn29.Text = "29";
            this.btn29.UseVisualStyleBackColor = true;
            this.btn29.Click += new System.EventHandler(this.btn29_Click);
            // 
            // btn28
            // 
            this.btn28.BackgroundImage = global::RMSCore5.Properties.Resources.table_icon;
            this.btn28.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn28.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn28.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn28.Location = new System.Drawing.Point(950, 735);
            this.btn28.Margin = new System.Windows.Forms.Padding(5);
            this.btn28.Name = "btn28";
            this.btn28.Size = new System.Drawing.Size(180, 160);
            this.btn28.TabIndex = 28;
            this.btn28.Text = "28";
            this.btn28.UseVisualStyleBackColor = true;
            this.btn28.Click += new System.EventHandler(this.btn28_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.GridColor = System.Drawing.SystemColors.Control;
            this.dataGridView1.Location = new System.Drawing.Point(1349, 77);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 20;
            this.dataGridView1.Size = new System.Drawing.Size(274, 827);
            this.dataGridView1.TabIndex = 30;
            this.dataGridView1.ColumnAdded += new System.Windows.Forms.DataGridViewColumnEventHandler(this.dataGridView1_ColumnAdded);
            this.dataGridView1.RowHeaderMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_RowHeaderMouseDoubleClick);
            this.dataGridView1.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dataGridView1_RowPostPaint);
            // 
            // Label13
            // 
            this.Label13.AutoSize = true;
            this.Label13.BackColor = System.Drawing.Color.PeachPuff;
            this.Label13.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.Label13.Location = new System.Drawing.Point(1353, 44);
            this.Label13.Name = "Label13";
            this.Label13.Size = new System.Drawing.Size(87, 27);
            this.Label13.TabIndex = 97;
            this.Label13.Text = "Bill Info";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1498, 41);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(86, 31);
            this.button1.TabIndex = 98;
            this.button1.Text = "Refresh";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmMainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::RMSCore5.Properties.Resources.Res_Banner;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1627, 881);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Label13);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btn28);
            this.Controls.Add(this.btn29);
            this.Controls.Add(this.btn25);
            this.Controls.Add(this.btn26);
            this.Controls.Add(this.btn27);
            this.Controls.Add(this.btn23);
            this.Controls.Add(this.btn24);
            this.Controls.Add(this.btn22);
            this.Controls.Add(this.btn21);
            this.Controls.Add(this.btn16);
            this.Controls.Add(this.btn11);
            this.Controls.Add(this.btn6);
            this.Controls.Add(this.btn20);
            this.Controls.Add(this.btn19);
            this.Controls.Add(this.btn15);
            this.Controls.Add(this.btn18);
            this.Controls.Add(this.btn14);
            this.Controls.Add(this.btn10);
            this.Controls.Add(this.btn9);
            this.Controls.Add(this.btn17);
            this.Controls.Add(this.btn8);
            this.Controls.Add(this.btn5);
            this.Controls.Add(this.btn12);
            this.Controls.Add(this.btn4);
            this.Controls.Add(this.btn7);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.StatusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "frmMainMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main Menu";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMainMenu_FormClosing);
            this.Load += new System.EventHandler(this.frmMainMenu_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.StatusStrip1.ResumeLayout(false);
            this.StatusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem masterEntryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem customerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem billingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        internal System.Windows.Forms.StatusStrip StatusStrip1;
        internal System.Windows.Forms.ToolStripStatusLabel ToolStripStatusLabel1;
        internal System.Windows.Forms.ToolStripStatusLabel lblUser;
        internal System.Windows.Forms.ToolStripStatusLabel ToolStripStatusLabel3;
        internal System.Windows.Forms.ToolStripStatusLabel ToolStripStatusLabel4;
        private System.Windows.Forms.ToolStripMenuItem categoryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem calculatorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem notepadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem wordpadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mSWordToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem taskManagerToolStripMenuItem;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolStripMenuItem usersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem registrationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loginDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem profileEntryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem customersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem restaurantInfoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem currencyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem backUpDBToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private ToolStripMenuItem ParcelToolStripMenuItem;
        private Button btn16;
        private Button btn11;
        private Button btn6;
        private Button btn20;
        private Button btn19;
        private Button btn15;
        private Button btn18;
        private Button btn14;
        private Button btn10;
        private Button btn9;
        private Button btn17;
        private Button btn8;
        private Button btn5;
        private Button btn12;
        private Button btn4;
        private Button btn7;
        private Button btn3;
        private Button btn2;
        private Button btn21;
        private Button btn22;
        private Button btn24;
        private Button btn23;
        private Button btn27;
        private Button btn26;
        private Button btn25;
        private Button btn29;
        private Button btn28;
        private ToolStripMenuItem printerSettingsToolStripMenuItem;
        private ToolStripMenuItem offersToolStripMenuItem;
        internal Button btn1;
        internal Label Label13;
        private ToolStripMenuItem billingInfoToolStripMenuItem;
        internal DataGridView dataGridView1;
        public Button button1;
    }
}