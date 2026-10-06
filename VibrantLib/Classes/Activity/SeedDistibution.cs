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
public class SeedDistibution : comman.Comman
    {

        public DataRow selectSeedDistibutionById(string VillCode , string Plot)
        {
            string sql = "select *  from seedDistibution  where VillCode='" + VillCode + "' and Plot='"+Plot+"'";  

            return get_data_row( sql);  
        }
        public DataSet selectSeedDistibutionAll(string Polt, string Village)
        {
            string sql = "";  
            if (string.IsNullOrEmpty(Polt) && string.IsNullOrEmpty(Village))
            {
                sql = "select e.VillCode,e.Plot,e.Area,e.Areap,e.CaneT,e.Variety,e.SelfQty,e.FactQty,e.SupplyQty,e.Rate,e.Subside,e.TotalAmt,e.Loan,e.Cash,e.Date,v.v_name,vt.vr_name,ct.Name from SeedDistibution e join Village v on v.v_code=e.VillCode join Variety vt on vt.vr_code=e.Variety  join Cane_type ct on ct.Code=e.CaneT";  
            }
            else
            {
                sql = "select e.VillCode,e.Plot,e.Area,e.Areap,e.CaneT,e.Variety,e.SelfQty,e.FactQty,e.SupplyQty,e.Rate,e.Subside,e.TotalAmt,e.Loan,e.Cash,e.Date,v.v_name,vt.vr_name,ct.Name from SeedDistibution e join Village v on v.v_code=e.VillCode join Variety vt on vt.vr_code=e.Variety  join Cane_type ct on ct.Code=e.CaneT where";  
            }
            if (!string.IsNullOrEmpty(Polt))
            {
                sql = sql + " Plot like '" + Polt + "%'";  
            }
            if (!string.IsNullOrEmpty(Village))
            {
                sql = sql + " VillCode like '" + Village + "%'";  
            }


            return get_data_set( sql);  
        }

        public void Start(string VillCode, string Plot,string Area,string Areap, string CaneT, string Variety, string SelfQty, string FactQty, string SupplyQty, string Rate, string Subside, string TotalAmt, string Loan, string Cash, string Date)
        {
            data.Add("VillCode", VillCode, true);  
            data.Add("Plot", Plot);  
            data.Add("Area",Area);  
            data.Add("Areap", Areap);  
            data.Add("CaneT", CaneT);  
            data.Add("Variety", Variety);  
            data.Add("SelfQty", SelfQty);  
            data.Add("FactQty", FactQty);  
            data.Add("SupplyQty", SupplyQty);  
            data.Add("Rate", Rate);  
            data.Add("Subside", Subside);  
            data.Add("TotalAmt", TotalAmt);  
            data.Add("Loan", Loan);  
            data.Add("Cash", Cash);  
            data.Add("Date", Date);  
        }

        public void deleteby(string VillCode , string Plot)
        {
            data.Clear();  
            data.Add("VillCode", VillCode, true);  
            data.Add("Plot", Plot,true);  
        }
    }
}
