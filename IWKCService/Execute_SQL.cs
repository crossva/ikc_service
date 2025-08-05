using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Npgsql;
using System.Data.Odbc;
using System.Data;
using System.Collections;

namespace IWKCService
{
    public class Execute_SQL
    {
        string USER_DB = "openpg";
        string PASS_DB = "openpgpwd";
        NpgsqlConnection connAccount;
        
        private void OpenConnections(string server, int port, string database_name)
        {
            string connstring = String.Format("Server={0};Port={1};Database={2};User Id={3};Password={4};Encoding=UNICODE;CommandTimeout=1000;",
                server, port, database_name, USER_DB, PASS_DB);
            connAccount = new NpgsqlConnection(connstring);
            connAccount.Open();
        }

        public DataTable GetData(string sql_execute, string server, int port, string database_name)
        {
            OpenConnections(server, port, database_name);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql_execute, connAccount);
            DataSet ds = new DataSet();
            da.Fill(ds);
            DataTable dt = new DataTable();
            dt = ds.Tables[0];
            da.Dispose();
            connAccount.Close();
            connAccount.Dispose();
            connAccount = null;
            return dt;
        }

    }

}