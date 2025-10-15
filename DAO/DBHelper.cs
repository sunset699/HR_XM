using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DAO
{
    public class DBHelper
    {
        static string str = "Data Source=.;Initial Catalog=HR_DB;Integrated Security=True;Encrypt=False";

        public static int CUD(string sql)
        {
            int result = 0;
            SqlConnection sqlConnection = new SqlConnection(str);
            SqlCommand sqlCommand = new SqlCommand(sql, sqlConnection);
            try
            {
                sqlConnection.Open();
                result = sqlCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                using (StreamWriter streamWriter = new StreamWriter("错误日志.txt", true))
                {
                    streamWriter.WriteLine("错误时间:" + DateTime.Now);
                    streamWriter.WriteLine("错误内容:" + ex.Message);
                }
            }
            finally
            {
                sqlConnection.Close();
            }

            return result;
        }
        public static int CUD(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(str))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }
        public static DataTable Select(string sql)
        {
            SqlConnection sqlConnection = new SqlConnection(str);
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sql, sqlConnection);
            DataTable dataTable = new DataTable();
            try
            {
                sqlDataAdapter.Fill(dataTable);
            }
            catch (Exception ex)
            {

                using (StreamWriter streamWriter = new StreamWriter("错误日志.txt", true))
                {
                    streamWriter.WriteLine("错误时间:" + DateTime.Now);
                    streamWriter.WriteLine("错误内容:" + ex.Message);
                }
            }
            return dataTable;
        }
        public static IDbConnection GetConnection()
        {
            return new SqlConnection(str);
        }
        public static SqlConnection SqlConnection()
        {
            return new SqlConnection(str);
        }


    }
}
