using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using sql_san;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes.Weighment
{
    public class PurTokenCaneWt : Comman
    {
        public PurTokenCaneWt()
        {
            TableName = "Token";
        }
        public DataRow selectPurTokenById(string IndentNo)
        {
            string sql = "select  e.T_CentreCode,c.c_name,e.T_Shift,e.T_TokenNo,e.T_Date1,e.T_IndentNo,e.T_VillCode,v.v_name,e.T_GrowerCode,g.g_name from Token e join Centre c on c.c_code=e.T_CentreCode join Village v on v.v_code=e.T_VillCode join Grower g on g.g_code=e.T_GrowerCode join Variety va on va.vr_code=e.T_Variety join Mode M on M.md_code=e.T_ModSupp where e.T_IndentNo='" + IndentNo + "'";

            return get_data_row(sql);
        }
        //public DataSet selectLoanAll(string VillCode,string GrowerCode)
        //{
        //    string query = "SELECT Lo_ID,Lo_VillCode,v_name,Lo_GrowerCode,g_name,g_father,LT_LoanTName,Lo_Type,Lo_Amount,Lo_Document,Lo_Appby,u_name,Lo_LoanDate,Lo_GurVill,Lo_GurGrower from View_Loan where Lo_VillCode = @Lo_VillCode and Lo_GrowerCode = @Lo_GrowerCode";
        //    return get_data_set(query, Parameter("@Lo_VillCode",   VillCode), Parameter("@Lo_GrowerCode",  GrowerCode));
        //}
        public bool CheckModeforCounter(int CounterNo, string Mode, string Village)
        {
            #region Old
            //string WbGroup = oracle.OracleDb.get_String("select ISNULL(md_wbgroup,'0')md_wbgroup from vib_modes where md_code='"+ Mode+ "'", Constr.constr);
            //string fCount = oracle.OracleDb.get_String("select count(*)  from kanta  where k_id='"+CounterNo+ "' and  (K_MDWBGRP1='" + WbGroup + "' or K_MDWBGRP2='" + WbGroup + "'or K_MDWBGRP3='" + WbGroup + "')", Constr.constr);
            //int _fCount;
            //int.TryParse(fCount, out _fCount);
            //if (_fCount == 0)
            //{
            //    return false;
            //}
            //else
            //{
            //    return true;
            //}
            #endregion
            if (Village.Trim().Length > 0 && Village != "0")
            {
                int SpecialVill = Convert.ToInt32(new Village().get_SPECIAL_Flag(Village));
                if (SpecialVill == 1 && GWControl.KANTA_SPECIAL_VILL_ALLOW == 1)
                {
                    return true;
                }
            }
            string fCount = oracle.OracleDb.get_String("select count(*)  from VALIDATE_MODE_WB  where VMW_WB_NO='" + CounterNo + "' and  VMW_MODE='" + Mode + "'", Constr.constr);
            int _fCount;
            int.TryParse(fCount, out _fCount);
            if (_fCount == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public void Start(string IndentNo)
        {
            data.Clear();
            data.Add("T_IndentNo", IndentNo, true);
        }
        public void Start(string IndentNo, string CentreCode, string Shift, string CounterNo, DateTime Date, DateTime Dated, string VillCode, string GrowerCode, string ModSupp, string CaneCategory, string CaneQuality, string Variety, string BillNo, string Hologram, string Token, string TrollyNo, string CardNo, string ImageName, string altcen, string InKatta, string CaneType, string BDCD)
        {
            data.Clear();
            data.Add("T_IndentNo", IndentNo, true);
            string Gate = get_text_data("Select S_SGT_Cd from Season");//Constr.GetGateCode()
            data.Add("T_CentreCode", Gate);
            data.Add("T_alt_Cen", altcen);
            data.Add("T_Shift", Shift);
            data.Add("T_CounterNo", CounterNo);
            data.Add("T_Date1", Date.ToString("MM/dd/yyyy HH:mm:ss"));
            data.Add("T_Dated", Dated.ToString("MM/dd/yyyy"));
            data.Add("T_VillCode", VillCode);
            data.Add("T_GrowerCode", GrowerCode);
            data.Add("T_ModSupp", ModSupp);
            string CanCat = get_text_data("Select Code from Cane_type where Name='" + CaneCategory + "'");
            data.Add("T_CaneCategory", CanCat);
            string CanQul = get_text_data("Select cc_Code from Crop_Condition where cc_Name='" + CaneQuality + "'");
            data.Add("T_CaneQuality", CanQul);
            data.Add("T_Cane_TYPE", CaneType);
            data.Add("T_Variety", Variety);
            data.Add("T_BillaNo", BillNo);
            data.Add("T_HologramNo", Hologram);
            data.Add("T_TokenNo", Token);
            data.Add("T_TrollyNo", TrollyNo);
            data.Add("T_CardNo", CardNo);
            data.Add("T_ImageName", ImageName);
            data.Add("T_KattaNo", InKatta);
            if (BDCD == null)
            {
                BDCD = "0";
            }
            data.Add("T_BD_CD", BDCD);
            data.Add("T_Cr_by", Constr.currentuser);
            data.Add("T_Cr_Date", true);
        }
        public string InsertToken(string IndentNO, string CenterCode, string CounterNo, string Shift, string VillCode, string GrowerCode,
                                    string CaneCategory, string CaneQuality, string VarietyCode, string TrollyNo, string CardNo, string Fimg,
                                    string Bimg, string Cane_TYPE, string BdCd, DateTime Date, string User, string mode, string modegrp,
                                    string DRIVER, string TOKEN_JOONA, string MAKE, string VAR_C_CODE, string KACHA_NO, string FACT_VEH_NO, string TKTIME, string GNAME, int KACHA_NO_UPDATE, string SubMode)
        {
            try
            {
                //string CanCat =oracle.OracleDb.get_String("Select Code from VarGroup where Name='" + CaneCategory + "'",Constr.constr);                
                string CanQul = oracle.OracleDb.get_String("Select Code from CropCondition where Name='" + CaneQuality + "'", Constr.constr);
                using (SqlConnection con = new SqlConnection(Constr.constr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "GW_PTOKEN";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.Parameters.Add(new SqlParameter("IndentNO", IndentNO));
                    cmd.Parameters.Add(new SqlParameter("CenterCode", CenterCode));
                    cmd.Parameters.Add(new SqlParameter("CounterNo", CounterNo));
                    cmd.Parameters.Add(new SqlParameter("Shift", Shift));
                    cmd.Parameters.Add(new SqlParameter("VillCode", VillCode));
                    cmd.Parameters.Add(new SqlParameter("GrowerCode", GrowerCode));
                    cmd.Parameters.Add(new SqlParameter("CaneCategory", CaneCategory));
                    cmd.Parameters.Add(new SqlParameter("CaneQuality", CanQul));
                    cmd.Parameters.Add(new SqlParameter("VarietyCode", VarietyCode));
                    cmd.Parameters.Add(new SqlParameter("TrollyNo", TrollyNo));
                    cmd.Parameters.Add(new SqlParameter("CardNo", CardNo));
                    cmd.Parameters.Add(new SqlParameter("Fimg", Fimg));
                    cmd.Parameters.Add(new SqlParameter("Bimg", Bimg));
                    cmd.Parameters.Add(new SqlParameter("Cane_TYPE", Cane_TYPE));
                    cmd.Parameters.Add(new SqlParameter("BdCd", BdCd));
                    SqlParameter spDate = new SqlParameter("TDate", Date);
                    spDate.DbType = DbType.DateTime;
                    cmd.Parameters.Add(spDate);
                    cmd.Parameters.Add(new SqlParameter("tUser", User));
                    cmd.Parameters.Add(new SqlParameter("tmode", mode));
                    cmd.Parameters.Add(new SqlParameter("modegrp", modegrp));
                    cmd.Parameters.Add(new SqlParameter("DRIVER", DRIVER));
                    cmd.Parameters.Add(new SqlParameter("TOKEN_JOONA", TOKEN_JOONA));
                    cmd.Parameters.Add(new SqlParameter("MAKE", MAKE));
                    cmd.Parameters.Add(new SqlParameter("VAR_C_CODE", VAR_C_CODE));
                    cmd.Parameters.Add(new SqlParameter("KACHA_NO", KACHA_NO));
                    cmd.Parameters.Add(new SqlParameter("FACT_VEH_NO", FACT_VEH_NO));
                    cmd.Parameters.Add(new SqlParameter("TKTIME", TKTIME));
                    cmd.Parameters.Add(new SqlParameter("GNAME", GNAME));
                    cmd.Parameters.Add(new SqlParameter("KACHA_NO_UPDATE", KACHA_NO_UPDATE));
                    cmd.Parameters.Add(new SqlParameter("SUBMODE", SubMode));
                    SqlParameter spResult = new SqlParameter("res", SqlDbType.VarChar, 100);
                    spResult.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(spResult);

                    #region PROC_LOG
                    if (GWControl.DBQUERY_LOG == 1)
                    {
                        StringBuilder sb = new StringBuilder();
                        sb.Append("declare  @res varchar(100);");
                        sb.Append(Environment.NewLine);
                        sb.Append("exec "+ cmd.CommandText);
                        sb.Append(Environment.NewLine);
                        foreach (SqlParameter oralp in cmd.Parameters)
                        {
                            if (oralp.Direction == ParameterDirection.Input)
                            {
                                string pvalue = "";
                                if (oralp.DbType == DbType.DateTime)
                                {
                                    DateTime dttemp = Convert.ToDateTime(oralp.Value.ToString());
                                    pvalue ="'"+dttemp.ToString("yyyy-MM-dd HH:mm:ss")+"'";
                                }
                                else
                                {
                                    pvalue = "'" + oralp.Value.ToString() + "'";
                                }
                                sb.Append("@"+oralp.ParameterName + "=" + pvalue + ",");
                                sb.Append(Environment.NewLine);
                            }
                            else
                            {
                                sb.Append("@"+oralp.ParameterName + "=@" + oralp.ParameterName+ " OUTPUT");
                                sb.Append(Environment.NewLine);
                            }
                        }                        
                        sb.Append("print @res");
                        sb.Append(Environment.NewLine);
                        oracle.OracleDb.LogQuery("InsertToken", "PurTokenCaneWt", sb.ToString());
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
        public bool CheckIndentISValid(string IndentNo)
        {
            bool InNo = true;
            string Ind = get_text_data("Select IS_NO from ISSUED where IS_NO='" + IndentNo + "'");
            if (Ind.Length > 0)
            {
                InNo = false;
            }
            return InNo;
        }

        public void deleteby(string IndentNo)
        {
            data.Clear();
            data.Add("T_IndentNo", IndentNo, true);
        }

        public bool deleteTok(string TokenNo, SqlTransaction transaction = null)
        {
            //data.Clear();
            //data.Add("T_TokenNo", TokenNo, true);
            //if (transaction == null)
            //    return Delete();
            //else
            //    return Delete(transaction);
            return false;

        }
        public string getUserName(string Code)
        {
            return get_text_data("Select U_name from Users where u_code=@code", Parameter("@code", Code));
        }

        public string getTareInfo(string Code)
        {
            return get_text_data("Select 1 from MILL_PUR where M_IND_NO=@code", Parameter("@code", Code));
        }

        public string getGross(string Code)
        {
            return get_text_data("Select 1 from Gross where G_IndentNo=@code", Parameter("@code", Code));
        }

        public string getToken(string Code)
        {
            return get_text_data("Select 1 from Token where T_IndentNo=@code", Parameter("@code", Code));
        }
        public System.Data.DataRow getDataRow(string p)
        {
            return get_data_row("Select t.T_TokenNo,t.T_Date1, t.T_VillCode,v.v_name,t.T_GrowerCode,g.g_name,g.g_father,t.T_ModSupp,m.md_name,t.T_CaneCategory,ct.Name,T.T_Variety,vr.vr_name from Token t join Grower g on t.T_VillCode=g.g_vill and t.T_GrowerCode=g.g_code join Village v on t.T_VillCode=v.v_code join Mode m on t.T_ModSupp=m.md_code join Variety vr on t.T_Variety=vr.vr_code join Cane_type ct on t.T_CaneCategory=ct.Code where t.T_IndentNo=@Indent", Parameter("@Indent", p));
        }
        public System.Data.DataRow getCardDeatils(string Cardno)
        {
            return get_data_row("Select T_IndentNo,sc_number from Token t join cardnumber c on T_CardNo=sc_cardnumber where T_CardNo=@card", Parameter("@card", Cardno));
        }

        public int Tokenlog(string Comment, string User, string IndentNo)
        {
            string QInsetLog = "insert into TokenLog(T_CentreCode,T_Shift,T_CounterNo,T_Date1,T_IndentNo,T_Dated,T_VillCode,T_GrowerCode,T_ModSupp,T_CaneCategory,T_CaneQuality,T_Variety,T_BillaNo,T_HologramNo,T_TokenNo,T_TrollyNo,T_Cr_by,T_up_by,T_Cr_Date,T_UP_Date,T_Date,T_Status,T_Unit,T_CardNo,T_CardSt,T_ImageName,ID,logby,logdate,orderby,Comment) Select T_CentreCode,T_Shift,T_CounterNo,T_Date1,T_IndentNo,T_Dated,T_VillCode,T_GrowerCode,T_ModSupp,T_CaneCategory,T_CaneQuality,T_Variety,T_BillaNo,T_HologramNo,T_TokenNo,T_TrollyNo,T_Cr_by,T_up_by,T_Cr_Date,T_UP_Date,T_Date,T_Status,T_Unit,T_CardNo,T_CardSt,T_ImageName,ID,'" + Constr.currentuser + "',GETDATE(),@orderby,@comment from Token where T_IndentNo=@indent";
            if (execute_non_query(QInsetLog, Parameter("@indent", IndentNo), Parameter("@orderby", User), Parameter("@Comment", Comment)))
            {
                return 1;
            }
            else
            {
                return 0;
            }

        }

        public DateTime getFreeDate(string Centre)
        {
            DateTime DT = new DateTime(1900, 1, 1);
            // string dt = oracle.OracleDb.get_String("Select C_FREE_DT from VIB_CENTRE where C_CODE =" + GWControl.MILL_GATE_CODE + "", Constr.constr);
            string dt = oracle.OracleDb.get_String("Select C_FREE_DT from VIB_CENTRE where C_CODE =" + Centre + "", Constr.constr);
            if (dt.Length > 0)
            {
                DT = Convert.ToDateTime(dt);
            }
            return DT;
        }


        public bool CheckExistIndent(string indent, int TGT)
        {
            bool flag = true;
            if (TGT == 1)//Token
            {
                if (oracle.OracleDb.get_String("Select count(M_IND_NO) from VIB_MILL_PUR where M_IND_NO=" + indent + "", Constr.constr) != "0")
                {
                    return false;
                }
                if (oracle.OracleDb.get_String("Select count(GR_INDNO) from VIB_GROSS where GR_INDNO =" + indent + "", Constr.constr) != "0")
                {
                    return false;
                }
                if (oracle.OracleDb.get_String("Select count(tk_indno) from VIB_TOKEN where tk_indno=" + indent + "", Constr.constr) != "0")
                {
                    return false;
                }
            }
            else if (TGT == 2)//Gross
            {
                if (oracle.OracleDb.get_String("Select count(M_IND_NO) from VIB_MILL_PUR where M_IND_NO=" + indent + "", Constr.constr) != "0")
                {
                    return false;
                }
                if (oracle.OracleDb.get_String("Select count(GR_INDNO) from VIB_GROSS where GR_INDNO =" + indent + "", Constr.constr) != "0")
                {
                    return false;
                }
            }
            else if (TGT == 3)//Tare
            {
                if (oracle.OracleDb.get_String("Select count(M_IND_NO) from VIB_MILL_PUR where M_IND_NO=" + indent + "", Constr.constr) != "0")
                {
                    return false;
                }
            }
            return flag;
        }



        public bool CheckIndent(string indent)
        {
            bool flag = true;
            if (oracle.OracleDb.get_String("Select count(*) from VIB_Issued where IS_NO='" + indent + "' and IS_STATUS=0", Constr.constr) == "0")
            {
                return false;
            }
            return flag;
        }


        public DataRow GetIssuedDetails(string indent)
        {
            string query = @"select IS_VILL,IS_GROW,IS_CENTRE,IS_MODE,IS_CATEG,IS_DS_DT,IS_CENTRE is_alt_cn,IS_TYPE,
                            0 IS_HologramEna,getdate() as CruDate,ISNULL(md_group,0)md_group,ISNULL(V_TIME_FR,0)V_TIME_FR,ISNULL(V_TIME_TO,0)V_TIME_TO,ISNULL(MD_FREE_SHIFT,0)MD_FREE_SHIFT,ISNULL(G_FREE_SHIFT,0)G_FREE_SHIFT,ISNULL(C_WMNT_GATE,0)C_WMNT_GATE,ISNULL(IS_SHIFT_FREE,0)IS_SHIFT_FREE,ISNULL(G_STATE,0)G_STATE,ISNULL(G_UNIQUE_CODE,0)G_UNIQUE_CODE
                            from VIB_Issued
                            LEFT OUTER JOIN VIB_CENTRE ON IS_CENTRE=C_CODE
                            LEFT OUTER JOIN VIB_VILLAGE ON V_CODE=IS_VILL
                            left outer join VIB_MODES on md_code = is_mode 
                            left outer join VIB_grower on is_vill = g_vill and is_grow=g_code 
                            where IS_NO='" + indent + "' and IS_STATUS=0 ";
            return oracle.OracleDb.get_DataRow(query, Constr.constr);
        }
        public bool ShiftCheck(int ModeFree, int VStart, int VEnd, int GrowShiftFree, string PurchyNo, int IS_SHIFT_FREE, string Vill, string Grow, out string msg)
        {
            msg = "";
            if (ModeFree == 1) return true;
            if (VStart == 0 && VEnd == 0) return true;
            if (GrowShiftFree == 1) return true;
            if (IS_SHIFT_FREE == 1) return true;
            // GWControl.SetData(20);
            //if (PurchyNo == GWControl.ALLOW_INDENT_NUMBER_SHIFT_FREE.ToString()) return true;
            if (GWControl.getTRANS_BYPASS(1, PurchyNo)) return true;
            if (GrowShiftFree == 2)
            {
                DataRow dr = oracle.OracleDb.get_DataRow("SELECT G_SHIFT_TIME_FR,G_SHIFT_TIME_TO FROM VIB_GROWER WHERE G_VILL='" + Vill + "' AND G_CODE='" + Grow + "'", Constr.constr);
                if (dr != null)
                {
                    int.TryParse(dr["G_SHIFT_TIME_FR"].ToString(), out VStart);
                    int.TryParse(dr["G_SHIFT_TIME_TO"].ToString(), out VEnd);
                    if (VStart == 0 && VEnd == 0) return true;
                }
            }
            DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
            int System_Time = Convert.ToInt32(CDate.ToString("HHmm"));
            if (GWControl.SHIFT_FREE_TIME_FROM > 0 || GWControl.SHIFT_FREE_TIME_TILL > 0)
            {
                int _SHIFT_FREE_TIME_FROM = GWControl.SHIFT_FREE_TIME_FROM;
                int _SHIFT_FREE_TIME_TILL = GWControl.SHIFT_FREE_TIME_TILL;
                if (_SHIFT_FREE_TIME_TILL < _SHIFT_FREE_TIME_FROM)
                {
                    if (System_Time <= _SHIFT_FREE_TIME_TILL) System_Time = System_Time + 2400;
                    _SHIFT_FREE_TIME_TILL = _SHIFT_FREE_TIME_TILL + 2400;
                }
                if (System_Time >= _SHIFT_FREE_TIME_FROM && System_Time <= _SHIFT_FREE_TIME_TILL)
                {
                    return true;
                }
            }
            System_Time = Convert.ToInt32(CDate.ToString("HHmm"));
            int _VStart = VStart;
            int _VEnd = VEnd;
            if (_VEnd < _VStart)
            {
                if (System_Time <= _VEnd)
                {
                    System_Time = System_Time + 2400;
                }
                else if ((System_Time - _VEnd) <= 200)
                {
                    System_Time = System_Time + 2400;
                }
                _VEnd = _VEnd + 2400;
            }
            int _VARY_FROM = GWControl.SHIFT_TIMING_VARY_FROM;
            if (_VARY_FROM > 200) _VARY_FROM = 200;
            int _VARY_TO = GWControl.SHIFT_TIMING_VARY_TO;
            if (_VARY_TO > 200) _VARY_TO = 200;
            if (GWControl.FACTORY_CODE != 58)
            {
                _VARY_TO = _VARY_FROM;
            }
            if ((_VStart - _VARY_FROM) < 0 && System_Time >= 2200)
            {
                System_Time = System_Time - 2400;
            }
            if (System_Time < (_VStart - _VARY_FROM) || System_Time > (_VEnd + _VARY_TO))
            {
                msg = "NOT ALLOWED IN THIS SHIFT!YOUR SHIFTTIMMING : " + _VStart + " To " + _VEnd;
                return false;
            }
            else
            {
                return true;
            }
        }

        public int CheckCardStatus(string cardNo)
        {
            int _status;
            string Data = oracle.OracleDb.get_String("Select sc_crd_run_status from cardnumber where sc_cardnumber='" + cardNo + "'", Constr.constr);
            int.TryParse(Data, out _status);
            return _status;
        }

        public int CheckUHFStatus(string cardNo)
        {
            int _status;
            string Data = oracle.OracleDb.get_String("select OTH_NO from VIB_OTHER_CANE where OTH_CARD_NO='"+ cardNo + "' and (OTH_GROSS=0 or OTH_TARE=0) and OTH_CANCEL=0", Constr.constr);
            int.TryParse(Data, out _status);
            return _status;
        }

        public bool CheckBadCaneSupp(string Vcode, string GCode)
        {
            string GBadCaneSupp = oracle.OracleDb.get_String("Select ISNULL(g_bad,0) from vib_Grower where g_vill='" + Vcode.Trim() + "' and g_code='" + GCode.Trim() + "'", Constr.constr);
            if (GBadCaneSupp == "")
            {
                GBadCaneSupp = "0";
            }
            if (Convert.ToInt32(GBadCaneSupp) >= GWControl.BAD_CANE_MAXIMUM_LIMIT)
            {
                return false;
            }
            return true;
        }





        public bool getIndentStatus(string IndentNo)
        {
            bool flag = true;
            string IndNo = get_text_data("Select IS_NO from ISSUED Where IS_NO=" + IndentNo + " and is_Status=5");
            if (IndNo == null || IndNo == "")
            {
                flag = false;
            }
            return flag;
        }

        public DataTable GetPrintToken(string TokenNo)
        {
            return get_data_set("SELECT T_TokenNo,so_name,T_IndentNo,T_GrowerCode,g_name,g_father,T_VillCode,v_name,T_BillaNo,T_CaneCategory,vr_name,md_name,u_name,T_HologramNo,Name from TokenPrintView where  T_TokenNo=@TokenNo ", Parameter("TokenNo", TokenNo)).Tables[0];
        }

        public string getUnitName()
        {
            return get_text_data("Select UnitName from unit");
        }

        public string getIsType(string IsType)
        {
            return get_text_data("Select IS_TName from ISSUEDTYPE where IS_TCode=@istype", Parameter("istype", IsType));
        }

        public string getMode(string villCode, string GroweCode)
        {
            return get_text_data("select m.md_name from Grower e join Mode m on m.md_code=e.g_mode where e.g_vill=@Vill and e.g_code=@Grow ", Parameter("Vill", villCode), Parameter("Grow", GroweCode));
        }

        public string checkDubHologramNo(string HologramNo)
        {
            return get_text_data("Select T_HologramNo from Token where T_HologramNo=@HologgramNo ", Parameter("HologgramNo", HologramNo));
        }

        public string checkTokenvalid(string CardNo)
        {
            return oracle.OracleDb.get_String("Select TK_NO from vib_Token where TK_CARD_NO=" + CardNo, Constr.constr);
        }

        public DataTable GetTokenDetail1(string TokenNo)
        {
            string Query = @"SELECT 
            TK_NO, 
            TK_VILL,
            V_NAME,
            TK_GROWER,
            G_NAME,
            G_FATHER,
            TK_INDNO,     
            TK_CATEG,
            VARGROUP.NAME AS CATEGNAME,
            TK_VAR,
            VR_NAME,
            TK_MODE,
            MD_NAME,
            MD_GROUP,
            TK_DATE,
            TK_TIME,
            TK_SHIFT,
            TK_OPR, 
            TK_BRIDG,            
            TK_QUALITY,
            CropCondition.NAME AS CONDITIONNAME,
            TK_DRIVER, 
            TK_TROLLEY,         
            TK_CARD_NO,
            TK_RP,
            Cane_type.CANE_TYPE_NAME AS RPNAME,
            T_TOKEN_JOONA,
            TK_WB_NO,
            TK_TR_NO,   
            TK_TR_MAKE,
            TK_VAR_C_CODE,
            CL_NAME,
            TK_KACHA_NO,
            TK_FACT_VEH_NO,
            TK_FIMG,
            TK_BIMG,
            TK_DATE_TIME
            ,MD_MAX_GROSS AS md_maxqty
            ,MD_MIN_GR AS md_min_Gr ,MD_SEQ_FREE,G_UNIQUE_CODE
            FROM   VIB_TOKEN
            LEFT OUTER JOIN VIB_VILLAGE ON V_CODE=TK_VILL
            LEFT OUTER JOIN VIB_GROWER ON G_VILL=TK_VILL AND G_CODE= VIB_TOKEN.TK_GROWER
            LEFT OUTER JOIN VIB_MODES ON VIB_MODES.MD_CODE=VIB_TOKEN.TK_MODE
            LEFT OUTER JOIN VARGROUP ON VARGROUP.CODE=TK_CATEG
            LEFT OUTER JOIN VIB_VARIETY ON VIB_VARIETY.VR_CODE=TK_VAR
            LEFT OUTER JOIN CropCondition ON CropCondition.CODE=TK_QUALITY
            LEFT OUTER JOIN VIB_CLERK ON VIB_CLERK.CL_CODE=TK_VAR_C_CODE
            LEFT OUTER JOIN Cane_type ON Cane_type.CANE_TYPE_CD=VIB_TOKEN.TK_RP
            WHERE VIB_TOKEN.TK_NO =" + TokenNo;
            return oracle.OracleDb.get_Table(Query, Constr.constr);
            //return oracle.OracleDb.get_Table("select T_IndentNo,T_VillCode,T_GrowerCode,T_ModSupp,T_CaneCategory,T_CaneQuality,T_Cane_TYPE,T_Variety,T_BillaNo,T_HologramNo,T_TokenNo,T_TrollyNo,T_ImageName,T_KattaNo,T_IsFree,T_Cr_Date,T_Cr_by,T_Shift,T_CentreCode,T_alt_Cen,T_BD_CD,T_CounterNo,T_Dated,M.md_maxqty,M.md_min_Gr from Token T join Mode M on M.md_code=T.T_ModSupp  where T_TokenNo=" + TokenNo, Constr.constr);
             }
             public DataTable GetTokenDetail1_OverWeight(string TokenNo)
              {
              string Query = @"SELECT 
            TK_NO, 
            TK_VILL,
            V_NAME,
            TK_GROWER,
            G_NAME,
            G_FATHER,
            TK_INDNO,     
            TK_CATEG,
            VARGROUP.NAME AS CATEGNAME,
            TK_VAR,
            VR_NAME,
            TK_MODE,
            MD_NAME,
            MD_GROUP,
            TK_DATE,
            TK_TIME,
            TK_SHIFT,
            TK_OPR, 
            TK_BRIDG,            
            TK_QUALITY,
            CropCondition.NAME AS CONDITIONNAME,
            TK_DRIVER, 
            TK_TROLLEY,         
            TK_CARD_NO,
            TK_RP,
            Cane_type.CANE_TYPE_NAME AS RPNAME,
            T_TOKEN_JOONA,
            TK_WB_NO,
            TK_TR_NO,   
            TK_TR_MAKE,
            TK_VAR_C_CODE,
            CL_NAME,
            TK_KACHA_NO,
            TK_FACT_VEH_NO,
            TK_FIMG,
            TK_BIMG,
            TK_DATE_TIME
            ,MD_MAX_GROSS AS md_maxqty
            ,MD_MIN_GR AS md_min_Gr ,MD_SEQ_FREE,G_UNIQUE_CODE
            FROM   vib_overweight
            LEFT OUTER JOIN VIB_VILLAGE ON V_CODE=TK_VILL
            LEFT OUTER JOIN VIB_GROWER ON G_VILL=TK_VILL AND G_CODE= vib_overweight.TK_GROWER
            LEFT OUTER JOIN VIB_MODES ON VIB_MODES.MD_CODE=vib_overweight.TK_MODE
            LEFT OUTER JOIN VARGROUP ON VARGROUP.CODE=TK_CATEG
            LEFT OUTER JOIN VIB_VARIETY ON VIB_VARIETY.VR_CODE=TK_VAR
            LEFT OUTER JOIN CropCondition ON CropCondition.CODE=TK_QUALITY
            LEFT OUTER JOIN VIB_CLERK ON VIB_CLERK.CL_CODE=TK_VAR_C_CODE
            LEFT OUTER JOIN Cane_type ON Cane_type.CANE_TYPE_CD=vib_overweight.TK_RP
            WHERE vib_overweight.TK_NO =" + TokenNo;
            return oracle.OracleDb.get_Table(Query, Constr.constr);
            //return oracle.OracleDb.get_Table("select T_IndentNo,T_VillCode,T_GrowerCode,T_ModSupp,T_CaneCategory,T_CaneQuality,T_Cane_TYPE,T_Variety,T_BillaNo,T_HologramNo,T_TokenNo,T_TrollyNo,T_ImageName,T_KattaNo,T_IsFree,T_Cr_Date,T_Cr_by,T_Shift,T_CentreCode,T_alt_Cen,T_BD_CD,T_CounterNo,T_Dated,M.md_maxqty,M.md_min_Gr from Token T join Mode M on M.md_code=T.T_ModSupp  where T_TokenNo=" + TokenNo, Constr.constr);
        }



        public DataTable GetTokenInfo(string IndentNo)
        {
            return get_data_set("select T_IndentNo,T_VillCode,T_GrowerCode,T_ModSupp,T_CaneCategory,T_CaneQuality,T_Cane_TYPE,T_Variety,T_BillaNo,T_HologramNo,T_TokenNo,T_TrollyNo,T_ImageName,T_KattaNo,T_IsFree,T_Cr_Date,T_Cr_by,T_Shift,T_CentreCode,T_alt_Cen,T_BD_CD,T_CounterNo,T_Dated,M.md_maxqty,M.md_min_Gr from Token T join Mode M on M.md_code=T.T_ModSupp  where T_IndentNo=@IndentNo", Parameter("IndentNo", IndentNo)).Tables[0];
        }

        public bool CheckCardNumberOfCard(string cardnumber, string number)
        {
            try
            {
                string query = "select sc_id from cardnumber where sc_number=@number  and sc_cardnumber=@cardnumber";
                string qresult = get_text_data(query, Parameter("number", number), Parameter("cardnumber", cardnumber));
                if (qresult == null || qresult == "")
                {
                    return false;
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

        public bool CheckManualTokenNo(string MToken, string Mode, string Categ, int ModeGroup)
        {
            string Query = "";
            if (GWControl.KACHA_TOKEN_IMPLEMENT == 1)//Pratap Pur
            {
                Query = "SELECT  1 FROM ST_KACHA_TOKEN WHERE KT_MODE=" + Mode + " and " + MToken + " between KT_FROM AND KT_TILL";
            }
            else if (GWControl.KACHA_TOKEN_IMPLEMENT == 2)//Kundarki,Rudauli,Utraila
            {
                Query = "SELECT 1 FROM ST_AT_CO WHERE ST_FLAG=0 AND ST_NO=" + MToken + " AND ST_CATEG=" + Categ + "";
            }
            else if (GWControl.KACHA_TOKEN_IMPLEMENT == 3)//maqsudata
            {
                Query = "SELECT  1 FROM ST_KACHA_TOKEN WHERE KT_MODE=" + Mode + " and " + MToken + " between KT_FROM AND KT_TILL AND KT_CATEG=" + Categ + "";
            }
            else if (GWControl.KACHA_TOKEN_IMPLEMENT == 4)//Budhana
            {
                Query = "SELECT 1 FROM ST_AT_CO WHERE ST_FLAG=0 AND ST_CANCEL=0 AND ST_NO=" + MToken + " AND ST_MODE_CD=" + ModeGroup + "";
            }
            else if (GWControl.KACHA_TOKEN_IMPLEMENT == 5)//GOLA
            {
                Query = "SELECT 1 FROM VARITY_SLIP_CONTROL WHERE VRTY_NO=" + MToken + " AND VRTY_WB=" + GWControl.KANTA_COUNTERNO + " AND STATUS='N'";
            }
            else
            {
                return false;
            }
            string GBadCaneSupp = oracle.OracleDb.get_String(Query, Constr.constr);
            if (GBadCaneSupp == "1")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public int CheckManualTokenNoInTGT(string MToken)
        {
            string Query = "SELECT  1 FROM VIB_TOKEN WHERE TK_KACHA_NO = " + MToken;
            string val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return 1;
            }
            Query = "SELECT  1 FROM VIB_GROSS WHERE GR_KACHA_NO = " + MToken;
            val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return 2;
            }
            Query = "SELECT  1 FROM VIB_MILL_PUR WHERE M_KACHA_NO = " + MToken;
            val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return 3;
            }
            return 0;
        }

        public int CheckManualTokenNoInTGT_Gola(string MToken,string TokenNo)
        {
            string Query = "SELECT  1 FROM VIB_TOKEN WHERE TK_KACHA_NO = " + MToken;
            string val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return 1;
            }
            Query = "SELECT  1 FROM VIB_GROSS WHERE GR_KACHA_NO = " + MToken;
            val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return 2;
            }
            Query = "SELECT  1 FROM VIB_MILL_PUR WHERE M_KACHA_NO = " + MToken;
            val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return 3;
            }
            Query = "select 1 from vib_overweight where tk_no<>"+TokenNo + " and tk_kacha_no=" + MToken;
            val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return 4;
            }
            return 0;
        }


        public int CheckFACTORYVEHCLENOInTG(string VehcleNo)
        {
            string Query = "SELECT  1 FROM TOKEN WHERE TK_FACT_VEH_NO = " + VehcleNo;
            string val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return 1;
            }
            Query = "SELECT  1 FROM GROSS WHERE GR_FACT_VEH_NO = " + VehcleNo;
            val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return 2;
            }

            return 0;
        }
        public int CheckFACTORYVEHCLENOInGoss(string VehcleNo)
        {
            string Query = "SELECT  1 FROM VIB_GROSS WHERE GR_FACT_VEH_NO = " + VehcleNo;
            string val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return 2;
            }
            return 0;
        }
        public int CheckFACTORYVEHCLENOInOverWeight(string VehcleNo,string TokenNo)
        {
            string Query = "SELECT  1 from vib_overweight where tk_no<>" + TokenNo + " and TK_FACT_VEH_NO=" + VehcleNo ;
            string val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return 2;
            }
            return 0;
        }
        public bool CheckBurntCane(string Indno)
        {
            string Query = "SELECT  1 FROM BURNT_INDENT WHERE BI_NUMBER = " + Indno;
            string val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return true;
            }
            return false;
        }


        
        public DateTime getLastFactoryVehcletare(string FactoryVehcle)
        {
            DateTime dt = new DateTime();
            string Data = oracle.OracleDb.get_String("SELECT * FROM ( SELECT M_TR_DATE_TIME  FROM VIB_MILL_PUR WHERE m_fact_veh_no='" + FactoryVehcle + "' ORDER BY M_TR_DATE_TIME DESC) WHERE rownum = 1", Constr.constr);
            if (Data != null && Data.Length > 0)
                dt = Convert.ToDateTime(Data);
            return dt;

        }

        public bool CheckManualTokenJump(string MToken, string Mode, int Jump, string Categ, int ModeGroup)
        {
            string Query = "";
            if (GWControl.KACHA_TOKEN_IMPLEMENT == 1)//pratappur
            {
                Query = "select ISNULL(CN_LKT_NO,0) from CONTROL_KACHA_TOKEN where CN_LKT_MODE=" + Mode + "";
            }
            else if (GWControl.KACHA_TOKEN_IMPLEMENT == 2)//Kundarki,utraula,Rudauli
            {
                Query = "select ISNULL(CN_LKT_NO,0) from CONTROL_KACHA_TOKEN where CN_LKT_CATEG=" + Categ + "";
            }
            else if (GWControl.KACHA_TOKEN_IMPLEMENT == 3)//Maqsoodapur
            {
                Query = "select ISNULL(CN_LKT_NO,0) from CONTROL_KACHA_TOKEN where CN_LKT_MODE=" + Mode + " AND CN_LKT_CATEG='" + Categ + "'";
            }
            else if (GWControl.KACHA_TOKEN_IMPLEMENT == 4)//Budhana
            {
                Query = "select ISNULL(CN_LKT_NO,0) from CONTROL_KACHA_TOKEN where CN_LKT_MODE=" + ModeGroup + " ";
            }
            else
            {
                return false;
            }
            int _Last;
            int _MToken;
            string Last = oracle.OracleDb.get_String(Query, Constr.constr);
            int.TryParse(Last, out _Last);
            if (_Last == 0)
            {
                return true;
            }
            int.TryParse(MToken, out _MToken);
            int diff = _MToken - _Last;
            if (diff > Jump)
            {
                return false;
            }
            if (diff < -Jump)
            {

                return false;
            }
            return true;

        }

        public bool CheckManualTokenJumpGola(string MToken,int Jump, out int _LastToken)
        {
            string Query = "SELECT ISNULL(K_LAST_VARITY_SLIP,0) FROM  KANTA WHERE K_ID="+GWControl.KANTA_COUNTERNO;           
            int _Last;
            int _MToken;
            string Last = oracle.OracleDb.get_String(Query, Constr.constr);
            int.TryParse(Last, out _Last);
            _LastToken = _Last;
            if (_Last == 0)
            {
                return true;
            }
            int.TryParse(MToken, out _MToken);
            int diff = _MToken - _Last;
            if (diff > Jump)
            {
                return false;
            }
            if (diff < -Jump)
            {

                return false;
            }
            return true;
        }


        public DataRow getLastToken()
        {
            return oracle.OracleDb.get_DataRow("select (Select ISNULL(CN_LTK_C_UP, 0)  From Control_token_cart)cart,(Select ISNULL(CN_LTK_T_UP, 0)  From Control_token_trolley)trolley,(Select ISNULL(CN_LTK_Tc_UP, 0)  From CONTROL_TOKEN_TRACTORCART)tactorcart from dual", Constr.constr);
        }
        public DataRow getValidCateg(string code)
        {
            string Query = "select  ISNULL(ERLY_ALLOWED,0)ERLY_ALLOWED, ISNULL(GEN_ALLOWED,0)GEN_ALLOWED, ISNULL(REJ_ALLOWED,0)REJ_ALLOWED from CATEG_VALID where CATEG_CODE='" + code + "'";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }
    }
}
