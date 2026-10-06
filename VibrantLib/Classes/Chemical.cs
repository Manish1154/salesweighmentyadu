using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
using System.Data.SqlClient;  

namespace VibrantLib.Classes
{
public class Chemical : comman.Comman
    {
        public Chemical()
        {
        }

        public DataRow selectVillageById(string CheCode)
        {
            string sql = "";  
            if (CheCode != "")
            {
                sql = "select c.ch_variety_type,v.vr_name,c.ch_cane_type,ct.Name,c.ch_code,c.ch_Name,c.Ch_HinName,c.ch_desc,c.ch_area,c.ch_qty from Chemical c left outer join Variety v on v.vr_code=c.ch_variety_type left outer join Cane_type ct on ct.Code=c.ch_cane_type where c.ch_code='" + CheCode + "'";  
            }
            else
            {
                sql = "select c.ch_variety_type,v.vr_name,c.ch_cane_type,ct.Name,c.ch_code,c.ch_Name,c.Ch_HinName,c.ch_desc,c.ch_area,c.ch_qty from Chemical c left outer join Variety v on v.vr_code=c.ch_variety_type  left outer join Cane_type ct on ct.Code=c.ch_cane_type ";  
            }
            return get_data_row( sql);  


        }
        public DataSet selectVillageAll(string CHCode, string CHName, string VrName, string Category, string ChDesc)
        {
            string query = "select  c.ch_code,c.ch_Name,c.ch_variety_type,v.vr_name,c.ch_cane_type,ct.Name,c.Ch_HinName,c.ch_desc,c.ch_area,c.ch_qty from Chemical c left outer join Variety v on v.vr_code=c.ch_variety_type left outer join Cane_type ct on ct.Code=c.ch_cane_type  where isnull(c.ch_code,'') like @CHCode and isnull(c.ch_Name,'') like @CHName and isnull(v.vr_name,'') like @VrName and isnull(c.ch_cane_type,'') like @Category and isnull(c.ch_desc,'') like @ChDesc";  
            return get_data_set(query, Parameter("@CHCode", "%" + CHCode.Trim() + "%"), Parameter("@CHName", "%" + CHName.Trim() + "%"), Parameter("@VrName", "%" + VrName.Trim() + "%"), Parameter("@Category", "%" + Category.Trim() + "%"), Parameter("@ChDesc", "%" + ChDesc.Trim() + "%"));  


        }
     
        public void Start(string CHCode, string CHName, string Variaty, string Category, string HinName, string Distict, string Area, string Quantity)
        {
            data.Clear();  
            data.Add("ch_code", CHCode, true);  
            data.Add("ch_Name", CHName);  
            data.Add("ch_variety_type", Variaty);  
            data.Add("ch_cane_type", Category);  
            data.Add("Ch_HinName", HinName);  
            data.Add("ch_desc", Distict);  
            data.Add("ch_area", Area);  
            data.Add("ch_qty", Quantity);
            data.Add("ch_Cr_by", Constr.currentuser);
            data.Add("ch_Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));         
        }
        public void Start(string CHCode, string CHName, string Variaty, string Category, string HinName, string Distict, string Area, string Quantity,bool IsUpdate)
        {
            data.Clear();
            data.Add("ch_code", CHCode, true);
            data.Add("ch_Name", CHName);
            data.Add("ch_variety_type", Variaty);
            data.Add("ch_cane_type", Category);
            data.Add("Ch_HinName", HinName);
            data.Add("ch_desc", Distict);
            data.Add("ch_area", Area);
            data.Add("ch_qty", Quantity);
            data.Add("ch_up_by", Constr.currentuser);
            data.Add("ch_up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));           

        }

        public void deleteby(string CHCode)
        {
            data.Clear();  
            data.Add("ch_code", CHCode, true);  
        }

        public DataSet GetSingleRecord(string Id, string srno)
        {
            string sql = "";  
            if (Id != "")
            {
                sql = "Select ch_type,(select Name from Cane_type where Code=Chemical.ch_type) as CaneType,ch_sr_no,ch_desc,ch_lval,ch_uval,ch_qty from Chemical where ch_type='" + Id + "' and ch_sr_no='" + srno + "'";  
            }
            else
            {
                sql = "Select ch_type,(select Name from Cane_type where Code=Chemical.ch_type) as CaneType,ch_sr_no,ch_desc,ch_lval,ch_uval,ch_qty from Chemical";  
            }
            return get_data_set( sql);  
        }
        public DataSet SearchRecord(string type, string Value)
        {
            string sql = "";  
            if (type == "Type")
            {
                sql = "Select ch_type,(select Name from Cane_type where Code=Chemical.ch_type) as CaneType,ch_sr_no,ch_desc,ch_lval,ch_uval,ch_qty from Chemical where ch_type like'" + Value + "%'";  
            }
            else
            {
                sql = "Select ch_type,(select Name from Cane_type where Code=Chemical.ch_type) as CaneType,ch_sr_no,ch_desc,ch_lval,ch_uval,ch_qty from Chemical where ch_sr_no like'" + Value + "%'";  
            }
            return get_data_set( sql);  


        }
        public void InserData(string Type, string srno, string desc, string lval, string uval, string qty)
        {
            string sql = "";  
            sql = "Insert into Chemical(ch_type,ch_sr_no,ch_desc,ch_lval,ch_uval,ch_qty)values('" + Type + "','" + srno + "','" + desc + "','" + lval + "','" + uval + "','" + qty + "')";  
           execute_non_query( sql);  

        }
        public void UpdateData(string Type, string srno, string desc, string lval, string uval, string qty)
        {

            string sql = "";  
            sql = "update Chemical set ch_desc='" + desc + "',ch_lval='" + lval + "',ch_uval='" + uval + "',ch_qty='" + qty + "' where ch_type='" + Type + "' and ch_sr_no='" + srno + "'";  
           execute_non_query( sql);  
        }
        public void Deletedata(string Type, string srno)
        {
            string sql = "";  
            sql = "Delete from Chemical where  ch_type='" + Type + "' and ch_sr_no='" + srno + "'";  
           execute_non_query( sql);  
        }

        public bool ifExists(string Type, string srno)
        {
            string sql = "";  
            sql = "Select ch_sr_no from Chemical where ch_type='" + Type + "' and ch_sr_no='" + srno + "'";  

            string obj = get_text_data(sql);  
            if (obj != null)
                return true;  

            return false;  
        }

        public DataSet GetcaneType()
        {
            string sql = "";  
            sql = "Select Name,Code from Cane_type";  
            return get_data_set( sql);  
        }
        
        public string GetChemicalName(string code)
        {
            return get_text_data("Select ch_Name from Chemical where ch_code=@code", Parameter("@code", code));
        }
    }

}