using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using VibrantLib.Model;

namespace VibrantLib.Classes.Activity
{
    public class GrowerArea : comman.Comman
    {
        public GrowerArea()
        {
            TableName = "GrowerArea";
        }
        public int villagefrom { get; set; }
        public int villageto { get; set; }
        public int growerfrom { get; set; }
        public int growerto { get; set; }



        public DataTable GetData(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2)
        {
            StringBuilder strb = new StringBuilder();
            strb.Append("Select id=0, gh_Vill vill,gh_grow grow,ct.Code cane_type,at.At_category category,Sum(isnull(gh_area,0)) area  from gashti g join Variety v on vr_Code=gh_vrcd join Cane_type ct on vr_Cane_type=ct.Code join activity_type at on at.At_Code=gh_pl_rt join Village Vil on Vil.V_Code=gh_Vill where V_Soc_Cd between " + g_soccodeFrom + " and " + g_soccodeTo + " and V_Zone between " + Zone1 + " and " + Zone2 + " and v_DivisionCode between " + div1 + " and " + div2 + " and V_Cnt_cd between " + centerfrom + " and " + centerTo + " and V_Circle between " + circle1 + " and " + circle2 + " and gh_Vill between " + vill1 + " and " + Vill2 + " and gh_grow between " + grower1 + " and " + grower2 + " ");
            strb.Append(" group by gh_Vill,gh_grow,ct.Code,at.At_category ");
            return get_data_set(strb.ToString()).Tables[0];
        }

        public bool DeleteGrowrArea(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2)
        {
            return execute_non_query("Delete ga from GrowerArea ga join Village on V_Code=Vill where V_Soc_Cd between " + g_soccodeFrom + " and " + g_soccodeTo + " and V_Zone between " + Zone1 + " and " + Zone2 + " and v_DivisionCode between " + div1 + " and " + div2 + " and V_Cnt_cd between " + centerfrom + " and " + centerTo + " and V_Circle between " + circle1 + " and " + circle2 + " and Vill between " + vill1 + " and " + Vill2 + " and Grow between " + grower1 + " and " + grower2 + " ");
        }

        public bool UpdateGrowerAreaInGrowerTbl()
        {
            return execute_non_query("update grower set g_tt=area  from (select a.vill,a.grow, sum(area) area from grower g join GrowerArea a on Vill=g_vill and Grow=G_code group by Vill,Grow) b where b.vill=g_vill and b.grow=g_code");
        }


        public void TransferArea(DataTable dt)
        {
            try
            {
                BulkInsert(dt);
            }
            catch (Exception ex)
            {
               
            }

        }

        public List<Model.Grower_Area> GetGrowerAreaList(bool all = true)
        {
            try
            {
                DataTable dt=null;
                string query ="";
                if(all)
                {
                    query = "select vill,grow,cane_type,category,area from growerarea";
                    dt=get_data_table(query);
                }
                else
                {
                    query = "select vill,grow,cane_type,category,area from growerarea where vill between @vill1 and @vill2 and grow between @grow1 and @grow2";
                    dt=get_data_table(query,
                        Parameter("vill1",villagefrom),
                        Parameter("vill2",villagefrom),
                        Parameter("grow1",growerfrom),
                        Parameter("grow2",growerto)
                        );
                }
                
                //DataTable dt = get_data_table(query,Parameter("vill1",));
                if (dt != null)
                {
                    return dt.AsEnumerable().Select(row => new Grower_Area
                    {
                        Vill=Convert.ToInt32(row["vill"]),
                        Grow=Convert.ToInt32(row["grow"]),
                        Cane_Type=Convert.ToByte(row["cane_type"]),
                        Category=Convert.ToByte(row["category"]),
                        Area=Convert.ToDecimal(row["area"])
                    }).ToList();
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
               
                return null;
            }
        }
    }
}
