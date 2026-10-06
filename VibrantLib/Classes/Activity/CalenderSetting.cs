using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;
using VibrantLib.Model;
using VibrantLib.Parameters;

namespace VibrantLib.Classes.Activity
{
    public class CalenderSetting : Comman
    {
        public CalenderSetting()
        {
            TableName = "calsetting";
        }

        public bool UpdateParameters(List<ParamUpdate> updatelist)
        {
            try
            {


                data.Clear();

                string query = @"create table #tempparam
                                (
                                name nvarchar(50) not null,
                                value nvarchar(50) not null
                                )";
                TableName = "#tempparam";
                execute_non_query(query);
                DataTable tempdata = updatelist.AsDataTable();
                BulkInsert(tempdata);

                query = @"update p set 
                                numaricvalue= case when valuetype=1 then t.value else numaricvalue end,
                                booleanvalue=case when valuetype=2 then t.value else booleanvalue end,
                                stringvalue=case when valuetype=3 then t.value else stringvalue end,
                                datevalue=case when valuetype=4 then t.value else datevalue end
                                from parameters p join  #tempparam t on p.name=t.name 

                                drop table #tempparam   ";
                execute_non_query(query);
                TableName = "calsetting";

                return true;
            }
            catch (Exception ex)
            {
                
                return false;
            }
        }


        public bool DeleteSettings()
        {
            try
            {
                string query = "delete from calsetting";
                execute_non_query(query);
                return true;
            }
            catch (Exception ex)
            {
               
                return false;
            }
        }

        public bool SaveSettings(List<controldetail> textboxs)
        {
            try
            {
                List<CalSetting> listfortable = textboxs.Select(s => new CalSetting
                {
                    CaneType = Convert.ToInt16(s.canetype),
                    Category = Convert.ToInt16(s.Category),
                    critaria = Convert.ToByte(s.Criteria),
                    FtnFrom = Convert.ToByte(s.Textboxfrom.Text),
                    FtnTo = Convert.ToByte(s.Textboxto.Text),
                    Status = true
                }).ToList();

                DataTable dtlist = listfortable.AsDataTable();
                dtlist.Columns.Remove("calsettingc");
                return BulkInsert(dtlist);

            }
            catch (Exception ex)
            {
               
                return false;
            }
        }

        public List<CalSetting> GetSettingValues()
        {
            try
            {
                string query = "select id,canetype,category,ftnfrom,ftnto,status,critaria from CalSetting";
                DataTable dtcalsetting = get_data_table(query);
                if (dtcalsetting != null && dtcalsetting.Rows.Count > 0)
                {
                    List<CalSetting> Listcalsetting = dtcalsetting.AsEnumerable().Select(row => new CalSetting
                    {
                        ID=Convert.ToInt16(row["id"]),
                        CaneType=Convert.ToInt16(row["canetype"]),
                        Category=Convert.ToInt16(row["category"]),
                        critaria=Convert.ToByte(row["critaria"]),
                        FtnFrom=Convert.ToByte(row["ftnfrom"]),
                        FtnTo=Convert.ToByte(row["ftnto"]),
                        Status=Convert.ToBoolean(row["status"])
                    }).ToList();
                    return Listcalsetting;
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
