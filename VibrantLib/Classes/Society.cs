using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using VibrantLib.Model;

namespace VibrantLib.Classes
{
    public class Society : comman.Comman
    {
        public Society()
        {
        }

        public DataRow selectSocietyById(string SoCode)
        {
            string sql = "Select SO_CODE,SO_NAME,SO_LOCN,SO_HLOCN,SO_PAY_MD,cast(SO_YIELD as decimal(10,2))SO_YIELD,cast(SO_PAY_XT as decimal(10,2))SO_PAY_XT,SO_TRUNCATE,SO_GEN_IN,SO_GEN_SC,SO_GUP_IN,SO_GUP_SC,cast(SO_G_DED as decimal(10,2))SO_G_DED,CAST(SO_P1_DED as decimal(10,2))SO_P1_DED,cast(SO_P2_DED as decimal(10,2))SO_P2_DED,cast(SO_P3_DED as decimal(10,2))SO_P3_DED,cast(SO_P4_DED as decimal(10,2))SO_P4_DED,cast(SO_WT_DED as decimal(10,2))SO_WT_DED,cast(SO_RBOND as decimal(10,2))SO_RBOND,cast(SO_RADD as decimal(10,2))SO_RADD,cast(SO_RBASIC as decimal(10,2))SO_RBASIC,cast(SO_MIN_PER as decimal(10,2))SO_MIN_PER,SO_P_OPDT,so_borderapp_flg,SO_Description,SO_PASS from Society where so_code='" + SoCode.Trim() + "'";
            return get_data_row(sql);
        }
        public DataSet selectSocietyAll(string SoCode, string SoName, string SoDescri)
        {
            string query = "Select so_code,so_name,so_locn,SO_Description,so_hlocn from Society where isnull(so_code,'') like @SoCode and isnull(so_name,'') like @SoName and isnull(so_locn,'') like @SoDescri";
            return get_data_set(query, Parameter("@SoCode", "%" + SoCode.Trim() + "%"), Parameter("@SoName", "%" + SoName.Trim() + "%"), Parameter("@SoDescri", "%" + SoDescri.Trim() + "%"));
        }
        public void Start(string Code, string Name, string Location, string HLocationName, string PaymentMode, string Yield, string AnsnlCaneRate, string TransactionLog, string GenIncrease, string StscIncrease, string GenQuotaIncrease, string StscQuotaIncrease, string DAmountPerGrow, string DAmountPerCartpurchy, string DAmountTrollyPurchy, string DAmountTruckPurchey, string DAmountOtherPurchy, string DAmountPerQuintal, string DAmountTotBon, string DAmountAdnlBondig, string DAmountQBasic, string AssuredPay, DateTime PayOpenDt, string Border, string Description, string PassBook)
        {
            data.Clear();
            data.Add("SO_CODE", Code, true);
            data.Add("SO_NAME", Name);
            data.Add("SO_LOCN", Location);
            data.Add("SO_HLOCN", HLocationName);
            data.Add("SO_PAY_MD", PaymentMode);
            data.Add("SO_YIELD", Yield);
            data.Add("SO_PAY_XT", AnsnlCaneRate);
            data.Add("SO_TRUNCATE", TransactionLog);
            data.Add("SO_GEN_IN", GenIncrease);
            data.Add("SO_GEN_SC", StscIncrease);
            data.Add("SO_GUP_IN", GenQuotaIncrease);
            data.Add("SO_GUP_SC", StscQuotaIncrease);
            data.Add("SO_G_DED", DAmountPerGrow);
            data.Add("SO_P1_DED", DAmountPerCartpurchy);
            data.Add("SO_P2_DED", DAmountTrollyPurchy);
            data.Add("SO_P3_DED", DAmountTruckPurchey);
            data.Add("SO_P4_DED", DAmountOtherPurchy);
            data.Add("SO_WT_DED", DAmountPerQuintal);
            data.Add("SO_RBOND", DAmountTotBon);
            data.Add("SO_RADD", DAmountAdnlBondig);
            data.Add("SO_RBASIC", DAmountQBasic);
            data.Add("SO_MIN_PER", AssuredPay);
            data.Add("SO_PASS", PassBook);
            if (PayOpenDt != new DateTime())
                data.Add("SO_P_OPDT", PayOpenDt.ToString("MM/dd/yyyy"));
            data.Add("so_borderapp_flg", Border);
            data.Add("SO_Description", Description);
            data.Add("Cr_by", Constr.currentuser);
            data.Add("Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }
        public void Start(string Code, string Name, string Location, string HLocationName, string PaymentMode, string Yield, string AnsnlCaneRate, string TransactionLog, string GenIncrease, string StscIncrease, string GenQuotaIncrease, string StscQuotaIncrease, string DAmountPerGrow, string DAmountPerCartpurchy, string DAmountTrollyPurchy, string DAmountTruckPurchey, string DAmountOtherPurchy, string DAmountPerQuintal, string DAmountTotBon, string DAmountAdnlBondig, string DAmountQBasic, string AssuredPay, DateTime PayOpenDt, string Border, string Description, bool IsUpdate, string PassBook)
        {
            data.Clear();
            data.Add("SO_CODE", Code, true);
            data.Add("SO_NAME", Name);
            data.Add("SO_LOCN", Location);
            data.Add("SO_HLOCN", HLocationName);
            data.Add("SO_PAY_MD", PaymentMode);
            data.Add("SO_YIELD", Yield);
            data.Add("SO_PAY_XT", AnsnlCaneRate);
            data.Add("SO_TRUNCATE", TransactionLog);
            if (GenIncrease.Trim() == "")
                GenIncrease = "0";
            data.Add("SO_GEN_IN", GenIncrease);
            if (StscIncrease.Trim() == "")
                StscIncrease = "0";
            data.Add("SO_GEN_SC", StscIncrease);
            if (GenQuotaIncrease.Trim() == "")
                GenQuotaIncrease = "0";
            data.Add("SO_GUP_IN", GenQuotaIncrease);
            if (StscQuotaIncrease.Trim() == "")
                StscQuotaIncrease = "0";
            data.Add("SO_GUP_SC", StscQuotaIncrease);
            data.Add("SO_G_DED", DAmountPerGrow);
            data.Add("SO_P1_DED", DAmountPerCartpurchy);
            data.Add("SO_P2_DED", DAmountTrollyPurchy);
            data.Add("SO_P3_DED", DAmountTruckPurchey);
            data.Add("SO_P4_DED", DAmountOtherPurchy);
            data.Add("SO_WT_DED", DAmountPerQuintal);
            data.Add("SO_RBOND", DAmountTotBon);
            data.Add("SO_RADD", DAmountAdnlBondig);
            data.Add("SO_RBASIC", DAmountQBasic);
            data.Add("SO_MIN_PER", AssuredPay);
            data.Add("SO_PASS", PassBook);
            if (PayOpenDt != new DateTime())
                data.Add("SO_P_OPDT", PayOpenDt.ToString("MM/dd/yyyy"));
            data.Add("so_borderapp_flg", Border);
            data.Add("SO_Description", Description);
            data.Add("UP_by", Constr.currentuser);
            data.Add("UP_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }

        public void deleteby(string SoCode)
        {
            data.Clear();
            data.Add("so_code", SoCode, true);
        }
        public DataSet GetSingleRecord(string Id)
        {
            string sql = "";
            if (Id != "")
            {
                sql = "Select so_code, so_name, so_locn,SO_Description,so_hlocn from Society where so_code='" + Id + "'";
            }
            else
            {
                sql = "Select so_code, so_name, so_locn,SO_Description,so_hlocn from Society";
            }
            return get_data_set(sql);


        }
        //public DataSet SearchRecord(string code, string name, string Description)
        //{
        //    string sql = "";
        //    sql = "Select so_code, so_name, so_locn,SO_Description,so_hlocn from Society where isnull(so_code,'') like'" + code.Trim() + "%' and is(so_name,'') like'" + name.Trim() + "%' and isnull(SO_Description,'') like'" + Description.Trim() + "%' ";             
        //    return get_data_set( sql);  
        //}
        //public void InserData(string Code, string Name, string so_locn, string SO_Description, string so_hlocn)
        //{
        //    string sql = "";
        //    sql = "Insert into Society(so_code, so_name, so_locn,SO_Description,so_hlocn)values('" + Code + "','" + Name + "','" + so_locn + "','" + SO_Description + "','"+so_hlocn+"')";  
        //   execute_non_query( sql);  

        //}
        //public void UpdateData(string Code, string Name, string so_locn, string SO_Description, string so_hlocn)
        //{

        //    string sql = "";
        //    sql = "update Society set so_name='" + Name + "',so_locn='" + so_locn + "',so_hlocn='" + so_hlocn + "',SO_Description='" + SO_Description + "' where so_code='" + Code + "'";  
        //   execute_non_query( sql);  
        //}
        //public void Deletedata(string Code)
        //{
        //    string sql = "";  
        //    sql = "Delete from Society where so_code='" + Code + "'";  
        //   execute_non_query( sql);  
        //}

        public string getSociety(string Code)
        {
            return get_text_data("Select so_name from Society where so_code='" + Code + "'");
        }

        public DataSet getGrower(string SocietyCode)
        {
            string Query = "Select g_vill,g_code,g_FinalArea,g_bquota,g_MemberShipYr,g_t_bond,g_ab_coj,g_ab_loa,g_ab_sec from Grower join Village on g_vill=v_code where g_lock=0 and g_FinalArea>0 and g_MemberShipYr>1900 and g_bquota>0 and g_t_bond>0 and v_soc_cd=" + SocietyCode + "";
            return get_data_set(Query);
        }

        public DataTable GetSocietyDetails(string SocietyCode)
        {
            return get_data_set("Select SO_G_DED,SO_P1_DED,SO_P2_DED,SO_P3_DED,SO_P4_DED,SO_WT_DED,SO_PASS from Society where SO_CODE='" + SocietyCode + "'").Tables[0];
        }

        public string GetSocietyName(string SocietyCode)
        {
            try
            {
                return get_text_data("select SO_NAME from Society where SO_CODE=@code", Parameter("code", SocietyCode));
            }
            catch (Exception ex)
            {
                return "";
            }
        }
        public List<SocietyYield> GetAllSocietyYield()
        {
            try
            {
                string query = "select so_code,so_name,so_yield,so_gen_in,so_gen_sc,so_gup_in,so_gup_sc from society where so_yield>0";
                DataTable dt = get_data_table(query);
                if (dt != null)
                {
                   return dt.AsEnumerable().Select(row => new SocietyYield
                    {
                        Code=Convert.ToInt32(row["so_code"]),
                        Name=row["so_name"].ToString(),
                        Yield=Convert.ToInt32( row["so_yield"]),
                        gen_in=Convert.ToInt32(row["so_gen_in"]),
                        gen_sc=Convert.ToInt32(row["so_gen_sc"]),
                        gup_in=Convert.ToInt32(row["so_gup_in"]),
                        gup_sc=Convert.ToInt32(row["so_gup_sc"])
                    }).ToList();
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                
                return null;
            }
        }
    }
}
