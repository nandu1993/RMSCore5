using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using RMSCore5.Helper;
using DevExpress.XtraReports.UI;
using RMSCore5.Report;
using DevExpress.DataAccess.ObjectBinding;
using System.Drawing.Printing;
using System.Collections.Generic;

namespace RMSCore5
{
    public partial class frmSales : Form
    {
        SqlCommand cmd;
        SqlConnection con;
        DataTable dtable;
        SqlDataAdapter adp;
        DataSet ds;
        ConnectionString cs = new ConnectionString();
        SqlDataReader rdr;
        Control ctrl;
        Common cmn = new Common();
        List<StoredProcedureParameter> _SPParameter = new List<StoredProcedureParameter>();

        public frmSales()
        {
            InitializeComponent();
            lblActiveMenu.Text = Global.IsFestiveMenu ? "Default Menu: Festive" : "Default Menu: Normal";
        }

        private void auto()
        {
            int Num = 0;
            con = new SqlConnection(cs.DBConn);
            con.Open();
            string sql = "SELECT MAX(ID+1) FROM Invoice_info";
            cmd = new SqlCommand(sql);
            cmd.Connection = con;
            if (Convert.IsDBNull(cmd.ExecuteScalar()))
            {
                Num = 1;
                txtBillID.Text = Convert.ToString(Num);
                txtBillNo.Text = Convert.ToString("TO-" + Num);
            }
            else
            {
                Num = (int)(cmd.ExecuteScalar());
                txtBillID.Text = Convert.ToString(Num);
                txtBillNo.Text = Convert.ToString("TO-" + Num);
            }
            cmd.Dispose();
            con.Close();
            con.Dispose();
        }

        private void Save_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCurrency.Text == "")
                {
                    MessageBox.Show("Please select currency", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cmbCurrency.Focus();
                    return;
                }
                if (txtTaxPer.Text == "")
                {
                    MessageBox.Show("Please enter tax percentage", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtTaxPer.Focus();
                    return;
                }
                if (txtDiscountPer.Text == "")
                {
                    MessageBox.Show("Please enter discount percentage", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDiscountPer.Focus();
                    return;
                }
                if (txtCash.Text == "")
                {
                    MessageBox.Show("Please enter Cash", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtCash.Focus();
                    return;
                }
                if (txtTableNumber.Text == "")
                {
                    MessageBox.Show("Please enter table", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtTableNumber.Focus();
                    return;
                }
                if (txtPax.Text == "")
                {
                    MessageBox.Show("Please enter number of person", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPax.Focus();
                    return;
                }
                if (cbPaymentMode.Text == "")
                {
                    MessageBox.Show("Please select payment type", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cbPaymentMode.Focus();
                    return;
                }

                if (ListView1.Items.Count == 0)
                {
                    MessageBox.Show("sorry no product added", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //auto();

                if (MessageBox.Show("Are you sure you want to final submit this invoice?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                }
                else
                {
                    return;
                }

                _SPParameter = new List<StoredProcedureParameter>();
                _SPParameter.Add(new StoredProcedureParameter { Key = "BillId", Value = Convert.ToInt32(txtBillID.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "BillNo", Value = Convert.ToString(txtBillNo.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "BillDate", Value = Convert.ToDateTime(dtpBillDate.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "SubTotal", Value = Convert.ToDecimal(txtSubTotal.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "TaxPer", Value = Convert.ToDecimal(txtTaxPer.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "TaxAmt", Value = Convert.ToDecimal(txtTaxAmt.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "DiscountPer", Value = Convert.ToDecimal(txtDiscountPer.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "DiscountAmount", Value = Convert.ToDecimal(txtDiscountAmount.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "Total", Value = Convert.ToDecimal(txtTotal.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "Cash", Value = Convert.ToDecimal(txtCash.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "Change", Value = Convert.ToDecimal(txtChange.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "Remarks", Value = Convert.ToString(txtRemarks.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "CurrencyID", Value = Convert.ToInt32(txtCurrencyID.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "HotelID", Value = Convert.ToInt32(txtHotelID.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "UserID", Value = Convert.ToInt32(Global.LoginUserId) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "TableNumber", Value = Convert.ToInt32(txtTableNumber.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "NumberOfPerson", Value = Convert.ToInt32(txtPax.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "PaymentMode", Value = Convert.ToString(cbPaymentMode.SelectedValue) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "OrderType", Value = OrderType.DineIn.ToString() });
                ds = new DataSet();
                ds = StoredProcedure.Call("InsertInvoiceInfo", _SPParameter);

                Save.Enabled = false;
                btnAddToCart.Enabled = false;
                btnPrint.Enabled = true;
                MessageBox.Show("Successfully Placed", "Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnPrint.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Calculate()
        {
            try
            {
                double val1 = 0;
                double val2 = 0;
                double val3 = 0;
                double val4 = 0;
                double val5 = 0;
                if (txtTaxPer.Text != "")
                {
                    if (!string.IsNullOrEmpty(txtSubTotal.Text))
                    {
                        val1 = Convert.ToDouble((Convert.ToDouble(txtSubTotal.Text) * Convert.ToDouble(txtTaxPer.Text) / 100));
                        val1 = Math.Round(val1, 2);
                        txtTaxAmt.Text = val1.ToString();
                    }

                }
                if (txtDiscountPer.Text != "")
                {
                    if (!string.IsNullOrEmpty(txtSubTotal.Text))
                    {
                        val3 = Convert.ToDouble(((Convert.ToDouble(txtSubTotal.Text) + Convert.ToDouble(txtTaxAmt.Text)) * Convert.ToDouble(txtDiscountPer.Text) / 100));
                        val3 = Math.Round(val3, 2);
                        txtDiscountAmount.Text = val3.ToString();
                    }
                }
                else
                {
                    cmn = new Common();
                    txtDiscountPer.Text = cmn.GetDiscountValue(OrderType.DineIn.ToString());

                    if (!string.IsNullOrEmpty(txtSubTotal.Text))
                    {
                        val3 = Convert.ToDouble(((Convert.ToDouble(txtSubTotal.Text) + Convert.ToDouble(txtTaxAmt.Text)) * Convert.ToDouble(txtDiscountPer.Text) / 100));
                        val3 = Math.Round(val3, 2);
                        txtDiscountAmount.Text = val3.ToString();
                    }
                }
                
                double.TryParse(txtTaxAmt.Text, out val1);
                double.TryParse(txtSubTotal.Text, out val2);
                double.TryParse(txtDiscountAmount.Text, out val3);
                double.TryParse(txtTotal.Text, out val4);
                double.TryParse(txtCash.Text, out val5);
                val1 = Math.Round(val1, 2);
                val2 = Math.Round(val2, 2);
                val3 = Math.Round(val3, 2);
                val4 = val1 + val2 - val3;
                val4 = Math.Round(val4, 2);
                val4 = Math.Ceiling(val4);
                txtTotal.Text = val4.ToString();
                txtCash.Text = val4.ToString();
                double I = (val5 - val4);
                I = Math.Round(I, 2);
                txtChange.Text = I.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSaleQty_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double val1 = 0;
                double val2 = 0;
                double.TryParse(txtPrice.Text, out val1);
                double.TryParse(txtSaleQty.Text, out val2);
                val1 = Math.Round(val1, 2);
                val2 = Math.Round(val2, 2);
                double I = (val1 * val2);
                I = Math.Round(I, 2);
                txtTotalAmount.Text = I.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public double subtot()
        {
            int i = 0;
            int j = 0;
            double k = 0;
            i = 0;
            j = 0;
            k = 0;

            try
            {
                j = ListView1.Items.Count;
                for (i = 0; i <= j - 1; i++)
                {
                    k = k + Convert.ToDouble(ListView1.Items[i].SubItems[5].Text);
                    k = Math.Round(k, 2);
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return k;
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbProductName.Text == "")
                {
                    MessageBox.Show("Please select product name", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (txtSaleQty.Text == "")
                {
                    MessageBox.Show("Please enter quantity", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSaleQty.Focus();
                    return;
                }
                int SaleQty = Convert.ToInt32(txtSaleQty.Text);
                if (SaleQty == 0)
                {
                    MessageBox.Show("no. of quantity can not be zero", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSaleQty.Focus();
                    return;
                }

                txtSearchProduct.Text = "";
                FillCombo();

                if (ListView1.Items.Count == 0)
                {
                    ListViewItem lst = new ListViewItem();
                    lst.SubItems.Add(txtProductID.Text);
                    lst.SubItems.Add(cmbProductName.Text);
                    lst.SubItems.Add(txtPrice.Text);
                    lst.SubItems.Add(txtSaleQty.Text);
                    lst.SubItems.Add(txtTotalAmount.Text);
                    ListView1.Items.Add(lst);
                    txtSubTotal.Text = subtot().ToString();

                    _SPParameter = new List<StoredProcedureParameter>();
                    _SPParameter.Add(new StoredProcedureParameter { Key = "billId", Value = Convert.ToInt32(txtBillID.Text) });
                    _SPParameter.Add(new StoredProcedureParameter { Key = "productId", Value = Convert.ToInt32(txtProductID.Text) });
                    _SPParameter.Add(new StoredProcedureParameter { Key = "quantity", Value = Convert.ToInt32(txtSaleQty.Text) });
                    _SPParameter.Add(new StoredProcedureParameter { Key = "itemAddType", Value = ItemAddType.Type1.ToString() });
                    ds = new DataSet();
                    ds = StoredProcedure.Call("InsertInvoiceItems", _SPParameter);

                    Calculate();
                    cmbProductName.Text = "";
                    txtProductID.Text = "";
                    txtPrice.Text = "";
                    txtSaleQty.Text = "";
                    txtTotalAmount.Text = "";
                    txtSearchProduct.Focus();
                    btnUpdate.Enabled = true;
                    return;
                }

                for (int j = 0; j <= ListView1.Items.Count - 1; j++)
                {
                    if (ListView1.Items[j].SubItems[1].Text == txtProductID.Text)
                    {
                        ListView1.Items[j].SubItems[1].Text = txtProductID.Text;
                        ListView1.Items[j].SubItems[2].Text = cmbProductName.Text;
                        ListView1.Items[j].SubItems[3].Text = txtPrice.Text;
                        ListView1.Items[j].SubItems[4].Text = (Convert.ToInt32(ListView1.Items[j].SubItems[4].Text) + Convert.ToInt32(txtSaleQty.Text)).ToString();
                        ListView1.Items[j].SubItems[5].Text = (Convert.ToInt32(ListView1.Items[j].SubItems[5].Text) + Convert.ToInt32(txtTotalAmount.Text)).ToString();
                        txtSubTotal.Text = subtot().ToString();

                        //Update quantity and price if same record exist
                        _SPParameter = new List<StoredProcedureParameter>();
                        _SPParameter.Add(new StoredProcedureParameter { Key = "billId", Value = Convert.ToInt32(txtBillID.Text) });
                        _SPParameter.Add(new StoredProcedureParameter { Key = "productId", Value = Convert.ToInt32(txtProductID.Text) });
                        _SPParameter.Add(new StoredProcedureParameter { Key = "quantity", Value = Convert.ToInt32(ListView1.Items[j].SubItems[4].Text) });
                        _SPParameter.Add(new StoredProcedureParameter { Key = "itemAddType", Value = ItemAddType.Type2.ToString() });
                        ds = new DataSet();
                        ds = StoredProcedure.Call("InsertInvoiceItems", _SPParameter);

                        Calculate();
                        cmbProductName.Text = "";
                        txtProductID.Text = "";
                        txtPrice.Text = "";
                        txtSaleQty.Text = "";
                        txtTotalAmount.Text = "";
                        txtSearchProduct.Focus();
                        btnUpdate.Enabled = true;
                        return;
                    }
                }

                ListViewItem lst1 = new ListViewItem();
                lst1.SubItems.Add(txtProductID.Text);
                lst1.SubItems.Add(cmbProductName.Text);
                lst1.SubItems.Add(txtPrice.Text);
                lst1.SubItems.Add(txtSaleQty.Text);
                lst1.SubItems.Add(txtTotalAmount.Text);
                ListView1.Items.Add(lst1);
                txtSubTotal.Text = subtot().ToString();

                _SPParameter = new List<StoredProcedureParameter>();
                _SPParameter.Add(new StoredProcedureParameter { Key = "billId", Value = Convert.ToInt32(txtBillID.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "productId", Value = Convert.ToInt32(txtProductID.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "quantity", Value = Convert.ToInt32(txtSaleQty.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "itemAddType", Value = ItemAddType.Type1.ToString() });
                ds = new DataSet();
                ds = StoredProcedure.Call("InsertInvoiceItems", _SPParameter);

                Calculate();
                cmbProductName.Text = "";
                txtProductID.Text = "";
                txtPrice.Text = "";
                txtSaleQty.Text = "";
                txtTotalAmount.Text = "";
                txtSearchProduct.Focus();
                btnUpdate.Enabled = true;
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                if (ListView1.Items.Count == 0)
                {
                    MessageBox.Show("No items to remove", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    int itmCnt = 0;
                    int i = 0;
                    int t = 0;

                    var productId = ListView1.SelectedItems[0].SubItems[1].Text;
                    //delete from database
                    if (!string.IsNullOrEmpty(txtBillID.Text.Trim()))
                    {
                        _SPParameter = new List<StoredProcedureParameter>();
                        _SPParameter.Add(new StoredProcedureParameter { Key = "BillId", Value = Convert.ToInt32(txtBillID.Text) });
                        _SPParameter.Add(new StoredProcedureParameter { Key = "productID", Value = Convert.ToInt32(productId) });

                        ds = new DataSet();
                        ds = StoredProcedure.Call("DeleteItemFromInvoice", _SPParameter);
                    }

                    ListView1.FocusedItem.Remove();
                    itmCnt = ListView1.Items.Count;
                    t = 1;

                    for (i = 1; i <= itmCnt + 1; i++)
                    {
                        //Dim lst1 As New ListViewItem(i)
                        //ListView1.Items(i).SubItems(0).Text = t
                        t = t + 1;
                    }
                    txtSubTotal.Text = subtot().ToString();
                    Calculate();
                }

                btnRemove.Enabled = false;
                if (ListView1.Items.Count == 0)
                {
                    txtSubTotal.Text = "";
                    btnUpdate.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTaxPer_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtTaxPer.Text))
                {
                    txtTaxAmt.Text = "";
                    txtTotal.Text = "";
                    return;
                }
                Calculate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ListView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnRemove.Enabled = true;
        }

        private void Reset()
        {
            txtBillNo.Text = "";
            dtpBillDate.Text = DateTime.Today.ToString();

            cmbProductName.Text = "";
            txtProductID.Text = "";
            txtPrice.Text = "";

            txtSaleQty.Text = "";
            txtTotalAmount.Text = "";
            ListView1.Items.Clear();
            txtDiscountAmount.Text = "";
            txtDiscountPer.Text = "";
            cmbCurrency.Text = "";
            txtSubTotal.Text = "";
            txtTaxPer.Text = "";
            txtTaxAmt.Text = "";
            txtTotal.Text = "";
            txtCash.Text = "";
            txtChange.Text = "";
            txtRemarks.Text = "";
            Save.Enabled = true;
            Delete.Enabled = false;
            btnUpdate.Enabled = false;
            btnRemove.Enabled = false;
            btnPrint.Enabled = false;
            ListView1.Enabled = true;
            btnAddToCart.Enabled = true;
            txtTableNumber.Text = "";
            txtHdnTableNumber.Text = "";
            txtPax.Text = "";
            cbPaymentMode.Text = "";

        }

        private void NewRecord_Click(object sender, EventArgs e)
        {
            Reset();
            Hide();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            {
                delete_records();
            }
        }

        private void delete_records()
        {
            try
            {
                int RowsAffected = 0;
                con = new SqlConnection(cs.DBConn);
                con.Open();
                string cq1 = "delete from productSold where BillID =" + txtBillID.Text + "";
                cmd = new SqlCommand(cq1);
                cmd.Connection = con;
                RowsAffected = cmd.ExecuteNonQuery();
                con.Close();
                con = new SqlConnection(cs.DBConn);
                con.Open();
                string cq = "delete from Invoice_Info where ID= " + txtBillID.Text + "";
                cmd = new SqlCommand(cq);
                cmd.Connection = con;
                RowsAffected = cmd.ExecuteNonQuery();
                if (RowsAffected > 0)
                {
                    MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Reset();
                    Hide();
                }
                else
                {
                    MessageBox.Show("No Record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Reset();
                    Hide();
                }
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                frmMainMenu frmM = new frmMainMenu();
                frmM.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTotalPayment_TextChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                cmn = new Common();
                Cursor = Cursors.WaitCursor;
                timer1.Enabled = true;
                //The report you created.
                //cmd = new SqlCommand();
                //SqlDataAdapter myDA = new SqlDataAdapter();
                DataSet myDS = new DataSet();
                //The DataSet you created.
                //con = new SqlConnection(cs.DBConn);
                //cmd.Connection = con;
                //cmd.CommandText = "SELECT * FROM GetViewInvoiceById WHERE BillNo='" + txtBillNo.Text + "'";
                //cmd.CommandType = CommandType.Text;
                //myDA.SelectCommand = cmd;
                //myDA.Fill(myDS, "Invoice_Info");

                _SPParameter = new List<StoredProcedureParameter>();
                _SPParameter.Add(new StoredProcedureParameter { Key = "billNo", Value = Convert.ToString(txtBillNo.Text) });
                myDS = StoredProcedure.Call("GetInvoiceDataById", _SPParameter);

                DataSet dataSet1 = new DataSet();
                dataSet1.DataSetName = "objectDataSource1";
                DataTable dataTable2 = myDS.Tables[0].Copy();
                dataSet1.Tables.Add(dataTable2);

                //cmd.Dispose();
                //con.Close();
                //con.Dispose();

                XtraReport report = new XtraReport();
                report.CreateDocument();
                report.PrintingSystem.ShowMarginsWarning = false;

                ObjectDataSource objectDataSource1 = new ObjectDataSource();
                objectDataSource1.Dispose();
                objectDataSource1.DataSource = dataSet1;
                objectDataSource1.DataMember = dataSet1.Tables[0].TableName;
                report.DataSource = objectDataSource1;

                Invoice pt = new Invoice(report);
                pt.DataSource = objectDataSource1;
                pt.PaperKind = System.Drawing.Printing.PaperKind.A6;
                pt.Padding = 0;
                pt.DefaultPrinterSettingsUsing.UseLandscape = false;
                pt.Margins = new Margins(5, 5, 5, 5);
                pt.PrinterName = cmn.GetPrinterName();
                pt.Print();

                //hide current form and open main form
                Hide();
                //frmMainMenu frmM = new frmMainMenu();
                //frmM.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Cursor = Cursors.Default;
            timer1.Enabled = false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCurrency.Text == "")
                {
                    MessageBox.Show("Please select currency", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cmbCurrency.Focus();
                    return;
                }
                if (txtTaxPer.Text == "")
                {
                    MessageBox.Show("Please enter tax percentage", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtTaxPer.Focus();
                    return;
                }
                if (txtDiscountPer.Text == "")
                {
                    MessageBox.Show("Please enter discount percentage", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDiscountPer.Focus();
                    return;
                }
                if (txtCash.Text == "")
                {
                    MessageBox.Show("Please enter Cash", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtCash.Focus();
                    return;
                }
                if (txtTableNumber.Text == "")
                {
                    MessageBox.Show("Please enter table", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtTableNumber.Focus();
                    return;
                }
                if (txtPax.Text == "")
                {
                    MessageBox.Show("Please enter number of person", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPax.Focus();
                    return;
                }
                if (cbPaymentMode.Text == "")
                {
                    MessageBox.Show("Please select payment type", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cbPaymentMode.Focus();
                    return;
                }

                if (ListView1.Items.Count == 0)
                {
                    MessageBox.Show("sorry no product added", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                con = new SqlConnection(cs.DBConn);
                con.Open();
                String cb = "update Invoice_info set SubTotal="+txtSubTotal.Text+", VATPer=" + txtTaxPer.Text + ",VATAmount=" + txtTaxAmt.Text + ",DiscountPer=" + txtDiscountPer.Text + ",DiscountAmount=" + txtDiscountAmount.Text + ",GrandTotal= " + txtTotal.Text + ",Cash= " + txtCash.Text + ",Change= " + txtChange.Text + ",Remarks='" + txtRemarks.Text + "',CurrencyID=" + txtCurrencyID.Text + ",TableNumber=" + txtTableNumber.Text + ",NumberOfPerson=" + txtPax.Text + ",PaymentMode='" + cbPaymentMode.SelectedValue + "' where BillNo= '" + txtBillNo.Text + "'";
                cmd = new SqlCommand(cb);
                cmd.Connection = con;
                cmd.ExecuteReader();
                con.Close();
                btnUpdate.Enabled = false;
                MessageBox.Show("Successfully updated", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSaleQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void txtTaxPer_KeyPress(object sender, KeyPressEventArgs e)
        {
            // allows 0-9, backspace, and decimal
            if (((e.KeyChar < 48 || e.KeyChar > 57) && e.KeyChar != 8 && e.KeyChar != 46))
            {
                e.Handled = true;
                return;
            }
        }

        private void txtDiscountPer_TextChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        public void FillCombo()
        {
            try
            {
                con = new SqlConnection(cs.DBConn);
                con.Open();
                string ct = "select RTRIM(ProductName),ProductCode from Product order by ProductName";
                cmd = new SqlCommand(ct);
                cmd.Connection = con;
                rdr = cmd.ExecuteReader();
                cmbProductName.Items.Clear();

                while (rdr.Read())
                {
                    //cmbProductName.Items.Add(rdr[1] + " | " + rdr[0]);
                    cmbProductName.Items.Add(rdr[0]);
                }
                con.Close();

                //SqlConnection CN = new SqlConnection(cs.DBConn);
                //CN.Open();
                //adp = new SqlDataAdapter();
                //adp.SelectCommand = new SqlCommand("select RTRIM(ProductName) AS ProductName,ProductCode from Product order by ProductName", CN);
                //ds = new DataSet("ds");
                //adp.Fill(ds);
                //dtable = ds.Tables[0];
                //cmbProductName.Items.Clear();

                //DataView dtview = new DataView(dtable);
                //dtview.Sort = "ProductCode ASC";
                //dtProduct = new DataTable();
                //dtProduct = dtview.ToTable();

                //cmbProductName.DataSource = dtProduct;
                //cmbProductName.DisplayMember = "ProductName";
                //cmbProductName.SelectedItem = null;
                //cmbProductName.SelectedText = "--select--";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmSales_Load(object sender, EventArgs e)
        {
            cmn = new Common();
            FillCombo();
            HotelID();
            fillCurrency();
            fillPersonAndTableNo();
            fillPaymentType();
            txtTaxPer.Text = "0";
            txtDiscountPer.Text = cmn.GetDiscountValue(OrderType.DineIn.ToString());
            //cmbProductName.DroppedDown = true;
            //cmbProductName.DropDownHeight = 120;
        }

        public void fillCurrency()
        {
            try
            {
                SqlConnection CN = new SqlConnection(cs.DBConn);
                CN.Open();
                adp = new SqlDataAdapter();
                adp.SelectCommand = new SqlCommand("SELECT distinct RTRIM(CurrencyName) FROM Currency", CN);
                ds = new DataSet("ds");
                adp.Fill(ds);
                dtable = ds.Tables[0];
                cmbCurrency.Items.Clear();
                foreach (DataRow drow in dtable.Rows)
                {
                    cmbCurrency.Items.Add(drow[0].ToString());
                }
                cmbCurrency.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void HotelID()
        {
            try
            {
                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = con.CreateCommand();
                cmd.CommandText = "SELECT ID FROM HotelInfo ";
                rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    txtHotelID.Text = rdr.GetValue(0).ToString();
                }
                if ((rdr != null))
                {
                    rdr.Close();
                }
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbProductName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = con.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetProductDetailsByName";
                cmd.Parameters.Add("@productName", SqlDbType.NVarChar).Value = Convert.ToString(cmbProductName.Text);
                //cmd.CommandText = "SELECT ProductID,Price from Product WHERE ProductName = '" + cmbProductName.Text + "'";
                rdr = cmd.ExecuteReader();

                if (rdr.Read())
                {
                    txtProductID.Text = rdr.GetInt32(0).ToString().Trim();
                    txtPrice.Text = rdr.GetValue(1).ToString().Trim();
                }
                if ((rdr != null))
                {
                    rdr.Close();
                }
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearchProduct_TextChanged(object sender, EventArgs e)
        {
            try
            {
                con = new SqlConnection(cs.DBConn);
                con.Open();
                string ct = "select RTRIM(ProductName),ProductCode from Product where ProductName+' '+ProductCode like '%" + txtSearchProduct.Text + "%' order by ProductName";
                cmd = new SqlCommand(ct);
                cmd.Connection = con;
                rdr = cmd.ExecuteReader();
                cmbProductName.Items.Clear();
                while (rdr.Read())
                {
                    cmbProductName.Items.Add(rdr[0]);
                }
                if ((rdr != null))
                {
                    rdr.Close();
                }
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                //cmbProductName.DroppedDown = true;
                //cmbProductName.DropDownHeight = 120;

                //string name = string.Format("{0}", txtSearchProduct.Text); //join previous text and new pressed char
                //DataRow[] rows = dtProduct.Select(string.Format("ProductName LIKE '%{0}%'", name));
                //DataTable filteredTable = dtProduct.Clone();
                //foreach (DataRow r in rows)
                //    filteredTable.ImportRow(r);
                //cmbProductName.DataSource = null;
                //cmbProductName.DataSource = filteredTable.DefaultView;
                //cmbProductName.DisplayMember = "ProductName";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearchProduct_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
            //{
            //    e.Handled = false;
            //}
            //else
            //{
            //    e.Handled = true;
            //}
            //if (e.KeyChar == '\r')
            //{
            //    if (this.ActiveControl != null)
            //    {
            //        this.SelectNextControl(this.ActiveControl, true, true, true, true);
            //    }
            //    e.Handled = true; // Mark the event as handled
            //}
        }

        private void txtCash_KeyPress(object sender, KeyPressEventArgs e)
        {
            // allows 0-9, backspace, and decimal
            if (((e.KeyChar < 48 || e.KeyChar > 57) && e.KeyChar != 8 && e.KeyChar != 46))
            {
                e.Handled = true;
                return;
            }
        }

        private void btnGetData_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmSalesRecord frm = new frmSalesRecord();
            frm.DataGridView1.DataSource = null;
            frm.dtpInvoiceDateFrom.Text = DateTime.Today.ToString();
            frm.dtpInvoiceDateTo.Text = DateTime.Today.ToString();
            frm.GroupBox3.Visible = false;
            frm.Show();
        }

        private void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = con.CreateCommand();
                cmd.CommandText = "SELECT ID FROM Currency where CurrencyName='" + cmbCurrency.Text + "'";
                rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    txtCurrencyID.Text = rdr.GetValue(0).ToString();
                }
                if ((rdr != null))
                {
                    rdr.Close();
                }
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                cmd = new SqlCommand();
                SqlDataAdapter myDA = new SqlDataAdapter();
                DataSet myDS = new DataSet();
                //The DataSet you created.
                con = new SqlConnection(cs.DBConn);
                cmd.Connection = con;
                cmd.CommandText = "SELECT * FROM GetViewInvoiceById WHERE BillNo='" + txtBillNo.Text + "'";
                cmd.CommandType = CommandType.Text;
                myDA.SelectCommand = cmd;
                myDA.Fill(myDS, "Invoice_Info");
                frmInvoiceReport frm = new frmInvoiceReport();
                //frm.crystalReportViewer1.ReportSource = rpt;

                frm.Visible = true;
                XtraReport report = new XtraReport();
                report.CreateDocument();
                report.PrintingSystem.ShowMarginsWarning = false;
                report.DataSource = myDS;

                //this.DataSource = dsReportDataSet;
                //this.DataMember = "dtReportDataTable";

                Invoice pt = new Invoice(report);
                pt.Print();
                //new Report.frmPrintInvoice().Show();

                //============================Crystal Report===================

                //cmd = new SqlCommand();
                //SqlDataAdapter myDA = new SqlDataAdapter();
                //InvoiceDataset myDS = new InvoiceDataset();
                ////The DataSet you created.
                //con = new SqlConnection(cs.DBConn);
                //cmd.Connection = con;
                //cmd.CommandText = "SELECT * FROM GetViewInvoiceById WHERE BillNo='" + txtBillNo.Text + "'";
                //cmd.CommandType = CommandType.Text;
                //myDA.SelectCommand = cmd;
                //myDA.Fill(myDS, "DataTable_Invoice");
                //frmInvoiceReport frm = new frmInvoiceReport();
                //testReport objRpt = new testReport();
                //objRpt.DataSourceConnections.Clear();
                //objRpt.SetDataSource(myDS.Tables[0]);
                //Common cmn = new Common();
                //objRpt.PrintOptions.PrinterName = cmn.GetPrinterName();
                //objRpt.PrintToPrinter(1, true, 1, 2);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void fillPersonAndTableNo()
        {
            try
            {
                //cbTableNo.Items.Clear();
                //cbPax.Items.Clear();
                //string[] itemTableNo = new string[21];
                ////var itemTableNo = new string[] { "1", "2", "3", "4", "5","6","7","8","9", "10", "11", "12", "14", "15", "16","17","18","19","20" };
                //string[] itemPax = new string[150];

                ////for table. 13 number not good so we are not assign 13 to any table
                //for (int i = 0; i <= 20; i++)
                //    {
                //        if (i == 0)
                //        {
                //            itemTableNo[i] = "";
                //        }
                //        else
                //        {
                //            itemTableNo[i] = i.ToString();
                //        }
                //    }

                ////for person
                //for (int j = 0; j <= 100; j++)
                //{
                //    if (j == 0)
                //    {
                //        itemPax[j] = "";
                //    }
                //    else
                //    {
                //        itemPax[j] = j.ToString();
                //    }
                //}

                //itemTableNo = itemTableNo.Where(w => w != itemTableNo[13]).ToArray();
                //cbTableNo.DataSource = itemTableNo;
                //cbPax.DataSource = itemPax;

                //cbTableNo.SelectedIndex = 0;
                //cbPax.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void fillPaymentType()
        {
            try
            {
                cbPaymentMode.Items.Clear();
                cbPaymentMode.DisplayMember = "Text";
                cbPaymentMode.ValueMember = "Value";

                var items = new[] {
                            new { Text = "", Value = "0" },
                            new { Text = "Cash", Value = "Cash" },
                            new { Text = "UPI", Value = "UPI" }
                        };

                cbPaymentMode.DataSource = items;
                cbPaymentMode.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox_KeyDown(object sender, KeyEventArgs e)
        {
            ctrl = (Control)sender;
            if (ctrl is TextBox)
            {
                if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
                {
                    this.SelectNextControl(ctrl, true, true, true, true);
                }
                else if (e.KeyCode == Keys.Up)
                {
                    this.SelectNextControl(ctrl, false, true, true, true);
                }
                else
                    return;
            }
            else if (ctrl is Button)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    //this.SelectNextControl(ctrl, true, true, true, true);
                }
                else if (e.KeyCode == Keys.Up && e.Control)
                {
                    this.SelectNextControl(ctrl, false, true, true, true);
                }
                else
                    return;
            }
            else
            {
                if (e.KeyCode == Keys.Enter)
                {
                    this.SelectNextControl(ctrl, true, true, true, true);
                }
                else if (e.KeyCode == Keys.Up && e.Control)
                {
                    this.SelectNextControl(ctrl, false, true, true, true);
                }
                else
                    return;
            }
        }

        private void txtTableNumber_TextChanged(object sender, EventArgs e)
        {
            if (txtTableNumber.Text.Trim() != null && txtTableNumber.Text.Trim() != "")
            {
                if (txtHdnTableNumber.Text.Trim() == txtTableNumber.Text.Trim())
                {
                    btnChangeTable.Enabled = false;
                }
                else
                {
                    btnChangeTable.Enabled = true;
                }
            }
            else
            {
                btnChangeTable.Enabled = false;
            }
        }

        private void btnChangeTable_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToInt32(txtTableNumber.Text) >29 || Convert.ToInt32(txtTableNumber.Text) < 1)
                {
                    MessageBox.Show("Table not exist", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = con.CreateCommand();
                cmd.CommandText = "SELECT BillNo from Invoice_Info WHERE TableNumber = '" + txtTableNumber.Text + "' and IsOrderCompleted=" + 0;
                rdr = cmd.ExecuteReader();

                if (rdr.Read())
                {
                    MessageBox.Show("The table is already occupied", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if ((rdr != null))
                {
                    rdr.Close();
                }
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                con.Open();
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ChangeTable";
                cmd.Parameters.Add("@BillNo", SqlDbType.VarChar).Value = txtBillNo.Text;
                cmd.Parameters.Add("@TableNumber", SqlDbType.Int).Value = Convert.ToInt32(txtTableNumber.Text);
                cmd.Connection = con;
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Table has been changed successfully", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();

                frmMainMenu frmM = new frmMainMenu();
                frmM.Refresh();
                frmM.Invalidate();
                //var buttonName = "btn" + Convert.ToString(txtTableNumber.Text);
                //Button btn = frmM.Controls.Find(buttonName, true)[0] as Button;

                //frmM.Controls.Find(buttonName, true)[0].Click += new EventHandler(frmM.AllButtonClickEvent);
                //frmM.btn1.PerformClick();
            }
            catch(Exception ex)
            {

            }
        }

        private void txtTableNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void frmSales_FormClosing(object sender, FormClosingEventArgs e)
        {
            //frmMainMenu frmM = new frmMainMenu();
            //frmM.TableInfo();
            //frmM.Show();
            //frmM.Refresh();
            //new frmMainMenu();
        }
    }
}