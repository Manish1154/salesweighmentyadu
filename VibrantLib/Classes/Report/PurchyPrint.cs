using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes.Report
{
   public class PurchyPrint : Comman
    {
       public string getVarietyName(string code, string CanePara)
       {
           return get_text_data("Select vr_name from variety where vr_code=@code and vr_Cane_Type=" + CanePara + " and vr_lock=0", Parameter("@code", code));
       }


       public System.Data.DataSet getData(string SocietyFrom, string SocietytO, string CenterFrom, string CenterTO, DateTime IssueDate, DateTime DssDate, string CaneType, string SheetNo, string Variety,string PFlag)
       {
           DataSet ds = new DataSet(); 
           string issueDate = ((IssueDate.Day.ToString().Trim().Length == 1 ? "0" + IssueDate.Day.ToString() : IssueDate.Day.ToString()) + "/" + (IssueDate.Month.ToString().Trim().Length == 1 ? "0" + IssueDate.Month.ToString() : IssueDate.Month.ToString()) + "/" + IssueDate.Year.ToString());
           string dssDate = ((DssDate.Day.ToString().Trim().Length == 1 ? "0" + DssDate.Day.ToString() : DssDate.Day.ToString()) + "/" + (DssDate.Month.ToString().Trim().Length == 1 ? "0" + DssDate.Month.ToString() : DssDate.Month.ToString()) + "/" + DssDate.Year.ToString());

           string Catg="";
           if(CaneType=="1")
           {
           Catg="11,21,31";
           }
           else if(CaneType=="2")
           {
           Catg="12,22,32";
           }
           else if(CaneType=="3")
           {
           Catg="13,23,33";
           }
           int pFlag;
           int.TryParse(PFlag, out pFlag);
           if (Variety.Length > 0)
           {
               string Query = "";
               if (pFlag == 0)
               {
                   Query = "Select IS_NO, IS_VILL, v_name, IS_GROW, g_name, g_father, g_Uni_Code, g_accnum, SO_NAME, S_QmsNo,B_NAME, S_IvrsNo, S_website,S_SetTokValidDay,s_StartYear, IS_CATEG, varity, IS_FTN, IS_COL, IS_MODE, md_name, IS_CENTRE, c_name, CONVERT(nvarchar,IS_IS_DT,103)IS_IS_DT, CONVERT(nvarchar,IS_DS_DT,103)IS_DS_DT, IS_Print_Flag,vr_name from View_PurchyPrint p join Variety v on p.varity=v.vr_code and v.vr_Cane_Type= p.IS_CATEG%10  where CONVERT(nvarchar,IS_IS_DT,103)=@IS_IS_DT and CONVERT(nvarchar,IS_DS_DT,103)=@IS_DS_DT and IS_CENTRE between @CenterFrom and  @CenterTO and so_code between @SocietyFrom and  @SocietytO and IS_SheetNo=@IS_SheetNo and IS_CATEG in(" + Catg + ") and varity=@varity and IS_Print_Flag=0";
               }
               else if (pFlag == 1)
               {
                   Query = "Select IS_NO, IS_VILL, v_name, IS_GROW, g_name, g_father, g_Uni_Code, g_accnum, SO_NAME, S_QmsNo,B_NAME, S_IvrsNo, S_website,S_SetTokValidDay,s_StartYear, IS_CATEG, varity, IS_FTN, IS_COL, IS_MODE, md_name, IS_CENTRE, c_name, CONVERT(nvarchar,IS_IS_DT,103)IS_IS_DT, CONVERT(nvarchar,IS_DS_DT,103)IS_DS_DT, IS_Print_Flag,vr_name from View_PurchyPrint p join Variety v on p.varity=v.vr_code and v.vr_Cane_Type= p.IS_CATEG%10  where CONVERT(nvarchar,IS_IS_DT,103)=@IS_IS_DT and CONVERT(nvarchar,IS_DS_DT,103)=@IS_DS_DT and IS_CENTRE between @CenterFrom and  @CenterTO and so_code between @SocietyFrom and  @SocietytO and IS_SheetNo=@IS_SheetNo and IS_CATEG in(" + Catg + ") and varity=@varity";
               }
               ds = get_data_set(Query, Parameter("@IS_IS_DT", issueDate), Parameter("@IS_DS_DT", dssDate), Parameter("@CenterFrom", CenterFrom), Parameter("@CenterTO", CenterTO), Parameter("@SocietyFrom", SocietyFrom), Parameter("@SocietytO", SocietytO), Parameter("@IS_SheetNo", SheetNo), Parameter("@varity", Variety));

           }
           else
           {
                string Query = "";
                if (pFlag == 0)
                {
                    Query = "Select IS_NO, IS_VILL, v_name, IS_GROW, g_name, g_father, g_Uni_Code, g_accnum, SO_NAME, S_QmsNo,B_NAME ,S_IvrsNo, S_website,S_SetTokValidDay,s_StartYear, IS_CATEG, varity, IS_FTN, IS_COL, IS_MODE, md_name, IS_CENTRE, c_name, CONVERT(nvarchar,IS_IS_DT,103)IS_IS_DT, CONVERT(nvarchar,IS_DS_DT,103)IS_DS_DT, IS_Print_Flag,vr_name from View_PurchyPrint p join Variety v on p.varity=v.vr_code and v.vr_Cane_Type= p.IS_CATEG%10  where CONVERT(nvarchar,IS_IS_DT,103)=@IS_IS_DT and CONVERT(nvarchar,IS_DS_DT,103)=@IS_DS_DT and IS_CENTRE between @CenterFrom and  @CenterTO and so_code between @SocietyFrom and  @SocietytO and IS_SheetNo=@IS_SheetNo and IS_CATEG in(" + Catg + ")and IS_Print_Flag=0 ";
                }
                else if (pFlag == 1)
                {
                    Query = "Select IS_NO, IS_VILL, v_name, IS_GROW, g_name, g_father, g_Uni_Code, g_accnum, SO_NAME, S_QmsNo,B_NAME ,S_IvrsNo, S_website,S_SetTokValidDay,s_StartYear, IS_CATEG, varity, IS_FTN, IS_COL, IS_MODE, md_name, IS_CENTRE, c_name, CONVERT(nvarchar,IS_IS_DT,103)IS_IS_DT, CONVERT(nvarchar,IS_DS_DT,103)IS_DS_DT, IS_Print_Flag,vr_name from View_PurchyPrint p join Variety v on p.varity=v.vr_code and v.vr_Cane_Type= p.IS_CATEG%10  where CONVERT(nvarchar,IS_IS_DT,103)=@IS_IS_DT and CONVERT(nvarchar,IS_DS_DT,103)=@IS_DS_DT and IS_CENTRE between @CenterFrom and  @CenterTO and so_code between @SocietyFrom and  @SocietytO and IS_SheetNo=@IS_SheetNo and IS_CATEG in(" + Catg + ")";
                }
               ds = get_data_set(Query, Parameter("@IS_IS_DT", issueDate), Parameter("@IS_DS_DT", dssDate), Parameter("@CenterFrom", CenterFrom), Parameter("@CenterTO", CenterTO), Parameter("@SocietyFrom", SocietyFrom), Parameter("@SocietytO", SocietytO), Parameter("@IS_SheetNo", SheetNo));
           }

           return ds;
       }

       public int UpdatePrintedPurchy(string isnumbers)
       {

           string Query = "update ISSUED set IS_Print_Flag=1 where is_no in(" + isnumbers + ")";
           if(execute_non_query( Query))
           {
               return 1;
           }
           else
           {
               return 0;
           }
          
       }
       public string getPurchyFlag()
       {
           return get_text_data("Select top 1 S_Print_Purchy_Flag from Season");
       }

       public DataTable getPrurchyFormat()
       {
           return get_data_set("Select * from PURCHY_FORMAT order by PF_LINE_NO,PF_ROW_FR").Tables[0];
       }

       public DataTable getPrintPurchyData(string columns)
       {
           return get_data_set("Select " + columns + " from vwPurchyPrint").Tables[0];
       }
    }
}
