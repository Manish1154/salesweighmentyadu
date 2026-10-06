using sql_san;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Classes.Activity
{
   public class CardIssue:comman.Comman
    {
        public System.Data.DataRow getIndentData(string code)
        {
            return get_data_row("Select IS_VILL,v_name,IS_GROW,g_name,g_father,is_status,is_mode from ISSUED join  Village on IS_VILL=v_code join  Grower on g_vill=IS_VILL and g_code=IS_GROW and  IS_NO=@isno", Parameter("@isno", code));
        }

        public bool CheckInToken(string IndentNo)
        {
            bool check = false;
            string value = get_text_data("Select 1  from  Token where T_IndentNo=@Indentno", Parameter("@Indentno", IndentNo));
            if (value.Trim().Length > 0)
            {
                check = true;
            }
            return check;
        }

        public bool CheckInGross(string IndentNo)
        {
            bool check = false;
            string value = get_text_data("Select 1  from  Gross where G_IndentNo=@Indentno", Parameter("@Indentno", IndentNo));
            if (value.Trim().Length > 0)
            {
                check = true;
            }
            return check;
        }
        public bool CheckInMillPur(string IndentNo)
        {
            bool check = false;
            string value = get_text_data("Select 1  from  Mill_pur where M_IND_NO=@Indentno", Parameter("@Indentno", IndentNo));
            if (value.Trim().Length > 0)
            {
                check = true;
            }
            return check;
        }

        public bool UpdateCardInToken(string IndentNo, string Cardno)
        {
            bool status = false;
            string Billno = get_text_data("Select sc_number from  cardnumber where sc_cardnumber='"+Cardno+"'");
            string value = get_text_data("Select T_CardNo  from  Token where T_IndentNo=@Indentno", Parameter("@Indentno", IndentNo));                   
            bool isCardUpdate = execute_non_query("update cardnumber set sc_crd_run_status=0 ,sc_status=0 where sc_cardnumber=@cardno", Parameter("@cardno", value));
            bool isnewCardUpdate = execute_non_query("update cardnumber set sc_crd_run_status=1 ,sc_status=1 where sc_cardnumber=@cardno", Parameter("@cardno", Cardno));
            if (isCardUpdate && isnewCardUpdate)
            {
                bool isTokenUodate = execute_non_query("update Token set T_BillaNo=@bill,  T_CardNo=@cardno where T_IndentNo=@Indentno", Parameter("@cardno", Cardno), Parameter("@Indentno", IndentNo), Parameter("@bill", Billno));
                if (isTokenUodate)
                {
                    status = true;
                }
            }
            return status;
        }

        public bool UpdateCardInGross(string IndentNo, string Cardno)
        {
            bool status = false;
            string Billno = get_text_data("Select sc_number from  cardnumber where sc_cardnumber='" + Cardno + "'");
            string value = get_text_data("Select G_CardNo  from  Gross where G_IndentNo=@Indentno", Parameter("@Indentno", IndentNo));            
            bool isCardUpdate = execute_non_query("update cardnumber set sc_crd_run_status=0 ,sc_status=0 where sc_cardnumber=@cardno", Parameter("@cardno", value));
            bool isnewCardUpdate = execute_non_query("update cardnumber set sc_crd_run_status=1 ,sc_status=1 where sc_cardnumber=@cardno", Parameter("@cardno", Cardno));
            if (isCardUpdate && isnewCardUpdate)            
            {
                bool isTokenUodate = execute_non_query("update Gross set G_BillNo=@bill,  G_CardNo=@cardno where G_IndentNo=@Indentno", Parameter("@cardno", Cardno), Parameter("@Indentno", IndentNo), Parameter("@bill", Billno));
                if (isTokenUodate)
                {
                    status = true;
                }
            }
            return status;
        }

        public string getCardData(string cardnumber)
        {
            return get_text_data("Select sc_Mode from Cardnumber where sc_cardnumber=@code and sc_crd_run_status=0 ", Parameter("@code", cardnumber));
        }

        public System.Data.DataRow getChalan(string ChalanNo)
        {
            return get_data_row("Select c_code,c_name,ST_FLAG from St_Receipt join Centre on ST_CODE=c_code  where ST_NUMBER=@ChalanNo", Parameter("@ChalanNo", ChalanNo));
        }

        public bool CheckChalanInToken(string ChalanNo)
        {
            bool check = false;
            string value = get_text_data("Select 1 from TToken  where tt_challan_No=@ChalanNo", Parameter("@ChalanNo", ChalanNo));
            if (value.Trim().Length > 0)
            {
                check = true;
            }
            return check;
        }

        public bool CheckChalanInGross(string ChalanNo)
        {
            bool check = false;
            string value = get_text_data("Select 1 from TGross where tg_chalan_no=@ChalanNo", Parameter("@ChalanNo", ChalanNo));
            if (value.Trim().Length > 0)
            {
                check = true;
            }
            return check;
        }
        public bool CheckChalanInTTare(string ChalanNo)
        {
            bool check = false;
            string value = get_text_data("Select 1 from TTare where tt_chalanNo=@ChalanNo", Parameter("@ChalanNo", ChalanNo));
            if (value.Trim().Length > 0)
            {
                check = true;
            }
            return check;
        }

        //public bool UpdateChallanCardInToken(string challanNo, string cardnumber)
        //{
        //    bool opration = false;
        //    string Billno = get_text_data("Select sc_number from  cardnumber where sc_cardnumber='" + cardnumber + "'");
        //    //// using (SqlConnection connection = new SqlConnection(Constr.constr))
        //    {
        //        string value = get_text_data("Select tt_cardNo  from  TToken where TT_challan_no=@challanNo", Parameter("@challanNo", challanNo));
                
        //        OracleTransaction sqlTran = connectionpool.sqlpool[ConIndex] .BeginTransaction();
        //        try
        //        {
                    
        //            // SqlCommand // cmd = new SqlCommand();
                    
        //            string query= "update cardnumber set sc_crd_run_status=0 ,sc_status=0 where sc_cardnumber='" + value + "'";
        //            execute_non_query(sqlTran, query);
                    
        //            query = "update cardnumber set sc_crd_run_status=1 ,sc_status=1 where sc_cardnumber='" + cardnumber + "'";
        //            execute_non_query(sqlTran, query);
        //            //// cmd = new SqlCommand();
        //            //// cmd.Connection = connection;
        //            //// cmd.Transaction = sqlTran;
        //            query = "update TToken set tt_billaNo='"+Billno+"',  tt_cardNo='" + cardnumber + "' where TT_challan_no='" + challanNo + "'";
        //            execute_non_query(sqlTran, query);
        //            sqlTran.Commit();
        //            opration = true;
        //        }
        //        catch
        //        {
        //            sqlTran.Rollback();
        //            opration = false;
        //        }
        //    }
        //    return opration;
        //}

        //public bool UpdateChallanCardInGross(string challanNo, string cardnumber)
        //{
        //    bool opration = false;
        //    string Billno = get_text_data("Select sc_number from  cardnumber where sc_cardnumber='"+cardnumber+"'");
        //    //// using (SqlConnection connection = new SqlConnection(Constr.constr))
        //    {
        //        string value = get_text_data("Select tg_CardNo  from  TGross where tg_chalan_no=@challanNo", Parameter("@challanNo", challanNo));
        //        ////connection.Open();
        //        OracleTransaction sqlTran = connectionpool.sqlpool[ConIndex].BeginTransaction();
        //        try
        //        {                 
        //            //// SqlCommand // cmd = new SqlCommand();
        //            //// cmd.Connection = connection;
        //            //// cmd.Transaction = sqlTran;
        //            string query= "update cardnumber set sc_crd_run_status=0 ,sc_status=0 where sc_cardnumber='" + value + "'";
        //            execute_non_query(sqlTran, query);
        //            //// cmd = new SqlCommand();
        //            //// cmd.Connection = connection;
        //            //// cmd.Transaction = sqlTran;
        //           query= "update cardnumber set sc_crd_run_status=1 ,sc_status=1 where sc_cardnumber='" + cardnumber + "'";
        //           execute_non_query(sqlTran, query);
        //            //// cmd = new SqlCommand();
        //            //// cmd.Connection = connection;
        //            //// cmd.Transaction = sqlTran;
        //            query = "update TGross set tg_billno='"+Billno+"',  tg_CardNo='" + cardnumber + "' where tg_chalan_no='" + challanNo + "'";
        //            execute_non_query(sqlTran, query);
        //            sqlTran.Commit();
        //            opration = true;
        //        }
        //        catch
        //        {
        //            sqlTran.Rollback();
        //            opration = false;
        //        }
        //    }
        //    return opration;            
        //}

        public bool getTaged(string ind)
        {
            string data = get_text_data("select is_tag from Issued where IS_NO=@Ind", Parameter("@Ind", ind));
            bool istag = false;
            if (data == "1")
            {
                istag = true;
            }
            return istag;
        }
    }
}
