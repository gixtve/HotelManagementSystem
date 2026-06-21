using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace HotelSystem
{
    public static class DB
    {
        
        private static string connString = @"Data Source=DESKTOP-39O5O0A;Initial Catalog=ИСГК; Integrated Security=SSPI;";

       
        public static DataTable GetTable(string sql, SqlParameter[] parameters = null)
        {
            DataTable table = new DataTable();
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                if (parameters != null) cmd.Parameters.AddRange(parameters);

                conn.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(table);
            }
            return table;
        }

        
        public static void Execute(string sql, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                if (parameters != null) cmd.Parameters.AddRange(parameters);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public static object GetScalar(string sql, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                if (parameters != null) cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        
        public static T GetScalar<T>(string sql, SqlParameter[] parameters = null)
        {
            object result = GetScalar(sql, parameters);
            if (result == DBNull.Value || result == null)
                return default(T);
            return (T)Convert.ChangeType(result, typeof(T));
        }

    }
}

