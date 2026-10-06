using sql_san;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    public class IssuedInsert:comman.Comman
    {
        public IssuedInsert()
        {
            TableName = "Issued";
        }
        public string GetVillageName(string code)
        {
            return get_text_data("Select V_name from  Village where v_code=@code",Parameter("@code",code));
        }

        public System.Data.DataRow getGrowerData(string vill, string grow)
        {
            return get_data_row("Select g_name,g_father,g_cnt_cd,g_alt_cn,g_mode from grower where g_vill=@vill and g_code=@code", Parameter("@vill", vill), Parameter("@code", grow));
        }

        public string getCentreName(string code)
        {
            return get_text_data("Select c_name from  Centre where C_code=@code", Parameter("@code", code));
        }
        public System.Data.DataTable getAllCategFree(string Categ)
        {
            return get_data_set("Select Code,Name from Cane_type where Code='"+Categ+"'").Tables[0];
        }
        public System.Data.DataTable getAllCateg()
        {
            return get_data_set("Select Code,Name from Cane_type").Tables[0];
        }

        public string getModeName(string code)
        {
            return get_text_data("Select md_name from Mode where md_Code=@code", Parameter("@code", code));
        }

        public DataTable GetFreePurchy(string IndentNo)
        {
            DataTable dt;
            dt = get_data_set("Select IS_VILL,IS_GROW,IS_CENTRE,is_alt_cn,IS_MODE,IS_CATEG from ISSUED where IS_NO='" + IndentNo + "' ").Tables[0];
            return dt;
        }

        public bool CheckInIssued(string code)
        {
            bool isExists = false;
            string data = get_text_data("Select 1 from Issued where is_No=@code", Parameter("@code", code));
            if (data != null && data.Length > 0)
            {
                isExists = true;
            }
            return isExists;
        }

        public void start(string IsNo,string VillCode,string GrowerCode,string CentreCode,string AltCentre,string ModeOfSupp,string Categ,string Ftn,string Col,DateTime DtIssued,DateTime DtBringingDate)
        {            
            string FinalCateg = "0";            
            string FinalType = "0";
            //string dummaygrow = get_text_data("Select 1 from GROWER_DUMMY where G_VILL=@vill and G_CODE=@grow", Parameter("@vill", VillCode), Parameter("@grow", GrowerCode));
            string FinalTag = "0";
            string FinalTagDate = "01/01/1900";
            //if(dummaygrow!=null&&dummaygrow.Length>0)
            //{
            //    FinalTag = "1";
            //    FinalTagDate = Constr.getDateTime().ToString("MM/dd/yyyy");
            //}
            if (Categ == "0")
            {
                FinalCateg = "100";
                FinalType = "9";
            }
            else
            {
                FinalCateg = Categ+"1";
                FinalType = "0";
            }
            data.Clear();
            data.Add("IS_NO", IsNo, true);
            data.Add("IS_VILL", VillCode);
            data.Add("IS_GROW", GrowerCode);
            data.Add("IS_CATEG", FinalCateg);
            data.Add("is_alt_cn", AltCentre);
            data.Add("IS_FTN", Ftn);
            data.Add("IS_COL", Col);
            data.Add("IS_MODE", ModeOfSupp);
            data.Add("IS_CENTRE", CentreCode);
            data.Add("IS_STATUS", "0");
            data.Add("IS_REVAL", "0");
            data.Add("IS_IS_DT", DtIssued.ToString("MM/dd/yyyy"));
            data.Add("IS_DS_DT", DtBringingDate.ToString("MM/dd/yyyy"));
            data.Add("IS_SRNO", "0");
            data.Add("IS_TYPE", FinalType);
            data.Add("IS_CAL_NO", "0");
            data.Add("IS_LFLAG", "0");
            data.Add("IS_OLDNO", "0");
            data.Add("IS_IS_NO", "0");
            data.Add("is_TfrFlag", "0");
            data.Add("IS_OPRLOG", Constr.currentuser);
            data.Add("is_cont_cd", "0");
            data.Add("is_backup_trf", "0");
            data.Add("is_indsr", "0");
            data.Add("Is_FactReq_Centre", "0");
            data.Add("IS_HHT", "0");
            data.Add("IS_MSG_FLAG", "0");
            data.Add("is_candate", "01/01/1900");
            data.Add("is_tag", FinalTag);
            data.Add("IS_TAG_DATE", FinalTagDate);
            data.Add("IS_SheetNo", "0");
            data.Add("IS_Print_Flag", "0");
            data.Add("IS_Pur_Serial", "0");
            data.Add("Is_Backlog", "0");           
            data.Add("is_variety", "0");
            data.Add("IS_HologramEna", "0");
            data.Add("IS_Cr_By", Constr.currentuser);
            data.Add("IS_Cr_Date",true);            
        }
        public void start(string IsNo, string VillCode, string GrowerCode,string Centre,string AltCentre,string ModSupply, DateTime DtIssued, DateTime DtBringingDate,string Ftn,string Col, bool isupdate)
        {
            data.Clear();
            data.Add("IS_NO", IsNo, true);
            data.Add("IS_VILL", VillCode);
            data.Add("IS_GROW", GrowerCode);
            data.Add("IS_FTN", Ftn);
            data.Add("IS_COL", Col);
            data.Add("IS_CENTRE", Centre);
            data.Add("is_alt_cn", AltCentre);
            data.Add("IS_MODE", ModSupply);
            data.Add("IS_TYPE", "10");
            data.Add("IS_IS_DT", DtIssued.ToString("MM/dd/yyyy"));
            data.Add("IS_DS_DT", DtBringingDate.ToString("MM/dd/yyyy"));
            data.Add("IS_Cr_By", Constr.currentuser);
            data.Add("IS_Cr_Date", true);
        }



        public bool UpdateIssuedVillGrow(string IndentNo, string VillCode, string GrowerCode,SqlTransaction transaction=null)
        {
            //data.Clear();
            //data.Add("IS_VILL", VillCode);
            //data.Add("IS_GROW", GrowerCode);
            //data.Add("IS_TYPE", "10");
            //data.Add("IS_Cr_By", Constr.currentuser);
            //data.Add("IS_Cr_Date", true);
            //data.Add("IS_NO", IndentNo, true);
            //if (transaction == null)
            //    return update();
            //else
            //    return update(transaction);
            return false;

        }

        public bool UpdateIssuedStatus(int ISStatus, string IndentNo, SqlTransaction transaction = null)
        {
            //data.Clear();
            //data.Add("is_status", ISStatus.ToString());
            //data.Add("IS_NO", IndentNo, true);

            //if (transaction == null)
            //    return update();
            //else
            //    return update(transaction);
            return false;

        }

        public bool CheckIndentValid(string code, string CentreCode)
        {
            bool check = false;
            string gate = get_text_data("Select top 1 S_SGT_Cd from Season");//gate
            string data = get_text_data("Select 1 from ISSUED where IS_NO=@code and IS_CENTRE!=" + gate + " and IS_CENTRE=" + CentreCode + "  and IS_STATUS=0", Parameter("@code", code));
            if (data.Trim().Length > 0)
            {
                check = true;
            }
            return check;
        }

        public DataRow GetIndentData(string Code)
        {
            return get_data_row("Select IS_VILL,v_name,IS_MODE,md_name,IS_CATEG,IS_GROW from ISSUED join  Village on IS_VILL=v_code join  Mode on IS_MODE=md_code and  IS_NO=@isno", Parameter("@isno", Code));
        }

    }
}
