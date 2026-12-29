using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
    public class Katta : comman.Comman
    {
     
        public void Start(string K_KANTA_Name, string K_CameraI_IP, string K_CameraI_User, string K_CameraI_Pass, string K_CameraII_IP, string K_CameraII_User, string K_CameraII_Pass, string modes, bool isKantaForCentre)
        {
            data.Clear();
            data.Add("K_KANTA_Name", K_KANTA_Name, true);
            data.Add("K_CameraI_IP", K_CameraI_IP);
            data.Add("K_CameraI_User", K_CameraI_User);
            data.Add("K_CameraI_Pass", K_CameraI_Pass);
            data.Add("K_CameraII_IP", K_CameraII_IP);
            data.Add("K_CameraII_User", K_CameraII_User);
            data.Add("K_CameraII_Pass", K_CameraII_Pass);
            data.Add("K_modes", modes);
            data.Add("k_iscentre", (isKantaForCentre == true ? 1 : 0).ToString());
            data.Add("K_Cr_by", Constr.currentuser);
            data.Add("K_Cr_Date", true);
        }
        public bool Insertkanta(string K_ID,string K_KANTA_Name,string K_IP,string K_COMPUTERID, string K_CAMERAI_IP, string K_CAMERAI_USER, string K_CAMERAI_PASS, string K_CAMERAII_IP, string K_CAMERAII_USER, string K_CAMERAII_PASS, string K_CAMERA_MODE, int PToken, int PGross, int PTare, int PExitCounter, int CToken, int CGross, int CTare, int CExitCounter, string K_WeightPortName, string K_ButtonPortName, string K_LptPurchase, string K_LptCentre,string K_BAUDRATE,string K_DIGITIZERTYPE,int K_TOKWB,int K_SEQ_FREE,int K_VOICE,int K_TRAFFICLIGHT,string K_TRAFFICLIGHTPORT,int K_AI,string K_AI_API_URL)
        {
            bool flag = false;
            string query = "insert into kanta(K_ID,K_KANTA_Name,K_IP,K_COMPUTERID,K_CAMERAI_IP,K_CAMERAI_USER,K_CAMERAI_PASS,K_CAMERAII_IP,K_CAMERAII_USER,K_CAMERAII_PASS,K_CAMERA_MODE,K_STATUS, K_PToken,K_PGross,K_PTare,K_PExitCounter,K_CToken,K_CGross,K_CTare,K_CExitCounter, K_WeightPortName , K_ButtonPortName , K_LptPurchase , K_LptCentre,K_BAUDRATE,K_DIGITIZERTYPE,K_TOKWB,K_SEQ_FREE,K_VOICE,K_TRAFFIC_lIGHT,K_TRAFFICLIGHTPORT,K_AI,K_AI_API_URL ) values('" + K_ID+"','" + K_KANTA_Name + "','"+K_IP+"','"+K_COMPUTERID+"', '" + K_CAMERAI_IP + "', '" + K_CAMERAI_USER + "','" + K_CAMERAI_PASS + "','" + K_CAMERAII_IP + "','" + K_CAMERAII_USER + "','" + K_CAMERAII_PASS + "','" + K_CAMERA_MODE + "','1', '"+ PToken + "','"+ PGross + "','"+PTare+ "','"+PExitCounter + "','" + CToken + "','" + CGross + "','" + CTare + "','" + CExitCounter + "','" + K_WeightPortName + "','" + K_ButtonPortName + "','" + K_LptPurchase + "','" + K_LptCentre+ "','"+ K_BAUDRATE + "','"+ K_DIGITIZERTYPE + "','"+ K_TOKWB + "','"+ K_SEQ_FREE + "','"+K_VOICE+ "','"+K_TRAFFICLIGHT+"','" + K_TRAFFICLIGHTPORT + "','" + K_AI + "','" + K_AI_API_URL.Replace("'", "''") + "')";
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
        public bool Updatekanta(string K_ID,string K_KANTA_Name, string K_IP, string K_COMPUTERID, string K_CAMERAI_IP, string K_CAMERAI_USER, string K_CAMERAI_PASS, string K_CAMERAII_IP, string K_CAMERAII_USER, string K_CAMERAII_PASS, string K_CAMERA_MODE, int PToken, int PGross, int PTare, int PExitCounter, int CToken, int CGross, int CTare, int CExitCounter, string K_WeightPortName, string K_ButtonPortName, string K_LptPurchase, string K_LptCentre, string K_BAUDRATE, string K_DIGITIZERTYPE, int K_TOKWB, int K_SEQ_FREE, int K_VOICE, int K_TRAFFICLIGHT,string K_TrafficLightPort,int K_AI,string K_AI_API_URL)
        {
            bool flag = false;
            string query = "update kanta set K_IP='"+ K_IP + "',K_COMPUTERID='"+ K_COMPUTERID + "',K_CAMERAI_IP='" + K_CAMERAI_IP + "', K_CAMERAI_USER='" + K_CAMERAI_USER + "',K_CAMERAI_PASS='" + K_CAMERAI_PASS + "',K_CAMERAII_IP='" + K_CAMERAII_IP + "',K_CAMERAII_USER='" + K_CAMERAII_USER + "',K_CAMERAII_PASS='" + K_CAMERAII_PASS + "',K_CAMERA_MODE='" + K_CAMERA_MODE + "',K_PToken='"+ PToken + "',K_PGross='"+ PGross + "',K_PTare='"+ PTare + "',K_PExitCounter='"+ PExitCounter + "',K_CToken='"+ CToken + "',K_CGross='"+ CGross + "',K_CTare='"+ CTare + "',K_CExitCounter='"+ CExitCounter + "', K_WeightPortName='" + K_WeightPortName + "',  K_ButtonPortName='" + K_ButtonPortName + "',  K_LptPurchase='" + K_LptPurchase + "',  K_LptCentre='" + K_LptCentre + "',K_BAUDRATE='"+ K_BAUDRATE + "',  K_DIGITIZERTYPE='"+ K_DIGITIZERTYPE + "',  K_TOKWB='" + K_TOKWB + "',  K_SEQ_FREE='" + K_SEQ_FREE + "',  K_VOICE='" + K_VOICE + "',K_TRAFFIC_lIGHT='"+K_TRAFFICLIGHT+ "',K_TRAFFICLIGHTPORT='"+ K_TrafficLightPort + "',K_AI='" + K_AI + "',K_AI_API_URL='" + K_AI_API_URL.Replace("'", "''") + "' where K_ID='" + K_ID + "'";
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
                                object Data1 = SqlHelper.ExecuteScalar(Constr.constr, CommandType.Text, Query);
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
            string query = "update kanta set K_LAST_VARITY_SLIP='"+ K_LAST_VARITY_SLIP + "' where K_ID='" + K_ID + "'";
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

        public void Start(string K_KANTA_Name, string K_CameraI_IP, string K_CameraI_User, string K_CameraI_Pass, string K_CameraII_IP, string K_CameraII_User, string K_CameraII_Pass, string modes, bool isKantaForCentre, bool Update)
        {
            data.Clear();
            data.Add("K_KANTA_Name", K_KANTA_Name, true);
            data.Add("K_CameraI_IP", K_CameraI_IP);
            data.Add("K_CameraI_User", K_CameraI_User);
            data.Add("K_CameraI_Pass", K_CameraI_Pass);
            data.Add("K_CameraII_IP", K_CameraII_IP);
            data.Add("K_CameraII_User", K_CameraII_User);
            data.Add("K_CameraII_Pass", K_CameraII_Pass);
            data.Add("K_modes", modes);
            data.Add("k_iscentre", (isKantaForCentre == true ? 1 : 0).ToString());
            data.Add("K_Up_by", Constr.currentuser);
            data.Add("K_Up_Date", true);
        }
        public DataSet GetData()
        {
            string Query = @"Select  K_ID,K_KANTA_Name ,K_COMPUTERID ,K_IP,K_CameraI_IP, K_CameraI_User, K_CameraII_IP, K_CameraII_User,K_CAMERA_MODE,
  K_WEIGHTPORTNAME,
  K_BUTTONPORTNAME,
  K_LPTPURCHASE,
  K_LPTCENTRE,
  K_PTOKEN,
  K_PGROSS,
  K_PTARE,
  K_PEXITCOUNTER,
  K_CTOKEN,
  K_CGROSS,
  K_CTARE,
  K_CEXITCOUNTER,
  K_BAUDRATE,
  K_DIGITIZERTYPE,
  K_TOKWB,
  K_SEQ_FREE,
  K_VOICE,
  K_TRAFFIC_lIGHT,
  K_TRAFFICLIGHTPORT,
  K_AI,
  K_AI_API_URL from Kanta order by K_ID";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }

        //public bool DeleteData(string code)
        //{
        //    string query = "delete from Katta where K_KANTA_Name=@K_KANTA_Name";
        //    return execute_non_query(query, Parameter("@K_KANTA_Name", code));

        //}
        public bool DeleteData(string code)
        {
            string query = "Delete from kanta where K_KANTA_Name='" + code + "'";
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
            string query = "Select * from Kanta where K_ID='"+KattaNumber+"'";
            return oracle.OracleDb.get_DataRow(query,Constr.constr);
        }
        public string getid()
        {
            string query = "select ISNULL(max(K_ID),0)  from kanta";
            return oracle.OracleDb.get_String(query,Constr.constr);

        }

        public string getLastSlip(string kantaid)
        {
            string query = "select ISNULL(K_LAST_VARITY_SLIP,0)  from kanta where k_id='" + kantaid + "'";
            return oracle.OracleDb.get_String(query, Constr.constr);

        }


        //public DataRow GetKattaDetail(string KattaNumber)
        //{
        //    return oracle.OracleDb.get_Table("Select * from Kanta where K_ID='" + KattaNumber + "'", Constr.constr).Rows[0];
        //}

        // Get id and katta name for combobox , which katta is active created => 2016-9-1 1:15 pm
        public DataTable GetAllKattaDetails()
        {
            return oracle.OracleDb.get_Dataset("select k_id,K_KANTA_Name from kanta where k_status=1", Constr.constr).Tables[0];
        }

        public bool DoKantaDisable(string kanta)
        {
            bool flag = false;
            data.Clear();
            data.Add("k_id", kanta, true);
            data.Add("k_status", "0");
            data.Add("K_up_by", Constr.currentuser);
            data.Add("K_up_Date", true);

            flag = update();
            return flag;
        }

        public DataTable GetDisableKanta()
        {
            return get_data_set("select k_id,K_KANTA_Name from kanta where k_status=0").Tables[0];
        }

        public DataTable GetAllKattaDetailsWhichBlank()
        {
            return oracle.OracleDb.get_Dataset("select k_id,K_KANTA_Name from kanta where k_status=1 and (k_ip is null or k_ip='0') and (k_computerid is null or k_computerid='0')", Constr.constr).Tables[0];
        }

        public bool updatecomputerids(string ip, string processorid, string kantaid)
        {
            bool flag = false;           
            string Query = "update kanta set k_ip='" + ip + "',k_computerid='" + processorid + "' where k_id='" + kantaid + "'";
            if (oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr) > 0)
            {
                flag = true;
            }
            return flag;

        }

        public DataTable KantaDetails()
        {
            return oracle.OracleDb.get_Table("Select K_ID,K_KANTA_Name from KANTA", Constr.constr);
        }

        public string GetKattaNo(string KattaNo)
        {
            return oracle.OracleDb.get_String("select K_KANTA_Name from kanta where K_KANTA_Name='" + KattaNo+"'",Constr.constr);
        }
    }
}
