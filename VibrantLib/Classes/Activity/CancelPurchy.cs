using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Classes.Activity
{
   public class CancelPurchy : comman.Comman
    {
       
       public DataRow getPurchyData(string Purchyno)
       {
           string query = "Select SO_CODE,SO_NAME,v_code,v_name,g_code,g_name,g_father,md_code,md_name,IS_FTN,IS_COL,convert(varchar,IS_DS_DT,105)BringingDt from Issued join Grower on IS_VILL=g_vill and IS_GROW=g_code join Mode  on md_code=g_mode join Society  on SO_CODE=g_soc_cd join Village  on v_code=g_vill where  IS_NO=@code and IS_STATUS=0";
           return get_data_row(query, Parameter("@code", Purchyno));
       }

       public string CencelPurchy(string PurchyNo)
       {
           string data=""; 
           //// using (SqlConnection connection = new SqlConnection(Constr.constr))
           {
               ////connection.Open();
               //// SqlCommand // cmd = new SqlCommand();
               string Query = "delete from Issued  where IS_NO='" + PurchyNo + "'";
               //// cmd.Connection = connection;
               ////cmd.CommandType = CommandType.Text;
               //query = Query;
               //int a = cmd.ExecuteNonQuery();
               if (execute_non_query(Query))
               {
                   Query = "update Indents set I_NUMBER=0,I_STATUS=0 where I_NUMBER="+PurchyNo+"";
                   //// cmd.Connection = connection;
                   ////cmd.CommandType = CommandType.Text;
                   //query = Query;
                   //a = cmd.ExecuteNonQuery();
                   if (execute_non_query(Query))
                   {
                       data ="1";
                   }
               }
              
           }
           return data;
       }

       public string JamaJari(string PurchyNo)
       {
           string data = "";
           //// using (SqlConnection connection = new SqlConnection(Constr.constr))
           {
               ////connection.Open();
               //// SqlCommand // cmd = new SqlCommand();
               string Query = "update Issued set IS_STATUS=7,is_cancelby=" + Constr.currentuser + ",is_canceldate=GETDATE() where IS_NO=" + PurchyNo + "";
               //// cmd.Connection = connection;
               ////cmd.CommandType = CommandType.Text;
               //query = Query;
               //int a = cmd.ExecuteNonQuery();
               if (execute_non_query(Query))
               {
                   long JamaJariSerial;
                   string jamaJariSerial = get_text_data("Select top 1 s_jamajariserial from Season");
                   long.TryParse(jamaJariSerial, out JamaJariSerial);
                   JamaJariSerial++;
                   Query = "INSERT INTO [dbo].[ISSUED]([IS_NO],[IS_VILL],[IS_GROW],[IS_CATEG],[IS_FTN],[IS_COL],[IS_MODE],[IS_CENTRE],[IS_STATUS],[IS_REVAL] ,[IS_IS_DT],[IS_DS_DT],[IS_SRNO],[IS_TYPE],[IS_CAL_NO],[IS_LFLAG],[IS_OLDNO],[IS_IS_NO],[is_TfrFlag],[IS_OPRLOG],[is_cont_cd],[is_backup_trf],[is_indsr],[Is_FactReq_Centre],[IS_HHT],[IS_MSG_FLAG],[is_candate],[is_alt_cn],[is_tag],[IS_TAG_DATE],Is_SheetNO,IS_Print_Flag,IS_Pur_Serial,is_variety,IS_Cr_Date,IS_Cr_By) Select " + JamaJariSerial + ",[IS_VILL],[IS_GROW],[IS_CATEG],[IS_FTN],[IS_COL],[IS_MODE],[IS_CENTRE],0,[IS_REVAL] ,GETDATE(),GETDATE(),   [IS_SRNO],[IS_TYPE],[IS_CAL_NO],[IS_LFLAG],"+PurchyNo+",[IS_IS_NO],[is_TfrFlag],[IS_OPRLOG],[is_cont_cd],[is_backup_trf],[is_indsr],[Is_FactReq_Centre],[IS_HHT],[IS_MSG_FLAG],[is_candate],[is_alt_cn],[is_tag],[IS_TAG_DATE],Is_SheetNO,IS_Print_Flag,IS_Pur_Serial,is_variety,GETDATE(),"+Constr.currentuser+" from Issued where IS_NO=" + PurchyNo + "";
                   //// cmd.Connection = connection;
                   ////cmd.CommandType = CommandType.Text;
                   //query = Query;
                   //a = cmd.ExecuteNonQuery();
                   execute_non_query(Query);
                   Query = "update Indents set I_NUMBER=" + JamaJariSerial + " where I_NUMBER=" + PurchyNo + "";
                   //// cmd.Connection = connection;
                   ////cmd.CommandType = CommandType.Text;
                   //query = Query;
                   //a = cmd.ExecuteNonQuery();
                   execute_non_query(Query);
                   Query = "Update Season set s_jamajariserial=" + JamaJariSerial + "";
                   //// cmd.Connection = connection;
                   ////cmd.CommandType = CommandType.Text;
                   //query = Query;
                   //a = cmd.ExecuteNonQuery();
                   if (execute_non_query(Query))
                   {
                       data = "1";
                   }
               }

           }
           return data;
       }
    }
}
