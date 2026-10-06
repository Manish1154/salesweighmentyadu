using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using VibrantLib.Model;

namespace VibrantLib.Classes.Enquiry
{
    public class GrowerEnquiry : comman.Comman
    {

        public string getVillName(string vill)
        {
            return get_text_data("select v_name from village where v_code=@vill", Parameter("@vill", vill));
        }

        public DataRow getGroName(string vill="", string code="")
        {
            string query = "select g_name,g_father,g_hname,g_vill from grower where ";
            if(vill.Trim().Length>0)
            {
                query += " g_vill=@vill and ";
            }
            if(code.Trim().Length>0)
            {
                query += " g_code=@code ";
                DataSet ds= get_data_set(query, Parameter("@vill", vill), Parameter("@code", code));
                if(ds!=null && ds.Tables.Count>0)
                {
                    if(ds.Tables[0].Rows.Count>1)
                    {
                        utility.utility.LibraryErrorMsg = "This Grower Code exist in multipul Villages";
                        return null;
                    }
                    else
                    {
                        return ds.Tables[0].Rows[0];
                    }
                }
                else
                {
                    utility.utility.LibraryErrorMsg = "This Grower does not exist";
                    return null;
                }
            }
            else
            {
                utility.utility.LibraryErrorMsg = "At Least Grower Code Should be Pass";
                return null;
            }
            
        }

        public DataRow getGeneralData(string vill, string code)
        {
            string query = "select SO_NAME,c_name,md_name,g_father,g_hfathr,g_soc_cd,g_alt_cn, (select c_name from Centre where c_code=g_alt_cn)altname,G_MEMBER, g_cnt_cd,g_joint,g_mode,g_p_vill,v_name pvill,g_p_grow, (select g_name from Grower g1 where g1.g_vill=g2.g_p_vill and g1.g_code=g2.g_p_grow)pgName, g_MemberShipYr,g_ExService,g_sc_st,G_MEMBER,g_AreaFlag,g_phone, g_phone1,g_ProdRatFlag,g_ProdpltFlag,g_Uni_Code,g_freedm_ftr from Grower g2 left outer join Society on g_soc_cd=SO_CODE left outer join Centre on g_cnt_cd=c_code left outer join Mode on g_mode=md_code left outer join Village on g_p_vill=v_code where g_vill=@vill and g_code=@code";
            return get_data_row(query, Parameter("@vill", vill), Parameter("@code", code));
        }


        public string getSaiVill(string g_vill)
        {
            return get_text_data("Select v_sai_vill from Village where v_code=" + g_vill + "");
        }

        public DataRow getCalendarData(string vill, string code)
        {
            string query = "select g_bquota,g_yield,g_ab_sec,g_ab_loa,g_ab_coj,g_cul_area,g_ManalCultivableArea,g_cur_sd,G_ER,G_EA,G_EP,G_GR,G_GA,G_GP,G_RR,G_RA,G_RP,G_TT,g_er_fz,g_ea_fz,g_ep_fz,g_gr_fz,g_ga_fz,g_gp_fz,g_rr_fz,g_ra_fz,g_rp_fz,g_t_bond,g_caldt,g_FinalArea,isnull((select md_qty from mode where md_code=Grower.g_mode), 1)  md_qty from Grower where g_vill=@vill and g_code=@code";
            return get_data_row(query, Parameter("@vill", vill), Parameter("@code", code));
        }

        //public DataTable get_Yield(string g_vill, string g_code)
        //{

        //    DataTable dt = null;
        //    try
        //    {
        //        string query = "Select gb_Bond_er,gb_Bond_ea,gb_Bond_ep,gb_Bond_gr,gb_Bond_ga,gb_Bond_gp,gb_Bond_rr,gb_Bond_ra,gb_Bond_rp from GrowerBond where gb_VillCode=@g_vill and gb_GroCode=@g_code";
        //        dt = get_data_set(
        //            query,
        //           new SqlParameter("g_vill", g_vill),
        //           new SqlParameter("g_code", g_code)
        //           ).Tables[0];
        //        return dt;
        //    }
        //    catch (Exception ex) { }
        //    return dt;

        //}
        public DataTable GetBonds(string vill,string grow)
        {
            string query = @"
select (select top 1 [name] from cane_type where code=g.canetype) 'Cane Type',(select top 1 at_categoryname from activity_type where At_category=Category) Category,FinalArea,CutArea,Production,Bond85,Bond from growerbond g where vill=@vill and grow=@grow";

            return get_data_table(query, Parameter("vill", vill), Parameter("grow", grow));
        }

        public DataTable GetBondings(string vill, string grow)
        {
            string query = @"
select (select  name from Cane_type where code=CaneType) 'Cane Type',(select top 1 at_categoryname from activity_type where At_category=Category) Category,(select name from Cane_type where code=TCaneType) 'Transfer Canetype',(select  top 1  at_categoryname from activity_type where at_category=TCategory) 'Transfer Category',bond,comefrom FROM GrowerBonding where vill=@vill and grow=@grow";

            return get_data_table(query, Parameter("vill", vill), Parameter("grow", grow));
        }

        public DataRow getBankPaymentData(string vill, string code)
        {
            string q = "Select g_bankcd,b_name,g_accnum,MB_Code,MB_Name,b_own_IFSC_Code,b_address,MB_Description from Grower left outer join Bank on g_bankcd=b_code left outer join Main_Bank on b_maincd=mb_code  where g_Vill=@vill and g_Code=@code";
            return get_data_row(q, Parameter("@vill", vill), Parameter("@code", code));
        }

        public DataRow getSystemData(string vill, string code)
        {
            string q = "Select g_t_bond,convert(varchar,g_caldt,103)date,g_FinalArea,g_bad,g_excess,g_short,g_lock,g_lockdt,G_MEMBER  from Grower left outer join Bank on g_bankcd=b_code left outer join Main_Bank on b_maincd=mb_code  where g_Vill=@vill and g_Code=@code";
            return get_data_row(q, Parameter("@vill", vill), Parameter("@code", code));
        }

        public DataSet getHistory(string vill, string code)
        {
            string q = "Select H_Year,H_EarlySup,H_GenralSup,H_RejectSup,H_Oth_Sup,H_Seed,(H_EarlySup+H_GenralSup+H_RejectSup+H_Oth_Sup+H_Seed)'Total Supply',H_Early_Area,H_Genral_Area,H_Rejected_Area,(H_Early_Area+H_Genral_Area+H_Rejected_Area)'Total Area',H_Bonding_Area from HISTORY where H_Village=@vill and H_Grower=@code order by H_Year desc";
            return get_data_set(q, Parameter("@vill", vill), Parameter("@code", code));
        }

        public DataSet getIndents(string vill, string code)
        {
            string q = "Select case when I_CATEG in(11,12,13) then 'Early' when I_CATEG in(21,22,23) then 'General' when I_CATEG in(31,32,33) then 'Reject' else '' end Category ,convert(varchar,I_FTN)+'/'+convert(varchar,I_COL) 'Fort/Col',I_STATUS as 'Status',I_NUMBER 'Number',I_CAL_NO 'Cal No',I_ROWNo 'Row No' from Indents where I_vill=@vill and I_grow=@code order by I_STATUS";
            return get_data_set(q, Parameter("@vill", vill), Parameter("@code", code));
        }

        public DataSet getIssued(string vill, string code)
        {
            string q = "Select ROW_NUMBER() OVER(ORDER BY (SELECT 1))'Sr. NO',IS_NO Number,case when IS_CATEG in(11,12,13) then 'Early' when IS_CATEG in(21,22,23) then 'General' when IS_CATEG in(31,32,33) then 'Reject' else '' end Category, convert(varchar,IS_FTN)+'/'+convert(varchar,IS_COL) 'Fort/Col',c_name Centre,md_name Mode,case when IS_STATUS=0 then 'UnWeighted'  else 'Weighted' end Status, (Select IS_TName from ISSUEDTYPE where IS_TCode=IS_TYPE)'Issue Type',CONVERT(varchar,IS_IS_DT,103)'Issue Date',CONVERT(varchar,IS_DS_DT,103)'Supply Date',IS_SRNO 'Sr No',IS_CAL_NO 'Cal No',IS_LFLAG 'Loan Flag',IS_TAG as TAG,CONVERT(varchar,IS_TAG_DATE,103)'TAG Date'  from Issued left outer JOIN Centre ON IS_CENTRE=c_code left outer JOIN Mode ON IS_MODE=md_code where Is_vill=@vill and Is_grow=@code ";
            return get_data_set(q, Parameter("@vill", vill), Parameter("@code", code));
        }

        public DataSet getPlots(string vill, string code)
        {
            string q = "select ROW_NUMBER() OVER(ORDER BY (SELECT 1))'Sr. NO',gh_plvill 'Plot Vill',v_name Name,gh_area Area,vr_name Variety,c.name+' '+AT_categoryName 'Cane Type',gh_PERCENT 'Percent' from Gashti join Village on gh_plvill=v_code join variety on gh_vrcd=vr_code join activity_type on gh_pl_rt=at_code join cane_type c on vr_cane_type=c.code where gh_vill=@vill and gh_grow=@code";
            return get_data_set(q, Parameter("@vill", vill), Parameter("@code", code));
        }

        public DataSet getLoan(string vill, string code)
        {
            string q = "Select lt1.LT_LoanTCode 'Loan Type',lt1.LT_LoanTName 'Loan Des',Lo_Amount 'Loan Amount',Lo_RecAmount 'Rec Amount',CONVERT(varchar,Lo_LoanDate,103) 'Loan Date',Lo_Document 'Document',u_name 'Approved by',Lo_OldVill 'Old Vill',Lo_OldGrower 'Old Grow',Lo_OldSeason 'Old Season',lt2.LT_LoanTName 'Old Loan Des',CONVERT(varchar,Lo_OldLoanDate,103) 'Loan Date',Lo_OldBal 'Old Loan Amount'  from Loan join LoanType lt1 on Lo_Type=lt1.LT_LoanTCode join LoanType lt2 on Lo_Type=lt2.LT_LoanTCode join Users on u_code=Lo_Appby  where Lo_VillCode=@vill and Lo_GrowerCode=@code";
            return get_data_set(q, Parameter("@vill", vill), Parameter("@code", code));
        }

        public DataRow getGrowerByUnicode(string uni)
        {
            return get_data_row("Select g_vill,g_code from GROWER where g_Uni_Code=@uni", Parameter("@uni", uni));
        }

        public DataSet getMillPur(string vill, string code)
        {
            string q = "Select ROW_NUMBER() over(order by M_date)'Sr.No', M_NUMBER 'Mill Purchy No',c1.c_name 'Purchase Centre',CONVERT(varchar,M_date,103)'Date',(M_GROSS-M_TARE-M_JOONA)'Final Weight',M_IND_NO 'Society Purchy No',Name 'Category',vr_name 'Variety',M_AMOUNT 'Amount',md_name 'Mode',c2.c_name 'Grower Centre',M_PAYABLE PAYABLE,M_ADV_AMT PAYPAY from MILL_PUR join Cane_type on Code=M_CATEG left outer join Mode on md_code=M_MODE join Centre c1 on c1.c_code=M_CENTRE left outer join Grower on g_code=M_GROW and g_vill=M_VILL left outer join Centre c2 on c2.c_code=g_cnt_cd  left outer join variety on vr_code=M_VAR where M_VILL=@vill and M_GROW=@code order by M_date";
            return get_data_set(q, Parameter("@vill", vill), Parameter("@code", code));
        }

        public DataSet getPayment(string vill, string code)
        {
            string q = "Select ROW_NUMBER() over(order by P_pay_date)'Sr.No',P_MPUR_NO 'Mill Purchy No.',convert(varchar,P_DATE_FR,103) 'Advice Form',convert(varchar,P_DATE_TO,103) 'Advice To',P_SHEET 'Pay Sheet',P_PrPurPAYAMT 'Pay Amount',P_DED_AMT 'Loan Amount',P_ROAD_FUND 'Road Fund',P_BANK_CD 'Bank Code',b_name 'Bank Name',P_BANK_ACC 'Acc No.' from Payment left outer join  Bank on b_code=P_BANK_CD where P_VILL_CD=@vill and P_GRO_CD=@code";
            return get_data_set(q, Parameter("@vill", vill), Parameter("@code", code));
        }


        public List<Model.Indent> GetAllIndents(int Growerfrom = 0,  int villfrom = 0)
        {
            try
            {

                DataSet indentstable = get_data_set(@"select * from indents  where I_VILL=@vill and I_GROW=@grow ",
                                                    Parameter("@vill", villfrom.ToString()),
                                                    Parameter("@grow", Growerfrom.ToString()));

                if (indentstable != null && indentstable.Tables.Count > 0)
                {
                    return indentstable.Tables[0].AsEnumerable().Select(s => new Model.Indent
                    {
                        I_VILL = (int)s["i_vill"],
                        I_GROW = (int)s["I_GROW"],
                        I_CATEG = (byte)s["I_CATEG"],
                        I_FTN = (byte)s["I_FTN"],
                        I_COL = (byte)s["I_COL"],
                        I_STATUS = (byte)s["I_STATUS"],
                        I_TCaneType = (byte)s["I_TCaneType"],
                        I_TCategory = (byte)s["I_TCategory"]

                    }).ToList();
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }


        }

    }
}
