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
    public class OfficerMasterCla : comman.Comman
    {
        public OfficerMasterCla()
        {
            TableName = "SAP_EMP_MAST";
        }
        public bool InsertEmp(string EmpCode, string EmpName, string isActive)
        {
            bool flag = false;
            string query = "Insert into SAP_EMP_MAST (SAP_EMP_CD,SAP_EMP_NM,SAP_EMP_ACT ) Values('"+ EmpCode + "','" + EmpName + "','" + isActive + "') ";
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
        public bool UpdateEmp(string EmpCode, string EmpName, string isActive)
        {
            bool flag = false;          
            string query = "Update SAP_EMP_MAST Set SAP_EMP_NM='" + EmpName + "',SAP_EMP_ACT='" + isActive + "' Where SAP_EMP_CD='" + EmpCode + "'";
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
        public DataRow getEmpName(string Code)
        {
            string q = @"SELECT SAP_EMP_CD,SAP_EMP_NM,SAP_EMP_ACT FROM SAP_EMP_MAST Where SAP_EMP_CD='" + Code + "'";

            return oracle.OracleDb.get_DataRow(q, Constr.constr);
        }
        public DataTable getgridEmpdata()
        {
            string q = @"SELECT SAP_EMP_CD,SAP_EMP_NM,SAP_EMP_ACT FROM SAP_EMP_MAST";

            return oracle.OracleDb.get_DataRow(q, Constr.constr).Table;
        }
    }
}
