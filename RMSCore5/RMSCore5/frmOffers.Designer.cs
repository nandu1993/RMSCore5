using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace RMSCore5
{
    [DesignerGenerated()]
    public partial class frmOffers : Form
    {

        // Form overrides dispose to clean up the component list.
        [DebuggerNonUserCode()]
        protected override void Dispose(bool disposing)
        {
            try
            {
                if (disposing && components is object)
                {
                    components.Dispose();
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        // Required by the Windows Form Designer
        private System.ComponentModel.IContainer components;

        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.  
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOffers));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.Label1 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.Panel3 = new System.Windows.Forms.Panel();
            this._btnDelete = new System.Windows.Forms.Button();
            this._btnUpdate = new System.Windows.Forms.Button();
            this._btnSave = new System.Windows.Forms.Button();
            this._btnNew = new System.Windows.Forms.Button();
            this.txtID = new System.Windows.Forms.TextBox();
            this.cmbOfferType = new System.Windows.Forms.ComboBox();
            this.Label3 = new System.Windows.Forms.Label();
            this._dgw = new System.Windows.Forms.DataGridView();
            this.OfferId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OfferType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OfferName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DiscountPer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ValidFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ValidTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chkIsActive = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtOfferName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.txtDiscountPer = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.Panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._dgw)).BeginInit();
            this.SuspendLayout();
            // 
            // Label1
            // 
            this.Label1.BackColor = System.Drawing.Color.LightSeaGreen;
            this.Label1.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.Label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Label1.Location = new System.Drawing.Point(0, 0);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(600, 29);
            this.Label1.TabIndex = 1;
            this.Label1.Text = "DineIn/Takeaway Offers";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.Label2.Location = new System.Drawing.Point(12, 41);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(88, 20);
            this.Label2.TabIndex = 2;
            this.Label2.Text = "Offer Type :";
            // 
            // Panel3
            // 
            this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Panel3.Controls.Add(this._btnDelete);
            this.Panel3.Controls.Add(this._btnUpdate);
            this.Panel3.Controls.Add(this._btnSave);
            this.Panel3.Controls.Add(this._btnNew);
            this.Panel3.Location = new System.Drawing.Point(15, 178);
            this.Panel3.Name = "Panel3";
            this.Panel3.Size = new System.Drawing.Size(469, 48);
            this.Panel3.TabIndex = 3;
            // 
            // _btnDelete
            // 
            this._btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this._btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("_btnDelete.Image")));
            this._btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._btnDelete.Location = new System.Drawing.Point(354, 4);
            this._btnDelete.Name = "_btnDelete";
            this._btnDelete.Size = new System.Drawing.Size(95, 37);
            this._btnDelete.TabIndex = 3;
            this._btnDelete.Text = "&Delete";
            this._btnDelete.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this._btnDelete.UseVisualStyleBackColor = true;
            this._btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // _btnUpdate
            // 
            this._btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this._btnUpdate.Image = ((System.Drawing.Image)(resources.GetObject("_btnUpdate.Image")));
            this._btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._btnUpdate.Location = new System.Drawing.Point(243, 4);
            this._btnUpdate.Name = "_btnUpdate";
            this._btnUpdate.Size = new System.Drawing.Size(95, 37);
            this._btnUpdate.TabIndex = 2;
            this._btnUpdate.Text = "&Update";
            this._btnUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this._btnUpdate.UseVisualStyleBackColor = true;
            this._btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // _btnSave
            // 
            this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this._btnSave.Image = ((System.Drawing.Image)(resources.GetObject("_btnSave.Image")));
            this._btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._btnSave.Location = new System.Drawing.Point(130, 4);
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(95, 37);
            this._btnSave.TabIndex = 1;
            this._btnSave.Text = "&Save";
            this._btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this._btnSave.UseVisualStyleBackColor = true;
            this._btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // _btnNew
            // 
            this._btnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this._btnNew.Image = global::RMSCore5.Properties.Resources.AddFile_32x32;
            this._btnNew.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._btnNew.Location = new System.Drawing.Point(17, 4);
            this._btnNew.Name = "_btnNew";
            this._btnNew.Size = new System.Drawing.Size(95, 37);
            this._btnNew.TabIndex = 0;
            this._btnNew.Text = "&New";
            this._btnNew.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this._btnNew.UseVisualStyleBackColor = true;
            this._btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(0, -1);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(21, 23);
            this.txtID.TabIndex = 4;
            this.txtID.Visible = false;
            // 
            // cmbOfferType
            // 
            this.cmbOfferType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOfferType.FormattingEnabled = true;
            this.cmbOfferType.Items.AddRange(new object[] {
            "DineIn",
            "TakeAway"});
            this.cmbOfferType.Location = new System.Drawing.Point(107, 41);
            this.cmbOfferType.Name = "cmbOfferType";
            this.cmbOfferType.Size = new System.Drawing.Size(145, 25);
            this.cmbOfferType.TabIndex = 0;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.Label3.Location = new System.Drawing.Point(12, 104);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(87, 20);
            this.Label3.TabIndex = 5;
            this.Label3.Text = "Valid From:";
            // 
            // _dgw
            // 
            this._dgw.AllowUserToAddRows = false;
            this._dgw.AllowUserToDeleteRows = false;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FloralWhite;
            this._dgw.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            this._dgw.BackgroundColor = System.Drawing.Color.White;
            this._dgw.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.Orange;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._dgw.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this._dgw.ColumnHeadersHeight = 40;
            this._dgw.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.OfferId,
            this.OfferType,
            this.OfferName,
            this.DiscountPer,
            this.ValidFrom,
            this.ValidTo,
            this.IsActive});
            this._dgw.Cursor = System.Windows.Forms.Cursors.Hand;
            this._dgw.EnableHeadersVisualStyles = false;
            this._dgw.GridColor = System.Drawing.Color.White;
            this._dgw.Location = new System.Drawing.Point(15, 232);
            this._dgw.MultiSelect = false;
            this._dgw.Name = "_dgw";
            this._dgw.ReadOnly = true;
            this._dgw.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.LightSeaGreen;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.Orange;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._dgw.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this._dgw.RowHeadersWidth = 25;
            this._dgw.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.MediumTurquoise;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            this._dgw.RowsDefaultCellStyle = dataGridViewCellStyle8;
            this._dgw.RowTemplate.Height = 18;
            this._dgw.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this._dgw.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._dgw.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._dgw.Size = new System.Drawing.Size(565, 100);
            this._dgw.TabIndex = 4;
            this._dgw.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgw_RowPostPaint);
            this._dgw.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dgw_MouseClick);
            // 
            // OfferId
            // 
            this.OfferId.HeaderText = "ID";
            this.OfferId.MinimumWidth = 6;
            this.OfferId.Name = "OfferId";
            this.OfferId.ReadOnly = true;
            this.OfferId.Visible = false;
            this.OfferId.Width = 125;
            // 
            // OfferType
            // 
            this.OfferType.FillWeight = 96.70051F;
            this.OfferType.HeaderText = "Offer Type";
            this.OfferType.MinimumWidth = 6;
            this.OfferType.Name = "OfferType";
            this.OfferType.ReadOnly = true;
            this.OfferType.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.OfferType.Width = 80;
            // 
            // OfferName
            // 
            this.OfferName.FillWeight = 96.70051F;
            this.OfferName.HeaderText = "Offer Name";
            this.OfferName.MinimumWidth = 6;
            this.OfferName.Name = "OfferName";
            this.OfferName.ReadOnly = true;
            this.OfferName.Width = 135;
            // 
            // DiscountPer
            // 
            this.DiscountPer.HeaderText = "Discount";
            this.DiscountPer.MinimumWidth = 6;
            this.DiscountPer.Name = "DiscountPer";
            this.DiscountPer.ReadOnly = true;
            this.DiscountPer.Width = 80;
            // 
            // ValidFrom
            // 
            this.ValidFrom.HeaderText = "Start";
            this.ValidFrom.MinimumWidth = 6;
            this.ValidFrom.Name = "ValidFrom";
            this.ValidFrom.ReadOnly = true;
            this.ValidFrom.Width = 95;
            // 
            // ValidTo
            // 
            this.ValidTo.HeaderText = "End";
            this.ValidTo.MinimumWidth = 6;
            this.ValidTo.Name = "ValidTo";
            this.ValidTo.ReadOnly = true;
            this.ValidTo.Width = 95;
            // 
            // IsActive
            // 
            this.IsActive.FillWeight = 106.599F;
            this.IsActive.HeaderText = "Active";
            this.IsActive.MinimumWidth = 6;
            this.IsActive.Name = "IsActive";
            this.IsActive.ReadOnly = true;
            this.IsActive.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.IsActive.Width = 52;
            // 
            // chkIsActive
            // 
            this.chkIsActive.AutoSize = true;
            this.chkIsActive.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.chkIsActive.Location = new System.Drawing.Point(107, 137);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new System.Drawing.Size(80, 23);
            this.chkIsActive.TabIndex = 2;
            this.chkIsActive.Text = "IsActive";
            this.chkIsActive.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(12, 71);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(93, 20);
            this.label4.TabIndex = 7;
            this.label4.Text = "Offer Name:";
            // 
            // txtOfferName
            // 
            this.txtOfferName.Location = new System.Drawing.Point(107, 72);
            this.txtOfferName.Name = "txtOfferName";
            this.txtOfferName.Size = new System.Drawing.Size(257, 23);
            this.txtOfferName.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label5.Location = new System.Drawing.Point(254, 104);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 20);
            this.label5.TabIndex = 10;
            this.label5.Text = "Valid To:";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Font = new System.Drawing.Font("Palatino Linotype", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(107, 104);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(125, 27);
            this.dtpFrom.TabIndex = 11;
            this.dtpFrom.CloseUp += new System.EventHandler(this.dateTimePicker_CloseUp);
            // 
            // dtpTo
            // 
            this.dtpTo.Font = new System.Drawing.Font("Palatino Linotype", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(327, 105);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(125, 26);
            this.dtpTo.TabIndex = 12;
            this.dtpTo.CloseUp += new System.EventHandler(this.dateTimePicker_CloseUp);
            // 
            // txtDiscountPer
            // 
            this.txtDiscountPer.Location = new System.Drawing.Point(327, 137);
            this.txtDiscountPer.Name = "txtDiscountPer";
            this.txtDiscountPer.Size = new System.Drawing.Size(125, 23);
            this.txtDiscountPer.TabIndex = 14;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label6.Location = new System.Drawing.Point(232, 136);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 20);
            this.label6.TabIndex = 13;
            this.label6.Text = "Discount %:";
            // 
            // frmOffers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(592, 341);
            this.Controls.Add(this.txtDiscountPer);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtOfferName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.chkIsActive);
            this.Controls.Add(this.cmbOfferType);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this._dgw);
            this.Controls.Add(this.Panel3);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.Label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmOffers";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Offers";
            this.Load += new System.EventHandler(this.frmSMSSetting_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmPrinterSetting_KeyDown);
            this.Panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._dgw)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        internal Label Label1;
        internal Label Label2;
        internal Panel Panel3;
        private Button _btnDelete;

        internal Button btnDelete
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _btnDelete;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_btnDelete != null)
                {
                    _btnDelete.Click -= btnDelete_Click;
                }

                _btnDelete = value;
                if (_btnDelete != null)
                {
                    _btnDelete.Click += btnDelete_Click;
                }
            }
        }

        private Button _btnUpdate;

        internal Button btnUpdate
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _btnUpdate;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_btnUpdate != null)
                {
                    _btnUpdate.Click -= btnUpdate_Click;
                }

                _btnUpdate = value;
                if (_btnUpdate != null)
                {
                    _btnUpdate.Click += btnUpdate_Click;
                }
            }
        }

        private Button _btnSave;

        internal Button btnSave
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _btnSave;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_btnSave != null)
                {
                    _btnSave.Click -= btnSave_Click;
                }

                _btnSave = value;
                if (_btnSave != null)
                {
                    _btnSave.Click += btnSave_Click;
                }
            }
        }

        internal TextBox txtID;
        internal ComboBox cmbOfferType;
        private Button _btnNew;

        internal Button btnNew
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _btnNew;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_btnNew != null)
                {
                    _btnNew.Click -= btnNew_Click;
                }

                _btnNew = value;
                if (_btnNew != null)
                {
                    _btnNew.Click += btnNew_Click;
                }
            }
        }

        internal Label Label3;
        private DataGridView _dgw;

        internal DataGridView dgw
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _dgw;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_dgw != null)
                {
                    _dgw.MouseClick -= dgw_MouseClick;
                    _dgw.RowPostPaint -= dgw_RowPostPaint;
                }

                _dgw = value;
                if (_dgw != null)
                {
                    _dgw.MouseClick += dgw_MouseClick;
                    _dgw.RowPostPaint += dgw_RowPostPaint;
                }
            }
        }
        internal CheckBox chkIsActive;
        internal Label label4;
        private TextBox txtOfferName;
        internal Label label5;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private TextBox txtDiscountPer;
        internal Label label6;
        private DataGridViewTextBoxColumn OfferId;
        private DataGridViewTextBoxColumn OfferType;
        private DataGridViewTextBoxColumn OfferName;
        private DataGridViewTextBoxColumn DiscountPer;
        private DataGridViewTextBoxColumn ValidFrom;
        private DataGridViewTextBoxColumn ValidTo;
        private DataGridViewTextBoxColumn IsActive;
    }
}