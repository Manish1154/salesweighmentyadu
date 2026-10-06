using sql_san;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    public class LoanRecover : comman.Comman
    {

        public string getVillageName(string code)
        {
            return get_text_data("Select V_name from Village Where v_code=@code", Parameter("@code", code));
        }
        public System.Data.DataRow getGowerData(string vill, string grow)
        {
            return get_data_row("Select g_name,g_father,g_soc_cd from grower Where g_code=@code and g_vill=@vill", Parameter("@vill", vill), Parameter("@code", grow));
        }

        public System.Data.DataTable getAllLoan(string Vill, string Code)
        {
            return get_data_set("Select  lo_id ID,LT_LoanTCode LoanType,LT_LoanTName TypeName,Lo_Amount LoanAmount,Lo_RecAmount RecAmount from Loan  join LoanType on Lo_Type=LT_LoanTCode where Lo_VillCode=@vill and Lo_GrowerCode=@code", Parameter("@vill", Vill), Parameter("@code", Code)).Tables[0];
        }

        public System.Data.DataRow getLoanDataById(string Lo_Id)
        {
            return get_data_row("Select LT_LoanTCode,LT_LoanTName,Lo_LoanDate,Lo_Document,(Lo_Amount-Lo_RecAmount)Balance from Loan l join LoanType lt on l.Lo_Type=lt.LT_LoanTCode where Lo_ID=@id", Parameter("@id", Lo_Id));
        }

        public string getMaxVoucherID()
        {
            return get_text_data("Select isnull(NP_VALUE,0)+1 from Numeric_Parameter where NP_ID=3");
        }

        public System.Data.DataRow getGrowerDataByUnicode(string code)
        {
            return get_data_row("Select g_vill,g_code from  Grower where g_Uni_Code=@code", Parameter("@code", code));
        }

        //public bool RecoverLoan(string LoanType, string RecAmount, DateTime dtRecDate, string VillCode, string GroCode, string Soc, string LoanId, string VoucherNo, DateTime dtAdviceFrom, DateTime dtAdviceTO, DateTime dtLoanDate,string Docno,string Dec)
        //{
        //    bool Opration = false;          
        //    //// using (SqlConnection connection = new SqlConnection(Constr.constr))
        //    {
        //        ////connection.Open();
        //        SqlTransaction sqlTran = connectionpool.sqlpool[ConIndex].BeginTransaction();
        //        try
        //        {
        //            //// SqlCommand // cmd = new SqlCommand();
        //            //// cmd.Connection = connection;
        //            //// cmd.Transaction = sqlTran;
        //            string AdviceFrom, AdviceTo;
        //            if (dtAdviceFrom == new DateTime())
        //            {
        //                AdviceFrom = "01/01/1900";
        //            }
        //            else
        //            {
        //                AdviceFrom = dtAdviceFrom.ToString("MM/dd/yyyy");
        //            }
        //            if (dtAdviceTO == new DateTime())
        //            {
        //                AdviceTo = "01/01/1900";
        //            }
        //            else
        //            {
        //                AdviceTo = dtAdviceTO.ToString("MM/dd/yyyy");
        //            }
        //            string query = "INSERT INTO Loan_Ded (LD_TYPE,LD_AMOUNT,LD_PSHEET,LD_PDATE,LD_VILL,LD_GROW,LD_SOC,LD_DOCNO,ld_loan,ld_purno,LD_Date,ld_adv_period_from,ld_adv_period_to,ld_cr_by,ld_des) VALUES('" + LoanType + "','" + RecAmount + "','" + VoucherNo + "','" + dtRecDate.ToString("MM/dd/yyyy") + "','" + VillCode + "','" + GroCode + "','" + Soc + "','" + Docno + "','" + LoanId.ToString() + "','0','" + dtLoanDate.ToString("MM/dd/yyyy") + "','" + AdviceFrom+ "','" + AdviceTo + "',"+Constr.currentuser+",'"+Dec+"')";
        //            execute_non_query(sqlTran, query);
        //            //// cmd = new SqlCommand();
        //            //// cmd.Connection = connection;
        //            //// cmd.Transaction = sqlTran;
        //            query = "update Loan set Lo_RecAmount=Lo_RecAmount+'" + RecAmount.ToString() + "',Lo_Up_by=" + Constr.currentuser + ",Lo_Up_Date=getdate() where Lo_ID='" + LoanId.ToString() + "'";
        //            execute_non_query(sqlTran, query);
        //            //// cmd = new SqlCommand();
        //            //// cmd.Connection = connection;
        //            //// cmd.Transaction = sqlTran;
        //            query= "UPDATE  Numeric_Parameter SET  NP_VALUE="+VoucherNo+"  where NP_ID=3";
        //            execute_non_query(query);
        //            sqlTran.Commit();
        //            Opration = true;
        //        }
        //        catch
        //        {
        //            sqlTran.Rollback();
        //            Opration = false;
        //        }
        //    }
        //    return Opration;
        //}

        public string getRecoverLoanId()
        {
            return get_text_data("Select MAX(LD_ID) from Loan_Ded");
        }
        public System.Data.DataTable getPrintVoucherData(string LoanDedId)
        {
            string Hearder = get_text_data("Select UnitName from Unit where UnitID=1");
            string Year = get_text_data("Select convert(varchar,year(s_seasonStartDate))+'-'+convert(varchar,year(s_seasonStartDate)+1) from Season");
            return get_data_set("Select '" + Hearder + "' as Hearder,'" + Year + "' as Year,  v_code,v_name,g_code,g_name,g_father,CONVERT(varchar,Lo_LoanDate,103)Lo_Date ,CONVERT(varchar,GETDATE(),103)Cdate, LD_AMOUNT,((Lo_Amount+LD_AMOUNT)-(Lo_RecAmount))Lo_Amount, (Lo_Amount-Lo_RecAmount)BalAmount,LD_PSHEET,u_code,u_name  from Loan_Ded join Loan on Lo_ID=ld_loan join Village on LD_VILL=v_code join Grower on g_code=LD_GROW and g_vill=LD_VILL join Users on u_code=ld_cr_by where LD_ID=@id", Parameter("@id", LoanDedId)).Tables[0];
        }

        public string GetVoucherNo()
        {
            return get_text_data("Select Max(LR_ID) from LoanRecovery");
        }

        public bool InsertLoanDed(string LoanType,double RecoverAmt,int Sheetno ,string PayDate,string VillCode,string GrowCode ,string Society,string LoanID ,string MillPurNo ,string FromDate ,string TODate ,string User)
        {
            bool s = false;
            if (execute_non_query("insert into Loan_Ded(LD_TYPE, LD_AMOUNT, LD_PSHEET, LD_PDATE, LD_VILL, LD_GROW, LD_SOC, LD_DOCNO, ld_loan, ld_purno, LD_Date, ld_adv_period_from, ld_adv_period_to,ld_cr_by) values(" + LoanType + "," + RecoverAmt + "," + Sheetno + ",'" + PayDate + "'," + VillCode + "," + GrowCode + "," + Society + ",0," + LoanID + "," + MillPurNo + ",GetDate(),'" + FromDate + "','" + TODate + "'," + User + ")"))
            {
                s=true;
            }
            return s;
        }

        public bool DeleteLoanDedID(string LoanID)
        {
            bool s = false;
            if (execute_non_query("Delete from  Loan_Ded  where LD_ID='" + LoanID + "'"))
            {
                s=true;
            }
            return s;
        }

    }
}
