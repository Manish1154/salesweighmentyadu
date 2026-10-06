using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;

namespace VibrantLib.Classes
{
public class Uom : comman.Comman
    {
        public Uom()
        {
        }

        public DataRow selectUomById(string ID)
        {
            string sql = "Select Uo_id,Uo_Uom,Uo_MinLenth,Uo_MaxLenth from Uom where Uo_id='" + ID + "' ";

            return get_data_row( sql);
        }

        public DataSet selectUomAll()
        {
            string query = "Select Uo_id,Uo_Uom,Uo_MinLenth,Uo_MaxLenth from Uom ";
            return get_data_set(query);
        }
        public void Start(string Uom, string MinL, string MaxL)
        {
            data.Clear();
            data.Add("Uo_Uom", Uom);
            data.Add("Uo_MinLenth", MinL);
            data.Add("Uo_MaxLenth", MaxL);

        }
        public void Start(string Id,string Uom, string MinL, string MaxL)
        {
            data.Clear();
            data.Add("Uo_id", Id, true);
            data.Add("Uo_Uom", Uom);
            data.Add("Uo_MinLenth", MinL);
            data.Add("Uo_MaxLenth", MaxL);

        }

        public void deleteby(string ID)
        {
            data.Clear();
            data.Add("Uo_id", ID, true);
        }

        public DataSet getUom(string UCode)
        {
            return get_data_set("select Uo_MinLenth,Uo_MaxLenth,Uo_Uom from Uom where Uo_Uom=" + UCode + "");
        }


        public string GetUomName(string UoName)
        {
            return get_text_data("select Uo_Uom from Uom where Uo_Uom=@code ", Parameter("code", UoName));
        }
    }
}
