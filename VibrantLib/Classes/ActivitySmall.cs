using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
 

namespace VibrantLib.Classes
{
public class ActivitySmall : comman.Comman
    {

        public ActivitySmall()
        {
        }


        public DataRow selectActivityById(string AcCode)
        {
            string sql = "Select a.A_code,a.A_Name,at.At_Name as Activity_Name,a.activity_type,a.Providing_By_factory,a.mode_of_payment,a.A_Description,a.A_hindi_name from activity a left outer join activity_type at on a.activity_type=at.At_Code where a.A_code='" + AcCode + "'";  

            return get_data_row( sql);  
        }
        public DataSet selectActivityAll(string AcCode, string AcName, string AtName,string HinName,string Descri)
        {
            string query = "Select a.A_code,a.A_Name,at.At_Name as Activity_Name,a.activity_type,a.Providing_By_factory,a.mode_of_payment,a.A_Description,a.A_hindi_name from activity a left outer join activity_type at on a.activity_type=at.At_Code where isnull(a.A_code,'') like @AcCode and isnull(a.A_Name,'') like @AcName and isnull(at.At_Name,'') like @AtName and isnull(a.A_hindi_name,'') like @HinName and isnull(a.A_Description,'') like @Descri ";  
            return get_data_set(query, Parameter("@AcCode", "%" + AcCode.Trim() + "%"), Parameter("@AcName", "%" + AcName.Trim() + "%"), Parameter("@AtName", "%" + AtName.Trim() + "%"), Parameter("@HinName", "%" + HinName.Trim() + "%"), Parameter("@Descri", "%" + Descri.Trim() + "%"));  
        }

        public void Start(string AcCode, string AcName, string HinName, string AtType, string Description, string ProByFact, string ModeOfPay)
        {
            data.Clear();  
            data.Add("A_code", AcCode.Trim(), true);  
            data.Add("A_Name", AcName.Trim());  
            data.Add("A_hindi_name", HinName.Trim());  
            data.Add("activity_type", AtType.Trim());  
            data.Add("A_Description", Description.Trim());  
            data.Add("Providing_By_factory", ProByFact.Trim());  
            data.Add("mode_of_payment", ModeOfPay.Trim());
            data.Add("Cr_by",Constr.currentuser);
            data.Add("Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));           
        }
        public void Start(string AcCode, string AcName, string HinName, string AtType, string Description, string ProByFact, string ModeOfPay,bool isUpdate)
        {
            data.Clear();
            data.Add("A_code", AcCode.Trim(), true);
            data.Add("A_Name", AcName.Trim());
            data.Add("A_hindi_name", HinName.Trim());
            data.Add("activity_type", AtType.Trim());
            data.Add("A_Description", Description.Trim());
            data.Add("Providing_By_factory", ProByFact.Trim());
            data.Add("mode_of_payment", ModeOfPay.Trim());
            data.Add("up_by", Constr.currentuser);
            data.Add("up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));

        }

        public void deleteby(string AcCode)
        {
            data.Clear();  
            data.Add("A_code", AcCode, true);  
        }
        public DataSet GetSingleRecord(string Id)
        {
            string sql = "";  
            if (Id != "")
            {
                sql = "Select A_Code,A_Name,At_Name as Activity_Name,activity_type,Providing_By_factory,mode_of_payment,A_Description,A_hindi_name from activity left outer join activity_type on activity.activity_type=activity_type.At_Code where A_code='" + Id + "'";  
            }
            else
            {
                sql = "Select A_Code,A_Name,At_Name as Activity_Name from activity left outer join activity_type on activity.activity_type=activity_type.At_Code";  
            }
            return get_data_set( sql);  
        }

        public DataSet SearchRecord(string Code ,string Name)
        {
            string sql = "";  

            sql = "Select A_Code,A_Name,At_Name as Activity_Name from activity left outer join activity_type on activity.activity_type=activity_type.At_Code where A_code like'" + Code + "%' and A_Name like'" + Name + "%'";                   
            return get_data_set( sql);  


        }
        public void InserData(string Code, string Name, int FactoryId, int PayMode, int activity_type, string A_Description, string A_hindi_name)
        {
            string sql = "";  
            //A_Description, A_hindi_name
            sql = "Insert into activity(A_code,A_Name,mode_of_payment,Providing_By_factory,activity_type,A_Description,A_hindi_name)values('" + Code + "','" + Name + "','" + PayMode + "','" + FactoryId + "','" + activity_type + "','" + A_Description + "','" + A_hindi_name + "')";  
            execute_non_query( sql);  

        }

        public void UpdateData(string Code, string Name, int FactoryId, int PayMode, int activity_type, string A_Description, string A_hindi_name)
        {

            string sql = "";  
            sql = "update activity set A_Name='" + Name + "',mode_of_payment='" + PayMode + "',Providing_By_factory='" + FactoryId + "',activity_type='" + activity_type + "' ,A_Description='" + A_Description + "' ,A_hindi_name='" + A_hindi_name + "' where A_Code='" + Code + "'";  
           execute_non_query( sql);  
        }

        public void Deletedata(string Code)
        {
            string sql = "";  
            sql = "Delete from activity where A_Code='" + Code + "'";  
           execute_non_query( sql);  
        }

        public string GetActivityName(string code)
        {
            string Name = get_text_data("select A_Name from activity where A_code =" + code + "");
            return Name;
        }
         
        public string GetActivityTypeName(string Code)
        {
            string Name = get_text_data("select At_Name from activity_type where At_Code ="+Code+"");
            return Name;
        }

        public string GetActivityNameTOPlantCode(string Code)
        {
                string Query = @"select cane_type_name  At_Name from Cane_type where cane_type_cd = '" + Code + "'";
            return oracle.OracleDb.get_String(Query,Constr.constr);
        }

        public DataTable GetActivityTypeList()
        {
            string Query = @"select cane_type_cd,cane_type_name  At_Name from Cane_type ORDER BY cane_type_cd";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr).Tables[0];
        }

        public DataTable GetSubDelMode(string Mode)
        {
            string Query = "";
            if (GWControl.FACTORY_CODE == 50 && Mode!="1")
            {
                Query = @"SELECT MD_CODE,(MD_CODE +'-'+MD_NAME)MD_NAME FROM VIB_SUBMODES WHERE MD_MAINCODE='" + Mode + "' ORDER BY MD_CODE DESC";
            }
            else
            {
                Query = @"SELECT MD_CODE,(MD_CODE +'-'+MD_NAME)MD_NAME FROM VIB_SUBMODES WHERE MD_MAINCODE='" + Mode + "' ORDER BY MD_CODE";
            }
            return oracle.OracleDb.get_Dataset(Query, Constr.constr).Tables[0];
        }

    }
}
