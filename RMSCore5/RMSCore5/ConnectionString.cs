namespace RMSCore5
{
    class ConnectionString
    {
        //public string DBConn = "Data Source=LAPTOP-DEF4ERDJ\\MSSQL;Initial Catalog=RMS_DB;Integrated Security=True";
        public string DBConn = System.Configuration.ConfigurationManager.ConnectionStrings["Rms_Connection"].ConnectionString;

    }
}
