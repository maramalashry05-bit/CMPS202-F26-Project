using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace DBapplication
{
    public class DBManager
    {
        // Change only "Data Source" if your SQL Server name is different (e.g. .\SQLEXPRESS)
        static string DB_Connection_String = @"Data Source=MAROMA;Initial Catalog=SQLAirlines;Integrated Security=True;TrustServerCertificate=True";
        SqlConnection myConnection;

        // The last error message, so a form can show it in a MessageBox
        private string lastError;
        public string LastError
        {
            get { return lastError; }
        }

        public DBManager()
        {
            lastError = "";
            myConnection = new SqlConnection(DB_Connection_String);
            try
            {
                myConnection.Open();
                Console.WriteLine("The DB connection is opened successfully");
            }
            catch (Exception e)
            {
                lastError = e.Message;
                MessageBox.Show("Cannot connect to the database:\n" + e.Message, "Database error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Without parameters (same as the lab template) ----------

        public int ExecuteNonQuery(string query)
        {
            return ExecuteNonQuery(query, null);
        }

        public DataTable ExecuteReader(string query)
        {
            return ExecuteReader(query, null);
        }

        public object ExecuteScalar(string query)
        {
            return ExecuteScalar(query, null);
        }

        // ---------- With parameters (use these for any value typed by the user) ----------

        public int ExecuteNonQuery(string query, Dictionary<string, object> parameters)
        {
            try
            {
                lastError = "";
                SqlCommand myCommand = BuildCommand(query, parameters);
                return myCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

        public DataTable ExecuteReader(string query, Dictionary<string, object> parameters)
        {
            try
            {
                lastError = "";
                SqlCommand myCommand = BuildCommand(query, parameters);
                SqlDataReader reader = myCommand.ExecuteReader();
                if (reader.HasRows)
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    reader.Close();
                    return dt;
                }
                else
                {
                    reader.Close();
                    return null;
                }
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public object ExecuteScalar(string query, Dictionary<string, object> parameters)
        {
            try
            {
                lastError = "";
                SqlCommand myCommand = BuildCommand(query, parameters);
                return myCommand.ExecuteScalar();
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        private SqlCommand BuildCommand(string query, Dictionary<string, object> parameters)
        {
            // A timeout or network error can leave the connection closed or broken: open it again
            if (myConnection.State != ConnectionState.Open)
            {
                myConnection.Close();
                myConnection.Open();
            }
            SqlCommand myCommand = new SqlCommand(query, myConnection);
            if (parameters != null)
            {
                foreach (KeyValuePair<string, object> p in parameters)
                {
                    if (p.Value == null)
                        myCommand.Parameters.AddWithValue(p.Key, DBNull.Value);
                    else
                        myCommand.Parameters.AddWithValue(p.Key, p.Value);
                }
            }
            return myCommand;
        }

        public void CloseConnection()
        {
            try
            {
                myConnection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
