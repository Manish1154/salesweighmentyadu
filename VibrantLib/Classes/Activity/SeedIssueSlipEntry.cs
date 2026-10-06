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
public class SeedIssueSlipEntry:comman.Comman
    {

        public SeedIssueSlipEntry()
        {

        }

        public DataRow selectSeedReservationById(string issue_no)
        {
            string query = "Select * From Seed_issue_slip_entry where issue_no=" + issue_no + "";  
            return get_data_row( query);  
        }
        public void Start(string issue_no, DateTime issue_date, string vill, string grower, string r_vill, string r_grower, string r_officer, string r_quantity, string r_amount, string gate_pass_no, string cash_paid, string sale_amount, string season)
        {
            data.Add("issue_no", issue_no, true);  
            data.Add("issue_date", issue_date.ToString("MM/dd/yyyy"));  
            data.Add("vill", vill);  
            data.Add("grower", grower);  
            data.Add("r_vill", r_vill);  
            data.Add("r_grower", r_grower);  
            data.Add("r_officer", r_officer);  
            data.Add("r_quantity", r_quantity);  
            data.Add("r_amount", r_amount);  
            data.Add("gate_pass_no", gate_pass_no);  
            data.Add("cash_paid", cash_paid);  
            data.Add("sale_amount", sale_amount);  
            data.Add("season", season);  

        }

        public DataSet selectSeedisueslipEntryAll(string vill, string VillCode, string GROWCODE)
        {
            string sql = "Select Seed_issue_slip_entry.issue_no,Seed_issue_slip_entry.issue_date,Seed_issue_slip_entry.vill as SupplierVillage,Seed_issue_slip_entry.grower as SupplierGrowerCode ,Seed_issue_slip_entry.r_vill as ReceiverVillCode,Seed_issue_slip_entry.r_grower as ReceiverGrowerCode,Seed_issue_slip_entry.r_quantity as Quantity,Seed_issue_slip_entry.r_amount as Amount,"+

"(select v_name from Village where v_code=Seed_issue_slip_entry.vill) as SupplierVillageName,"+
"(select g_name from Grower where g_code=Seed_issue_slip_entry.grower) as SupplierGrowerName,"+
"(select v_name from Village where v_code=Seed_issue_slip_entry.r_vill) as ReceiverVillageName,"+
"(select g_name from Grower where g_code=Seed_issue_slip_entry.r_grower) as ReceiverGrowerName from Seed_issue_slip_entry where 1=1";  

            if (!string.IsNullOrEmpty(vill))
            {
                sql = sql + "and Seed_issue_slip_entry.vill like '" + vill + "%'";  
            }
            if (!string.IsNullOrEmpty(VillCode))
            {
                sql = sql + "and  Seed_issue_slip_entry.vill like '" + VillCode + "%'";  
            }
            if (!string.IsNullOrEmpty(GROWCODE))
            {
                sql = sql + "and  Seed_issue_slip_entry.grower  like '" + GROWCODE + "%'";  
            }

            return get_data_set( sql);  

        }
        public void deleteby(string issue_no)
        {
            data.Add("issue_no", issue_no, true);  


        }
    }
}
