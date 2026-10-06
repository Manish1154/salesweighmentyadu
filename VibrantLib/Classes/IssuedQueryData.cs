using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes.comman;


namespace VibrantLib.Classes
{

    public class IssuedQueryData
    {
        public DataSet Getdata(string PurchyNo, string VillCode, string Grower, string centre, string CalenderNo, string PurchyMode, string Categry, string FTN, string Col, string Status, string PurchyType, string SRNO, string Mobile, DateTime DisDate, DateTime IssueDate)
        {
            string WhereCondition = "";
            if (PurchyNo.Trim().Length > 0)
            {
                WhereCondition += "and  IS_no=" + PurchyNo;
            }

            if (VillCode.Trim().Length > 0)
            {
                WhereCondition += " and is_vill=" + VillCode;
            }
            if (Grower.Trim().Length > 0)
            {
                WhereCondition += " and is_grow=" + Grower;
            }
            if (centre.Trim().Length > 0)
            {
                WhereCondition += " and is_centre=" + centre;
            }
            if (CalenderNo.Trim().Length > 0)
            {
                WhereCondition += " and is_cal_no=" + CalenderNo;
            }
            if (PurchyMode.Trim().Length > 0)
            {
                WhereCondition += " and is_mode=" + PurchyMode;
            }
            if (Categry.Trim().Length > 0)
            {
                WhereCondition += " and is_categ=" + Categry;
            }
            if (FTN.Trim().Length > 0)
            {
                WhereCondition += " and is_ftn=" + FTN;

            }
            if (Col.Trim().Length > 0)
            {
                WhereCondition += " and is_col=" + Col;
            }
            if (Status.Trim().Length > 0)
            {
                WhereCondition += " and is_status=" + Status;
            }
            if (PurchyType.Trim().Length > 0)
            {
                WhereCondition += " and Is_Type=" + PurchyType;
            }
            if (SRNO.Trim().Length > 0)
            {
                WhereCondition += " and is_srno=" + SRNO;
            }
            if (Mobile.Length > 0)
            {
                WhereCondition += " and g_phonno='" + Mobile + "'";
            }
            if (DisDate != new DateTime())
            {

                WhereCondition += " and CAST(is_ds_dt AS DATE)='" + DisDate.ToString("dd-MMM-yyyy") + "'";
            }
            if (IssueDate != new DateTime())
            {
                WhereCondition += " and CAST(is_is_dt AS DATE)='" + IssueDate.ToString("dd-MMM-yyyy") + "'";
            }
            string Query = @"select IS_NO, is_vill, v_name,IS_Grow,g_name,g_phone,g_father, is_categ, is_ftn, is_col,is_cal_no,is_mode,md_name, is_centre, c_name, is_status,
                            Format(is_ds_dt,'dd-MM-yyyy')is_ds_dt,Format(is_is_dt,'dd-MM-yyyy')is_is_dt ,is_srno,is_type 
                            from Vib_Issued left outer join vib_centre on c_code=is_centre left outer join vib_village on v_code= is_vill left outer join 
                            vib_grower on g_code = is_grow and g_vill= is_vill left outer join vib_modes on md_code= is_mode where 1 = 1 " + WhereCondition;

            return oracle.OracleDb.get_Dataset(Query, Constr.constr);

        }

        public DataSet Token_Data(string TokenNo, string VillCode, string Grower, string Indcentre, string IndNo, string SMode, string Shift, string TokenOp, string Variety, DateTime TokenDate, DateTime IndDate, string Time, string Categ, string Card, string Mobile,string Counter)
        {
            string Condition = "";
            if (TokenNo.Length > 0)
            {
                Condition += " and tk_No=" + TokenNo;
            }
            if (Time.Length > 0)
            {
                Condition += " and Tk_Time=" + Time;
            }
            if (VillCode.Length > 0)
            {
                Condition += " and tk_vill=" + VillCode;
            }
            if (Grower.Length > 0)
            {
                Condition += " and tk_Grower=" + Grower;
            }
            if (Indcentre.Length > 0)
            {
                Condition += " and tk_IndCN=" + Indcentre;
            }
            if (IndNo.Length > 0)
            {
                Condition += " and tk_IndNo=" + IndNo;
            }
            if (SMode.Length > 0)
            {
                Condition += " and tk_mode=" + SMode;
            }
            if (TokenDate != new DateTime())
            {
                Condition += " and CAST(Tk_Date AS DATE)='" + TokenDate.ToString("dd-MMM-yyyy") + "'";
            }
            if (Variety.Length > 0)
            {
                Condition += " and Tk_Var=" + Variety;
            }
            if (IndDate != new DateTime())
            {
                Condition += " and CAST(Tk_InDDT AS DATE)='" + IndDate.ToString("dd-MMM-yyyy") + "'";
            }
            if (Shift.Trim().Length > 0)
            {
                Condition += " and tk_shift='" + Shift.ToUpper() + "'";
            }
            if (TokenOp.Trim().Length > 0)
            {
                Condition += " and tk_opr='" + TokenOp.ToUpper() + "'";
            }
            if (Card.Length > 0)
            {
                Condition += " and tk_card_no=" + Card;
            }
            if (Categ.Length > 0)
            {
                Condition += " and tk_categ=" + Categ;
            }
            if (Mobile.Length > 0)
            {
                Condition += " and g_phonno=" + Mobile;
            }
            if (Counter.Length > 0)
            {
                Condition += " and TK_WB_NO=" + Counter;
            }

            string query = @"select Tk_No, Format(Tk_Date,'dd-MM-yyyy')Tk_Date, Tk_Time, Tk_Vill, v_name, Tk_Mode, md_Name,tk_Grower,g_name, g_father,g_phone g_phonno ,Tk_INDNO, 
                            Format(Tk_InDDT,'dd-MM-yyyy')Tk_InDDT, Tk_INDCN, Tk_Var,vr_name,TK_SHIFT,TK_OPR, tk_categ,tk_card_no,TK_WB_NO from vib_token left outer join vib_village on v_code = tk_vill left outer join 
                            vib_grower on g_code= tk_grower and g_vill=Tk_Vill left outer join vib_modes on md_code = tk_mode LEFT OUTER join Vib_Variety on vr_code=Tk_Var
                            where 1 = 1  " + Condition;
                            query += " order by tk_vill, tk_grower";
            return oracle.OracleDb.get_Dataset(query, Constr.constr);
        }
        public DataTable getVarName(string code)
        {
            string query = @"Select vr_name , vr_catg from Vib_Variety where vr_code = '" + code + "'";
            return oracle.OracleDb.get_Table(query, Constr.constr);
        }
        public string getModeName(string Mode)
        {
            string query = "select Md_name from vib_modes where MD_Code ='" + Mode + "'";
            return oracle.OracleDb.get_String(query, Constr.constr);
        }
        public string getSubModeCode(string Token)
        {
            string query = "select TK_SUBMODE from Vib_token where tk_no='"+ Token + "'";
            return oracle.OracleDb.get_String(query, Constr.constr);
        }

        public DataSet GrossWT(string GrosSLip, string VillCode, string Grower, string Indcentre, string IndNo, string SMode, string Shift, string GrossOp, string TokenNo, string Variety, string GrossWT, string Card, string Mobile, DateTime GrossDate, DateTime IndDate, string Time,string GrossCounter)
        {
            string Condition = "";
            if (GrosSLip.Length > 0)
            {
                Condition += " and GR_No=" + GrosSLip;
            }
            if (Time.Length > 0)
            {
                Condition += " and Gr_Time=" + Time;
            }
            if (VillCode.Length > 0)
            {
                Condition += " and gr_vill=" + VillCode;
            }
            if (Grower.Length > 0)
            {
                Condition += " and gr_growr=" + Grower;
            }

            if (Indcentre.Length > 0)
            {
                Condition += " and gr_indcn=" + Indcentre;
            }
            if (IndNo.Length > 0)
            {
                Condition += " and gr_indno=" + IndNo;
            }
            if (SMode.Length > 0)
            {
                Condition += " and gr_mode=" + SMode;
            }
            if (TokenNo.Length > 0)
            {
                Condition += " and gr_token=" + TokenNo;
            }
            if (Variety.Length > 0)
            {
                Condition += " and gr_var=" + Variety;
            }
            if (Card.Length > 0)
            {
                Condition += " and gr_card_no=" + Card;
            }
            if (Mobile.Length > 0)
            {
                Condition += " and g_phonno=" + Mobile;
            }
            if (Shift.Trim().Length > 0)
            {
                Condition += " and gr_shift='" + Shift.ToUpper() + "'";
            }
            if (GrossOp.Trim().Length > 0)
            {
                Condition += " and gr_opr='" + GrossOp.ToUpper() + "'";
            }
            if (GrossDate != new DateTime())
            {
                Condition += " and CAST(Gr_Date AS DATE)='" + GrossDate.ToString("dd-MMM-yyyy") + "'";
            }
            if (IndDate != new DateTime())
            {
                Condition += " and CAST(gr_inddt AS DATE)='" + IndDate.ToString("dd-MMM-yyyy") + "'";
            }
            if (GrossWT.Length > 0 && GrossWT != "0.000")
            {
                Condition += " and gr_qty='" + GrossWT + "'";
            }
            if (GrossCounter.Length > 0)
            {
                Condition += " and gr_wb_no='" + GrossCounter + "'";
            }
            string query = @"select GR_No,Format(Gr_Date,'dd-MM-yyyy')Gr_Date, Gr_Time,Gr_vill,v_name,gr_growr,g_name,g_father,g_phone,gr_indno,Format(gr_inddt,'dd-MM-yyyy')gr_inddt,gr_wb_no,
                            gr_indcn,gr_var,vr_name,gr_shift,gr_card_no,GR_CATEG, gr_token,gr_mode,md_name,gr_opr,gr_qty,gr_str1,GR_FACT_VEH_NO from vib_gross join vib_village on v_code = gr_vill join vib_grower on g_code = gr_growr
                            and g_vill = Gr_vill LEFT OUTER join vib_modes on md_code = gr_mode LEFT OUTER join Vib_Variety on vr_code=gr_var  where 1 = 1" + Condition;
            return oracle.OracleDb.get_Dataset(query, Constr.constr);
        }
        public bool Update_PurchaseGross(string Slip, string TokenNo, string IndNo,string _Query)
        {
            bool s = false;
            string query = "Update vib_gross set "+_Query+" where GR_No = '" + Slip + "' and gr_indno='" + IndNo + "' and gr_token='" + TokenNo + "'";
            int i = oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            if (i > 0)
            {
                s = true;
            }
            return s;
        }


        public DataSet Truck_Data(string TokenNo, string CentreCode, string TokenTime, string Nil, string TruckNo, string ChallanNo, string CentreBal, string Transporter, string centreClerk, string TokenClrk, string Categ, string Card, string ChalanQty, DateTime TokenDate, DateTime ArrDate, DateTime DepDate)
        {
            string Condition = "";
            if (TokenNo.Trim().Length > 0)
            {
                Condition += " and tt_no=" + TokenNo;
            }
            if (CentreCode.Trim().Length > 0)
            {
                Condition += " and tt_cnt=" + CentreCode;
            }
            if (TokenTime.Trim().Length > 0)
            {
                Condition += " and tt_Time=" + TokenTime;
            }
            if (Nil.Trim().Length > 0)
            {
                Condition += " and tt_Nill=" + Nil;
            }
            if (TruckNo.Trim().Length > 0)
            {
                Condition += " and tt_Truck='" + TruckNo.ToUpper() + "'";
            }

            if (ChallanNo.Trim().Length > 0)
            {
                Condition += " and TT_CHLN=" + ChallanNo;
            }
            if (CentreBal.Trim().Length > 0 && CentreBal != "0.000")
            {
                Condition += " and TT_99BAL='" + CentreBal + "'";
            }
            if (Transporter.Trim().Length > 0)
            {
                Condition += " and tt_tp_cd=" + Transporter;
            }
            if (centreClerk.Trim().Length > 0)
            {
                Condition += " and tt_cclerk='" + centreClerk.ToUpper() + "'";
            }
            if (TokenClrk.Trim().Length > 0)
            {
                Condition += " and TT_Oper='" + TokenClrk.ToUpper() + "'";

            }
            if (Card.Trim().Length > 0)
            {
                Condition += " and tt_card_NO=" + Card;
            }
            if (Categ.Length > 0)
            {
                Condition += " and tt_CaTEG=" + Categ;
            }
            if (ChalanQty.Trim().Length > 0 && ChalanQty != "0.000")
            {
                Condition += " and TT_99BAL='" + ChalanQty + "'";
            }
            if (TokenDate != new DateTime())
            {
                Condition += " and CAST(TT_Date AS DATE)='" + TokenDate.ToString("dd-MMM-yyyy") + "'";
            }
            if (ArrDate != new DateTime())
            {
                Condition += " and CAST(tt_A_CDT AS DATE)='" + ArrDate.ToString("dd-MMM-yyyy") + "'";
            }
            if (DepDate != new DateTime())
            {
                Condition += " and CAST(TT_D_CDT AS DATE)='" + DepDate.ToString("dd-MMM-yyyy") + "'";
            }
            string query = @"select tt_no,TT_C_Wt,Format(TT_Date,'dd-MM-yyyy')TT_Date,TT_Time,tt_cnt,c_name,TT_NILL,tt_truck,Format(tt_A_CDT,'dd-MM-yyyy')tt_A_CDT,tt_A_CNT,Format(TT_D_CDT,'dd-MM-yyyy')TT_D_CDT,TT_D_CNT,TT_CHLN,TT_Oper,TT_99BAL, tt_tp_cd,TP_Name, tt_cclerk,CL_NAME,tt_card_NO,tt_CaTEG
                            from vib_t_token join vib_centre on c_code=TT_cnt join vib_centre_clerk on CL_Code= tt_cclerk Join  vib_Trans on tp_code=tt_tp_cd
                            " + Condition;
            return oracle.OracleDb.get_Dataset(query, Constr.constr);
        }

        public String CheckMode(string Mode)
        {
            string query = @"Select Md_code from vib_modes where md_code= '" + Mode + "'";
            return oracle.OracleDb.get_String(query, Constr.constr);
        }
        public String CheckTruck(string Truck)
        {
            string query = @"Select Tr_no from vib_trucks  where Tr_no= '" + Truck + "'";
            return oracle.OracleDb.get_String(query, Constr.constr);
        }
        public String CheckTransporter(string code)
        {
            string query = @"Select Tp_Code from VIB_TRANS Where Tp_Code = '" + code + "'";
            return oracle.OracleDb.get_String(query, Constr.constr);
        }
        public String CheckLoader(string Loadercode)
        {
            string query = @"select Ld_code from VIB_LOADER where Ld_code = '" + Loadercode + "'";
            return oracle.OracleDb.get_String(query, Constr.constr);
        }
       

        public bool Update_TruckDat(string Challan, string GatePass, string Query)
        {
            bool s = false;
            string query = "Update vib_Truckdat set " + Query + " where T_CHALLAN = '" + Challan + "' and T_GETPASS='" + GatePass + "'";
            int i = oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            if (i > 0)
            {
                s = true;
            }
            return s;
        }
        public DataSet TruckEnq(string ChallanNo, string GetPas, string TruckNo, string CentreCode, string Mode, string Loader, string shift, string CATime, string CDTime, string MATime, string CentreBal, string Transporter, string GrossWT, string TareWt, string JoonaWT, string Final, string CQty, DateTime CAdt, DateTime CDdt, DateTime Mdt, DateTime GDt, DateTime TDt, string Card, string Categ)
        {
            string Condition = "";
            if (ChallanNo.Trim().Length > 0)
            {
                Condition += " and T_CHALLAN=" + ChallanNo;
            }
            if (TruckNo.Trim().Length > 0)
            {
                Condition += " and T_TRUCK='" + TruckNo.ToUpper() + "'";
            }
            if (CentreCode.Trim().Length > 0)
            {
                Condition += " and T_CENTRE=" + CentreCode;
            }
            if (Mode.Length > 0)
            {
                Condition += " and T_MODE=" + Mode;
            }
            if (Loader.Length > 0)
            {
                Condition += " and T_LD_CD=" + Loader;
            }
            if (shift.Trim().Length > 0)
            {
                Condition += " and T_SHIFT='" + shift.ToUpper() + "'";
            }
            if (CATime.Length > 0)
            {
                Condition += " and T_A_CNT=" + CATime;
            }
            if (CDTime.Length > 0)
            {
                Condition += " and T_D_CNT=" + CDTime;
            }
            if (MATime.Length > 0)
            {
                Condition += " and T_A_MILL=" + MATime;
            }
            if (CentreBal.Trim().Length > 0 && CentreBal != "0.000")
            {
                Condition += " and t_99BAL='" + CentreBal + "'";
            }
            if (Transporter.Trim().Length > 0)
            {
                Condition += " and T_TP_CD=" + Transporter;
            }
            if (GrossWT.Length > 0 && GrossWT != "0.000")
            {
                Condition += " and T_GROSS='" + GrossWT + "'";
            }
            if (JoonaWT.Length > 0 && JoonaWT != "0.000")
            {
                Condition += " and T_JOONA='" + JoonaWT + "'";
            }
            if (Final.Length > 0 && Final != "0.00" && Final != "0.000")
            {
                Condition += " and T_GROSS-T_TARE-T_JOONA='" + Final + "'";
            }
            if (TareWt.Length > 0 && TareWt != "0.000")
            {
                Condition += " and T_TARE='" + TareWt + "'";
            }
            if (CQty.Length > 0 && CQty != "0.000")
            {
                Condition += " and t_ch_qt='" + CQty + "'";
            }
            if (CAdt != new DateTime())
            {
                Condition += " and CAST(T_A_CNDT AS DATE)='" + CAdt.ToString("dd-MMM-yyyy") + "'";
            }
            if (CDdt != new DateTime())
            {
                Condition += " and CAST(T_D_CNDT AS DATE)='" + CDdt.ToString("dd-MMM-yyyy") + "'";
            }
            if (Mdt != new DateTime())
            {
                Condition += " and CAST(T_A_MILLDT AS DATE)='" + Mdt.ToString("dd-MMM-yyyy") + "'";
            }
            if (GDt != new DateTime())
            {
                Condition += " and CAST(T_G_DATE AS DATE)='" + GDt.ToString("dd-MMM-yyyy") + "'";
            }
            if (TDt != new DateTime())
            {
                Condition += " and CAST(T_DATE AS DATE)='" + TDt.ToString("dd-MMM-yyyy") + "'";
            }
            if (Card.Trim().Length > 0)
            {
                Condition += " and t_card_no=" + Card;
            }
            if (Categ.Trim().Length > 0)
            {
                Condition += " and t_categ=" + Categ;
            }
            string query = @"select T_CHALLAN,T_GETPASS,t_card_no,t_categ,T_TRUCK,Format(T_A_CNDT,'dd-MM-yyyy')T_A_CNDT,T_A_CNT,Format(T_D_CNDT,'dd-MM-yyyy')T_D_CNDT,T_D_CNT,Format(T_A_MILLDT,'dd-MM-yyyy')T_A_MILLDT,T_A_MILL,T_GROSS,T_TARE,T_JOONA,T_LD_CD,LD_NAME,T_MODE,T_TP_CD,TP_NAME,T_CENTRE,C_NAME,t_99BAL,T_SHIFT,Format(T_G_DATE,'dd-MM-yyyy')T_GR_DATE_TIME,Format(T_DATE,'dd-MM-yyyy')T_TR_DATE_TIME,t_time,t_g_wmnt,t_ch_qt
            ,T_GROSS-T_TARE-T_JOONA as Finalwt,T_STR1,T_STR2 FROM VIB_TRUCKDAT JOIN VIB_CENTRE ON C_CODE = T_CENTRE JOIN VIB_LOADER ON LD_CODE = T_LD_CD JOIN VIB_TRANS ON TP_CODE = T_TP_CD  where 1=1 " + Condition;
            return oracle.OracleDb.get_Dataset(query, Constr.constr);

        }

        public DataTable Transporter(string code)
        {
            string query = @"select TR_NO,TP_NAME,TP_CODE from VIB_TRUCKS  left outer join  VIB_TRANS ON TR_TP_CD = TP_CODE where TR_NO = '" + code + "'";
            return oracle.OracleDb.get_Table(query, Constr.constr);
        }
        public string TranName(string TCode)
        {
            string q = @"select TP_NAME from VIB_TRANS where TP_CODE = '" + TCode + "'";
            return oracle.OracleDb.get_String(q, Constr.constr);
        }
        public string LoderName(string TCode)
        {
            string q = @"select LD_NAME from VIB_LOADER where Ld_code = '" + TCode + "'";
            return oracle.OracleDb.get_String(q, Constr.constr);
        }


        public DataSet MillPur(string PurchyNo, string shift, string soc, string PCnt, string Vill, string Grow, string Var, string Mode, string IndCnt, string IndNo, string FactVehicleNo, string GrossWt, string TareWt, string Joona, string PurchyAmt, string SmpAmt, string NetWt, string TareOpr, string PayVou, string PAmt, string AdvAmt, string AdvVou, string CntClk, string Premium, string GClrk, string Challan, string Truck, string Card, string Categ, string Mobile, DateTime PurDT, DateTime IndDT, DateTime PayDT, DateTime AdvDT,string Counter)
        {
            string Condition = "";
            if (PurchyNo.Trim().Length > 0)
            {
                Condition += " and M_Number=" + PurchyNo;
            }
            if (shift.Trim().Length > 0)
            {
                Condition += " and m_shift='" + shift.ToUpper() + "'";
            }
            if (Vill.Length > 0)
            {
                Condition += " and m_vill=" + Vill;
            }
            if (soc.Length > 0)
            {
                Condition += " and m_soc=" + soc;
            }
            if (PCnt.Length > 0)
            {
                Condition += " and M_CENTRE=" + PCnt;
            }
            if (Grow.Length > 0)
            {
                Condition += " and m_grow=" + Grow;
            }
            if (Var.Length > 0)
            {
                Condition += " and m_var=" + Var;
            }
            if (Mode.Length > 0)
            {
                Condition += " and m_mode=" + Mode;
            }
            if (IndCnt.Trim().Length > 0)
            {
                Condition += " and m_ind_cn=" + IndCnt;
            }
            if (FactVehicleNo.Trim().Length > 0)
            {
                Condition += " and M_FACT_VEH_NO=" + FactVehicleNo;
            }
            if (PurchyAmt.Trim().Length > 0 && PurchyAmt != "0.00")
            {
                Condition += " and m_amount=" + PurchyAmt;
            }
            if (SmpAmt.Trim().Length > 0 && SmpAmt != "0.00")
            {
                Condition += " and m_smp_amt=" + SmpAmt;
            }
            if (IndNo.Length > 0)
            {
                Condition += " and m_ind_no=" + IndNo;
            }
            if (GrossWt.Length > 0 && GrossWt != "0.00")
            {
                Condition += " and m_gross='" + GrossWt + "'";
            }
            if (Joona.Length > 0 && Joona != "0.00")
            {
                Condition += " and m_joona='" + Joona + "'";
            }
            if (NetWt.Length > 0 && NetWt != "0.00")
            {
                Condition += " and m_gross-m_tare-m_joona ='" + NetWt + "'";
            }
            if (TareWt.Length > 0 && TareWt != "0.00")
            {
                Condition += " and m_tare='" + TareWt + "'";
            }
            if (TareOpr.Length > 0)
            {
                Condition += " and m_tare_opr='" + TareOpr.ToUpper() + "'";
            }
            if (PayVou.Trim().Length > 0)
            {
                Condition += " and m_pay_vr=" + PayVou;
            }
            if (PAmt.Trim().Length > 0 && PAmt != "0.00")
            {
                Condition += " and p_pay_amt='" + PAmt + "'";
            }
            if (AdvAmt.Trim().Length > 0 && AdvAmt != "0.00")
            {
                Condition += " and m_adv_amt='" + AdvAmt + "'";
            }
            if (AdvVou.Trim().Length > 0)
            {
                Condition += " and M_SCROLL=" + AdvVou;
            }
            if (CntClk.Trim().Length > 0)
            {
                Condition += " and m_cntclrk='" + CntClk.ToUpper() + "'";
            }
            if (GClrk.Trim().Length > 0)
            {
                Condition += " and M_GROS_OPR='" + GClrk.ToUpper() + "'";
            }
            if (Premium.Trim().Length > 0)
            {
                Condition += " and m_premium=" + Premium;
            }
            if (Card.Trim().Length > 0)
            {
                Condition += " and m_card_no=" + Card;
            }
            if (Challan.Trim().Length > 0)
            {
                Condition += " and m_challan=" + Challan;
            }
            if (Truck.Trim().Length > 0)
            {
                Condition += " and M_TRUCK='" + Truck.ToUpper() + "'";
            }
            if (Mobile.Length > 0)
            {
                Condition += " and g_phonno=" + Mobile;
            }
            if (Categ.Length > 0)
            {
                Condition += " and m_categ=" + Categ;
            }
            if (PurDT != new DateTime())
            {
                Condition += " and CAST(m_date AS DATE)='" + PurDT.ToString("dd-MMM-yyyy") + "'";
            }
            if (IndDT != new DateTime())
            {
                Condition += " and CAST(m_ind_dt AS DATE)='" + IndDT.ToString("dd-MMM-yyyy") + "'";
            }
            if (AdvDT != new DateTime())
            {
                Condition += " and CAST(m_adv_dt AS DATE)='" + AdvDT.ToString("dd-MMM-yyyy") + "'";
            }
            if (PayDT != new DateTime())
            {
                Condition += " and CAST(m_paydt AS DATE)='" + PayDT.ToString("dd-MMM-yyyy") + "'";
            }
            if (Counter.Length > 0)
            {
                Condition += " and M_TR_WB_NO=" + Counter;
            }
            string query = @"select M_Number,Format(m_date,'dd-MM-yyyy')m_date,m_shift,m_soc,So_name,m_vill,v_name,m_grow,g_name,G_FATHER,g_phone,m_var,
                            vr_name,m_mode,md_name,m_ind_cn,c2.c_name nam2,m_ind_no,Format(m_ind_dt,'dd-MM-yyyy')m_ind_dt,m_gross,m_tare,m_joona,
                            m_truck,m_cntclrk,cl_name,m_challan,m_categ,m_premium,m_card_no,m_name ,
                            m_tare_opr,m_pay_vr,Format(m_paydt,'dd-MM-yyyy')M_paydt,Format(m_adv_dt,'dd-MM-yyyy')m_adv_dt,m_adv_amt,M_CENTRE,c1.C_NAME nam1,m_amount,M_SMP_AMT,
                            M_GROS_OPR,user_name,M_SCROLL,m_gross-m_tare-m_joona as netWt,M_str1,M_str2, M_FACT_VEH_NO,M_TR_WB_NO,Format(M_TR_DATE_TIME, 'dd-MM-yyyy HH:mm')TRTM
                            from vib_mill_pur left outer join vib_village on v_code = m_vill 
                            left outer  join vib_grower on g_code = m_grow and g_vill = m_vill
                            left outer join vib_Society on So_Code = m_soc 
                            left outer  join vib_modes on md_code = m_mode 
                            left outer  join vib_centre c1 ON c1.C_CODE= M_CENTRE 
                            left outer join vib_centre c2 on c2.c_code = m_ind_cn 
                            left outer join vib_centre_clerk on CL_Code= m_cntclrk  
                            LEFT OUTER join Vib_Variety on vr_code=m_var 
                            left outer join vibusers on user_Login=M_GROS_OPR  where 1=1" + Condition;
            return oracle.OracleDb.get_Dataset(query, Constr.constr);
        }

        public bool Update_MillPurchy(string Purchy, string IndNo, string Query)
        {
            bool s = false;
            string query = "Update vib_mill_pur set "+ Query + " where m_number='" + Purchy + "' and m_ind_no='" + IndNo + "'";
            int i = oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            if (i > 0)
            {
                s = true;
            }
            return s;
        }


        public DataSet Challan_Data(string Truck, string ChallanNo, string ChallanStatus, string Centre, string CenClerk, DateTime ChalanTime, string CATime, string CDTime, string Nil, string BQty, string TCode, string Lcode, DateTime ChDate, DateTime CAdt, DateTime CDdt)
        {
            string Condition = "";
            if (Truck.Trim().Length > 0)
            {
                Condition += " and cch_TRUCK_No='" + Truck.ToUpper() + "'";
            }
            if (ChallanNo.Trim().Length > 0)
            {
                Condition += " and CCH_CHALLAN_NO=" + ChallanNo;
            }
            if (ChallanStatus.Trim().Length > 0)
            {
                Condition += " and CCH_WEIGHT_FLAG=" + ChallanStatus;
            }
            if (Centre.Trim().Length > 0)
            {
                Condition += " and CCH_CENTRE=" + Centre;
            }
            if (CenClerk.Trim().Length > 0)
            {
                Condition += " and CCH_CLERK='" + CenClerk.ToUpper() + "'";
            }
            if (ChalanTime != new DateTime())
            {
                Condition += " and Format(CCH_SYS_DATE,'HH:mm') = '" + ChalanTime.ToString("HH:mm") + "'";
            }
            if (CATime.Length > 0)
            {
                Condition += " and CCH_CNT_ARR_TM=" + CATime;
            }
            if (CDTime.Length > 0)
            {
                Condition += " and CCH_CNT_DEP_TM=" + CDTime;
            }
            if (Nil.Length > 0)
            {
                Condition += " and CCH_NILL_TRIP=" + Nil;
            }
            if (BQty.Length > 0 && BQty != "0.000")
            {
                Condition += " and CCH_BALANCE_QTY='" + BQty + "'";
            }
            if (TCode.Length > 0)
            {
                Condition += " and CCH_TRANSPORTER_CODE='" + TCode + "'";
            }
            if (Lcode.Length > 0)
            {
                Condition += " and CCH_LOADER_CODE='" + Lcode + "'";
            }
            if (ChDate != new DateTime())
            {
                Condition += " and CAST(CCH_DATE AS DATE)='" + ChDate.ToString("dd-MMM-yyyy") + "'";
            }
            if (CAdt != new DateTime())
            {
                Condition += " and CAST(CCH_CNT_ARR_DT AS DATE)='" + CAdt.ToString("dd-MMM-yyyy") + "'";
            }
            if (CDdt != new DateTime())
            {
                Condition += " and CAST(CCH_CNT_DEP_DT AS DATE)='" + CDdt.ToString("dd-MMM-yyyy") + "'";
            }
            string data = @"select cch_TRUCK_No,CCH_CHALLAN_NO,CCH_WEIGHT_FLAG,CCH_CENTRE,C_NAME,CCH_CLERK,cl_name,
                            Format(CCH_DATE,'dd-MM-yyyy')CCH_DATE,Format(CCH_CNT_ARR_DT,'dd-MM-yyyy')CCH_CNT_ARR_DT,CCH_CNT_ARR_TM,
                            Format(CCH_CNT_DEP_DT,'dd-MM-yyyy')CCH_CNT_DEP_DT,CCH_CNT_DEP_TM,CCH_NILL_TRIP,Format(CCH_SYS_DATE,'HHmm')CCH_SYS_DATE,
                            CCH_BALANCE_QTY,CCH_TRANSPORTER_CODE,TP_NAME,CCH_LOADER_CODE,LD_NAME FROM VIB_CNT_CHALLAN_HHT 
                            LEFT OUTER JOIN VIB_TRANS ON TP_CODE = CCH_TRANSPORTER_CODE LEFT OUTER JOIN VIB_LOADER ON LD_CODE=CCH_LOADER_CODE left outer join vib_centre_clerk on CL_Code=CCH_CLERK LEFT OUTER JOIN VIB_CENTRE ON C_CODE=CCH_CENTRE where 1 = 1 " + Condition;
            return oracle.OracleDb.get_Dataset(data, Constr.constr);
        }
        public bool Update_PurchaseToken(string TokenNo, string IndNo, string UpdateQuery)
        {//
            bool s = false;
            string query = "Update vib_token set "+UpdateQuery+ " where tk_no = '" + TokenNo + "' and Tk_INDNO='" + IndNo + "'";
            int i = oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            if (i > 0)
            {
                s = true;
            }
            return s;
        }
        public bool Update_CentreToken(string TokenNo, string Query)
        {
            bool s = false;
            string query = "Update vib_t_token set "+ Query + " where tt_no = '" + TokenNo + "'";
            int i = oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            if (i > 0)
            {
                s = true;
            }
            return s;
        }
        public string TransName(string code)
        {
            string query = @"select TP_NAME from vib_Trans where Tp_Code = '" + code + "'";
            return oracle.OracleDb.get_String(query, Constr.constr);
        }
        public string TrCode(string code)
        {
            string q = @"select tr_tp_cd from vib_trucks where tr_no = '" + code + "'";
            return oracle.OracleDb.get_String(q, Constr.constr);
        }

        public string Loader(string code)
        {
            string q = @"select ld_name from VIB_LOADER where ld_code = '" + code + "'";
            return oracle.OracleDb.get_String(q, Constr.constr);
        }
        public bool Update_Challan( string Challan, string Query)
        {
            bool s = false;
            string query = "Update VIB_CNT_CHALLAN_HHT set "+ Query + " where CCH_CHALLAN_NO='" + Challan + "'";
            int i = oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            if (i > 0)
            {
                s = true;
            }
            return s;
        }
        public DataSet OverWT(string OverWtSLip, string VillCode, string Grower, string Indcentre, string IndNo, string SMode, string Shift, string OverWtOp, string TokenNo, string Variety, string OverWT, string Card, string Mobile, DateTime OverWtDate, DateTime IndDate, string Time, string OverWtCounter)
        {
            string Condition = "";
            if (OverWtSLip.Length > 0)
            {
                Condition += " and Ov_OverWt_No=" + OverWtSLip;
            }
            if (Time.Length > 0)
            {
                Condition += " and Tk_Time=" + Time;
            }
            if (VillCode.Length > 0)
            {
                Condition += " and Tk_vill=" + VillCode;
            }
            if (Grower.Length > 0)
            {
                Condition += " and Tk_grower=" + Grower;
            }

            if (Indcentre.Length > 0)
            {
                Condition += " and Tk_indcn=" + Indcentre;
            }
            if (IndNo.Length > 0)
            {
                Condition += " and Tk_indno=" + IndNo;
            }
            if (SMode.Length > 0)
            {
                Condition += " and Tk_mode=" + SMode;
            }
            if (TokenNo.Length > 0)
            {
                Condition += " and Tk_No=" + TokenNo;
            }
            if (Variety.Length > 0)
            {
                Condition += " and Tk_var=" + Variety;
            }
            if (Card.Length > 0)
            {
                Condition += " and Tk_card_no=" + Card;
            }
            if (Mobile.Length > 0)
            {
                Condition += " and g_phonNO='" + Mobile + "'";
            }
            if (Shift.Trim().Length > 0)
            {
                Condition += " and Tk_shift='" + Shift.ToUpper() + "'";
            }
            if (OverWtOp.Trim().Length > 0)
            {
                Condition += " and TK_opr='" + OverWtOp.ToUpper() + "'";
            }
            if (OverWtDate != new DateTime())
            {
                Condition += " and CAST(Tk_Date AS DATE)='" + OverWtDate.ToString("dd-MMM-yyyy") + "'";
            }
            if (IndDate != new DateTime())
            {
                Condition += " and CAST(Tk_inddt AS DATE)='" + IndDate.ToString("dd-MMM-yyyy") + "'";
            }
            if (OverWT.Length > 0 && OverWT != "0.000")
            {
                Condition += " and Tk_ov_wt='" + OverWT + "'";
            }
            if (OverWtCounter.Length > 0)
            {
                Condition += " and Tk_wb_no='" + OverWtCounter + "'";
            }
            string query = @"select Ov_OverWt_No,Format(Tk_Date,'dd-MM-yyyy')Tk_Date, Tk_Time,Tk_vill,v_name,Tk_grower,g_name,g_father,g_phonNO,Tk_indno,Format(Tk_inddt,'dd-MM-yyyy')Tk_inddt,Tk_wb_no,
                            Tk_indcn,Tk_var,vr_name,Tk_shift,Tk_card_no,Tk_CATEG,TK_No,Tk_mode,md_name,TK_opr,Tk_ov_wt,Tk_FACT_VEH_NO from vib_overweight join vib_village on v_code = tk_vill join vib_grower on g_code = tk_grower
                            and g_vill = Tk_vill LEFT OUTER join vib_modes on md_code = Tk_mode LEFT OUTER join Vib_Variety on vr_code=Tk_var where 1 = 1" + Condition;
            return oracle.OracleDb.get_Dataset(query, Constr.constr);
        }
        public bool Update_Overweight(string Slip, string TokenNo, string IndNo, string _Query)
        {
            bool s = false;
            string query = "Update vib_overweight set " + _Query + " where Ov_OverWt_No = '" + Slip + "' and tk_indno='" + IndNo + "' and Tk_no='" + TokenNo + "'";
            int i = oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            if (i > 0)
            {
                s = true;
            }
            return s;
        }
        public string getOverSubModeCode(string OverWtNo)
        {
            string query = "select TK_SUBMODE from Vib_overweight where Ov_OverWt_No='" + OverWtNo + "'";
            return oracle.OracleDb.get_String(query, Constr.constr);
        }
        public string GetStatus(string code)
        {
            string query = "Select IS_status from ISSUED where is_no='" + code + "'";
            return oracle.OracleDb.get_String(query, Constr.constr);
        }
        public string GetVillageName(string code)
        {
            string query = "select V_Name from Village where V_COde='" + code + "'";
            return oracle.OracleDb.get_String(query, Constr.constr);
        }
        public DataTable GetGrowerName(string Vcode, string GCode)
        {
            string query = "Select G_Name,G_Father,G_Phone from Grower Where G_Vill='" + Vcode + "' and G_code='" + GCode + "'";
            return oracle.OracleDb.get_Table(query, Constr.constr);
        }
        public bool UpdateIssued(string Vill,string Grow, string PurchyNo,string Dispatchdate,string Mode)
        {
            bool flag = false;
            string query = "Update Vib_Issued Set IS_Vill='" + Vill + "',Is_Grow='"+Grow+"',Is_Mode='"+Mode+"',Is_Ds_Dt='"+Dispatchdate+"' Where IS_NO='" + PurchyNo + "'";
            int count = Convert.ToInt32(oracle.OracleDb.ExecuteNonQuery(query, Constr.constr));
            if (count > 0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }
        public bool InsertVibLog(string L_CODE1, string L_CODE2, string L_TABLE, string L_Column, string L_OLD_VALUE, string L_NEW_VALUE, string AppBy = "0", string Remark = " ")
        {
            bool flag = false;
            string query = "insert into VIB_LOG(L_CODE1,  L_CODE2,  L_TABLE,L_Column  ,L_OLD_VALUE,  L_NEW_VALUE,  L_MAC_ADD,  L_L_IP,  L_I_IP,  L_COM_NAME,  L_CPU_NO,  L_HD_NO,  L_UP_DATE,  L_UP_BY,  L_APP_BY,  L_REMARK) values('" + L_CODE1 + "','" + L_CODE2 + "','" + L_TABLE + "','" + L_Column + "','" + L_OLD_VALUE + "','" + L_NEW_VALUE + "','" + GWControl.MACAddress + "','" + GWControl.LocalIPAddress + "','" + GWControl.InternetIP + "','" + GWControl.HostName + "','" + GWControl.CPUID + "','" + GWControl.HDID + "',getdate(),'" + Constr.currentuser + "','" + AppBy + "','" + Remark + "')";
            int count = Convert.ToInt32(oracle.OracleDb.ExecuteNonQuery(query, Constr.constr));
            if (count > 0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }
    }
}
