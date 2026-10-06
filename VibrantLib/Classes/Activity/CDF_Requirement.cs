using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
   public class CDF_Requirement: comman.Comman
    {
        public CDF_Requirement()
       {
           TableName = "CDF_Req";
       }
        public void start(string CentreCode,
                        string SocCode,                      
                        DateTime Date,
                        string CalNo,
                        string SheetNo,
                        string SerialNo,
                        string ERIndentQty,
                        string GRIndentQty,
                        string RRIndentQty,
                        string EPIndentQty,
                        string GPIndentQty,
                        string RPIndentQty
                        
                       )
        {
            data.Clear();
            data.Add("Cr_CentreCode", CentreCode,true);
            data.Add("Cr_SocCode", SocCode);           
            if (Date != new DateTime())
                data.Add("Cr_Date", Date.Month + "/" + Date.Day + "/" + Date.Year, true);
            data.Add("Cr_CalNo", CalNo);
            data.Add("Cr_SheetNo", SheetNo);
            data.Add("Cr_SerialNo", SerialNo);
            data.Add("Cr_ERIndentQty", (ERIndentQty.Length == 0 ? "0" : ERIndentQty));
            data.Add("Cr_GRIndentQty", (GRIndentQty.Length == 0 ? "0" : GRIndentQty));
            data.Add("Cr_RRIndentQty", (RRIndentQty.Length == 0 ? "0" : RRIndentQty));
            data.Add("Cr_EPIndentQty", (EPIndentQty.Length == 0 ? "0" : EPIndentQty));
            data.Add("Cr_GPIndentQty", (GPIndentQty.Length == 0 ? "0" : GPIndentQty));
            data.Add("Cr_RPIndentQty", (RPIndentQty.Length == 0 ? "0" : RPIndentQty));
           
           
        }
        public void start(string CentreCode,
                        string SocCode,                        
                        DateTime Date,
                        string CalNo,
                        string SheetNo,
                        string SerialNo,
                        string ERIndentQty,
                        string GRIndentQty,
                        string RRIndentQty,
                        string EPIndentQty,
                        string GPIndentQty,
                        string RPIndentQty,                                               
                        bool   Update)
        {
            data.Clear();
            data.Add("Cr_CentreCode", CentreCode, true);
            data.Add("Cr_SocCode", SocCode);         
            data.Add("Cr_Date", Date.Month + "/" + Date.Day + "/" + Date.Year, true);
            data.Add("Cr_CalNo", CalNo);
            data.Add("Cr_SheetNo", SheetNo,true);
            data.Add("Cr_SerialNo", SerialNo);
            data.Add("Cr_ERIndentQty", (ERIndentQty.Length == 0 ? "0" : ERIndentQty));
            data.Add("Cr_GRIndentQty", (GRIndentQty.Length == 0 ? "0" : GRIndentQty));
            data.Add("Cr_RRIndentQty", (RRIndentQty.Length == 0 ? "0" : RRIndentQty));
            data.Add("Cr_EPIndentQty", (EPIndentQty.Length == 0 ? "0" : EPIndentQty));
            data.Add("Cr_GPIndentQty", (GPIndentQty.Length == 0 ? "0" : GPIndentQty));
            data.Add("Cr_RPIndentQty", (RPIndentQty.Length == 0 ? "0" : RPIndentQty));                   

        }
        public void start(string CentreCode)
        {
            data.Clear();
            data.Add("Cr_CentreCode", CentreCode, true);            
        }

        public DataRow get_single_record(string code, DateTime date, string SheetNo,string calno)
        {
            string query = "Select cr_CentreCode, cr_SocCode,CONVERT(nvarchar,cr_Date,103) cr_Date, cr_CalNo, cr_SheetNo, cr_SerialNo, cr_ERIndentQty, cr_GRIndentQty, cr_RRIndentQty, cr_EPIndentQty, cr_GPIndentQty, cr_RPIndentQty, cr_ERIssuedQty, cr_GRIssuedQty, cr_RRIssuedQty, cr_EPIssuedQty, cr_GPIssuedQty, cr_RPIssuedQty, cr_IssuedNoCarts, cr_IssuedNoTrolly from CDF_Req where cr_CalNo=@calno and cr_CentreCode=@code and cr_SheetNo=@sheetno and CONVERT(nvarchar,cr_Date,103)=@date";
            return get_data_row(query, Parameter("@calno", calno), Parameter("@code", code), Parameter("@sheetno", SheetNo), Parameter("@date", (date.Day.ToString().Length == 1 ? "0" + date.Day.ToString() : date.Day.ToString()) + "/" + (date.Month.ToString().Length == 1 ? "0" + date.Month.ToString() : date.Month.ToString()) + "/" + date.Year));
        }


        public DataRow CheckCentre(string code,DateTime date,string SheetNo)
        {
            string query = "Select * from CDF_Req where cr_CentreCode=@code and cr_SheetNo=@sheetno and CONVERT(nvarchar,cr_Date,103)=@date";
            return get_data_row(query, Parameter("@code", code), Parameter("@sheetno", SheetNo), Parameter("@date", (date.Day.ToString().Length == 1 ? "0" + date.Day.ToString() : date.Day.ToString()) + "/" + (date.Month.ToString().Length == 1 ? "0" + date.Month.ToString() : date.Month.ToString()) + "/" + date.Year));
        }

        public string getSerialNo(DateTime date)
        {
            string Result="";
            Result = get_text_data("Select cr_SerialNo from CDF_Req where convert(nvarchar,cr_Date,103)=@code", Parameter("@code", (date.Day.ToString().Length == 1 ? "0" + date.Day.ToString() : date.Day.ToString()) + "/" + (date.Month.ToString().Length == 1 ? "0" + date.Month.ToString() : date.Month.ToString()) + "/" + date.Year));
            if (Result.Length < 1)
            {
                Result = get_text_data("Select COUNT(distinct convert(nvarchar,cr_Date,103))+1 CountData from CDF_Req");
            }
            return Result;
        }

        public string getSheetNo(DateTime Date)
        {
            string Result = "";
            Result = get_text_data("Select ISNULL(MAX(cr_SheetNo),0)+1 SheetNo from CDF_Req where convert(nvarchar,cr_Date,103)=@code", Parameter("@code", (Date.Day.ToString().Length == 1 ? "0" + Date.Day.ToString() : Date.Day.ToString()) + "/" + (Date.Month.ToString().Length == 1 ? "0" + Date.Month.ToString() : Date.Month.ToString()) + "/" + Date.Year));
            return Result;
        }
    }
}
