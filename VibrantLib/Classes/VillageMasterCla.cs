using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;
using sql_san;

namespace VibrantLib.Classes
{
    public class VillageMasterCla : comman.Comman
    {
        public VillageMasterCla()
        {
            TableName = "VILLAGE";
        }
        public bool UpdateVillage(string VCode,string ShiftTimeFR, string ShiftTimeTo)
        {
            bool flag = false;          
            string query = "Update VIB_VILLAGE Set V_TIME_FR='" + ShiftTimeFR + "',V_TIME_TO='" + ShiftTimeTo + "' Where V_Code='" + VCode + "'";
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
        public bool InsertVibLog(string L_CODE1, string L_CODE2, string L_TABLE, string L_Column, string L_OLD_VALUE, string L_NEW_VALUE, string AppBy = "0", string Remark = " ")
        {
            bool flag = false;
            string query = "insert into VIB_LOG(L_CODE1,  L_CODE2,  L_TABLE,L_Column  ,L_OLD_VALUE,  L_NEW_VALUE,  L_MAC_ADD,  L_L_IP,  L_I_IP,  L_COM_NAME,  L_CPU_NO,  L_HD_NO,  L_UP_DATE,  L_UP_BY,  L_APP_BY,  L_REMARK) values('" + L_CODE1 + "','" + L_CODE2 + "','" + L_TABLE + "','" + L_Column + "','" + L_OLD_VALUE + "','" + L_NEW_VALUE + "','" + GWControl.MACAddress + "','" + GWControl.LocalIPAddress + "','" + GWControl.InternetIP + "','" + GWControl.HostName + "','" + GWControl.CPUID + "','" + GWControl.HDID + "',getdate(),'" + Constr.currentuser + "','" + AppBy + "','" + Remark + "')";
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
        public DataTable GetvillageData(string Code,string V_name)
        {
            string q = @"SELECT V_Code, V_Name, V_TIME_FR,V_TIME_TO  FROM vib_village WHERE V_Code LIKE '%" + Code+"%' and V_Name LIKE '%"+V_name+"%'" ;
            return oracle.OracleDb.get_Dataset(q, Constr.constr).Tables[0];
        }
        public DataTable LoadVillage(string Code)
        {
            string query = "";
            query = "SELECT V_Code, V_Name, V_TIME_FR,V_TIME_TO  FROM vib_village WHERE V_Code= '" + Code+"'";
            return oracle.OracleDb.get_Dataset(query, Constr.constr).Tables[0];
        }
       

    }
}
