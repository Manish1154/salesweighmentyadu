using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
   public class PaymentCheckList:comman.Comman
    {
//        internal DataSet getReport(string CentreFrom,string CentreTo ,DateTime dtFrom ,DateTime dtTo)
//        {         
//            string sql = "";
//           sql = @"Select MPR_NO,SPR_NO, 'THE KISAN SAHKARI CHINI MILLS LTD' as Header , m.DEL_CNT_CD 'Centre Code',
//                    (Select top 1 Center_Name from Center where Center_Code=DEL_CNT_CD)'Centre Name',
//                    m.VLG_CD,
//                    (Select top 1 Village_Name from Village  where village_code=m.VLG_CD)'Village Name',
//                    m.GRW_CD,
//                    (Select top 1 g_name from grower where g_vill=m.VLG_CD and g_code=M.GRW_CD and g_unique_cd=m.GRW_UNIQUECD)'Grower Name',
//                    (Select top 1 g_father from grower where g_vill=m.VLG_CD and g_code=M.GRW_CD and g_unique_cd=m.GRW_UNIQUECD)'Grower Father',
//                    convert(nvarchar,m.MPR_DT,103) MPR_DT,
//                    (Select top 1 Description from CaneType where CaneType=m.CAN_TYPE)'Cane Type',
//                    m.GROSS_WT,m.TARE_WT,cast(((m.GROSS_WT-m.TARE_WT)*.01) as numeric(10,2)) as Joona,m.NET_WT,m.TOT_AMT from MillPurchi m 
//                    where CONVERT(date,m.MPR_DT) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' and ((Select top 1 g_name from grower where g_vill=m.VLG_CD and g_code=M.GRW_CD and g_unique_cd=m.GRW_UNIQUECD) is not null and (Select top 1 Village_Name from Village where VLG_CD=m.VLG_CD) is not null ) and (Select top 1 Description from CaneType where CaneType=m.CAN_TYPE) is not null  and DEL_CNT_CD between " + CentreFrom + " and " + CentreTo + "  order by DEL_CNT_CD,m.MPR_DT";
//            //string Update_Query = "update MillPurchi  set is_checklist=ISNULL(is_checklist,0)+1 where CONVERT(date,MPR_DT) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' and ((Select top 1 g_name from grower where g_vill=VLG_CD and g_code=GRW_CD and g_unique_cd=GRW_UNIQUECD) is not null and (Select top 1 Village_Name from Village where VLG_CD=VLG_CD) is not null ) and (Select top 1 Description from CaneType where CaneType=CAN_TYPE) is not null   and DEL_CNT_CD between " + CentreFrom + " and " + CentreTo + "  and isnull(is_checklist,0)<1";
//            //UpdateCheckList(Update_Query);
//            return SqlHelper.ExecuteDataset(CMS.ConnectionString.cnString1, CommandType.Text, sql);
        

//        }
        //bool UpdateCheckList(string Query)
        //{
        //    int a = SqlHelper.ExecuteNonQuery(ConnectionString.cnString1, CommandType.Text, Query);
        //    if (a > 0)
        //        return true;
        //    return false;
        //}

       public DataSet getBankSummaryReport(DateTime d)
       {
           string Query = "select 'THE KISAN SAHKARI SAHKARI CHINI MILLS LTD SATHIOAN AZAMGARH 2019-2020' as Header,   b.b_name bank ,b.b_own_IFSC_Code ifsccode, sum(floor(p.P_PrPurPAYAMT)) AS Amount    from Payment p Join Bank b on b.b_code=p.P_BANK_CD  where  Cast(P_PAY_DATE as date) ='" + d.ToString("MM/dd/yyyy") + "' Group By b.b_name, b.b_own_IFSC_Code    order by ifsccode ";
           return get_data_set(Query);
        
       }

        //internal DataSet getGrowerSummaryReport(string p)
        //{
        //    DataSet ds = new DataSet();
        //    SqlConnection con = new SqlConnection();
        //    con.ConnectionString = ConnectionString.cnString1;
        //    con.Open();
        //    SqlCommand com = new SqlCommand();
        //    com.Connection = con;
        //    com.Parameters.Add(new SqlParameter("@pc_no", p));
        //    com.CommandType = CommandType.StoredProcedure;
        //    com.CommandText = "grower_pay_list";
        //    SqlDataAdapter da = new SqlDataAdapter(com);
        //    da.Fill(ds);
        //    return ds;
        //}
       public DataSet getGrowerSummaryReportOnlyUBI(DateTime d)
       {
           string Query = "Select 'THE KISAN SAHKARI CHINI MILLS LTD SATHIOAN AZAMGARH 2019-2020' as Header,g_vill,g_code,g_name,b_name bank,P_BANK_ACC g_acno,b_own_IFSC_Code ifsccode,sum(floor(P_PrPurPAYAMT))Amount  from Payment p join Grower g on P_VILL_CD=g_vill and P_GRO_CD=g_code join Bank b on b.b_code=P.P_BANK_CD where Cast(P_PAY_DATE as date) ='" + d.ToString("MM/dd/yyyy") + "' and len(b_own_IFSC_Code)=11 and b_own_IFSC_Code like '____0%' and len(P_BANK_ACC)>=10 and b_own_IFSC_Code  like 'UBIN0%' and b_own_IFSC_Code not like 'UBIN0RR%' group by g_vill,g_code,g_name,b_name ,P_BANK_ACC,b_own_IFSC_Code order by  b_own_IFSC_Code";
           return get_data_set(Query);
       }
       public DataSet getGrowerSummaryReportWUBI(DateTime d)
       {
           string Query = "Select 'THE KISAN SAHKARI CHINI MILLS LTD SATHIOAN AZAMGARH 2019-2020' as Header,g_vill,g_code,g_name,b_name bank,P_BANK_ACC g_acno,b_own_IFSC_Code ifsccode,sum(floor(P_PrPurPAYAMT))Amount  from Payment p join Grower g on P_VILL_CD=g_vill and P_GRO_CD=g_code join Bank b on b.b_code=P.P_BANK_CD where Cast(P_PAY_DATE as date) ='" + d.ToString("MM/dd/yyyy") + "' and len(b_own_IFSC_Code)=11 and b_own_IFSC_Code like '____0%' and len(P_BANK_ACC)>=10 and (b_own_IFSC_Code not like 'UBIN0%' or b_own_IFSC_Code like '%RRBKGS') group by g_vill,g_code,g_name,b_name ,P_BANK_ACC,b_own_IFSC_Code order by  b_own_IFSC_Code";
           return get_data_set(Query);          
       }

       public DataSet getGrowerSummaryReport(DateTime d)
       {
           string Query = "Select 'THE KISAN SAHKARI CHINI MILLS LTD SATHIOAN AZAMGARH 2019-2020' as Header,g_vill,g_code,g_name,b_name bank,P_BANK_ACC g_acno,b_own_IFSC_Code ifsccode,sum(floor(P_PrPurPAYAMT))Amount  from Payment p join Grower g on P_VILL_CD=g_vill and P_GRO_CD=g_code join Bank b on b.b_code=P.P_BANK_CD where P_PrPurPAYAMT>0 and Cast(P_PAY_DATE as date) ='" + d.ToString("MM/dd/yyyy") + "' and len(b_own_IFSC_Code)=11 and b_own_IFSC_Code not like 'icic%' and len(P_BANK_ACC)>=10   group by g_vill,g_code,g_name,b_name ,P_BANK_ACC,b_own_IFSC_Code order by  b_own_IFSC_Code";
           //and b_maincd!=12 
           return get_data_set(Query);
       }

       public DataSet getBankAdviceReport(DateTime d)
       {
           string Query = "Select 'THE KISAN SAHKARI CHINI MILLS LTD SATHIOAN AZAMGARH 2019-2020' as Header, g_vill,g_code,g_name,b_name bank,P_BANK_ACC g_acno,b_own_IFSC_Code ifsccode, sum(floor(P_PrPurPAYAMT))Amount  from Payment p join Grower g on P_VILL_CD=g_vill and P_GRO_CD=g_code join Bank b on b.b_code=P.P_BANK_CD where P_PrPurPAYAMT>0 and Cast(P_PAY_DATE as date) ='" + d.ToString("MM/dd/yyyy") + "' and len(b_own_IFSC_Code)=11 and b_own_IFSC_Code  like 'icic%' and len(P_BANK_ACC)>=10  group by g_vill,g_code,g_name,b_name ,P_BANK_ACC,b_own_IFSC_Code order by  b_own_IFSC_Code";
           return get_data_set(Query);
       }

        //internal DataSet getPrint()
        //{
        //    DataSet ds = new DataSet();
        //    SqlConnection con = new SqlConnection();
        //    con.ConnectionString = ConnectionString.cnString1;
        //    con.Open();
        //    SqlCommand com = new SqlCommand();
        //    com.Connection = con;            
        //    com.CommandType = CommandType.StoredProcedure;
        //    com.CommandText = "Proc_PrintData";
        //    SqlDataAdapter da = new SqlDataAdapter(com);
        //    da.Fill(ds);
        //    return ds;
        //}

        //internal DataSet getCenterWiseVillageWisePayList(string PcNoFrom, string PcNoTo, string SocFrom, string SocTo, string CentreFrom, string CentreTo, string VillFrom, string VillTo)
        //{
        //    DataSet ds = new DataSet();
        //    SqlConnection con = new SqlConnection();
        //    con.ConnectionString = ConnectionString.cnString1;
        //    con.Open();
        //    SqlCommand com = new SqlCommand();
        //    com.Connection = con;
        //    com.CommandType = CommandType.StoredProcedure;
        //    com.CommandText = "Proc_CenterVillPayList";
        //    //@socfrom int,@socto int,@pcno_from int  ,@pcno_to int,@CCodeFrom int ,@CCodeTO int,@VillFrom int ,@Villto int
        //    com.Parameters.Add(new SqlParameter("@socfrom", SocFrom));
        //    com.Parameters.Add(new SqlParameter("@socto", SocTo));
        //    com.Parameters.Add(new SqlParameter("@pcno_from", PcNoFrom));
        //    com.Parameters.Add(new SqlParameter("@pcno_to", PcNoTo));
        //    com.Parameters.Add(new SqlParameter("@CCodeFrom", CentreFrom));
        //    com.Parameters.Add(new SqlParameter("@CCodeTO", CentreTo));
        //    com.Parameters.Add(new SqlParameter("@VillFrom", VillFrom));
        //    com.Parameters.Add(new SqlParameter("@Villto", VillTo));
        //    com.Parameters.Add(new SqlParameter("@paystatus", 1));
        //    SqlDataAdapter da = new SqlDataAdapter(com);
        //    da.Fill(ds);
        //    return ds;
        //}

        //internal DataSet getCenterWiseVillageWiseUnPayList(string PcNoFrom, string PcNoTo, string SocFrom, string SocTo, string CentreFrom, string CentreTo, string VillFrom, string VillTo)
        //{
        //    DataSet ds = new DataSet();
        //    SqlConnection con = new SqlConnection();
        //    con.ConnectionString = ConnectionString.cnString1;
        //    con.Open();
        //    SqlCommand com = new SqlCommand();
        //    com.Connection = con;
        //    com.CommandType = CommandType.StoredProcedure;
        //    com.CommandText = "Proc_CenterVillPayList";
        //    //@socfrom int,@socto int,@pcno_from int  ,@pcno_to int,@CCodeFrom int ,@CCodeTO int,@VillFrom int ,@Villto int
        //    com.Parameters.Add(new SqlParameter("@socfrom", SocFrom));
        //    com.Parameters.Add(new SqlParameter("@socto", SocTo));
        //    com.Parameters.Add(new SqlParameter("@pcno_from", PcNoFrom));
        //    com.Parameters.Add(new SqlParameter("@pcno_to", PcNoTo));
        //    com.Parameters.Add(new SqlParameter("@CCodeFrom", CentreFrom));
        //    com.Parameters.Add(new SqlParameter("@CCodeTO", CentreTo));
        //    com.Parameters.Add(new SqlParameter("@VillFrom", VillFrom));
        //    com.Parameters.Add(new SqlParameter("@Villto", VillTo));
        //    com.Parameters.Add(new SqlParameter("@paystatus", '0'));
        //    SqlDataAdapter da = new SqlDataAdapter(com);
        //    da.Fill(ds);
        //    return ds;
        //}

        //txtSocietyFrom.Text.Trim(), txtSocietyTo.Text.Trim(), txtCentreFrom.Text.Trim(), txtCentreTo.Text.Trim(), txtVillageFrom.Text.Trim(), txtVillageTo.Text.Trim(), txtGrowerFrom.Text.Trim(), txtGrowerTo.Text.Trim(), dtpFrom.Value, dtpTo.Value
        //internal DataSet getGrowerLadger(string SocietyFrom, string SocietyTo, string CentreFrom, string CentreTo, string VillageFrom, string VillageTo, string GrowerFrom, string GrowerTo, DateTime dtfrom, DateTime dtTo,string pcnofrom ,string pcnoto )
        //{
        //    string pc = pcnofrom + " To " + pcnoto;
        //    string sql = "";
        //    sql = @"Select '" + pc + "' pc, MPR_NO,SPR_NO, 'THE KISAN SAHKARI CHINI MILLS LTD Season 2016-2017' as Header ,g.g_soc_cd 'Society Code',(Select top 1 Society_Name from Society where Society_Code=g.g_soc_cd)'Society Name', g.g_cnt_cd 'Centre Code',(Select top 1 Center_Name from Center where Center_Code=g.g_cnt_cd)'Centre Name',m.VLG_CD,(Select top 1 Village_Name from Village  where village_code=m.VLG_CD)'Village Name',m.GRW_CD,(Select top 1 g_name from grower where g_vill=m.VLG_CD and g_code=M.GRW_CD and g_unique_cd=m.GRW_UNIQUECD)'Grower Name',m.Rate,(Select top 1 g_father from grower where g_vill=m.VLG_CD and g_code=M.GRW_CD and g_unique_cd=m.GRW_UNIQUECD)'Grower Father',convert(nvarchar,m.MPR_DT,103) MPR_DT,(Select top 1 Description from CaneType where CaneType=m.CAN_TYPE)'Cane Type',m.GROSS_WT,m.TARE_WT,cast(((m.GROSS_WT-m.TARE_WT)*.01) as numeric(10,2)) as Joona,m.NET_WT,m.TOT_AMT,isnull(m.LON_DED,0)LON_DED,CAST(m.NET_AMT as numeric(18,0))NET_AMT,m.PC_NO,convert(varchar,m.tstamp,103)'Pay Date',pc_no,m.Bank,m.IFSCCode,m.AC_NO,'" + dtfrom.ToString("dd/MM/yyyy") + "' dtFrom,'" + dtTo.ToString("dd/MM/yyyy") + "' dtTo from MillPurchi m   left outer join grower g on m.GRW_UNIQUECD=g_unique_cd and m.VLG_CD=g.g_vill and m.GRW_CD=g.g_code left outer  join Center c on c.Center_Code=g.g_cnt_cd   where m.MPR_FLG=1 and CONVERT(date,m.MPR_DT) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'  and ((Select top 1 g_name from grower where g_vill=m.VLG_CD and g_code=M.GRW_CD and g_unique_cd=m.GRW_UNIQUECD) is not null and (Select top 1 Village_Name from Village where VLG_CD=m.VLG_CD) is not null ) and (Select top 1 Description from CaneType where CaneType=m.CAN_TYPE) is not null  and g.g_cnt_cd between " + CentreFrom + " and " + CentreTo + " and g.g_vill between " + VillageFrom + " and " + VillageTo + " and g.g_soc_cd  between " + SocietyFrom + " and " + SocietyTo + " and g.g_code between " + GrowerFrom + " and " + GrowerTo + " and m.pc_no between " + pcnofrom + " and " + pcnoto + " order by m.SCT_CD,m.DEL_CNT_CD,m.VLG_CD,m.GRW_CD,convert(date,m.MPR_DT)";           
        //    return SqlHelper.ExecuteDataset(CMS.ConnectionString.cnString1, CommandType.Text, sql);
        //}

        //internal DataSet getUnPaidLiast(string SocietyFrom, string SocietyTo, string CentreFrom, string CentreTo, string VillageFrom, string VillageTo,DateTime dtfrom, DateTime dtTo)
        //{
        //    string pc = dtfrom.ToString("dd/MM/yyyy") + " To " + dtTo.ToString("dd/MM/yyyy");
        //    string sql = "";
        //    sql = @"Select '" + pc + "' dtfromto,'THE KISAN SAHKARI CHINI MILLS LTD Season 2016-2017' as Header ,CAST(s.Society_Code as int) Society_Code,s.Society_Name,CAST(c.Center_Code as int) Center_Code,c.Center_Name,v.village_code,v.Village_Name,CAST(g.g_code as int) g_code,g.g_name,g.mob_no,g.g_father,g.g_acno,g.IFSCCode,g.BANK,(select re_name from reason where re_code=ISNULL(g.g_pay_lock,0)) 'Lock' from MillPurchi m join Grower g on g.g_vill=m.VLG_CD and g.g_code=m.grw_cd and g.g_unique_cd=m.GRW_UNIQUECD left join Village v on g.g_vill=v.village_code left join Center c on c.Center_Code=g.g_cnt_cd left join Society s on s.Society_Code=g.g_soc_cd  where  v.village_code between '" + VillageFrom + "' and '" + VillageTo + "'  and c.Center_Code between '" + CentreFrom + "' and '" + CentreTo + "'  and  g.g_soc_cd between '" + SocietyFrom + "' and '" + SocietyTo + "'  and convert(date,MPR_DT) between '" + dtfrom.ToString("MM/dd/yyyy") + "' and '" + dtTo.ToString("MM/dd/yyyy") + "' and (len(isnull(g.g_acno,'')) <=9 or len(isnull(g.ifsccode,''))!=11 or LEN(isnull(g.bank,'')) <=5  or  isnull(g.g_pay_lock,0)>0 or isnull(g.IFSCCode,'0')   like '____O%')  group by g.BANK, s.Society_Code,s.Society_Name,c.Center_Code,c.Center_Name,v.village_code,v.Village_Name,g.g_code,g.g_name,g.g_father,g.mob_no,g.g_acno,g.IFSCCode,g_pay_lock order by CAST(s.Society_Code as int) asc,CAST(c.Center_Code as int) asc,CAST(v.village_code as int) asc,CAST(g.g_code as int) asc";
        //    return SqlHelper.ExecuteDataset(CMS.ConnectionString.cnString1, CommandType.Text, sql);
        //}

        //internal DataSet getReturnBankSummaryReport(string p)
        //{
        //    DataSet ds = new DataSet();
        //    SqlConnection con = new SqlConnection();
        //    con.ConnectionString = ConnectionString.cnString1;
        //    con.Open();
        //    SqlCommand com = new SqlCommand();
        //    com.Connection = con;
        //    com.Parameters.Add(new SqlParameter("@pc_no", p));
        //    com.CommandType = CommandType.StoredProcedure;
        //    com.CommandText = "Returnbank_summary";
        //    SqlDataAdapter da = new SqlDataAdapter(com);
        //    da.Fill(ds);
        //    return ds;
        //}

        //internal DataSet getReturnGrowerSummaryReport(string p)
        //{
        //    DataSet ds = new DataSet();
        //    SqlConnection con = new SqlConnection();
        //    con.ConnectionString = ConnectionString.cnString1;
        //    con.Open();
        //    SqlCommand com = new SqlCommand();
        //    com.Connection = con;
        //    com.Parameters.Add(new SqlParameter("@pc_no", p));
        //    com.CommandType = CommandType.StoredProcedure;
        //    com.CommandText = "Returngrower_pay_list";
        //    SqlDataAdapter da = new SqlDataAdapter(com);
        //    da.Fill(ds);
        //    return ds;
        //}

        //internal DataSet getCenterDateWiseReport(string txtCenterFrom, string txtCenterto, DateTime dtfrom, DateTime dtTo)
        //{
        //    string pc = dtfrom.ToString("dd/MM/yyyy") + " To " + dtTo.ToString("dd/MM/yyyy");
        //    string sql = "";
        //    sql = @"Select '" + pc + "' dtfromto,'THE KISAN SAHKARI CHINI MILLS LTD Season 2016-2017' as Header , Center_Code,Center_Name,MPR_DT,SUM(NET_WT) wt from  MillPurchi m join center c  on m.DEL_CNT_CD=c.Center_Code  where DEL_CNT_CD not in(35,38) and DEL_CNT_CD between '" + txtCenterFrom + "' and '" + txtCenterto + "' and convert(date,MPR_DT) between '" + dtfrom.ToString("MM/dd/yyyy") + "' and '" + dtTo.ToString("MM/dd/yyyy") + "'   group by Center_Code,Center_Name,MPR_DT  order by MPR_DT ";
        //    return SqlHelper.ExecuteDataset(CMS.ConnectionString.cnString1, CommandType.Text, sql);
        //}

        //internal SqlDataReader getCheckPayment(DateTime dtfrom, DateTime dtTo)
        //{
        //    string sql = @"Select SUM(amt)amt from VW_CHECK_PAYMENT where CONVERT(date,MPR_DT) between '" + dtfrom.ToString("MM/dd/yyyy") + "' and '" + dtTo.ToString("MM/dd/yyyy") + "' ";
        //    return SqlHelper.ExecuteReader(CMS.ConnectionString.cnString1, CommandType.Text, sql);
        //}

       public SqlDataReader getCDDATA(DateTime d)
       {
           string sql = "";
           sql = @"Select 'N|'+P_BANK_ACC+'|'+g_name+	'|'+b_own_IFSC_Code+'|'+cast(sum(floor(P_PrPurPAYAMT)) as varchar) from Payment p join Grower g on P_VILL_CD=g_vill and P_GRO_CD=g_code join Bank b on b.b_code=P.P_BANK_CD where P_PrPurPAYAMT>0 and cast(P_PAY_DATE as date)='" + d.ToString("MM/dd/yyyy") + "' and b_own_IFSC_Code not like 'icic%'  group by g_vill,g_code,g_name,P_BANK_ACC,b_own_IFSC_Code order by b_own_IFSC_Code";
           return SqlHelper.ExecuteReader(Constr.constr, CommandType.Text, sql);
       }
        //internal SqlDataReader getCDDATAOnlyUBI(string PCNO)
        //{
        //    string sql = @" select 'N|'+ac_no+'|'+	(select g_name from grower where g_code=grw_cd and g_vill=vlg_cd and g_unique_cd=grw_uniquecd)+	'|'+ifsccode+'|'+cast(sum((cast(Net_AMT as numeric(18,0)))) as nvarchar(50)) from MillPurchi where MPR_FLG='1' and pc_no='" + PCNO + "' and NET_AMT>0  and (IFSCCode not like 'UBIN0%' or IFSCCode like '%RRBKGS')  group by ac_no, ifsccode, GRW_CD, VLG_CD, GRW_UNIQUECD   order by ifsccode";
        //    return SqlHelper.ExecuteReader(CMS.ConnectionString.cnString1, CommandType.Text, sql);
        //}
        //internal SqlDataReader getCDDATAWUBI(string PCNO)
        //{
        //    string sql = @" select 'N|'+ac_no+'|'+	(select g_name from grower where g_code=grw_cd and g_vill=vlg_cd and g_unique_cd=grw_uniquecd)+	'|'+ifsccode+'|'+cast(sum((cast(Net_AMT as numeric(18,0)))) as nvarchar(50)) from MillPurchi where MPR_FLG='1' and pc_no='" + PCNO + "' and NET_AMT>0  and NET_AMT>0  and IFSCCode  like 'UBIN0%' and  IFSCCode not like 'UBIN0RR%'  group by ac_no, ifsccode, GRW_CD, VLG_CD, GRW_UNIQUECD    order by ifsccode";
        //    return SqlHelper.ExecuteReader(CMS.ConnectionString.cnString1, CommandType.Text, sql);
        //}


        //internal SqlDataReader getReturnPayment()
        //{
        //    string sql = @"Select SUM(cast(R_amount as Numeric(18,0)))amt from checkReturn";
        //    return SqlHelper.ExecuteReader(CMS.ConnectionString.cnString1, CommandType.Text, sql);
        //}

        //internal SqlDataReader getTotRemain()
        //{
        //    string sql = @"Select SUM(cast(TOT_AMT as numeric(18,0))) amt from MillPurchi where isnull(MPR_FLG,0)=0";
        //    return SqlHelper.ExecuteReader(CMS.ConnectionString.cnString1, CommandType.Text, sql);
        //}

        //internal DataSet getReturnBankAdviceReport(string p)
        //{
        //    DataSet ds = new DataSet();
        //    SqlConnection con = new SqlConnection();
        //    con.ConnectionString = ConnectionString.cnString1;
        //    con.Open();
        //    SqlCommand com = new SqlCommand();
        //    com.Connection = con;
        //    com.Parameters.Add(new SqlParameter("@pc_no", p));
        //    com.CommandType = CommandType.StoredProcedure;
        //    com.CommandText = "Returngrower_pay_upcb_bankadvise";
        //    SqlDataAdapter da = new SqlDataAdapter(com);
        //    da.Fill(ds);
        //    return ds;
        //}

        //internal SqlDataReader getReturnCDDATA(string pcno)
        //{
        //    string sql = @"select 'N|'+R_RPC1ACNO+'|'+R_RPC1Grower+'|'+R_RPC1IFSC+'|'+cast(sum((cast(R_Amount as numeric(18,0)))) as nvarchar(50)) from Return_Payment r join MillPurchi m on r.R_MillPurchi=m.MPR_NO where   R_Amount>0 and R_Process=1 and R_RPCNO=" + pcno + " and len(R_RPC1ACNO)>9 and R_RPC1IFSC NOT  like 'icic%' group by R_RPC1ACNO, R_RPC1IFSC, R_RPC1Grower,m.VLG_CD,m.GRW_CD order by R_RPC1IFSC";
        //    return SqlHelper.ExecuteReader(CMS.ConnectionString.cnString1, CommandType.Text, sql); 
        //}

        //internal DataSet getSocietyPaidGrowerList(string pcno)
        //{            
        //    string sql = "";
        //    sql = @"Select 'THE KISAN SAHKARI CHINI MILLS LTD Season 2016-2017' as Header,CAST(s.Society_Code as int) Society_Code,s.Society_Name,CAST(c.Center_Code as int) Center_Code,c.Center_Name,v.village_code,v.Village_Name,CAST(g.g_code as int) g_code,g.g_name,g.mob_no,g.g_father,Sum(m.NET_AMT) g_acno  from MillPurchi m join Grower g on g.g_vill=m.VLG_CD and g.g_code=m.grw_cd and g.g_unique_cd=m.GRW_UNIQUECD left join Village v on g.g_vill=v.village_code left join Center c on c.Center_Code=g.g_cnt_cd left join Society s on s.Society_Code=g.g_soc_cd   where  m.PC_NO='"+pcno+"'  group by g.BANK, s.Society_Code,s.Society_Name,c.Center_Code,c.Center_Name,v.village_code,v.Village_Name,g.g_code,g.g_name,g.g_father,g.mob_no  order by CAST(s.Society_Code as int) asc,CAST(c.Center_Code as int) asc,CAST(v.village_code as int) asc,CAST(g.g_code as int) asc";
        //    return SqlHelper.ExecuteDataset(CMS.ConnectionString.cnString1, CommandType.Text, sql);
        //}

       //public DataSet getgetReturnGrowerSummaryReportUBI(string p)
       // {
       //     DataSet ds = new DataSet();
       //     //SqlConnection con = new SqlConnection();
       //     //con.ConnectionString = ConnectionString.cnString1;
       //     //con.Open();
       //     //SqlCommand com = new SqlCommand();
       //     //com.Connection = con;
       //     //com.Parameters.Add(new SqlParameter("@pc_no", p));
       //     //com.CommandType = CommandType.StoredProcedure;
       //     //com.CommandText = "Returngrower_pay_listUBI";
       //     //SqlDataAdapter da = new SqlDataAdapter(com);
       //     //da.Fill(ds);
       //     return ds;
       // }

        //public DataSet getReturnGrowerSummaryReportWUBI(string p)
        //{
        //    DataSet ds = new DataSet();
        //    //SqlConnection con = new SqlConnection();
        //    //con.ConnectionString = ConnectionString.cnString1;
        //    //con.Open();
        //    //SqlCommand com = new SqlCommand();
        //    //com.Connection = con;
        //    //com.Parameters.Add(new SqlParameter("@pc_no", p));
        //    //com.CommandType = CommandType.StoredProcedure;
        //    //com.CommandText = "Returngrower_pay_listWUBI";
        //    //SqlDataAdapter da = new SqlDataAdapter(com);
        //    //da.Fill(ds);
        //    return ds;
        //}

        //internal SqlDataReader getReturnCDDATAOnlyUBI(string p)
        //{
        //    string sql = @"select 'N|'+R_RPC1ACNO+'|'+R_RPC1Grower+'|'+R_RPC1IFSC+'|'+cast(sum((cast(R_Amount as numeric(18,0)))) as nvarchar(50)) from Return_Payment r join MillPurchi m on r.R_MillPurchi=m.MPR_NO where   R_Amount>0 and R_Process=1 and R_RPCNO=" + p + " and len(R_RPC1ACNO)>9  and (R_RPC1IFSC not like 'UBIN0%' or R_RPC1IFSC like '%RRBKGS') group by R_RPC1ACNO, R_RPC1IFSC, R_RPC1Grower,m.VLG_CD,m.GRW_CD order by R_RPC1IFSC";
        //    return SqlHelper.ExecuteReader(CMS.ConnectionString.cnString1, CommandType.Text, sql); 
        //}

        //internal SqlDataReader getReturnCDDATAWUBI(string p)
        //{
        //    string sql = @"select 'N|'+R_RPC1ACNO+'|'+R_RPC1Grower+'|'+R_RPC1IFSC+'|'+cast(sum((cast(R_Amount as numeric(18,0)))) as nvarchar(50)) from Return_Payment r join MillPurchi m on r.R_MillPurchi=m.MPR_NO where   R_Amount>0 and R_Process=1 and R_RPCNO=" + p + " and len(R_RPC1ACNO)>9  and R_RPC1IFSC  like 'UBIN0%' and  R_RPC1IFSC not like 'UBIN0RR%' group by R_RPC1ACNO, R_RPC1IFSC, R_RPC1Grower,m.VLG_CD,m.GRW_CD order by R_RPC1IFSC";
        //    return SqlHelper.ExecuteReader(CMS.ConnectionString.cnString1, CommandType.Text, sql); 
        //}


       public DataSet getReturnBankSummaryReport(DateTime d)
       {
           string Query = "select 'THE KISAN SAHKARI SAHKARI CHINI MILLS LTD SATHIOAN AZAMGARH 2019-2020' as Header,  b.b_name bank ,b.b_IFSC_Code ifsccode, sum(floor(p.Re_Amount)) AS Amount    from PaymentReturnEntry p Join Bank b on b.b_code=p.Re_RBankid  where  Cast(Re_RPayDate as date) ='" + d.ToString("MM/dd/yyyy") + "' Group By b.b_name, b.b_ifsc_code    order by ifsccode ";
           return get_data_set(Query);
       }

       public DataSet getReturnGrowerSummaryReport(DateTime d)
       {
           string Query = "Select 'THE KISAN SAHKARI CHINI MILLS LTD SATHIOAN AZAMGARH 2019-2020' as Header,g_vill,g_code,g_name,b_name bank,Re_RAccount g_acno,b_ifsc_code ifsccode,sum(floor(Re_Amount))Amount  from PaymentReturnEntry p join Grower g on Re_VillCode=g_vill and Re_GrowCode=g_code join Bank b on b.b_code=P.Re_RBankid where Re_Amount>0 and Cast(Re_RPayDate as date) ='" + d.ToString("MM/dd/yyyy") + "' and len(b_own_IFSC_Code)=11 and b_ifsc_code not like 'icic%' and len(Re_RAccount)>=10   group by g_vill,g_code,g_name,b_name ,Re_RAccount,b_ifsc_code order by  b_ifsc_code";           
           return get_data_set(Query);
       }
       public DataSet getReturnBankAdviceReport(DateTime d)
       {
           string Query = "Select 'THE KISAN SAHKARI CHINI MILLS LTD SATHIOAN AZAMGARH 2019-2020' as Header, g_vill,g_code,g_name,b_name bank,Re_RAccount g_acno,b_own_IFSC_Code ifsccode, sum(floor(Re_Amount))Amount  from PaymentReturnEntry p join Grower g on Re_VillCode=g_vill and Re_GrowCode=g_code join Bank b on b.b_code=P.Re_RBankid where Re_Amount>0 and Cast(Re_RPayDate as date) ='" + d.ToString("MM/dd/yyyy") + "' and len(b_own_IFSC_Code)=11 and b_own_IFSC_Code  like 'icic%' and len(Re_RAccount)>=10  group by g_vill,g_code,g_name,b_name ,Re_RAccount,b_own_IFSC_Code order by  b_own_IFSC_Code";
           return get_data_set(Query);
       }
       public SqlDataReader getReturnCDDATA(DateTime d)
       {
           string sql = "";
           sql = @"Select 'N|'+Re_RAccount+'|'+g_name+	'|'+b_ifsc_code+'|'+cast(sum(floor(Re_Amount)) as varchar) 
from PaymentReturnEntry p join Grower g on Re_VillCode=g_vill and Re_GrowCode=g_code join Bank b 
on b.b_code=P.Re_RBankid where Re_Amount>0 and cast(Re_RPayDate as date)='" + d.ToString("MM/dd/yyyy") + "' and b_ifsc_code not like 'icic%'  group by g_vill,g_code,g_name,Re_RAccount,b_ifsc_code order by b_ifsc_code";
           return SqlHelper.ExecuteReader(Constr.constr, CommandType.Text, sql);
       }
    }
}
