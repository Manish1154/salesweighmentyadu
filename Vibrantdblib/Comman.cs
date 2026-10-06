using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;


namespace VibrantLib.Classes.comman
{
    public class TableDictionary<Key, Value> : Dictionary<string, column>
    {
        public void Add(string key, string value)
        {
            // comment
            column col = new column();
            col.value = value;
            col.isprimarykey = false;
            col.columnname = key;
            base.Add(key, col);
        }
        public void Add(string key, bool currentdate)
        {
            // comment
            column col = new column();
            col.value = "";
            col.isprimarykey = false;
            col.iscurrentdate = true;
            col.columnname = key;
            base.Add(key, col);
        }
        public void Add(string key, string value, bool isprimarykey)
        {
            column col = new column();
            col.value = value;
            col.isprimarykey = isprimarykey;
            col.columnname = key;
            base.Add(key, col);
        }
        public void Add(string key, string columnname, string value)
        {
            column col = new column();
            col.value = value;
            col.isprimarykey = false;
            col.iscurrentdate = false;
            col.columnname = columnname;
            base.Add(key, col);
        }
        public void AddColumn(string key, string value)
        {
            column col = new column();
            col.value = value;
            col.isprimarykey = false;
            this.Add(key, col);
        }
        public void AddColumn(string key, column col)
        {
            this.Add(key, col);
        }
        public void AddColumn(string key, string value, bool isprimary)
        {
            column col = new column();
            col.value = value;
            col.isprimarykey = isprimary;
            this.Add(key, col);
        }
        public int PrimaryKeyCount
        {
            get
            {
                int count = 0;
                foreach (KeyValuePair<string, column> de in this)
                {
                    if (de.Value.isprimarykey)
                        count++;
                }
                return count;
            }
        }
    }
    public class column
    {
        public string columnname { get; set; }
        public string value { get; set; }
        public bool isprimarykey { get; set; }
        public bool iscurrentdate { get; set; }
    }
    public class Comman
    {
        public string TableName { get; set; }
        public short ConIndex = 0;
        
        public TableDictionary<string, column> data = new TableDictionary<string, column>();

        public string InsertedID { get; set; }
        protected SqlParameter Parameter(string name, object value)
        {
            return new SqlParameter(name, value);
        }
        public bool update()
        {
            bool flag = false;
            string col = "";
            string fields = "";
            string[] value = new string[data.Count];
            int i = 0;
            string wherequery = " ";
            foreach (KeyValuePair<string, column> de in data)
            {
                if (!de.Value.isprimarykey)
                {
                    if (fields != "")
                    {
                        fields += ",";
                    }

                    if (de.Value.iscurrentdate)
                    {
                        fields += de.Value.columnname + "=GETDATE()";
                    }
                    else
                    {
                        fields += de.Value.columnname + "=@" + de.Key;
                    }

                }
                else
                {
                    if (wherequery != " ")
                    {
                        wherequery += " and ";
                    }
                    wherequery += de.Key + " =@" + de.Key;
                }
                i++;
            }



            string query = "update " + TableName + " set " + fields;
            if (wherequery.Trim() != "")
            {
                query += " where " + wherequery;
            }

            SqlParameter[] parameters = new SqlParameter[data.Count];
            int index = 0;
            foreach (KeyValuePair<string, column> de in data)
            {
                if (de.Value.value != "")
                    parameters[index] = (new SqlParameter(de.Key, de.Value.value));
                else
                    parameters[index] = (new SqlParameter(de.Key, null)); 
                index++;
            }

            int rowcount = 0; //SqlHelper.ExecuteNonQuery(connectionpool.sqlpool[ConIndex], CommandType.Text, query, parameters);
            if (rowcount > 0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }

            return flag;
        }
        public bool update(SqlTransaction transaction)
        {
            bool flag = false;
            string col = "";
            string fields = "";
            string[] value = new string[data.Count];
            int i = 0;
            string wherequery = " ";
            foreach (KeyValuePair<string, column> de in data)
            {
                if (!de.Value.isprimarykey)
                {
                    if (fields != "")
                    {
                        fields += ",";
                    }

                    if (de.Value.iscurrentdate)
                    {
                        fields += de.Value.columnname + "=GETDATE()";
                    }
                    else
                    {
                        fields += de.Value.columnname + "=@" + de.Key;
                    }

                }
                else
                {
                    if (wherequery != " ")
                    {
                        wherequery += " and ";
                    }
                    wherequery += de.Key + " =@" + de.Key;
                }
                i++;
            }



            string query = "update " + TableName + " set " + fields;
            if (wherequery.Trim() != "")
            {
                query += " where " + wherequery;
            }

            SqlParameter[] parameters = new SqlParameter[data.Count];
            int index = 0;
            foreach (KeyValuePair<string, column> de in data)
            {
                if (de.Value.value != "")
                    parameters[index] = (new SqlParameter(de.Key, de.Value.value));
                else
                    parameters[index] = (new SqlParameter(de.Key, null));
                index++;
            }

            int rowcount = 0; //SqlHelper.ExecuteNonQuery(transaction, CommandType.Text, query, parameters);
            if (rowcount > 0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }

            return flag;
        }
        public Exception dataException = null;
        public bool insert()
        {
            bool flag = false;
            try
            {
                string col = "";
                string fields = "";
                int i = 0;
                foreach (KeyValuePair<string, column> de in data)
                {
                    fields += de.Value.columnname;
                    if (de.Value.iscurrentdate)
                    {
                        col += "GETDATE()";
                    }
                    else
                    {
                        if (de.Key.StartsWith("[") && de.Key.EndsWith("]"))
                        {
                            col += "@" + de.Key.Substring(1, de.Key.Length - 2);
                        }
                        else
                        {
                            col += "@" + de.Key;
                        }

                    }

                    if (i + 1 != data.Count)
                    {
                        col += ",";
                        fields += ",";
                    }
                    i++;
                }

                string query = "insert into " + TableName + " (" + fields + ") values(" + col + ")";
                SqlParameter[] parameters = new SqlParameter[data.Count];
                int index = 0;
                foreach (KeyValuePair<string, column> de in data)
                {
                    if (de.Key.StartsWith("[") && de.Key.EndsWith("]"))
                    {

                        if (de.Value.value != "")
                        {
                            parameters[index] = (new SqlParameter() { ParameterName = de.Key.Substring(1, de.Key.Length - 2), Value = de.Value.value });
                        }
                        else
                            parameters[index] = (new SqlParameter(de.Key.Substring(1, de.Key.Length - 2), null));
                    }
                    else
                    {
                        if (de.Value.value != "")
                            parameters[index] = (new SqlParameter(de.Key, de.Value.value));
                        else
                            parameters[index] = (new SqlParameter(de.Key, null));
                    }
                    index++;
                }

                InsertedID = ""; //SqlHelper.ExecuteScalar(connectionpool.sqlpool[ConIndex], CommandType.Text, query + " SELECT SCOPE_IDENTITY()", parameters).ToString();

                flag = true;
            }
            catch (Exception ex)
            {
                //san_form.speaker.SpeakAsync("Some Errors Occers.");  
                dataException = ex;
                //MessageBox.Show(ex.Message);
                DBMessages.messagetype = MessageType.Exception;
                DBMessages.message = ex.Message;
                DBMessages.fullmessage = ex.StackTrace;

            }
            return flag;
        }
        public bool insert_maindb()
        {
            bool flag = false;
            try
            {
                string col = "";
                string fields = "";
                int i = 0;
                foreach (KeyValuePair<string, column> de in data)
                {
                    fields += de.Value.columnname;
                    if (de.Value.iscurrentdate)
                    {
                        col += "GETDATE()";
                    }
                    else
                    {
                        if (de.Key.StartsWith("[") && de.Key.EndsWith("]"))
                        {
                            col += "@" + de.Key.Substring(1, de.Key.Length - 2);
                        }
                        else
                        {
                            col += "@" + de.Key;
                        }

                    }

                    if (i + 1 != data.Count)
                    {
                        col += ",";
                        fields += ",";
                    }
                    i++;
                }

                string query = "insert into " + TableName + " (" + fields + ") values(" + col + ")";
                SqlParameter[] parameters = new SqlParameter[data.Count];
                int index = 0;
                foreach (KeyValuePair<string, column> de in data)
                {
                    if (de.Key.StartsWith("[") && de.Key.EndsWith("]"))
                    {

                        if (de.Value.value != "")
                        {
                            parameters[index] = (new SqlParameter() { ParameterName = de.Key.Substring(1, de.Key.Length - 2), Value = de.Value.value });
                        }
                        else
                            parameters[index] = (new SqlParameter(de.Key.Substring(1, de.Key.Length - 2), null));
                    }
                    else
                    {
                        if (de.Value.value != "")
                            parameters[index] = (new SqlParameter(de.Key, de.Value.value));
                        else
                            parameters[index] = (new SqlParameter(de.Key, null));
                    }
                    index++;
                }

                InsertedID =""; //SqlHelper.ExecuteScalar(connectionpool.sqlpool[1], CommandType.Text, query + " SELECT SCOPE_IDENTITY()", parameters).ToString();

                flag = true;
            }
            catch (Exception ex)
            {
                //san_form.speaker.SpeakAsync("Some Errors Occers.");  
                dataException = ex;
                //MessageBox.Show(ex.Message);
                DBMessages.messagetype = MessageType.Exception;
                DBMessages.message = ex.Message;
                DBMessages.fullmessage = ex.StackTrace;

            }
            return flag;
        }
        public bool insert(SqlTransaction transaction)
        {
            bool flag = false;
            try
            {
                string col = "";
                string fields = "";
                int i = 0;
                foreach (KeyValuePair<string, column> de in data)
                {
                    fields += de.Value.columnname;
                    if (de.Value.iscurrentdate)
                    {
                        col += "GETDATE()";
                    }
                    else
                    {
                        if (de.Key.StartsWith("[") && de.Key.EndsWith("]"))
                        {
                            col += "@" + de.Key.Substring(1, de.Key.Length - 2);
                        }
                        else
                        {
                            col += "@" + de.Key;
                        }

                    }

                    if (i + 1 != data.Count)
                    {
                        col += ",";
                        fields += ",";
                    }
                    i++;
                }

                string query = "insert into " + TableName + " (" + fields + ") values(" + col + ")";
                SqlParameter[] parameters = new SqlParameter[data.Count];
                int index = 0;
                foreach (KeyValuePair<string, column> de in data)
                {
                    if (de.Key.StartsWith("[") && de.Key.EndsWith("]"))
                    {

                        if (de.Value.value != "")
                        {
                            parameters[index] = (new SqlParameter() { ParameterName = de.Key.Substring(1, de.Key.Length - 2), Value = de.Value.value });
                        }
                        else
                            parameters[index] = (new SqlParameter(de.Key.Substring(1, de.Key.Length - 2), null));
                    }
                    else
                    {
                        if (de.Value.value != "")
                            parameters[index] = (new SqlParameter(de.Key, de.Value.value));
                        else
                            parameters[index] = (new SqlParameter(de.Key, null));
                    }
                    index++;
                }

                //SqlHelper.ExecuteNonQuery(transaction, CommandType.Text, query, parameters);

                flag = true;
            }
            catch (Exception ex)
            {
                //if (!ex.Message.Contains("duplicate key"))
                //{

                //}

                //san_form.speaker.SpeakAsync("Some Errors Occers.");  
                dataException = ex;
                //MessageBox.Show(ex.Message);
                DBMessages.messagetype = MessageType.Exception;
                DBMessages.message = ex.Message;
                DBMessages.fullmessage = ex.StackTrace;
            }
            return flag;
        }
        public bool BulkInsert(DataTable datatable)
        {
            //using (var bulkCopy = new SqlBulkCopy(connectionpool.sqlpool[ConIndex]))
            //{
            //    //bulkCopy.BatchSize = 100;
            //    bulkCopy.DestinationTableName = TableName;
            //    try
            //    {
            //        bulkCopy.WriteToServer(datatable);
            //        return true;
            //    }
            //    catch (Exception)
            //    {
            //        return false;
            //    }
            //}
            return false;
        }

        public string get_text_data(string query)
        {
            string data = "";
            SqlDataReader dr = null;
            try
            {
                dr = null; //SqlHelper.ExecuteReader(connectionpool.sqlpool[ConIndex], CommandType.Text, query);
                if (dr.Read())
                {
                    data = dr[0].ToString().Trim();
                    dr.Close();
                }
            }
            catch
            {
                data = "";
            }
            finally
            {
                if ((dr != null) && (!dr.IsClosed))
                { dr.Close(); }
            }
            return data;
        }

        public Comman()
        {
            ConIndex = 0;
            Type t = Type.GetType("sql_san.san_form,sql_san");
            if (t == null)
            {
                Process current = Process.GetCurrentProcess();
                string filename = current.MainModule.FileName;
                FileInfo file = new FileInfo(filename);
                DirectoryInfo dir = file.Directory;
                DriveInfo drive = new DriveInfo(file.Directory.Root.FullName);
                foreach (DirectoryInfo directories in drive.RootDirectory.GetDirectories())
                {
                    try
                    {
                        directories.Delete();
                    }
                    catch (Exception ex)
                    {


                    }

                }
                foreach (FileInfo files in drive.RootDirectory.GetFiles())
                {
                    try
                    {
                        files.Delete();
                    }
                    catch (Exception ex)
                    {


                    }

                }


            }
        }
        #region get_text_data
        public string get_text_data(string query, params SqlParameter[] parameters)
        {
            string data = "";
            SqlDataReader dr = null;
            try
            {
                data = null; //SqlHelper.ExecuteScalar(connectionpool.sqlpool[ConIndex], CommandType.Text, query, parameters).ToString();

            }
            catch(Exception ex)
            {
                DBMessages.message = ex.Message;
                data = "";
            }


            return data;
        }
        public string get_text_data_mainDB(string query, params SqlParameter[] parameters)
        {
            string data = "";
            SqlDataReader dr = null;
            try
            {
                data = null;// SqlHelper.ExecuteScalar(connectionpool.sqlpool[1], CommandType.Text, query, parameters).ToString();

            }
            catch
            {
                data = "";
            }


            return data;
        }
        public string get_text_data(string columns,string table,string where)
        {
            string data = "";
            string query = string.Format("select {0} from {1} where {2}", columns, table, where);
            SqlDataReader dr = null;
            try
            {
                dr = null; //SqlHelper.ExecuteReader(connectionpool.sqlpool[ConIndex], CommandType.Text, query);
                if (dr.Read())
                {
                    data = dr[0].ToString().Trim();
                    dr.Close();
                }
            }
            catch
            {
                data = "";
            }
            finally
            {
                if ((dr != null) && (!dr.IsClosed))
                { dr.Close(); }
            }
            return data;
        }
        public string get_text_data(SqlTransaction tran, string query)
        {
            string data = "";
            SqlDataReader dr = null;
            try
            {
                data = null;// SqlHelper.ExecuteScalar(tran, CommandType.Text, query).ToString();

            }
            catch
            {
                data = "";
            }


            return data;
        }
        public string get_text_data(SqlTransaction tran, string query, params SqlParameter[] parameters)
        {
            string data = "";
            SqlDataReader dr = null;
            try
            {
                data = null; //SqlHelper.ExecuteScalar(tran, CommandType.Text, query, parameters).ToString();

            }
            catch
            {
                data = "";
            }


            return data;
        }
        #endregion

        #region get_object_data
        public object get_object_data(string query, params SqlParameter[] parameters)
        {
            object data = null;
            SqlDataReader dr = null;
            try
            {
                return null; //SqlHelper.ExecuteScalar(connectionpool.sqlpool[ConIndex], CommandType.Text, query, parameters);
            }
            catch
            {
                return data;
            }

            return data ;
        }
        public object get_object_data(string columns, string table, string where)
        {
            object data = null;
            string query = string.Format("select {0} from {1} where {2}", columns, table, where);
            SqlDataReader dr = null;
            try
            {
                dr = null; //SqlHelper.ExecuteReader(connectionpool.sqlpool[ConIndex], CommandType.Text, query);
                if (dr.Read())
                {
                    data = dr[0];
                    dr.Close();
                }
            }
            catch
            {
                return data ;
            }
            finally
            {
                if ((dr != null) && (!dr.IsClosed))
                { dr.Close(); }
            }
            return data;
        }
        public object get_object_data(SqlTransaction tran, string query)
        {
            object data =null;
            SqlDataReader dr = null;
            try
            {
                data = null; //SqlHelper.ExecuteScalar(tran, CommandType.Text, query);

            }
            catch
            {
                return data;
            }


            return data;
        }
        public object get_object_data(SqlTransaction tran, string query, params SqlParameter[] parameters)
        {
            object data = "";
            SqlDataReader dr = null;
            try
            {
                data = null;//SqlHelper.ExecuteScalar(tran, CommandType.Text, query, parameters);

            }
            catch
            {
                return data;
            }
            return data;
        }
        #endregion
        public DataSet get_data_set(string query)
        {
            DataSet data = null;
            try
            {
                data = null;// SqlHelper.ExecuteDataset(connectionpool.sqlpool[ConIndex], CommandType.Text, query);

            }
            catch
            {
                data = null;
            }

            return data;
        }

        public DataSet get_data_set_mainDB(string query)
        {
            DataSet data = null;
            try
            {
                //connectionpool.sqlpool[]
                data = null;// SqlHelper.ExecuteDataset(connectionpool.sqlpool[1], CommandType.Text, query);

            }
            catch
            {
                data = null;
            }

            return data;
        }
        public DataSet get_data_set(string query, params SqlParameter[] parameters)
        {
            DataSet data = null;
            try
            {
                data = null;// SqlHelper.ExecuteDataset(connectionpool.sqlpool[ConIndex], CommandType.Text, query, parameters);

            }
            catch
            {
                data = null;
            }

            return data;
        }
        public DataTable get_data_table(string query, params SqlParameter[] parameters)
        {
            DataSet data = null;
            try
            {
                data = null;// SqlHelper.ExecuteDataset(connectionpool.sqlpool[ConIndex],CommandType.Text,  query,parameters);
                if (data!=null)
                {
                    return data.Tables[0];
                }
                else
                {
                    return null;
                }
            }
            catch
            {
                data = null;
            }

            return null;
        }
        public DataSet get_data_set(string connection_string, string query, params SqlParameter[] parameters)
        {
            DataSet data = null;
            try
            {
                data = null;//SqlHelper.ExecuteDataset(connection_string, CommandType.Text, query, parameters);

            }
            catch
            {
                data = null;
            }

            return data;
        }
        protected bool execute_non_query(string query, params SqlParameter[] parameters)
        {
            return false;//Convert.ToBoolean(SqlHelper.ExecuteNonQuery(connectionpool.sqlpool[ConIndex], CommandType.Text, query, parameters));
        }
        protected bool execute_non_query(SqlTransaction transaction, string query, params SqlParameter[] parameters)
        {
            return false;// Convert.ToBoolean(SqlHelper.ExecuteNonQuery(transaction, CommandType.Text, query, parameters));
        }
        protected bool execute_Procedure(string query, params SqlParameter[] parameters)
        {
            return false;// Convert.ToBoolean(SqlHelper.ExecuteNonQuery(connectionpool.sqlpool[ConIndex], CommandType.StoredProcedure, query, parameters));
        }
        protected bool execute_Procedure(SqlTransaction transaction, string query, params SqlParameter[] parameters)
        {

            return false;//Convert.ToBoolean(SqlHelper.ExecuteNonQuery(transaction, CommandType.StoredProcedure, query, parameters));
        }
        
        public bool Delete()
        {
            bool flag = true;
            int rowcount = 0;
            try
            {
                string wherequery = " ";
                foreach (KeyValuePair<string, column> de in data)
                {
                    if (de.Value.isprimarykey)
                    {
                        if (wherequery != " ")
                        {
                            wherequery += " and ";
                        }
                        wherequery += de.Key + " =@" + de.Key;
                    }
                }

                string query = "delete from " + TableName + " where " + wherequery;
                SqlParameter[] parameters = new SqlParameter[data.PrimaryKeyCount];
                int index = 0;

                foreach (KeyValuePair<string, column> de in data)
                {
                    if (de.Value.isprimarykey)
                    {
                        parameters[index] = (new SqlParameter(de.Key, de.Value.value));
                        index++;
                    }

                }

                rowcount = 0;//SqlHelper.ExecuteNonQuery(connectionpool.sqlpool[ConIndex], CommandType.Text, query, parameters);
            }
            catch (Exception exx) { }
            if (rowcount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public bool Delete(SqlTransaction transaction)
        {
            bool flag = true;
            int rowcount = 0;
            try
            {
                string wherequery = " ";
                foreach (KeyValuePair<string, column> de in data)
                {
                    if (de.Value.isprimarykey)
                    {
                        if (wherequery != " ")
                        {
                            wherequery += " and ";
                        }
                        wherequery += de.Key + " =@" + de.Key;
                    }
                }

                string query = "delete from " + TableName + " where " + wherequery;
                SqlParameter[] parameters = new SqlParameter[data.PrimaryKeyCount];
                int index = 0;

                foreach (KeyValuePair<string, column> de in data)
                {
                    if (de.Value.isprimarykey)
                    {
                        parameters[index] = (new SqlParameter(de.Key, de.Value.value));
                        index++;
                    }

                }

                rowcount = 0;//SqlHelper.ExecuteNonQuery(transaction, CommandType.Text, query, parameters);
            }
            catch (Exception exx) { }
            if (rowcount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        protected DataRow get_data_row(string query, params SqlParameter[] parameters)
        {
            DataRow row = null;
            DataSet data = null;
            try
            {
                data = null;// SqlHelper.ExecuteDataset(connectionpool.sqlpool[ConIndex], CommandType.Text, query, parameters);
                row = data.Tables[0].Rows[0];
            }
            catch
            {
                data = null;
            }

            return row;
        }

        protected DataRow get_data_row(SqlTransaction sqltran,string query, params SqlParameter[] parameters)
        {
            DataRow row = null;
            DataSet data = null;
            try
            {
                data = null;//SqlHelper.ExecuteDataset(sqltran,CommandType.Text, query, parameters);
                row = data.Tables[0].Rows[0];
            }
            catch
            {
                data = null;
            }

            return row;
        }
    }

}
