using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMSCore5.Helper
{
    public class StoredProcedure
    {
        public static DataSet Call1(string StoredProcedureName, List<StoredProcedureParameter> Parameters)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Rms_Connection"].ConnectionString);
            SqlCommand cmd = new SqlCommand(StoredProcedureName, con);
            cmd.CommandType = CommandType.StoredProcedure;
            for (var i = 0; i < Parameters.Count; i++)
            {
                cmd.Parameters.AddWithValue(Parameters[i].Key, Parameters[i].Value);
            }
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public static DataSet Call(string StoredProcedureName, List<StoredProcedureParameter> Parameters)
        {
            SqlConnection sqlCon = null;
            string con = ConfigurationManager.ConnectionStrings["Rms_Connection"].ConnectionString;
            using (sqlCon = new SqlConnection(con))
            {
                sqlCon.Open();
                SqlCommand cmd = new SqlCommand(StoredProcedureName, sqlCon);
                cmd.CommandType = CommandType.StoredProcedure;
                for (var i = 0; i < Parameters.Count; i++)
                {
                    cmd.Parameters.AddWithValue(Parameters[i].Key, Parameters[i].Value);
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (sqlCon.State == ConnectionState.Open)
                {
                    cmd.Dispose();
                    sqlCon.Close();
                    sqlCon.Dispose();
                }
                return ds;
            }
        }

        public static bool HasRow(DataSet ds)
        {
            if (ds != null)
            {
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }

    public class StoredProcedureParameter
    {
        public string Key { get; set; }
        public object Value { get; set; }
        public bool IsRequired { get; set; }
    }

}
