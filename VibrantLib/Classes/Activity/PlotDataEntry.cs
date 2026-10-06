using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;
using VibrantLib.Model;

namespace VibrantLib.Classes.Activity
{
    public class PlotDataEntry : Comman
    {
        public PlotDataEntry()
        {
            TableName = "Gashti";
        }

        public void start(string SurveyorID, string PlantID, string PlotVillCode, string VillCode, string PlotVillSerial, string GrowerCode, string PlotSerial, string RegNo, string PlotName, string GastiPage, string ShowingDate, string CropCode, string East, string West, string North, string South, string Area, string VarietyCode, string TagUntag, string Percent)
        {

            data.Clear();
            data.Add("gh_no", PlotVillSerial);
            data.Add("gh_srno", PlotSerial);
            data.Add("gh_vill", VillCode);
            data.Add("gh_grow", GrowerCode);
            data.Add("gh_east", East);
            data.Add("gh_west", West);
            data.Add("gh_north", North);
            data.Add("gh_south", South);
            data.Add("gh_vrcd", VarietyCode);
            data.Add("gh_area", Area);
            data.Add("gh_plvill", PlotVillCode);
            data.Add("gh_PageNo", GastiPage);
            data.Add("gh_PERCENT", Percent);
            data.Add("gh_manual_entry", get_text_data("select isnull(max(gh_manual_entry),0)+1 from Gashti"));
            data.Add("gh_tag", TagUntag);
            data.Add("gh_pl_rt", PlantID);
            DateTime dt = DateTime.ParseExact(ShowingDate, "dd/MM/yyyy", null);
            data.Add("gh_cropcd", CropCode);
            data.Add("gh_pl_dt", dt.ToString("MM/dd/yyyy"));
            data.Add("gh_RegNo", RegNo);
            data.Add("gh_sup_cd", SurveyorID);
            data.Add("gh_PlotName", PlotName);
            data.Add("Cr_by", Constr.currentuser);
            data.Add("Cr_Date", true);
            data.Add("gh_ent_date", Constr.getDateTime().ToString("MM/dd/yyyy"));
            data.Add("Up_by", Constr.currentuser);
            data.Add("up_Date", true);
        }
        public void start(string SurveyorID, string PlantID, string PlotVillCode, string VillCode, string PlotVillSerial, string GrowerCode, string PlotSerial, string RegNo, string PlotName, string GastiPage, string ShowingDate, string CropCode, string East, string West, string North, string South, string Area, string VarietyCode, string TagUntag, string Percent, string id, string m_opr, string gh_lock, string entdate, string soil, string irrigation, string disease, string plottype, string mopserial)
        {

            data.Clear();
            data.Add("gh_no", PlotVillSerial);
            data.Add("gh_srno", PlotSerial);
            data.Add("gh_vill", VillCode);
            data.Add("gh_grow", GrowerCode);
            data.Add("gh_east", East);
            data.Add("gh_west", West);
            data.Add("gh_north", North);
            data.Add("gh_south", South);
            data.Add("gh_vrcd", VarietyCode);
            data.Add("gh_area", Area);
            data.Add("gh_plvill", PlotVillCode);
            data.Add("gh_PageNo", GastiPage);
            data.Add("gh_PERCENT", Percent);
            data.Add("gh_tag", TagUntag);
            data.Add("gh_pl_rt", PlantID);
            DateTime dt = DateTime.ParseExact(ShowingDate, "dd/MM/yyyy", null);
            data.Add("gh_cropcd", CropCode);
            data.Add("gh_pl_dt", dt.ToString("MM/dd/yyyy"));
            data.Add("gh_RegNo", RegNo);
            data.Add("gh_sup_cd", SurveyorID);
            data.Add("gh_PlotName", PlotName);
            string lat1, lat2, lat3, lat4, lang1, lang2, lang3, lang4;
            get_lat_langs(id, out lat1, out lat2, out lat3, out  lat4, out  lang1, out  lang2, out  lang3, out  lang4);
            data.Add("gh_ne_lat", lat1);
            data.Add("gh_ne_lng", lang1);
            data.Add("gh_nw_lat", lat2);
            data.Add("gh_nw_lng", lang2);
            data.Add("gh_se_lat", lat3);
            data.Add("gh_se_lng", lang3);
            data.Add("gh_sw_lat", lat4);
            data.Add("gh_sw_lng", lang4);
            data.Add("gh_m_opr", m_opr);
            data.Add("gh_lock", gh_lock);
            data.Add("gh_ent_date", entdate);
            data.Add("gh_soil", soil);
            data.Add("gh_irrigation", irrigation);
            data.Add("gh_disease", disease);
            data.Add("gh_plot_type", plottype);
            data.Add("gh_mop_serial", mopserial);
            data.Add("gh_manual_entry", get_text_data("select isnull(max(gh_manual_entry),0)+1 from Gashti"));
            data.Add("Up_by", Constr.currentuser);
            data.Add("up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }

        public void start(string SurveyorID, string PlantID, string PlotVillCode, string VillCode, string PlotVillSerial, string GrowerCode, string PlotSerial, string RegNo, string PlotName, string GastiPage, DateTime ShowingDate, string CropCode, string East, string West, string North, string South, string Area, string VarietyCode, string TagUntag, string Percent, string id, string m_opr, string gh_lock, DateTime entdate, string soil, string irrigation, string disease, string plantetionmethod, string cropcondition, string landtype, string bordercrop, string plottype, string mopserial, string lat1, string lang1, string lat2, string lang2, string lat3, string lang3, string lat4, string lang4, string shareno)
        {

            data.Clear();
            data.Add("gh_no", PlotVillSerial);
            data.Add("gh_srno", PlotSerial);
            data.Add("gh_vill", VillCode);
            data.Add("gh_grow", GrowerCode);
            data.Add("gh_east", East);
            data.Add("gh_west", West);
            data.Add("gh_north", North);
            data.Add("gh_south", South);
            data.Add("gh_vrcd", VarietyCode);
            data.Add("gh_area", Area);
            data.Add("gh_plvill", PlotVillCode);
            data.Add("gh_PageNo", GastiPage);
            data.Add("gh_PERCENT", Percent);
            data.Add("gh_share_no", shareno);
            data.Add("gh_tag", TagUntag);
            data.Add("gh_pl_rt", PlantID);

            data.Add("gh_cropcd", CropCode);
            data.Add("gh_pl_dt", ShowingDate.ToString("MM/dd/yyyy"));
            data.Add("gh_RegNo", RegNo);
            data.Add("gh_sup_cd", SurveyorID);
            data.Add("gh_PlotName", PlotName);
            //string lat1, lat2, lat3, lat4, lang1, lang2, lang3, lang4;
            //get_lat_langs(id, out lat1, out lat2, out lat3, out  lat4, out  lang1, out  lang2, out  lang3, out  lang4);
            data.Add("gh_ne_lat", lat1);
            data.Add("gh_ne_lng", lang1);
            data.Add("gh_nw_lat", lat2);
            data.Add("gh_nw_lng", lang2);
            data.Add("gh_se_lat", lat3);
            data.Add("gh_se_lng", lang3);
            data.Add("gh_sw_lat", lat4);
            data.Add("gh_sw_lng", lang4);
            data.Add("gh_m_opr", m_opr);
            data.Add("gh_lock", gh_lock);
            data.Add("gh_ent_date", entdate.ToString("MM/dd/yyyy"));
            data.Add("gh_soil", soil);
            data.Add("gh_irrigation", irrigation);
            data.Add("gh_disease", disease);
            data.Add("gh_showingmethod", plantetionmethod);
            data.Add("gh_cropcondition", cropcondition);
            data.Add("gh_border", bordercrop);
            data.Add("gh_landtype", landtype);
            data.Add("gh_plot_type", plottype);
            data.Add("gh_mop_serial", mopserial);
            data.Add("cr_by", Constr.currentuser);
            data.Add("cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
            data.Add("Up_by", Constr.currentuser);
            data.Add("up_Date", true);
        }

        private void get_lat_langs(string id, out string lat1, out string lat2, out string lat3, out string lat4, out string lang1, out string lang2, out string lang3, out string lang4)
        {
            string query = "select gh_ne_lat,gh_ne_lng, gh_nw_lat,gh_nw_lng,gh_se_lat,gh_se_lng,gh_sw_lat,gh_sw_lng from gashti where gh_id=@id";
            DataRow dt = get_data_row(query, Parameter("id", id));
            lat1 = dt[0].ToString();
            lang1 = dt[1].ToString();
            lat2 = dt[2].ToString();
            lang2 = dt[3].ToString();
            lat3 = dt[4].ToString();
            lang3 = dt[5].ToString();
            lat4 = dt[6].ToString();
            lang4 = dt[7].ToString();
        }
        public void start(string SurveyorID, string PlantID, string PlotVillCode, string VillCode, string PlotVillSerial, string GrowerCode, string PlotSerial, string RegNo, string PlotName, string GastiPage, string ShowingDate, string CropCode, string East, string West, string North, string South, string Area, string VarietyCode, string TagUntag, string Percent, string ID)
        {

            data.Clear();
            data.Add("gh_id", ID, true);
            data.Add("gh_no", PlotVillSerial);
            data.Add("gh_srno", PlotSerial);
            data.Add("gh_vill", VillCode);
            data.Add("gh_grow", GrowerCode);
            data.Add("gh_vrcd", VarietyCode);
            data.Add("gh_plvill", PlotVillCode);
            data.Add("gh_PageNo", GastiPage);
            data.Add("gh_PERCENT", Percent);
            data.Add("gh_tag", TagUntag);
            data.Add("gh_east", East);
            data.Add("gh_west", West);
            data.Add("gh_north", North);
            data.Add("gh_south", South);
            data.Add("gh_area", Area);
            data.Add("gh_pl_rt", PlantID);
            DateTime dt = DateTime.ParseExact(ShowingDate, "dd/MM/yyyy", null);
            data.Add("gh_cropcd", CropCode);
            data.Add("gh_pl_dt", dt.ToString("MM/dd/yyyy"));
            data.Add("gh_RegNo", RegNo);
            data.Add("gh_sup_cd", SurveyorID);
            data.Add("gh_PlotName", PlotName);
            
            data.Add("Up_by", Constr.currentuser);
            data.Add("up_Date", true);

        }

       
        public void start(string PlotVillCode, string VillCode, string PlotVillSerial, string GrowerCode, string Percent, string area)
        {

            data.Clear();//gh_id

            data.Add("gh_no", PlotVillSerial, true);
            data.Add("gh_plvill", PlotVillCode, true);
            data.Add("gh_vill", VillCode, true);
            data.Add("gh_grow", GrowerCode, true);
            data.Add("gh_area", area);
            data.Add("gh_PERCENT", Percent);
            data.Add("cr_by", Constr.currentuser);
            data.Add("cr_Date", true);
            data.Add("Up_by", Constr.currentuser);
            data.Add("up_Date", true);

        }
        public void start(string ID)
        {
            data.Clear();
            data.Add("gh_id", ID, true);

        }
        public string GetSurveyorName(string Code)
        {
            string Data = "";
            Data = get_text_data("Select u_name from Users u join Officer_Category c on u.u_CategoryCode=c.OC_ID where c.OC_Name='Supervisor' and   u.u_code='" + Code + "'");
            return Data;
        }
        public string GetVillName(string Code)
        {
            string Data = "";
            Data = get_text_data("Select v_name from Village where v_code=@code", Parameter("code", Code));
            return Data;
        }
        public string GetGrowerName(string Code, string VCode)
        {
            string Data = "";
            Data = get_text_data("Select g_name from Grower where g_vill=@vcode and g_code=@code", Parameter("vcode", VCode), Parameter("code", Code));
            return Data;
        }
        public string GetGrowerFName(string Code, string VCode)
        {
            string Data = "";
            Data = get_text_data("Select g_father from Grower where g_vill=@vcode and g_code=@code", Parameter("vcode", VCode), Parameter("code", Code));
            return Data;
        }


        public string GetCropName(string Code)
        {
            string Data = "";
            Data = get_text_data("Select Cr_Name from CROP where Cr_Code=@code", Parameter("code", Code));
            return Data;
        }

        public string GetPlotVillSerial(string Code)
        {
            string Data = "";
            Data = get_text_data("Select isnull(MAX(gh_NO)+1,1) from gashti where gh_plvill =@code", Parameter("code", Code));
            return Data;
        }
        //public string GetPlotVillSerial(SqlTransaction tran, string Code)
        //{
        //    string Data = "";
        //    Data = get_text_data(tran, "Select isnull(MAX(gh_NO)+1,1) from gashti where gh_plvill =@code", Parameter("code", Code));
        //    return Data;
        //}

        public string GetPlotSerial(string vill, string code)
        {
            string Data = "";
            Data = get_text_data("Select isnull(MAX(gh_srno)+1,1) from gashti where gh_vill =@vill and gh_grow=@code", Parameter("vill", vill), Parameter("code", code));
            return Data;
        }
        //public string GetPlotSerial(SqlTransaction tran, string vill, string code)
        //{
        //    string Data = "";
        //    Data = get_text_data(tran, "Select isnull(MAX(gh_srno)+1,1) from gashti where gh_vill =@vill and gh_grow=@code", Parameter("vill", vill), Parameter("code", code));
        //    return Data;
        //}


        public int GetCount(string vill, string code)
        {
            int count = 0;
            string Data = "";
            Data = get_text_data("SELECT   COUNT(*)  FROM SEED_INDENT WHERE si_village = @vill and si_grower = @code", Parameter("vill", vill), Parameter("code", code));
            count = Convert.ToInt32(Data);
            return count;

        }

        public DataRow get_single_record(string VillCode, string Gcode, string plotCode)
        {
            string query = "Select pl_date,pl_Variety,vr_Cane_type from Planting left join Variety on  pl_Variety=vr_code where pl_villCode=@vcode and pl_grower=@gcode and pl_plot=@pcode";
            return get_data_row(query, Parameter("@vcode", VillCode), Parameter("@gcode", Gcode), Parameter("@pcode", plotCode));
        }

        public string GetVarietyName(string Code)
        {
            string Data = "";
            Data = get_text_data("Select vr_name from dbo.Variety where vr_code=@code", Parameter("code", Code));
            return Data;
        }

        public string GetPlantName(string code)
        {
            if (code == "")
                code = "-1";
            string Data = "";
            Data = get_text_data("Select At_Name from dbo.activity_type where At_Code=@code", Parameter("code", code));
            return Data;
        }

        public DataTable get_Grid_Data(string Vill, string Grower)
        {
            try
            {
                string query = @"SELECT        Gashti.gh_id, Gashti.gh_no, Gashti.gh_srno, Gashti.gh_plvill, Gashti.gh_vill, Gashti.gh_grow, Gashti.gh_east, Gashti.gh_west, Gashti.gh_north, Gashti.gh_south, Gashti.gh_area, Gashti.gh_vrcd, Variety.vr_name, 
                         Gashti.gh_sup_cd, Users.u_name, activity_type.At_Name, Gashti.gh_pl_dt, Gashti.gh_PageNo, Gashti.gh_pl_rt, Gashti.gh_tag, Gashti.gh_RegNo, Gashti.gh_cropcd, Gashti.gh_PlotName, 
                         Gashti.gh_PERCENT
FROM            Gashti LEFT OUTER JOIN
                         activity_type ON Gashti.gh_pl_rt = activity_type.At_Code LEFT OUTER JOIN
                         Variety ON Gashti.gh_vrcd = Variety.vr_code LEFT OUTER JOIN
                         Users ON Gashti.gh_sup_cd = Users.u_code where Gashti.gh_vill=@vill and Gashti.gh_grow=@gcode";
                return get_data_set(query, Parameter("@vill", Vill), Parameter("@gcode", Grower)).Tables[0];
            }
            catch
            {

            }
            return null;

        }

        public DataTable get_Percent_Grid_Data(string VillSerial, string ID, string plvill)
        {
            /*
             dt.Columns.Add("Village Code");
                dt.Columns.Add("Grower Code");
                dt.Columns.Add("Percent");
                dt.Columns.Add("Plot Serial");
             */
            string q = "Select gh_vill as 'Village Code',gh_grow as 'Grower Code',gh_PERCENT as 'Percent'  from gashti where gh_no=@villsrl and gh_id!=@ID and gh_plvill=@pvill";
            return get_data_set(q, Parameter("@villsrl", VillSerial), Parameter("@ID", ID), Parameter("@pvill", plvill)).Tables[0];
        }

        public bool DeleteDatabyGhno(string a, string plvill)
        {
            //return  execute_non_query("delete from Gashti where gh_no=@no ", Parameter("@no",a));
            return execute_non_query("delete from gashti where gh_no='" + a + "' and gh_plvill='" + plvill + "'");
        }

        public bool Deletepartitiondata(string VillSerial, string ID, string plvill)
        {
            string q = "delete from gashti where gh_no=@villsrl and gh_id!=@ID and gh_plvill=@pvill";
            return execute_non_query(q, Parameter("villsrl", VillSerial), Parameter("ID", ID), Parameter("pvill", plvill));
        }
        public bool log(string ID, string status)
        {
            string query = @"insert into gasti_log (
gh_id, gh_no, gh_srno, gh_vill, gh_grow, gh_east, gh_west, gh_north, gh_south, gh_vrcd, gh_PlotName, gh_pl_rt, gh_area, gh_plvill, gh_opr, gh_M_Opr, gh_cdo, gh_PageNo, gh_old_srno, gh_lock, gh_ent_date, gh_soccd, gh_cntcd, gh_low, gh_soil, gh_irrigation, gh_oldghno, tmp_cdo, gh_cropcd, gh_name, gh_father, gh_permanent_lock, Gh_outzone, Gh_Plantation, gh_Plot, gh_Disease, Gh_Plot_Nature, Gh_Web_Export, Gh_Web_Export_Dt, gh_ne_lat, gh_ne_lng, gh_nw_lat, gh_nw_lng, gh_se_lat, gh_se_lng, gh_sw_lat, gh_sw_lng, gh_cr_lat, gh_cr_lng, gh_Polygon, gh_decimal_polygon, gh_PERCENT, gh_tag, PL_PRTFLAG, gh_pl_dt, gh_disease_flag, gh_RegNo, gh_plot_type, gh_sup_cd, gh_Desc, Cr_by, Up_by, Cr_Date, up_Date, Date, Status, Unit, gh_cropcondition, gh_landtype, gh_border, gh_showingmethod, gh_mop_serial, gh_from, gh_flag) 
select 
gh_id, gh_no, gh_srno, gh_vill, gh_grow, gh_east, gh_west, gh_north, gh_south, gh_vrcd, gh_PlotName, gh_pl_rt, gh_area, gh_plvill, gh_opr, gh_M_Opr, gh_cdo, gh_PageNo, gh_old_srno, gh_lock, gh_ent_date, gh_soccd, gh_cntcd, gh_low, gh_soil, gh_irrigation, gh_oldghno, tmp_cdo, gh_cropcd, gh_name, gh_father, gh_permanent_lock, Gh_outzone, Gh_Plantation, gh_Plot, gh_Disease, Gh_Plot_Nature, Gh_Web_Export, Gh_Web_Export_Dt, gh_ne_lat, gh_ne_lng, gh_nw_lat, gh_nw_lng, gh_se_lat, gh_se_lng, gh_sw_lat, gh_sw_lng, gh_cr_lat, gh_cr_lng, gh_Polygon, gh_decimal_polygon, gh_PERCENT, gh_tag,0          , gh_pl_dt, gh_disease_flag, gh_RegNo, gh_plot_type, gh_sup_cd, gh_Desc, Cr_by, Up_by, Cr_Date, up_Date, Date, Status, Unit, gh_cropcondition, gh_landtype, gh_border, gh_showingmethod, gh_mop_serial, gh_from,@status from Gashti where gh_id=@id
";
            return execute_non_query(query, Parameter("status", status), Parameter("id", ID));
        }

        public string get_id(string plotvillage, string village, string plotserial, string grower)
        {
            string query = "select gh_id from gashti where gh_plvill=@plvill and gh_vill=@vill and gh_no=@ghno and gh_grow=@grower";
            return get_text_data(query, Parameter("plvill", plotvillage), Parameter("vill", village), Parameter("ghno", plotserial), Parameter("grower", grower));
        }

        public string get_id()
        {
            string query = "select max(gh_id) from gashti";
            return get_text_data(query);
        }

        public void get_addisnal_data(string id, out string m_opr, out string gh_lock, out string entdate, out string soil, out string irrigation, out string disease, out string plottype, out string mopserial)
        {
            string query = "select gh_m_opr,gh_lock,CONVERT(VARCHAR(10),gh_ent_date,101)gh_ent_date,gh_soil,gh_irrigation,gh_disease,gh_plot_type,gh_mop_serial from gashti where gh_id=@id";
            DataRow dr = get_data_row(query, Parameter("id", id));

            m_opr = dr["gh_m_opr"].ToString();
            gh_lock = dr["gh_lock"].ToString();
            entdate = dr["gh_ent_date"].ToString();
            soil = dr["gh_soil"].ToString();
            irrigation = dr["gh_irrigation"].ToString();
            disease = dr["gh_disease"].ToString();
            plottype = dr["gh_plot_type"].ToString();
            mopserial = dr["gh_mop_serial"].ToString();

        }

        public bool log(string plotserial, string ID, string plotvill, string status)
        {
            string query = @"insert into gasti_log (
gh_id, gh_no, gh_srno, gh_vill, gh_grow, gh_east, gh_west, gh_north, gh_south, gh_vrcd, gh_PlotName, gh_pl_rt, gh_area, gh_plvill, gh_opr, gh_M_Opr, gh_cdo, gh_PageNo, gh_old_srno, gh_lock, gh_ent_date, gh_soccd, gh_cntcd, gh_low, gh_soil, gh_irrigation, gh_oldghno, tmp_cdo, gh_cropcd, gh_name, gh_father, gh_permanent_lock, Gh_outzone, Gh_Plantation, gh_Plot, gh_Disease, Gh_Plot_Nature, Gh_Web_Export, Gh_Web_Export_Dt, gh_ne_lat, gh_ne_lng, gh_nw_lat, gh_nw_lng, gh_se_lat, gh_se_lng, gh_sw_lat, gh_sw_lng, gh_cr_lat, gh_cr_lng, gh_Polygon, gh_decimal_polygon, gh_PERCENT, gh_tag, PL_PRTFLAG, gh_pl_dt, gh_disease_flag, gh_RegNo, gh_plot_type, gh_sup_cd, gh_Desc, Cr_by, Up_by, Cr_Date, up_Date, Date, Status, Unit, gh_cropcondition, gh_landtype, gh_border, gh_showingmethod, gh_mop_serial, gh_from, gh_flag) 
select 
gh_id, gh_no, gh_srno, gh_vill, gh_grow, gh_east, gh_west, gh_north, gh_south, gh_vrcd, gh_PlotName, gh_pl_rt, gh_area, gh_plvill, gh_opr, gh_M_Opr, gh_cdo, gh_PageNo, gh_old_srno, gh_lock, gh_ent_date, gh_soccd, gh_cntcd, gh_low, gh_soil, gh_irrigation, gh_oldghno, tmp_cdo, gh_cropcd, gh_name, gh_father, gh_permanent_lock, Gh_outzone, Gh_Plantation, gh_Plot, gh_Disease, Gh_Plot_Nature, Gh_Web_Export, Gh_Web_Export_Dt, gh_ne_lat, gh_ne_lng, gh_nw_lat, gh_nw_lng, gh_se_lat, gh_se_lng, gh_sw_lat, gh_sw_lng, gh_cr_lat, gh_cr_lng, gh_Polygon, gh_decimal_polygon, gh_PERCENT, gh_tag,0          , gh_pl_dt, gh_disease_flag, gh_RegNo, gh_plot_type, gh_sup_cd, gh_Desc, Cr_by, Up_by, Cr_Date, up_Date, Date, Status, Unit, gh_cropcondition, gh_landtype, gh_border, gh_showingmethod, gh_mop_serial, gh_from,@status from Gashti where 
gh_id!=@id and gh_no=@ghno and gh_plvill=@plotvill
";
            return execute_non_query(query, Parameter("status", status), Parameter("id", ID), Parameter("ghno", plotserial), Parameter("plotvill", plotvill));
        }

        public DataTable GetAllPlots()
        {
            return get_data_set("select * from Gashti").Tables[0];
        }

        public string  GetGrowerPlotsCount(string VillCode)
        {
            return get_text_data("Select isnull(Count(gh_vill),0) from Gashti where gh_vill=" + VillCode + "");
        }
    }
}
