using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using RMSCore5.Helper;

namespace RMSCore5
{
    public partial class frmLogin : Form
    {
        ConnectionString cs = new ConnectionString();
        DataTable dt = new DataTable();
        Common common = new Common();

        SqlCommand cmd;
        SqlConnection con;
        DataTable dtable;
        SqlDataAdapter adp;
        DataSet ds;
        SqlDataReader rdr;

        public frmLogin()
        {
            InitializeComponent();
            getUsers();
            //txtPassword.Text = "21@table";
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == "")
            {
                MessageBox.Show("Please enter password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Focus();
                return;
            }
            try
            {
                SqlConnection myConnection = default(SqlConnection);
                myConnection = new SqlConnection(cs.DBConn);
                SqlCommand myCommand = default(SqlCommand);
                myCommand = new SqlCommand("SELECT RTRIM(Username),RTRIM(password),RTRIM(UserType),UserId,IsFestiveMenu FROM Registration,HotelInfo WHERE Username = @username AND password = @UserPassword", myConnection);
                SqlParameter uName = new SqlParameter("@username", SqlDbType.VarChar);
                SqlParameter uPassword = new SqlParameter("@UserPassword", SqlDbType.VarChar);
                uName.Value = cbUsers.SelectedItem.ToString();
                uPassword.Value = txtPassword.Text;
                myCommand.Parameters.Add(uName);
                myCommand.Parameters.Add(uPassword);
                myCommand.Connection.Open();
                SqlDataReader myReader = myCommand.ExecuteReader(CommandBehavior.CloseConnection);

                if (myReader.Read() == true)
                {
                    int i;
                    ProgressBar1.Visible = true;
                    ProgressBar1.Maximum = 5000;
                    ProgressBar1.Minimum = 0;
                    ProgressBar1.Value = 4;
                    ProgressBar1.Step = 1;

                    for (i = 0; i <= 5000; i++)
                    {
                        ProgressBar1.PerformStep();
                    }
                    this.Hide();
                    Global.LoginUserId = Convert.ToInt32(myReader.GetValue(3));
                    Global.UserName = cbUsers.SelectedItem.ToString();
                    Global.UserType = myReader.GetValue(2).ToString();
                    Global.IsFestiveMenu = Convert.ToBoolean(myReader.GetValue(4));

                    //Insert login history
                    common.InsertLoginHistory("Login");

                    frmMainMenu frm = new frmMainMenu();
                    frm.Show();
                    frm.lblUser.Text = cbUsers.SelectedItem.ToString();
                }
                else
                {
                    MessageBox.Show("Login is Failed...Try again !", "Login Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //txtUserName.Clear();
                    txtPassword.Clear();
                    cbUsers.Focus();
                }
                if (myConnection.State == ConnectionState.Open)
                {
                    myConnection.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            ProgressBar1.Visible = false;
            cbUsers.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Dispose();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmChangePassword frm = new frmChangePassword();
            frm.Show();
            frm.txtUserName.Text = "";
            frm.txtNewPassword.Text = "";
            frm.txtOldPassword.Text = "";
            frm.txtConfirmPassword.Text = "";
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmRecoveryPassword frm = new frmRecoveryPassword();
            frm.txtEmail.Focus();
            frm.Show();
        }

        public void getUsers()
        {
            try
            {
                con = new SqlConnection(cs.DBConn);
                con.Open();
                string ct = "select RTRIM(UserName) from Registration";
                cmd = new SqlCommand(ct);
                cmd.Connection = con;
                rdr = cmd.ExecuteReader();
                cbUsers.Items.Clear();

                while (rdr.Read())
                {
                    cbUsers.Items.Add(rdr[0]);
                }
                cbUsers.SelectedIndex = 0;
                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Reason " + ex.Message);
            }
        }
    }
}
