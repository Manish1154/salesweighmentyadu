using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes.Report
{
    public class WeightmentSheet : Comman
    {
        public DataSet get_Report_Data(DateTime d1, DateTime d2)
        {
            string unit = get_text_data("Select UnitName from Unit");
            string query = @"Select '" + unit + "' as unit,c.name as Categ,M_Date,M_NUMBER,M_IND_NO,M_VILL,v_name,M_GROW,g_name,g_father,M_GROSS,M_TARE,M_JOONA,M_FinalWt,M_AMOUNT from MILL_PUR m  join Grower g on g.g_vill=m.M_VILL and g.g_code=m.M_GROW   join Cane_type c on c.Code=M_CATEG   join Village v on v_code=M_VILL                                  where Cast(M_DATE as date) between '" + d1.ToString("MM/dd/yyyy") + "' and '" + d2.ToString("MM/dd/yyyy") + "' and M_CENTRE in(293) order by M_DATE";
                                  return get_data_set(query);
        }
//        public DataSet getReport(string CentreFrom, string CentreTo, DateTime dtFrom, DateTime dtTo)
//        {
//                            string sql = "";
//                            sql = @"Select MPR_NO,SPR_NO, 'THE KISAN SAHKARI CHINI MILLS LTD' as Header , m.DEL_CNT_CD 'Centre Code',
//                (Select top 1 Center_Name from Center where Center_Code=DEL_CNT_CD)'Centre Name',
//                m.VLG_CD,
//                (Select top 1 Village_Name from Village  where village_code=m.VLG_CD)'Village Name',
//                m.GRW_CD,
//                (Select top 1 g_name from grower where g_vill=m.VLG_CD and g_code=M.GRW_CD and g_unique_cd=m.GRW_UNIQUECD)'Grower Name',
//                (Select top 1 g_father from grower where g_vill=m.VLG_CD and g_code=M.GRW_CD and g_unique_cd=m.GRW_UNIQUECD)'Grower Father',
//                convert(nvarchar,m.MPR_DT,103) MPR_DT,
//                (Select top 1 Description from CaneType where CaneType=m.CAN_TYPE)'Cane Type',
//                m.GROSS_WT,m.TARE_WT,cast(((m.GROSS_WT-m.TARE_WT)*.01) as numeric(10,2)) as Joona,m.NET_WT,m.TOT_AMT from MillPurchi m 
//                where CONVERT(date,m.MPR_DT) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' and ((Select top 1 g_name from grower where g_vill=m.VLG_CD and g_code=M.GRW_CD and g_unique_cd=m.GRW_UNIQUECD) is not null and (Select top 1 Village_Name from Village where VLG_CD=m.VLG_CD) is not null ) and (Select top 1 Description from CaneType where CaneType=m.CAN_TYPE) is not null  and DEL_CNT_CD between " + CentreFrom + " and " + CentreTo + " and M_CENTRE not in(293)  order by DEL_CNT_CD,m.MPR_DT";
//                            //string Update_Query = "update MillPurchi  set is_checklist=ISNULL(is_checklist,0)+1 where CONVERT(date,MPR_DT) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' and ((Select top 1 g_name from grower where g_vill=VLG_CD and g_code=GRW_CD and g_unique_cd=GRW_UNIQUECD) is not null and (Select top 1 Village_Name from Village where VLG_CD=VLG_CD) is not null ) and (Select top 1 Description from CaneType where CaneType=CAN_TYPE) is not null   and DEL_CNT_CD between " + CentreFrom + " and " + CentreTo + "  and isnull(is_checklist,0)<1";
//            //UpdateCheckList(Update_Query);
//                            return get_data_set(sql);
//        }

        public DataSet getReport(string CentreFrom, string CentreTo, DateTime dtFrom, DateTime dtTo,string rep)
        {
            string sql = "";
            if (rep == "0")
            {
                sql = @"Select M_NUMBER MPR_NO,M_old_NUMBER SPR_NO, 'THE KISAN SAHKARI CHINI MILLS LTD' as Header , M_CENTRE 'Centre Code',
                (Select top 1 c_name from Centre where c_code=M_CENTRE)'Centre Name',
                m.M_VILL VLG_CD,
                (Select top 1 v_name from Village  where v_code=m.M_VILL)'Village Name',
                m.M_GROW GRW_CD,
                (Select top 1 g_name from grower where g_vill=m.M_VILL and g_code=M.M_GROW )'Grower Name',
                (Select top 1 g_father from grower where g_vill=m.M_VILL and g_code=M.M_GROW )'Grower Father',
                convert(nvarchar,m.M_DATE,103) MPR_DT,
                (Select top 1 name from Cane_type where Code=m.M_CANE_TYPE)'Cane Type',
                m.M_GROSS GROSS_WT,m.M_TARE TARE_WT,M_JOONA Joona,m.M_FinalWt NET_WT,m.M_AMOUNT TOT_AMT from MILL_PUR m
                where M_Reprint=0 and  CONVERT(date,m.M_DATE) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' and ((Select top 1 g_name from grower where g_vill=m.M_VILL and g_code=M.M_GROW) is not null and (Select top 1 v_name from Village where v_code=m.M_VILL) is not null ) and (Select top 1 name from Cane_type where code=m.M_CANE_TYPE) is not null  and M_CENTRE between " + CentreFrom + " and " + CentreTo + " and M_CENTRE not in(293)  order by M_CENTRE,m.M_DATE";
            }
            else
            {
                sql = @"Select M_NUMBER MPR_NO,M_old_NUMBER SPR_NO, 'THE KISAN SAHKARI CHINI MILLS LTD' as Header , M_CENTRE 'Centre Code',
                (Select top 1 c_name from Centre where c_code=M_CENTRE)'Centre Name',
                m.M_VILL VLG_CD,
                (Select top 1 v_name from Village  where v_code=m.M_VILL)'Village Name',
                m.M_GROW GRW_CD,
                (Select top 1 g_name from grower where g_vill=m.M_VILL and g_code=M.M_GROW )'Grower Name',
                (Select top 1 g_father from grower where g_vill=m.M_VILL and g_code=M.M_GROW )'Grower Father',
                convert(nvarchar,m.M_DATE,103) MPR_DT,
                (Select top 1 name from Cane_type where Code=m.M_CANE_TYPE)'Cane Type',
                m.M_GROSS GROSS_WT,m.M_TARE TARE_WT,M_JOONA Joona,m.M_FinalWt NET_WT,m.M_AMOUNT TOT_AMT from MILL_PUR m
                where CONVERT(date,m.M_DATE) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' and ((Select top 1 g_name from grower where g_vill=m.M_VILL and g_code=M.M_GROW) is not null and (Select top 1 v_name from Village where v_code=m.M_VILL) is not null ) and (Select top 1 name from Cane_type where code=m.M_CANE_TYPE) is not null  and M_CENTRE between " + CentreFrom + " and " + CentreTo + " and M_CENTRE not in(293)  order by M_CENTRE,m.M_DATE";
            }
            
            
            //string Update_Query = "update MillPurchi  set is_checklist=ISNULL(is_checklist,0)+1 where CONVERT(date,MPR_DT) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' and ((Select top 1 g_name from grower where g_vill=VLG_CD and g_code=GRW_CD and g_unique_cd=GRW_UNIQUECD) is not null and (Select top 1 Village_Name from Village where VLG_CD=VLG_CD) is not null ) and (Select top 1 Description from CaneType where CaneType=CAN_TYPE) is not null   and DEL_CNT_CD between " + CentreFrom + " and " + CentreTo + "  and isnull(is_checklist,0)<1";
            //UpdateCheckList(Update_Query);
            return get_data_set(sql);
        }
    }
}
