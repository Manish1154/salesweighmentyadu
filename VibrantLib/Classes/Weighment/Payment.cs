using sql_san;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Weighment
{
    public class Payment:comman.Comman
    {
        public Payment()
        {

        }
        public void GrowerPayment(string Society, string Center, string FromVill, string TillVill, DateTime FromDate, DateTime TillDate, DateTime PaymentDate, string StartPaySheetNo, string LastShNo, string PayCaneCategry, string AccNonAccHo, string GateNonGate, string AmtSMPAddTot, string BackPay,string UpdateData,string FromGrower,string TillGrower)
        {
            // using (SqlConnection connection = new SqlConnection(Constr.constr))
            {
                //connection.Open();
                // SqlCommand // cmd = new SqlCommand();
                // cmd.Connection = connection;
                //cmd.CommandType = CommandType.StoredProcedure;
                string query = "Proc_Payment";
                //SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
                //cmd.CommandTimeout = 1500;
                execute_Procedure(query,
                Parameter("@Society", Society),
                Parameter("@Center", Center),
                Parameter("@FromVill", FromVill),
                Parameter("@TillVill", TillVill),
                Parameter("@FromDate", FromDate),
                Parameter("@TillDate", TillDate),
                Parameter("@PaymentDate", PaymentDate),
                Parameter("@StartPaySheetNo", StartPaySheetNo),
                Parameter("@LastShNo", LastShNo),
                Parameter("@AccNonAccHo", AccNonAccHo),
                Parameter("@PayCaneCategry", PayCaneCategry),
                Parameter("@GateNonGate", GateNonGate),
                Parameter("@AmtSMPAddTot", AmtSMPAddTot),
                Parameter("@BackPay", BackPay),
                Parameter("@UpdateData", UpdateData),
                Parameter("@FromGrower", FromGrower),
                Parameter("@TillGrower", TillGrower));
                //
                
               //count = outCount.Value.ToString();
                //connection.Close();
            }
        }


        public void PURSUMM(string StartPaySheetNo)
        {
            // using (SqlConnection connection = new SqlConnection(Constr.constr))
            {
                //connection.Open();
                // SqlCommand // cmd = new SqlCommand();
                // cmd.Connection = connection;
                //cmd.CommandType = CommandType.StoredProcedure;
                string query = "PurSum";
                //SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
                //cmd.CommandTimeout = 1500;
                
                //cmd.Parameters.Add(outCount);
                //cmd.ExecuteScalar();
                execute_Procedure(query, Parameter("@@StartPaySheetNo", StartPaySheetNo));
                // count = outCount.Value.ToString();
                //connection.Close();
            }
        }

        public DataTable GetAdviseData(int SheetNo, string Header, string DateFrom, string DateTill, string Society, string FromCentre, string TillCentre, string FromVill, string TOVill, string FromGrow, string TOGrow, DateTime FromDate, DateTime TODate, string IncludeBacklog, string Gate, string AccHolORNonAccHol, string PaymentCateg, string PaySMP, string PayType)
        {
            StringBuilder strb = new StringBuilder();
            strb.Append("Select M_IND_NO,M_DATE,M_CENTRE,M_VILL,M_GROW,M_CATEG,Name,c_soc_cd, (M_AMOUNT- isnull(P.TOTDUEAMT,0)) as M_AMOUNT,isnull(P.TOTDUEAMT,0) as TOTDUEAMT ,isNull(P.P_PurNoSer,0) as PurNoSer,M_ADV_AMT,M_FinalWt, M_SMP_AMT,M_NUMBER,g_accnum,g_bankcd,g_name,g_father,so_name,b_name,v_name,M_MODE,md_name,'SheetNo'=" + SheetNo + ",'PayMent'=0.00,'PayAMT'=0.00,'RoundPayAMT'=0.00,'Loan'=0.00,'Header'='" + Header + "','FromD'='" + DateFrom + "'+' To '+'" + DateTill + "','RunDate'=GetDate() from ViewPayment M LEFT OUTER JOIN PurchySumAmt P ON M.M_NUMBER = P.P_MPUR_NO where c_soc_cd='" + Society + "' and M_CENTRE Between " + FromCentre + " and " + TillCentre + " and M_VILL between '" + FromVill + "' and '" + TOVill + "' and M_GROW between '" + FromGrow + "' and '" + TOGrow + "'  and CONVERT(nvarchar,M_DATE,111) between '" + FromDate.ToString("yyyy@#MM@#dd") + "' and '" + TODate.ToString("yyyy@#MM@#dd") + "'  ");
                if(IncludeBacklog.Trim()=="1")
                {
                    DataTable D = get_data_set("Select MIN(CONVERT(nvarchar,P_DATE_FR,111) )as MinDate,MAX(CONVERT(nvarchar,P_DATE_TO,111)) as MaxDate from PAYMENT").Tables[0];
                    strb.Append(" and CONVERT(nvarchar,M_DATE,111) between '" + D.Rows[0]["MinDate"].ToString() + "' and '" + D.Rows[0]["MaxDate"].ToString() + "'");
                }
                strb=strb.Replace("@#", "/");
                //if (txtCentre.Text == "0" || txtCentre.Text == "")
                //{
                   
                //}
                //else
                //{
                //    strb.Append(" and M_CENTRE ='"+txtCentre.Text.Trim()+"'");
                //}
                if (Gate == "1")
                {
                    strb.Append(" and M_CENTRE=800");
                }
                else if (Gate == "2")
                {
                    strb.Append(" and M_CENTRE !=800");
                }
                if (AccHolORNonAccHol.ToUpper() == "ACCOUNT HOLDER")
                {
                    strb.Append(" and g_accnum !='0'");
                }
                else if (AccHolORNonAccHol.ToUpper() == "NON ACCOUNT HOLDER")
                {
                    strb.Append(" and g_accnum ='0'");
                }
                if (PaymentCateg.ToUpper() != "" && PaymentCateg.ToUpper() != "ALL (W/O BURNT)" && PaymentCateg.ToUpper() != "ALL")
                {
                    string PayCategory = get_text_data("Select Code from Cane_type where Name='" + PaymentCateg.Trim() + "'");
                    strb.Append(" and M_CATEG =" + PayCategory.Trim() + "");
                }
                else if (PaymentCateg.ToUpper() == "ALL (W/O BURNT)")
                {
                    strb.Append(" and M_CATEG !='0'");
                }
                if (PaySMP.Trim() == "1")
                {
                    strb.Append(" and (M_SMP_AMT-(Select isnull(Sum(P_DUE_AMT),0) From PAYMENT where P_PayFlg='" + PayType + "'))>0");
                }
                else if (PaySMP.Trim() == "2")
                {
                    strb.Append(" and (M_AMOUNT-M_SMP_AMT-(Select isnull(Sum(P_DUE_AMT),0) From PAYMENT where P_PayFlg='" + PayType + "'))>0");
                }
                else if (PaySMP.Trim() == "3")
                {
                    strb.Append(" and (M_AMOUNT- isnull(P.TOTDUEAMT,0)) > 0");
                }
                strb.Append(" and M_PAY_LOCK=0");
                strb.Append(" order by M_DATE,M_NUMBER");
                return get_data_set(strb.ToString()).Tables[0];
        }

        public string GetSocietyDed(string VillCode,string GrowCode)
        {
            return get_text_data("Select Isnull(P_PrGroDedAmt,0) from PAYMENT where P_VILL_CD='" + VillCode + "' and P_GRO_CD='" + GrowCode + "' and  P_PrGroDedAmt>0");
        }

        public string GetPassBookDed(string VillCode,string GrowCode)
        {
            return get_text_data("Select Isnull(P_PrGroPassBAmt,0) from PAYMENT where P_VILL_CD='" + VillCode + "' and P_GRO_CD='" + GrowCode + "' and  P_PrGroPassBAmt>0");
        }

        public string GetPurCartDed(string VillCode,string GrowCode,string MillPur)
        {
            return get_text_data("Select Isnull(P_PrCartDedAmt,0) from PAYMENT where P_VILL_CD='" + VillCode + "' and P_GRO_CD='" + GrowCode + "' and P_MPUR_NO='" + MillPur + "' and  P_PrCartDedAmt>0");
        }

        public string GetPurTrolleyDed(string VillCode,string GrowCode,string MillPur)
        {
            return get_text_data("Select Isnull(P_PrTrolleyDedAmt,0) from PAYMENT where P_VILL_CD='" + VillCode + "' and P_GRO_CD='" + GrowCode + "' and P_MPUR_NO='" + MillPur + "' and  P_PrTrolleyDedAmt>0");
        }

        public string GetPurTruckDed(string VillCode,string GrowCode,string MillPur)
        {
            return get_text_data("Select Isnull(P_PrTruckDedAmt,0) from PAYMENT where P_VILL_CD='" + VillCode + "' and P_GRO_CD='" + GrowCode + "' and P_MPUR_NO='" + MillPur + "' and  P_PrTruckDedAmt>0");
        }

        public string GetOtherDed(string villCode,string GrowCode,string MillPur)
        {
            return get_text_data("Select Isnull(P_PrOtherDedAmt,0) from PAYMENT where P_VILL_CD='" + villCode + "' and P_GRO_CD='" + GrowCode + "' and P_MPUR_NO='" + MillPur + "' and  P_PrOtherDedAmt>0");
        }
       
        public string GetPurQuintalDed(string VillCode,string GrowCode,string MillPur)
        {
            return get_text_data("Select Isnull(P_PrQuintalDedAmt,0) from PAYMENT where P_VILL_CD='" + VillCode + "' and P_GRO_CD='" + GrowCode + "' and P_MPUR_NO='" + MillPur + "' and  P_PrQuintalDedAmt>0");
        }

        public bool InsertPayment(string MillPurNo,int Sheetno ,string PayDate,string VillCode,string GrowCode,string PaymentAmt ,double totLoan ,string FromDate,string TODate,string BankCode,string AccNum,string Society,string  PayType,string Centre,string FinalWT,string PurGroDed,string PurCartDed ,string PurTruckDed ,string PurTrolleyDed,string OtherAmtDed ,string PurQuintalDed ,string Adv,string loan ,double PrPurPayAmt ,string PassBookAmt ,string Mode,string PurNoSer,string User)
        {
            bool s = false;
            if (execute_non_query("insert into PAYMENT(P_MPUR_NO,P_SHEET,P_PAY_DATE,P_VILL_CD,P_GRO_CD,P_DUE_AMT,P_DED_AMT,P_DATE_FR,P_DATE_TO,P_BANK_CD,P_BANK_ACC,P_PAY_TYPE,P_ROAD_FUND,P_Soc_CD,P_RUN_DATE,P_PayFlg,P_Centre,P_FinWt,P_PrGroDedAmt,P_PrCartDedAmt,P_PrTruckDedAmt,P_PrTrolleyDedAmt,P_PrOtherDedAmt,P_PrQuintalDedAmt,P_PrPurAdvAmt,P_PrPurLoanAmt,P_PrPurPAYAMT,P_PrGroPassBAmt,P_Mode,P_PurNoSer,P_cr_by) values('" + MillPurNo + "'," + Sheetno + ",'" + PayDate + "','" + VillCode + "','" + GrowCode + "'," + PaymentAmt + ",'" + totLoan + "','" + FromDate + "','" + TODate + "','" + BankCode + "','" + AccNum + "','',0,'" + Society + "',GetDate()," + PayType + "," + Centre + "," + FinalWT + "," + PurGroDed + "," + PurCartDed + "," + PurTruckDed + "," + PurTrolleyDed + "," + OtherAmtDed + "," + PurQuintalDed + "," + Adv + "," + loan + "," + PrPurPayAmt + "," + PassBookAmt + "," + Mode + "," + PurNoSer + " +1," + User + ")"))
            {
                s=true;
            }
            return s;
        }

        public string getMaxPaySheetNo(string SocieyCode)
        {
            return get_text_data("Select Max(P_SHEET) from PAYMENT where P_Soc_CD='" + SocieyCode.Trim() + "'");
        }

        public DataTable GetGrowerWiseDed(string Header,string SocietyFrom,string SocietyTo,string CenterFrom,string CenterTo,string VillageFrom,string VillageTo,string GrowerFrom,string GrowerTo,string PayFrom,string PayTo,string BankFrom,string BankTO,DateTime FromDate,DateTime TillDate,int AccHo,bool Soc,bool cash,bool Mill)
        {
            string Loant = "";
            if(Soc)
            {
                Loant = "Soc";
            }
            else if (Mill)
            {
                Loant = "Mill";
            }
            else if(cash)
            {
                Loant = "Cash";
            }
            else
            {
                Loant = "All";
            }
            StringBuilder strb = new StringBuilder();
            //strb.Append("SELECT g_Uni_Code, SheetNo,M_VILL,M_GROW,g_accnum,c_soc_cd,M_CENTRE,g_name,v_name,RoadFund,g_father,LD_TYPE,LT_LoanTName,P_PrGroDedAmt,P_DED_AMT,P_BANK_CD,ISnull(LD_AMOUNT,0) as LD_AMOUNT,ISNULL(CashAmt,0) CashAmt,P_DATE_FR,P_DATE_TO,LD_Date,LO='" + Loant + "','Header'='" + Header + "','FromD'='" + FromDate.ToString("dd/MM/yyyy") + "'+' To '+'" + TillDate.ToString("dd/MM/yyyy") + "','RunDate'=GetDate(),isnull(case when LT_LoanTName='SOCIETY LOAN' then P_PrGroDedAmt+LD_AMOUNT else 0 end,0) PGSocAMT  From  View_LoanDeductionSummary where  c_soc_cd between " + SocietyFrom.Trim() + " and " + SocietyTo.Trim() + " and M_CENTRE between " + CenterFrom.Trim() + " and " + CenterTo.Trim() + " and M_VILL between " + VillageFrom.Trim() + " and  " + VillageTo.Trim() + " and M_GROW  between " + GrowerFrom.Trim() + " and " + GrowerTo.Trim() + " and SheetNo between " + PayFrom.Trim() + " and " + PayTo.Trim() + " and P_BANK_CD between " + BankFrom.Trim() + " and " + BankTO.Trim() + " and P_DATE_FR between '" + FromDate.ToString("yyyy@#MM@#dd") + "' and '" + TillDate.ToString("yyyy@#MM@#dd") + "' and P_DED_AMT>0  ");
            strb.Append("SELECT g_Uni_Code, SheetNo,M_VILL,M_GROW,g_accnum,c_soc_cd,M_CENTRE,g_name,v_name,RoadFund,g_father,LD_TYPE,LT_LoanTName,P_PrGroDedAmt,P_DED_AMT,P_BANK_CD,ISnull(LD_AMOUNT,0) as LD_AMOUNT,ISNULL(CashAmt,0) CashAmt,P_DATE_FR,P_DATE_TO,LD_Date,LO='" + Loant + "','Header'='" + Header + "','FromD'='" + FromDate.ToString("dd/MM/yyyy") + "'+' To '+'" + TillDate.ToString("dd/MM/yyyy") + "','RunDate'=GetDate(),isnull(case when LT_LoanTName='SOCIETY LOAN' then P_PrGroDedAmt+LD_AMOUNT else P_PrGroDedAmt end,0) PGSocAMT,isnull(case when LT_LoanTName!='SOCIETY LOAN' then LD_AMOUNT else 0 end,0) MillLoan  From  View_LoanDeductionSummary where  c_soc_cd between " + SocietyFrom.Trim() + " and " + SocietyTo.Trim() + " and M_CENTRE between " + CenterFrom.Trim() + " and " + CenterTo.Trim() + " and M_VILL between " + VillageFrom.Trim() + " and  " + VillageTo.Trim() + " and M_GROW  between " + GrowerFrom.Trim() + " and " + GrowerTo.Trim() + " and SheetNo between " + PayFrom.Trim() + " and " + PayTo.Trim() + " and P_BANK_CD between " + BankFrom.Trim() + " and " + BankTO.Trim() + " and P_DATE_FR between '" + FromDate.ToString("yyyy@#MM@#dd") + "' and '" + TillDate.ToString("yyyy@#MM@#dd") + "' and P_DED_AMT>0  ");
            strb = strb.Replace("@#", "/");
            if(cash)
            {
                strb.Append("  and CashAmt>0");
            }
            if (AccHo == 0)
            {
                strb.Append(" and g_accnum!='0'");
            }
            else if (AccHo == 1)
            {
                strb.Append(" and g_accnum='0'");
            }
            return get_data_set(strb.ToString()).Tables[0];
        }

        public DataTable GetPrintLoanDeduction(string Header,string SocietyFrom,string SocietyTo,string CenterFrom,string CenterTo,string VillageFrom ,string VillageTo,string GrowerFrom,string GrowerTo,string PayFrom,string PayTo,string BankFrom,string BankTO,DateTime FromDate,DateTime TillDate,int AccHo)
        {
            StringBuilder strb = new StringBuilder();
            strb.Append("SELECT SheetNo,M_VILL,M_GROW,g_accnum,c_soc_cd,M_CENTRE,g_name,v_name,RoadFund,g_father,LD_TYPE,LT_LoanTName,P_PrGroDedAmt,P_DED_AMT,P_BANK_CD,ISnull(LD_AMOUNT,0) as LD_AMOUNT,CashAmt,P_DATE_FR,P_DATE_TO,LD_Date,'Header'='" + Header + "','FromD'='" + FromDate.ToString("dd/MM/yyyy") + "'+' To '+'" + TillDate.ToString("dd/MM/yyyy") + "','RunDate'=GetDate()  From  View_LoanDeductionSummary where  c_soc_cd between " + SocietyFrom + " and " + SocietyTo + " and M_CENTRE between " + CenterFrom + " and " + CenterTo + " and M_VILL between " + VillageFrom + " and  " + VillageTo + " and M_GROW  between " + GrowerFrom + " and " + GrowerTo + " and SheetNo between " + PayFrom + " and " + PayTo + " and P_BANK_CD between " + BankFrom + " and " + BankTO + " and P_DATE_FR between '" + FromDate.ToString("yyyy@#MM@#dd") + "' and '" + TillDate.ToString("yyyy@#MM@#dd") + "'");
            strb = strb.Replace("@#", "/");
            if (AccHo == 0)
            {
                strb.Append(" and g_accnum!='0'");
            }
            else if (AccHo == 1)
            {
                strb.Append(" and g_accnum='0'");
            }
            return get_data_set(strb.ToString()).Tables[0];
        }

        public DataTable GetPaymentLedgar(string Header,string SocietyFrom,string SocietyTo,string CenterFrom,string CenterTo,string VillageFrom,string VillageTo,string GrowerFrom ,string GrowerTo,string PayFrom,string PayTo,string BankFrom,string BankTO,DateTime FromDate,DateTime TillDate,int AccHo)
        {
            StringBuilder strb = new StringBuilder();
            strb.Append("SELECT  SheetNo, M_NUMBER,P_PAY_DATE, M_VILL, M_GROW,g_father,M_DATE, PayMent, Loan, g_bankcd, g_accnum, c_soc_cd,SO_NAME, M_CENTRE,c_name,g_name,v_name,b_name,RoadFund,M_IND_NO,M_CATEG,Name,M_FinalWt,'Header'='" + Header + "','FromD'='" + FromDate.ToString("dd/MM/yyyy") + "'+' To '+'" + TillDate.ToString("dd/MM/yyyy") + "','RunDate'=GetDate()  From  ViewPaymentReport where  c_soc_cd between " + SocietyFrom + " and " + SocietyTo + " and M_CENTRE between " + CenterFrom + " and " + CenterTo + " and M_VILL between " + VillageFrom + " and  " + VillageTo + " and M_GROW  between " + GrowerFrom + " and " + GrowerTo + " and SheetNo between " + PayFrom + " and " + PayTo + " and g_bankcd between " + BankFrom + " and " + BankTO + " and P_DATE_FR between '" + FromDate.ToString("yyyy@#MM@#dd") + "' and '" + TillDate.ToString("yyyy@#MM@#dd") + "'");
            strb = strb.Replace("@#", "/");
            if (AccHo == 0)
            {
                strb.Append(" and g_accnum!='0'");
            }
            else if (AccHo == 1)
            {
                strb.Append(" and g_accnum='0'");
            }
            strb.Append(" order by M_DATE,M_NUMBER");
            return get_data_set(strb.ToString()).Tables[0];
        }

        public DataTable GetNonAccHolderAdvice(string Header,string SocietyFrom,string SocietyTo,string CenterFrom,string CenterTo,string VillageFrom,string VillageTo,string GrowerFrom,string GrowerTo,string PayFrom,string PayTo,string BankFrom,string BankTO,DateTime FromDate,DateTime TillDate,int AccHo)
        {
            StringBuilder strb = new StringBuilder();
            strb.Append("SELECT  SheetNo, M_NUMBER,P_PAY_DATE, M_VILL, M_GROW,g_father,M_DATE, PayMent, Loan,P_PrPurPAYAMT as PayAMT  ,P_PrPurPAYAMT as RoundPayAMT , g_bankcd, g_accnum, c_soc_cd,SO_NAME, M_CENTRE,c_name,g_name,v_name,b_name,RoadFund,M_IND_NO,M_CATEG,Name,M_FinalWt,'Header'='" + Header + "','FromD'='" + FromDate.ToString("dd/MM/yyyy") + "'+' To '+'" + TillDate.ToString("dd/MM/yyyy") + "','RunDate'=GetDate()  From  ViewPaymentReport where  c_soc_cd between " + SocietyFrom + " and " + SocietyTo + " and M_CENTRE between " + CenterFrom + " and " + CenterTo + " and M_VILL between " + VillageFrom + " and  " + VillageTo + " and M_GROW  between " + GrowerFrom + " and " + GrowerTo + " and SheetNo between " + PayFrom + " and " + PayTo + " and g_bankcd between " + BankFrom + " and " + BankTO + " and P_DATE_FR between '" + FromDate.ToString("yyyy@#MM@#dd") + "' and '" + TillDate.ToString("yyyy@#MM@#dd") + "'");
            strb = strb.Replace("@#", "/");
            if (AccHo == 0)
            {
                strb.Append(" and g_accnum!='0'");
            }
            else if (AccHo== 1)
            {
                strb.Append(" and g_accnum='0'");
            }
            strb.Append(" order by M_DATE,M_NUMBER");
            return get_data_set(strb.ToString()).Tables[0];
        }

        public DataTable GetAccHolderAdvice(string Header, string SocietyFrom, string SocietyTo, string CenterFrom, string CenterTo, string VillageFrom, string VillageTo, string GrowerFrom, string GrowerTo, string PayFrom, string PayTo, string BankFrom, string BankTO, DateTime FromDate, DateTime TillDate, int AccHo)
        {
            StringBuilder strb = new StringBuilder();
            strb.Append("SELECT  SheetNo, M_NUMBER,P_PAY_DATE, M_VILL, M_GROW,g_father,M_DATE, PayMent, Loan,P_PrPurPAYAMT as PayAMT  ,P_PrPurPAYAMT as RoundPayAMT , g_bankcd, g_accnum, c_soc_cd,SO_NAME, M_CENTRE,c_name,g_name,v_name,b_name,RoadFund,M_IND_NO,M_CATEG,Name,M_FinalWt,'Header'='" + Header + "','FromD'='" + FromDate.ToString("dd/MM/yyyy") + "'+' To '+'" + TillDate.ToString("dd/MM/yyyy") + "','RunDate'=GetDate()  From  ViewPaymentReport where  c_soc_cd between " + SocietyFrom + " and " + SocietyTo + " and M_CENTRE between " + CenterFrom + " and " + CenterTo + " and M_VILL between " + VillageFrom + " and  " + VillageTo + " and M_GROW  between " + GrowerFrom + " and " + GrowerTo + " and SheetNo between " + PayFrom + " and " + PayTo + " and g_bankcd between " + BankFrom + " and " + BankTO + " and P_DATE_FR between '" + FromDate.ToString("yyyy@#MM@#dd") + "' and '" + TillDate.ToString("yyyy@#MM@#dd") + "'");
            strb = strb.Replace("@#", "/");
            if (AccHo == 0)
            {
                strb.Append(" and g_accnum!='0'");
            }
            else if (AccHo == 1)
            {
                strb.Append(" and g_accnum='0'");
            }
            strb.Append(" order by M_DATE,M_NUMBER");
            return get_data_set(strb.ToString()).Tables[0];
        }

        public DataTable GetSummary(string Header, string SocietyFrom, string SocietyTo, string CenterFrom, string CenterTo, string VillageFrom, string VillageTo, string GrowerFrom, string GrowerTo, string PayFrom, string PayTo, string BankFrom, string BankTO, DateTime FromDate, DateTime TillDate, int AccHo)
        {
            StringBuilder strb = new StringBuilder();
            strb.Append("SELECT  SheetNo, M_NUMBER,P_PAY_DATE, M_VILL, M_GROW,g_father,M_DATE, PayMent, Loan,P_PrPurPAYAMT as PayAMT  ,P_PrPurPAYAMT as RoundPayAMT, g_bankcd, g_accnum, c_soc_cd,SO_NAME, M_CENTRE,c_name,g_name,v_name,b_name,RoadFund,M_IND_NO,M_CATEG,Name,M_FinalWt,'Header'='" + Header + "','FromD'='" + FromDate.ToString("dd/MM/yyyy") + "'+' To '+'" + TillDate.ToString("dd/MM/yyyy") + "','RunDate'=GetDate()  From  ViewPaymentReport where  c_soc_cd between " + SocietyFrom + " and " + SocietyTo + " and M_CENTRE between " + CenterFrom + " and " + CenterTo + " and M_VILL between " + VillageFrom + " and  " + VillageTo + " and M_GROW  between " + GrowerFrom + " and " + GrowerTo + " and SheetNo between " + PayFrom + " and " + PayTo + " and g_bankcd between " + BankFrom + " and " + BankTO + " and P_DATE_FR between '" + FromDate.ToString("yyyy@#MM@#dd") + "' and '" + TillDate.ToString("yyyy@#MM@#dd").ToString() + "'");
            strb = strb.Replace("@#", "/");
            if (AccHo == 0)
            {
                strb.Append(" and g_accnum!='0'");
            }
            else if (AccHo == 1)
            {
                strb.Append(" and g_accnum='0'");
            }
            strb.Append(" order by M_DATE,M_NUMBER");
            return get_data_set(strb.ToString()).Tables[0];
        }

        public DataTable GetAdviceReverse(string SocietyFrom,string SocietyTo,string CenterFrom,string CenterTo,string VillageFrom,string VillageTo,string GrowerFrom,string GrowerTo,string PayFrom,string PayTo,string BankFrom,string BankTO,string FromDate,string TillDate,string AccNo)
        {
            StringBuilder strb = new StringBuilder();
            strb.Append("Select isnull(ld_purno,0) ld_purno,LD_TYPE,LD_AMOUNT,LD_PSHEET,LD_VILL,LD_GROW,ld_loan,LD_ID,P_MPUR_NO,P_SHEET,ID  from Loan_Ded Right join PAYMENT  on P_SHEET=LD_PSHEET and P_MPUR_NO=ld_purno  where  P_Soc_CD between " + SocietyFrom + " and " + SocietyTo + " and P_Centre between " + CenterFrom + " and " + CenterTo + " and P_VILL_CD between " + VillageFrom + " and  " + VillageTo + " and P_GRO_CD  between " + GrowerFrom + " and " + GrowerTo + " and P_SHEET between " + PayFrom + " and " + PayTo + " and P_BANK_CD between " + BankFrom + " and " + BankTO + " and P_DATE_FR = '" + FromDate + "' and P_DATE_TO='" + TillDate + "' ");
            if (AccNo.ToUpper() == "Account Holder")
            {
                strb.Append(" and  P_BANK_CD!='0'");
            }
            else if (AccNo.ToUpper() == "Non Account Holder")
            {
                strb.Append(" and  P_BANK_CD='0'");
            }
            strb.Append(" group by ld_purno,LD_TYPE,LD_AMOUNT,LD_PSHEET,LD_VILL,LD_GROW,ld_loan,LD_ID,P_MPUR_NO,P_SHEET,ID ");
            strb.Append(" order by ld_purno desc ");
            return get_data_set(strb.ToString()).Tables[0];
        }

        public bool DeletePaymetID(string MillPurNo,string PayID)
        {
            bool s = false;
            if (execute_non_query("Delete from PAYMENT  where  P_MPUR_NO=" + MillPurNo + " and ID= " + PayID + ""))
            {
                s=true;
            }
            return s;
        }
    }
}
