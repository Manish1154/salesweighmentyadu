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
    public class Grower : comman.Comman
    {
        public Grower()
        {
            TableName = "Grower";
        }
        public string get_Grower_name(string code, string VillCode)
        {
            return oracle.OracleDb.get_String("select g_name from VIB_GROWER where g_code='" + code + "' and g_Vill='" + VillCode + "'", Constr.constr);
        }
        public string get_Grower_UniCode(string code, string VillCode)
        {
            return oracle.OracleDb.get_String("select G_UNIQUE_CODE from VIB_GROWER where g_code='" + code + "' and g_Vill='" + VillCode + "'", Constr.constr);
        }
        public string get_Grower_CodeByUnicode(string Unicode, string VillCode)
        {
            return oracle.OracleDb.get_String("select G_CODE from VIB_GROWER where g_Vill='" + VillCode + "' and  G_UNIQUE_CODE LIKE '%" + Unicode + "'", Constr.constr);
        }
        public string get_Grower_Fname(string code, string VillCode)
        {
            return oracle.OracleDb.get_String("select g_father from VIB_GROWER where g_code='" + code + "' and g_Vill='" + VillCode + "'", Constr.constr);
        }
        public bool CheckGrower(string villCode, string GrowerCode)
        {
            bool flag = true;
            if (oracle.OracleDb.get_String("Select count(*) from VIB_GROWER where g_vill=" + villCode + " and g_code=" + GrowerCode + "", Constr.constr) == "0")
            {
                return false;
            }
            return flag;
        }
        public bool CheckVillage(string villCode)
        {
            bool flag = true;
            if (oracle.OracleDb.get_String("Select count(*) from VIB_VILLAGE where V_CODE=" + villCode, Constr.constr) == "0")
            {
                return false;
            }

            return flag;
        }

        public bool CheckLockWeighment(string villCode, string GrowerCode)
        {
            bool flag = true;

            if (oracle.OracleDb.get_String("Select count(*) from VIB_GROWER where g_vill=" + villCode + " and g_code=" + GrowerCode + " and ISNULL(G_WGH_LOCK,0)=0", Constr.constr) == "0")
            {
                return false;
            }
            return flag;
        }
        public DataTable getCentreAltCentre(string villCode, string GrowerCode)
        {
            return oracle.OracleDb.get_Table("Select g_alt_cn,g_cnt_cd from Grower where g_vill='" + villCode + "' and g_code='" + GrowerCode + "'", Constr.constr);
        }

        #region Unicode Check
        public string getGrowerForFree(string txtUnicode, string txtVillCode)
        {
            string _TempData = "";
            if (txtUnicode.Trim().Length < 5)
            {
                _TempData = CheckGrower(txtVillCode, txtUnicode) ? txtUnicode : "";
                if (_TempData.Trim().Length > 0)
                {
                    return Convert.ToInt32(_TempData).ToString();
                }
                else
                {
                    return "";
                }
            }
            _TempData = get_Grower_CodeByUnicode(txtUnicode.Trim(), txtVillCode);
            if (_TempData.Trim().Length > 0) return _TempData;
            return CheckGrower(txtVillCode, txtUnicode) ? Convert.ToInt32(txtUnicode).ToString() : "";
        }

        public bool CheckGrower_ByCode(string txtUnicode, string groCode, out string SMS, bool IsUnicodeCheck)
        {
            SMS = "";
            if (groCode ==Convert.ToInt64(txtUnicode.Trim()).ToString())
            {
                return true;
            }
            else
            {
                SMS = IsUnicodeCheck ? "GROWER AND UNICODE NOT MATCH" : "GROWER NOT MATCH";
                return false;
            }
        }
        public bool CheckUnicode(string txtUnicode, string Unicode)
        {
            if (txtUnicode.Trim().Length > Unicode.Trim().Length)
            {
                //MessageBox.Show(" ENTRE UGC LENGTH SHOULD BE LESS THAN GROWER UGC LENGTH" + txtUnicode.Text.Trim().Length + "/" + Unicode.Trim().Length);
                //txtUnicode.Text = "";
                //txtUnicode.Focus();
                //return;
                return false;
            }
            string _Temp = Unicode.Trim().Substring(Unicode.Trim().Length - txtUnicode.Trim().Length);
            if (_Temp == txtUnicode.Trim())
            {
                return true;
            }
            else
            {
                //MessageBox.Show("UGC NOT MATCH");
                //txtUnicode.Text = "";
                //txtUnicode.Focus();
                return false;
            }
        }

        #endregion



    }
}
