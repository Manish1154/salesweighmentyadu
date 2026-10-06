using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
    public class Pressmud_Data
    {

        public DataRow getGrowerData(string VillageCode, string Grower)
        {
            string Query = @"select g_code,g_name,g_father,g_phone g_phonno,g_bankcd,bnk_name,bnk_ifsc,g_tarea,g_bquota,g_bankac,G_ADHAR_NO g_adhar,so_name from  VIB_grower 
                            join VIB_VILLAGE on v_code = g_vill
                            left outer join VIB_BANKS on bnk_code = g_bankcd
                            left outer join vib_society on so_code = g_soc_cd where g_vill=" + VillageCode + " and g_code=" + Grower;
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }

        public DataRow getTokenDataForDel(string TokenNo, string Season)
        {
            string Query = @"select v_code,v_name,g_code,g_name,g_father,g_phone g_phonno,g_bankcd,bnk_name,bnk_ifsc,g_tarea,g_bquota,g_bankac, G_ADHAR_NO g_adhar,so_name,pd_pm_qty,pd_mobileno,PD_STATUS_DESC,
                                Format(pd_delv_dt,'dd/MM/yyyy')deldate,pd_status,PD_TOK_TYPE from PRESSMUD_DTL
                                join  VIB_grower  on  g_vill=pd_vill and g_code = pd_grow
                                join VIB_VILLAGE on v_code = g_vill
                                left outer join VIB_BANKS on bnk_code = g_bankcd
                                left outer join vib_society on so_code = g_soc_cd
                                where pd_season='" + Season + "' and pd_token=" + TokenNo;
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }



        public int getmaxToken()
        {
            string query = "select ISNULL(pressmud_token,0)+1 from  season";
            return Convert.ToInt32(oracle.OracleDb.get_String(query, Constr.constr));
        }
        public int getBookingQtyByDate(string Date)
        {
            decimal BookQty = 0;
            string query = "select SUM(PD_PM_QTY) from PRESSMUD_DTL where CAST(pd_delv_dt AS DATE)='" + Date + "' and  pd_status!=6";
            string bqty = oracle.OracleDb.get_String(query, Constr.constr);
            decimal.TryParse(bqty, out BookQty);
            return (int)BookQty;
        }
        public int getBookingQtyBySeason(string Season)
        {
            decimal BookQty = 0;
            string query = @"select sum(case when (oth_gross-oth_tare)>pd_pm_qty then (oth_gross-oth_tare) else  pd_pm_qty end) from  Pressmud_Dtl 
                            left outer join other_cane on oth_pm_refno = pd_token and oth_gross> 0 and oth_tare> 0
                            where pd_season = '" + Season + "' and pd_status!= 6 and pd_mast_tokno=0";
            string bqty = oracle.OracleDb.get_String(query, Constr.constr);
            decimal.TryParse(bqty, out BookQty);
            return (int)BookQty;
        }
        public int getBookingBySeason_Vill_Grow(string Season, string Vill, string Grow)
        {
            int BookQty = 0;
            string query = "select count(*) from PRESSMUD_DTL where PD_SEASON='" + Season + "' and PD_VILL=" + Vill + " and PD_GROW=" + Grow + " and PD_STATUS!= 6";
            string bqty = oracle.OracleDb.get_String(query, Constr.constr);
            int.TryParse(bqty, out BookQty);
            return BookQty;
        }

        public int getFocBookingBySeason_Vill_Grow(string Season, string Vill, string Grow)
        {
            int BookQty = 0;
            string query = "select count(*) from PRESSMUD_DTL where PD_SEASON='" + Season + "' and PD_VILL=" + Vill + " and PD_GROW=" + Grow + " and PD_STATUS!= 6 and PD_TOK_TYPE=1";
            string bqty = oracle.OracleDb.get_String(query, Constr.constr);
            int.TryParse(bqty, out BookQty);
            return BookQty;
        }


        public int getSplQty(string Season, string Vill, string Grow)
        {
            decimal BookQty = 0;
            string query = "SELECT sum(ps_pm_qty) FROM PRESSMUD_SPCIAL where ps_season='"+Season+"' and ps_vill="+Vill+" and ps_grow="+Grow+ "";
            string bqty = oracle.OracleDb.get_String(query, Constr.constr);
            decimal.TryParse(bqty, out BookQty);
            return (int) BookQty;
        }


        public bool InsertSpecial(string PS_SEASON, string PS_VILL, string PS_GROW, string PS_PM_QTY, string PS_ENT_OPER, string PS_AUTH_BY, string PS_STATUS)
        {
            bool flag = false;
            string query = "INSERT INTO PRESSMUD_SPCIAL (PS_SEASON,PS_VILL,  PS_GROW,  PS_PM_QTY,  PS_ENT_OPER,  PS_ENT_DTTM,  PS_AUTH_BY,  PS_STATUS ) values('" + PS_SEASON + "','" + PS_VILL + "', '" + PS_GROW + "', '" + PS_PM_QTY + "', '" + PS_ENT_OPER + "', getdate(), '" + PS_AUTH_BY + "','" + PS_STATUS + "')";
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

        public DataRow getSeasonDT()
        {
            string Query = @"select PRESSMUD_BK_START_DT,PRESSMUD_BK_END_DT from Season ";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }
        public string getPurchaseData(string VillageCode, string Grower)
        {
            string Query = @"select ISNULL(sum(m_gross-m_tare-m_joona),0) from vib_mill_pur where m_vill=" + VillageCode + " and m_grow=" + Grower + "";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
        public string getSurveyArea(string VillageCode, string Grower)
        {
            string Query = @"select ISNULL(sum(pl_area),0) from vib_plots where pl_vill=" + VillageCode + " and pl_grow=" + Grower + "";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
        public string getQueQty(string VillageCode, string Grower, string SEASON)
        {
            string Query = @"select SUM(PD_PM_QTY) from PRESSMUD_DTL WHERE PD_STATUS=1 AND PD_VILL=" + VillageCode + " AND PD_GROW=" + Grower + " AND PD_SEASON='" + SEASON + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }

        public string getAppByName(string Code)
        {
            string Query = @"SELECT  SAP_EMP_NM FROM VIB_EMP_MAST where SAP_EMP_CD="+ Code;
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }


        public string getAvailQty(string VillageCode, string Grower, string SEASON)
        {
            string Query = @"select sum(pd_pm_qty) from  Pressmud_Dtl 
                             where pd_season = '"+ SEASON + "' and pd_vill='"+ VillageCode + "' and pd_grow='"+ Grower + "' and pd_status not in(1,6)";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
        public string getOnDateTodate(string User,  string SEASON)
        {
           // string Query = @"select 'Booking Status: OnDate: '+ (Select count(*) from PRESSMUD_DTL where CAST(PD_ENT_DT AS DATE)=CAST(getdate() AS DATE) and pd_oper='" + User + "' and PD_SEASON='"+SEASON+ "' and pd_status!=6) +'/'+ (Select ISNULL(sum(pd_pm_qty),0) from PRESSMUD_DTL where CAST(PD_ENT_DT AS DATE)=CAST(getdate() AS DATE) and pd_oper='" + User + "' and PD_SEASON='" + SEASON + "' and pd_status!=6) +'       Todate: '+ (Select count(*) from PRESSMUD_DTL where  pd_oper='" + User + "' and PD_SEASON='" + SEASON + "' and pd_status!=6) +'/'+ (Select ISNULL(sum(pd_pm_qty),0) from PRESSMUD_DTL where   pd_oper='" + User + "' and PD_SEASON='" + SEASON + "' and pd_status!=6 ) from dual";
            string Query = @" select  +'Booking Status: OnDate: '+ CAST((Select count(*) from PRESSMUD_DTL where CAST(PD_ENT_DT AS DATE)=CAST(GETDATE() AS DATE) and pd_oper='" + User + "' and PD_SEASON='" + SEASON + "' and pd_status!=6) AS VARCHAR) +'/'+ CAST((Select ISNULL(sum(pd_pm_qty),0) from PRESSMUD_DTL where CAST(PD_ENT_DT AS DATE)=CAST(GETDATE() AS DATE) and pd_oper='" + User + "' and PD_SEASON='" + SEASON + "' and pd_status!=6)AS varchar) +' Todate: '+ CAST((Select count(*) from PRESSMUD_DTL where  pd_oper= '"+ User + "' and PD_SEASON='" + SEASON + "' and pd_status!=6) AS varchar) +'/'+CAST((Select ISNULL(sum(pd_pm_qty),0) from PRESSMUD_DTL where   pd_oper='" + User + "' and PD_SEASON='" + SEASON + "'  and pd_status!=6 )AS varchar) ";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
        
        public DataTable getSevenDaySummary(string DateFrom, string DateTo, string SEASON)
        {
            //  string Query = @"select SUM(PD_PM_QTY) from PRESSMUD_DTL WHERE PD_STATUS=1 AND PD_VILL=" + VillageCode + " AND PD_GROW=" + Grower + " AND PD_SEASON='" + SEASON + "'";

            string Query = @"select FORMAT(pd_delv_dt,'YYYYMMDD')DT,SUM(PD_PM_QTY)QTY 
                     from PRESSMUD_DTL WHERE PD_STATUS!=6 AND PD_SEASON='" + SEASON + "' and CAST(pd_delv_dt AS DATE) between '" + DateFrom + "' AND '" + DateTo + "'  GROUP BY FORMAT(pd_delv_dt,'YYYYMMDD')";

            return oracle.OracleDb.get_Dataset(Query, Constr.constr).Tables[0];
        }
        public DataTable getGridData(string vill, string Grow, string SEASON)
        {
            string Query = "select pd_token \"Token No.\",Format(pd_ent_dttm,'DD/MM/YYYY HH:mm')\"Booking DateTm\",PD_PM_QTY Qty,pd_delv_dt \"Delv.Date\",PD_MOBILENO MobileNo,  PD_STATUS Status,PD_STATUS_DESC Remarks,' '\"Receiving Dt\" from PRESSMUD_DTL join vib_village on pd_vill = v_code join vib_Grower on pd_vill = g_vill and  pd_grow = g_code where PD_VILL = " + vill + " and pd_grow = " + Grow + " and PD_SEASON='" + SEASON + "' order by PD_ENT_DTTM desc";

            return oracle.OracleDb.get_Dataset(Query, Constr.constr).Tables[0];
        }
        public DataTable getGridDataSPL(string vill, string Grow, string SEASON)
        {
            string Query = @"Select PS_PM_Qty QTY,FORMAT(ps_ent_dttm,'dd-MM-yyyy HH:mm')DateTime,PS_ENT_OPER UserCode ,user_name UserName,PS_AUTH_BY AuthCode,SAP_EMP_NM AuthName,ps_status Status from PRESSMUD_SPCIAL
                            left outer join vibusers on user_login = PS_ENT_OPER
                            left outer join VIB_EMP_MAST on SAP_EMP_CD = PS_AUTH_BY where PS_VILL = " + vill + " and ps_grow = " + Grow + " and PS_SEASON='" + SEASON + "' order by ps_ent_dttm desc";

            return oracle.OracleDb.get_Dataset(Query, Constr.constr).Tables[0];
        }

        public string getQueCount(string VillageCode, string Grower, string SEASON)
        {
            string Query = @"select Count(*) from PRESSMUD_DTL WHERE PD_STATUS=1 AND PD_VILL=" + VillageCode + " AND PD_GROW=" + Grower + " AND PD_SEASON='" + SEASON + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
        public bool InsertToken(string PD_SEASON, string PD_TOKEN, string PD_VILL, string PD_GROW, string PD_DELV_DT, string PD_BQ, string PD_PM_QTY, string PD_TOKEN_TYPE, string PD_BANKCD, string PD_BANKAC, string PD_MOBILENO, string PD_OPER, string PD_STATUS, string PD_STATUS_DESC,int PD_TOK_TYPE)
        {
            bool flag = false;
            string query = "INSERT INTO PRESSMUD_DTL (PD_SEASON,  PD_TOKEN,  PD_VILL,  PD_GROW,  PD_DELV_DT,  PD_BQ,  PD_PM_QTY,  PD_TOKEN_TYPE,  PD_BANKCD,  PD_BANKAC,  PD_MOBILENO,  PD_OPER,  PD_ENT_DT,  PD_ENT_DTTM,  PD_STATUS,  PD_STATUS_DESC,PD_TOK_TYPE ) values('" + PD_SEASON + "','" + PD_TOKEN + "', '" + PD_VILL + "', '" + PD_GROW + "', '" + PD_DELV_DT + "', '" + PD_BQ + "', '" + PD_PM_QTY + "', '" + PD_TOKEN_TYPE + "', '" + PD_BANKCD + "', '" + PD_BANKAC + "', '" + PD_MOBILENO + "', '" + PD_OPER + "', CAST(getdate() AS DATE), getdate(), '" + PD_STATUS + "', '" + PD_STATUS_DESC + "','"+ PD_TOK_TYPE+ "')";
            int count = Convert.ToInt32(oracle.OracleDb.ExecuteNonQuery(query, Constr.constr));
            query = "update season set pressmud_token=ISNULL((select max(PD_TOKEN) from PRESSMUD_DTL),0)";
            oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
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

        public bool CancelToken(string PD_SEASON, string PD_TOKEN,string Oper)
        {
            bool flag = false;
            string query = "update PRESSMUD_DTL set pd_status=6,pd_mod_oper='"+ Oper + "',md_mod_dttm=getdate(),PD_STATUS_DESC='CANCELED' where pd_season='" + PD_SEASON+ "' and  pd_token="+ PD_TOKEN;
            int count = oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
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
    }

}
