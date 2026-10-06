using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
   public class MillPurchyModification:comman.Comman
    {
       public System.Data.DataRow getPurchyData(string M_NUMBER)
       {
           return get_data_row("SELECT  CONVERT(varchar,M_DATE,103)M_DATE,M_IND_NO,M_CENTRE,c_name, M_MODE, md_name, M_W_CLERK,u_name,g_code,v_code,v_name,M_VILL,M_GROW,g_name,g_father,M_GROSS,M_TARE,M_JOONA,(M_GROSS-M_TARE-M_JOONA)Net,M_AMOUNT,M_CATEG,Cane_type.Name FROM MILL_PUR INNER JOIN Centre ON M_CENTRE = c_code INNER JOIN Mode ON   M_MODE = md_code INNER JOIN Users ON  M_W_CLERK = u_code INNER JOIN Village ON M_VILL = v_code INNER JOIN Cane_type ON M_CANE_TYPE = Cane_type.Code INNER JOIN Grower ON  M_VILL = Grower.g_vill AND M_GROW=g_code where M_NUMBER=@M_NUMBER and M_CENTRE<>800 and M_HHT=0", Parameter("@M_NUMBER", M_NUMBER));
       }
    }
}
