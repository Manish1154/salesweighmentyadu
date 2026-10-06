using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes.comman;
namespace VibrantLib.Classes
{
    public class OtherWmntQuery
    {
        public DataSet TokenData(string Token, string Truck, string Gross, string Tare, string NetWt, string Item, string PName, string PCode, DateTime Tkdt, DateTime GDate, DateTime TDate)
        {
            string Condition = "";
            if (Tkdt != new DateTime())
            {
                Condition += " and CAST(oth_Token_Date AS DATE)='" + Tkdt.ToString("dd-MMM-yyyy") + "'";
            }
            if (GDate != new DateTime())
            {
                Condition += " and CAST(Oth_Gross_date AS DATE)='" + GDate.ToString("dd-MMM-yyyy") + "'";
            }
            if (TDate != new DateTime())
            {
                Condition += " and CAST(oth_Tare_date AS DATE)='" + TDate.ToString("dd-MMM-yyyy") + "'";
            }
            if (Token.Trim().Length > 0)
            {
                Condition += " and Oth_No=" + Token;
            }
            if (PName.Trim().Length > 0)
            {
                Condition += " and oth_party_name='" + PName + "'";
            }
            if (PCode.Length > 0)
            {
                Condition += " and oth_supplier='" + PCode + "'";
            }
            if (Item.Trim().Length > 0)
            {
                Condition += " and oth_item=" + Item;
            }
            if (Truck.Trim().Length > 0)
            {
                Condition += " and Oth_truck='" + Truck + "'";
            }
            if (Gross.Length > 0 && Gross != "0.000")
            {
                Condition += " and Oth_Gross='" + Gross + "'";
            }
            if (Tare.Length > 0 && Tare != "0.000")
            {
                Condition += " and Oth_tare='" + Tare + "'";
            }
            if (NetWt.Length > 0 && NetWt != "0.000")
            {
                Condition += " and Oth_Gross-Oth_tare ='" + NetWt + "'";
            }
            string Query = @"select Oth_No,Format(oth_Token_Date,'dd-MM-yyyy')oth_Token_Date,Oth_Token_Time,Oth_truck,format(Oth_Gross,'0.00')Oth_Gross,Format(Oth_Gross_date,'dd-MM-yyyy')Oth_Gross_date,Oth_Gross_Time,format(Oth_tare,'0.00')Oth_tare,Format(oth_Tare_date,'dd-MM-yyyy')oth_Tare_date,oth_tare_Time,Oth_Driver,oth_Add,Oth_wmnt_Type,oth_narration,
            oth_item,oth_50_bags,oth_100_bags,oth_supplier,oth_party_name,(case when oth_gross>0 and oth_tare>0 then (oth_gross-oth_tare) else 0 end) as netWt,OTH_TR_BIMG,OTH_TR_FIMG,OTH_GR_BIMG,OTH_GR_FIMG,OTH_TOK_FIMG,OTH_TOK_BIMG from VIB_OTHER_CANE where 1 = 1 " + Condition;
            Query += " ORDER BY Oth_No";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }

        public DataSet TokenData_ForExit(string Token)
        {
            string Query = @"select Oth_No,oth_card_no,Format(oth_Token_Date,'dd-MM-yyyy')oth_Token_Date,Oth_Token_Time,Oth_truck,cast(Oth_Gross as numeric(18,2))Oth_Gross,Format(Oth_Gross_date,'dd-MM-yyyy')Oth_Gross_date,Oth_Gross_Time,cast(Oth_tare as numeric(18,2))Oth_tare,Format(oth_Tare_date,'dd-MM-yyyy')oth_Tare_date,oth_tare_Time,Oth_Driver,oth_Add,Oth_wmnt_Type,oth_narration,
            oth_item,oth_50_bags,oth_100_bags,oth_supplier,oth_party_name,cast((case when oth_gross>0 and oth_tare>0 then (oth_gross-oth_tare) else 0 end) as numeric(18,2)) as netWt,OTH_TR_BIMG,OTH_TR_FIMG,OTH_GR_BIMG,OTH_GR_FIMG from VIB_OTHER_CANE where  Oth_No="+ Token;
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }

        public string Itemname(string Code)
        {
            string query = "select it_desc from VIB_OTHER_ITEM where it_code=" + Code + "";
            return oracle.OracleDb.get_String(query, Constr.constr);
        }
        public bool Update_Data(string Token, string Truck, string Gross, string tare, string Addres, string Item, string Naration, string PCODE, string Party, string wmnt, string Driver,DateTime dtTare,string TMTare,DateTime dtGross, DateTime dtTOken)
        {
            DateTime dtLocalTare = new DateTime();
            if (GWControl.OTH_CRUSHING_DATE_IMPLEMENT == 1)
            {
                if (dtTare.TimeOfDay >= GWControl.CheDateTime)
                {
                    dtLocalTare = dtTare;
                }
                else
                {
                    dtLocalTare = dtTare.AddDays(1);                   
                }
            }
            else
            {
                dtLocalTare = dtTare;
            }
            bool s = false;
            string query = "Update VIB_OTHER_CANE set Oth_truck='" + Truck + "',oth_Add='" + Addres + "',oth_item='" + Item + "',oth_supplier='" + PCODE + "',oth_party_name='" + Party + "',Oth_Driver='" + Driver + "',OTH_TOKEN_DATE='"+ dtTOken.ToString("yyyy-MM-dd") + "',OTH_TOKEN_TIME='" + dtTOken.ToString("HHmm") + "',OTH_TOKENDATETIME='" + dtTOken.ToString("yyyy-MM-dd HH:mm:ss") + "',OTH_GROSS_DATE='" + dtGross.ToString("dd-MM-yyyy") + "', OTH_GROSS_TIME='" + dtGross.ToString("HHmm") + "',OTH_GROSSDATETIME='" + dtGross.ToString("yyyy-MM-dd HH:mm:ss") + "' where Oth_No='" + Token + "'";
            int i = oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            if (i > 0)
            {
                s = true;
            }
            return s;
        }
        public bool Update_Data(string Token, string Truck, string Gross, string tare, string Addres, string Item, string Naration, string Party, string wmnt, string Driver, DateTime dtTare, string TMTare, DateTime dtGross, DateTime dtTOken,string PCODE)
        {
            DateTime dtLocalTare = new DateTime();
            if (GWControl.OTH_CRUSHING_DATE_IMPLEMENT == 1)
            {
                if (dtTare.TimeOfDay >= GWControl.CheDateTime)
                {
                    dtLocalTare = dtTare;
                }
                else
                {
                    dtLocalTare = dtTare.AddDays(1);
                }
            }
            else
            {
                dtLocalTare = dtTare;
            }
            bool s = false;
            string query = "Update VIB_OTHER_CANE set Oth_truck='" + Truck + "', Oth_Gross='" + Gross + "',Oth_tare='" + tare + "',oth_Add='" + Addres + "',oth_item='" + Item + "',oth_narration='" + Naration + "',oth_supplier='" + PCODE + "',oth_party_name='" + Party + "',Oth_wmnt_Type='" + wmnt + "',Oth_Driver='" + Driver + "' ,oth_Tare_date='" + dtTare.ToString("dd-MMM-yyyy") + "',oth_tare_Time='" + TMTare + "',oth_taredatetime='"+dtLocalTare.ToString("yyyy-MM-dd HH:mm:ss")+ "' ,OTH_TOKEN_DATE='" + dtTOken.ToString("yyyy-MM-dd") + "',OTH_TOKEN_TIME='" + dtTOken.ToString("HHmm") + "',OTH_TOKENDATETIME='" + dtTOken.ToString("yyyy-MM-dd HH:mm:ss") + "',OTH_GROSS_DATE='" + dtGross.ToString("yyyy-MM-dd") + "', OTH_GROSS_TIME='" + dtGross.ToString("HHmm") + "',OTH_GROSSDATETIME='" + dtGross.ToString("yyyy-MM-dd HH:mm:ss") + "' where Oth_No='" + Token + "'";
            int i = oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            if (i > 0)
            {
                s = true;
            }
            return s;
        }
        public bool Insert_Log(string Token, string OldVal, string NewVal, string User, string FIELD)
        {
            bool s = false;
            string query = "Insert into OTH_CANE_LOG(ot_token,ot_old_value,ot_new_value,OT_UP_BY,OT_FIELD,OT_MAC_ADD,OT_L_IP,OT_I_IP,OT_COM_NAME,OT_CPU_NO)values('" + Token + "','" + OldVal + "','" + NewVal + "','" + User + "','" + FIELD + "','" + GWControl.MACAddress + "','" + GWControl.LocalIPAddress + "','" + GWControl.InternetIP + "','" + GWControl.HostName + "','" + GWControl.CPUID + "')";
            int i = oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            if (i > 0)
            {
                s = true;
            }
            return s;
        }
        public string FindPartyName(string Code)
        {
            return oracle.OracleDb.get_String("select vd_name from VIB_OTH_VENDOR where vd_code='" + Code + "'", Constr.constr);
        }
        public string FindPAddress(string Code)
        {
            return oracle.OracleDb.get_String("select VD_ADD1 from VIB_OTH_VENDOR where vd_code='" + Code + "'", Constr.constr);
        }

    }
}
