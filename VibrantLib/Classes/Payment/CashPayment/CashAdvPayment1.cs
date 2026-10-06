using sql_san;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Classes.Payment.CashPayment
{
    public class CashAdvPayment1 : comman.Comman
    {
        public DataRow CheckMillPur(string millpurno)
        {
            string s = get_text_data("Select NP_VALUE from Numeric_Parameter where NP_ID=11");
            return get_data_row("select v_code,v_name,M_PurDate from MILL_PUR join Village on m_vill=v_code where M_number=@millpurno and M_BD_CD>0 and M_PAYABLE>0 and M_PurDate<=CONVERT(date,GETDATE()-" + s + ")", Parameter("@millpurno", millpurno));
        }

        public DataRow CheckMillPurA(string millpurno)
        {
            string s = get_text_data("Select NP_VALUE from Numeric_Parameter where NP_ID=11");
            if(s=="")
            { s = "0"; }
            return get_data_row("select v_code,v_name,M_PurDate from MILL_PUR join Village on m_vill=v_code where M_BD_CD=0 and  M_number=@millpurno and M_PurDate<=CONVERT(date,GETDATE()-" + s + ")", Parameter("@millpurno", millpurno));
        }
        public string CheckGrowerInMillPur(string millpurno, string vill, string grow)
        {
            return get_text_data("select 1 from MILL_PUR where M_number=@millpurno and M_Vill=@vill and M_Grow=@grow", Parameter("@millpurno", millpurno), Parameter("@vill", vill), Parameter("@grow", grow));
        }
        public System.Data.DataRow getGrowerInfo(string vill, string grow)
        {
            return get_data_row("Select g_name,g_father,g_lock,g_PaymentLock  from grower where g_vill=@vill and g_code=@code", Parameter("@vill", vill), Parameter("@code", grow));
        }
        public System.Data.DataRow getMillPurByno(string code)
        {
            return get_data_row("select M_TOK_DT,M_IND_NO,Name,M_PAYABLE,M_categ,M_BD_CD,convert(varchar,M_DATE,103)Date,M_PAYABLE,M_CENTRE,M_CATEG,M_GROSS,M_TARE,M_JOONA,(M_GROSS-M_TARE-M_JOONA)wt,M_IND_NO,M_CENTRE,convert(varchar,M_DATE,103)M_date,M_ADV_AMT,M_AMOUNT,M_PurDate,M_SOC from MILL_PUR join Cane_type on M_CATEG=Code where M_NUMBER=@code", Parameter("code", code));
        }
        public string checkCashAdvancePayment(string mnumber)
        {
            return get_text_data("Select top 1 1 from dbo.PurchasePay where P_MPUR_NO=@mnumber", Parameter("@mnumber", mnumber));
        }
        public string CheckGrowerLock(string vill, string grow)
        {
            return get_text_data("Select 1 from grower where G_Vill = @vill and G_code= @grow  and g_PaymentLock=0", Parameter("@vill", vill), Parameter("@grow", grow));
        }

        public string CheckPurchyPayment(string mnumber)
        {
            return get_text_data("Select 1 from MILL_PUR where M_PAY_LOCK=0 and M_NUMBER=@mnumber", Parameter("@mnumber", mnumber));
        }

        public double GetSocDED(string villCode,string GrowerCode,string Soc)
        {
            double a = 0;
            string b = get_text_data("Select 1 from PurchasePay where P_VILL_CD=@villCode and P_GRO_CD=@GrowerCode and P_PrGroDedAmt>0", Parameter("@villCode", villCode), Parameter("@GrowerCode", GrowerCode));
            if(b.Trim().Length<1)
            {
                string sc = get_text_data("Select ISnull(SO_G_DED,0) from Society where SO_CODE=@Soc", Parameter("@Soc", Soc));
                a = Convert.ToDouble(sc);
            }
            return a;
        }

        public double GetSocDEDA(string villCode, string GrowerCode, string Soc,DateTime purdate)
        {
            double a = 0;
            string date = purdate.ToString("MM/dd/yyyy");
            string b1 = get_text_data("Select 1 from MILL_PUR where M_VILL=@villCode and M_GROW=@GrowerCode and M_PurDate<@purdate", Parameter("@villCode", villCode), Parameter("@GrowerCode", GrowerCode), Parameter("@purdate", date));
            if (b1.Trim().Length < 1)
            {
                string b = get_text_data("Select 1 from PurchasePay where P_VILL_CD=@villCode and P_GRO_CD=@GrowerCode and P_PrGroDedAmt>0", Parameter("@villCode", villCode), Parameter("@GrowerCode", GrowerCode));
                if (b.Trim().Length < 1)
                {
                    string sc = get_text_data("Select ISnull(SO_G_DED,0) from Society where SO_CODE=@Soc", Parameter("@Soc", Soc));
                    a = Convert.ToDouble(sc);
                }
            }
            return a;
        }

        public double GetLoanAmtA(string village,string Grower,string MNum)
        {
            double a = 0;
            string Loan1 = get_text_data("Select LoAmt=isnull(SUM(Lo_Amount),0) from Loan where Lo_VillCode=@village and Lo_GrowerCode=@Grower", Parameter("@village", village), Parameter("@Grower", Grower));
            string LoRec = get_text_data("Select ISNULL(SUM(M_AMOUNT),0) from MILL_PUR Where M_VILL=@village and M_GROW=@Grower and M_NUMBER not in(Select P_MPUR_NO from PAYMENT ) and M_DATE<(Select M_DATE from MILL_PUR where M_NUMBER=@MNum) ", Parameter("@village", village), Parameter("@Grower", Grower), Parameter("@MNum", MNum));
            a = Convert.ToDouble(Loan1) - Convert.ToDouble(LoRec);
            if(a<0)
            {
                a = 0;
            }
            return a;
        }

        //public bool PayAndPrintA(string M_Number, string PurchyAmount, string PayableAmt, string LoanAmt,string PurGrowDed, string Cashier)
        //{
        //    bool opration = false;
        //    // using (SqlConnection connection = new SqlConnection(Constr.constr))
        //    {
        //        //connection.Open();
        //        ConIndex = 0;
        //        SqlTransaction sqlTran = connectionpool.sqlpool[ConIndex].BeginTransaction();
        //        try
        //        {
        //            // SqlCommand // cmd = new SqlCommand();

        //            #region Get Scroll No
        //            int Scroll = 0;
        //            // cmd.Connection = connection;
        //            // cmd.Transaction = sqlTran;
        //           string query = "Select top 1 TR_TGT_Number from TruckTGT where TR_TGT_ModType='" + Cashier + "' and  TR_TGT_WTType='Scroll' order by tr_tgt_id  desc";
        //            DataRow Dr = get_data_row(sqlTran,query);
        //            if (Dr != null)
        //            {
        //                int.TryParse(Dr[0].ToString(), out Scroll);
        //                Scroll++;
        //            }
        //            else
        //            {
        //                Scroll = 1;
        //            }
        //            //Dr.Close();
        //            #endregion

        //            #region Insert Scroll No
        //            // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            // cmd.Transaction = sqlTran;
        //             query = "insert into TruckTGT(TR_TGT_ChallanNo, TR_TGT_WTType, TR_TGT_Number, TR_TGT_ModType, TR_TGT_Date) values('" + M_Number + "','Scroll', '" + Scroll + "'," + Cashier + ",GETDATE())";
        //            //cmd.ExecuteNonQuery();
        //             execute_non_query(sqlTran, query);
        //            #endregion

        //            #region Get Mill Purchy Information
        //            // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            // cmd.Transaction = sqlTran;
        //            query = "Select M_NUMBER,M_IND_NO,M_VILL,M_GROW,M_PAYABLE,M_SOC,M_CENTRE,(M_GROSS-M_TARE-M_JOONA)FWt,M_MODE,M_AMOUNT from MILL_PUR where M_number=" + M_Number + "";
        //            Dr = get_data_row(sqlTran,query) ;
        //            string M_NUMBER = "", M_VILL = "", M_GROW = "", M_SOC = "", M_CENTRE = "", FWt = "", M_MODE = "",  MIndentNo = "";
        //            if (Dr != null)
        //            {
        //                M_NUMBER = Dr["M_NUMBER"].ToString();
        //                M_VILL = Dr["M_VILL"].ToString();
        //                M_GROW = Dr["M_GROW"].ToString();
        //                M_SOC = Dr["M_SOC"].ToString();
        //                M_CENTRE = Dr["M_CENTRE"].ToString();
        //                FWt = Dr["FWt"].ToString();
        //                M_MODE = Dr["M_MODE"].ToString();
        //                MIndentNo = Dr["M_IND_NO"].ToString();
        //            }
        //            //Dr.Close();
        //            #endregion

        //            #region Update ADVAMT in MILL_PUR
        //            // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            // cmd.Transaction = sqlTran;
        //            query = "update MILL_PUR set M_ADV_AMT='" + PayableAmt + "',M_ADV_DT=getdate(),M_SCROLL='" + Scroll + "',M_CASHIER='" + Cashier + "' where M_NUMBER='" + M_Number + "'";
        //            execute_non_query(sqlTran, query);
        //            #endregion

        //            #region Update PURCHY WISE LOANRECOVER
        //            // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            // cmd.Transaction = sqlTran;
        //            query = "update PURCHYWISELOAN set PWL_L_REC='" + LoanAmt + "'  where PWL_INDNO='" + MIndentNo + "'";
        //            execute_non_query(sqlTran, query);
        //            #endregion

        //            #region Insert Data In Purchase Pay
        //            // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            // cmd.Transaction = sqlTran;
        //            query = "insert into PurchasePay(P_MPUR_NO,P_PurNoSer,P_PAY_DATE,P_VILL_CD,P_GRO_CD,P_DUE_AMT,P_DED_AMT,P_PAYBLE_AMT,P_PAY_AMT,P_DATE_FR,P_DATE_TO,P_BANK_CD,P_BANK_ACC,P_PAY_TYPE,P_ROAD_FUND,P_Soc_CD,P_RUN_DATE,P_PayFlg,P_Centre,P_FinWt,P_PrGroDedAmt,P_PrCartDedAmt,P_PrTruckDedAmt,P_PrTrolleyDedAmt,P_PrOtherDedAmt,P_PrQuintalDedAmt,P_PrPurAdvAmt,P_Loan_Amt,P_PrGroPassBAmt,P_Mode,P_Cashier,P_ScrollNo,P_Cr_by)values(" + M_NUMBER + ",0,getdate()," + M_VILL + "," + M_GROW + ",0,0," + PurchyAmount.ToString() + "," + PayableAmt.ToString() + ",'01/01/1900','01/01/1900',0,0,0,0," + M_SOC + ",getdate(),1," + M_CENTRE + "," + FWt + "," + PurGrowDed.ToString() + ",0,0,0,0,0,0," + LoanAmt.ToString() + ",0,0," + Cashier + "," + Scroll + ",'" + Constr.currentuser + "')";
        //            //int data = cmd.ExecuteNonQuery();
        //            if (execute_non_query(sqlTran, query))
        //            {
        //                sqlTran.Commit();
        //                opration = true;
        //            }
        //            #endregion
        //        }
        //        catch
        //        {
        //            sqlTran.Rollback();
        //            opration = false;
        //        }
        //    }
        //    return opration;
        //}
        //public bool PayAndPrint(string M_Number, string PurchyAmount, string PayableAmt, string LoanAmt,string PurGrowDed, string Cashier)
        //{
        //    bool opration = false;
        //    // using (SqlConnection connection = new SqlConnection(Constr.constr))
        //    {
        //        //connection.Open();
        //        ConIndex = 0;
        //        SqlTransaction sqlTran = connectionpool.sqlpool[ConIndex].BeginTransaction();
        //        try
        //        {
        //            // SqlCommand // cmd = new SqlCommand();

        //            #region Get Scroll No
        //            int Scroll = 0;
        //            // cmd.Connection = connection;
        //            // cmd.Transaction = sqlTran;
        //           string query = "Select top 1 TR_TGT_Number from TruckTGT where TR_TGT_ModType='" + Cashier + "' and  TR_TGT_WTType='Scroll' order by tr_tgt_id  desc";
        //            DataRow Dr =get_data_row(sqlTran,query);
        //            if (Dr != null )
        //            {
        //                int.TryParse(Dr[0].ToString(), out Scroll);
        //                Scroll++;
        //            }
        //            else
        //            {
        //                Scroll = 1;
        //            }
        //            //Dr.Close();
        //            #endregion

        //            #region Insert Scroll No
        //            // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            // cmd.Transaction = sqlTran;
        //            query = "insert into TruckTGT(TR_TGT_ChallanNo, TR_TGT_WTType, TR_TGT_Number, TR_TGT_ModType, TR_TGT_Date) values('" + M_Number + "','Scroll', '" + Scroll + "'," + Cashier + ",GETDATE())";
        //            //cmd.ExecuteNonQuery();
        //            execute_non_query(sqlTran, query);
        //            #endregion

        //            #region Get Mill Purchy Information
        //            // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            // cmd.Transaction = sqlTran;
        //            query = "Select M_NUMBER,M_IND_NO,M_VILL,M_GROW,M_PAYABLE,M_SOC,M_CENTRE,(M_GROSS-M_TARE-M_JOONA)FWt,M_MODE,M_AMOUNT from MILL_PUR where M_number=" + M_Number + "";
        //            Dr = get_data_row(sqlTran,query);
        //            string M_NUMBER = "", M_VILL = "", M_GROW = "", M_SOC = "", M_CENTRE = "", FWt = "", M_MODE = "", MAmount = "",MIndentNo="";
        //            if (Dr != null)
        //            {
        //                M_NUMBER = Dr["M_NUMBER"].ToString();
        //                M_VILL = Dr["M_VILL"].ToString();
        //                M_GROW = Dr["M_GROW"].ToString();
        //                M_SOC = Dr["M_SOC"].ToString();
        //                M_CENTRE = Dr["M_CENTRE"].ToString();
        //                FWt = Dr["FWt"].ToString();
        //                M_MODE = Dr["M_MODE"].ToString();
        //                MAmount = Dr["M_AMOUNT"].ToString();
        //                MIndentNo = Dr["M_IND_NO"].ToString();
        //                double s = Convert.ToDouble(MAmount) -Convert.ToDouble(PurGrowDed);
        //                MAmount = s.ToString();
        //            }
        //            //Dr.Close();
        //            #endregion

        //            #region Update ADVAMT in MILL_PUR
        //            // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            // cmd.Transaction = sqlTran;
        //            query = "update MILL_PUR set M_ADV_AMT='" + MAmount + "',M_ADV_DT=getdate(),M_SCROLL='" + Scroll + "',M_CASHIER='" + Cashier + "' where M_NUMBER='" + M_Number + "'";
        //            //cmd.ExecuteNonQuery();
        //            execute_non_query(sqlTran, query);
        //            #endregion

        //            #region Update PURCHY WISE LOANRECOVER
        //            // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            // cmd.Transaction = sqlTran;
        //            query = "update PURCHYWISELOAN set PWL_L_REC='" + LoanAmt + "'  where PWL_INDNO='" + MIndentNo + "'";
        //            //cmd.ExecuteNonQuery();
        //            execute_non_query(sqlTran, query);
        //            #endregion

        //            #region Insert Data In Purchase Pay
        //            // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            // cmd.Transaction = sqlTran;
        //            query = "insert into PurchasePay(P_MPUR_NO,P_PurNoSer,P_PAY_DATE,P_VILL_CD,P_GRO_CD,P_DUE_AMT,P_DED_AMT,P_PAYBLE_AMT,P_PAY_AMT,P_DATE_FR,P_DATE_TO,P_BANK_CD,P_BANK_ACC,P_PAY_TYPE,P_ROAD_FUND,P_Soc_CD,P_RUN_DATE,P_PayFlg,P_Centre,P_FinWt,P_PrGroDedAmt,P_PrCartDedAmt,P_PrTruckDedAmt,P_PrTrolleyDedAmt,P_PrOtherDedAmt,P_PrQuintalDedAmt,P_PrPurAdvAmt,P_Loan_Amt,P_PrGroPassBAmt,P_Mode,P_Cashier,P_ScrollNo,P_Cr_by)values(" + M_NUMBER + ",0,getdate()," + M_VILL + "," + M_GROW + ",0,0," + PurchyAmount.ToString() + "," + PayableAmt.ToString() + ",'01/01/1900','01/01/1900',0,0,0,0," + M_SOC + ",getdate(),1," + M_CENTRE + "," + FWt + ","+PurGrowDed.ToString()+",0,0,0,0,0,0," + LoanAmt.ToString() + ",0,0," + Cashier + "," + Scroll + ",'" + Constr.currentuser + "')";
        //           // int data = cmd.ExecuteNonQuery();
        //            if (execute_non_query(sqlTran,query))
        //            {
        //                sqlTran.Commit();
        //                opration = true;
        //            }
        //            #endregion
        //        }
        //        catch
        //        {
        //            sqlTran.Rollback();
        //            opration = false;
        //        }
        //    }
        //    return opration;
        //}

        public bool GetOpenDate(DateTime Opdate)
        {
            bool opDt = true;
            string dateop = Opdate.ToString("MM/dd/yyyy");
            DataRow date = get_data_row("Select S_Voucher_OpPayDate,S_Voucher_OpPayTillDate from Season where '" + dateop + "' between S_Voucher_OpPayDate and S_Voucher_OpPayTillDate");
            if (date!=null)
            {
                opDt = false;
            }
            return opDt;
        }

        public bool chkPassword(string Password)
        {
            bool s = false;
            string pass = get_text_data("Select S_Voucher_Pass from Season where S_Voucher_Pass=@Password", Parameter("@Password", Password));
            if (pass.Length>0)
            {
                s = true;
            }
            return s;
        }

        public DataRow GetPrintData(string M_NUMBER)
        {
            return get_data_row("Select CONVERT(varchar,GETDATE(),103)Dt,M_NUMBER,P_Cashier,U_name,CONVERT(varchar,M_PurDate,103)M_PurDate,round(P_PAYBLE_AMT,0)P_PAYBLE_AMT,round(P_PAY_AMT,0)P_PAY_AMT,round(P_Loan_Amt,0)P_Loan_Amt,P_ScrollNo,P_SHEET,g_code,g_name,g_father,v_code,v_name,(M_GROSS-M_TARE-M_JOONA)Net,M_PAYABLE,(Select U_name from Users where u_code=" + Constr.currentuser + ")Cashier,P_PrGroDedAmt from  MILL_PUR join GROWER on g_code=M_GROW and g_vill=M_VILL join Village on g_vill=v_code join PurchasePay on P_MPUR_NO=M_NUMBER join Users on u_code=P_Cashier  where M_NUMBER=@M_NUMBER", Parameter("@M_NUMBER", M_NUMBER));
        }


        # region Get Border Rate Token Date Wise
        //public decimal getBorderRate(string Categ, string BorderCode, DateTime TokenDt)
        //{
        //    decimal rate = 0;
        //    int Cat = 0;
        //    int.TryParse(Categ, out Cat);
        //    try
        //    {
        //        string Date = TokenDt.Year.ToString() + "-" + TokenDt.Month.ToString() + "-" + TokenDt.Day.ToString();
        //        DataRow dr = get_data_row("Select top 1 B_ERRATE,B_GRRATE,B_RRRATE from BorderRate where B_CODE='" + BorderCode + "' and CONVERT(date,B_DATE)<='" + Date + "' order by B_DATE desc");
        //        if (dr == null)
        //        {
        //            dr = get_data_row("Select top 1 B_ERRATE,B_GRRATE,B_RRRATE from BorderRate where B_CODE='" + BorderCode + "' and CONVERT(date,B_DATE)<='" + Date + "' order by B_DATE desc");
        //        }
        //        if (dr != null)
        //        {
        //            if (Cat == 1 || Cat == 10)
        //            {
        //                decimal.TryParse(dr["B_ERRATE"].ToString(), out rate);
        //            }
        //            else if (Cat == 2 || Cat == 20)
        //            {
        //                decimal.TryParse(dr["B_GRRATE"].ToString(), out rate);
        //            }
        //            else if (Cat == 2 || Cat == 20)
        //            {
        //                decimal.TryParse(dr["B_RRRATE"].ToString(), out rate);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {


        //    }
        //    return rate;
        //}
        #endregion

        # region Get Border Rate By Indent No Date Wise
        public decimal getBorderRate(string Categ, string BorderCode, string INDNO)
        {           
            decimal rate = 0;
            int Cat = 0;
            int.TryParse(Categ, out Cat);
            try
            {
                DataRow dr = get_data_row("Select top 1 B_ERRATE,B_GRRATE,B_RRRATE from BorderRate where B_CODE=" + BorderCode + " and  " + INDNO + " between B_IND_FROM and B_IND_TO order by B_DATE desc");                
                if (dr != null)
                {
                    if (Cat == 1 || Cat == 10)
                    {
                        decimal.TryParse(dr["B_ERRATE"].ToString(), out rate);
                    }
                    else if (Cat == 2 || Cat == 20)
                    {
                        decimal.TryParse(dr["B_GRRATE"].ToString(), out rate);
                    }
                    else if (Cat == 3 || Cat == 30)
                    {
                        decimal.TryParse(dr["B_RRRATE"].ToString(), out rate);
                    }
                }
            }
            catch (Exception ex)
            {


            }
            return rate;
        }
        #endregion

        public string getHeader()
        {
            return get_text_data("Select UnitName from Unit where UnitID=1");
        }
      

        public string getYear()
        {
            return get_text_data("Select convert(varchar,year(s_seasonStartDate))+'-'+convert(varchar,year(s_seasonStartDate)+1) from Season");
        }



        public string getCashierName(string code)
        {
            return get_text_data("select u_name from Users where U_code=@code and u_CategoryCode=8", Parameter("@code", code));
        }

        public DataRow getDataForCencel(string Voucher, string MillPurchy)
        {
            return get_data_row("Select P_MPUR_NO,P_SHEET,c.u_code ccode,c.u_name cname,v_code,v_name,g_code,g_name,g_father,u.u_code ucode,u.u_name uname,M_FinalWt,P_PAY_AMT,P_PAYBLE_AMT,P_Loan_Amt,CONVERT(nvarchar,P_Pay_date,103)P_Pay_date,CONVERT(nvarchar,M_DATE,103)M_DATE from PurchasePay join Grower on g_code=P_GRO_CD and g_vill=P_VILL_CD join Village on v_code=P_VILL_CD join Users u on u.u_code=P_Cr_by join Users c on c.u_code=P_Cashier join MILL_PUR on M_NUMBER=P_MPUR_NO where P_SHEET=@Voucher and P_MPUR_NO=@MillPurchy", Parameter("@Voucher", Voucher), Parameter("@MillPurchy", MillPurchy));   
        }

        public bool CancelVoucher(string Voucher, string MillPurchy)
        {
            return execute_non_query("Delete from PurchasePay  where P_SHEET=@Voucher and P_MPUR_NO=@MillPurchy", Parameter("@Voucher", Voucher), Parameter("@MillPurchy", MillPurchy));   
        }        
        public string getVoucherNo(string Voucher)
        {
            return get_text_data("Select 1 from PurchasePay where P_SHEET=@Voucher", Parameter("@Voucher", Voucher));
        }
    }
}
