using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
   public class PurchyModification:comman.Comman
    {
       public PurchyModification()
       {
           TableName = "LOG_PURCHYMODIFICATION";
       }
        public System.Data.DataRow getIndentData(string Code)
        {
            return get_data_row("Select g_code,g_name,g_father,v_code,v_name,is_categ,IS_MODE,c_code,c_name,md_name,IS_DS_DT from Issued join grower  on g_vill=IS_VILL and g_code=IS_GROW join Mode    on md_code=IS_MODE  join Village on v_code=IS_VILL join Centre  on c_code=is_alt_cn   where Is_no=@code and IS_STATUS=0 and not exists(select 1 from Token where T_IndentNo=IS_NO) and  not exists(select 1 from Gross where G_IndentNo=IS_NO) and not exists(select 1 from MILL_PUR where M_IND_NO=IS_NO) ", Parameter("@code", Code));
        }
        public System.Data.DataRow getIndentDataForEnq(string Code)
        {
            return get_data_row("Select g_code,g_name,g_father,v_code,IS_TYPE,v_name,c_code,c_name,is_categ,IS_MODE,md_name,IS_STATUS,IS_FTN,IS_COL,convert(varchar,IS_DS_DT,103)IS_DS_DT,convert(varchar,IS_IS_DT,103)IS_IS_DT from Issued join grower  on g_vill=IS_VILL and g_code=IS_GROW join Mode    on md_code=IS_MODE  join Village on v_code=IS_VILL    join Centre  on c_code=IS_CENTRE where Is_no=@code", Parameter("@code", Code));
        }
        public string getVillageName(string code)
        {
            return get_text_data("Select v_name from Village where v_code=@code", Parameter("@code",code));
        }

        public string getMode(string Mode)
        {
            return get_text_data("Select md_name from Mode where md_code=@code", Parameter("@code",Mode));
        }

        public string getGrowerName(string vill, string grow)
        {
            return get_text_data("Select g_name from grower where g_vill=@vill and g_code=@code", Parameter("@vill", vill), Parameter("@code", grow));
        }

        public bool UpdateVillGrow(string indent, string Newvill, string Newgrow, string oldVill, string oldGrow)
        {
            bool data=false;
            bool villlog = InsertLog(indent, "Vill", oldVill, Newvill);
            bool growlog = InsertLog(indent, "grow", oldGrow, Newgrow);
            if(villlog&&growlog)
            {
                data = execute_non_query("update Issued set IS_VILL=@vill,is_grow=@grow,IS_up_Date=getdate(),IS_up_by="+Constr.currentuser+" where IS_NO=@is_no and is_status=0", Parameter("@vill", Newvill), Parameter("@grow", Newgrow), Parameter("@is_no", indent));
            }
            return data;
            
        }
        private bool InsertLog(string PM_INDNO, string PM_ACTION, string PM_PV, string PM_NV)
        {            
          return  execute_non_query("INSERT INTO [LOG_PURCHYMODIFICATION](PM_INDNO,PM_ACTION,PM_PV,PM_NV,PM_UP_BY)VALUES(@PM_INDNO,@PM_ACTION,@PM_PV,@PM_NV,@PM_UP_BY)", Parameter("@PM_INDNO",PM_INDNO), Parameter("@PM_ACTION",PM_ACTION), Parameter("@PM_PV",PM_PV), Parameter("@PM_NV",PM_NV), Parameter("@PM_UP_BY",Constr.currentuser));                
        }

        public bool UpdateMode(string indent, string OldMode, string NewMode,string Vill,string grow)
        {
            bool data = false;
            bool villlog = InsertLog(indent, "Mode", OldMode, NewMode);            
            if (villlog)
            {
                data = execute_non_query("update Issued set is_mode=@Mode,IS_up_Date=getdate(),IS_up_by=" + Constr.currentuser + " where IS_NO=@is_no and is_status=0", Parameter("@Mode", NewMode), Parameter("@is_no", indent));
               // data = execute_non_query("update grower set g_mode=@Mode where g_vill=@vill and g_code=@code", Parameter("@Mode", NewMode), Parameter("@vill", Vill), Parameter("@code", grow));               
            }
            return data;
        }

        public bool UpdateCateg(string indent, string OldCateg, string NewCateg, string caneType)
        {
            NewCateg = NewCateg + caneType;
            OldCateg = OldCateg + caneType;
            bool data = false;
            bool villlog = InsertLog(indent, "Categ", OldCateg, NewCateg);
            if (villlog)
            {
                data = execute_non_query("update Issued set is_categ=@cat,IS_up_Date=getdate(),IS_up_by="+Constr.currentuser+" where IS_NO=@is_no and is_status=0", Parameter("@cat", NewCateg), Parameter("@is_no", indent));               
            }
            return data;
        }

        public bool UpdateDate(string indent, DateTime OldDt, DateTime NewDate)
        {
            bool data = false;
            bool villlog = InsertLog(indent, "Dispatch Date", OldDt.ToString("MM/dd/yyyy"), NewDate.ToString("MM/dd/yyyy"));
            if (villlog)
            {
                data = execute_non_query("update Issued set is_ds_dt=@dt,IS_up_Date=getdate(),IS_up_by=" + Constr.currentuser + " where IS_NO=@is_no and is_status=0", Parameter("@dt", NewDate.ToString("MM/dd/yyyy")), Parameter("@is_no", indent));
            }
            return data;
        }

        public int getNoOFModeUpdate(string Indent)
        {
            string data= get_text_data("Select COUNT(*) from LOG_PURCHYMODIFICATION join Issued on Pm_indno=is_no where PM_ACTION='Mode' and IS_VILL=(Select IS_VILL from Issued where IS_NO=@indent) and IS_GROW=(Select IS_GROW from Issued where IS_NO=@indent)", Parameter("@indent", Indent));
            int Count;
            int.TryParse(data,out Count);
            return Count;
        }

        public string getTypeName(string istype)
        {
            return get_text_data("Select IS_TName from ISSUEDTYPE where IS_TCode=@code", Parameter("@code",istype));
        }
        public System.Data.DataRow GetGrowerMode(string vill, string grow)
        {
            return get_data_row("Select md_code,md_name from Mode where md_code=(Select g_mode from Grower where g_vill=@vill and g_code=@code)", Parameter("@vill", vill), Parameter("@code", grow));
        }

        public System.Data.DataRow GetAltCentre(string vill, string grow)
        {
            return get_data_row("Select c_code,c_name from Centre where c_code=(Select g_alt_cn from Grower where g_vill=@vill and g_code=@code)", Parameter("@vill", vill), Parameter("@code", grow));
        }        
        public bool UpdateAltCentre(string indent, string OldAlt, string NewAlt, string Vill, string Grow)
        {
            bool data = false;
            bool villlog = InsertLog(indent, "Alt Centre", OldAlt, NewAlt);
            if (villlog)
            {
                data = execute_non_query("update Issued set is_alt_cn=@cnt,IS_up_Date=getdate(),IS_up_by=" + Constr.currentuser + " where IS_NO=@is_no and is_status=0", Parameter("@cnt", NewAlt), Parameter("@is_no", indent));
                //data = execute_non_query("update grower set g_alt_cn=@cnt where g_vill=@vill and g_code=@code", Parameter("@cnt", NewAlt), Parameter("@vill", Vill), Parameter("@code", Grow));
            }
            return data;
        }    
        public string getCentreName(string code)
        {
            return get_text_data("Select c_name from Centre where c_code=@code",Parameter("@code",code));
        }



        public string getGate()
        {
            return get_text_data("select top 1 S_SGT_Cd from Season");
        }

        public string getGrowerFatherName( string vill, string grow)
        {
            return get_text_data("Select g_father from grower where g_vill=@vill and g_code=@code", Parameter("@vill", vill), Parameter("@code", grow));
        }
    }
}
