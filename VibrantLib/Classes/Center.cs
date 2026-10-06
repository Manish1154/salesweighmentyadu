using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes
{
    public class Center : Comman
    {
        public Center()
        {
            TableName = "Centre";
        }

        public System.Data.DataTable get_grid_data(string code, string name, string Description, string div_name, string HindiName)
        {
            string query = "Select c_code, c_name, c_hname,c_Description,div_Name from Centre left outer join Division on Centre.c_DivisionCode=Division.Div_Code where ISNULL(c_code,'') like @code  and ISNULL(c_name,'') like @name and ISNULL(c_Description,'') like @discription and ISNULL(div_Name,'') like @divname and ISNULL(c_hname,'') like @hnmae";
            return get_data_set(query, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@name", "%" + name.Trim() + "%"), Parameter("@discription", "%" + Description.Trim() + "%"), Parameter("@divname", "%" + div_name.Trim() + "%"), Parameter("@hnmae", "%" + HindiName.Trim() + "%")).Tables[0];
        }        
        public void start(string Code, string Name, string c_hname, int c_DivisionCode, string c_Description, string SocCode, DateTime FreeDate, DateTime OpenDate, DateTime StopDate, string LoaderCode, string LoaderRate, string TransporterCode, string TransporterRate, string TravelTime, string Lock, DateTime LockDate, string ReasonCode,string wmnt,string avgsup,string flag,string Tag)
        {            
            data.Clear();
            data.Add("c_code", Code, true);
            data.Add("c_name", Name);
            data.Add("c_hname", c_hname);
            data.Add("c_Description", c_Description);
            data.Add("c_DivisionCode", c_DivisionCode.ToString());
            data.Add("c_ld_cd", LoaderCode);
            data.Add("c_ld_rt", LoaderRate);
            data.Add("c_tp_cd", TransporterCode);
            data.Add("c_tp_rt", TransporterRate);
            data.Add("c_travel", TravelTime);
            data.Add("c_soc_cd", SocCode);            
            data.Add("c_tag", Tag);
            data.Add("c_flag", flag);
            data.Add("c_res_code", ReasonCode);
            if (FreeDate != new DateTime())
                data.Add("c_freedt", FreeDate.ToString("MM/dd/yyyy"));
            else
                data.Add("c_freedt", null);
            if (OpenDate != new DateTime())
                data.Add("c_opendt", OpenDate.ToString("MM/dd/yyyy"));
            else
                data.Add("c_opendt", null);
            if (StopDate != new DateTime())
                data.Add("c_stopdt", StopDate.ToString("MM/dd/yyyy"));
            else
                data.Add("c_stopdt", null);
            if (LockDate != new DateTime())
                data.Add("c_lockdate", LockDate.ToString("MM/dd/yyyy"));
            else
                data.Add("c_lockdate", null);
            data.Add("c_lock", Lock);
            data.Add("C_Weight_Flag", wmnt);
            data.Add("c_avgsup", avgsup);
            //c_avgsup
            data.Add("Cr_by", Constr.currentuser);
            data.Add("Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }
        public void start(string Code, string Name, string c_hname, int c_DivisionCode, string c_Description, string SocCode, DateTime FreeDate, DateTime OpenDate, DateTime StopDate, string LoaderCode, string LoaderRate, string TransporterCode, string TransporterRate, string TravelTime, string Lock, DateTime LockDate, string ReasonCode, string wmnt, string avgsup,string flag,string Tag, bool Isupdate)
        {

            data.Clear();
            data.Add("c_code", Code, true);
            data.Add("c_name", Name);
            data.Add("c_hname", c_hname);
            data.Add("c_Description", c_Description);
            data.Add("c_DivisionCode", c_DivisionCode.ToString());
            data.Add("c_ld_cd", LoaderCode);
            data.Add("c_ld_rt", LoaderRate);
            data.Add("c_tp_cd", TransporterCode);
            data.Add("c_tp_rt", TransporterRate);
            data.Add("c_travel", TravelTime);
            data.Add("c_tag", Tag);
            data.Add("c_flag", flag);
            data.Add("c_soc_cd", SocCode);
            data.Add("c_res_code", ReasonCode);
            if (FreeDate != new DateTime())
                data.Add("c_freedt", FreeDate.ToString("MM/dd/yyyy"));
            else
                data.Add("c_freedt", null);
            if (OpenDate != new DateTime())
                data.Add("c_opendt", OpenDate.ToString("MM/dd/yyyy"));
            else
                data.Add("c_opendt", null);
            if (StopDate != new DateTime())
                data.Add("c_stopdt", StopDate.ToString("MM/dd/yyyy"));
            else
                data.Add("c_stopdt", null);
            if (LockDate != new DateTime())
                data.Add("c_lockdate", LockDate.ToString("MM/dd/yyyy"));
            else
                data.Add("c_lockdate", null);
            data.Add("c_lock", Lock);
            data.Add("C_Weight_Flag", wmnt);
            data.Add("c_avgsup", avgsup);
            data.Add("up_by", Constr.currentuser);
            data.Add("up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }
        public void start(string code)
        {
            data.Clear();
            data.Add("c_code", code, true);
        }
        public void start(string Code, string c_Sup_cnt, DateTime c_freedt, string c_stndrd_Card_Wt, string LastCartNo, string LastTrollyNo, string LastMillPurchyNoCart, string LastMillPurchyNoTrolly)
        {
            // txtGenInSc.Text, txtGenralIncreaseOther.Text, txtCurrentFTn.Text, txtCurrentCol.Text, txtCalendarSeries.Text, txtSocOffer.Text,
            data.Clear();
            data.Add("c_code", Code, true);
            data.Add("c_Sup_cnt", c_Sup_cnt);
            if (c_freedt != new DateTime())
                data.Add("c_freedt", c_freedt.ToString("MM/dd/yyyy"));
            else
                data.Add("c_freedt", "01-01-1999");
            data.Add("c_stndrd_Card_Wt", c_stndrd_Card_Wt);
            data.Add("c_lastIndentNoCart", LastCartNo);
            data.Add("c_lastIndentNoTrolly", LastTrollyNo);
            data.Add("c_LastMillPurchyNoCart", LastMillPurchyNoCart);
            data.Add("c_LastMillPurchyNoTrolly", LastMillPurchyNoTrolly);
            data.Add("up_by", Constr.currentuser);
            data.Add("up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }
        public string getCentreName(string code)
        {
            return get_text_data("Select C_Name from centre where c_code=@code", Parameter("@code", code));
        }
        public string GetOnlyCentreName(string CentreCode)
        {
            string gate = get_text_data("Select top 1 S_SGT_Cd from Season");
            return get_text_data("Select c_name from Centre where c_code=@code and c_code!=" + gate + "", Parameter("@code", CentreCode));
        }
        public DataRow get_single_record(string code)
        {
            string query = "Select c_code, c_name, c_hname, c_Description,c_tag,c_flag, c_DivisionCode, c_Sup_cnt, c_soc_cd, c_freedt, c_stndrd_Card_Wt, c_General_Inecrease_Sc, c_General_Inecrease_Other, c_cur_ftn, c_cur_col, c_Cal_Series, c_soc_offer,div_Name,c_lastIndentNoCart,c_lastIndentNoTrolly,c_LastMillPurchyNoCart,c_LastMillPurchyNoTrolly,c_opendt, c_stopdt, c_avgsup, c_ld_cd, c_tp_cd, c_ld_rt, c_tp_rt, c_travel, c_lock, c_lockdate, c_res_code,C_Weight_Flag from Centre left outer join Division on Centre.c_DivisionCode=Division.Div_Code where c_code=@code";
            return get_data_row(query, Parameter("@code", code));
        }
        public string getSocietyName(string code)
        {
            return get_text_data("Select so_name from SOCIETY where so_code=@code", Parameter("@code", code));
        }
        public DataRow getSociety(string code)
        {
            return get_data_row("Select so_code,so_name from Society s join ZONE z on z.Z_SocietyCode=s.so_code join Division d on d.Div_Zone=z.Z_CODE where Div_Code=@code", Parameter("@code", code));
        }


        public string getLoaderName(string code)
        {
            return get_text_data("Select co_name from Contract where co_code=@code", Parameter("@code", code));
        }

        public string getTransporterName(string code)
        {
            return get_text_data("Select TR_NAME from Transporter where TR_CODE=@code", Parameter("@code", code));
        }

        public string getReasonName(string code)
        {
            return get_text_data("Select re_name from reason where re_code=@code", Parameter("@code", code));
        }

        public string GetSocietyCentre(string SocietyCode)
        {
            return get_text_data("select c_name from Centre where  c_soc_cd='" + SocietyCode + "'");
        }

        public string get_CentreName(string soc, string code)
        {
            return get_text_data("Select c_name from Centre where c_code=@code and c_soc_cd=@soc", Parameter("@code", code), Parameter("@soc", soc));
        }
        public string get_CentreName(string code)
        {
            if (code =="")
            {
                return "";
            }
            return oracle.OracleDb.get_String("Select c_name from VIB_CENTRE where c_code='" + code + "'",Constr.constr);
        }
        public string get_CentreNameForCentreToken(string code)
        {
            return oracle.OracleDb.get_String("Select c_name from VIB_CENTRE where c_code='" + code + "' and C_inactive=0", Constr.constr);
        }

        public string get_splCentre(string code)
        {
            return oracle.OracleDb.get_String("Select isnull(c_spl,0) from VIB_CENTRE where c_code='" + code + "'", Constr.constr);
        }



        public string get_MinPurchy(string code)
        {
            return get_text_data("Select isnull(MIN(M_NUMBER),0) from MILL_PUR where M_CENTRE='"+code+"'");
        }

        public string get_MaxPurchy(string code)
        {
            return get_text_data("Select isnull(Max(M_NUMBER),0) from MILL_PUR where M_CENTRE='" + code + "'");
        }

        public bool IsLocked(string centrecode,bool IsBorder=false)
        {
            try
            {
                DateTime currentdate = Constr.getDateTime();
                DataRow centrerow= get_data_row("select isnull(c_lock,0),ISNULL(c_lockdate,'1900-01-01') from Centre where c_code=@centrecode", Parameter("@centrecode", centrecode));
                if((bool)centrerow[0])
                {
                    try
                    {
                        DateTime centrelockdate = (DateTime)centrerow[1];
                        if(currentdate>=centrelockdate)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    catch (Exception ex2)
                    {
                        return false;
                    }
                    
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return true;
            }

           
        }

        public DataTable getCentreCodeName(string GateCentreCode)
        {
            return get_data_set("Select c_code,c_name from Centre where c_code!=" + GateCentreCode + "").Tables[0];
        }

        //public bool IsStoped(object centrecode)
        //{
        //    try
        //    {
        //        DateTime currentdate = Constr.getDateTime();
        //        DataRow centrerow = get_data_row("select c_stopdt from Centre where c_code=@centrecode", Parameter("@centrecode", centrecode));
        //        if (centrerow["c_lock"].ToString().Trim() == "1")
        //        {
        //            try
        //            {
        //                DateTime centrelockdate = (DateTime)centrerow["c_lockdate"];
        //                if (currentdate >= centrelockdate)
        //                {
        //                    return true;
        //                }
        //                else
        //                {
        //                    return false;
        //                }
        //            }
        //            catch (Exception ex2)
        //            {
        //                return false;
        //            }

        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return true;
        //    }

        //}

        public string GetSupplierName(string code)
        {
            return get_text_data("Select c_name from Centre where c_code=@code", Parameter("@code", code));

        }



        public DataSet getMissing(string Centre, string Min, string Max)
        {
            return get_data_set("Select * from MILL_PUR where M_CENTRE='" + Centre + "' and M_NUMBER between '"+Min+"' and '"+Max+"' ");
        }

        public string checkInCancel(string p)
        {
            return get_text_data("Select M_Number from dbo.VISPL_CancelPurchy where M_Number='"+p+"'");
        }
    }
}
