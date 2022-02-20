namespace RMSCore5
{
    partial class frmSalesReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSalesReport));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.txtAllInvoiceTotalByDate = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dataGridDate = new System.Windows.Forms.DataGridView();
            this.GroupBox2 = new System.Windows.Forms.GroupBox();
            this.btnGetDataDate = new System.Windows.Forms.Button();
            this.btnExportDate = new System.Windows.Forms.Button();
            this.btnResetDate = new System.Windows.Forms.Button();
            this.GroupBox1 = new System.Windows.Forms.GroupBox();
            this.dtpInvoiceDateTo = new System.Windows.Forms.DateTimePicker();
            this.dtpInvoiceDateFrom = new System.Windows.Forms.DateTimePicker();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.txtAllInvoiceTotalByMonth = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dataGridMonth = new System.Windows.Forms.DataGridView();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.btnGetDataMonth = new System.Windows.Forms.Button();
            this.btnExportMonth = new System.Windows.Forms.Button();
            this.btnResetMonth = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.cmbMonth = new System.Windows.Forms.ComboBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.groupBox9 = new System.Windows.Forms.GroupBox();
            this.txtAllInvoiceTotalByDateDayWaise = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.dataGridDateDayWise = new System.Windows.Forms.DataGridView();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnGetDataDateDayWise = new System.Windows.Forms.Button();
            this.btnExportDateDayWise = new System.Windows.Forms.Button();
            this.btnResetDateDayWise = new System.Windows.Forms.Button();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.dtpInvoiceDayWiseDateTo = new System.Windows.Forms.DateTimePicker();
            this.dtpInvoiceDayWiseDateFrom = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridDate)).BeginInit();
            this.GroupBox2.SuspendLayout();
            this.GroupBox1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridMonth)).BeginInit();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.groupBox9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridDateDayWise)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(0, 1);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1418, 794);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.Click += new System.EventHandler(this.tabControl1_Click);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBox7);
            this.tabPage1.Controls.Add(this.dataGridDate);
            this.tabPage1.Controls.Add(this.GroupBox2);
            this.tabPage1.Controls.Add(this.GroupBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 30);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1410, 760);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "By Bill Date";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.txtAllInvoiceTotalByDate);
            this.groupBox7.Controls.Add(this.label5);
            this.groupBox7.Location = new System.Drawing.Point(705, 6);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(265, 86);
            this.groupBox7.TabIndex = 23;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Total";
            // 
            // txtAllInvoiceTotalByDate
            // 
            this.txtAllInvoiceTotalByDate.Location = new System.Drawing.Point(127, 26);
            this.txtAllInvoiceTotalByDate.Name = "txtAllInvoiceTotalByDate";
            this.txtAllInvoiceTotalByDate.Size = new System.Drawing.Size(124, 28);
            this.txtAllInvoiceTotalByDate.TabIndex = 24;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label5.Location = new System.Drawing.Point(18, 31);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 23);
            this.label5.TabIndex = 22;
            this.label5.Text = "Amount";
            // 
            // dataGridDate
            // 
            this.dataGridDate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridDate.Location = new System.Drawing.Point(8, 110);
            this.dataGridDate.Name = "dataGridDate";
            this.dataGridDate.ReadOnly = true;
            this.dataGridDate.RowHeadersWidth = 51;
            this.dataGridDate.RowTemplate.Height = 29;
            this.dataGridDate.Size = new System.Drawing.Size(1396, 643);
            this.dataGridDate.TabIndex = 22;
            // 
            // GroupBox2
            // 
            this.GroupBox2.Controls.Add(this.btnGetDataDate);
            this.GroupBox2.Controls.Add(this.btnExportDate);
            this.GroupBox2.Controls.Add(this.btnResetDate);
            this.GroupBox2.Location = new System.Drawing.Point(359, 6);
            this.GroupBox2.Name = "GroupBox2";
            this.GroupBox2.Size = new System.Drawing.Size(331, 87);
            this.GroupBox2.TabIndex = 21;
            this.GroupBox2.TabStop = false;
            // 
            // btnGetDataDate
            // 
            this.btnGetDataDate.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnGetDataDate.Location = new System.Drawing.Point(18, 26);
            this.btnGetDataDate.Name = "btnGetDataDate";
            this.btnGetDataDate.Size = new System.Drawing.Size(94, 40);
            this.btnGetDataDate.TabIndex = 3;
            this.btnGetDataDate.Text = "&View";
            this.btnGetDataDate.UseVisualStyleBackColor = true;
            this.btnGetDataDate.Click += new System.EventHandler(this.btnGetDataDate_Click);
            // 
            // btnExportDate
            // 
            this.btnExportDate.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnExportDate.Location = new System.Drawing.Point(218, 26);
            this.btnExportDate.Name = "btnExportDate";
            this.btnExportDate.Size = new System.Drawing.Size(94, 40);
            this.btnExportDate.TabIndex = 2;
            this.btnExportDate.Text = "&Export";
            this.btnExportDate.UseVisualStyleBackColor = true;
            this.btnExportDate.Click += new System.EventHandler(this.btnExportDate_Click);
            // 
            // btnResetDate
            // 
            this.btnResetDate.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnResetDate.Location = new System.Drawing.Point(118, 26);
            this.btnResetDate.Name = "btnResetDate";
            this.btnResetDate.Size = new System.Drawing.Size(94, 40);
            this.btnResetDate.TabIndex = 1;
            this.btnResetDate.Text = "&Reset";
            this.btnResetDate.UseVisualStyleBackColor = true;
            this.btnResetDate.Click += new System.EventHandler(this.btnResetDate_Click);
            // 
            // GroupBox1
            // 
            this.GroupBox1.Controls.Add(this.dtpInvoiceDateTo);
            this.GroupBox1.Controls.Add(this.dtpInvoiceDateFrom);
            this.GroupBox1.Controls.Add(this.Label3);
            this.GroupBox1.Controls.Add(this.Label4);
            this.GroupBox1.Location = new System.Drawing.Point(8, 6);
            this.GroupBox1.Name = "GroupBox1";
            this.GroupBox1.Size = new System.Drawing.Size(331, 87);
            this.GroupBox1.TabIndex = 20;
            this.GroupBox1.TabStop = false;
            // 
            // dtpInvoiceDateTo
            // 
            this.dtpInvoiceDateTo.CustomFormat = "dd/MMM/yyyy";
            this.dtpInvoiceDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpInvoiceDateTo.Location = new System.Drawing.Point(190, 42);
            this.dtpInvoiceDateTo.Name = "dtpInvoiceDateTo";
            this.dtpInvoiceDateTo.Size = new System.Drawing.Size(120, 28);
            this.dtpInvoiceDateTo.TabIndex = 107;
            // 
            // dtpInvoiceDateFrom
            // 
            this.dtpInvoiceDateFrom.CustomFormat = "dd/MMM/yyyy";
            this.dtpInvoiceDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpInvoiceDateFrom.Location = new System.Drawing.Point(24, 42);
            this.dtpInvoiceDateFrom.Name = "dtpInvoiceDateFrom";
            this.dtpInvoiceDateFrom.Size = new System.Drawing.Size(120, 28);
            this.dtpInvoiceDateFrom.TabIndex = 106;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.Label3.Location = new System.Drawing.Point(20, 18);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(60, 26);
            this.Label3.TabIndex = 9;
            this.Label3.Text = "From";
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.Label4.Location = new System.Drawing.Point(186, 18);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(36, 26);
            this.Label4.TabIndex = 10;
            this.Label4.Text = "To";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.groupBox8);
            this.tabPage2.Controls.Add(this.dataGridMonth);
            this.tabPage2.Controls.Add(this.groupBox5);
            this.tabPage2.Controls.Add(this.groupBox4);
            this.tabPage2.Location = new System.Drawing.Point(4, 30);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1410, 760);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "By Month";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.txtAllInvoiceTotalByMonth);
            this.groupBox8.Controls.Add(this.label6);
            this.groupBox8.Location = new System.Drawing.Point(705, 6);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(265, 86);
            this.groupBox8.TabIndex = 26;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "Total";
            // 
            // txtAllInvoiceTotalByMonth
            // 
            this.txtAllInvoiceTotalByMonth.Location = new System.Drawing.Point(127, 26);
            this.txtAllInvoiceTotalByMonth.Name = "txtAllInvoiceTotalByMonth";
            this.txtAllInvoiceTotalByMonth.Size = new System.Drawing.Size(124, 28);
            this.txtAllInvoiceTotalByMonth.TabIndex = 24;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label6.Location = new System.Drawing.Point(18, 31);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 23);
            this.label6.TabIndex = 22;
            this.label6.Text = "Amount";
            // 
            // dataGridMonth
            // 
            this.dataGridMonth.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridMonth.Location = new System.Drawing.Point(8, 110);
            this.dataGridMonth.Name = "dataGridMonth";
            this.dataGridMonth.ReadOnly = true;
            this.dataGridMonth.RowHeadersWidth = 51;
            this.dataGridMonth.RowTemplate.Height = 29;
            this.dataGridMonth.Size = new System.Drawing.Size(1396, 643);
            this.dataGridMonth.TabIndex = 25;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.btnGetDataMonth);
            this.groupBox5.Controls.Add(this.btnExportMonth);
            this.groupBox5.Controls.Add(this.btnResetMonth);
            this.groupBox5.Location = new System.Drawing.Point(359, 6);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(331, 87);
            this.groupBox5.TabIndex = 24;
            this.groupBox5.TabStop = false;
            // 
            // btnGetDataMonth
            // 
            this.btnGetDataMonth.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnGetDataMonth.Location = new System.Drawing.Point(18, 26);
            this.btnGetDataMonth.Name = "btnGetDataMonth";
            this.btnGetDataMonth.Size = new System.Drawing.Size(94, 40);
            this.btnGetDataMonth.TabIndex = 3;
            this.btnGetDataMonth.Text = "&View";
            this.btnGetDataMonth.UseVisualStyleBackColor = true;
            this.btnGetDataMonth.Click += new System.EventHandler(this.btnGetDataMonth_Click);
            // 
            // btnExportMonth
            // 
            this.btnExportMonth.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnExportMonth.Location = new System.Drawing.Point(218, 26);
            this.btnExportMonth.Name = "btnExportMonth";
            this.btnExportMonth.Size = new System.Drawing.Size(94, 40);
            this.btnExportMonth.TabIndex = 2;
            this.btnExportMonth.Text = "&Export";
            this.btnExportMonth.UseVisualStyleBackColor = true;
            this.btnExportMonth.Click += new System.EventHandler(this.btnExportMonth_Click);
            // 
            // btnResetMonth
            // 
            this.btnResetMonth.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnResetMonth.Location = new System.Drawing.Point(118, 26);
            this.btnResetMonth.Name = "btnResetMonth";
            this.btnResetMonth.Size = new System.Drawing.Size(94, 40);
            this.btnResetMonth.TabIndex = 1;
            this.btnResetMonth.Text = "&Reset";
            this.btnResetMonth.UseVisualStyleBackColor = true;
            this.btnResetMonth.Click += new System.EventHandler(this.btnResetMonth_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.cmbMonth);
            this.groupBox4.Location = new System.Drawing.Point(8, 6);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(331, 87);
            this.groupBox4.TabIndex = 22;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Month";
            // 
            // cmbMonth
            // 
            this.cmbMonth.FormattingEnabled = true;
            this.cmbMonth.Location = new System.Drawing.Point(15, 39);
            this.cmbMonth.Name = "cmbMonth";
            this.cmbMonth.Size = new System.Drawing.Size(204, 29);
            this.cmbMonth.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.groupBox9);
            this.tabPage3.Controls.Add(this.dataGridDateDayWise);
            this.tabPage3.Controls.Add(this.groupBox3);
            this.tabPage3.Controls.Add(this.groupBox6);
            this.tabPage3.Location = new System.Drawing.Point(4, 30);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1410, 760);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "By Date (Day Wise)";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // groupBox9
            // 
            this.groupBox9.Controls.Add(this.txtAllInvoiceTotalByDateDayWaise);
            this.groupBox9.Controls.Add(this.label7);
            this.groupBox9.Location = new System.Drawing.Point(705, 6);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Size = new System.Drawing.Size(265, 86);
            this.groupBox9.TabIndex = 26;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "Total";
            // 
            // txtAllInvoiceTotalByDateDayWaise
            // 
            this.txtAllInvoiceTotalByDateDayWaise.Location = new System.Drawing.Point(127, 26);
            this.txtAllInvoiceTotalByDateDayWaise.Name = "txtAllInvoiceTotalByDateDayWaise";
            this.txtAllInvoiceTotalByDateDayWaise.Size = new System.Drawing.Size(124, 28);
            this.txtAllInvoiceTotalByDateDayWaise.TabIndex = 24;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label7.Location = new System.Drawing.Point(18, 31);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(73, 23);
            this.label7.TabIndex = 22;
            this.label7.Text = "Amount";
            // 
            // dataGridDateDayWise
            // 
            this.dataGridDateDayWise.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridDateDayWise.Location = new System.Drawing.Point(7, 113);
            this.dataGridDateDayWise.Name = "dataGridDateDayWise";
            this.dataGridDateDayWise.ReadOnly = true;
            this.dataGridDateDayWise.RowHeadersWidth = 71;
            this.dataGridDateDayWise.RowTemplate.Height = 29;
            this.dataGridDateDayWise.Size = new System.Drawing.Size(682, 643);
            this.dataGridDateDayWise.TabIndex = 25;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnGetDataDateDayWise);
            this.groupBox3.Controls.Add(this.btnExportDateDayWise);
            this.groupBox3.Controls.Add(this.btnResetDateDayWise);
            this.groupBox3.Location = new System.Drawing.Point(359, 6);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(331, 87);
            this.groupBox3.TabIndex = 24;
            this.groupBox3.TabStop = false;
            // 
            // btnGetDataDateDayWise
            // 
            this.btnGetDataDateDayWise.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnGetDataDateDayWise.Location = new System.Drawing.Point(18, 26);
            this.btnGetDataDateDayWise.Name = "btnGetDataDateDayWise";
            this.btnGetDataDateDayWise.Size = new System.Drawing.Size(94, 40);
            this.btnGetDataDateDayWise.TabIndex = 3;
            this.btnGetDataDateDayWise.Text = "&View";
            this.btnGetDataDateDayWise.UseVisualStyleBackColor = true;
            this.btnGetDataDateDayWise.Click += new System.EventHandler(this.btnGetDataDateDayWise_Click);
            // 
            // btnExportDateDayWise
            // 
            this.btnExportDateDayWise.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnExportDateDayWise.Location = new System.Drawing.Point(218, 26);
            this.btnExportDateDayWise.Name = "btnExportDateDayWise";
            this.btnExportDateDayWise.Size = new System.Drawing.Size(94, 40);
            this.btnExportDateDayWise.TabIndex = 2;
            this.btnExportDateDayWise.Text = "&Export";
            this.btnExportDateDayWise.UseVisualStyleBackColor = true;
            this.btnExportDateDayWise.Click += new System.EventHandler(this.btnExportDateDayWise_Click);
            // 
            // btnResetDateDayWise
            // 
            this.btnResetDateDayWise.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnResetDateDayWise.Location = new System.Drawing.Point(118, 26);
            this.btnResetDateDayWise.Name = "btnResetDateDayWise";
            this.btnResetDateDayWise.Size = new System.Drawing.Size(94, 40);
            this.btnResetDateDayWise.TabIndex = 1;
            this.btnResetDateDayWise.Text = "&Reset";
            this.btnResetDateDayWise.UseVisualStyleBackColor = true;
            this.btnResetDateDayWise.Click += new System.EventHandler(this.btnResetDateDayWise_Click);
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.dtpInvoiceDayWiseDateTo);
            this.groupBox6.Controls.Add(this.dtpInvoiceDayWiseDateFrom);
            this.groupBox6.Controls.Add(this.label1);
            this.groupBox6.Controls.Add(this.label2);
            this.groupBox6.Location = new System.Drawing.Point(8, 6);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(331, 87);
            this.groupBox6.TabIndex = 23;
            this.groupBox6.TabStop = false;
            // 
            // dtpInvoiceDayWiseDateTo
            // 
            this.dtpInvoiceDayWiseDateTo.CustomFormat = "dd/MMM/yyyy";
            this.dtpInvoiceDayWiseDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpInvoiceDayWiseDateTo.Location = new System.Drawing.Point(190, 42);
            this.dtpInvoiceDayWiseDateTo.Name = "dtpInvoiceDayWiseDateTo";
            this.dtpInvoiceDayWiseDateTo.Size = new System.Drawing.Size(120, 28);
            this.dtpInvoiceDayWiseDateTo.TabIndex = 107;
            // 
            // dtpInvoiceDayWiseDateFrom
            // 
            this.dtpInvoiceDayWiseDateFrom.CustomFormat = "dd/MMM/yyyy";
            this.dtpInvoiceDayWiseDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpInvoiceDayWiseDateFrom.Location = new System.Drawing.Point(24, 42);
            this.dtpInvoiceDayWiseDateFrom.Name = "dtpInvoiceDayWiseDateFrom";
            this.dtpInvoiceDayWiseDateFrom.Size = new System.Drawing.Size(120, 28);
            this.dtpInvoiceDayWiseDateFrom.TabIndex = 106;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(20, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 26);
            this.label1.TabIndex = 9;
            this.label1.Text = "From";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(186, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 26);
            this.label2.TabIndex = 10;
            this.label2.Text = "To";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // frmSalesReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1417, 796);
            this.Controls.Add(this.tabControl1);
            this.Font = new System.Drawing.Font("Palatino Linotype", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.Name = "frmSalesReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sales Report";
            this.Load += new System.EventHandler(this.frmSalesReport_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridDate)).EndInit();
            this.GroupBox2.ResumeLayout(false);
            this.GroupBox1.ResumeLayout(false);
            this.GroupBox1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.groupBox8.ResumeLayout(false);
            this.groupBox8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridMonth)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.groupBox9.ResumeLayout(false);
            this.groupBox9.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridDateDayWise)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        //private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1;
        internal System.Windows.Forms.GroupBox GroupBox2;
        internal System.Windows.Forms.Button btnResetDate;
        internal System.Windows.Forms.GroupBox GroupBox1;
        internal System.Windows.Forms.DateTimePicker dtpInvoiceDateTo;
        internal System.Windows.Forms.DateTimePicker dtpInvoiceDateFrom;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.ComboBox cmbMonth;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.DataGridView dataGridDate;
        internal System.Windows.Forms.Button btnExportDate;
        internal System.Windows.Forms.Button btnGetDataDate;
        internal System.Windows.Forms.GroupBox groupBox5;
        internal System.Windows.Forms.Button btnGetDataMonth;
        internal System.Windows.Forms.Button btnExportMonth;
        internal System.Windows.Forms.Button btnResetMonth;
        private System.Windows.Forms.DataGridView dataGridMonth;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dataGridDateDayWise;
        internal System.Windows.Forms.GroupBox groupBox3;
        internal System.Windows.Forms.Button btnGetDataDateDayWise;
        internal System.Windows.Forms.Button btnExportDateDayWise;
        internal System.Windows.Forms.Button btnResetDateDayWise;
        internal System.Windows.Forms.GroupBox groupBox6;
        internal System.Windows.Forms.DateTimePicker dtpInvoiceDayWiseDateTo;
        internal System.Windows.Forms.DateTimePicker dtpInvoiceDayWiseDateFrom;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.GroupBox groupBox7;
        internal System.Windows.Forms.TextBox txtAllInvoiceTotalByDate;
        internal System.Windows.Forms.Label label5;
        internal System.Windows.Forms.GroupBox groupBox8;
        internal System.Windows.Forms.TextBox txtAllInvoiceTotalByMonth;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.GroupBox groupBox9;
        internal System.Windows.Forms.TextBox txtAllInvoiceTotalByDateDayWaise;
        internal System.Windows.Forms.Label label7;
    }
}