using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.HHC
{
   public class CentreSetting:comman.Comman
    {

       public System.Data.DataRow GetCentreData(string code)
       {
           return get_data_row("Select c_name,C_MACHINE_Cd ,C_Tot_Slip,C_ADVANCE_DAYS,C_VALID_DAYS,Convert(varchar,C_FREEDT,103)C_FREEDT,C_LASTCNT_MP_NO,C_REPRINT_LST_SLIP  from Centre where c_code=@code", Parameter("@code", code));
       }


      
       public bool UpdateCentre(string Code, string AdvDay, string ValidDays, DateTime dtDate, string Reprint, string LastSplipNo,string Machinecd,string NoPurchy)
       {
           string Date = "01/01/1900";
           if (dtDate != new DateTime())
           {
               Date = dtDate.ToString("MM/dd/yyyy");
           }
           return execute_non_query("Update Centre set C_ADVANCE_DAYS=@AdvDay,C_VALID_DAYS=@ValidDays,C_FREEDT=@dtDate,C_LASTCNT_MP_NO=@LastSplipNo,C_REPRINT_LST_SLIP=@Reprint,C_MACHINE_Cd=@C_MACHINE_Cd,C_Tot_Slip=@C_Tot_Slip where c_code=@Code", Parameter("@Code", Code), Parameter("@AdvDay", AdvDay), Parameter("@ValidDays", ValidDays), Parameter("@dtDate", Date), Parameter("@Reprint", Reprint), Parameter("@LastSplipNo", LastSplipNo), Parameter("@C_MACHINE_Cd", Machinecd), Parameter("@C_Tot_Slip", NoPurchy));
       }

       public string CheckMachineCd(string code)
       {
           return get_text_data("Select 1 from HHCVIS_MachineID where M_MachineCD=@code", Parameter("@code", code));
       }
    }
}
