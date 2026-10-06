using Microsoft.ApplicationBlocks.Data;  
using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using System.Data.SqlClient;  
using VibrantLib.Classes.comman;  

namespace VibrantLib.Classes.Activity
{
public class ItemIssueToGrowerEntry:comman.Comman
    {


        public ItemIssueToGrowerEntry()
        {

        }
        public DataRow selectItemIssuebyId(string II_DOCNO)
        {
            string query = "Select * From ITEM_ISSUE where II_DOCNO=" + II_DOCNO + "";  
            return get_data_row( query);  
        }
        public void Start(string II_DOCNO, DateTime II_DATE, string II_VILL, string II_Item, string II_GROW, string II_PLOT_VILL, string II_PLOT_ID, string II_PLOT_DESC, string II_PLOT_AREA, string II_SUB_TYPE, string II_SUBSIDY, string ii_zone, string II_QTY, string II_AMOUNT, string II_SALEAMOUNT, string II_Rec_Amt)
        {
            data.Add("II_DOCNO", II_DOCNO, true);  
            data.Add("II_DATE", II_DATE.ToString("MM/dd/yyyy"));  
            data.Add("II_VILL", II_VILL);  
            data.Add("II_Item", II_Item);  
            data.Add("II_GROW", II_GROW);  
            data.Add("II_PLOT_VILL", II_PLOT_VILL);  
            data.Add("II_PLOT_ID", II_PLOT_ID);  
            data.Add("II_PLOT_DESC", II_PLOT_DESC);  
            data.Add("II_PLOT_AREA", II_PLOT_AREA);  
            data.Add("II_SUB_TYPE", II_SUB_TYPE);  
            data.Add("II_SUBSIDY", II_SUBSIDY);  
            data.Add("ii_zone", ii_zone);  
            data.Add("II_QTY", II_QTY);  
            data.Add("II_AMOUNT", II_AMOUNT);  
            data.Add("II_SALEAMOUNT", II_SALEAMOUNT);  
            data.Add("II_Rec_Amt", II_Rec_Amt);  

        }

        public DataSet selectItemDetailAll(string II_PLOT_VILL, string VillCode, string VillName)
        {
            string sql = "Select ITEM_ISSUE.II_DOCNO,ITEM_ISSUE.II_DATE,ITEM_ISSUE.II_PLOT_VILL,ITEM_ISSUE.II_PLOT_AREA ,ITEM_ISSUE.II_SUB_TYPE, ITEM_ISSUE.II_AMOUNT,ITEM_ISSUE.II_SALEAMOUNT,ITEM_ISSUE.II_QTY,Village.v_name from ITEM_ISSUE inner join  Village  on ITEM_ISSUE.II_PLOT_VILL=Village.v_code   where 1=1";  
            if (!string.IsNullOrEmpty(II_PLOT_VILL))
            {
                sql = sql + "and II_PLOT_VILL like '" + II_PLOT_VILL + "%'";  
            }
            if (!string.IsNullOrEmpty(VillCode))
            {
                sql = sql + "and  II_PLOT_VILL like '" + VillCode + "%'";  
            }
            if (!string.IsNullOrEmpty(VillName))
            {
                sql = sql + "and v_name like '" + VillName + "%'";  
            }

            return get_data_set( sql);  
            
        }
        public void deleteby(string II_DOCNO)
        {
            data.Add("II_DOCNO", II_DOCNO, true);  
          

        }

    }
}
