using RMSCore5.Helper;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RMSCore5
{
    public partial class orderInfo : Form
    {
        SqlCommand cmd;
        SqlConnection con;
        DataTable dtable;
        SqlDataAdapter adp;
        DataSet ds;
        ConnectionString cs = new ConnectionString();
        SqlDataReader rdr;
        Control ctrl;
        public orderInfo()
        {
            InitializeComponent();
        }

        //ErrorProvider err = new ErrorProvider();
        //public string orderType;
        //frmOrder orderTable = new frmOrder();
        //frmTheTables table_Forms = new frmTheTables();

        public string Dates, Times;
        private void orderInfo_Load(object sender, EventArgs e)
        {
            HotelID();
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

        private void btnFinish_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtPax.Text == "")
                {
                    MessageBox.Show("Please select pax", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPax.Focus();
                    return;
                }
                
                auto();

                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "InsertOrderPlaceInfo";
                cmd.Parameters.Add("@BillId", SqlDbType.Int).Value = Convert.ToInt32(txtBillID.Text);
                cmd.Parameters.Add("@BillNo", SqlDbType.VarChar).Value = txtBillNo.Text;
                cmd.Parameters.Add("@BillDate", SqlDbType.DateTime).Value = Convert.ToDateTime(txtBillDate.Text);
                cmd.Parameters.Add("@CurrencyID", SqlDbType.Int).Value = Convert.ToInt32("1");
                cmd.Parameters.Add("@HotelID", SqlDbType.Int).Value = Convert.ToInt32(txtHotelID.Text);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = Convert.ToInt32(Global.LoginUserId);
                cmd.Parameters.Add("@TableNumber", SqlDbType.Int).Value = Convert.ToInt32(txtTableNo.Text);
                cmd.Parameters.Add("@NumberOfPerson", SqlDbType.Int).Value = Convert.ToInt32(txtPax.Text);
                cmd.Parameters.Add("@OrderType", SqlDbType.VarChar).Value = txtReceiptType.Text;
                cmd.Parameters.Add("@IsOrderCompleted", SqlDbType.VarChar).Value = false;
                cmd.Connection = con;
                cmd.ExecuteNonQuery();
                con.Close();

                this.Hide();

                frmSales frm = new frmSales();
                frm.txtBillID.Text = Convert.ToString(txtBillID.Text);
                frm.txtBillNo.Text = Convert.ToString(txtBillNo.Text);
                frm.txtPax.Text = Convert.ToString(txtPax.Text);
                frm.txtTableNumber.Text = Convert.ToString(txtTableNo.Text);
                frm.ShowDialog();
                frm.txtSearchProduct.Focus();

                frmMainMenu frmM = new frmMainMenu();
                frmM.Refresh();
                frmM.Invalidate();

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
        private void txtAdultNo_TextChanged(object sender, EventArgs e)
        {
            valAdultNo((Control)sender);
        }

        private void txtChild_TextChanged(object sender, EventArgs e)
        {
            valChildNo((Control)sender);
        }

        void valAdultNo(Control ctrl)
        {
            int num;

            //if (txtAdultNo.Text.Trim().Length == 0) {
            //    txtAdultNo.Text = "1";
            //     err.SetIconAlignment(txtAdultNo, ErrorIconAlignment.MiddleLeft);
            //     err.SetError(txtAdultNo, "");
            //}

            //else if (txtAdultNo.Text.Trim().Length != 0) { 
            //         if (int.TryParse(txtAdultNo.Text, out num) == true)
            //        {
            //            err.SetIconAlignment(txtAdultNo, ErrorIconAlignment.MiddleLeft);
            //            err.SetError(txtAdultNo, "");

            //        }
            //        else {
            //            err.SetIconAlignment(txtAdultNo, ErrorIconAlignment.MiddleLeft);
            //            err.SetError(txtAdultNo, "Input not a number");
            //            return;
            //}
            //}
        }

        void valChildNo(Control ctrl)
        {
            int num;

            //if (txtChild.Text.Trim().Length == 0)
            //{
            //    txtChild.Text = "0";
            //    err.SetIconAlignment(txtChild, ErrorIconAlignment.MiddleLeft);
            //    err.SetError(txtChild, "");

            //}

            ////child textbox contain an input
            //else if (txtChild.Text.Trim().Length != 0)
            //{

            //    if (int.TryParse(txtChild.Text, out num) == true)
            //    {
            //        err.SetIconAlignment(txtChild, ErrorIconAlignment.MiddleLeft);
            //        err.SetError(txtChild, "");

            //    }
            //    else
            //    {
            //        err.SetIconAlignment(txtChild, ErrorIconAlignment.MiddleLeft);
            //        err.SetError(txtChild, "Input not a number");
            //        return;
            //    }
            //}
        }

        private void txtChild_Leave(object sender, EventArgs e)
        {
            valChildNo((Control)sender);
        }

        private void txtAdultNo_Leave(object sender, EventArgs e)
        {
            valAdultNo((Control)sender);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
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
    }
}
