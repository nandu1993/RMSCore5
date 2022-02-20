using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Data.SqlClient;
using Excel = Microsoft.Office.Interop.Excel;
using RMSCore5.Helper;

namespace RMSCore5
{
    public partial class frmSalesReport : Form
    {
        SqlCommand cmd;
        SqlConnection con;
        ConnectionString cs = new ConnectionString();
        SqlDataReader rdr;
        public frmSalesReport()
        {
            InitializeComponent();
        }

        private void frmSalesReport_Load(object sender, EventArgs e)
        {
            FillMonths();
        }

        private void tabControl1_Click(object sender, EventArgs e)
        {
            dtpInvoiceDateFrom.Text = System.DateTime.Today.ToString();
            dtpInvoiceDateTo.Text = System.DateTime.Today.ToString();
            cmbMonth.Text = "";
            dataGridDate.DataSource = null;
            dataGridMonth.DataSource = null;
            dtpInvoiceDayWiseDateFrom.Text = System.DateTime.Today.ToString();
            dtpInvoiceDayWiseDateTo.Text = System.DateTime.Today.ToString();
            dataGridDateDayWise.DataSource = null;
            txtAllInvoiceTotalByDate.Text = txtAllInvoiceTotalByMonth.Text = txtAllInvoiceTotalByDateDayWaise.Text = "0";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Cursor = Cursors.Default;
            timer1.Enabled = false;
        }

        #region Report By Date
        private void btnGetDataDate_Click(object sender, EventArgs e)
        {
            DataSet ds = GetSaleReport("ByDate");
            if (ds != null)
            {
                dataGridDate.DataSource = ds.Tables["Invoice_Info"].DefaultView;
                double sum = 0;

                foreach (DataGridViewRow r in this.dataGridDate.Rows)
                {
                    double i = Convert.ToDouble(r.Cells["Grand Total"].Value); 
                    sum = sum + i;
                }
                sum = Math.Round(sum, 2);
                txtAllInvoiceTotalByDate.Text = sum.ToString();
            }
            else
            {
                MessageBox.Show("No record found", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void btnResetDate_Click(object sender, EventArgs e)
        {
            dtpInvoiceDateFrom.Text = System.DateTime.Today.ToString();
            dtpInvoiceDateTo.Text = System.DateTime.Today.ToString();
            dataGridDate.DataSource = null;
            txtAllInvoiceTotalByDate.Text = "0";
        }

        private void btnExportDate_Click(object sender, EventArgs e)
        {
            if (dataGridDate.DataSource == null)
            {
                MessageBox.Show("Sorry nothing to export into excel sheet..", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ExportSalesReport(dataGridDate);
        }
        #endregion

        #region Report By Month
        private void btnGetDataMonth_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbMonth.Text == "")
                {
                    MessageBox.Show("Please select month", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cmbMonth.Focus();
                    return;
                }
                DataSet ds = GetSaleReport("ByMonth");
                if (ds != null)
                {
                    dataGridMonth.DataSource = ds.Tables["Invoice_Info"].DefaultView;
                    double sum = 0;

                    foreach (DataGridViewRow r in this.dataGridMonth.Rows)
                    {
                        double i = Convert.ToDouble(r.Cells["Grand Total"].Value);
                        sum = sum + i;
                    }
                    sum = Math.Round(sum, 2);
                    txtAllInvoiceTotalByMonth.Text = sum.ToString();
                }
                else
                {
                    MessageBox.Show("No record found", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnResetMonth_Click(object sender, EventArgs e)
        {
            cmbMonth.Text = "";
            dataGridMonth.DataSource = null;
            txtAllInvoiceTotalByMonth.Text = "0";
        }

        private void btnExportMonth_Click(object sender, EventArgs e)
        {
            if (dataGridMonth.DataSource == null)
            {
                MessageBox.Show("Sorry nothing to export into excel sheet..", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ExportSalesReport(dataGridMonth);
        }
        #endregion

        #region Report By Date(Day Wise)
        private void btnGetDataDateDayWise_Click(object sender, EventArgs e)
        {
            DataSet ds = GetSaleReport("ByDateDayWise");
            if (ds != null)
            {
                dataGridDateDayWise.DataSource = ds.Tables["Invoice_Info"].DefaultView;
                double sum = 0;

                foreach (DataGridViewRow r in this.dataGridDateDayWise.Rows)
                {
                    double i = Convert.ToDouble(r.Cells["Grand Total"].Value);
                    sum = sum + i;
                }
                sum = Math.Round(sum, 2);
                txtAllInvoiceTotalByDateDayWaise.Text = sum.ToString();
            }
            else
            {
                MessageBox.Show("No record found", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void btnResetDateDayWise_Click(object sender, EventArgs e)
        {
            dtpInvoiceDayWiseDateFrom.Text = System.DateTime.Today.ToString();
            dtpInvoiceDayWiseDateTo.Text = System.DateTime.Today.ToString();
            dataGridDateDayWise.DataSource = null;
            txtAllInvoiceTotalByDateDayWaise.Text = "0";
        }

        private void btnExportDateDayWise_Click(object sender, EventArgs e)
        {
            if (dataGridDateDayWise.DataSource == null)
            {
                MessageBox.Show("Sorry nothing to export into excel sheet..", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ExportSalesReport(dataGridDateDayWise);
        } 
        #endregion

        #region Public Method
        public void FillMonths()
        {
            try
            {
                try
                {
                    cmbMonth.Items.Clear();
                    string[] monthNames = (new System.Globalization.CultureInfo("en-US")).DateTimeFormat.MonthNames;
                    monthNames = monthNames.Where(x => !string.IsNullOrEmpty(x)).ToArray();
                    cmbMonth.DataSource = monthNames;
                    cmbMonth.SelectedIndex = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public DataSet GetSaleReport(string reportType)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                timer1.Enabled = true;
                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetSalesRecord";
                if(reportType == "ByDate")
                {
                    cmd.Parameters.Add("@dateFrom", SqlDbType.DateTime).Value = dtpInvoiceDateFrom.Value.Date;
                    cmd.Parameters.Add("@dateTo", SqlDbType.DateTime).Value = dtpInvoiceDateTo.Value.Date;
                }
                else
                {
                    cmd.Parameters.Add("@dateFrom", SqlDbType.DateTime).Value = dtpInvoiceDayWiseDateFrom.Value.Date;
                    cmd.Parameters.Add("@dateTo", SqlDbType.DateTime).Value = dtpInvoiceDayWiseDateTo.Value.Date;
                }
                cmd.Parameters.Add("@monthName", SqlDbType.NVarChar).Value = cmbMonth.Text;
                cmd.Parameters.Add("@reportType", SqlDbType.NVarChar).Value = reportType;
                cmd.Connection = con;
                cmd.ExecuteNonQuery();
                SqlDataAdapter myDA = new SqlDataAdapter(cmd);
                DataSet dsReport = new DataSet();
                myDA.Fill(dsReport, "Invoice_Info");
                con.Close();

                return dsReport;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public void ExportSalesReport(DataGridView dgView)
        {
            int gridColumnCount = dgView.Columns.Count;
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

                rowsTotal = dgView.RowCount - 1;
                colsTotal = dgView.Columns.Count - 1;
                var _with1 = excelWorksheet;
                _with1.Cells.Select();
                _with1.Cells.Delete();
                for (iC = 0; iC <= colsTotal; iC++)
                {
                    _with1.Cells[1, iC + 1].Value = dgView.Columns[iC].HeaderText;
                }
                for (I = 0; I <= rowsTotal - 1; I++)
                {
                    for (j = 0; j <= colsTotal; j++)
                    {
                        _with1.Cells[I + 2, j + 1].value = dgView.Rows[I].Cells[j].Value;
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
        #endregion

    }
}
