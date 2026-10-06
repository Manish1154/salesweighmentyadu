
using System;
using System.Data;


namespace VibrantLib.Classes
{
    public class ManualToken
    {

        public bool PurchaseInsert(string MToken, string Mode, string Categ)
        {
            bool flag = false;
            string query = " INSERT INTO ST_AT_CO(ST_NO,ST_MODE_CD,ST_DATE,ST_CANCEL,ST_CANCELDT,ST_OPER,ST_FLAG,ST_CATEG)VALUES('"+ MToken + "','" + Mode + "',getdate(),'0','01-JAN-1990','" + Constr.currentuser.Trim() + "','0','"+Categ+"') ";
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
        public bool ReceiptInsert(string MToken, string Cent)
        {
            bool flag = false;
            string query = " INSERT INTO ST_AT_CNT(stc_no,stc_cn_cd,stc_date,stc_cancel,stc_canceldt,stc_oper,stc_flag,st_challan)VALUES('" + MToken + "','"+ Cent + "',getdate(),'0','01-JAN-1990','" + Constr.currentuser.Trim() + "','0','0') ";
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

        public int getCountPurchase(string MToken)
        {
            int _count;
            string Data= oracle.OracleDb.get_String("select Count(*) from ST_AT_CO where st_no='"+ MToken + "'", Constr.constr);
            int.TryParse(Data, out _count);
            return _count;

        }
        public int getCountReceipt(string MToken)
        {
            int _count;
            string Data = oracle.OracleDb.get_String("select Count(*) from ST_AT_CNT where stc_no='" + MToken + "'", Constr.constr);
            int.TryParse(Data, out _count);
            return _count;

        }

        public string GetCentreName(string Code)
        {
            return oracle.OracleDb.get_String("select c_name from VIB_Centre where c_code='" + Code + "'", Constr.constr);
        }
    }

}
