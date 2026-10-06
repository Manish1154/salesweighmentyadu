using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;  

namespace VibrantLib.Classes
{
    public class Hologram:comman.Comman
    {
        public Hologram()
        {
            TableName = "HologramNo";  
        }

        public DataRow selectHologramnoById(string HoGNoID)
        {
            string sql = "Select H_HoGramNo,H_ID from HologramNo where H_ID=" + HoGNoID + " ";

            return get_data_row( sql);
        }

        public DataSet selectHologrmNoAll(string Hologrmno)
        {
            string query = "Select H_HoGramNo,H_ID from HologramNo where  isnull(H_HoGramNo,'') like @HoloGram ";
            return get_data_set(query, Parameter("@HoloGram", "%" + Hologrmno.Trim() + "%"));
        }

        public void Start(string HologramNo)
        {
            data.Clear();
            data.Add("H_HoGramNo", HologramNo, true);
            data.Add("H_Cr_by", Constr.currentuser);
            data.Add("H_Cr_Date", true);

        }
        public void Start(string HologramNo, string hologramID)
        {
            data.Clear();
            data.Add("H_ID",hologramID,true);
            data.Add("H_HoGramNo", HologramNo);
            data.Add("H_up_by", Constr.currentuser);
            data.Add("H_UP_Date", true);
        }

        public void deleteby(string HologramNo)
        {
            data.Clear();
            data.Add("H_HoGramNo", HologramNo, true);
        }
    }
}
