using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using sql_san;
using VibrantLib.utility;
using VibrantLib.Model;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace VibrantLib.Classes.Weighment
{
    public class PurGross : comman.Comman
    {

        #region object
        public efconn db = new efconn();
        #endregion

        public PurGross()
        {
            TableName = "Gross";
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

        public void Start(string IndentNo, string Shift, string CounterNo, DateTime Date, string TokenNo, string VillCode, string GrowerCode, string ModSupp, string CaneCategory, string Variety, string Trolly, string GrossSlipNo, string GrossWt, string BillNo, string Hologram, string FImag, string BImag, string TokCrby, string TokShift, string TokKattaNo, DateTime TokDatetime, string TokCentre, string Tok_Alt_Cen, string TokCounterNo, string TokImage, string TokCaneQuality, string TokCaneType, string CardNo, DateTime TokDDate, string BdCD, string cutwt)
        {
            data.Clear();
            data.Add("G_IndentNo", IndentNo, true);
            data.Add("G_Shift", Shift);
            data.Add("G_CounterNo", CounterNo);
            data.Add("G_Date1", Date.ToString("MM/dd/yyyy HH:mm:ss"));
            data.Add("G_TokenNo", TokenNo);
            data.Add("G_VillCode", VillCode);
            data.Add("G_GrowerCode", GrowerCode);
            data.Add("G_ModSupp", ModSupp);
            data.Add("G_CaneCategory", CaneCategory);
            data.Add("G_Variety", Variety);
            data.Add("G_Trolly", Trolly);
            data.Add("G_GrossSlipNo", GrossSlipNo);
            data.Add("G_GrossWt", GrossWt);
            data.Add("G_BillNo", BillNo);
            data.Add("G_HologramNo", Hologram);
            data.Add("G_FImagName", FImag);
            data.Add("G_BImagName", BImag);
            data.Add("G_TokCrby", TokCrby);
            data.Add("G_TokShift", TokShift);
            data.Add("G_TokKatta", TokKattaNo);
            data.Add("G_TokCentre", TokCentre);
            data.Add("G_Tok_Alt_Cen", Tok_Alt_Cen);
            data.Add("G_TokCounterNo", TokCounterNo);
            data.Add("G_TokImage", TokImage);
            data.Add("G_TokCaneQuality", TokCaneQuality);
            data.Add("G_TokCaneType", TokCaneType);
            data.Add("G_CardNo", CardNo);
            data.Add("G_BD_CD", BdCD);
            data.Add("G_TokDatetime", TokDatetime.ToString("MM/dd/yyyy HH:mm:ss"));
            data.Add("G_TokDDate", TokDDate.ToString("MM/dd/yyyy"));
            data.Add("G_Cr_by", Constr.currentuser);
            data.Add("G_Cr_Date", true);
        }

        public void deleteby(string IndentNo)
        {
            data.Clear();
            data.Add("G_IndentNo", IndentNo, true);
        }

        //public void deleteGross(string GrossSlipNo)
        //{
        //    if (execute_non_query("Delete from Gross Where G_GrossSlipNo=" + GrossSlipNo + ""))
        //    {

        //    }
        //}

        public bool deleteGross(string GrossSlipNo, SqlTransaction transaction = null)
        {
            //data.Clear();
            //data.Add("G_GrossSlipNo",GrossSlipNo,true);
            //if (transaction == null)
            //    return Delete();
            //else
            //    return Delete(transaction);
            return false;
        }
        public bool CancelGross(string Comment, string User, string IndentNo)
        {
            bool opration = false;
            if (Grosslog(Comment, User, IndentNo) > 0)
            {
                deleteby(IndentNo);
                opration = Delete();

            }
            return opration;
        }

        private int Grosslog(string Comment, string User, string IndentNo)
        {
            string QInsetLog = "insert into GrossLog(G_Shift, G_CounterNo, G_Date1, G_IndentNo, G_TokenNo, G_VillCode, G_GrowerCode, G_Variety, G_ModSupp, G_CaneCategory, G_Trolly, G_GrossWt, G_GrossSlipNo, G_BillNo, G_HologramNo, G_Time, G_Cr_by, G_up_by, G_Cr_Date, G_UP_Date, G_Date, G_Status, G_Unit, G_FImagName, G_BImagName, ID, logby,logdate, orderby, Comment) Select G_Shift, G_CounterNo, G_Date1, G_IndentNo, G_TokenNo, G_VillCode, G_GrowerCode, G_Variety, G_ModSupp, G_CaneCategory, G_Trolly, G_GrossWt, G_GrossSlipNo, G_BillNo, G_HologramNo, G_Time, G_Cr_by, G_up_by, G_Cr_Date, G_UP_Date, G_Date, G_Status, G_Unit, G_FImagName, G_BImagName, ID,'" + Constr.currentuser + "',GETDATE(),@orderby,@comment from Gross where G_IndentNo=@indent";
            if (execute_non_query(QInsetLog, Parameter("@indent", IndentNo), Parameter("@orderby", User), Parameter("@Comment", Comment)))
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }

        public bool CountTokenSer_OLD(string TokenNo, string ModeGroup, out string JUMP, out string last, out string DiffFind)
        {
            int maxtoken = 0;
            int _SeqToken = 0;
            JUMP = "0";
            if (ModeGroup == "1")
            {
                _SeqToken = GWControl.PURCHASE_TOKEN_TO_GROSS_JUMP_ALLOWED_CART;
                JUMP = GWControl.PURCHASE_TOKEN_TO_GROSS_JUMP_ALLOWED_CART.ToString();
                maxtoken = GWControl.GetLastGrossTokenNoCart();
            }
            else if (ModeGroup == "2")
            {
                _SeqToken = GWControl.PURCHASE_TOKEN_TO_GROSS_JUMP_ALLOWED_TROLLEY;
                maxtoken = GWControl.GetLastGrossTokenNoTrolley();
                JUMP = GWControl.PURCHASE_TOKEN_TO_GROSS_JUMP_ALLOWED_TROLLEY.ToString();
            }
            last = maxtoken.ToString();
            int diff = Convert.ToInt32(TokenNo) - Convert.ToInt32(maxtoken);
            DiffFind = diff.ToString();
            if (diff > _SeqToken)
            {
                return false;
            }
            if (diff < -_SeqToken)
            {
                return false;
            }
            return true;
        }
        public string getRemainToken(string Token, string ModeGroup)
        {
            return oracle.OracleDb.get_String(@"select count(*) from VIB_token where tk_no<"+ Token + " and  tk_mode in(select md_code from VIB_modes where md_group="+ ModeGroup + ")", Constr.constr);
        }
        public bool CountTokenSer(string TokenNo, string ModeGroup, out string JUMPF, out string JUMPB, out string last, out int DiffFind)
        {
            int maxtoken = 0;
            int _SeqTokenForword = 0;
            int _SeqTokenBackword = 0;
            JUMPF = "0";
            JUMPB = "0";
            if (ModeGroup == "1")
            {
                _SeqTokenForword = GWControl.PURCHASE_TOKEN_TO_GROSS_JUMP_ALLOWED_CART;
                _SeqTokenBackword = GWControl.PURCHASE_TOKEN_TO_GROSS_JUMP_BACK_ALLOWED_CART;
                JUMPF = GWControl.PURCHASE_TOKEN_TO_GROSS_JUMP_ALLOWED_CART.ToString();
                JUMPB = GWControl.PURCHASE_TOKEN_TO_GROSS_JUMP_BACK_ALLOWED_CART.ToString();
                maxtoken = GWControl.GetLastGrossTokenNoCart();
            }
            else if (ModeGroup == "2")
            {
                _SeqTokenForword = GWControl.PURCHASE_TOKEN_TO_GROSS_JUMP_ALLOWED_TROLLEY;
                _SeqTokenBackword = GWControl.PURCHASE_TOKEN_TO_GROSS_JUMP_BACK_ALLOWED_TROLLEY;
                maxtoken = GWControl.GetLastGrossTokenNoTrolley();
                JUMPF = GWControl.PURCHASE_TOKEN_TO_GROSS_JUMP_ALLOWED_TROLLEY.ToString();
                JUMPB = GWControl.PURCHASE_TOKEN_TO_GROSS_JUMP_BACK_ALLOWED_TROLLEY.ToString();
            }
            else if (ModeGroup == "3")
            {
                _SeqTokenForword = GWControl.PURCHASE_TOKEN_TO_GROSS_JUMP_For_ALLOWED_TRACTORCART;
                _SeqTokenBackword = GWControl.PURCHASE_TOKEN_TO_GROSS_JUMP_BACK_ALLOWED_TRACTORCART;
                maxtoken = GWControl.GetLastGrossTokenNoTRACTORCART();
                JUMPF = GWControl.PURCHASE_TOKEN_TO_GROSS_JUMP_For_ALLOWED_TRACTORCART.ToString();
                JUMPB = GWControl.PURCHASE_TOKEN_TO_GROSS_JUMP_BACK_ALLOWED_TRACTORCART.ToString();
            }
            last = maxtoken.ToString();
            int diff = Convert.ToInt32(TokenNo) - Convert.ToInt32(maxtoken);
            DiffFind = diff;
            if (diff > _SeqTokenForword)
            {
                return false;
            }
            if (diff < -_SeqTokenBackword)
            {

                return false;
            }
            return true;
        }




        public DataRow getDataRow(string indentNo)
        {
            return get_data_row("Select G_GrossWt,G_TokenNo,G_Date1, G_VillCode,v.v_name,G_GrowerCode,g_name,g_father,G_ModSupp,m.md_name,G_CaneCategory,ct.Name,G_Variety,vr.vr_name from Gross g join Grower on G_VillCode=g_vill and G_GrowerCode=g_code join Village v on G_VillCode=v.v_code join Mode m on G_ModSupp=m.md_code join Variety vr on G_Variety=vr.vr_code join Cane_type ct on G_CaneCategory=ct.Code where G_IndentNo=@Indent", Parameter("@Indent", indentNo));
        }

     

        public bool CheckValidDiffTokenToGr(DateTime tokentime, string indentno, string Mode, string Counter, out string diffmin, out int reagion)
        {
            bool Rv = false;
            reagion = 0;
            try
            {
                int validdiffmin = 0, validdiffmax = 0;
                validdiffmax = GWControl.TOKEN_TO_GROSS_TIME_MAXIMUM_MINUTS;
                validdiffmin = GWControl.TOKEN_TO_GROSS_TIME_MINIMUM_MINUTS;
                DateTime currenttime = Constr.getDateTime();
                TimeSpan diff = currenttime.Subtract(tokentime);
                diffmin = Convert.ToInt64(diff.TotalMinutes).ToString();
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
                        reagion = 8;
                        GWControl.InsertAbnormal("1", indentno, "0", Mode, "0", Counter, "2", "8", "0", "0", "Mintues Diff:" + Convert.ToInt32(diff.TotalMinutes) + " Max Gap Token Gross:" + GWControl.TOKEN_TO_GROSS_TIME_MAXIMUM_MINUTS);
                    }
                    else
                    {
                        reagion = 9;
                        GWControl.InsertAbnormal("1", indentno, "0", Mode, "0", Counter, "2", "9", "0", "0", "Mintues Diff:" + Convert.ToInt32(diff.TotalMinutes) + " Min Gap Token Gross:" + GWControl.TOKEN_TO_GROSS_TIME_MINIMUM_MINUTS);
                    }
                }
            }
            catch (Exception ex)
            {
                diffmin = "0";
                Rv = false;
            }

            return Rv;
        }

        public bool CheckKantaValid(string BorderCode, string KantaNo)
        {
            bool s = false;
            string Kanta = get_text_data("Select K_GateCenBord from Katta where K_Status=1 and K_KANTA_Name='" + KantaNo + "'  and k_iscentre=0 order by K_ID ");
            if (Kanta.Trim().Length == 0)
            {
                return true;
            }
            if (BorderCode == "0")
            {
                if (Kanta.Contains("Gate"))
                {
                    s = true;
                }
            }
            else if (BorderCode != "0")
            {
                if (Kanta.Contains("Border"))
                {
                    s = true;
                }
            }
            return s;
        }

        public string checkDubGrossSlipNo(string GrossSlipNo)
        {
            return get_text_data("select G_GrossSlipNo from Gross where G_GrossSlipNo=@GrossSlipNo", Parameter("GrossSlipNo", GrossSlipNo));
        }

        public string checkGrossValid(string CardNo)
        {
            return get_text_data("Select G_TokenNo from Gross where G_TokenNo=@CardNo", Parameter("CardNo", CardNo));
        }
        

        public DataTable PrintGrossSlipNo(string GrossSlipNo)
        {
            return get_data_set("SELECT so_name,g_name,g_father,v_name,vr_name,md_name,u_name,G_VillCode,G_GrowerCode,G_IndentNo,G_GrossSlipNo,G_Variety,G_HologramNo,G_CaneCategory,G_GrossWt,G_BillNo,G_ModSupp,G_Cr_by,Name,g_Uni_Code from GrossWtPrintView where  G_GrossSlipNo=@GrossSlipNO", Parameter("GrossSlipNO", GrossSlipNo)).Tables[0];
        }

        public string GetUnitName()
        {
            return get_text_data("Select UnitName from unit");
        }

        public string CheckTokenduplicate(string TokenNo)
        {
            return oracle.OracleDb.get_String("Select GR_TOKEN from VIB_GROSS where GR_TOKEN=" + TokenNo, Constr.constr);
        }

        public string GetQName(string Code)
        {
            return oracle.OracleDb.get_String("select Name from CropCondition where CODE="+Code, Constr.constr);
        }

        public DataRow GetSubModeData(string TokenNo,int OverWeight)
        {
            if (OverWeight == 1)
            {
                return oracle.OracleDb.get_DataRow(@"SELECT MD_CODE,(MD_CODE+' / '+MD_NAME)MD_NAME,MD_MAX_GROSS AS md_maxqty,MD_MIN_GR AS md_min_Gr
FROM vib_overweight JOIN VIB_SUBMODES ON MD_CODE = TK_SUBMODE WHERE TK_NO =" + TokenNo, Constr.constr);
            }
            else
            {
                return oracle.OracleDb.get_DataRow(@"SELECT MD_CODE,(MD_CODE+' / '+MD_NAME)MD_NAME,MD_MAX_GROSS AS md_maxqty,MD_MIN_GR AS md_min_Gr
FROM VIB_TOKEN JOIN VIB_SUBMODES ON MD_CODE = TK_SUBMODE WHERE TK_NO =" + TokenNo, Constr.constr);
            }
        }
        public DataRow GetSubModeDataTare(string GrossSlipNo)
        {
            return oracle.OracleDb.get_DataRow(@"SELECT MD_CODE,(MD_CODE+' / '+MD_NAME)MD_NAME,ISNULL(MD_MIN_TARE,0) AS MD_MIN_TR,ISNULL(MD_MAX_TARE_LIMIT,0) AS MD_MAX_TR
             FROM VIB_GROSS JOIN VIB_SUBMODES ON MD_CODE = GR_SUBMODE WHERE GR_NO ="+ GrossSlipNo, Constr.constr);
        }


        public string getLastGrossWt(string ModeGroup, out string Action, out string Anumber, out string RefIndent)
        {
            string Query = "", RETURNVAL = "";
            //Query = "select * from(select gr_token ANO,gr_qty WEIGHT,'GROSS' ACTION,gr_indno indno from VIB_GROSS where gr_mode in(select md_code from VIB_MODES where md_group=" + ModeGroup + ") order by gr_date_time desc )cd where  rownum=1";
            Query = @"select TOP(1) gr_token ANO,gr_qty WEIGHT,'GROSS' ACTION,gr_indno indno from VIB_GROSS 
where gr_mode in(select md_code from VIB_MODES where md_group =" + ModeGroup + ") order by gr_date_time desc";

            DataRow Lastwt = oracle.OracleDb.get_DataRow(Query, Constr.constr);
            if (Lastwt == null)
            {
                //Query = "select * from(select M_TOK_NO ANO ,m_gross WEIGHT,'MILLPUR' ACTION,m_ind_no indno from VIB_MILL_PUR where m_centre=" + GWControl.MILL_GATE_CODE + " and m_mode in(select md_code from VIB_MODES where md_group=" + ModeGroup + ") order by m_gros_dt desc,m_gros_tm desc )cd where  rownum=1";
                Query = @"select TOP(1) M_TOK_NO ANO ,m_gross WEIGHT,'MILLPUR' ACTION,m_ind_no indno from VIB_MILL_PUR where m_centre=" + GWControl.MILL_GATE_CODE + " and m_mode in(select md_code from VIB_MODES where md_group = " + ModeGroup + ") order by m_gros_dt desc, m_gros_tm desc";

                Lastwt = oracle.OracleDb.get_DataRow(Query, Constr.constr);
            }
            if (Lastwt == null)
            {
                Action = "NotFound";
                Anumber = "0";
                RefIndent = "0";
                return RETURNVAL;
            }
            else
            {
                Action = Lastwt["ACTION"].ToString();
                Anumber = Lastwt["ANO"].ToString();
                RETURNVAL = Lastwt["WEIGHT"].ToString();
                RefIndent = Lastwt["indno"].ToString();
            }
            return RETURNVAL;
        }

        public string CheckGrossSlipNoValid(string CardNo)
        {
            //  return get_text_data("Select G_GrossSlipNo from Gross where G_CardNo=@CardNo", Parameter("CardNo", CardNo));
            return oracle.OracleDb.get_String("Select GR_NO from VIB_GROSS where GR_CARD_NO=" + CardNo, Constr.constr);
        }


        public DataTable getGrossSlipnoDetails(string GrossSlipNo)
        {
            string wherecon = "VIB_GROSS.GR_NO = " + GrossSlipNo;

            string Query = @"SELECT 
GR_NO, 
GR_VILL,
V_NAME,
GR_GROWR,
G_NAME,
G_FATHER,
GR_INDNO,     
GR_CATEG,
VARGROUP.NAME AS CATEGNAME,
GR_VAR,
VR_NAME,
GR_MODE,
MD_NAME,
MD_GROUP,
GR_DATE,
GR_TIME,
GR_SHIFT,
GR_OPR, 
GR_BRIDG,            
GR_QUALITY,
CropCondition.NAME AS CONDITIONNAME,
GR_DRIVER, 
GR_TROLLEY,         
GR_CARD_NO,
GR_RP,
Cane_type.CANE_TYPE_NAME AS RPNAME,
GR_JOONA,
GR_WB_NO,
GR_TR_NO,   
GR_TR_MAKE,
GR_VAR_C_CODE,
CL_NAME,
GR_KACHA_NO,
GR_FACT_VEH_NO,
GR_FIMG,
GR_BIMG,
GR_TK_BIMG,
GR_TK_FIMG,
GR_DATE_TIME
,1 AS MinSUPWt
,ISNULL(MD_WEIGHT,0) AS StSUPWT
,ISNULL(MD_MIN_TARE,0) AS md_min_tr
,ISNULL(MD_MAX_TARE_LIMIT,0) AS md_max_tr
,Gr_Token
,GR_QTY
,FORMAT(GR_DATE_TIME,'dd-MM-yyyy HH:mm')GROSSTM
,GR_DATE_TIME
,ISNULL(G_STATE,0)G_STATE
,ISNULL(C_JOONA,0)C_JOONA
,G_SOC_CD
,GR_DONGA_UNLD,G_UNIQUE_CODE
FROM   VIB_GROSS
LEFT OUTER JOIN VIB_VILLAGE ON V_CODE=GR_VILL
LEFT OUTER JOIN VIB_GROWER ON G_VILL=GR_VILL AND G_CODE=VIB_Gross.GR_GROWR
LEFT OUTER JOIN VIB_MODES ON VIB_MODES.MD_CODE=VIB_Gross.GR_MODE
LEFT OUTER JOIN VARGROUP ON VARGROUP.CODE=GR_CATEG
LEFT OUTER JOIN VIB_VARIETY ON VIB_VARIETY.VR_CODE=GR_VAR
LEFT OUTER JOIN CropCondition ON CropCondition.CODE=GR_QUALITY
LEFT OUTER JOIN VIB_CLERK ON VIB_CLERK.CL_CODE=GR_VAR_C_CODE
LEFT OUTER JOIN Cane_type ON Cane_type.CANE_TYPE_CD=VIB_Gross.GR_RP
LEFT OUTER JOIN VIB_CENTRE ON VIB_CENTRE.C_CODE=GR_INDCN  
WHERE " + wherecon;
            return oracle.OracleDb.get_Table(Query, Constr.constr);
            //return get_data_set("select G_VillCode,G_GrowerCode,G_Variety,G_ModSupp,G_CaneCategory,G_GrossWt,G_GrossSlipNo,G_BillNo,G_HologramNo,G_IndentNo,G_FImagName,G_BImagName,G_TokCentre,G_Tok_Alt_Cen,G_TokCounterNo,G_TokCrby,G_TokShift,G_TokKatta,G_TokDatetime,G_TokenNo,G_TokImage,G_TokCaneQuality,G_TokCaneType,G_TokDDate,G_Trolly,G_Cr_by,G_Cr_Date,G_Shift,G_CounterNo,G_BD_CD,isnull(M.md_min_tr,0) as md_min_tr,isnull(M.md_qty,0) as StSUPWT,isnull(M.md_minqty,0) as MinSUPWt from Gross G join Mode M on M.md_code=G.G_ModSupp where G_GrossSlipNo=@GrossSlipNo", Parameter("GrossSlipNo", GrossSlipNo)).Tables[0];
        }

        public string InsertGross(string IndentNo, string Shift, string CounterNo, DateTime Date, string GRTIME, string TokenNo,
            string VillCode, string GrowerCode, string GWeight, string FImagName, string BImagName, string IsallowSeq, string ModeGroup, string Guser, string CardNo,string _CategCode,string _VarietyCode,string _VarietyCheckerCode,string _KatchaToken,int KACHA_NO_UPDATE,string _Cane_Type, string _Cane_Quality,string _Factory_Vehicle,string _tractor_Make)
        {
            try
            {
                string WtString = EncryptData.Encrypt(IndentNo + "_" + GWeight, "we2020pi", "we2020sk");
                using (SqlConnection con = new SqlConnection(Constr.constr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "GW_PGROSS";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.Parameters.Add(new SqlParameter("IndentNo", IndentNo));
                    cmd.Parameters.Add(new SqlParameter("Shift", Shift));
                    cmd.Parameters.Add(new SqlParameter("CounterNo", CounterNo));
                    SqlParameter spDate = new SqlParameter("GDate", Date);
                    spDate.DbType = DbType.DateTime;
                    cmd.Parameters.Add(spDate);
                    cmd.Parameters.Add(new SqlParameter("GRTIME", GRTIME));
                    cmd.Parameters.Add(new SqlParameter("TokenNo", TokenNo));
                    cmd.Parameters.Add(new SqlParameter("VillCode", VillCode));
                    cmd.Parameters.Add(new SqlParameter("GrowerCode", GrowerCode));
                    cmd.Parameters.Add(new SqlParameter("GWeight", GWeight));
                    cmd.Parameters.Add(new SqlParameter("FImagName", FImagName));
                    cmd.Parameters.Add(new SqlParameter("BImagName", BImagName));
                    cmd.Parameters.Add(new SqlParameter("IsallowSeq", IsallowSeq));
                    cmd.Parameters.Add(new SqlParameter("ModeGroup", ModeGroup));
                    cmd.Parameters.Add(new SqlParameter("WtString", WtString));
                    cmd.Parameters.Add(new SqlParameter("Guser", Guser));
                    cmd.Parameters.Add(new SqlParameter("CardNo", CardNo));

                    cmd.Parameters.Add(new SqlParameter("canecategory", _CategCode));
                    cmd.Parameters.Add(new SqlParameter("varietycode", _VarietyCode));
                    cmd.Parameters.Add(new SqlParameter("var_c_code", _VarietyCheckerCode));
                    cmd.Parameters.Add(new SqlParameter("kacha_no", _KatchaToken));
                    cmd.Parameters.Add(new SqlParameter("kacha_no_update", KACHA_NO_UPDATE));

                    cmd.Parameters.Add(new SqlParameter("Cane_Type", _Cane_Type));
                    cmd.Parameters.Add(new SqlParameter("Cane_Quality", _Cane_Quality));
                    cmd.Parameters.Add(new SqlParameter("Factory_Vehicle", _Factory_Vehicle));
                    cmd.Parameters.Add(new SqlParameter("tractor_Make", _tractor_Make));

                    SqlParameter spResult = new SqlParameter("res", SqlDbType.VarChar, 100);
                    spResult.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(spResult);

                    #region PROC_LOG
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
                    //    oracle.OracleDb.LogQuery("InsertGross", "PurGross", sb.ToString());
                    //}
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
                        oracle.OracleDb.LogQuery("InsertGross", "PurGross", sb.ToString());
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



        public string InsertOverWeight(string IndentNo, string Shift, string CounterNo, DateTime Date, string GRTIME, string TokenNo,
         string VillCode, string GrowerCode, string GWeight, string FImagName, string BImagName, string IsallowSeq, string ModeGroup, string Guser, string CardNo, string _CategCode, string _VarietyCode, string _VarietyCheckerCode, string _KatchaToken, int KACHA_NO_UPDATE, string _Cane_Type, string _Cane_Quality, string _Factory_Vehicle, string _tractor_Make,string OverWt)
        {
            try
            {
                string WtString = EncryptData.Encrypt(IndentNo + "_" + GWeight, "we2020pi", "we2020sk");
                using (SqlConnection con = new SqlConnection(Constr.constr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "GW_POVERWEIGHT";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.Parameters.Add(new SqlParameter("IndentNo", IndentNo));
                    cmd.Parameters.Add(new SqlParameter("Shift", Shift));
                    cmd.Parameters.Add(new SqlParameter("CounterNo", CounterNo));
                    SqlParameter spDate = new SqlParameter("GDate", Date);
                    spDate.DbType = DbType.DateTime;
                    cmd.Parameters.Add(spDate);
                    cmd.Parameters.Add(new SqlParameter("GRTIME", GRTIME));
                    cmd.Parameters.Add(new SqlParameter("TokenNo", TokenNo));
                    cmd.Parameters.Add(new SqlParameter("VillCode", VillCode));
                    cmd.Parameters.Add(new SqlParameter("GrowerCode", GrowerCode));
                    cmd.Parameters.Add(new SqlParameter("GWeight", GWeight));
                    cmd.Parameters.Add(new SqlParameter("FImagName", FImagName));
                    cmd.Parameters.Add(new SqlParameter("BImagName", BImagName));
                    cmd.Parameters.Add(new SqlParameter("IsallowSeq", IsallowSeq));
                    cmd.Parameters.Add(new SqlParameter("ModeGroup", ModeGroup));
                    cmd.Parameters.Add(new SqlParameter("WtString", WtString));
                    cmd.Parameters.Add(new SqlParameter("Guser", Guser));
                    cmd.Parameters.Add(new SqlParameter("CardNo", CardNo));

                    cmd.Parameters.Add(new SqlParameter("canecategory", _CategCode));
                    cmd.Parameters.Add(new SqlParameter("varietycode", _VarietyCode));
                    cmd.Parameters.Add(new SqlParameter("var_c_code", _VarietyCheckerCode));
                    cmd.Parameters.Add(new SqlParameter("kacha_no", _KatchaToken));
                    cmd.Parameters.Add(new SqlParameter("kacha_no_update", KACHA_NO_UPDATE));

                    cmd.Parameters.Add(new SqlParameter("Cane_Type", _Cane_Type));
                    cmd.Parameters.Add(new SqlParameter("Cane_Quality", _Cane_Quality));
                    cmd.Parameters.Add(new SqlParameter("Factory_Vehicle", _Factory_Vehicle));
                    cmd.Parameters.Add(new SqlParameter("tractor_Make", _tractor_Make));
                    cmd.Parameters.Add(new SqlParameter("OverWt", OverWt));

                    SqlParameter spResult = new SqlParameter("res", SqlDbType.VarChar, 100);
                    spResult.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(spResult);

                    #region PROC_LOG
                    if (GWControl.DBQUERY_LOG == 1)
                    {
                        StringBuilder sb = new StringBuilder();
                        sb.Append("DECLARE res VARCHAR(100);");
                        sb.Append(Environment.NewLine);
                        sb.Append("BEGIN");
                        sb.Append(Environment.NewLine);
                        sb.Append(cmd.CommandText + "(");
                        sb.Append(Environment.NewLine);
                        foreach (SqlParameter oralp in cmd.Parameters)
                        {
                            if (oralp.Direction == ParameterDirection.Input)
                            {
                                string pvalue = "";
                                if (oralp.DbType == DbType.DateTime)
                                {
                                    DateTime dttemp = Convert.ToDateTime(oralp.Value.ToString());
                                    pvalue = "to_date('" + dttemp.ToString("dd/MMM/yyyy HH:mm:ss") + "','DD/MON/YYYY HH24:MI:SS')";
                                }
                                else
                                {
                                    pvalue = "'" + oralp.Value.ToString() + "'";
                                }
                                sb.Append(oralp.ParameterName + "=>" + pvalue + ",");
                                sb.Append(Environment.NewLine);
                            }
                            else
                            {
                                sb.Append(oralp.ParameterName + "=>" + oralp.ParameterName);
                                sb.Append(Environment.NewLine);
                            }
                        }
                        sb.Append(");");
                        sb.Append(Environment.NewLine);
                        sb.Append("dbms_output.put_line(res);");
                        sb.Append(Environment.NewLine);
                        sb.Append("END;");
                        sb.Append(Environment.NewLine);
                        oracle.OracleDb.LogQuery("InsertOverWeight", "PurGross", sb.ToString());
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
        public DataRow getDongaCount()
        {
            string Query = @"select
            (select count(*) from VIB_GROSS where gr_mode in (select md_code from VIB_MODES where md_group = 1))cart,
            (select count(*) from VIB_GROSS where gr_mode in(select md_code from VIB_MODES where md_group = 2))trolley,
            (select count(*) from VIB_GROSS where gr_mode in(select md_code from VIB_MODES where md_group = 3))tactorcart,
            (select count(*) from VIB_TRUCKDAT where isnull(t_tare, 0) = 0 and T_mode in(select CMD_MODECODE from centre_modes_map where CMD_MODECATEG = 1))centretrucks ,
            (select count(*) from VIB_TRUCKDAT where isnull(t_tare, 0) = 0 and T_mode in(select CMD_MODECODE from centre_modes_map where CMD_MODECATEG = 2))centretrala
            ";
            return oracle.OracleDb.get_DataRowWL(Query, Constr.constr);
        }

        public DataRow getDongaCountByCounter()
        {
            string Query = @"select (select count(*) from VIB_GROSS where GR_WB_NO='" + GWControl.KANTA_COUNTERNO + "' and gr_mode in (select md_code from VIB_MODES where md_group = 1))cart,(select count(*) from VIB_GROSS where GR_WB_NO = '" + GWControl.KANTA_COUNTERNO + "' and gr_mode in(select md_code from VIB_MODES where md_group = 2))trolley, (select count(*) from VIB_GROSS where GR_WB_NO = '" + GWControl.KANTA_COUNTERNO + "' and gr_mode in(select md_code from VIB_MODES where md_group = 3))tactorcart from dual";
            return oracle.OracleDb.get_DataRowWL(Query, Constr.constr);
        }

        public DataTable getDongaLimitByCounter()
        {
            string Query = @"select VY_MAX_COUNT,VY_MODE_GROUP from VALIDATE_INYARD where VY_WB_NO='" + GWControl.KANTA_COUNTERNO + "'";
            return oracle.OracleDb.get_DatasetWL(Query, Constr.constr).Tables[0];
        }
        public string UpdateGrossVerfication(string GrossSlip,string CaneQuality, string BImagName,string FImagName)
        {
            string Value;
            string Query = "UPDATE GROSS SET GR_DONGA_UNLD=1,GR_QUALITY='" + CaneQuality + "',GR_VERFIY_BIMG='"+ BImagName + "',GR_VERFIY_FIMG='"+ FImagName + "', GR_VERFIY_USER='" + Constr.currentuser+"',GR_VERFIY_DATETIME=GETDATE() WHERE GR_NO='"+ GrossSlip + "'";
            Value=(oracle.OracleDb.ExecuteNonQuery(Query,Constr.constr)).ToString();
            return Value;
        }
    }
}
