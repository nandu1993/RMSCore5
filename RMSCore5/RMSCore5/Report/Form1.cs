using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RMSCore5.Report
{
    public partial class Form1 : Form
    {
        SqlCommand cmd;
        SqlConnection con;
        DataTable dtable;
        SqlDataAdapter adp;
        DataSet ds;
        ConnectionString cs = new ConnectionString();
        SqlDataReader rdr;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand();
            SqlDataAdapter myDA = new SqlDataAdapter();
            DataSet myDS = new DataSet();
            //The DataSet you created.
            con = new SqlConnection(cs.DBConn);
            cmd.Connection = con;
            //cmd.CommandText = "SELECT * FROM GetViewInvoiceById WHERE BillNo='" + txtBillNumber.Text + "'";
            cmd.CommandText = "SELECT Product.ProductID,ProductSold.Productname,ProductSold.Price,ProductSold.Quantity,ProductSold.TotalAmount from Invoice_Info,ProductSold,Product where Invoice_info.ID = ProductSold.BillID and Product.ProductID = ProductSold.ProductID and invoice_Info.BillNo = '" + txtBillNumber.Text + "'";
            cmd.CommandType = CommandType.Text;
            myDA.SelectCommand = cmd;
            myDA.Fill(myDS, "Invoice_Info");

        }
    }
}
