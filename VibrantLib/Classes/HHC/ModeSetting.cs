using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.HHC
{
    public class ModeSetting : comman.Comman
    {
        public System.Data.DataRow GetModeData(string code)
        {
            return get_data_row("Select MD_CENTREMIN_GR,md_name,MD_CENTREMAX_GR,MD_CentreMin_Tr,MD_CentreMax_Tr,MD_CentreMin_Nt,MD_CentreMax_Nt from Mode where md_code=@code", Parameter("@code", code));
        }

        public bool UpdateMode(string Code ,string MaxGross ,string MinGross ,string MaxTare ,string MinTare ,string MaxNet ,string MinNet)
        {

            return execute_non_query("update Mode set MD_CENTREMIN_GR=@MD_CENTREMIN_GR,MD_CENTREMAX_GR=@MD_CENTREMAX_GR,MD_CentreMin_Tr=@MD_CentreMin_Tr,MD_CentreMax_Tr=@MD_CentreMax_Tr,MD_CentreMin_Nt=@MD_CentreMin_Nt,MD_CentreMax_Nt=@MD_CentreMax_Nt,up_by="+Constr.currentuser+",up_date=getdate() where md_code=@code", Parameter("@MD_CENTREMIN_GR", MinGross), Parameter("@MD_CENTREMAX_GR", MaxGross), Parameter("@MD_CentreMin_Tr", MinTare), Parameter("@MD_CentreMax_Tr", MaxTare), Parameter("@MD_CentreMin_Nt", MinNet), Parameter("@MD_CentreMax_Nt", MaxNet), Parameter("@code", Code));
        }
    }
}
