using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using sql_san;
using VibrantLib.Model;
using VibrantLib.utility;
using System.Data.SqlClient;

namespace VibrantLib.Classes.Weighment
{
    public class PurTare : comman.Comman
    {
        #region object
        efconn db = new efconn();
        #endregion
        public PurTare()
        {
            TableName = "MILL_PUR";
        }
        public DataRow selectPurGorssById(string IndentNo)
        {
            string sql = "select  e.G_Shift,e.G_TokenNo,e.G_Date1,e.G_IndentNo,e.G_VillCode,v.v_name,e.G_GrowerCode,gr.g_name from Token e  join Village v on v.v_code=e.G_VillCode join Grower gr on gr.g_code=e.G_GrowerCode join Variety va on va.vr_code=e.G_Variety join Mode M on M.md_code=e.G_ModSupp where e.G_IndentNo='" + IndentNo + "'";

            return get_data_row(sql);
        }
        //public DataSet selectLoanAll(string VillCode,string GrowerCode)
        //{
        //    string query = "SELECT Lo_ID,Lo_VillCode,v_name,Lo_GrowerCode,g_name,g_father,LT_LoanTName,Lo_Type,Lo_Amount,Lo_Document,Lo_Appby,u_name,Lo_LoanDate,Lo_GurVill,Lo_GurGrower from View_Loan where Lo_VillCode = @Lo_VillCode and Lo_GrowerCode = @Lo_GrowerCode";
        //    return get_data_set(query, Parameter("@Lo_VillCode",   VillCode), Parameter("@Lo_GrowerCode",  GrowerCode));
        //}

        public void Start(string Number, DateTime Date, string Centre, string Shift, string CounterNo, string GrossSlipNo, string VillCode, string GrowerCode, string Categ, string ModSupp, string GrossWt, string Joona, string FinalWt, string TareWt, string BillNo, string Hologram, string Amount, string tareSlipNo, string SMPAmount, string FImagName, string BImagName, string AltCen, string CaneQual, string CaneType, string Trollyno, string TokTokenNo, string TokCounterNo, string Tokopr, string TokShift, string TokKantaNo, DateTime TokDatetime, string TokImage, string GrosShift, string GrosOPR, string GrosCounterNo, DateTime GrosDatetime, string GrosFImage, string GrosBImage, string Variety, string CardNo, string SH_SUPWT, string EXC_SUPWT, DateTime TokIndDate, string BDCD, string ADDIAMT, string MPAYABLE)
        {
            data.Clear();
            data.Add("M_NUMBER", tareSlipNo, true);
            data.Add("M_DATE", Date.ToString("MM/dd/yyyy HH:mm:ss"));
            data.Add("M_CENTRE", AltCen);
            data.Add("M_Alt_Cen", Centre);
            data.Add("M_SHIFT", Shift);
            data.Add("M_CounterNo", CounterNo);
            data.Add("M_GrossSlipNo", GrossSlipNo);
            data.Add("M_VILL", VillCode);
            data.Add("M_GROW", GrowerCode);
            data.Add("M_CATEG", Categ);
            data.Add("M_MODE", ModSupp);
            data.Add("M_GROSS", GrossWt);
            data.Add("M_JOONA", Joona);
            data.Add("M_FinalWt", FinalWt);
            data.Add("M_TARE", TareWt);
            data.Add("M_BillNo", BillNo);
            data.Add("M_HologramNo", Hologram);
            data.Add("M_AMOUNT", Amount);
            data.Add("M_IND_NO", Number);
            data.Add("M_SMP_AMT", SMPAmount);
            string Soc = get_text_data("Select v_soc_cd from Village where v_code=" + VillCode + "");
            data.Add("M_SOC", Soc);
            data.Add("M_CANE_Qual", CaneQual);
            data.Add("M_CANE_TYPE", CaneType);
            data.Add("M_TROLLYNO", Trollyno);
            data.Add("M_TOK_NO", TokTokenNo);
            data.Add("M_TOK_COUNTERNO", TokCounterNo);
            data.Add("M_TOK_OPR", Tokopr);
            data.Add("M_TOK_SHIFT", TokShift);
            data.Add("M_TOK_KANTANO", TokKantaNo);
            data.Add("M_TOK_DT", TokDatetime.ToString("MM/dd/yyyy HH:mm:ss"));
            data.Add("M_IND_DT", TokIndDate.ToString("MM/dd/yyyy"));
            data.Add("M_TOK_IMAGE", TokImage);
            data.Add("M_GROS_SHIFT", GrosShift);
            data.Add("M_GROS_OPR", GrosOPR);
            data.Add("M_GROS_COUNTERNO", GrosCounterNo);
            data.Add("M_GROS_DT", GrosDatetime.ToString("MM/dd/yyyy HH:mm:ss"));
            data.Add("M_GROS_FIMAGE", GrosFImage);
            data.Add("M_GROS_BIMAGE", GrosBImage);
            data.Add("M_VAR", Variety);
            data.Add("M_CardNo", CardNo);
            data.Add("M_SH_SUP_Wt", SH_SUPWT);
            data.Add("M_EXC_SUP_Wt", EXC_SUPWT);
            data.Add("M_FImagName", FImagName);
            data.Add("M_BImagName", BImagName);
            data.Add("M_PurDate", Date.ToString("MM/dd/yyyy"));
            data.Add("M_TARE_DT", true);
            data.Add("M_BD_CD", BDCD);
            data.Add("M_ADDI_AMT", ADDIAMT);
            data.Add("M_PAYABLE", MPAYABLE);
            data.Add("M_cr_by", Constr.currentuser);
            data.Add("m_cr_date", true);
        }

        public void StartTemp(string Number, DateTime Date, string Centre, string Shift, string CounterNo, string VillCode, string GrowerCode, string Categ, string ModSupp, string GrossWt, string Joona, string FinalWt, string TareWt, string BillNo, string Hologram, string Amount, string tareSlipNo, string SMPAmount, string FImagName, string BImagName, string AltCen, string CaneQual, string CaneType, string Trollyno, string TokTokenNo, string TokCounterNo, string Tokopr, string TokShift, string TokKantaNo, DateTime TokDatetime, string TokImage, string GrosShift, string GrosOPR, string GrosCounterNo, DateTime GrosDatetime, string GrosFImage, string GrosBImage, string Variety, string CardNo, string SH_SUPWT, string EXC_SUPWT, DateTime TokIndDate, string BDCD, string ADDIAMT, string MPAYABLE)
        {
            data.Clear();
            TableName = "Temp_MILL_PUR";
            data.Add("M_DATE", Date.ToString("MM/dd/yyyy HH:mm:ss"));
            data.Add("M_CENTRE", AltCen);
            data.Add("M_Alt_Cen", Centre);
            data.Add("M_SHIFT", Shift);
            data.Add("M_CounterNo", CounterNo);
            data.Add("M_GrossSlipNo", "0");
            data.Add("M_VILL", VillCode);
            data.Add("M_GROW", GrowerCode);
            data.Add("M_CATEG", Categ);
            data.Add("M_MODE", ModSupp);
            data.Add("M_GROSS", GrossWt);
            data.Add("M_JOONA", Joona);
            data.Add("M_FinalWt", FinalWt);
            data.Add("M_TARE", TareWt);
            data.Add("M_BillNo", "0");
            data.Add("M_HologramNo", "0");
            data.Add("M_AMOUNT", Amount);
            data.Add("M_IND_NO", Number);
            data.Add("M_SMP_AMT", SMPAmount);
            string Soc = get_text_data("Select v_soc_cd from Village where v_code=" + VillCode + "");
            data.Add("M_SOC", Soc);
            data.Add("M_CANE_Qual", "0");
            data.Add("M_CANE_TYPE", CaneType);
            data.Add("M_TROLLYNO", "0");
            data.Add("M_TOK_NO", TokTokenNo);
            data.Add("M_TOK_COUNTERNO", TokCounterNo);
            data.Add("M_TOK_OPR", Tokopr);
            data.Add("M_TOK_SHIFT", "0");
            data.Add("M_TOK_KANTANO", "0");
            data.Add("M_TOK_DT", Date.ToString("MM/dd/yyyy"));
            data.Add("M_IND_DT", Date.ToString("MM/dd/yyyy"));
            data.Add("M_TOK_IMAGE", TokImage);
            data.Add("M_GROS_SHIFT", GrosShift);
            data.Add("M_GROS_OPR", GrosOPR);
            data.Add("M_GROS_COUNTERNO", GrosCounterNo);
            data.Add("M_GROS_DT", Date.ToString("MM/dd/yyyy"));
            data.Add("M_GROS_FIMAGE", GrosFImage);
            data.Add("M_GROS_BIMAGE", GrosBImage);
            data.Add("M_VAR", Variety);
            data.Add("M_CardNo", CardNo);
            data.Add("M_SH_SUP_Wt", SH_SUPWT);
            data.Add("M_EXC_SUP_Wt", EXC_SUPWT);
            data.Add("M_FImagName", FImagName);
            data.Add("M_BImagName", BImagName);
            data.Add("M_PurDate", Date.ToString("MM/dd/yyyy"));
            data.Add("M_TARE_DT", true);
            data.Add("M_BD_CD", BDCD);
            data.Add("M_ADDI_AMT", ADDIAMT);
            data.Add("M_PAYABLE", MPAYABLE);
            data.Add("M_cr_by", Constr.currentuser);
            data.Add("m_cr_date", true);
        }

        public void deleteby(string IndentNo)
        {
            data.Clear();
            data.Add("M_IND_NO", IndentNo, true);
        }

        public bool ExistCentreMillPur(string CentreCode)
        {
            bool flg = false;
            string centre = get_text_data("Select M_CENTRE from MILL_PUR where M_CENTRE=" + CentreCode + "");
            if (centre == null || centre == "")
            {
                flg = true;
            }
            return flg;
        }


        public bool CancelTare(string Comment, string User, string IndentNo)
        {
            bool opration = false;
            if (Tarelog(Comment, User, IndentNo) > 0)
            {
                deleteby(IndentNo);
                opration = Delete();

            }
            return opration;
        }

        private int Tarelog(string Comment, string User, string IndentNo)
        {
            ////string QInsetLog = "insert into MILL_PUR_Log(M_NUMBER, M_DATE, M_CENTRE, M_SOC, M_MODE, M_VILL, M_GROW, M_CATEG, M_VAR, M_GROSS, M_TARE, M_JOONA, M_AMOUNT, M_CounterNo, M_GrossSlipNo, M_FinalWt, M_BillNo, M_HologramNo, M_SMP_AMT, M_BAD_CANE, M_PAY_LOCK, M_Pay_Lock_Dt, M_Pay_Lock_opr, M_TOK_NO, M_TOK_DT, M_TOK_TM, M_TOK_OPR, M_TOK_SHIFT, M_GROS_NO, M_GROS_DT, M_GROS_TM, M_GROS_OPR, M_GROS_SHIFT, M_TARE_DT, M_TARE_TM, M_TARE_OPR, M_SHIFT, M_IND_NO, M_IND_DT, M_IND_CN, M_W_CLERK, M_TAG, M_ADV_AMT, M_ADV_DT, M_SYS_DT, M_SYS_TM, M_CASHIER, M_SCROLL, M_ADV_FLAG, m_entry_dt, m_entry_opr, m_payflg, m_adnl_amt, Token_no, M_SUPPLY, Mill_Date, rem, M_REMARK, M_HHT, M_CENTRE_HHT, m_adv_Amt20, M_REMARK2, M_G_UNIQUE_NO, M_BILLA_NO, m_wb_no, m_str1, m_str2, m_hologram_no, m_rrpay_rate, m_adv_paid, M_TareSlipNo, ID, logby, logdate, orderby, Comment) Select M_NUMBER, M_DATE, M_CENTRE, M_SOC, M_MODE, M_VILL, M_GROW, M_CATEG, M_VAR, M_GROSS, M_TARE, M_JOONA, M_AMOUNT, M_CounterNo, M_GrossSlipNo, M_FinalWt, M_BillNo, M_HologramNo, M_SMP_AMT, M_BAD_CANE, M_PAY_LOCK, M_Pay_Lock_Dt, M_Pay_Lock_opr, M_TOK_NO, M_TOK_DT, M_TOK_TM, M_TOK_OPR, M_TOK_SHIFT, M_GROS_NO, M_GROS_DT, M_GROS_TM, M_GROS_OPR, M_GROS_SHIFT, M_TARE_DT, M_TARE_TM, M_TARE_OPR, M_SHIFT, M_IND_NO, M_IND_DT, M_IND_CN, M_W_CLERK, M_TAG, M_ADV_AMT, M_ADV_DT, M_SYS_DT, M_SYS_TM, M_CASHIER, M_SCROLL, M_ADV_FLAG, m_entry_dt, m_entry_opr, 
            //, m_adnl_amt, Token_no, M_SUPPLY, Mill_Date, rem, M_REMARK, M_HHT, M_CENTRE_HHT, m_adv_Amt20, M_REMARK2, M_G_UNIQUE_NO, M_BILLA_NO, m_wb_no, m_str1, m_str2, m_hologram_no, m_rrpay_rate, m_adv_paid, M_TareSlipNo, ID,'" + Constr.currentuser + "',GETDATE(),@orderby,@comment from MILL_PUR where M_IND_NO=@indent";
            ////return execute_non_query( QInsetLog, Parameter("@indent", IndentNo), Parameter("@orderby", User), Parameter("@Comment", Comment));
            return 0;
        }

        public DataRow getDataRow(string indno)
        {
            return get_data_row("Select M_GROSS,M_TARE,M_JOONA,M_FinalWt,M_TOK_NO,M_DATE, M_VILL,v.v_name,M_GROW,g_name,g_father,M_MODE,md_name,M_CATEG,ct.Name,M_VAR,vr.vr_name from MILL_PUR M join Grower on M_VILL=g_vill and M_GROW=g_code join Village v on M_VILL=v.v_code join Mode  on M_MODE=md_code join Variety vr on M_VAR=vr.vr_code join Cane_type ct on M_CATEG=ct.Code where M_IND_NO=@ind and M_centre=800", Parameter("@ind", indno));
        }

        //public string checkTareSlipDubli

        public DataTable Rate(string Categ)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("SMPAmt");
            dt.Columns.Add("TotalAmt");
            DataTable dt3 = get_data_set("Select S_GMEarlySMPRate,S_GMEarlyTotRate,S_GMGenSMPRate,S_GMGenTotRate,S_GMRejSMPRate,S_GMRejTotRate from Season").Tables[0];
            if (Categ.ToUpper() == "EARLY")
            {
                if (dt3.Rows[0]["S_GMEarlySMPRate"].ToString() != null && dt3.Rows[0]["S_GMEarlySMPRate"].ToString() != "")
                {
                    dt.Rows[0]["SMPAmt"] = dt3.Rows[0]["S_GMEarlySMPRate"].ToString();
                }
                if (dt3.Rows[0]["S_GMEarlyTotRate"].ToString() != null && dt3.Rows[0]["S_GMEarlyTotRate"].ToString() != "")
                {
                    dt.Rows[0]["TotalAmt"] = dt3.Rows[0]["S_GMEarlyTotRate"].ToString();
                }
            }
            else if (Categ.ToUpper() == "GENERAL")
            {
                if (dt3.Rows[0]["S_GMGenSMPRate"].ToString() != null && dt3.Rows[0]["S_GMGenSMPRate"].ToString() != "")
                {
                    dt.Rows[0]["SMPAmt"] = dt3.Rows[0]["S_GMGenSMPRate"].ToString();
                }
                if (dt3.Rows[0]["S_GMGenTotRate"].ToString() != null && dt3.Rows[0]["S_GMGenTotRate"].ToString() != "")
                {
                    dt.Rows[0]["TotalAmt"] = dt3.Rows[0]["S_GMGenTotRate"].ToString();
                }
            }
            else if (Categ.ToUpper() == "REJECTED")
            {
                if (dt3.Rows[0]["S_GMRejSMPRate"].ToString() != null && dt3.Rows[0]["S_GMRejSMPRate"].ToString() != "")
                {
                    dt.Rows[0]["SMPAmt"] = dt3.Rows[0]["S_GMRejSMPRate"].ToString();
                }
                if (dt3.Rows[0]["S_GMRejTotRate"].ToString() != null && dt3.Rows[0]["S_GMRejTotRate"].ToString() != "")
                {
                    dt.Rows[0]["TotalAmt"] = dt3.Rows[0]["S_GMRejTotRate"].ToString();
                }
            }
            return dt;
        }
        public bool CheckValidDiffGrToTr(string indentno)
        {
            try
            {
                int validdiff = 0;
                string Tim = get_text_data("Select NP_VALUE from Numeric_Parameter where NP_ID = 1 and NP_GROUP = 2");
                if (Tim.Length > 0)
                {
                    validdiff = Convert.ToInt32(Tim);
                }
                // get Indent Gross Time
                //DateTime grosstime = (DateTime)db.Grosses.Where(w => w.G_IndentNo.ToString().Trim() == indentno.Trim()).Select(s => s.G_Cr_Date).FirstOrDefault();
                // get Current Datetime
                //DateTime currenttime = Constr.getDateTime();
                // gross to tare diffrence 
                //TimeSpan diff = currenttime.Subtract(grosstime);
                //int validdiff = (int)db.Numeric_Parameter.Where(w => w.NP_ID == 1 & w.NP_GROUP == 2).Select(s => s.NP_VALUE).FirstOrDefault();

                if (validdiff != 0)
                {
                    DateTime grosstime = DateTime.Parse(get_text_data("Select G_Cr_Date from Gross where G_IndentNo=" + indentno + ""));
                    DateTime currenttime = Constr.getDateTime();
                    TimeSpan diff = currenttime.Subtract(grosstime);
                    if (diff.TotalMinutes >= validdiff)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
                else
                {
                    return true;
                }

            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public string CheckMillPurDublict(string TareSlipNo)
        {
            return get_text_data("select M_NUMBER from MILL_PUR where M_NUMBER=@TareSlipNo", Parameter("TareSlipNo", TareSlipNo));
        }
        public DataTable GetIndentsInfo(string TareSlipNo)
        {
            return get_data_set("Select IS_NO, IS_VILL, IS_GROW, left(IS_CATEG,1)IS_CATEG, IS_FTN, IS_COL, IS_MODE, IS_CENTRE, IS_STATUS, IS_REVAL, IS_IS_DT, IS_DS_DT, IS_SRNO, IS_TYPE, IS_CAL_NO, IS_LFLAG, IS_OLDNO, IS_IS_NO, is_TfrFlag, IS_OPRLOG, is_cont_cd, is_backup_trf, is_indsr, Is_FactReq_Centre, IS_HHT, IS_MSG_FLAG, is_candate, is_alt_cn, is_tag, IS_TAG_DATE, IS_SheetNo, IS_Print_Flag, IS_Pur_Serial, Is_Backlog, is_variety, IS_HologramEna, IS_CancelDate, IS_CancelBy, IS_Cr_By, IS_up_by, IS_Cr_Date, IS_up_Date, unit, IS_RowNo, isweb from Issued where not exists(select 1 from MILL_PUR where M_IND_NO=" + TareSlipNo + ") and not exists(select 1 from Temp_MILL_PUR where M_IND_NO='" + TareSlipNo + "') and is_no='" + TareSlipNo + "'").Tables[0];
        }

        public DataTable MillPurPrint(string MillPurNo)
        {
            // return get_data_set("select M_NUMBER,M_DATE,M_CATEG,M_IND_NO,md_name,so_name,T_TokenNo,T_Date1,g_name,g_father,g_accnum,v_name,g_vill,g_code,M_GROSS,M_TARE,M_JOONA,M_AMOUNT,M_FinalWt,G_Date1,T_Dated,vr_name,g_accnum,Name,M_BD_CD  from TareWtPrintView where  M_NUMBER=@MNumber", Parameter("MNumber", MillPurNo)).Tables[0];
            return get_data_set("select *  from TareWtPrintView where  M_NUMBER=@MNumber", Parameter("MNumber", MillPurNo)).Tables[0];
        }

        public string InsertTare(string IndentNo, string Shift, string CounterNo, DateTime Date, string TRTIME, string GrossSlipNo,
            string VillCode, string GrowerCode, string GWeight, string TWeight, string JWeight, string FWeight, string FImagName, string BImagName, string MAmount, string MSMPAmount, string ModeGroup, string GSTATE, string ExitCounter, string Guser, string CardNo, string GSOC,int SlipNo, int MillNO)
        {
            try
            {
                string WtString = EncryptData.Encrypt(IndentNo + "_" + TWeight, "we2020pi", "we2020sk");
                using (SqlConnection con = new SqlConnection(Constr.constr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "GW_PTARE";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.Parameters.Add(new SqlParameter("IndentNo", IndentNo));
                    cmd.Parameters.Add(new SqlParameter("Shift", Shift));
                    cmd.Parameters.Add(new SqlParameter("CounterNo", CounterNo));
                    SqlParameter spDate = new SqlParameter("TDate", Date);
                    spDate.DbType = DbType.DateTime;
                    cmd.Parameters.Add(spDate);
                    cmd.Parameters.Add(new SqlParameter("TTIME", TRTIME));
                    cmd.Parameters.Add(new SqlParameter("GrossSlipNo", GrossSlipNo));
                    cmd.Parameters.Add(new SqlParameter("VillCode", VillCode));
                    cmd.Parameters.Add(new SqlParameter("GrowerCode", GrowerCode));
                    cmd.Parameters.Add(new SqlParameter("GWeight", GWeight));
                    cmd.Parameters.Add(new SqlParameter("TWeight", TWeight));
                    cmd.Parameters.Add(new SqlParameter("JWeight", JWeight));
                    cmd.Parameters.Add(new SqlParameter("FWeight", FWeight));
                    cmd.Parameters.Add(new SqlParameter("MAmount", MAmount));
                    cmd.Parameters.Add(new SqlParameter("MSMPAmount", MSMPAmount));
                    cmd.Parameters.Add(new SqlParameter("FImagName", FImagName));
                    cmd.Parameters.Add(new SqlParameter("BImagName", BImagName));
                    cmd.Parameters.Add(new SqlParameter("GSTATE", GSTATE));
                    cmd.Parameters.Add(new SqlParameter("ExitCounter", ExitCounter));
                    cmd.Parameters.Add(new SqlParameter("ModeGroup", ModeGroup));
                    cmd.Parameters.Add(new SqlParameter("WtString", WtString));
                    cmd.Parameters.Add(new SqlParameter("Guser", Guser));
                    cmd.Parameters.Add(new SqlParameter("CardNo", CardNo));
                    cmd.Parameters.Add(new SqlParameter("GSOC", GSOC));
                    cmd.Parameters.Add(new SqlParameter("SLIPNO", SlipNo));
                    cmd.Parameters.Add(new SqlParameter("MILLNUMBER", MillNO));
                    SqlParameter spResult = new SqlParameter("res", SqlDbType.VarChar, 100);
                    spResult.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(spResult);
                    //#region PROC_LOG
                    //if (GWControl.DBQUERY_LOG == 1)
                    //{
                    //    StringBuilder sb = new StringBuilder();
                    //    sb.Append("DECLARE res VARCHAR(100);");
                    //    sb.Append(Environment.NewLine);
                    //    sb.Append("BEGIN");
                    //    sb.Append(Environment.NewLine);
                    //    sb.Append(cmd.CommandText + "(");
                    //    sb.Append(Environment.NewLine);
                    //    foreach (SqlParameter oralp in cmd.Parameters)
                    //    {
                    //        if (oralp.Direction == ParameterDirection.Input)
                    //        {
                    //            string pvalue = "";
                    //            if (oralp.DbType == DbType.DateTime)
                    //            {
                    //                DateTime dttemp = Convert.ToDateTime(oralp.Value.ToString());
                    //                pvalue = "to_date('" + dttemp.ToString("dd/MMM/yyyy HH:mm:ss") + "','DD/MON/YYYY HH24:MI:SS')";
                    //            }
                    //            else
                    //            {
                    //                pvalue = "'" + oralp.Value.ToString() + "'";
                    //            }
                    //            sb.Append(oralp.ParameterName + "=>" + pvalue + ",");
                    //            sb.Append(Environment.NewLine);
                    //        }
                    //        else
                    //        {
                    //            sb.Append(oralp.ParameterName + "=>" + oralp.ParameterName);
                    //            sb.Append(Environment.NewLine);
                    //        }
                    //    }
                    //    sb.Append(");");
                    //    sb.Append(Environment.NewLine);
                    //    sb.Append("dbms_output.put_line(res);");
                    //    sb.Append(Environment.NewLine);
                    //    sb.Append("END;");
                    //    sb.Append(Environment.NewLine);
                    //    oracle.OracleDb.LogQuery("InsertTare", "PurTare", sb.ToString());
                    //}
                    //#endregion
                    
                    #region PROC_LOG
                    if (GWControl.DBQUERY_LOG == 1)
                    {
                        StringBuilder sb = new StringBuilder();
                        sb.Append("declare  @res varchar(100);");
                        sb.Append(Environment.NewLine);
                        sb.Append("exec " + cmd.CommandText);
                        sb.Append(Environment.NewLine);
                        foreach (SqlParameter oralp in cmd.Parameters)
                        {
                            if (oralp.Direction == ParameterDirection.Input)
                            {
                                string pvalue = "";
                                if (oralp.DbType == DbType.DateTime)
                                {
                                    DateTime dttemp = Convert.ToDateTime(oralp.Value.ToString());
                                    pvalue = "'" + dttemp.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                                }
                                else
                                {
                                    pvalue = "'" + oralp.Value.ToString() + "'";
                                }
                                sb.Append("@" + oralp.ParameterName + "=" + pvalue + ",");
                                sb.Append(Environment.NewLine);
                            }
                            else
                            {
                                sb.Append("@" + oralp.ParameterName + "=@" + oralp.ParameterName + " OUTPUT");
                                sb.Append(Environment.NewLine);
                            }
                        }
                        sb.Append("print @res");
                        sb.Append(Environment.NewLine);
                        oracle.OracleDb.LogQuery("InsertTare", "PurTare", sb.ToString());
                    }
                    #endregion

                    cmd.ExecuteNonQuery();
                    object Data = cmd.Parameters["res"].Value;
                    if (Data != null)
                    {
                        return Data.ToString();
                    }
                    else
                    {
                        return "";
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public string CheckValidGrossSlipNo(string GrossSlipNo)
        {
            string Query = "Select M_GROS_NO from VIB_MILL_PUR where M_GROS_NO=" + GrossSlipNo;            
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }

        public string GetTareWeightDiff()
        {
            return get_text_data("Select S_SetTareWtDiff from Season");
        }

        public string GetLastTareWeight(string CountreNo)
        {
            return get_text_data("Select M_TARE from MILL_PUR where ID=(select MAX(ID) from MILL_PUR where M_CounterNo=@Counter)", Parameter("Counter", CountreNo));
        }

        public bool checkMillPurchy(string code)
        {
            bool check = false;
            string data = get_text_data("Select 1 from VIB_Mill_Pur where M_NUMBER=@code", Parameter("@code", code));
            if (data.Trim().Length > 0)
            {
                check = true;
            }
            return check;
        }

        public string GetIndentorMillPurNum(string IndentNo, bool Indent, bool MillPurNo)
        {
            string Query = "";
            if (Indent)
            {
                Query = "Select count(M_IND_NO) from VIB_MILL_PUR where M_IND_NO=" + IndentNo + "";
            }
            else if (MillPurNo)
            {
                Query = "Select count(M_NUMBER) from VIB_MILL_PUR where M_NUMBER=" + IndentNo + "";
            }
            return get_text_data(Query);
        }

        public DataTable SearchIndentMillPurNoINMillPur(string IndentNo, bool Indent, bool MillPur)
        {
            string Query = "";
            if (Indent)
            {
                Query = " SELECT M_NUMBER,M_DATE,M_CENTRE,M_MODE,M_VILL,M_GROW,M_CATEG,M_VAR,M_GROSS,M_TARE,M_JOONA,M_CounterNo,M_BD_CD,M_GrossSlipNo,M_FinalWt,M_BillNo,M_HologramNo,M_TROLLYNO,M_CANE_TYPE,M_CANE_QUAL,M_TOK_NO,M_TARE_DT,M_SHIFT,M_IND_NO,Token_no,M_FImagName,M_BImagName,M_GROS_FIMAGE,M_GROS_BIMAGE,M_TOK_IMAGE,Ct.Name,CQ.cc_Name  FROM MILL_PUR M join Cane_type Ct on Ct.Code=M.M_CATEG join Crop_Condition CQ on CQ.cc_Code=M.M_CANE_QUAL  where M_IND_NO='" + IndentNo + "'";
            }
            else if (MillPur)
            {
                Query = " SELECT M_NUMBER,M_DATE,M_CENTRE,M_MODE,M_VILL,M_GROW,M_CATEG,M_VAR,M_GROSS,M_TARE,M_JOONA,M_CounterNo,M_BD_CD,M_GrossSlipNo,M_FinalWt,M_BillNo,M_HologramNo,M_TROLLYNO,M_CANE_TYPE,M_CANE_QUAL,M_TOK_NO,M_TARE_DT,M_SHIFT,M_IND_NO,Token_no,M_FImagName,M_BImagName,M_GROS_FIMAGE,M_GROS_BIMAGE,M_TOK_IMAGE,Ct.Name,CQ.cc_Name  FROM MILL_PUR M join Cane_type Ct on Ct.Code=M.M_CATEG join Crop_Condition CQ on CQ.cc_Code=M.M_CANE_QUAL  where M_NUMBER='" + IndentNo + "'";
            }
            return get_data_set(Query).Tables[0];
        }

        public string GetIndentMillPurInGross(string IndentNo)
        {
            return get_text_data("Select count(g_indentno) from gross where g_indentno=" + IndentNo + " ");
        }

        public DataTable SearchIndentMillPurInGross(string IndentNo)
        {
            return get_data_set("select G_VillCode,G_GrowerCode,G_Variety,G_ModSupp,G_CaneCategory,G_GrossWt,G_BD_CD,G_GrossSlipNo,G_BillNo,G_HologramNo,G_IndentNo,G_FImagName,G_BImagName,G_TokCentre,G_TokenNo,G_TokCaneQuality,G_TokCaneType,G_Trolly,G_Cr_by,G_Cr_Date,G_TokImage,G_Shift,G_CounterNo,M.Name,CQ.cc_Name from Gross G join Cane_type M on M.Code=G.G_CaneCategory join Crop_Condition CQ on CQ.cc_Code=G.G_TokCaneQuality where G_IndentNo='" + IndentNo + "'").Tables[0];
        }

        public string GetIndentMillPurInToken(string IndentNo)
        {
            return get_text_data("Select count(T_IndentNo) from TOKEN where T_IndentNo=" + IndentNo + "");
        }

        public DataTable SearchIndentMillPurNoInToken(string IndentNo)
        {
            return get_data_set("select T_IndentNo,T_VillCode,T_GrowerCode,T_ModSupp,T_CaneCategory,T_CaneQuality,T_Cane_TYPE,T_Variety,T_BD_CD,T_BillaNo,T_HologramNo,T_TokenNo,T_TrollyNo,T_ImageName,T_KattaNo,T_IsFree,T_Cr_Date,T_Cr_by,T_Shift,T_CentreCode,T_alt_Cen,T_CounterNo,T_Dated,M.Name,CQ.cc_Name from Token T join Cane_type M on M.Code=T.T_CaneCategory join Crop_Condition CQ on CQ.cc_Code=t.T_CaneQuality  where T_IndentNo='" + IndentNo + "'").Tables[0];
        }

        public string GetCardRunStatus(string Cardnumber)
        {
            return get_text_data("Select sc_crd_run_status from cardnumber where sc_cardnumber='" + Cardnumber + "'");
        }

        public string GetCardSearchInMillPur(string CardNumber)
        {
            return get_text_data("Select count(M_IND_NO) from MILL_PUR where M_CardNo='" + CardNumber + "' and ID=(Select Max(ID) from MILL_PUR where M_CardNo='" + CardNumber + "')");
        }

        public DataTable GetDateOnCardInMillPur(string CardNumber)
        {
            return get_data_set("SELECT M_NUMBER,M_DATE,M_CENTRE,M_MODE,M_VILL,M_GROW,M_CATEG,M_VAR,M_GROSS,M_TARE,M_JOONA,M_CounterNo,M_BD_CD,M_GrossSlipNo,M_FinalWt,M_BillNo,M_HologramNo,M_TROLLYNO,M_CANE_TYPE,M_CANE_QUAL,M_TOK_NO,M_TARE_DT,M_SHIFT,M_IND_NO,Token_no,M_FImagName,M_BImagName,M_GROS_FIMAGE,M_GROS_BIMAGE,M_TOK_IMAGE,Ct.Name,CQ.cc_Name  FROM MILL_PUR M join Cane_type Ct on Ct.Code=M.M_CATEG join Crop_Condition CQ on CQ.cc_Code=M.M_CANE_QUAL  where  M_CardNo='" + CardNumber + "' and ID=(Select Max(ID) from MILL_PUR where M_CardNo=" + CardNumber + ")").Tables[0];
        }

        public string CardSearchInGross(string CardNum)
        {
            return get_text_data("Select count(g_indentno) from gross where G_CardNo='" + CardNum + "'");
        }

        public DataTable GetDataOnCardInGross(string CardNum)
        {
            return get_data_set("select G_VillCode,G_GrowerCode,G_Variety,G_ModSupp,G_CaneCategory,G_GrossWt,G_BD_CD,G_GrossSlipNo,G_BillNo,G_HologramNo,G_IndentNo,G_FImagName,G_BImagName,G_TokCentre,G_TokenNo,G_TokCaneQuality,G_TokCaneType,G_Trolly,G_Cr_by,G_Cr_Date,G_Shift,G_CounterNo,G_TokImage,M.Name,CQ.cc_Name,G_Tok_Alt_Cen from Gross G join Cane_type M on M.Code=G.G_CaneCategory join Crop_Condition CQ on CQ.cc_Code=G.G_TokCaneQuality where G_CardNo='" + CardNum + "'").Tables[0];
        }

        public string CardSearchInToken(string CardNo)
        {
            return get_text_data("Select count(T_IndentNo) From TOKEN where T_CardNo='" + CardNo + "'");
        }

        public DataTable GetDataOnCardInToken(string CardNum)
        {
            return get_data_set("select T_IndentNo,T_VillCode,T_GrowerCode,T_ModSupp,T_CaneCategory,T_CaneQuality,T_Cane_TYPE,T_Variety,T_BD_CD,T_BillaNo,T_HologramNo,T_TokenNo,T_TrollyNo,T_ImageName,T_KattaNo,T_IsFree,T_Cr_Date,T_Cr_by,T_Shift,T_CentreCode,T_alt_Cen,T_CounterNo,T_Dated,M.Name,CQ.cc_Name from Token T join Cane_type M on M.Code=T.T_CaneCategory join Crop_Condition CQ on CQ.cc_Code=t.T_CaneQuality  where T_CardNo='" + CardNum + "'").Tables[0];
        }

        public DataTable GetDateOnPurIndentInPurchase(string CardNum, bool PInden, bool PMillPur)
        {
            string Query = "";
            if (PInden)
            {
                Query = " SELECT M_NUMBER,M_DATE,M_CENTRE,M_BD_CD,M_MODE,M_VILL,M_GROW,M_CATEG,M_VAR,M_GROSS,M_TARE,M_JOONA,M_CounterNo,M_GrossSlipNo,M_FinalWt,M_AMOUNT,M_BillNo,M_HologramNo,M_TROLLYNO,M_CANE_TYPE,M_CANE_QUAL,M_TOK_NO,M_TARE_DT,M_SHIFT,M_IND_NO,Token_no,M_FImagName,M_BImagName,M_GROS_FIMAGE,M_GROS_BIMAGE,M_TOK_IMAGE,Ct.Name,CQ.cc_Name  FROM Purchase M join Cane_type Ct on Ct.Code=M.M_CATEG join Crop_Condition CQ on CQ.cc_Code=M.M_CANE_QUAL  where M_IND_NO='" + CardNum + "'";
            }
            else if (PMillPur)
            {
                Query = " SELECT M_NUMBER,M_DATE,M_CENTRE,M_BD_CD,M_MODE,M_VILL,M_GROW,M_CATEG,M_VAR,M_GROSS,M_TARE,M_JOONA,M_CounterNo,M_GrossSlipNo,M_FinalWt,M_AMOUNT,M_BillNo,M_HologramNo,M_TROLLYNO,M_CANE_TYPE,M_CANE_QUAL,M_TOK_NO,M_TARE_DT,M_SHIFT,M_IND_NO,Token_no,M_FImagName,M_BImagName,M_GROS_FIMAGE,M_GROS_BIMAGE,M_TOK_IMAGE,Ct.Name,CQ.cc_Name  FROM Purchase M join Cane_type Ct on Ct.Code=M.M_CATEG join Crop_Condition CQ on CQ.cc_Code=M.M_CANE_QUAL  where M_NUMBER='" + CardNum + "'";
            }
            return get_data_set(Query).Tables[0];
        }

        public string getLastTare(string vill, string grow)
        {
            string Query = "SELECT TOP(1) (M_TARE*100)LT FROM VIB_MILL_PUR WHERE M_VILL='"+vill+ "' AND M_GROW='" + grow + "' AND M_CENTRE='"+GWControl.MILL_GATE_CODE+"' ORDER BY M_TR_DATE_TIME DESC";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }

        public bool CheckValidDiffTokenToGr(DateTime tokDatetime, string indentno, string Mode, string Counter, out string DiffMin,out int region)
        {
            bool Rv = false;
            region = 0;
            try
            {
               
                int validdiffmin = 0, validdiffmax = 0;
                validdiffmax = GWControl.GROSS_TO_TARE_TIME_MAXIMUM_MINUTS;
                validdiffmin = GWControl.GROSS_TO_TARE_TIME_MINIMUM_MINUTS;
                DateTime currenttime = Constr.getDateTime();
                TimeSpan diff = currenttime.Subtract(tokDatetime);
                DiffMin = Convert.ToInt64(diff.TotalMinutes).ToString();
                if (diff.TotalMinutes >= validdiffmin && diff.TotalMinutes <= validdiffmax)
                {
                    Rv = true;
                }
                else
                {
                    Rv = false;
                }

                if (!Rv)
                {
                    if (diff.TotalMinutes > validdiffmax)
                    {
                        region = 5;
                        if (!GWControl.CheckAbnormalStatus("1", indentno, "5"))
                        {
                            GWControl.InsertAbnormal("1", indentno, "0", Mode, "0", Counter, "3", "5", "0", "0", "Mintues Diff:" + Convert.ToInt32(diff.TotalMinutes) + " Max Gap Gross-Tare:" + GWControl.GROSS_TO_TARE_TIME_MAXIMUM_MINUTS);
                        }
                    }
                    else 
                    {
                        region = 4;
                        if (!GWControl.CheckAbnormalStatus("1", indentno, "4"))
                        {
                            GWControl.InsertAbnormal("1", indentno, "0", Mode, "0", Counter, "3", "4", "0", "0", "Mintues Diff:" + Convert.ToInt32(diff.TotalMinutes) + " Min Gap Gross-Tare:" + GWControl.GROSS_TO_TARE_TIME_MINIMUM_MINUTS);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DiffMin = "0";
                Rv = false;
            }
            return Rv;
        }


    }
}
