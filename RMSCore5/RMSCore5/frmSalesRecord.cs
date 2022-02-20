using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Excel = Microsoft.Office.Interop.Excel;
using ExcelAutoFormat = Microsoft.Office.Interop.Excel.XlRangeAutoFormat;
using RMSCore5.Helper;

namespace RMSCore5
{
    public partial class frmSalesRecord : Form
    {
        SqlConnection con = null;
        SqlCommand cmd = null;
        DataTable dt = new DataTable();
        SqlDataReader rdr;
        ConnectionString cs = new ConnectionString();
        int iRowCnt = 0;
        public frmSalesRecord()
        {
            InitializeComponent();
        }

        private void btnExportReport_Click(object sender, EventArgs e)
        {
            if (DataGridView1.DataSource == null)
            {
                MessageBox.Show("Sorry nothing to export into excel sheet..", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int gridColumnCount = DataGridView1.Columns.Count;
            string columnName = Common.GetColumnName(gridColumnCount);
            int rowsTotal = 0;
            int colsTotal = 0;
            int I = 0;
            int j = 0;
            int iC = 0;
            System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor;
            Excel.Application xlApp = new Excel.Application();
            System.Threading.Thread.Sleep(2000);

            try
            {
                Excel.Workbook excelBook = xlApp.Workbooks.Add();
                Excel.Worksheet excelWorksheet = (Excel.Worksheet)excelBook.Worksheets[1];
                xlApp.Visible = true;

                rowsTotal = DataGridView1.RowCount - 1;
                colsTotal = DataGridView1.Columns.Count - 1;
                var _with1 = excelWorksheet;
                _with1.Cells.Select();
                _with1.Cells.Delete();
                for (iC = 0; iC <= colsTotal; iC++)
                {
                    _with1.Cells[1, iC + 1].Value = DataGridView1.Columns[iC].HeaderText;
                }
                for (I = 0; I <= rowsTotal - 1; I++)
                {
                    for (j = 0; j <= colsTotal; j++)
                    {
                        _with1.Cells[I + 2, j + 1].value = DataGridView1.Rows[I].Cells[j].Value;
                    }
                }
                //_with1.Rows["1:1"].FontStyle = "Bold";
                _with1.Rows["1:1"].Font.Size = 12;
                _with1.Cells.Font.Name = "Calibri";

                //header row formating
                Excel.Range formatRange;
                formatRange = _with1.get_Range("a1");
                formatRange.EntireRow.Font.Bold = true;

                var dynamicColumn = columnName + "1";
                Excel.Range formatRange1;
                formatRange1 = _with1.get_Range("a1", dynamicColumn);
                formatRange1.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Green);
                formatRange1.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                formatRange1.Font.Size = 12;

                _with1.Cells.Columns.AutoFit();
                _with1.Cells.Select();
                _with1.Cells.EntireColumn.AutoFit();
                _with1.Cells[1, 1].Select();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                //RELEASE ALLOACTED RESOURCES
                System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
                xlApp = null;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            DataGridView1.DataSource = null;
            dtpInvoiceDateFrom.Text = DateTime.Today.ToString();
            dtpInvoiceDateTo.Text = DateTime.Today.ToString();
            GroupBox3.Visible = false;
        }

        private void btnGetData_Click(object sender, EventArgs e)
        {
            try
            {
                GroupBox3.Visible = true;

                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetDailySalesRecord";
                cmd.Parameters.Add("@dateFrom", SqlDbType.DateTime).Value = dtpInvoiceDateFrom.Value.Date;
                cmd.Parameters.Add("@dateTo", SqlDbType.DateTime).Value = dtpInvoiceDateTo.Value.Date;
                cmd.Connection = con;
                cmd.ExecuteNonQuery();
                SqlDataAdapter myDA = new SqlDataAdapter(cmd);
                DataSet dsReport = new DataSet();
                myDA.Fill(dsReport, "Invoice_Info");
                con.Close();
                DataGridView1.DataSource = dsReport.Tables["Invoice_Info"].DefaultView;
                double sum = 0;

                foreach (DataGridViewRow r in this.DataGridView1.Rows)
                {
                    double i = Convert.ToDouble(r.Cells[8].Value);
                    sum = sum + i;
                }
                sum = Math.Round(sum, 2);
                txtAllInvoiceTotal.Text = sum.ToString();

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmSalesRecord_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            //frmSales frm = new frmSales();
            //frm.Show();
        }

        private void DataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                DataGridViewRow dr = DataGridView1.SelectedRows[0];
                this.Hide();
                var orderType = dr.Cells["OrderType"].Value.ToString();
                frmSales frmSales = new frmSales();
                frmTakeAway frmTakeaway = new frmTakeAway();
                // or simply use column name instead of index
                // dr.Cells["id"].Value.ToString();dr.Cells["Bill ID"].Value
                if (orderType ==  OrderType.DineIn.ToString())//"DineIn"
                {
                    frmSales.Show();
                    frmSales.txtBillID.Text = dr.Cells["Bill ID"].Value.ToString();
                    frmSales.txtBillNo.Text = dr.Cells["Bill No."].Value.ToString();
                    frmSales.txtTableNumber.Text = dr.Cells["TableNumber"].Value.ToString() == "0" ? "-" : dr.Cells["TableNumber"].Value.ToString();
                    frmSales.txtHdnTableNumber.Text = dr.Cells["TableNumber"].Value.ToString() == "0" ? "-" : dr.Cells["TableNumber"].Value.ToString();
                    frmSales.dtpBillDate.Text = dr.Cells["Bill Date"].Value.ToString();
                    frmSales.txtSubTotal.Text = dr.Cells["SubTotal"].Value.ToString();
                    frmSales.txtDiscountPer.Text = dr.Cells["Discount %"].Value.ToString();
                    frmSales.txtDiscountAmount.Text = dr.Cells["Discount Amount"].Value.ToString();
                    frmSales.txtTotal.Text = dr.Cells["Grand Total"].Value.ToString();
                    frmSales.txtCash.Text = dr.Cells["Cash"].Value.ToString();
                    frmSales.txtChange.Text = dr.Cells["Change"].Value.ToString();
                    frmSales.cmbCurrency.Text = dr.Cells["Currency"].Value.ToString();
                    frmSales.txtRemarks.Text = dr.Cells["Remarks"].Value.ToString();
                    frmSales.txtPax.Text = dr.Cells["NumberOfPerson"].Value.ToString() == "0" ? "-" : dr.Cells["NumberOfPerson"].Value.ToString();
                    frmSales.cbPaymentMode.Text = dr.Cells["PaymentMode"].Value.ToString();
                    frmSales.btnUpdate.Enabled = true;
                    frmSales.Delete.Enabled = true;
                    frmSales.btnPrint.Enabled = true;
                    frmSales.Save.Enabled = false;
                    frmSales.btnChangeTable.Enabled = false;
                }
                else
                {
                    frmTakeaway.Show();
                    frmTakeaway.txtBillID.Text = dr.Cells["Bill ID"].Value.ToString();
                    frmTakeaway.txtBillNo.Text = dr.Cells["Bill No."].Value.ToString();
                    frmTakeaway.dtpBillDate.Text = dr.Cells["Bill Date"].Value.ToString();
                    frmTakeaway.txtSubTotal.Text = dr.Cells["SubTotal"].Value.ToString();
                    frmTakeaway.txtDiscountPer.Text = dr.Cells["Discount %"].Value.ToString();
                    frmTakeaway.txtDiscountAmount.Text = dr.Cells["Discount Amount"].Value.ToString();
                    frmTakeaway.txtTotal.Text = dr.Cells["Grand Total"].Value.ToString();
                    frmTakeaway.txtCash.Text = dr.Cells["Cash"].Value.ToString();
                    frmTakeaway.txtChange.Text = dr.Cells["Change"].Value.ToString();
                    frmTakeaway.cmbCurrency.Text = dr.Cells["Currency"].Value.ToString();
                    frmTakeaway.txtRemarks.Text = dr.Cells["Remarks"].Value.ToString();
                    frmTakeaway.cbPaymentMode.Text = dr.Cells["PaymentMode"].Value.ToString();
                    frmTakeaway.btnUpdate.Enabled = true;
                    frmTakeaway.Delete.Enabled = true;
                    frmTakeaway.btnPrint.Enabled = true;
                    frmTakeaway.Save.Enabled = false;
                }

                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = new SqlCommand("SELECT Product.ProductID,ProductSold.Productname,ProductSold.Price,ProductSold.Quantity,ProductSold.TotalAmount from Invoice_Info,ProductSold,Product where Invoice_info.ID=ProductSold.BillID and Product.ProductID=ProductSold.ProductID and invoice_Info.BillNo='" + dr.Cells["Bill No."].Value.ToString() + "'", con);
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

                //DateTime billDate = Convert.ToDateTime(dr.Cells["Bill Date"].Value);
                //DateTime TodayDate = DateTime.Now;
                //var numberOfDays = (TodayDate - billDate).TotalDays;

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
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string strRowNumber = (e.RowIndex + 1).ToString();
            SizeF size = e.Graphics.MeasureString(strRowNumber, this.Font);
            if (DataGridView1.RowHeadersWidth < Convert.ToInt32((size.Width + 20)))
            {
                DataGridView1.RowHeadersWidth = Convert.ToInt32((size.Width + 20));
            }
            Brush b = SystemBrushes.ControlText;
            e.Graphics.DrawString(strRowNumber, this.Font, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2));
        }

        private void TabControl1_Click(object sender, EventArgs e)
        {
            DataGridView1.DataSource = null;
            dtpInvoiceDateFrom.Text = DateTime.Today.ToString();
            dtpInvoiceDateTo.Text = DateTime.Today.ToString();
            GroupBox3.Visible = false;
        }

        private void cmbCustomerName_Format(object sender, ListControlConvertEventArgs e)
        {
            if (object.ReferenceEquals(e.DesiredType, typeof(string)))
            {
                e.Value = e.Value.ToString().Trim();
            }
        }

        private void frmSalesRecord_Load(object sender, EventArgs e)
        {

        }

        //private void btnExport11_Click(object sender, EventArgs e)
        //{
        //    con = new SqlConnection(cs.DBConn);
        //    con.Open();
        //    cmd = new SqlCommand("SELECT RTRIM(Invoice_Info.ID) as [Bill ID],RTRIM(BillNo) as [Bill No.],CONVERT(DateTime,BillDate,105) as [Bill Date],RTRIM(SubTotal) as [SubTotal],RTRIM(VATPer) as [GST %],RTRIM(VATAmount) as [GST Amount],RTRIM(DiscountPer) as [Discount %],RTRIM(DiscountAmount) as [Discount Amount],RTRIM(GrandTotal) as [Grand Total],RTRIM(Cash) as [Cash],RTRIM(Change) as [Change],RTRIM(Currency.ID) as [Currency ID],RTRIM(CurrencyName) as [Currency],Remarks from Invoice_Info,Currency where Invoice_Info.CurrencyID=Currency.ID order by BillDate", con);
        //    SqlDataAdapter myDA = new SqlDataAdapter(cmd);
        //    DataSet myDataSet = new DataSet();
        //    myDA.Fill(myDataSet, "Invoice_Info");
        //    DataTable dt = myDataSet.Tables[0];

        //    Excel.Application xlAppToUpload = new Excel.Application();
        //    xlAppToUpload.Workbooks.Add();

        //    Excel.Worksheet xlWorkSheetToUpload = default(Excel.Worksheet);
        //    xlWorkSheetToUpload = xlAppToUpload.Sheets["Sheet1"];

        //    // SHOW THE EXCEL SHEET. 
        //    // SETTING IT VISIBLE WILL ALLOW YOU TO SEE HOW IT WRITES DATA TO EACH CELL.
        //    xlAppToUpload.Visible = true;

        //    if (dt.Rows.Count > 0)
        //    {
        //        iRowCnt = 4;                      // ROW AT WHICH PRINT WILL START.

        //        // SHOW THE HEADER BOLD AND SET FONT AND SIZE.
        //        xlWorkSheetToUpload.Cells[1, 1].value = "Employee Details";
        //        xlWorkSheetToUpload.Cells[1, 1].FONT.NAME = "Calibri";
        //        xlWorkSheetToUpload.Cells[1, 1].Font.Bold = true;
        //        xlWorkSheetToUpload.Cells[1, 1].Font.Size = 20;

        //        // MERGE CELLS OF THE HEADER.
        //        xlWorkSheetToUpload.Range["A1:E1"].MergeCells = true;

        //        // SHOW COLUMNS ON THE TOP.
        //        xlWorkSheetToUpload.Cells[iRowCnt - 1, 1].value = "Bill ID";
        //        xlWorkSheetToUpload.Cells[iRowCnt - 1, 2].value = "Bill No.";
        //        xlWorkSheetToUpload.Cells[iRowCnt - 1, 3].value = "Bill Date";
        //        xlWorkSheetToUpload.Cells[iRowCnt - 1, 4].value = "GST Amount";
        //        xlWorkSheetToUpload.Cells[iRowCnt - 1, 5].value = "Grand Total";

        //        // NOW WRITE DATA TO EACH CELL.
        //        for (var i = 0; i <= dt.Rows.Count - 1; i++)
        //        {
        //            xlWorkSheetToUpload.Cells[iRowCnt, 1].value = dt.Rows[i]["Bill ID"];
        //            xlWorkSheetToUpload.Cells[iRowCnt, 2].value = dt.Rows[i]["Bill No."];
        //            xlWorkSheetToUpload.Cells[iRowCnt, 3].value = dt.Rows[i]["Bill Date"];
        //            xlWorkSheetToUpload.Cells[iRowCnt, 4].value = dt.Rows[i]["GST Amount"];
        //            xlWorkSheetToUpload.Cells[iRowCnt, 5].value = dt.Rows[i]["Grand Total"];

        //            iRowCnt = iRowCnt + 1;
        //        }

        //        // FINALLY, FORMAT THE EXCEL SHEET USING EXCEL'S AUTOFORMAT FUNCTION.
        //        xlAppToUpload.ActiveCell.Worksheet.Cells[4, 1].AutoFormat(ExcelAutoFormat.xlRangeAutoFormatList2);
        //        xlAppToUpload = null;
        //    }
        //}
    }
}
