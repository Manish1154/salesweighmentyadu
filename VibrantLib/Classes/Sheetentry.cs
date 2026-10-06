using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using sql_san;
using System.Data.SqlClient;
using System.Data;
using Microsoft.ApplicationBlocks.Data;

namespace VibrantLib.Classes
{
public class Sheetentry:comman.Comman
    {
        public Sheetentry()
        {
            TableName = "sheet";
        }


        public DataRow selectSheetEntryById(string ShSoTy,string SheetNo)
        {
            string sql = "SELECT sheet_report_date,sheet_village,sheet_sowing_type,sheet_no,v_name,so_name,Z_NAME,Div_Name,c_name,CR_NAME,sheet_discription,sheet_Type from view_sheet_grid where sheet_sowing_type=@ShSoTy  and sheet_no=@SheetNo ";

            return get_data_row(sql, Parameter("@ShSoTy", "%" + ShSoTy.Trim() + "%"), Parameter("@SheetNo", "%" + SheetNo.Trim() + "%"));
        }
        public DataSet selectSheetEntryAll(string ShSoTy, string SheetNo, string SoName, string ZName, string DiviName, string CName, string CrName, string Description, string SheetType)
        {
            string query = "SELECT sheet_sowing_type,sheet_no,sheet_report_date,v_name,so_name,Z_NAME,Div_Name,c_name,CR_NAME,sheet_discription,sheet_Type from view_sheet_grid where isnull(sheet_sowing_type,'') like @ShSoTy and isnull(sheet_no,'') like @SheetNo and isnull(so_name,'') like @SoName and isnull(Z_NAME,'') like @ZName and isnull(Div_Name,'') like @DiviName and Isnull(c_name,'') like @CName and Isnull(CR_NAME,'') like @CrName and Isnull(sheet_discription,'') like @Description and Isnull(sheet_Type,'') like @SheetType";
            return get_data_set(query, Parameter("@ShSoTy", "%" + ShSoTy.Trim() + "%"), Parameter("@SheetNo", "%" + SheetNo.Trim() + "%"), Parameter("@SoName", "%" + SoName.Trim() + "%"), Parameter("@ZName", "%" + ZName.Trim() + "%"), Parameter("@DiviName", "%" + DiviName.Trim() + "%"), Parameter("@CName", "%" + CName.Trim() + "%"), Parameter("@CrName", "%" + CrName.Trim() + "%"), Parameter("@Description", "%" + Description.Trim() + "%"), Parameter("@SheetType", "%" + SheetType.Trim() + "%"));
        }

        public void start(string sowingtype, string sheetno, string SheetType, string reportingdate, string vill, string society, string zone, string division, string centre, string circle)
        {
            data.Clear();
            data.Add("sheet_sowing_type",sowingtype,true);
            data.Add("sheet_no",sheetno,true);
            data.Add("sheet_Type",SheetType,true);
            DateTime dt = DateTime.ParseExact(reportingdate, "dd/MM/yyyy", null);
            data.Add("sheet_report_date",dt.ToString("MM/dd/yyyy"));
            data.Add("sheet_village",vill);
            data.Add("sheet_society",society);
            data.Add("sheet_zone",zone);
            data.Add("sheet_division",division);
            data.Add("sheet_centre",centre);
            data.Add("sheet_circle",circle);
            data.Add("sheet_cr_by", Constr.currentuser);
        }
        public void delete(string sowingtype, string sheetno, string SheetType)
        {
            data.Clear();
            data.Add("sheet_sowing_type", sowingtype, true);
            data.Add("sheet_no", sheetno, true);
            data.Add("Sheet_Type", SheetType, true);
            
        }

        public System.Data.DataRow get_single_record(string showingtype, string sheetno)
        {
            return get_data_row(@"select [sheet_report_date],[sheet_village] from sheet where isNull(sheet_sowing_type,'')=@sowingtype and sheet_no=@sheetno ", Parameter("sowingtype", showingtype), Parameter("sheetno", sheetno));
        }
        public System.Data.DataRow get_single_record( string sheetno,string SheetType,string sowingtype)
        {
            return get_data_row(@"select [sheet_report_date],[sheet_village],[sheet_sowing_type] from sheet where isNull(sheet_sowing_type,'')=@sowingtype and sheet_no=@sheetno  and Sheet_Type=@SheetType ", Parameter("sowingtype", sowingtype), Parameter("sheetno", sheetno), Parameter("SheetType", SheetType));
        }
        public System.Data.DataRow get_single_record(string sheetno)
        {
            return get_data_row(@"select [sheet_report_date],[sheet_sowing_type],[sheet_village] from sheet where sheet_no=@sheetno ", Parameter("sheetno", sheetno));
        }

        public int get_page_count(string pageno)
        {
            return Convert.ToInt32(get_text_data("select isnull(count(sheet_id),0) from sheet where sheet_no=@sheet",Parameter("sheet",pageno)));
        }
    }
}
