using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Report
{
    public class LoaderReport : comman.Comman
    {

        public System.Data.DataTable getTransWiseSummary(string LoaderFrom, string LoaderTo, string CentreFrom, string CentreTo, DateTime dtFrom, DateTime dtTo)
        {
            string Hed =get_text_data("Select UnitName from Unit");
            string sec = get_text_data("Select isnull(numaricvalue,0) from Parameters where id=7");
            string tds = get_text_data("Select isnull(numaricvalue,0) from Parameters where id=8");
            string Q = "Select sec="+sec+",tds="+tds+", co_code TR_CODE,co_name TR_NAME,co_father tr_father,c_code,c_name,isnull(c_ld_rt,0)c_tp_rt,SUM(tt_netWeight)wt,AMT=(isnull(c_ld_rt,0)*SUM(tt_netWeight)),(Select isnull(SUM(TD_Amount),0) from Deduction where CONVERT(date,TD_Date) between '"+dtFrom.ToString("yyyy/MM/dd")+"' and '"+dtTo.ToString("yyyy/MM/dd")+"' and TD_Code=co_code and TD_Is_Trans=0)Ded,'DateFromTo'='"+dtFrom.ToString("dd/MM/yyyy")+"'+'-To-'+'"+dtTo.ToString("dd/MM/yyyy")+"', 'Header'='"+Hed+"' from TTare join Contract on co_code=tt_loader join Centre on c_code=tt_center  where   tt_center between "+CentreFrom+" and "+CentreTo+" and   tt_loader between "+LoaderFrom+" and "+LoaderTo+"  and CONVERT(date,tt_date) between '"+dtFrom.ToString("yyyy/MM/dd")+"' and '"+dtTo.ToString("yyyy/MM/dd")+"'  group by co_code,co_name,co_father,c_code,c_name,c_ld_rt";
            return get_data_set(Q).Tables[0];
        }

        public System.Data.DataTable getLoaderDeatils(string LoaderFrom, string LoaderTo, string CentreFrom, string CentreTo, DateTime dtFrom, DateTime dtTo)
        {
           string Hed = get_text_data("Select UnitName from Unit");
           string query = "Select tt_truckno,tt_date,tt_netWeight,tt_loader tt_trans,co.co_name TR_NAME,tt_center,c.c_name,c.c_ld_rt c_tp_rt,tt_chalanNo,Amt=tt_netWeight*c.c_ld_rt,TT=0,'DateFromTo'='" + dtFrom.ToString("dd/MM/yyyy") + "'+'-To-'+'" + dtTo.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "' From TTare t Join Contract co on co.co_code=t.tt_loader  join Centre c on c.c_code=t.tt_center   where   tt_center between " + CentreFrom + " and " + CentreTo + " and tt_loader between " + LoaderFrom + " and " + LoaderTo + "  and          CONVERT(date,tt_date) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'  order by tt_loader,co.co_name,tt_center";
           return get_data_set(query).Tables[0];
        }

        public System.Data.DataTable getTruckNoWiseSummary(string LoaderFrom, string LoaderTo, string CentreFrom, string CentreTo, DateTime dtFrom, DateTime dtTo)
        {
            string Hed = get_text_data("Select UnitName from Unit");         
            string Query = "Select tt_truckno,tt_date,tt_netWeight,tt_loader tt_trans,co.co_name TR_NAME,tt_center,c.c_name,c.c_ld_rt c_tp_rt,Amt=tt_netWeight*c.c_ld_rt,TT=1,'DateFromTo'='" + dtFrom.ToString("dd/MM/yyyy") + "'+'-To-'+'" + dtTo.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "' From TTare t Join Contract co on co.co_code=t.tt_loader join Centre c on c.c_code=t.tt_center   where   tt_center between " + CentreFrom + " and " + CentreTo + " and   tt_loader between " + LoaderFrom + " and " + LoaderTo + "  and CONVERT(date,tt_date) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'  order by tt_loader,co.co_name,tt_center";
            return get_data_set(Query).Tables[0];
        }

        public System.Data.DataTable getCentreWiseAmount(string LoaderFrom, string LoaderTo,string TransportFrom,string TransportTO, string CentreFrom, string CentreTo, DateTime dtFrom, DateTime dtTo)
        {
            string Hed = get_text_data("Select UnitName from Unit");
            string sec = get_text_data("Select isnull(numaricvalue,0) from Parameters where id=7");
            string tds = get_text_data("Select isnull(numaricvalue,0) from Parameters where id=8");
            string Q = "Select sec=" + sec + ",tds=" + tds + ",c_code,c_name,LODAMT=(isnull(c_ld_rt,0)*SUM(tt_netWeight)),(Select isnull(SUM(TD_Amount),0) from Deduction where CONVERT(date,TD_Date) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' and TD_Code=co_code and TD_Is_Trans=0)LODDed,TRAMT=(isnull(c_tp_rt,0)*SUM(tt_netWeight)),(Select isnull(SUM(TD_Amount),0) from Deduction where CONVERT(date,TD_Date) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' and TD_Code=TR_CODE and TD_Is_Trans=1)TRDed,'DateFromTo'='" + dtFrom.ToString("dd/MM/yyyy") + "'+'-To-'+'" + dtTo.ToString("dd/MM/yyyy") + "', 'Header'='" + Hed + "' From TTare join Contract on co_code=tt_loader join Transporter on TR_CODE=tt_trans join  Centre on c_code=tt_center where   tt_center between " + CentreFrom + " and " + CentreTo + " and   tt_loader between " + LoaderFrom + " and " + LoaderTo + "  and tt_trans between "+TransportFrom+" and "+TransportTO+" and CONVERT(date,tt_date) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'  group by c_code,c_name,c_ld_rt,c_tp_rt,co_code,TR_CODE order by c_code";
            return get_data_set(Q).Tables[0];
        }
    }
}
