using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace RMSCore5.Helper
{
    public class Common
    {
        SqlDataReader rdr;
        DataTable dtable = new DataTable();
        SqlConnection con;
        SqlCommand cmd = null;
        DataTable dt = new DataTable();
        ConnectionString cs = new ConnectionString();
        public void InsertLoginHistory(string type)
        {
            con = new SqlConnection(cs.DBConn);
            con.Open();

            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "InserLoginHistory";
            cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = Global.LoginUserId;
            cmd.Parameters.Add("@type", SqlDbType.NVarChar).Value = type;
            cmd.Connection = con;
            cmd.ExecuteReader();
            con.Close();

            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }

        public string GetUniqueKey(int maxSize)
        {
        GetUniqueId:
            string unique_Name = string.Empty;
            char[] chars = new char[62];
            chars = "123456789".ToCharArray();
            byte[] data = new byte[1];
            RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider();
            crypto.GetNonZeroBytes(data);
            data = new byte[maxSize];
            crypto.GetNonZeroBytes(data);
            StringBuilder result = new StringBuilder(maxSize);
            foreach (byte b in data)
            {
                result.Append(chars[b % (chars.Length)]);
            }
            unique_Name = "C-"+ result.ToString();

            con = new SqlConnection(cs.DBConn);
            con.Open();
            string ct = "select CustomerId from Customer where CustomerId=@find";

            cmd = new SqlCommand(ct);
            cmd.Connection = con;
            cmd.Parameters.Add(new SqlParameter("@find", System.Data.SqlDbType.NChar, 30, "CustomerId"));
            cmd.Parameters["@find"].Value = unique_Name;
            rdr = cmd.ExecuteReader();

            if (rdr.Read())
            {

                if ((rdr != null))
                {
                    rdr.Close();
                }
                goto GetUniqueId;
            }

            return unique_Name;
        }

        public DataSet GetData(string no)
        {
            cmd = new SqlCommand();
            SqlDataAdapter myDA = new SqlDataAdapter();
            DataSet myDS = new DataSet();
            //The DataSet you created.
            con = new SqlConnection(cs.DBConn);
            cmd.Connection = con;
            //cmd.CommandText = "SELECT BillNo,BillDate,SubTotal,VATPer,VATAmount,DiscountPer,DiscountAmount,GrandTotal,Cash,Change,Remarks,CurrencyID,HotelID,BillID,ProductID,ProductName,Quantity,Price,TotalAmount,CurrencyName,HotelName, Address, ContactNo, ContactNo1, Email, TIN, STNo, Logo from invoice_info,productsold,Currency,HotelInfo where invoice_info.ID=productsold.BillID and invoice_info.CurrencyID=Currency.ID and invoice_info.HotelID=HotelInfo.ID and Invoice_info.BillNo='" + txtBillNo.Text + "'";
            cmd.CommandText = "SELECT * FROM GetViewInvoiceById WHERE BillNo='" + no + "'";
            cmd.CommandType = CommandType.Text;
            myDA.SelectCommand = cmd;
            myDA.Fill(myDS, "Invoice_Info");

            return myDS;
        }

        public DataSet GetInvoiceDataByNumber(string invoiceNumber)
        {
            cmd = new SqlCommand();
            SqlDataAdapter myDA = new SqlDataAdapter();
            DataSet myDS = new DataSet();
            //The DataSet you created.
            con = new SqlConnection(cs.DBConn);
            cmd.Connection = con;
            cmd.CommandText = "GetInvoiceDataByNumber";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@BillNo", SqlDbType.NVarChar).Value = invoiceNumber;
            myDA.SelectCommand = cmd;
            myDA.Fill(myDS, "Invoice_Info");

            return myDS;
        }

        public static string GetColumnName(int index)
        {
            const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            var value = "";

            if (index >= letters.Length)
                value += letters[index / letters.Length - 1];

            value += letters[index % letters.Length-1];

            return value;
        }

        public string GetPrinterName()
        {
            string printerName = string.Empty;

            con = new SqlConnection(cs.DBConn);
            con.Open();
            cmd = con.CreateCommand();
            cmd.CommandText = "SELECT RTRIM(PrinterName) from PosPrinterSetting where PrinterType='Invoice Printer' and IsEnabled='Yes'";
            rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                printerName = rdr.GetValue(0).ToString();
            }
            if ((rdr != null))
            {
                rdr.Close();
            }
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

            return printerName;
        }

        public string GetDiscountValue(string offerType)
        {
            string value = "0";

            con = new SqlConnection(cs.DBConn);
            con.Open();
            cmd = con.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "GetOffer";
            cmd.Parameters.Add("@offerType", SqlDbType.NVarChar).Value = Convert.ToString(offerType);
            //cmd.CommandText = "SELECT DiscountPer from Offers where OfferType='"+ offerType + "' and IsActive='Yes'";
            rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                value = Convert.ToString(rdr.GetValue(0));
            }
            if ((rdr != null))
            {
                rdr.Close();
            }
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

            return value;
        }

        public void Backup()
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
                    //MessageBox.Show(@"database backup successfully to - " + Environment.NewLine + @"" + temp_Name + "", "Backup Database - 21 Table Restaurant", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "BACKUP DATABASE RMS_DB TO DISK = '" + temp_Name + "'";
                    cmd.Connection = con;
                    cmd.ExecuteNonQuery();
                    //MessageBox.Show(@"database backup successfully to - " + Environment.NewLine + @"" + temp_Name + "", "Backup Database - 21 Table Restaurant", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                string[] files = Directory.GetFiles(dbBackupPath);

                foreach (string file in files)
                {
                    FileInfo fi = new FileInfo(file);
                    if (fi.CreationTime < DateTime.Now.AddDays(-10))
                    {
                        //fi.CopyTo(destFile,true);
                        fi.Delete();
                    }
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
    }
}
