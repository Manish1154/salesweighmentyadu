using System;  
using System.Collections.Generic;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
using System.Data.SqlClient;  
using System.Data;  

namespace VibrantLib.Classes.Activity
{
public class ProNotes:comman.Comman   
        

    {
        public ProNotes()
        {
           
        }
        public void start(string docno,string date, string season,string clerk,string supvill,string supgrow,string supsociety,string supmode,string supcentre,string rcvvill,string rcvgrow,string rcvsociety,string rcvmode,string rcvcentre,string qty,string  amount,string rate,string supamt,string truck,string gpno,string monrcno,string advance,string oper)
        {
              data.Clear();  
              data.Add("PR_DOCNO", docno,true);  
              data.Add("PR_DATE", date);  
              data.Add("PR_SEASON",season );  
              data.Add("PR_CLERK",clerk );  
              data.Add("PR_SUP_VILL",supvill);  
              data.Add("PR_SUP_GROW",supgrow);  
              data.Add("Pr_SUP_Society",supsociety);  
              data.Add("Pr_SUP_Mode",supmode );  
              data.Add("Pr_Sup_Centre", supcentre);  
              data.Add("PR_RCV_VILL",rcvvill);  
              data.Add("PR_RCV_GROW",rcvgrow );  
              data.Add("Pr_RCV_Society", rcvsociety);  
              data.Add("Pr_RCV_Mode",rcvmode );  
              data.Add("Pr_RCV_Centre",rcvcentre);  
              data.Add("PR_QTY", qty);  
              data.Add("PR_AMOUNT",amount);  
              data.Add("PR_PURRATE", rate);  
              data.Add("PR_SUP_AMT",supamt);  
              data.Add("PR_TRUCK",truck );  
              data.Add("PR_GPNO", gpno);  
              data.Add("PR_MON_RCPT_NO",monrcno );  
              data.Add("pr_advance",advance );  
              data.Add("PR_OPER",oper);  
        }
        public void start(string docno)
        {
            data.Clear();  
            data.Add("PR_DOCNO", docno, true);  
           
        }
        //public DataSet selectPronotes(string  DocNo)
        //{
        //    string query = "Select PR_DOCNO,PR_DATE,PR_SEASON,PR_CLERK,PR_SUP_VILL,PR_SUP_GROW,Pr_SUP_Society,Pr_SUP_Mode,Pr_Sup_Centre,PR_RCV_VILL,PR_RCV_GROW,Pr_RCV_Society,Pr_RCV_Mode,Pr_RCV_Centre,PR_QTY,PR_AMOUNT,PR_PURRATE,PR_SUP_AMT,PR_TRUCK,PR_GPNO,PR_MON_RCPT_NO,pr_advance,PR_OPER from PRO_NOTES where PR_DOCNO like @docno";  
        //    return get_data_set( query, new SqlParameter("docno", "%" + DocNo + "%"));  
        //}
        public DataRow selectProNotesById(string No)
        {
            string  query="Select * from PRO_NOTES where PR_DOCNO='"+No+"'";  
            return get_data_row( query);  
        }
    }
}
