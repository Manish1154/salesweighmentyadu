using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Classes.Weighment
{
    public class CentrePurchase:comman.Comman
    {
        public CentrePurchase()
        {
            TableName = "MILL_PUR";
        }

        public string getCentreName(string centre)
        {
            string gate = get_text_data("Select top 1 S_SGT_Cd from Season");
            return get_text_data("Select c_name from Centre where c_code=@code and c_code!=" +gate+ "", Parameter("@code", centre));
        }

        public string getCentreClerkName(string Code)
        {
            return get_text_data("Select u_name from Users where u_code=@code and u_centre_login=1", Parameter("@code", Code));
        }

        public bool checkMillPurchy(string code)
        {
            bool check=false;
            string data = get_text_data("Select 1 from Mill_Pur where M_NUMBER=@code", Parameter("@code",code));
            if (data.Trim().Length > 0)
            {
                check = true;
            }
            return check;
        }

        public bool checkIndent(string code,string CentreCode)
        {
            bool check = false;
            string gate = get_text_data("Select top 1 S_SGT_Cd from Season");//gate
            string data = get_text_data("Select 1 from ISSUED where IS_NO=@code and IS_CENTRE!=" + gate + " and IS_CENTRE=" + CentreCode + "  and IS_STATUS=0", Parameter("@code", code));
            if (data.Trim().Length > 0)
            {
                check = true;
            }
            return check;
        }

        public System.Data.DataRow getIndentData(string code)
        {
            return get_data_row("Select IS_VILL,v_name,IS_MODE,md_name,IS_CATEG,IS_GROW from ISSUED join  Village on IS_VILL=v_code join  Mode on IS_MODE=md_code and  IS_NO=@isno", Parameter("@isno", code));
        }

        public System.Data.DataRow getGrowerData(string vill, string grow)
        {
            return get_data_row("Select g_name,g_father from grower where g_vill=@vill and g_code=@code", Parameter("@vill", vill), Parameter("@code", grow));
        }

        public System.Data.DataRow getCentreClerk(string code)
        {
            return get_data_row("SELECT u_code,u_name FROM CentreClerk join Users on  cc_clerk=u_code where cc_centre=@code", Parameter("@code",code));
        }      
        public void start(string MillPurchy, string IndentNo, string Village, string grower, decimal gross, decimal tare, decimal joona, decimal NetWt, string SMPAmount, double PurAmount, string AddiAmt, string Centre, string clerk, string shift,DateTime M_date,string soc,string Mode,string categ,string var)
        {
            data.Clear();            
            data.Add("M_NUMBER", MillPurchy, true);
            data.Add("M_IND_NO", IndentNo);
            data.Add("M_DATE", M_date.ToString("MM/dd/yyyy"));
            data.Add("M_CENTRE", Centre);
            data.Add("M_Alt_Cen", Centre);
            data.Add("M_SOC", soc);
            data.Add("M_VILL", Village);
            data.Add("M_Grow", grower);
            data.Add("M_CATEG", categ);
            data.Add("M_VAR", var);
            data.Add("M_GROSS", gross.ToString());
            data.Add("M_TARE", tare.ToString());
            data.Add("M_JOONA", joona.ToString());
            data.Add("M_FinalWt", NetWt.ToString());
            data.Add("M_MODE", Mode);
            data.Add("M_AMOUNT", PurAmount.ToString());
            data.Add("M_SMP_AMT", SMPAmount.ToString());
            data.Add("M_ADDI_AMT", AddiAmt.ToString());
            string dsDate = get_text_data("Select CONVERT(VARCHAR, IS_DS_DT, 101) from Issued where IS_NO=" + IndentNo + "");            
            data.Add("M_IND_DT", dsDate);            
            data.Add("M_shift", shift);            
            data.Add("M_W_CLERK", clerk);            
            data.Add("M_cr_by", Constr.currentuser);
            data.Add("M_cr_date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));    
        }

        // what is this why this is
        //public string getVariety(string code)
        //{
        //   return get_text_data("Select vr_name from Variety where vr_code=@code and  vr_Cane_Type="+code+"",Parameter("@Code",code));
        //}
        public string getVariety(string code)
        {
            return get_text_data("Select vr_name from Variety where vr_code=@code", Parameter("@Code", code));
        }

        public void UpdateIssued(string code)
        {
            execute_non_query("Update Issued set is_status=5 where is_no=" + code + "");
        }
    }
}
