using RMSCore5.Helper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace RMSCore5
{
    public partial class frmMainMenu : Form
    {
        SqlCommand cmd;
        SqlConnection con;
        DataTable dtable;
        SqlDataAdapter adp;
        DataSet ds;
        ConnectionString cs = new ConnectionString();
        SqlDataReader rdr;
        Common common = new Common();
        List<StoredProcedureParameter> _SPParameter = new List<StoredProcedureParameter>();

        public frmMainMenu()
        {
            try
            {
                //Dispose(true);
                InitializeComponent();
            }
            catch(Exception ex)
            {

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            ToolStripStatusLabel4.Text = System.DateTime.Now.ToString();
        }

        private void frmMainMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
        }

        #region Public Methods

        public void MenuEnableDisable(bool value)
        {
            restaurantInfoToolStripMenuItem.Enabled = value;
            currencyToolStripMenuItem.Enabled = value;
            registrationToolStripMenuItem.Enabled = value;
            loginDetailsToolStripMenuItem.Enabled = value;
            customersToolStripMenuItem.Enabled = value;
            salesToolStripMenuItem.Enabled = value;
            billingInfoToolStripMenuItem.Enabled = value;
        }

        public void LogOut()
        {
            //Insert logout history
            common.InsertLoginHistory("Logout");
            Global.LoginUserId = 0;
            Global.UserName = string.Empty;
            Global.UserType = string.Empty;

            this.Hide();

            //frmLogin frm = new frmLogin();
            //frm.Show();
            //frm.cbUsers.Focus();
            MessageBox.Show("You have been successfully logged out.", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            System.Environment.Exit(0);
        }

        public void TableInfo()
        {
            try
            {
                //con = new SqlConnection(cs.DBConn);
                //con.Open();
                //cmd = new SqlCommand();
                //cmd.CommandType = CommandType.StoredProcedure;
                //cmd.CommandText = "GetTableInfo";
                //cmd.Connection = con;
                //cmd.ExecuteNonQuery();
                //SqlDataAdapter myDA = new SqlDataAdapter(cmd);
                //DataSet ds = new DataSet();
                //myDA.Fill(ds, "ds");
                //dtable = new DataTable();
                //dtable = ds.Tables[0];

                _SPParameter = new List<StoredProcedureParameter>();
                DataSet ds = new DataSet();
                ds = StoredProcedure.Call("GetTableInfo", _SPParameter);
                dtable = new DataTable();
                dtable = ds.Tables[0];

                //if (con.State == ConnectionState.Open)
                //{
                //    cmd.Dispose();
                //    con.Close();
                //    con.Dispose();
                //}
                
                for (int i = 1; i <= 29; i++)
                {
                    if (i != 13)
                    {
                        var buttonName = "btn" + i.ToString();
                        Button btn = this.Controls.Find(buttonName, true)[0] as Button;
                        btn.BackColor = Color.Green;
                    }
                }

                foreach (DataRow drow in dtable.Rows)
                {
                    var tblNumber = Convert.ToString(drow["TableNumber"]);
                    var buttonName = "btn" + tblNumber;
                    Button btn = this.Controls.Find(buttonName, true)[0] as Button;
                    btn.BackColor = Color.Yellow;
                    //btn.Text = tblNumber + Environment.NewLine + "Qty: " + Convert.ToString(drow["TotalQty"]) + Environment.NewLine + "Total: " + Convert.ToString(drow["TotalAmount"]);
                }
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = ds.Tables[1].DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void AllButtonClickEvent(string btnNumber)
        {
            try
            {
                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetTableInfoByTableNumber";
                cmd.Parameters.Add("@tableNumber", SqlDbType.Int).Value = Convert.ToInt32(btnNumber);
                cmd.Connection = con;
                cmd.ExecuteNonQuery();
                SqlDataAdapter myDA = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                myDA.Fill(ds, "ds");
                dtable = new DataTable();
                dtable = ds.Tables[0];

                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                if (dtable.Rows.Count > 0)
                {
                    foreach (DataRow drow in dtable.Rows)
                    {
                        var subTotal = 0.0;
                        frmSales frmS = new frmSales();
                        frmS.txtBillID.Text = Convert.ToString(drow["Id"]);
                        frmS.txtBillNo.Text = Convert.ToString(drow["BillNo"]);
                        frmS.txtPax.Text = Convert.ToString(drow["NumberOfPerson"]);
                        frmS.txtHdnTableNumber.Text = Convert.ToString(drow["TableNumber"]);
                        frmS.txtTableNumber.Text = Convert.ToString(drow["TableNumber"]);

                        con = new SqlConnection(cs.DBConn);
                        con.Open();
                        cmd = new SqlCommand("SELECT Product.ProductID,ProductSold.Productname,ProductSold.Price,ProductSold.Quantity,ProductSold.TotalAmount from Invoice_Info,ProductSold,Product where Invoice_info.ID=ProductSold.BillID and Product.ProductID=ProductSold.ProductID and invoice_Info.BillNo='" + drow["BillNo"] + "'", con);
                        rdr = cmd.ExecuteReader();
                        while (rdr.Read() == true)
                        {
                            ListViewItem lst = new ListViewItem();
                            lst.SubItems.Add(rdr[0].ToString().Trim());
                            lst.SubItems.Add(rdr[1].ToString().Trim());
                            lst.SubItems.Add(rdr[2].ToString().Trim());
                            lst.SubItems.Add(rdr[3].ToString().Trim());
                            lst.SubItems.Add(rdr[4].ToString().Trim());
                            frmS.ListView1.Items.Add(lst);

                            subTotal = subTotal + Convert.ToDouble(rdr[4].ToString().Trim());
                        }
                        if ((rdr != null))
                        {
                            rdr.Close();
                        }
                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();
                        }

                        //this.Hide();
                        //this.Close();
                        //this.Dispose();
                        frmS.txtSubTotal.Text = subTotal.ToString();
                        frmS.ShowDialog();
                        frmS.txtSearchProduct.Focus();
                    }
                    cmd.Dispose();
                }
                else
                {
                    orderInfo frm1 = new orderInfo();
                    var buttonName = "btn" + btnNumber.ToString();
                    Button btn = this.Controls.Find(buttonName, true)[0] as Button;
                    frm1.txtReceiptType.Text = OrderType.DineIn.ToString();
                    frm1.txtTableNo.Text = btn.Text.ToString();
                    frm1.ShowDialog();
                    frm1.txtPax.Focus();
                }
                TableInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Menu Events
        private void restaurantInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmHotelInfo frm = new frmHotelInfo();
            frm.Show();
        }

        private void currencyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCurrency frm = new frmCurrency();
            frm.Show();
        }

        private void categoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCategory frm = new frmCategory();
            frm.Show();
        }

        private void productToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmProduct frm = new frmProduct();
            frm.Show();
        }

        private void printerSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPrinterSetting frm = new frmPrinterSetting();
            frm.Show();
        }

        private void offersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOffers frm = new frmOffers();
            frm.Show();
        }

        private void registrationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRegistration frm = new frmRegistration();
            frm.Show();
        }

        private void loginDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLoginDetails frm = new frmLoginDetails();
            frm.Show();
        }

        private void profileEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCustomers frm = new frmCustomers();
            frm.Show();
        }

        private void billingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSales frm = new frmSales();
            frm.Save.Enabled = false;
            frm.Show();
        }

        private void ParcelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTakeAway frm = new frmTakeAway();
            frm.ShowDialog();
            TableInfo();
        }

        private void customersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCustomersReport frm = new frmCustomersReport();
            frm.Show();
        }

        private void salesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSalesReport frm = new frmSalesReport();
            frm.Show();
        }

        private void billingInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSalesRecord frm = new frmSalesRecord();
            frm.Show();
        }

        private void calculatorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("Calc.exe");
        }

        private void notepadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("Notepad.exe");
        }

        private void wordpadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("WordPad.exe");
        }

        private void mSWordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("WinWord.exe");
        }

        private void taskManagerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("TaskMgr.exe");
        }

        private void backUpDBToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var dbBackupPath = ConfigurationManager.AppSettings["DBBackUpPath"].ToString();
                var dbBackupPath2 = ConfigurationManager.AppSettings["DBBackUpPath2"].ToString();
                var dbName = "RMS_DB_" + DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss") + ".BAK";
                var temp_Name = dbBackupPath + dbName;
                var temp_Name2 = dbBackupPath2 + dbName;

                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = new SqlCommand();

                //CREATE DIRECTORY IF NOT EXIST
                if (!Directory.Exists(dbBackupPath))
                {
                    Directory.CreateDirectory(dbBackupPath);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "BACKUP DATABASE RMS_DB TO DISK = '" + temp_Name + "'";
                    cmd.Connection = con;
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show(@"database backup successfully to - " + Environment.NewLine + @"" + temp_Name + "", "Backup Database - 21 Table Restaurant", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "BACKUP DATABASE RMS_DB TO DISK = '" + temp_Name + "'";
                    cmd.Connection = con;
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show(@"database backup successfully to - " + Environment.NewLine + @"" + temp_Name + "", "Backup Database - 21 Table Restaurant", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = new SqlCommand();

                if (Convert.ToBoolean(ConfigurationManager.AppSettings["IsDBBackUpSecond"]))
                {
                    if (!Directory.Exists(dbBackupPath2))
                    {
                        Directory.CreateDirectory(dbBackupPath2);
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = "BACKUP DATABASE RMS_DB TO DISK = '" + temp_Name2 + "'";
                        cmd.Connection = con;
                        cmd.ExecuteNonQuery();
                        con.Close();
                        MessageBox.Show(@"database backup successfully to - " + Environment.NewLine + @"" + temp_Name2 + "", "Backup Database - 21 Table Restaurant", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = "BACKUP DATABASE RMS_DB TO DISK = '" + temp_Name2 + "'";
                        cmd.Connection = con;
                        cmd.ExecuteNonQuery();
                        con.Close();
                        MessageBox.Show(@"database backup successfully to - " + Environment.NewLine + @"" + temp_Name2 + "", "Backup Database - 21 Table Restaurant", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + Environment.NewLine + "Please contact the developer", " Database Backup Error - 21 Table Restaurant", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAbout frm = new frmAbout();
            frm.ShowDialog();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Do you want backup database before logout?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    common.Backup();
                    LogOut();
                }
                else
                {
                    LogOut();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Button Click Events
        private void btn1_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn10_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn11_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn12_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn14_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn15_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn16_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn17_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn18_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn19_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn20_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn21_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn22_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn23_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn24_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn25_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn26_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn27_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn28_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        private void btn29_Click(object sender, EventArgs e)
        {
            string btnText = (sender as Button).Text;
            AllButtonClickEvent(btnText);
        }

        #endregion

        #region Datagrid Events
        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            //string strRowNumber = (e.RowIndex + 1).ToString();
            //SizeF size = e.Graphics.MeasureString(strRowNumber, this.Font);
            //if (dataGridView1.RowHeadersWidth < Convert.ToInt32((size.Width + 10)))
            //{
            //    dataGridView1.RowHeadersWidth = Convert.ToInt32((size.Width + 10));
            //}
            //Brush b = SystemBrushes.ControlText;
            //e.Graphics.DrawString(strRowNumber, this.Font, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2));
        }

        private void dataGridView1_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                DataGridViewRow dr = dataGridView1.SelectedRows[0];
                ds = new DataSet();
                ds = common.GetInvoiceDataByNumber(dr.Cells["Bill No."].Value.ToString());

                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        var orderType = ds.Tables[0].Rows[0]["OrderType"].ToString();
                        frmSales frmSales = new frmSales();
                        frmTakeAway frmTakeaway = new frmTakeAway();
                        if (orderType == OrderType.DineIn.ToString())//"DineIn"
                        {
                            frmSales.Show();
                            frmSales.txtBillID.Text = ds.Tables[0].Rows[0]["Bill ID"].ToString();
                            frmSales.txtBillNo.Text = ds.Tables[0].Rows[0]["Bill No."].ToString();
                            frmSales.txtTableNumber.Text = ds.Tables[0].Rows[0]["TableNumber"].ToString() == "0" ? "-" : ds.Tables[0].Rows[0]["TableNumber"].ToString();
                            frmSales.txtHdnTableNumber.Text = ds.Tables[0].Rows[0]["TableNumber"].ToString() == "0" ? "-" : ds.Tables[0].Rows[0]["TableNumber"].ToString();
                            frmSales.dtpBillDate.Text = ds.Tables[0].Rows[0]["Bill Date"].ToString();
                            frmSales.txtSubTotal.Text = ds.Tables[0].Rows[0]["SubTotal"].ToString();
                            frmSales.txtDiscountPer.Text = ds.Tables[0].Rows[0]["Discount %"].ToString();
                            frmSales.txtDiscountAmount.Text = ds.Tables[0].Rows[0]["Discount Amount"].ToString();
                            frmSales.txtTotal.Text = ds.Tables[0].Rows[0]["Grand Total"].ToString();
                            frmSales.txtCash.Text = ds.Tables[0].Rows[0]["Cash"].ToString();
                            frmSales.txtChange.Text = ds.Tables[0].Rows[0]["Change"].ToString();
                            frmSales.cmbCurrency.Text = ds.Tables[0].Rows[0]["Currency"].ToString();
                            frmSales.txtRemarks.Text = ds.Tables[0].Rows[0]["Remarks"].ToString();
                            frmSales.txtPax.Text = ds.Tables[0].Rows[0]["NumberOfPerson"].ToString() == "0" ? "-" : ds.Tables[0].Rows[0]["NumberOfPerson"].ToString();
                            frmSales.cbPaymentMode.Text = ds.Tables[0].Rows[0]["PaymentMode"].ToString();
                            frmSales.btnUpdate.Enabled = true;
                            frmSales.Delete.Enabled = true;
                            frmSales.btnPrint.Enabled = true;
                            frmSales.Save.Enabled = false;
                            frmSales.btnChangeTable.Enabled = false;
                        }
                        else
                        {
                            frmTakeaway.Show();
                            frmTakeaway.txtBillID.Text = ds.Tables[0].Rows[0]["Bill ID"].ToString();
                            frmTakeaway.txtBillNo.Text = ds.Tables[0].Rows[0]["Bill No."].ToString();
                            frmTakeaway.dtpBillDate.Text = ds.Tables[0].Rows[0]["Bill Date"].ToString();
                            frmTakeaway.txtSubTotal.Text = ds.Tables[0].Rows[0]["SubTotal"].ToString();
                            frmTakeaway.txtDiscountPer.Text = ds.Tables[0].Rows[0]["Discount %"].ToString();
                            frmTakeaway.txtDiscountAmount.Text = ds.Tables[0].Rows[0]["Discount Amount"].ToString();
                            frmTakeaway.txtTotal.Text = ds.Tables[0].Rows[0]["Grand Total"].ToString();
                            frmTakeaway.txtCash.Text = ds.Tables[0].Rows[0]["Cash"].ToString();
                            frmTakeaway.txtChange.Text = ds.Tables[0].Rows[0]["Change"].ToString();
                            frmTakeaway.cmbCurrency.Text = ds.Tables[0].Rows[0]["Currency"].ToString();
                            frmTakeaway.txtRemarks.Text = ds.Tables[0].Rows[0]["Remarks"].ToString();
                            frmTakeaway.cbPaymentMode.Text = ds.Tables[0].Rows[0]["PaymentMode"].ToString();
                            frmTakeaway.btnUpdate.Enabled = true;
                            frmTakeaway.Delete.Enabled = true;
                            frmTakeaway.btnPrint.Enabled = true;
                            frmTakeaway.Save.Enabled = false;
                        }

                        con = new SqlConnection(cs.DBConn);
                        con.Open();
                        cmd = new SqlCommand("SELECT Product.ProductID,ProductSold.Productname,ProductSold.Price,ProductSold.Quantity,ProductSold.TotalAmount from Invoice_Info,ProductSold,Product where Invoice_info.ID=ProductSold.BillID and Product.ProductID=ProductSold.ProductID and invoice_Info.BillNo='" + ds.Tables[0].Rows[0]["Bill No."].ToString() + "'", con);
                        rdr = cmd.ExecuteReader();
                        while (rdr.Read() == true)
                        {
                            ListViewItem lst = new ListViewItem();
                            lst.SubItems.Add(rdr[0].ToString().Trim());
                            lst.SubItems.Add(rdr[1].ToString().Trim());
                            lst.SubItems.Add(rdr[2].ToString().Trim());
                            lst.SubItems.Add(rdr[3].ToString().Trim());
                            lst.SubItems.Add(rdr[4].ToString().Trim());

                            if (orderType == OrderType.DineIn.ToString())
                            {
                                frmSales.ListView1.Items.Add(lst);
                            }
                            else
                            {
                                frmTakeaway.ListView1.Items.Add(lst);
                            }
                        }
                        if ((rdr != null))
                        {
                            rdr.Close();
                        }
                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();
                        }

                        if (orderType == OrderType.DineIn.ToString())
                        {
                            if (Convert.ToString(Global.UserType) == UserType.Cashier.ToString())
                            {
                                frmSales.ListView1.Enabled = false; //numberOfDays < 2 ? true : false;
                                frmSales.btnAddToCart.Enabled = false;
                            }
                            else
                            {
                                frmSales.ListView1.Enabled = true; //numberOfDays < 2 ? true : false;
                                frmSales.btnAddToCart.Enabled = true;
                            }
                        }
                        else
                        {
                            if (Convert.ToString(Global.UserType) == UserType.Cashier.ToString())
                            {
                                frmTakeaway.ListView1.Enabled = false; //numberOfDays < 2 ? true : false;
                                frmTakeaway.btnAddToCart.Enabled = false;
                            }
                            else
                            {
                                frmTakeaway.ListView1.Enabled = true; //numberOfDays < 2 ? true : false;
                                frmTakeaway.btnAddToCart.Enabled = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
        {
            e.Column.SortMode = DataGridViewColumnSortMode.NotSortable;
            //foreach (DataGridViewColumn column in dataGridView.Columns)
            //{
            //    column.SortMode = DataGridViewColumnSortMode.NotSortable;
            //}
        }
        #endregion

        public void button1_Click(object sender, EventArgs e)
        {
            dtable.Clear();
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = null;
            dataGridView1.Refresh();

            con = new SqlConnection(cs.DBConn);
            con.Open();
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "GetTableInfo";
            cmd.Connection = con;
            cmd.ExecuteNonQuery();
            SqlDataAdapter myDA = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            myDA.Fill(ds, "ds");
            dtable = ds.Tables[1];

            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

            if (dataGridView1.DataSource != null)
            {
                dataGridView1.DataSource = null;
            }

            dataGridView1.DataSource = dtable;
            dataGridView1.Update();
            dataGridView1.Refresh();

        }

        private void frmMainMenu_Load(object sender, EventArgs e)
        {
            if (Convert.ToString(Global.UserType) == UserType.Cashier.ToString())
            {
                MenuEnableDisable(false);
            }
            else
            {
                MenuEnableDisable(true);
            }
            if (Convert.ToString(Global.UserType) == UserType.SuperAdmin.ToString())
            {
                loginDetailsToolStripMenuItem.Enabled = true;
            }
            else
            {
                loginDetailsToolStripMenuItem.Enabled = false;
            }

            TableInfo();
        }

    }
}
