using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Classes.Payment.CashPayment
{
   public class CaneRate:comman.Comman
    {

        public string CheckIndentno(string code)
        {
            return get_text_data("Select M_IND_NO from MILL_PUR where M_IND_NO=@code and M_ADV_AMT=0 ", Parameter("@code", code));
        }

        public string checkVillinMillpur(string indentno, string villcode)
        {
            return get_text_data("Select M_IND_NO from MILL_PUR where M_IND_NO=@code and M_VILL=@vill ", Parameter("@code", indentno), Parameter("@vill", villcode));
        }

        public string getVillageName(string code)
        {
            return get_text_data("Select v_name from village where v_code=@vill ",Parameter("@vill", code));
        }

        public string checkGroMillpur(string indentno, string grow)
        {
            return get_text_data("Select M_IND_NO from MILL_PUR where M_IND_NO=@code and M_GROW=@grow ", Parameter("@code", indentno), Parameter("@grow", grow));
        }

        public DataRow getGrowerName(string vill, string code)
        {
            return get_data_row("Select g_name,g_father from grower where g_vill=@vill and g_code=@code ", Parameter("@vill", vill), Parameter("@code", code));
            
        }

        public int InsertSpl(string indenno, string facrate, string cashrate,string holdrate)
        {
            int a = 0;
            // using (SqlConnection connection = new SqlConnection(Constr.constr))
            {
                //connection.Open();
                // SqlCommand // cmd = new SqlCommand();
                // cmd.Connection = connection;
                //cmd.CommandType = CommandType.Text;
                string query = "insert into SPLRATE(SPL_INDENT, SPL_FAC_RATE, SPL_CASH_RATE, SPL_HOLD_RATE,SPL_cr_by,SPL_cr_date)values(@indentno,@frate,@crate,@hrate,@user,@date)";
                execute_non_query(query,
                Parameter("@indentno", indenno),
                Parameter("@frate", facrate),
                Parameter("@crate", cashrate),
                Parameter("@hrate", holdrate),
                Parameter("@User", Constr.currentuser),
                Parameter("@date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss")));                
                           
            }
            return a;
        }

        public string checkinSplRate(string code)
        {
            return get_text_data("Select top 1 1 from SPLRATE where SPL_Indent=@indent", Parameter("@indent", code));
        }

        public int InsertRate(string FacRateEar, string FacRateGen, string FacRateRej, string CashRateEar, string CashRateGen, string CashRateRej, string HoldRateEar, string HoldRateGen, string HoldRateRej,string type)
        {
            int a = 0;
            // using (SqlConnection connection = new SqlConnection(Constr.constr))
            {
                //connection.Open();
                // SqlCommand // cmd = new SqlCommand();
                // cmd.Connection = connection;
                //cmd.CommandType = CommandType.Text;
                string query = "insert into FactoryRate(FR_Fac_Ear, FR_Fac_Gen, FR_Fac_Rej, FR_Cash_Ear, FR_Cash_Gen, FR_Cash_Rej, FR_Hold_Ear, FR_Hold_Gen, FR_Hold_Rej, FR_TYPE, FR_CR_BY, FR_CR_DATE)values(@FR_Fac_Ear, @FR_Fac_Gen, @FR_Fac_Rej, @FR_Cash_Ear, @FR_Cash_Gen, @FR_Cash_Rej, @FR_Hold_Ear, @FR_Hold_Gen, @FR_Hold_Rej, @FR_TYPE, @FR_CR_BY, @FR_CR_DATE)";
                if(execute_non_query(query,
                Parameter("@FR_Fac_Ear", FacRateEar),
                Parameter("@FR_Fac_Gen", FacRateGen),
                Parameter("@FR_Fac_Rej", FacRateRej),
                Parameter("@FR_Cash_Ear", CashRateEar),
                Parameter("@FR_Cash_Gen", CashRateGen),
                Parameter("@FR_Cash_Rej", CashRateRej),
                Parameter("@FR_Hold_Ear", HoldRateEar),
                Parameter("@FR_Hold_Gen", HoldRateGen),
                Parameter("@FR_Hold_Rej", HoldRateRej),
                Parameter("@FR_TYPE", type),
                Parameter("@FR_CR_BY", Constr.currentuser),
                Parameter("@FR_CR_DATE", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"))))
                {
                    a = 1;
                }
                
            }
            return a; 
        }

        public string CheckData(string type)
        {
            DateTime dt = Constr.getDateTime();
            string Date = ((dt.Day.ToString().Trim().Length == 1 ? "0" + dt.Day.ToString() : dt.Day.ToString()) + "/" + (dt.Month.ToString().Trim().Length == 1 ? "0" + dt.Month.ToString() : dt.Month.ToString()) + "/" + dt.Year.ToString());
            return get_text_data("select top 1 1 from FactoryRate where FR_TYPE='"+type+"' and Convert(varchar,FR_CR_Date,103)=@dt",Parameter("@dt",Date));
        }
    }
}
