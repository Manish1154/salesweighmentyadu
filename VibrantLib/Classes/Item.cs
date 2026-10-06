using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
using System.Data;  
using System.Data.SqlClient;  

namespace VibrantLib.Classes
{
  public class Item:comman.Comman
    {

        public DataSet GetSingleRecord(string Id)
        {
            string sql = "";
            if (Id != "")
            {
                sql = "Select I_CODE, I_NAME, I_UNIT, I_SUBSIDY,I_HINDINAME, I_Description, I_OP_QTY, I_OP_VALUE, I_SALE_RATE from ITEM where I_CODE='" + Id + "'";  
            }
            else
            {
                sql = "Select I_CODE, I_NAME,I_HINDINAME, I_Description, I_UNIT, I_SUBSIDY, I_OP_QTY, I_OP_VALUE, I_SALE_RATE from ITEM";  
            }
            return get_data_set( sql);  


        }
        public DataSet SearchRecord(string type, string Value, string SUBSIDY, string Description)
        {
            string sql = "";

            sql = "Select I_CODE, I_NAME, I_UNIT, I_SUBSIDY,I_HINDINAME, I_Description, I_OP_QTY, I_OP_VALUE, I_SALE_RATE  from ITEM where isnull(I_CODE,'') like'%" + type.Trim() + "%' and isnull(I_NAME,'') like'%" + Value.Trim() + "%' and isnull(I_UNIT,'') like'%" + SUBSIDY.Trim() + "%' and isnull(I_Description,'') like'%" + Description.Trim() + "%'";  
           
          
            return get_data_set( sql);  


        }       
        public void InserData(string I_CODE, string I_NAME, string I_UNIT, string I_SUBSIDY, string I_OP_QTY, string I_OP_VALUE, string I_SALE_RATE, string I_Loantype, string MaterialCode, string LoantypeName,string I_HINDINAME,string I_Description)
        {
            string sql = "";
            sql = "Insert into ITEM(I_CODE, I_NAME, I_UNIT, I_SUBSIDY, I_OP_QTY, I_OP_VALUE, I_SALE_RATE, I_Loantype, MaterialCode, LoantypeName,I_HINDINAME,I_Description,Cr_by,Cr_Date)values('" + I_CODE + "','" + I_NAME + "','" + I_UNIT + "','" + I_SUBSIDY + "','" + I_OP_QTY + "','" + I_OP_VALUE + "','" + I_SALE_RATE + "','" + I_Loantype + "','" + MaterialCode + "','" + LoantypeName + "','" + I_HINDINAME + "','" + I_Description + "','"+Constr.currentuser+"',getdate())";  
           execute_non_query( sql);  

        }
        public void UpdateData(string I_CODE, string I_NAME, string I_UNIT, string I_SUBSIDY, string I_OP_QTY, string I_OP_VALUE, string I_SALE_RATE, string I_Loantype, string MaterialCode, string LoantypeName, string I_HINDINAME, string I_Description)
        {

            string sql = "";
            sql = "update ITEM set I_NAME='" + I_NAME + "',I_UNIT='" + I_UNIT + "',I_SUBSIDY='" + I_SUBSIDY + "',I_OP_QTY='" + I_OP_QTY + "',I_OP_VALUE='" + I_OP_VALUE + "', I_SALE_RATE='" + I_SALE_RATE + "',I_Loantype='" + I_Loantype + "',MaterialCode='" + MaterialCode + "',LoantypeName='" + LoantypeName + "',I_HINDINAME='" + I_HINDINAME + "',I_Description='" + I_Description + "',up_by='" + Constr.currentuser + "',UP_Date=getdate() where I_CODE='" + I_CODE + "'";  
           execute_non_query( sql);  
        }
        public void Deletedata(string Code)
        {
            string sql = "";  
            sql = "Delete from ITEM where I_CODE='" + Code + "'";  
           execute_non_query( sql);  
        }


        public string get_ITEM_NAME(string I_CODE)
        {
            return ""; // get_text_data("select I_NAME from ITEM where I_CODE=@I_CODE", new SqlParameter("I_CODE", I_CODE));  
        }

       
    }
}
