using Microsoft.Data.SqlClient;
using Serilog;
using System.Data;

namespace AgentLogApp.Utils
{
    public static class DbUtil
    {
        public static string GetConnectionString(string dbName,string ip,string port, string userId, string encryptPassword)
        {
            var password = EncryptUtil.Decrypt(encryptPassword);
            return $"Initial Catalog={dbName};Persist Security Info=True;User ID={userId};Password={password};Data Source={ip},{port};Encrypt=true;TrustServerCertificate = true";            
        }

        public static DataSet? GetDataSet(string query, string connectionString)
        {
            using (SqlConnection connection = new(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new(query, connection);
                    SqlDataAdapter adapter = new(command);
                    DataSet dataSet = new();
                    adapter.Fill(dataSet);
                    connection.Close();
                    return dataSet;
                }
                catch (Exception ex)
                {
                    Log.Error(ex.Message);
                    return null;
                }
            }
        }
        public static DataTable? GetDataTable(string query, string connectionString)
        {
            try
            {
                var dataSet = GetDataSet(query, connectionString);
                if (dataSet == null || dataSet.Tables.Count == 0)
                    return null;
                return dataSet.Tables[0];
            }

            catch (Exception ex)
            {
                Log.Error(ex.Message);
                return null;
            }

        }

        public static DataRow? GetDataRow(string query, string connectionString)
        {
            var dataSet = GetDataSet(query, connectionString);
            if (dataSet == null || dataSet.Tables.Count == 0 || dataSet.Tables[0].Rows.Count == 0)
                return null;

            return dataSet.Tables[0].Rows[0];
        }
    }
}
