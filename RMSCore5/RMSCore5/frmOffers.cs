using System;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace RMSCore5
{
    public partial class frmOffers
    {
        SqlCommand cmd;
        SqlConnection con;
        DataTable dtable;
        SqlDataAdapter adp;
        DataSet ds;
        ConnectionString cs = new ConnectionString();
        SqlDataReader rdr;
        public frmOffers()
        {
            InitializeComponent();
            _btnDelete.Name = "btnDelete";
            _btnUpdate.Name = "btnUpdate";
            _btnSave.Name = "btnSave";
            _btnNew.Name = "btnNew";
            _dgw.Name = "dgw";
        }

        private string st2;

        public void Reset()
        {
            dtpFrom.Text = dtpTo.Text = DateTime.Today.ToString();
            cmbOfferType.SelectedIndex = -1;
            txtOfferName.Text = string.Empty;
            txtDiscountPer.Text = string.Empty;
            chkIsActive.Checked = true;
            btnSave.Enabled = true;
            btnDelete.Enabled = false;
            btnUpdate.Enabled = false;
            cmbOfferType.Focus();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Strings.Len(Strings.Trim(cmbOfferType.Text)) == 0)
            {
                MessageBox.Show("Please select offer type", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbOfferType.Focus();
                return;
            }

            if (Strings.Len(Strings.Trim(txtOfferName.Text)) == 0)
            {
                MessageBox.Show("Please enter offer name", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOfferName.Focus();
                return;
            }

            DateTime fromdate = Convert.ToDateTime(dtpFrom.Text);
            DateTime todate1 = Convert.ToDateTime(dtpTo.Text);

            if (fromdate <= todate1)
            {
                TimeSpan daycount = todate1.Subtract(fromdate);
                int dacount1 = Convert.ToInt32(daycount.Days) + 1;
                //MessageBox.Show(Convert.ToString(dacount1));
            }
            else
            {
                MessageBox.Show("From Date Must be Less Than To Date","", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                con = new SqlConnection(cs.DBConn);
                con.Open();
                string ct = "select OfferName from Offers where OfferType='" + cmbOfferType.Text + "' AND IsActive=1";
                cmd = new SqlCommand(ct);
                cmd.Connection = con;
                rdr = cmd.ExecuteReader();

                if (rdr.Read())
                {
                    MessageBox.Show("Record already exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    if ((rdr != null))
                    {
                        rdr.Close();
                    }
                    return;
                }

                if (chkIsActive.Checked == true)
                {
                    st2 = "Yes";
                }
                else
                {
                    st2 = "No";
                }

                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "InsertUpdateOffers";
                cmd.Parameters.Add("@offerId", SqlDbType.Int).Value = 0;
                cmd.Parameters.Add("@offerName", SqlDbType.NVarChar).Value = txtOfferName.Text;
                cmd.Parameters.Add("@offerType", SqlDbType.NVarChar).Value = cmbOfferType.Text;
                cmd.Parameters.Add("@validFrom", SqlDbType.DateTime).Value = Convert.ToDateTime(dtpFrom.Text);
                cmd.Parameters.Add("@validTo", SqlDbType.DateTime).Value = Convert.ToDateTime(dtpTo.Text);
                cmd.Parameters.Add("@isActive", SqlDbType.VarChar).Value = st2;
                cmd.Parameters.Add("@discountPer", SqlDbType.Int).Value = Convert.ToInt32(txtDiscountPer.Text);
                cmd.Connection = con;
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Successfully saved", "Offers", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnSave.Enabled = false;
                Getdata();
                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Getdata()
        {
            try
            {
                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = new SqlCommand("SELECT OfferId,RTRIM(OfferName) AS OfferName,RTRIM(OfferType) AS OfferType,ValidFrom,ValidTo,IsActive,DiscountPer from Offers order by OfferName", con);
                rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                dgw.Rows.Clear();
                while (rdr.Read() == true)
                {
                    DateTime d1 = Convert.ToDateTime(rdr["ValidFrom"]);
                    string validFrom = d1.ToString("dd-MM-yyyy");
                    DateTime d2 = Convert.ToDateTime(rdr["ValidTo"]);
                    string validTo = d2.ToString("dd-MM-yyyy");

                    dgw.Rows.Add(rdr["OfferId"], rdr["OfferType"], rdr["OfferName"], rdr["DiscountPer"], validFrom, validTo, rdr["IsActive"]);
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmPrinterSetting_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SelectNextControl(ActiveControl, true, true, true, false); // for Select Next Control
            }
        }

        private void frmSMSSetting_Load(object sender, EventArgs e)
        {
            Getdata();
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    DeleteRecord();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteRecord()
        {
            try
            {
                int RowsAffected = 0;
                con = new SqlConnection(cs.DBConn);
                con.Open();
                string cq = "delete from Offers where OfferId=" + txtID.Text + "";
                cmd = new SqlCommand(cq);
                cmd.Connection = con;
                RowsAffected = cmd.ExecuteNonQuery();
                if (RowsAffected > 0)
                {
                    MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Reset();
                    Getdata();
                }
                else
                {
                    MessageBox.Show("No Record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Reset();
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

        private void dgw_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                if (dgw.Rows.Count > 0)
                {
                    var dr = dgw.SelectedRows[0];
                    txtID.Text = dr.Cells["OfferId"].Value.ToString();
                    cmbOfferType.Text = dr.Cells["OfferType"].Value.ToString();
                    txtOfferName.Text = dr.Cells["OfferName"].Value.ToString();
                    dtpFrom.Text = dr.Cells["ValidFrom"].Value.ToString();
                    dtpTo.Text = dr.Cells["ValidTo"].Value.ToString();
                    txtDiscountPer.Text = dr.Cells["DiscountPer"].Value.ToString();
                    chkIsActive.Checked = dr.Cells["IsActive"].Value.ToString() == "Yes" ? true : false;
                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                    btnSave.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgw_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string strRowNumber = (e.RowIndex + 1).ToString();
            var size = e.Graphics.MeasureString(strRowNumber, Font);
            if (dgw.RowHeadersWidth < Convert.ToInt32(size.Width + 20f))
            {
                dgw.RowHeadersWidth = Convert.ToInt32(size.Width + 20f);
            }

            var b = SystemBrushes.ControlText;
            e.Graphics.DrawString(strRowNumber, Font, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + (e.RowBounds.Height - size.Height) / 2f);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (Strings.Len(Strings.Trim(cmbOfferType.Text)) == 0)
            {
                MessageBox.Show("Please select offer type", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbOfferType.Focus();
                return;
            }

            if (Strings.Len(Strings.Trim(txtOfferName.Text)) == 0)
            {
                MessageBox.Show("Please enter offer name", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOfferName.Focus();
                return;
            }

            DateTime fromdate = Convert.ToDateTime(dtpFrom.Text);
            DateTime todate1 = Convert.ToDateTime(dtpTo.Text);

            if (fromdate <= todate1)
            {
                TimeSpan daycount = todate1.Subtract(fromdate);
                int dacount1 = Convert.ToInt32(daycount.Days) + 1;
                //MessageBox.Show(Convert.ToString(dacount1));
            }
            else
            {
                MessageBox.Show("From Date Must be Less Than To Date", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (chkIsActive.Checked == true)
                {
                    st2 = "Yes";
                }
                else
                {
                    st2 = "No";
                }

                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "InsertUpdateOffers";
                cmd.Parameters.Add("@offerId", SqlDbType.Int).Value = txtID.Text;
                cmd.Parameters.Add("@offerName", SqlDbType.NVarChar).Value = txtOfferName.Text;
                cmd.Parameters.Add("@offerType", SqlDbType.NVarChar).Value = cmbOfferType.Text;
                cmd.Parameters.Add("@validFrom", SqlDbType.DateTime).Value = Convert.ToDateTime(dtpFrom.Text);
                cmd.Parameters.Add("@validTo", SqlDbType.DateTime).Value = Convert.ToDateTime(dtpTo.Text);
                cmd.Parameters.Add("@isActive", SqlDbType.VarChar).Value = st2;
                cmd.Parameters.Add("@discountPer", SqlDbType.Int).Value = Convert.ToInt32(txtDiscountPer.Text);
                cmd.Connection = con;
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Successfully updated", "Offers", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnUpdate.Enabled = false;
                Getdata();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dateTimePicker_CloseUp(object sender, EventArgs e)
        {
            DateTime fromdate = Convert.ToDateTime(dtpFrom.Text);
            DateTime todate1 = Convert.ToDateTime(dtpTo.Text);

            if (fromdate <= todate1)
            {
                TimeSpan daycount = todate1.Subtract(fromdate);
                int dacount1 = Convert.ToInt32(daycount.Days) + 1;
            }
            else
            {
                MessageBox.Show("From Date Must be Less Than To Date", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}