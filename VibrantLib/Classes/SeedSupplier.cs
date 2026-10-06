using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
    public class SeedSupplier : comman.Comman
    {
        public SeedSupplier()
        {
            TableName = "SeedSupplier";
        }

        public DataRow selectSeedSupplierById(string SupCode)
        {
            string sql = "Select SUP_Code,SUP_Name,SUP_VillageCode,v_name,SUP_GrowerCode,g_name,SUP_Mobile,SUP_Address,SUP_Discription,SUP_Status from SeedSupplier join Grower on g_vill=SUP_VillageCode and SUP_GrowerCode=g_code join Village on v_code=g_vill where SUP_Code='" + SupCode + "' ";

            return get_data_row( sql);
        }
        public DataSet selectSeedSupplierAll(string Supcode, string Supname, string VillCode, string GrowCode, string GrowName)
        {
            string query = "Select SUP_Code,SUP_Name,SUP_VillageCode,v_name,SUP_GrowerCode,g_name,SUP_Mobile,SUP_Address,SUP_Discription,SUP_Status from SeedSupplier join Grower on g_vill=SUP_VillageCode and SUP_GrowerCode=g_code join Village on v_code=g_vill where isnull(SUP_Code,'') like @Supcode and isnull(SUP_Name,'') like @Supname and isnull(SUP_VillageCode,'') like @VillCode and isnull(SUP_GrowerCode,'') like @GrowCode and isnull(g_name,'') like @GrowName ";
            return get_data_set(query, Parameter("@Supcode", "%" + Supcode.Trim() + "%"), Parameter("@Supname", "%" + Supname.Trim() + "%"), Parameter("@VillCode", "%" + VillCode.Trim() + "%"), Parameter("@GrowCode", "%" + GrowCode.Trim() + "%"), Parameter("@GrowName", "%" + GrowName.Trim() + "%"));
        }

        public void Start(string Supcode, string Supname, string VillCode, string GrowerCode, string MobileNo, string Status,string Address,string Discription)
        {
            data.Clear();
            data.Add("SUP_Code", Supcode, true);
            data.Add("SUP_Name", Supname);
            data.Add("SUP_VillageCode", VillCode);
            data.Add("SUP_GrowerCode", GrowerCode);
            data.Add("SUP_Mobile", MobileNo);
            data.Add("SUP_Address", Address);
            data.Add("SUP_Discription", Discription);
            data.Add("SUP_Status", Status);
            data.Add("cr_by", Constr.currentuser);
            data.Add("cr_date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }
        public void Start(string Supcode, string Supname, string VillCode, string GrowerCode, string MobileNo, string Status, string Address, string Discription, bool isupdate)
        {
            data.Clear();
            data.Add("SUP_Code", Supcode, true);
            data.Add("SUP_Name", Supname);
            data.Add("SUP_VillageCode", VillCode);
            data.Add("SUP_GrowerCode", GrowerCode);
            data.Add("SUP_Mobile", MobileNo);
            data.Add("SUP_Address", Address);
            data.Add("SUP_Discription", Discription);
            data.Add("SUP_Status", Status);
            data.Add("up_by", Constr.currentuser);
            data.Add("up_date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }

        public void deleteby(string Supcode)
        {
            data.Clear();
            data.Add("SUP_Code", Supcode, true);
        }

        public string getSupplierName(string Supcode)
        {
            return get_text_data("Select SUP_Name from SeedSupplier where SUP_Code=@code", Parameter("@code", Supcode));
        }

    }
}
