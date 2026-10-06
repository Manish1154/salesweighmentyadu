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
public class Planting : comman.Comman
    {

    public DataRow selectPlantingById(string VillCode, string Plot)
        {
            string sql = "select *  from Planting  where VillCode='" + VillCode + "' and Plot='" + Plot + "'";  

            return get_data_row( sql);  
        }
        public DataSet selectPlantingAll(string SoType, string SheetNo,string LineNo )
        {
            string sql = "";
            sql = "SELECT pl_Crop,Cr_Name,pl_Variety,vr_name,pl_grower,g_name,g_father,pl_villCode,v_name,pl_Area,pl_seed_source,pl_Sheed_no,pl_date,pl_LineNo,pl_MobNo,pl_SowingType,Pl_ID from View_Planting where pl_SowingType='" + SoType + "' and pl_Sheed_no='" + SheetNo + "' and pl_LineNo='"+LineNo
            +"'";  

            return get_data_set( sql);  
        }
        public DataSet selectPlantingAll()
        {
            string sql = "";
            sql = "SELECT pl_Crop,Cr_Name,pl_Variety,vr_name,pl_grower,g_name,g_father,pl_villCode,v_name,pl_Area,pl_seed_source,pl_Sheed_no,pl_date,pl_LineNo,pl_MobNo,pl_SowingType,Pl_ID from View_Planting ";

            return get_data_set( sql);
        }

        public DataSet getAllPlanting()
        {
            string sql = "";
            sql = "SELECT * from View_Planting ";

            return get_data_set( sql);
        }
        public void Start(string SowintType, string SheetNo, string LineNo, string VillCode, string GrowerCode, string Variety, string SeedSo, string PlArea,string Crop,DateTime Date,string MobNo,string SowingMethod )
        {
            data.Clear();
            data.Add("pl_SowingType", SowintType);
            data.Add("pl_Sheet_no", SheetNo);
            data.Add("pl_LineNo", LineNo);
            data.Add("pl_villCode", VillCode);
            data.Add("pl_grower", GrowerCode);
            data.Add("pl_Variety", Variety);
            data.Add("pl_seed_source", SeedSo);
            data.Add("pl_Area", PlArea);
            data.Add("pl_Crop", Crop);
            data.Add("pl_SowingMat", SowingMethod);
            data.Add("pl_date", Date.ToString("MM/dd/yyyy"));
            data.Add("pl_MobNo", MobNo);
            data.Add("pl_Cr_by",Constr.currentuser);
        }
        public void Start(string plid)
        {
            data.Clear();
            data.Add("pl_id", plid,true);           
        }

        public void Start(string SowintType, string SheetNo, string LineNo, string VillCode, string GrowerCode, string Variety, string SeedSo, string PlArea, string Crop, DateTime Date, string MobNo,string PlID,string SowingMethod)
        {
            data.Clear();
            data.Add("pl_Id",PlID,true);
            data.Add("pl_SowingType", SowintType);
            data.Add("pl_Sheet_no", SheetNo);
            data.Add("pl_LineNo", LineNo);
            data.Add("pl_villCode", VillCode);
            data.Add("pl_grower", GrowerCode);
            data.Add("pl_Variety", Variety);
            data.Add("pl_seed_source", SeedSo);
            data.Add("pl_Area", PlArea);
            data.Add("pl_Crop", Crop);
            data.Add("pl_SowingMat", SowingMethod);
            data.Add("pl_date", Date.ToString("MM/dd/yyyy"));
            data.Add("pl_MobNo", MobNo);
            data.Add("pl_UP_by",Constr.currentuser);
            data.Add("pl_UP_Date", true);
        }

        public void deleteby(string PlID)
        {
            data.Clear();
            data.Add("pl_id", PlID, true);  
        }

        public bool ChekSheetNo(string SheetNo ,string SowingType)
        {
            bool a = true;
            string sql = get_text_data("select sheet_no from Sheet where sheet_sowing_type=@SowType  and sheet_no=@sheetno", Parameter("SowType", SowingType), Parameter("sheetno", SheetNo));
            if(sql.Length>0)
            {
                a = false;
            }
            return a;
        }
        public DataSet getAllPlantingBySheetNo(string SowType,string SheetNO,string LineNo,string VillCode,string GCode)
        {
            StringBuilder strb = new StringBuilder();
            strb.Append("SELECT * from View_Planting where [Showing Type]='"+SowType+"'");
            if(SheetNO.Length>0)
            {
                strb.Append("  and [sheet no]=" + SheetNO + " ");
            }
            if(LineNo.Length>0)
            {
                strb.Append("  and [Line No]=" + LineNo + " ");
            }
            if(VillCode.Length>0)
            {
                strb.Append("  and [Village Code]=" + VillCode + " ");
            }
            if(GCode.Length>0)
            {
                strb.Append("  and [Grower Code]=" + GCode + "");
            }
            return get_data_set( strb.ToString());
        }

        public bool lineNo(string PLID,string LineNo)
        {
            bool No = true;
            string sql = get_text_data("select pl_LineNo from Planting where pl_id=@PLID ", Parameter("PLID", PLID));
            if (sql.Length > 0)
            {
                if(sql==LineNo)
                {
                    No = false;
                }
            }
            return No;
        }

        public bool CheckSheetLineNo(string SowingType,string SheetNo,string LineNo)
        {
            bool No = true;
            string sql = get_text_data("select pl_LineNo from Planting where pl_SowingType=@SowType  and pl_Sheet_no=@sheetno and pl_LineNo=@LineNo", Parameter("SowType", SowingType), Parameter("sheetno", SheetNo), Parameter("LineNo", LineNo));
            if (sql.Length > 0)
            {
                No = false;
            }
            return No;
        }

        public DataRow getCircleDiviByVillCode(string Code)
        {
            string sql = "";
            sql = "SELECT Village.v_code, Village.v_name, Village.v_circle, CIRCLE.CR_NAME, Village.V_DivisionCode, Division.Div_Name FROM Village LEFT OUTER JOIN Division ON Village.V_DivisionCode = Division.Div_Code LEFT OUTER JOIN CIRCLE ON Village.v_circle = CIRCLE.CR_CODE where Village.v_code=@code";            
            return get_data_row(sql, Parameter("@code", Code));  
        }

        public string get_new_lineno(string sheetno,string SowingType)
        {
            string sql = "select isnull(MAX(pl_lineno)+1,1) from Planting where pl_SowingType=@sowtype and pl_Sheet_no=@sheetno";
            return get_text_data(sql, Parameter("sowtype", SowingType), Parameter("sheetno", sheetno));
        }
    }
}
