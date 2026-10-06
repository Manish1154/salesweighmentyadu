using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using sql_san;

namespace VibrantLib.Classes
{
   public class Loan :comman.Comman
    {
        public Loan()
        {
            TableName = "Loan";  
        }
        public DataRow selectLoanById(string LoanID)
        {
            string sql = "SELECT Lo_ID,Lo_Qty,Lo_VillCode,v_name,Lo_GrowerCode,g_name,g_father,LT_LoanTName,Lo_Type,Lo_Amount,Lo_Document,Lo_Appby,u_name,Lo_LoanDate,Lo_GurVill,Lo_GurGrower from View_Loan where Lo_ID='" + LoanID + "' ";

            return get_data_row( sql);
        }
        public DataSet selectLoanAll(string VillCode,string GrowerCode)
        {
            string query = "SELECT Lo_ID,Lo_VillCode,v_name,Lo_GrowerCode,g_name,g_father,LT_LoanTName,Lo_Type,Lo_Amount,Lo_RecAmount,Lo_Qty,Lo_Document,Lo_Appby,u_name,Lo_LoanDate,Lo_GurVill,Lo_GurGrower from View_Loan where Lo_VillCode = @Lo_VillCode and Lo_GrowerCode = @Lo_GrowerCode";
            return get_data_set(query, Parameter("@Lo_VillCode",   VillCode), Parameter("@Lo_GrowerCode",  GrowerCode));
        }

        public void Start(string VillCode, string Grower, string LoanType, DateTime LDate,string LAmount,string LDocument,string AppBy,string GurVill,string GurGrower,string Qty,string OldSeason, string OldVill, string OldGrow, string OldHeadType, string OldBal, string OldDoc,DateTime oldLoanDate)
        {
            data.Clear();
            data.Add("Lo_VillCode", VillCode);
            data.Add("Lo_GrowerCode", Grower);
            data.Add("Lo_Type", LoanType);
            data.Add("Lo_Qty", Qty);           
            data.Add("Lo_LoanDate", LDate.ToString("MM/dd/yyyy"));
            data.Add("Lo_Amount", LAmount);
            data.Add("Lo_Document", LDocument);
            data.Add("Lo_Appby", AppBy);
            data.Add("Lo_GurVill", GurVill);
            data.Add("Lo_GurGrower", GurGrower);

            if (OldVill.Trim().Length < 1)
            {
                data.Add("Lo_OldVill", VillCode);
            }
            else
            {
                data.Add("Lo_OldVill", OldVill);
            }
            if (OldGrow.Trim().Length < 1)
            {
                data.Add("Lo_OldGrower", Grower);
            }
            else
            {
                data.Add("Lo_OldGrower", OldGrow);
            }
            string Seasion = get_text_data("Select Convert(varchar,YEAR(S_SeasonStartDate))+'-'+convert(varchar,YEAR(S_SeasonStartDate)+1) from Season");
            if (OldSeason.Trim().Length < 1)
            {
                data.Add("Lo_OldSeason", Seasion);
            }
            else
            {
                data.Add("Lo_OldSeason", OldSeason);
            }

            if (OldHeadType.Trim().Length < 1)
            {
                data.Add("Lo_OldHead", LoanType);
            }
            else
            {
                data.Add("Lo_OldHead", OldHeadType);
            }

            if (OldDoc.Trim().Length < 1)
            {
                data.Add("Lo_OldDocument", LDocument);
            }
            else
            {
                data.Add("Lo_OldDocument", OldDoc);
            }

            decimal Amount;
            decimal.TryParse(OldBal.Trim(), out Amount);
            if (Amount == 0)
            {
                data.Add("Lo_OldBal", LAmount);
            }
            else
            {
                data.Add("Lo_OldBal", OldBal);
            }
            if (oldLoanDate==new DateTime() )
            {
                data.Add("Lo_OldLoanDate", LDate.ToString("MM/dd/yyyy"));
            }
            else
            {
                data.Add("Lo_OldLoanDate", oldLoanDate.ToString("MM/dd/yyyy"));
            }


            data.Add("Lo_Cr_by", Constr.currentuser);
            data.Add("Lo_Cr_Date", true);            
        }

        public void Start(string LID, string VillCode, string Grower, string LoanType, DateTime LDate, string LAmount, string LDocument, string AppBy, string GurVill, string GurGrower, string Qty, string OldSeason, string OldVill, string OldGrow, string OldHeadType, string OldBal, string OldDoc, DateTime oldLoanDate)
        {
            data.Clear();
            data.Add("Lo_ID",LID,true);
            data.Add("Lo_VillCode", VillCode);
            data.Add("Lo_GrowerCode", Grower);
            data.Add("Lo_Type", LoanType);
            data.Add("Lo_LoanDate", LDate.ToString("MM/dd/yyyy"));
            data.Add("Lo_Amount", LAmount);
            data.Add("Lo_Document", LDocument);
            data.Add("Lo_Qty", Qty);
            data.Add("Lo_Appby", AppBy);
            data.Add("Lo_GurVill", GurVill);
            data.Add("Lo_GurGrower", GurGrower);


            if (OldVill.Trim().Length < 1)
            {
                data.Add("Lo_OldVill", VillCode);
            }
            else
            {
                data.Add("Lo_OldVill", OldVill);
            }

            if (OldGrow.Trim().Length < 1)
            {
                data.Add("Lo_OldGrower", Grower);
            }
            else
            {
                data.Add("Lo_OldGrower", OldGrow);
            }

            string Seasion = get_text_data("Select Convert(varchar,YEAR(S_SeasonStartDate))+'-'+convert(varchar,YEAR(S_SeasonStartDate)+1) from Season");
            if (OldSeason.Trim().Length < 1)
            {
                data.Add("Lo_OldSeason", Seasion);
            }
            else
            {
                data.Add("Lo_OldSeason", OldSeason);
            }

            if (OldHeadType.Trim().Length < 1)
            {
                data.Add("Lo_OldHead", LoanType);
            }
            else
            {
                data.Add("Lo_OldHead", OldHeadType);
            }

            decimal Amount;
            decimal.TryParse(OldBal.Trim(), out Amount);
            if (Amount == 0)
            {
                data.Add("Lo_OldBal", LAmount);
            }
            else
            {
                data.Add("Lo_OldBal", OldBal);
            }

            if (OldDoc.Trim().Length < 1)
            {
                data.Add("Lo_OldDocument", LDocument);
            }
            else
            {
                data.Add("Lo_OldDocument", OldDoc);
            }

            if (oldLoanDate == new DateTime())
            {
                data.Add("Lo_OldLoanDate", "01/01/1900");
            }
            else
            {
                data.Add("Lo_OldLoanDate", oldLoanDate.ToString("MM/dd/yyyy"));
            }

            data.Add("Lo_Up_by", Constr.currentuser);
            data.Add("Lo_Up_Date", true);
        }
        public void deleteby(string LID)
        {
            data.Clear();
            data.Add("Lo_ID", LID, true);
        }

        public void Start(string LoID, DateTime LDate, string DAmount, string dedDocument, string DedDescription,string Type)
        {
            data.Clear();
            data.Add("LR_LoID", LoID);
            data.Add("LR_Date", LDate.ToString("MM/dd/yyyy"));
            data.Add("LR_Amount", DAmount);
            data.Add("LR_Document", dedDocument);
            data.Add("LR_Description", DedDescription);
            data.Add("LR_Type", Type);
        }

        public void Start(string LoID, string VillCode, string GroCode, string LAmount, string LDocument, string Description, string OldVillCode, string OldGroCode, string OldLAmount, string OldLDocument)
        {
            data.Clear();
            data.Add("Lo_ID", LoID, true);
            data.Add("Lo_VillCode", VillCode);
            data.Add("Lo_GrowerCode", GroCode);
            data.Add("Lo_Amount", LAmount);
            data.Add("Lo_Document", LDocument);
            //data.Add("Lo_OldDescription", Description);
            data.Add("Lo_OldVill", OldVillCode);
            data.Add("Lo_OldGrower", OldGroCode);
            data.Add("Lo_OldDocument", OldLDocument);
            data.Add("Lo_OldBal", OldLAmount);
        }

        public string getVillageName(string code)
        {
            return get_text_data("Select V_Name from Village where V_Code=@code", Parameter("code",code));
        }

        public DataRow getGrowerData(string Vill, string grow)
        {
            return get_data_row("Select g_Name,g_father from  Grower Where g_code=@code and g_vill=@vill",Parameter("@code", grow), Parameter("@vill", Vill));
        }

        public string getHeaderName(string Code)
        {
            return get_text_data("Select LT_LoanTName from LoanType where LT_LoanTCode=@code", Parameter("@code", Code));
        }

        public DataRow getLoanByID(string ID)
        {
            return get_data_row("Select Lo_OldVill, Lo_OldGrower,g_name,g_father, Lo_OldDocument, Lo_OldSeason, Lo_OldHead, Lo_OldBal, Lo_OldLoanDate from Loan join Grower on g_code=Lo_OldGrower and g_vill=Lo_OldVill where Lo_ID=@code", Parameter("@code", ID));
        }

        public DataTable GetLoanDetails()
        {
            return get_data_set("Select Lo_GrowerCode,Lo_VillCode,Lo_Amount,Lo_RecAmount,Lo_Type,LT.LT_LoPriority,Lo_ID from Loan Lo join LoanType LT on LT_LoanTCode=Lo_Type where  (Lo_Amount-Lo_RecAmount)>0 Order by  LT.LT_LoPriority").Tables[0];
        }

        public bool UPdateLoanRecover(double RecoverAmt,string LoanID)
        {
            bool s = false;
            if (execute_non_query("Update Loan Set Lo_RecAmount=(Lo_RecAmount+" + RecoverAmt + ") where Lo_ID='" + LoanID + "'"))
            {
                s = true;
            }
            return s;
        }

        public bool UPDateLoanReverse(string RecoverAmt,string LoanID)
        {
            bool s = false;
            if (execute_non_query("Update Loan Set Lo_RecAmount=(Lo_RecAmount-" + RecoverAmt + ") where Lo_ID='" + LoanID + "'"))
            {
                s=true;
            }
            return s;
        }
       
    }
}
