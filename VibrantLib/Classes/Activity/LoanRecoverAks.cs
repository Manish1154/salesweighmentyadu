using sql_san;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    public class LoanRecoverAks : comman.Comman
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
            return get_data_set("Select LM_CODE LoanType,LM_DESC Name,L_AMOUNT LoanAmount,L_LOAN_R RecAmount,CONVERT(varchar,L_LOANDT,103) LoanDate,L_DOCNO DocumentNo from Loans  join LOAN_TYPE on LM_CODE=L_TYPE where L_VILL=@vill and L_GROW=@code", Parameter("@vill", Vill), Parameter("@code", Code)).Tables[0];
        }

        public System.Data.DataRow getLoanDataById(string VillCode,string GrowCode,string LoanType,string LoanDate)
        {
            return get_data_row("Select LM_CODE,LM_DESC,L_LOANDT,L_DOCNO,(L_AMOUNT-L_LOAN_R)Balance from Loans  join LOAN_TYPE on LM_CODE=L_TYPE where  L_VILL=@vill and L_GROW=@code and LM_CODE=@Ltype and CONVERT(varchar,L_LOANDT,103)=@LDate", Parameter("@vill", VillCode), Parameter("@code", GrowCode), Parameter("@Ltype", LoanType), Parameter("@LDate", LoanDate));
        }

        public string getMaxVoucherID()
        {
            return get_text_data("Select isnull(max(LD_VOUCHER_NO),0)+1 from LOANDED ");
        }

        public string getLDPSHEETNO()
        {
            string s = get_text_data("Select isnull(max(LD_PSHEET),0)+1 from LOANDED ");
            if(Convert.ToInt32(s)<1000)
            {
                s = "1001";
            }
            return s;
        }
        public System.Data.DataRow getGrowerDataByUnicode(string code)
        {
            return get_data_row("Select g_vill,g_code from  Grower where G_UNIQUE_CODE=@code", Parameter("@code", code));
        }

        //public bool RecoverLoan(string LoanType, string RecAmount, string LDPSHEET,string LDPurNo, DateTime dtRecDate, string VillCode, string GroCode, string Soc,string VoucherNo, DateTime dtAdviceFrom, DateTime dtAdviceTO, DateTime dtLoanDate, string Docno, string Dec, string cash_R,string UserName)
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
        //            string query = "INSERT INTO LOANDED (LD_TYPE,LD_AMOUNT,LD_PSHEET,LD_PDATE,LD_VILL,LD_GROW,LD_SOC,LD_DOCNO,ld_purno,ld_ldate,ld_Description,ld_Oprlog,LD_VOUCHER_NO,ld_adv_period_from,ld_adv_period_to) VALUES('" + LoanType + "','" + RecAmount + "','" + LDPSHEET + "','" + dtRecDate.ToString("MM/dd/yyyy") + "','" + VillCode + "','" + GroCode + "','" + Soc + "','" + Docno + "','" + LDPurNo + "','" + dtLoanDate.ToString("MM/dd/yyyy") + "','" + Dec + "','"+UserName+"','" + VoucherNo + "','" + AdviceFrom + "','" + AdviceTo + "')";
        //            execute_non_query(sqlTran, query);
        //           query = "update Loans set L_LOAN_R=L_LOAN_R+'" + RecAmount.ToString() + "',L_Cash_R=L_Cash_R+'" + cash_R + "' where L_VILL='" + VillCode + "' and L_GROW='" + GroCode + "' and L_TYPE='" + LoanType + "' and L_LOANDT='" + dtLoanDate.ToString("MM/dd/yyyy") + "'";
        //           execute_non_query(sqlTran, query);
        //            //// cmd = new SqlCommand();
        //            //// cmd.Connection = connection;
        //            //// cmd.Transaction = sqlTran;
        //            //query = "UPDATE  Numeric_Parameter SET  NP_VALUE="+VoucherNo+"  where NP_ID=3";
        //            //cmd.ExecuteNonQuery();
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
    }
}
