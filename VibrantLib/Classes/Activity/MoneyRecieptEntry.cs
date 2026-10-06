using System;  
using System.Collections.Generic;  
using System.Linq;  
using System.Text;  
using System.Data;  
using System.Configuration;  
using System.Web;  

using Microsoft.ApplicationBlocks.Data;  
using System.Data.SqlClient;  


namespace VibrantLib.Classes.Activity
{
public class MoneyRecieptEntry:comman.Comman
    {

       public MoneyRecieptEntry()
        {

        }
        public void AddMoneyReciept(string MR_DOCNO, string MR_DATE, string MR_VILL, string MR_GROW, string MR_VAR, string MR_QTY, string MR_AMT, string MR_REMARK, string MR_SEASON, bool MR_CANCEL, string MR_CANCEL_DT, string MR_Soc,string MR_Center, string MR_SO)
        {
           execute_non_query( "Insert into Mon_Rcpt(MR_DOCNO, MR_DATE, MR_VILL,MR_GROW, MR_VAR,MR_QTY ,MR_AMT,MR_REMARK,MR_SEASON,MR_CANCEL,MR_CANCEL_DT,MR_Soc,MR_Center,MR_SO) values('" + MR_DOCNO + "','" + MR_DATE + "','" + MR_VILL + "','" + MR_GROW + "','" + MR_VAR + "','" + MR_QTY + "','" + MR_AMT + "','" + MR_REMARK + "','" + MR_SEASON + "','" + MR_CANCEL + "','" + MR_CANCEL_DT + "','"+MR_Soc+"','"+MR_Center+"','"+MR_SO+"')");  
        }

        public void UpdateMoneyReciept(string MR_DOCNO, string MR_DATE, string MR_VILL, string MR_GROW, string MR_VAR, string MR_QTY, string MR_AMT, string MR_REMARK, string MR_SEASON, bool MR_CANCEL, string MR_CANCEL_DT, string MR_Soc, string MR_Center, string MR_SO)
        {
           execute_non_query( "Update Mon_Rcpt  set MR_DATE='" + MR_DATE + "', MR_VILL='" + MR_VILL + "',MR_GROW='" + MR_GROW + "' ,MR_VAR='" + MR_VAR + "',MR_QTY='" + MR_QTY + "', MR_AMT='" + MR_AMT + "',MR_REMARK='" + MR_REMARK + "',MR_SEASON='" + MR_SEASON + "',MR_CANCEL='" + MR_CANCEL + "',MR_CANCEL_DT='" + MR_CANCEL_DT + "',MR_Soc='" + MR_Soc + "',MR_Center='"+MR_Center+"',MR_SO='"+MR_SO+"' where MR_DOCNO='" + MR_DOCNO + "'");  
        }
        public void DeleteMoneyReciept(string MR_DOCNO)
        {
           execute_non_query( "Delete From Mon_Rcpt where MR_DOCNO='" + MR_DOCNO + "'");  
        }
        public DataRow selectMoneyRecieptById(string MR_DOCNO)
        {
            string sql = "select *  from Mon_Rcpt  where MR_DOCNO='" + MR_DOCNO + "'";  

            return get_data_row( sql);  
        }
        public DataSet selectMoneyReciepAll(string MR_DOCNO, string MR_VILL, string MR_GROW)
        {
            string sql = "select MR_DOCNO,MR_DATE,MR_VILL,MR_GROW,MR_VAR,MR_QTY,MR_AMT,MR_REMARK,MR_SEASON,MR_CANCEL,MR_CANCEL_DT from   Mon_Rcpt  where 1=1";  
            if (!string.IsNullOrEmpty(MR_DOCNO))
            {
                sql = sql + "and MR_DOCNO like '" + MR_DOCNO + "%'";  
            }
            if (!string.IsNullOrEmpty(MR_VILL))
            {
                sql = sql + "and  MR_VILL like '" + MR_VILL + "%'";  
            }
            if (!string.IsNullOrEmpty(MR_GROW))
            {
                sql = sql + "and MR_GROW like '" + MR_GROW + "%'";  
            }

          
            return get_data_set( sql);  
        }

    }
}
