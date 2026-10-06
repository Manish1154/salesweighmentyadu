using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Report
{
    public class DuplicateGrowerReport : comman.Comman
    {
        public DataTable getData(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2, string Type)
        {
            DataTable dt = new DataTable();
            //// using (SqlConnection connection = new SqlConnection(Constr.constr))
            {
                ////connection.Open();
                //// SqlCommand // cmd = new SqlCommand();
                //// cmd.Connection = connection;
                ////cmd.CommandType = CommandType.StoredProcedure;
                dt=get_data_set("DuplicateGrower",
                Parameter("@soc1", g_soccodeFrom),
                Parameter("@soc2", g_soccodeTo),
                Parameter("@cen1", centerfrom),
                Parameter("@cen2", centerTo),
                Parameter("@vill1", vill1),
                Parameter("@vill2", Vill2),
                Parameter("@circle1", circle1),
                Parameter("@circle2", circle2),
                Parameter("@div1", div1),
                Parameter("@div2", div2),
                Parameter("@Zone1", Zone1),
                Parameter("@Zone2", Zone2),
                Parameter("@SearchType", Type)
                ).Tables[0];
                
            }
            return dt;
        }
    }
}
