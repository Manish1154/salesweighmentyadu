using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;
using VibrantLib.Classes.oracle;

namespace VibrantLib.Classes
{
    public class AssignCardNumber:Comman
    {
        public AssignCardNumber()
        {
            TableName = "cardnumber";
        }

        public bool start(string number,string cardnumber,int mode)
        {
            try
            {
                data.Clear();
                data.Add("sc_number", number);
                data.Add("sc_cardnumber", cardnumber);
                data.Add("sc_mode", mode.ToString());
                
                //data.Add("sc_cr_date", true);
                //data.Add("sc_cr_by", Constr.currentuser);
            }
            catch (Exception ex)
            {
                return false;
            }            
            return true;
        }
        public bool start(string number, string cardnumber, int mode,bool update)
        {
            try
            {
                data.Clear();
                data.Add("sc_number", number,true);
                data.Add("sc_cardnumber", cardnumber);
                data.Add("sc_mode", mode.ToString());
                data.Add("sc_cr_date", true);
                data.Add("sc_cr_by", Constr.currentuser);
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }

        //public bool start(int srno, string number, string cardnumber, int mode)
        //{
        //    try
        //    {
        //        data.Clear();
        //        data.Add("sc_id", srno.ToString(),true);
        //        data.Add("sc_number", number);
        //        data.Add("sc_cardnumber", cardnumber);
        //        data.Add("sc_mode", mode.ToString());
        //        data.Add("sc_cr_date", true);
        //        data.Add("sc_cr_by", Constr.currentuser);
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //    }

        //    return true;
        //}
        public bool updateCardStatus(string CardNo, string statu, SqlTransaction transaction = null)
        {
            //data.Clear();
            //data.Add("sc_cardnumber", CardNo, true);
            //data.Add("sc_crd_run_status", statu);
            //if (transaction != null)
            //{
            //    return update(transaction);
            //}
            //else
            //    return update();
            return false;        
        }

        public bool updateCardStatus(string CardNo)
        {
            int count = oracle.OracleDb.ExecuteNonQuery("UPDATE cardnumber SET SC_CRD_RUN_STATUS=0 WHERE SC_NUMBER='" + CardNo + "'", Constr.constr);
            if (count > 0)
            {
               return true;
            }
            else
            {
                return false;
            }
        }


        public bool numberstatus(string number)
        {
            bool flag = false;
            string query = "select count(SC_NUMBER) from cardnumber where sc_number ='" + number + "'";
            int count=Convert.ToInt32( oracle.OracleDb.get_String(query, Constr.constr) );
            if(count>0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }
        public bool CheckCard(string SC_CARDNUMBER)
        {
            bool flag = false;
            string query = "select count(SC_CARDNUMBER) from cardnumber where SC_CARDNUMBER ='" + SC_CARDNUMBER + "'";
            int count = Convert.ToInt32(oracle.OracleDb.get_String(query, Constr.constr));
            if (count > 0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }

        public DataSet getGridData(string Number)
        {
            string Query = "";
            if (Number.Length > 0)
            {
                Query = "Select sc_number,sc_cardnumber,sc_status,MODENAME md_name,SC_CRD_RUN_STATUS from cardnumber join modegroup on sc_mode=MODECODE where sc_number like '%"+ Number + "%' order by SC_NUMBER";
            }
            else
            {
                Query = "Select sc_number,sc_cardnumber,sc_status,MODENAME md_name,SC_CRD_RUN_STATUS from cardnumber join modegroup on sc_mode=MODECODE order by SC_NUMBER";
            }
            return OracleDb.get_Dataset(Query, Constr.constr);
        }

        public DataSet getGridDataCategory()
        {
            return get_data_set("Select sc_number,sc_cardnumber,sc_status,Name from cardnumber join Cane_type on sc_mode=Code ");
        }

        public DataRow getCartDetail(string CardNumber)
        {
            string Query = "Select sc_number, sc_cardnumber, sc_mode from cardnumber where sc_number ='"+ CardNumber + "' ";
            return OracleDb.get_DataRow(Query, Constr.constr);
        }

        public int cardnumberinsert(string number,string cardnum,int mode)
        {
            string query= "insert into cardnumber(SC_NUMBER,  SC_CARDNUMBER,  SC_STATUS,  SC_CRD_RUN_STATUS,  SC_CR_DATE,  SC_MODE)values('" + number + "','"+ cardnum + "',1,0,getdate(),'"+ mode + "')";
          int data= oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            return Convert.ToInt32(data);
        }
        public int UpdateCard(string number, string cardnum, int mode)
        {
            string query = "update cardnumber set   SC_MODE='"+ mode + "',SC_CARDNUMBER='"+cardnum+"' where sc_number='" + number+ "' ";
            int data = oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            return Convert.ToInt32(data);
        }

        public bool DeleteData(string code)
        {
            string query = "Delete from cardnumber where sc_number='"+ code + "'";
            int nore= oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            if (nore > 0)
                return true;
            else
                return false;
        }

        public string GetCardMode(string CardCode)
        {
            return oracle.OracleDb.get_String("Select sc_mode from CardNumber where sc_cardnumber='"+CardCode+ "'",Constr.constr);
        }
        public string GetCardModebyCardNumber(string CardCode)
        {
            return oracle.OracleDb.get_String("Select sc_mode from CardNumber where sc_number='" + CardCode + "'", Constr.constr);
        }


        public string GetCardCategory(string CardCode)
        {
            return get_text_data("Select Name from CardNumber join Cane_type on Code=sc_mode where sc_cardnumber=@CrdCode", Parameter("CrdCode", CardCode));
        }

        public string GetCardNo(string CardCode)
        {
            return oracle.OracleDb.get_String("Select sc_number from CardNumber where sc_cardnumber='"+CardCode + "'", Constr.constr);
        }
    }
}
