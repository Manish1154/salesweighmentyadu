using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    public  class SeedBooking : comman.Comman  
    {
        public SeedBooking()
        {
            TableName = "SupplierSeedBooking";
        }

        public DataRow selectSupplierSeedBookById(string SBookingCode)
        {
            string sql = "Select SB_Code,SB_Sup_Code,SUP_Name,SB_Variety,vr_name,SB_Rate,SB_Qty,SB_Amount,SB_BookDate,SB_Premium from SupplierSeedBooking join variety on vr_code=SB_Variety join SeedSupplier on SUP_Code=SB_Sup_Code where SB_Code='" + SBookingCode + "' ";

            return get_data_row( sql);
        }
        public DataSet selectSupplierSeedBookAll(string SBcode, string SupCode, string SupName)
        {
            string query = "Select SB_Code,SB_Sup_Code,SUP_Name,SB_Variety,vr_name,SB_Rate,SB_Qty,SB_Amount,SB_BookDate,SB_Premium from SupplierSeedBooking join variety on vr_code=SB_Variety join SeedSupplier on SUP_Code=SB_Sup_Code where isnull(SB_Code,'') like @SBcode and isnull(SB_Sup_Code,'') like @SupCode and isnull(SUP_Name,'') like @SupName ";
            return get_data_set(query, Parameter("@SBcode", "%" + SBcode.Trim() + "%"), Parameter("@SupCode", "%" + SupCode.Trim() + "%"), Parameter("@SupName", "%" + SupName.Trim() + "%"));
        }

        public void Start(string Supcode, string VarietyCode, string Quantity, string Rate, string Amount, DateTime BookingDate, string Premium)
        {
            data.Clear();
            data.Add("SB_Sup_Code", Supcode);
            data.Add("SB_Variety", VarietyCode);
            data.Add("SB_Qty", Quantity);
            data.Add("SB_Rate", Rate);
            data.Add("SB_Amount", Amount);
            data.Add("SB_BookDate",BookingDate.ToString("MM/dd/yyyy"));
            data.Add("SB_Status", "0");
            data.Add("SB_Premium", Premium);
            data.Add("cr_by", Constr.currentuser);
            data.Add("cr_date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }
        public void Start(string SBCode,string Supcode, string VarietyCode, string Quantity, string Rate, string Amount, DateTime BookingDate, string Premium, bool isupdate)
        {
            data.Clear();
            data.Add("SB_Code", SBCode, true);
            data.Add("SB_Sup_Code", Supcode);
            data.Add("SB_Variety", VarietyCode);
            data.Add("SB_Qty", Quantity);
            data.Add("SB_Rate", Rate);
            data.Add("SB_Amount", Amount);
            data.Add("SB_BookDate", BookingDate.ToString("MM/dd/yyyy"));
            data.Add("SB_Status", "0");
            data.Add("SB_Premium", Premium);
            data.Add("up_by", Constr.currentuser);
            data.Add("up_date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }

        public void deleteby(string SBcode)
        {
            data.Clear();
            data.Add("SB_Code", SBcode, true);
        }
    }
}
