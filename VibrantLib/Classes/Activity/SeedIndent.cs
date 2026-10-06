using System;  
using System.Collections.Generic;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
using System.Data.SqlClient;  
using System.Data;


namespace VibrantLib.Classes.Activity
{
    public class SeedIndent:comman.Comman
    {
        public SeedIndent()
        {
            
        }
        public bool insert(string sowingtype,string pageno,DateTime reportingdate,string village,string grower,string plotid,string variety,string category,string area,string crop,string ratoon_area,string seed_source,string tractor,string trolly,string cult,string rez,string family,string irrigation,string phone,string phone1,string animal,string soil_type,string border_tree,DateTime SiDate,string lendmark,DataTable familytable)
        {
            bool flag = false;
            TableName = "SEED_INDENT";
            data.Clear();
            data.Add("si_sowing_type",sowingtype);
            data.Add("si_page_no",pageno);
            data.Add("si_reporting_date", reportingdate.ToString("MM/dd/yyyy"));
            data.Add("si_village",village);
            data.Add("si_grower",grower);
            data.Add("si_plot",plotid);
            string vill_srno=get_si_vill_srno(village);
            data.Add("si_vill_srno",vill_srno);
            data.Add("si_variety",variety);
            data.Add("si_category",category);
            data.Add("si_area",area);
            data.Add("si_crop",crop);
            data.Add("si_ratoon_area",ratoon_area);
            data.Add("si_seed_source",seed_source);
            data.Add("si_tractor",tractor);
            data.Add("si_trolly",trolly);
            data.Add("si_cult",cult);
            data.Add("si_rez",rez);
            data.Add("si_family",family);
            data.Add("si_irrigation",irrigation);
            data.Add("si_phone",phone);
            data.Add("si_phone1",phone1);
            data.Add("si_animals",animal);
            data.Add("si_sell_type",soil_type);
            data.Add("si_border_tree",border_tree);
            data.Add("si_date", SiDate.ToString("MM/dd/yyyy"));
            data.Add("si_lendmark", lendmark);
            data.Add("si_cr_by", Constr.currentuser);

            if(insert())
            {
                string indentid= get_text_data("select max(si_id) from SEED_INDENT");
                flag = true;
               

                if(family=="1")
                {

                    TableName = "indentFamily";
                    foreach(DataRow row in familytable.Rows)
                    {

                        if(row["grower"].ToString()!="" && row["village"].ToString()!="")
                        {
                            data.Clear();
                            data.Add("INF_IndentID", indentid);
                            data.Add("INF_VillCode", row["village"].ToString());
                            data.Add("INF_GorwerCode", row["grower"].ToString());
                            insert();
                        }
                    }
                }
            }
            
            return flag;
        }

        public bool update(string si_id, string sowingtype, string pageno, DateTime reportingdate, string variety, string category, string area, string crop, string ratoon_area, string seed_source, string tractor, string trolly, string cult, string rez, string family, string irrigation, string phone, string phone1, string animal, string soil_type, string border_tree, DateTime SiDate, string lendmark,DataTable familytable,string growercode)
        {

            bool flag = false;

            TableName = "SEED_INDENT";
            data.Clear();
            data.Add("si_id", si_id, true);
            data.Add("si_sowing_type", sowingtype);
            data.Add("si_page_no", pageno);
            data.Add("si_reporting_date", reportingdate.ToString("yyyy/MM/dd"));

            data.Add("si_grower",growercode);
            data.Add("si_variety", variety);
            data.Add("si_category", category);
            data.Add("si_area", area);
            data.Add("si_crop", crop);
            data.Add("si_ratoon_area", ratoon_area);
            data.Add("si_seed_source", seed_source);
            data.Add("si_tractor", tractor);
            data.Add("si_trolly", trolly);
            data.Add("si_cult", cult);
            data.Add("si_rez", rez);
            data.Add("si_family", family);
            data.Add("si_irrigation", irrigation);
            data.Add("si_phone", phone);
            data.Add("si_phone1", phone1);
            data.Add("si_animals", animal);
            data.Add("si_sell_type", soil_type);
            data.Add("si_border_tree", border_tree);
            data.Add("si_date", SiDate.ToString("yyyy/MM/dd"));
            data.Add("si_lendmark", lendmark);
            flag = update();

            bool flag1 = false;
            {

                if(family=="1")
                {
                    TableName = "indentFamily";
                    data.Clear();
                    data.Add("INF_IndentID", si_id,true);
                    Delete();
                    familytable.AcceptChanges();
                    foreach (DataRow row in familytable.Rows)
                    {

                        if (row["grower"].ToString() != "" && row["village"].ToString() != "")
                        {
                            data.Clear();
                            data.Add("INF_IndentID", si_id);
                            data.Add("INF_VillCode", row["village"].ToString());
                            data.Add("INF_GorwerCode", row["grower"].ToString());
                            insert();
                        }
                    }
                }
            }
            if(flag || flag1)
            {
                return true;
            }
            else
            {
                return false;
            }
            return false;

        }

        private string get_si_vill_srno(string village)
        {
            return get_text_data("select isnull(max(si_vill_srno),0) from SEED_INDENT where si_village=@village", Parameter("village", village));
        }

        public string getPlotID(string villCode,string GroCode)
        {
            return get_text_data("select isnull(max(si_plot),0) from SEED_INDENT where si_village=@village and si_grower=@Grower", Parameter("village", villCode), Parameter("Grower", GroCode));
        }

        public string plotexist(string villcode,string growercode,string plotno)
        {
            return get_text_data("select si_plot from SEED_INDENT where si_village=@village and si_grower=@Grower and si_plot=@PlotNo", Parameter("village", villcode), Parameter("Grower", growercode), Parameter("PlotNo", plotno));
        }
        public void Start(string Docno)
        {
            TableName = "seed_indent";
            data.Clear();  
            data.Add("si_id", Docno, true);  
          
        }
        
        //public DataSet selectseedindent(string value,string code,string name)
        //{
        //    string query = "Select SI_NUMBER as DocNo,SI_DATE as Date,SI_ACDO as ACDOCode,SI_VILLAGE as VillageCode,SI_GROWER as GrowerCode,SI_SEASON as Season,SI_TYPE as Type,SI_AREA as Area,SI_Variety As VarietyName,SI_Plot As PlotNo,SI_Seedfrom as SeedFrom,SI_SelfQty as SelfQty,SI_FirmQty as FirmQty from SEED_INDENT where SI_NUMBER like @value and SI_ACDO like @code and SI_VILLAGE like @name";  
        //    return get_data_set(query,new SqlParameter("code","%" +value+ "%"),new SqlParameter("name","%" +code+ "%"),new SqlParameter("value","%" +name+ "%"));  
        //}
        public DataRow selectSeedindentById(string no)
        {
            string query = "Select * from view_full_indent_data where si_id=@siid";  
            return get_data_row(query,Parameter("siid",no));  
        }

        public DataRow get_varity_data(string variety)
        {
            return get_data_row("select * from view_variety_data where vr_code=@variety",Parameter("variety",variety));
        }

        public DataRow get_page_data(string sheet)
        {
            return get_data_row("select * from view_SheetInd where sheet_no=@sheet", Parameter("sheet", sheet));
        }
        public DataRow get_SheetData(string sheet)
        {
            return get_data_row("SELECT * FROM SHEET where sheet_no=@sheet", Parameter("sheet", sheet));
        }

        public DataRow GetFormData(string Vill, string Grower)
        {
            return get_data_row("Select * from dbo.SEED_INDENT where si_village=@vill and si_grower=@grower", Parameter("vill", Vill), Parameter("grower",Grower));
            //GetFormData
        }
        public DataTable get_grid_data(string village, string grower, string plot)
        {
            string query = "select * from view_full_indent_data where ISNULL(si_village,'') like @village and ISNULL(si_grower,'') like @grower and ISNULL(si_plot,'') like @plot";
            return get_data_set(query,Parameter("village","%"+village+"%"),Parameter("grower","%"+grower+"%"),Parameter("plot","%"+plot+"%")).Tables[0];
        }



        public DataTable get_indent_family_list(string indent)
        {
            return get_data_set("select Village,Grower,grower_name,village_name,id from view_indent_family where indent=@indent", Parameter("indent", indent)).Tables[0];
        }

        public DataTable get_grid_data(string column, string value)
        {
            string query = "select * from view_full_indent_data where ISNULL("+column+",'') like @value ";
            return get_data_set(query, Parameter("value", "%" + value + "%")).Tables[0];
        }
    }

}
