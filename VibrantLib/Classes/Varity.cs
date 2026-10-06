using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using VibrantLib.Classes.comman;
using sql_san;

namespace VibrantLib.Classes
{
    public class Varity : Comman
    {
        public Varity()
        {
            TableName = "Variety";
        }
        /*
         Select vr_code, vr_name, vr_HName, vr_Cane_Type,
 vr_value, vr_incentive, vr_priority,
 vr_Description,Name from Variety join Cane_type
 on Variety.vr_Cane_Type=Cane_type.Code
         */
        public System.Data.DataTable get_grid_data(string code, string name, string description, string CaneName)
        {
            string query = "Select vr_code, vr_name, vr_HName,vr_value, vr_incentive, vr_priority,CASE WHEN vr_lock=1 then 'Lock' else 'UnLock' end IsLock,vr_Description,Name from Variety left outer join Cane_type on Variety.vr_Cane_Type=Cane_type.Code where isnull(vr_code,'') like @code and isnull(vr_name,'') like @name  and isnull(vr_Description,'') like @discription and isnull(Name,'') like @CaneName ";


            return get_data_set(query, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@name", "%" + name.Trim() + "%"), Parameter("@discription", "%" + description.Trim() + "%"), Parameter("@CaneName", "%" + CaneName.Trim() + "%")).Tables[0];

        }
        //vr_code, vr_name, vr_HName, vr_Cane_Type,vr_value, vr_incentive, vr_priority,vr_Description
        public void start(string code, string name, string hindiname, string vr_Cane_Type, string vr_value, string vr_incentive, string vr_priority, string vr_Description, string Vr_lock)
        {

            data.Clear();
            data.Add("vr_code", code, true);
            data.Add("vr_name", name);
            data.Add("vr_HName", hindiname);
            data.Add("vr_Cane_Type", vr_Cane_Type);
            data.Add("vr_value", vr_value);
            data.Add("vr_incentive",vr_incentive);
            data.Add("vr_priority", vr_priority);
            data.Add("vr_Description", vr_Description);
            data.Add("vr_Lock", Vr_lock);
            data.Add("cr_by", Constr.currentuser);
            data.Add("cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));

        }
        public void start(string code, string name, string hindiname, string vr_Cane_Type, string vr_value, string vr_incentive, string vr_priority, string vr_Description, string Vr_lock, bool Isupdate)
        {

            data.Clear();
            data.Add("vr_code", code, true);
            data.Add("vr_name", name);
            data.Add("vr_HName", hindiname);
            data.Add("vr_Cane_Type", vr_Cane_Type);
            data.Add("vr_value", vr_value);
            data.Add("vr_incentive", vr_incentive);
            data.Add("vr_priority", vr_priority);
            data.Add("vr_Description", vr_Description);
            data.Add("vr_Lock", Vr_lock);
            data.Add("up_by", Constr.currentuser);
            data.Add("up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));

        }
        public void start(string code)
        {
            data.Clear();
            data.Add("vr_code", code, true);


        }

        public DataRow get_single_record(string code)
        {
            string query = "Select vr_code, vr_name, vr_HName, vr_Cane_Type,vr_value,vr_lock, vr_incentive, vr_priority,vr_Description,Name from Variety left outer join Cane_type on Variety.vr_Cane_Type=Cane_type.Code where vr_code=@code";
            return get_data_row(query, Parameter("@code", code));
        }




        #region oldcode
        /*
       public DataSet GetSingleRecord(string Id)
        {
            string sql = "";  
            if (Id != "")
            {
                sql = "Select vr_code, vr_name, vr_er_gn, vr_value, vr_incentive, vr_priority from Variety where vr_code='" + Id + "'";  
            }
            else
            {
                sql = "Select vr_code, vr_name, vr_er_gn, vr_value, vr_incentive, vr_priority from Variety";  
            }
            return get_data_set( sql);  


        }
        public DataSet SearchRecord(string type, string Value)
        {
            string sql = "";  
            if (type == "Code")
            {
                sql = "Select vr_code, vr_name, vr_er_gn, vr_value, vr_incentive, vr_priority from Variety where vr_code like'" + Value + "%'";  
            }
            else
            {
                sql = "Select vr_code, vr_name, vr_er_gn, vr_value, vr_incentive, vr_priority from Variety where vr_name like'" + Value + "%'";  
            }
            return get_data_set( sql);  


        }
        public void InserData(string vr_code, string vr_name, string vr_er_gn, string vr_value, string vr_incentive, string vr_priority)
        {
            //vr_code, vr_name, vr_er_gn, vr_value, vr_incentive, vr_priority
            string sql = "";  
            sql = "Insert into Variety(vr_code, vr_name, vr_er_gn, vr_value, vr_incentive, vr_priority)values('" + vr_code + "','" + vr_name + "','" + vr_er_gn + "','" + vr_value + "','" + vr_incentive + "','" + vr_priority + "')";  
           execute_non_query( sql);  

        }
        public void UpdateData(string vr_code, string vr_name, string vr_er_gn, string vr_value, string vr_incentive, string vr_priority)
        {

            string sql = "";  
            sql = "update Variety set vr_name='" + vr_name + "',vr_er_gn='" + vr_er_gn + "', vr_value='" + vr_value + "', vr_incentive='" + vr_incentive + "', vr_priority='" + vr_priority + "' where vr_code='" + vr_code + "'";  
           execute_non_query( sql);  
        }
        public void Deletedata(string Code)
        {
            string sql = "";  
            sql = "Delete from Variety where vr_code='" + Code + "'";  
           execute_non_query( sql);  
        }

        public string get_Variety_Name(string vr_code)
        {
            return get_text_data("select vr_name from Variety  where vr_code=@vr_code", new SqlParameter("vr_code", vr_code));  
        }
        */
        //public string get_Variety_Name(string vr_code)
        //{
        //    return get_text_data("select vr_name from Variety  where vr_code=@vr_code", new SqlParameter("vr_code", vr_code));
        //}
        #endregion

        public DataTable get_By_ID(string code)
        {


            string query = "Select vr_code, vr_name, vr_HName,vr_value, vr_incentive, vr_priority,CASE WHEN vr_lock=1 then 'Lock' else 'UnLock' end IsLock,vr_Description,Name from Variety left outer join Cane_type on Variety.vr_Cane_Type=Cane_type.Code where vr_code=@code ";
            return get_data_set(query, Parameter("@code", code.Trim())).Tables[0];
        }

        public DataTable GetVarietyList()
        {
            DataTable list=null;
            try
            {
                string query="select vr_code,vr_name,vr_HName,vr_Cane_Type,c.Name from variety join Cane_type c on c.Code=vr_Cane_Type order by c.Code";
                list = get_data_set(query).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return list;
        }

        public string get_Variety_name(string code)
        {
            return "";
            //return get_text_data("select vr_name from variety where vr_code=@code ", new SqlParameter("code", code));
        }

        public string GetVarityName(string code,string CaneType)
        {
            string Query = "select vr_name from VIB_VARIETY where vr_code='" + code + "' and vr_catg='" + CaneType + "'";
            if (CaneType == "0")
            {
                Query = "select vr_name from VIB_VARIETY where vr_code='" + code + "'";
            }
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
        public string GetCLerkName(string code)
        {
            return oracle.OracleDb.get_String("select cl_name from VIB_CLERK where cl_code='"+ code + "'", Constr.constr);
        }
        public string GetCentreCLerkName(string code)
        {
            return oracle.OracleDb.get_String("select cl_name from VIB_CENTRE_CLERK where cl_code='" + code + "'", Constr.constr);
        }

        public string GetVarietyName(string vcode)
        {
            return get_text_data("select vr_name from variety where vr_code=@code ", Parameter("code", vcode));

        }

        public int checkdata(string p)
        {
            return Convert.ToInt32(get_text_data("select count(1) from variety where vr_priority='" + p + "' "));
        }
        public string getTopVarietybyCateg(string CategCode)
        {
            return get_text_data("Select top 1 vr_code from Variety where vr_Cane_Type='"+CategCode+ "'");
        }
    }
}
