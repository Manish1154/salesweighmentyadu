using System.Data;
using VibrantLib.Classes.comman;  

namespace VibrantLib.Classes
{
   public class Bank:Comman
    {
       public Bank()
        {
            TableName = "Bank";  
        }             
       public System.Data.DataTable get_grid_data(string code, string name, string description, string IFSC_Code, string BankName)
        {
            string query = "Select b_code, b_name, b_hname,b_ifsc_code, b_address, b_other,MB_Name from dbo.Bank left outer join Main_Bank on Bank.b_maincd=Main_Bank.MB_Code where isnull(b_code,'') like @code and isnull(b_name,'') like @name  and isnull(b_other,'') like @discription and isnull(b_ifsc_code,'') like @IFSC_Code and isnull(MB_Name,'') like @BankName";  
            return get_data_set(query, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@name", "%" + name.Trim() + "%"), Parameter("@discription", "%" + description.Trim() + "%"), Parameter("@IFSC_Code", "%" + IFSC_Code.Trim() + "%"), Parameter("@BankName", "%" + BankName.Trim() + "%")).Tables[0];  

        }
       //b_code, b_name, b_hname, b_maincd,b_own_IFSC_Code, b_address, b_other
       public void start(string code, string name, string hindiname, string b_address, string b_maincd, string b_IFSCCode,string b_emailid, string b_other) 
        {           
            data.Clear();  
            data.Add("b_code", code, true);  
            data.Add("b_name", name);  
            data.Add("b_hname", hindiname);  
            data.Add("b_maincd", b_maincd);  
            data.Add("b_address", b_address);
            data.Add("b_ifsc_code", b_IFSCCode);
            data.Add("b_email", b_emailid);
            data.Add("b_other", b_other);
            data.Add("Cr_by", Constr.currentuser);
            data.Add("Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));           
        }
       public void start(string code, string name, string hindiname, string b_address, string b_maincd, string bIFSCCode, string b_emailid, string b_other, bool IsUpdate)
       {
           data.Clear();
           data.Add("b_code", code, true);
           data.Add("b_name", name);
           data.Add("b_hname", hindiname);
           data.Add("b_maincd", b_maincd);
           data.Add("b_address", b_address);
           data.Add("b_ifsc_code", bIFSCCode);
           data.Add("b_email", b_emailid); 
           data.Add("b_other", b_other);
           data.Add("up_by", Constr.currentuser);
           data.Add("up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
       }
        public void start(string code)
        {
            data.Clear();  
            data.Add("b_code", code, true);              
        }
        public DataRow get_single_record(string code)
        {
            string query = "Select b_code, b_name, b_hname, b_maincd,b_ifsc_code, b_address, b_other,MB_Name from dbo.Bank left outer  join Main_Bank on Bank.b_maincd=Main_Bank.MB_Code where b_code=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }



        public string getName(string code)
        {
            return get_text_data("Select b_name from dbo.Bank where b_code=@code",Parameter("@code",code));
        }
    }
}
