using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace VibrantLib.Classes.oracle
{
    public class OracleDb
    {
        public static DataTable get_Table(string Query, string ConString)
        {
            DataTable dt = null;
            try
            {
                using (SqlConnection con = new SqlConnection(ConString))
                {
                    con.Open();

                    if (GWControl.DBQUERY_LOG == 1)
                    {
                        StackTrace stackTrace = new StackTrace();
                        MethodBase methodBase = stackTrace.GetFrame(1).GetMethod();
                        LogQuery(methodBase.Name, stackTrace.GetFrame(1).GetMethod().DeclaringType.Name, Query);
                    }

                    SqlCommand com = new SqlCommand(Query, con);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    if (ds != null)
                    {
                        dt = ds.Tables[0];
                    }
                    con.Close();
                }
            }
            catch (Exception)
            {
                throw;
            }
            return dt;
        }

        public static DataTable get_TableWL(string Query, string ConString)
        {
            DataTable dt = null;
            try
            {
                using (SqlConnection con = new SqlConnection(ConString))
                {
                    con.Open();                  
                    SqlCommand com = new SqlCommand(Query, con);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    if (ds != null)
                    {
                        dt = ds.Tables[0];
                    }
                    con.Close();
                }
            }
            catch (Exception)
            {
                throw;
            }
            return dt;
        }


        public static DataRow get_DataRow(string Query, string ConString)
        {
            DataRow dr = null;
            try
            {
                using (SqlConnection con = new SqlConnection(ConString))
                {

                    con.Open();
                    if (GWControl.DBQUERY_LOG == 1)
                    {
                        StackTrace stackTrace = new StackTrace();
                        MethodBase methodBase = stackTrace.GetFrame(1).GetMethod();
                        LogQuery(methodBase.Name, stackTrace.GetFrame(1).GetMethod().DeclaringType.Name, Query);
                    }

                    SqlCommand com = new SqlCommand(Query, con);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    if (ds != null && ds.Tables[0].Rows.Count > 0)
                    {
                        dr = ds.Tables[0].Rows[0];
                    }
                    con.Close();
                }
            }
            catch (Exception)
            {
                throw;
            }
            return dr;
        }


        public static DataRow get_DataRowWL(string Query, string ConString)
        {
            DataRow dr = null;
            try
            {
                using (SqlConnection con = new SqlConnection(ConString))
                {

                    con.Open();                   
                    SqlCommand com = new SqlCommand(Query, con);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    if (ds != null && ds.Tables[0].Rows.Count > 0)
                    {
                        dr = ds.Tables[0].Rows[0];
                    }
                    con.Close();
                }
            }
            catch (Exception)
            {
                throw;
            }
            return dr;
        }

        public static DataSet get_Dataset(string Query, string ConString)
        {
            DataSet ds = null;
            try
            {
                using (SqlConnection con = new SqlConnection(ConString))
                {

                    con.Open();
                    if (GWControl.DBQUERY_LOG == 1)
                    {
                        StackTrace stackTrace = new StackTrace();
                        MethodBase methodBase = stackTrace.GetFrame(1).GetMethod();
                        LogQuery(methodBase.Name, stackTrace.GetFrame(1).GetMethod().DeclaringType.Name, Query);
                    }
                    SqlCommand com = new SqlCommand(Query, con);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    ds = new DataSet();
                    da.Fill(ds);
                    con.Close();
                }
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }


        public static DataSet get_DatasetWL(string Query, string ConString)
        {
            DataSet ds = null;
            try
            {
                using (SqlConnection con = new SqlConnection(ConString))
                {
                    con.Open();                   
                    SqlCommand com = new SqlCommand(Query, con);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    ds = new DataSet();
                    da.Fill(ds);
                    con.Close();
                }
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }


        public static string get_String(string Query, string ConString)
        {
            string val = "";
            try
            {
                using (SqlConnection con = new SqlConnection(ConString))
                {
                    con.Open();
                    if (GWControl.DBQUERY_LOG == 1)
                    {
                        StackTrace stackTrace = new StackTrace();
                        MethodBase methodBase = stackTrace.GetFrame(1).GetMethod();
                        LogQuery(methodBase.Name, stackTrace.GetFrame(1).GetMethod().DeclaringType.Name, Query);
                    }
                    SqlCommand com = new SqlCommand(Query, con);
                    object data = com.ExecuteScalar();
                    if (data != null)
                    {
                        val = data.ToString();
                    }
                    con.Close();
                }
                return val;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static string get_StringWL(string Query, string ConString)
        {
            string val = "";
            try
            {
                using (SqlConnection con = new SqlConnection(ConString))
                {
                    con.Open();                    
                    SqlCommand com = new SqlCommand(Query, con);
                    object data = com.ExecuteScalar();
                    if (data != null)
                    {
                        val = data.ToString();
                    }
                    con.Close();
                }
                return val;
            }
            catch (Exception)
            {
                throw;
            }
        }



        public static int ExecuteNonQuery(string Query, string ConString)
        {
            int RowCount = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(ConString))
                {

                    con.Open();
                    if (GWControl.DBQUERY_LOG == 1)
                    {
                        StackTrace stackTrace = new StackTrace();
                        MethodBase methodBase = stackTrace.GetFrame(1).GetMethod();
                        LogQuery(methodBase.Name, stackTrace.GetFrame(1).GetMethod().DeclaringType.Name, Query);
                    }
                    SqlCommand com = new SqlCommand(Query, con);
                    RowCount = com.ExecuteNonQuery();
                    con.Close();
                }
                return RowCount;
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public static void LogQuery(string MethodName, string Class, string Query)
        {
            WriteToFile("===Class=>" + Class + " ===Method=>" + MethodName + "==== " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt") + " ====="+Constr.EXEDate);
            WriteToFile(Query);
        }
        private static void WriteToFile(string text)
        {
            try
            {
                string path = "QueryLog.txt";
                using (StreamWriter writer = new StreamWriter(path, true))
                {
                    writer.WriteLine(string.Format(text));
                    writer.Close();
                }
            }
            catch (Exception ex)
            {
            }
        }


    }
}
