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
    public class GrowerMasterCla : comman.Comman
    {
        public GrowerMasterCla()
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
        public DataTable GetGrowerData(string VCode,string V_name,string GCode,string GName)
        {
            string q = @"SELECT Top(100) G_SOC_CD,G_VILL,V_NAME,G_CODE,G_NAME,G_FATHER,G_MODE,MD_NAME FROM VIB_GROWER 
                         JOIN VIB_SOCIETY ON G_SOC_CD=SO_CODE 
                         JOIN VIB_VILLAGE ON G_SOC_CD=V_SOC_CD AND G_VILL=V_CODE
                         JOIN VIB_MODES ON G_MODE=MD_CODE
                         WHERE G_VILL LIKE '%" + VCode + "%' AND V_NAME LIKE '%"+ V_name + "%' AND G_CODE LIKE '%"+ GCode + "%' AND G_NAME LIKE '%"+ GName + "%'";
            return oracle.OracleDb.get_Dataset(q, Constr.constr).Tables[0];
        }
        public DataTable GetGrowerMillpurData(string VCode, string GCode)
        {
            string q = @"Select M_number,M_Date,M_Gross,M_Tare,M_Joona,(M_gross-M_tare-M_joona)NetWt,M_AMOUNT, CASE
                           WHEN LEFT(CONVERT(VARCHAR, M_Categ), 1) = '1' THEN 'early'
                           WHEN LEFT(CONVERT(VARCHAR, M_Categ), 1) = '2' THEN 'general'
                           WHEN LEFT(CONVERT(VARCHAR, M_Categ), 1) = '3' THEN 'reject'
                           ELSE CONVERT(VARCHAR, M_Categ) END AS Category,M_IND_NO from Vib_mill_pur Where M_vill='" + VCode + "' and M_grow='" + GCode + "'";
            return oracle.OracleDb.get_Dataset(q, Constr.constr).Tables[0];
        }
        public DataTable GetGrowerIssuedData(string VCode, string GCode)
        {
            string q = @"  SELECT Is_No, Is_Is_dt, Is_ds_dt,
                           CASE
                           WHEN LEFT(CONVERT(VARCHAR, Is_Categ), 1) = '1' THEN 'early'
                           WHEN LEFT(CONVERT(VARCHAR, Is_Categ), 1) = '2' THEN 'general'
                           WHEN LEFT(CONVERT(VARCHAR, Is_Categ), 1) = '3' THEN 'reject'
                           ELSE CONVERT(VARCHAR, Is_Categ) END AS Category,
                           Is_Ftn, Case WHEN CONVERT(VARCHAR, Is_Status) !='0' THEN 'Weighted' Else 'UnWeighted' End AS WeightFlag
                           FROM vib_Issued
                           Where is_Vill='" + VCode+"' and is_Grow='"+GCode+"'";
            return oracle.OracleDb.get_Dataset(q, Constr.constr).Tables[0];
        }
        public DataTable LoadGrower(string VCode,string GCode)
        {
            string query = "";
            query = @"SELECT G_SOC_CD,SO_NAME,G_VILL,V_NAME,G_CODE,G_NAME,G_FATHER,G_MODE,MD_NAME,G_PHONE,G_UNI_CODE,G_LOCK FROM VIB_GROWER 
                      JOIN VIB_SOCIETY ON G_SOC_CD = SO_CODE
                      JOIN VIB_VILLAGE ON G_SOC_CD = V_SOC_CD AND G_VILL = V_CODE
                      JOIN VIB_MODES ON G_MODE = MD_CODE
                      WHERE G_Vill='" + VCode+"' AND G_Code='"+GCode+"'";
            return oracle.OracleDb.get_Dataset(query, Constr.constr).Tables[0];
        }
       

    }
}
