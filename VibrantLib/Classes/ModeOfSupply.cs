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
public class ModeOfSupply : comman.Comman
    {
        public ModeOfSupply()
        {
        }

        public DataRow selectModeSupplyById(string MoCode)
        {
            string sql = "select md_code,md_name,md_hname,md_Discription,md_qty, md_no_pu, md_minqty,md_min_Gr, md_maxqty,md_min_tr from Mode where md_code='" + MoCode + "' ";  

            return get_data_row( sql);  
        }
        public List<Mode> selectModeForCalendar()
        {
            string sql = "select md_code,md_qty,md_name from Mode ";
            DataTable dt = get_data_table(sql);
            if(dt!=null)
            {
                return dt.AsEnumerable().Select(row => new Mode
                {
                    md_code = Convert.ToByte(row[0]),
                    md_qty = Convert.ToByte(row[1]),
                    md_name=row[2].ToString()
                }).ToList();
            }
            else
            {
                return null;
            }

            
        }
        public DataSet selectModeSupplyAll(string MoCode, string MoName, string MoDesci)
        {
            string query = "select md_code,md_name,md_hname,md_qty, md_no_pu, md_minqty, md_min_Gr,md_maxqty,md_min_tr,md_Discription from Mode where isnull(md_code,'') like @MoCode and isnull(md_name,'') like @MoName and isnull(md_Discription,'') like @MoDesci ";  
            return get_data_set(query, Parameter("@MoCode", "%" + MoCode.Trim() + "%"), Parameter("@MoName", "%" + MoName.Trim() + "%"), Parameter("@MoDesci", "%" + MoDesci.Trim() + "%"));  
        }
      
        public void Start(string MoCode, string MoName, string MoHinName, string MoDescri,string md_qty,string md_no_pu,string md_minqty,string md_maxqty,string MinGrossWT,string MinTareWt)
        {
            data.Add("md_code", MoCode, true);  
            data.Add("md_name", MoName);  
            data.Add("md_hname", MoHinName);  
            data.Add("md_Discription", MoDescri);
            data.Add("md_qty", md_qty);
            data.Add("md_no_pu", md_no_pu);
            data.Add("md_minqty", md_minqty);
            data.Add("md_maxqty", md_maxqty);
            data.Add("md_min_Gr", MinGrossWT);
            data.Add("md_min_tr", MinTareWt);
            data.Add("Cr_by", Constr.currentuser);
            data.Add("Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss")); 

        }
        public void Start(string MoCode, string MoName, string MoHinName, string MoDescri, string md_qty, string md_no_pu, string md_minqty, string md_maxqty, string MinGrossWT, string MinTareWt, bool isUpdate)
        {
            data.Add("md_code", MoCode, true);
            data.Add("md_name", MoName);
            data.Add("md_hname", MoHinName);
            data.Add("md_qty", md_qty);
            data.Add("md_no_pu", md_no_pu);
            data.Add("md_minqty", md_minqty);
            data.Add("md_maxqty", md_maxqty);
            data.Add("md_min_Gr", MinGrossWT);
            data.Add("md_min_tr", MinTareWt);
            data.Add("md_Discription", MoDescri);
            data.Add("up_by", Constr.currentuser);
            data.Add("up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));

        }

        public void deleteby(string MoCode)
        {
            data.Clear();  
            data.Add("md_code", MoCode, true);  
        }

        public string getModeName(string code)
        {
            return get_text_data("Select md_name from VIB_MODES where md_code=@code", Parameter("@code", code));
        }

        public string GetModName(string ModeCode)
        {
            if (ModeCode.Length == 0) return "";
            return oracle.OracleDb.get_String("Select md_name from VIB_MODES where md_code='" + ModeCode + "'",Constr.constr);
        }
        public string GetModGroup(string ModeCode)
        {
            return oracle.OracleDb.get_String("Select md_group from VIB_MODES where md_code='" + ModeCode + "'", Constr.constr);
        }
        public string GetModGroupForCentre(string ModeCode)
        {
            return oracle.OracleDb.get_String("Select CMD_MODECATEG from CENTRE_MODES_MAP where CMD_MODECODE='" + ModeCode + "'", Constr.constr);
        }

        public DataTable  getmode()
        {
            return get_data_set("select md_code,md_name from mode").Tables[0];
        }

        public DataTable ModeList()
        {
            return get_data_set("select md_code,md_name,md_qty from Mode").Tables[0];
        }

        public string GetModeCode()
        {
            return get_text_data("Select md_code from Mode Where md_name like '%TRUCK%'");
        }

        public DataTable GetModeQuantity()
        {
            return get_data_set("Select isnull(md_qty,0) as md_qty,md_code, md_name from Mode").Tables[0];
        }



        public string getTokenFlg(string code)
        {                    
            return oracle.OracleDb.get_String("Select isnull(MD_MINTOKWEIGHT,0) from VIB_MODES where md_code='" + code + "'", Constr.constr);
        }
    }
}
