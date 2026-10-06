using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    public  class SeedPurchase : comman.Comman
    {
        public SeedPurchase()
        {
            TableName = "SeedPurchase";
        }

        public DataRow selectSeedPurchaseById(string SPurchaseCode)
        {
            string sql = "Select PUR_Code,PUR_Sup_Code,SUP_Name,PUR_G_Code,g_name,PUR_V_Code,v_name,PUR_Qty,PUR_Variety,vr_name,PUR_Rate,PUR_Amount,PUR_Date from SeedPurchase join Variety on vr_code=PUR_Variety join Village on v_code=PUR_V_Code join Grower on g_vill=PUR_V_Code and g_code=PUR_G_Code join SeedSupplier on SUP_Code=PUR_Sup_Code where PUR_Code='" + SPurchaseCode + "' ";

            return get_data_row( sql);
        }
        public DataSet selectSeedPurchaseAll(string Purcode, string SupCode,string SupName, string VillCode, string GrowerCode, string GrowerName)
        {
            string query = "Select PUR_Code,PUR_Sup_Code,SUP_Name,PUR_V_Code,v_name,PUR_G_Code,g_name,PUR_Variety,vr_name,PUR_Qty,PUR_Rate,PUR_Amount,PUR_Date from SeedPurchase join Variety on vr_code=PUR_Variety join Village on v_code=PUR_V_Code join Grower on g_vill=PUR_V_Code and g_code=PUR_G_Code join SeedSupplier on SUP_Code=PUR_Sup_Code where isnull(PUR_Code,'') like @Purcode and isnull(PUR_Sup_Code,'') like @SupCode  and isnull(SUP_Name,'') like @SupName and isnull(PUR_V_Code,'') like @VillCode and isnull(PUR_G_Code,'') like @GrowerCode and isnull(g_name,'') like @GrowerName ";
            return get_data_set(query, Parameter("@Purcode", "%" + Purcode.Trim() + "%"), Parameter("@SupCode", "%" + SupCode.Trim() + "%"), Parameter("@SupName", "%" + SupName.Trim() + "%"), Parameter("@VillCode", "%" + VillCode.Trim() + "%"), Parameter("@GrowerCode", "%" + GrowerCode.Trim() + "%"), Parameter("@GrowerName", "%" + GrowerName.Trim() + "%"));
        }

        public void Start(string Supcode, string VillCode, string GrowerCode, string Variety,string Quantity, string rate,string Amount, DateTime PurchaseDate)
        {
            data.Clear();
            data.Add("PUR_Sup_Code", Supcode);
            data.Add("PUR_V_Code", VillCode);
            data.Add("PUR_G_Code", GrowerCode);
            data.Add("PUR_Variety", Variety);
            data.Add("PUR_Qty", Quantity);
            data.Add("PUR_Rate", rate);
            data.Add("PUR_Amount", Amount);
            data.Add("PUR_Date", PurchaseDate.ToString("MM/dd/yyyy"));
            data.Add("cr_by", Constr.currentuser);
            data.Add("cr_date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }
        public void Start(string PurCode,string Supcode, string VillCode, string GrowerCode, string Variety, string Quantity, string rate, string Amount, DateTime PurchaseDate, bool isupdate)
        {
            data.Clear();
            data.Add("PUR_Code", PurCode, true);
            data.Add("PUR_Sup_Code", Supcode);
            data.Add("PUR_V_Code", VillCode);
            data.Add("PUR_G_Code", GrowerCode);
            data.Add("PUR_Variety", Variety);
            data.Add("PUR_Qty", Quantity);
            data.Add("PUR_Rate", rate);
            data.Add("PUR_Amount", Amount);
            data.Add("PUR_Date", PurchaseDate.ToString("MM/dd/yyyy"));
            data.Add("up_by", Constr.currentuser);
            data.Add("up_date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }

        public void deleteby(string PurCode)
        {
            data.Clear();
            data.Add("PUR_Code", PurCode, true);
        }
    }
}
