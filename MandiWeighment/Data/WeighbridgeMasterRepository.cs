using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace MandiWeighment.Data
{
    public class WeighbridgeMasterRepository
    {
        public bool SaveSettings(int id, bool insert, IDictionary<string, object> values)
        {
            string[] columns = {
                "K_KANTA_NAME", "K_IP", "K_COMPUTERID", "K_CAMERAI_IP", "K_CAMERAI_USER",
                "K_CAMERAI_PASS", "K_CAMERAII_IP", "K_CAMERAII_USER", "K_CAMERAII_PASS",
                "K_CAMERAIII_IP", "K_CAMERAIII_USER", "K_CAMERAIII_PASS", "K_CAMERA_MODE",
                "K_CAMERAI_IS_ANPR", "K_CAMERAII_IS_ANPR", "K_CAMERAIII_IS_ANPR", "K_ANPR_FIRST",
                "K_ANPR_SECOND", "K_ANPR_THIRD", "K_AI", "K_AI_API_URL", "K_WEIGHTPORTNAME", "K_BUTTONPORTNAME", "K_LPTPORT",
                "K_ALLOW_GROSS", "K_ALLOW_TARE", "K_BAUDRATE", "K_DIGITIZERTYPE", "K_VOICE"
            };
            string assignments = string.Join(",", columns.Select(c => c + "=@" + c));
            string query = insert
                ? "INSERT dbo.WeighbridgeMaster (K_ID,K_STATUS," + string.Join(",", columns) +
                  ") VALUES (@id,1," + string.Join(",", columns.Select(c => "@" + c)) + ")"
                : "UPDATE dbo.WeighbridgeMaster SET " + assignments + " WHERE K_ID=@id";
            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                foreach (string column in columns)
                    command.Parameters.AddWithValue("@" + column, values[column]);
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }
        public void UpdateLogData(string Factory, DataTable dtold, DataTable dtNew, string TableName, string Opration, string Users, string PKeycols)
        {
            int Rows = 0;
            string[] pcols = PKeycols.Split(',');
            if (dtold.Rows.Count > 0 && dtNew.Rows.Count > 0)
            {
                foreach (DataRow item in dtold.Rows)
                {
                    DataRow DrNew = dtNew.Rows[0];
                    foreach (DataColumn column in dtold.Columns)
                    {
                        string col = column.ColumnName.ToString();
                        if (item[col].ToString() != DrNew[col].ToString())
                        {
                            string Query = "";
                            if (pcols.Count() == 1)
                            {
                                string Code1 = item[pcols[0]].ToString();
                                Query = @" select sep.value [Description]    from sys.tables st   
                                      inner join sys.columns sc on st.object_id = sc.object_id
                                      left join sys.extended_properties sep on st.object_id = sep.major_id
                                      and sc.column_id = sep.minor_id and sep.name = 'MS_Description'
                                       where st.name ='" + TableName + "'   and sc.name = '" + col + "'";
                                object Data1 = oracle.OracleDb.ExecuteScalar(Query, Constr.constr);
                                string Desc = " ";
                                if (Data1 != null)
                                {
                                    if (Data1.ToString().Length > 0)
                                    {
                                        Desc = Data1.ToString();
                                    }
                                }

                                Query = "INSERT INTO dbo.Viblog(L_FACTORY,L_OPRATION,L_TABLE,L_Code1,L_Col,L_DESC,L_OLD_VAL,L_NEW_VAL,L_DATE,L_USER)VALUES ('" + Factory + "','" + Opration + "','" + TableName + "','" + Code1 + "','" + col + "','" + Desc + "','" + item[col].ToString() + "','" + DrNew[col].ToString() + "',getdate(),'" + Users + "')";
                                oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            }
                        }
                    }
                }
            }
        }

        public bool Insert_Log(string Token, string OldVal, string NewVal, string User, string FIELD)
        {
            bool s = false;
            string query = "Insert into OTH_CANE_LOG(ot_token,ot_old_value,ot_new_value,OT_UP_BY,OT_FIELD,OT_MAC_ADD,OT_L_IP,OT_I_IP,OT_COM_NAME,OT_CPU_NO)values('" + Token + "','" + OldVal + "','" + NewVal + "','" + User + "','" + FIELD + "','" + GWControl.MACAddress + "','" + GWControl.LocalIPAddress + "','" + GWControl.InternetIP + "','" + GWControl.HostName + "','" + GWControl.CPUID + "')";
            int i = oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            if (i > 0)
            {
                s = true;
            }
            return s;
        }
        public bool UpdatekantaLastVARITY_SLIP(string K_ID, string K_LAST_VARITY_SLIP)
        {

            bool flag = false;
            string query = "update dbo.WeighbridgeMaster set K_LAST_VARITY_SLIP='"+ K_LAST_VARITY_SLIP + "' where K_ID='" + K_ID + "'";
            int count = Convert.ToInt32(oracle.OracleDb.ExecuteNonQuery(query, Constr.constr));
            if (count > 0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }

        public DataSet GetData()
        {
            string Query = @"SELECT K_ID,K_KANTA_NAME,K_COMPUTERID,K_IP,K_CAMERAI_IP,K_CAMERAI_USER,
 K_CAMERAII_IP,K_CAMERAII_USER,K_CAMERAIII_IP,K_CAMERAIII_USER,K_CAMERA_MODE,K_CAMERAI_IS_ANPR,
 K_CAMERAII_IS_ANPR,K_CAMERAIII_IS_ANPR,K_ANPR_FIRST,K_ANPR_SECOND,K_ANPR_THIRD,K_AI,K_AI_API_URL,
 K_WEIGHTPORTNAME,K_BUTTONPORTNAME,K_LPTPORT,K_ALLOW_GROSS,K_ALLOW_TARE,
 K_BAUDRATE,K_DIGITIZERTYPE,K_VOICE FROM dbo.WeighbridgeMaster ORDER BY K_ID";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }

        public bool DeleteData(string code)
        {
            string query = "Delete from dbo.WeighbridgeMaster where K_ID='" + code + "'";
            int nore = oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            if (nore > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public DataRow getDataRow(string KattaNumber)
        {
            string query = "Select * from dbo.WeighbridgeMaster where K_ID='"+KattaNumber+"'";
            return oracle.OracleDb.get_DataRow(query,Constr.constr);
        }
        public string getid()
        {
            string query = "select ISNULL(max(K_ID),0)  from dbo.WeighbridgeMaster";
            return oracle.OracleDb.get_String(query,Constr.constr);

        }

        public string getLastSlip(string kantaid)
        {
            string query = "select ISNULL(K_LAST_VARITY_SLIP,0)  from dbo.WeighbridgeMaster where k_id='" + kantaid + "'";
            return oracle.OracleDb.get_String(query, Constr.constr);

        }


        //public DataRow GetKattaDetail(string KattaNumber)
        //{
        //    return oracle.OracleDb.get_Table("Select * from dbo.WeighbridgeMaster where K_ID='" + KattaNumber + "'", Constr.constr).Rows[0];
        //}

        // Get id and katta name for combobox , which katta is active created => 2016-9-1 1:15 pm
        public DataTable GetAllKattaDetails()
        {
            return oracle.OracleDb.get_Dataset("select k_id,K_KANTA_Name from dbo.WeighbridgeMaster where k_status=1", Constr.constr).Tables[0];
        }

        public bool DoKantaDisable(string kanta)
        {
            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = new SqlCommand("UPDATE dbo.WeighbridgeMaster SET k_status = 0, K_up_by = @user, K_up_Date = GETDATE() WHERE k_id = @id", connection))
            {
                command.Parameters.AddWithValue("@user", Constr.currentuser);
                command.Parameters.AddWithValue("@id", kanta);
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public DataTable GetDisableKanta()
        {
            return oracle.OracleDb.get_Table("select k_id,K_KANTA_Name from dbo.WeighbridgeMaster where k_status=0", Constr.constr);
        }

        public DataTable GetAllKattaDetailsWhichBlank()
        {
            return oracle.OracleDb.get_Dataset("select k_id,K_KANTA_Name from dbo.WeighbridgeMaster where k_status=1 and (k_ip is null or k_ip='0') and (k_computerid is null or k_computerid='0')", Constr.constr).Tables[0];
        }

        public bool updatecomputerids(string ip, string processorid, string kantaid)
        {
            bool flag = false;           
            string Query = "update dbo.WeighbridgeMaster set k_ip='" + ip + "',k_computerid='" + processorid + "' where k_id='" + kantaid + "'";
            if (oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr) > 0)
            {
                flag = true;
            }
            return flag;

        }

        public DataTable KantaDetails()
        {
            return oracle.OracleDb.get_Table("Select K_ID,K_KANTA_Name from dbo.WeighbridgeMaster", Constr.constr);
        }

        public string GetKattaNo(string KattaNo)
        {
            return oracle.OracleDb.get_String("select K_KANTA_Name from dbo.WeighbridgeMaster where K_KANTA_Name='" + KattaNo+"'",Constr.constr);
        }
    }
}
