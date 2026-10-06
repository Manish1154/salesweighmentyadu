using NFCcardreader;
using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Enquiry
{
    public partial class PurchaseReIssuance : SForm
    {
        public PurchaseReIssuance()
        {
            InitializeComponent();
        }
        SmartCard smCard = new SmartCard();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Server.Command cmd = new VibrantLib.Server.Command(); string TokenImag = ""; string GrossImage = ""; string TareImage = "";


        private void WeighmentsEnquiry_Load(object sender, EventArgs e)
        {
            san_form1.start();
            txtIndNo.Focus();

        }
        DataWork dw = new DataWork();
        private void txtIndNo_Leave(object sender, EventArgs e)
        {

            string val = txtIndNo.Text.Trim();
            new sql_san.DoBlank(this);
            lblGTGT.Text = "";
            lblWt.Text = "";
            txtIndNo.Text = val;
            if (txtIndNo.Text.Trim() != "")
            {
                DataTable dt = null;
                #region  data in mill pur
                string Query = "";
                Query = "Select count(M_IND_NO) from VIB_MILL_PUR where M_IND_NO=" + txtIndNo.Text.Trim() + "";
                if (int.Parse(OracleDb.get_String(Query, Constr.constr)) > 0)
                {
                    try
                    {
                        Query = @" select M_NUMBER,    M_VILL,  V_NAME,   M_GROW, G_NAME,
                                    G_FATHER,  M_SOC,   M_CENTRE,  c_name ,M_DATE,     M_MODE,  MD_NAME,
                                    M_CATEG, VARGROUP.NAME AS CATEGNAME,
                                    M_VAR,  VR_NAME, M_IND_NO,    M_IND_DT,    M_IND_CN,   M_GROSS,   M_TARE,    M_JOONA,  M_AMOUNT,   M_SMP_AMT,  M_PREMIUM,  M_O_GROSS,  M_O_TARE,  M_O_JOONA,  M_O_AMOUNT,     
                                    M_O_SMPAMT,    M_CAL_NO,   M_BRIDG,  M_SHIFT,  M_BAD_CANE,  M_LFLAG,  M_FTN,  M_COL,  M_TOK_NO,    M_TOK_OPR,   M_TOK_DT,  M_TOK_TM,    M_GROS_NO,  M_GROS_OPR,    M_GROS_DT,   M_GROS_TM,  M_TARE_OPR,  M_TARE_DT,  M_TARE_TM,    M_TROLLEY,   M_TAG,    M_PAYFLG,  M_PAYAMT,  M_LOAN,    M_INTAMT,  M_B_LOAN,  M_RDFUND,  M_CASHIER,  M_PAY_VR,    M_NAME,  M_PAY_LOCK,  M_W_CLERK,  M_STAMP,  M_TRUCK,  M_QUALITY,   M_MILL,    M_DRIVER,      M_RP,  M_REPRINT,  M_CARD_NO,      M_GROSS_CATEG,  M_GROSS_BAD_CANE,    M_TOKEN_JOONA,   M_T_DATE_TIME,  M_GR_DATE_TIME,  M_TR_DATE_TIME, 
                                    M_T_WB_NO,  M_GR_WB_NO,  M_TR_WB_NO,  M_STR1,     M_STR2,  M_TR_MAKE,   M_VAR_C_CODE,  M_KACHA_NO,  M_FACT_VEH_NO,   M_FIMG,  
                                    M_BIMG,M_GR_FIMG,M_GR_BIMG, M_TK_FIMG,M_TK_BIMG,
                                    CropCondition.NAME AS CONDITIONNAME,
                                    Cane_type.CANE_TYPE_NAME AS RPNAME,
(m_gross-m_tare-m_joona)M_finalwt,vr_name
from VIB_MILL_PUR
                                    LEFT OUTER JOIN VIB_VILLAGE ON V_CODE = M_VILL
                                    LEFT OUTER JOIN VIB_GROWER ON G_VILL = m_VILL AND G_CODE = m_GROW
                                    LEFT OUTER JOIN VIB_MODES ON VIB_MODES.MD_CODE = m_MODE
                                    LEFT OUTER JOIN VARGROUP ON VARGROUP.CODE = m_CATEG
                                    LEFT OUTER JOIN VIB_VARIETY ON VIB_VARIETY.VR_CODE = m_VAR
                                    LEFT OUTER JOIN CropCondition ON CropCondition.CODE = m_QUALITY
                                    LEFT OUTER JOIN VIB_CLERK ON VIB_CLERK.CL_CODE = m_VAR_C_CODE
                                    LEFT OUTER JOIN Cane_type ON Cane_type.CANE_TYPE_CD = m_RP
                                    LEFT OUTER JOIN VIB_Centre ON c_code = m_centre
                                    where M_ind_no= '" + txtIndNo.Text.Trim() + "'";


                        dt = OracleDb.get_Table(Query, Constr.constr);
                        if (dt.Rows.Count > 0)
                        {
                            txtIndent.Text = dt.Rows[0]["M_IND_NO"].ToString();
                            txtVillCode.Text = dt.Rows[0]["M_VILL"].ToString();
                            txtVillName.Text = dt.Rows[0]["v_name"].ToString();
                            txtGrowerCode.Text = dt.Rows[0]["M_GROW"].ToString();
                            txtGrowerName.Text = dt.Rows[0]["G_NAME"].ToString();
                            txtSoHo.Text = dt.Rows[0]["G_FATHER"].ToString();
                            txtModeOfSupp.Text = dt.Rows[0]["M_MODE"].ToString();
                            txtSuppName.Text = dt.Rows[0]["MD_NAME"].ToString();
                            txtct.Text = dt.Rows[0]["M_CATEG"].ToString();//vr_name
                            txtVarietyCode.Text = dt.Rows[0]["M_VAR"].ToString();
                            txtVarietyName.Text = dt.Rows[0]["vr_name"].ToString();
                            CmbCaneCategory.Text = dt.Rows[0]["CATEGNAME"].ToString();
                            txtBillNo.Text = dt.Rows[0]["M_CARD_NO"].ToString();
                            txtHologramNo.Text = dt.Rows[0]["M_KACHA_NO"].ToString();
                            txtTrollyNo.Text = dt.Rows[0]["M_TROLLEY"].ToString();
                            txtTokenNo.Text = dt.Rows[0]["M_TOK_NO"].ToString();
                            txtShift.Text = dt.Rows[0]["M_SHIFT"].ToString();
                            txtCenterCode.Text = dt.Rows[0]["M_CENTRE"].ToString();
                            txtCenterName.Text = dt.Rows[0]["C_NAME"].ToString();
                            txtCounterNo.Text = dt.Rows[0]["M_BRIDG"].ToString();
                            CmbCaneQuality.Text = dt.Rows[0]["CONDITIONNAME"].ToString();
                            txtPlantID.Text = dt.Rows[0]["M_RP"].ToString();
                            txtPlantName.Text = dt.Rows[0]["RPNAME"].ToString();
                            dtpDate.Value = DateTime.Parse(dt.Rows[0]["M_DATE"].ToString());
                            txtTokenNo.Text = dt.Rows[0]["M_TOK_NO"].ToString();
                            panel9.Visible = true;
                            lblWt.Text = dt.Rows[0]["M_TARE"].ToString();
                            lblWt.ForeColor = Color.Red;
                            txtGGrossWt.Visible = true;
                            txtGGrossWt.Text = dt.Rows[0]["M_GROSS"].ToString();
                            txtJoonaWt.Visible = true;
                            txtJoonaWt.Text = dt.Rows[0]["M_JOONA"].ToString();
                            txtNetWt.Visible = true;//M_finalwt
                            txtNetWt.Text = dt.Rows[0]["M_finalwt"].ToString();
                            txtGrossSlipNo.Visible = true;
                            txtGrossSlipNo.Text = dt.Rows[0]["M_GROS_NO"].ToString();
                            txtMillPurNo.Visible = true;
                            txtMillPurNo.Text = dt.Rows[0]["M_NUMBER"].ToString();
                            dtpDate.Value = Convert.ToDateTime(dt.Rows[0]["M_date"].ToString());
                            dtpDate.Value = Convert.ToDateTime(dt.Rows[0]["M_IND_DT"].ToString());
                            lblGrWt.Visible = true;
                            lblJoonaWt.Visible = true;
                            lblNetWt.Visible = true;
                            lblGrossSlip.Visible = true;
                            lblMillPurNo.Visible = true;
                            information_panel1.head_text = "Tare Weight";
                            lblGTGT.Text = "Tare";

                        }
                    }
                    catch (Exception ex)
                    {

                    }

                }
                #endregion

                #region for gross data
                else if (int.Parse(OracleDb.get_String("Select count(gr_indno) from VIB_GROSS where gr_indno= " + txtIndNo.Text.Trim() + "", Constr.constr)) > 0)
                {
                    string GQuery = @"SELECT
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
GR_DATE_TIME
,1 AS MinSUPWt
, ISNULL(MD_WEIGHT, 0) AS StSUPWT
  , ISNULL(MD_MIN_TARE, 0) AS md_min_tr
    , ISNULL(MD_MAX_TARE_LIMIT, 0) AS md_max_tr
      , Gr_Token
      , GR_QTY
      , Format(GR_DATE_TIME, 'dd-MM-yyyy HH:mm')GROSSTM
,GR_DATE_TIME
,ISNULL(G_STATE, 0)G_STATE
,ISNULL(C_JOONA, 0)C_JOONA
,G_SOC_CD
,GR_CN_CD
,C_NAME
,GR_INDDT
FROM   VIB_GROSS
LEFT OUTER JOIN VIB_VILLAGE ON V_CODE = GR_VILL
LEFT OUTER JOIN VIB_GROWER ON G_VILL = GR_VILL AND G_CODE = VIB_Gross.GR_GROWR
LEFT OUTER JOIN VIB_MODES ON VIB_MODES.MD_CODE = VIB_Gross.GR_MODE
LEFT OUTER JOIN VARGROUP ON VARGROUP.CODE = GR_CATEG
LEFT OUTER JOIN VIB_VARIETY ON VIB_VARIETY.VR_CODE = GR_VAR
LEFT OUTER JOIN CropCondition ON CropCondition.CODE = GR_QUALITY
LEFT OUTER JOIN VIB_CLERK ON VIB_CLERK.CL_CODE = GR_VAR_C_CODE
LEFT OUTER JOIN Cane_type ON Cane_type.CANE_TYPE_CD = VIB_Gross.GR_RP
LEFT OUTER JOIN VIB_CENTRE ON VIB_CENTRE.C_CODE = GR_CN_CD
where gr_indno= " + txtIndNo.Text.Trim();
                    dt = OracleDb.get_Table(GQuery, Constr.constr);
                    if (dt.Rows.Count > 0)
                    {
                        txtIndent.Text = dt.Rows[0]["gr_indno"].ToString();
                        txtVillCode.Text = dt.Rows[0]["GR_VILL"].ToString();
                        txtVillName.Text = dt.Rows[0]["V_NAME"].ToString();
                        txtGrowerCode.Text = dt.Rows[0]["GR_GROWR"].ToString();
                        txtGrowerName.Text = dt.Rows[0]["G_NAME"].ToString();
                        txtSoHo.Text = dt.Rows[0]["G_FATHER"].ToString();
                        txtModeOfSupp.Text = dt.Rows[0]["GR_MODE"].ToString();
                        txtSuppName.Text = dt.Rows[0]["MD_NAME"].ToString();
                        txtct.Text = dt.Rows[0]["GR_CATEG"].ToString();//vr_name
                        txtVarietyCode.Text = dt.Rows[0]["GR_VAR"].ToString();
                        txtVarietyName.Text = dt.Rows[0]["vr_name"].ToString();
                        CmbCaneCategory.Text = dt.Rows[0]["CATEGNAME"].ToString();
                        txtBillNo.Text = dt.Rows[0]["GR_CARD_NO"].ToString();
                        txtHologramNo.Text = dt.Rows[0]["gr_KACHA_NO"].ToString();
                        txtTrollyNo.Text = dt.Rows[0]["gr_TROLLEY"].ToString();
                        txtTokenNo.Text = dt.Rows[0]["gr_TOKen"].ToString();
                        txtShift.Text = dt.Rows[0]["gr_SHIFT"].ToString();
                        txtCenterCode.Text = dt.Rows[0]["GR_CN_CD"].ToString();
                        txtCenterName.Text = dt.Rows[0]["C_NAME"].ToString();
                        txtCounterNo.Text = dt.Rows[0]["gr_BRIDG"].ToString();
                        CmbCaneQuality.Text = dt.Rows[0]["CONDITIONNAME"].ToString();
                        txtPlantID.Text = dt.Rows[0]["gr_RP"].ToString();
                        txtPlantName.Text = dt.Rows[0]["RPNAME"].ToString();
                        dtpDate.Value = DateTime.Parse(dt.Rows[0]["gr_DATE"].ToString());
                        txtTokenNo.Text = dt.Rows[0]["gr_token"].ToString();
                        dtpDate.Value = Convert.ToDateTime(dt.Rows[0]["GR_DATE"].ToString());
                        dtpDate.Value = Convert.ToDateTime(dt.Rows[0]["GR_INDDT"].ToString());
                        panel9.Visible = true;
                        lblWt.Text = dt.Rows[0]["gr_qty"].ToString();
                        txtGGrossWt.Visible = false;
                        txtJoonaWt.Visible = false;
                        txtNetWt.Visible = false;
                        txtGrossSlipNo.Visible = false;
                        txtMillPurNo.Visible = false;
                        lblGrWt.Visible = false;
                        lblJoonaWt.Visible = false;
                        lblNetWt.Visible = false;
                        lblGrossSlip.Visible = false;
                        lblMillPurNo.Visible = false;
                        information_panel1.head_text = "Gross Weight";
                        lblGTGT.Text = "Gross";


                    }
                }
                #endregion

                #region Token Data
                else if (int.Parse(OracleDb.get_String("Select count(TK_INDNO) from VIB_Token where TK_INDNO= " + txtIndNo.Text.Trim() + "", Constr.constr)) > 0)
                {
                    string GQuery = @"SELECT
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
,TK_INDDT
,MD_MAX_GROSS AS md_maxqty
,MD_MIN_GR AS md_min_Gr
,tk_cn_cd
,c_name
FROM   VIB_TOKEN
LEFT OUTER JOIN VIB_VILLAGE ON V_CODE = TK_VILL
LEFT OUTER JOIN VIB_GROWER ON G_VILL = TK_VILL AND G_CODE = VIB_TOKEN.TK_GROWER
LEFT OUTER JOIN VIB_MODES ON VIB_MODES.MD_CODE = VIB_TOKEN.TK_MODE
LEFT OUTER JOIN VARGROUP ON VARGROUP.CODE = TK_CATEG
LEFT OUTER JOIN VIB_VARIETY ON VIB_VARIETY.VR_CODE = TK_VAR
LEFT OUTER JOIN CropCondition ON CropCondition.CODE = TK_QUALITY
LEFT OUTER JOIN VIB_CLERK ON VIB_CLERK.CL_CODE = TK_VAR_C_CODE
LEFT OUTER JOIN Cane_type ON Cane_type.CANE_TYPE_CD = VIB_TOKEN.TK_RP
LEFT OUTER JOIN VIB_Centre ON c_code=tk_cn_cd
WHERE VIB_TOKEN.TK_INDNO= " + txtIndNo.Text.Trim();
                    dt = OracleDb.get_Table(GQuery, Constr.constr);
                    if (dt.Rows.Count > 0)
                    {
                        txtIndent.Text = dt.Rows[0]["TK_INDNO"].ToString();
                        txtVillCode.Text = dt.Rows[0]["TK_VILL"].ToString();
                        txtVillName.Text = dt.Rows[0]["V_NAME"].ToString();
                        txtGrowerCode.Text = dt.Rows[0]["TK_GROWER"].ToString();
                        txtGrowerName.Text = dt.Rows[0]["G_NAME"].ToString();
                        txtSoHo.Text = dt.Rows[0]["G_FATHER"].ToString();
                        txtModeOfSupp.Text = dt.Rows[0]["TK_MODE"].ToString();
                        txtSuppName.Text = dt.Rows[0]["MD_NAME"].ToString();
                        txtct.Text = dt.Rows[0]["TK_CATEG"].ToString();//vr_name
                        txtVarietyCode.Text = dt.Rows[0]["TK_VAR"].ToString();
                        txtVarietyName.Text = dt.Rows[0]["vr_name"].ToString();
                        CmbCaneCategory.Text = dt.Rows[0]["CATEGNAME"].ToString();
                        txtBillNo.Text = dt.Rows[0]["TK_CARD_NO"].ToString();
                        txtHologramNo.Text = dt.Rows[0]["TK_KACHA_NO"].ToString();
                        txtTrollyNo.Text = dt.Rows[0]["TK_TROLLEY"].ToString();
                        txtTokenNo.Text = dt.Rows[0]["TK_NO"].ToString();
                        txtShift.Text = dt.Rows[0]["TK_SHIFT"].ToString();
                        txtCenterCode.Text = dt.Rows[0]["TK_CN_CD"].ToString();
                        txtCenterName.Text = dt.Rows[0]["C_NAME"].ToString();
                        txtCounterNo.Text = dt.Rows[0]["TK_BRIDG"].ToString();
                        CmbCaneQuality.Text = dt.Rows[0]["CONDITIONNAME"].ToString();
                        txtPlantID.Text = dt.Rows[0]["TK_RP"].ToString();
                        txtPlantName.Text = dt.Rows[0]["RPNAME"].ToString();
                        dtpDate.Value = Convert.ToDateTime(dt.Rows[0]["TK_DATE"].ToString());
                        dtpDate.Value = Convert.ToDateTime(dt.Rows[0]["TK_INDDT"].ToString());
                        panel9.Visible = false;
                        txtGGrossWt.Visible = false;
                        txtJoonaWt.Visible = false;
                        txtNetWt.Visible = false;
                        txtGrossSlipNo.Visible = false;
                        txtMillPurNo.Visible = false;
                        lblGrWt.Visible = false;
                        lblJoonaWt.Visible = false;
                        lblNetWt.Visible = false;
                        lblGrossSlip.Visible = false;
                        lblMillPurNo.Visible = false;
                        lblGTGT.Text = "Token";

                    }
                }
                else
                {
                    MessageBox.Show("Invalid Indent No");
                    txtIndNo.Text = "";
                    txtIndNo.Focus();
                }
                #endregion

                lblGTGT.ForeColor = Color.Red;
            }
        }
        string cardnumber = "";
        private void btn_cardpunch_Click(object sender, EventArgs e)
        {
            if (txtIndNo.Text.Trim().Length == 0)
            {
                MessageBox.Show("Please Enter Indent NO");
                return;
            }
            bool IsConnected = false;
            string cardnumber = smCard.getCardNumber(out IsConnected);
            if (cardnumber.Length > 1)
            {
                string _CardNo = AssCardNo.GetCardNo(cardnumber);
                int _CardStatus = Token.CheckCardStatus(cardnumber);
                if (_CardNo == null || _CardNo == "")
                {
                    MessageBox.Show("INVALID CARD");
                    return;
                }
                if (_CardNo == txtBillNo.Text.Trim())
                {
                    MessageBox.Show("THIS CARD ALREADY ACTIVE ON THIS INDENT");
                    return;
                }
                if (_CardStatus != 0)
                {
                    MessageBox.Show("THIS CARD ALREADY IN USE");
                    return;
                }
                else if (_CardStatus == 0)
                {
                    string checkTran = OracleDb.get_String("SELECT 0 FROM CARDNUMBER WHERE SC_NUMBER='" + txtBillNo.Text.Trim() + "'  AND SC_CRD_RUN_STATUS!=0", Constr.constr);
                    if (checkTran != "0")
                    {
                        MessageBox.Show("TRANSACTION COMPLETED OF THIS INDENT");
                        return;
                    }
                    int _oldcardmg;
                    int _newcardmg;
                    string mg = AssCardNo.GetCardModebyCardNumber(txtBillNo.Text.Trim());
                    int.TryParse(mg, out _oldcardmg);
                    string newmg = AssCardNo.GetCardModebyCardNumber(_CardNo);
                    int.TryParse(newmg, out _newcardmg);
                    if (_newcardmg != _oldcardmg)
                    {
                        MessageBox.Show("This Card Not Vaild For Mode Group " + _oldcardmg);
                        return;
                    }

                    if (MessageBox.Show("Do You Want Process ?", "Reisssuance Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        //update 
                        if (lblGTGT.Text.Trim().ToLower() == "token")
                        {
                            string Query = "update VIB_TOKEN set TK_CARD_NO='" + _CardNo + "' where TK_INDNO='" + txtIndNo.Text.Trim() + "'";
                            int main = OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            Query = " update CARDNUMBER set SC_CRD_RUN_STATUS='0' where SC_NUMBER='" + txtBillNo.Text.Trim() + "'";
                            OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            Query = " update CARDNUMBER set SC_CRD_RUN_STATUS='1' where SC_NUMBER='" + _CardNo + "'";
                            OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            if (main > 0)
                            {
                                MessageBox.Show("Card Reisssuance Completed");
                                this.Close();
                                return;
                            }
                        }
                        else if (lblGTGT.Text.Trim().ToLower() == "gross")
                        {
                            string Query = "update VIB_GROSS set gr_CARD_NO='" + _CardNo + "' where gr_indno='" + txtIndNo.Text.Trim() + "'";
                            int main = OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            Query = " update CARDNUMBER set SC_CRD_RUN_STATUS='0' where SC_NUMBER='" + txtBillNo.Text.Trim() + "'";
                            int stzero = OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            Query = " update CARDNUMBER set SC_CRD_RUN_STATUS='2' where SC_NUMBER='" + _CardNo + "'";
                            int cardupdate = OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            if (main > 0)
                            {
                                MessageBox.Show("Card Reisssuance Completed");
                                this.Close();
                                return;
                            }
                        }
                        else if (lblGTGT.Text.Trim().ToLower() == "tare")
                        {
                            string Query = "update VIB_MILL_PUR set M_CARD_NO='" + _CardNo + "' where M_IND_NO='" + txtIndNo.Text.Trim() + "'";
                            int main = OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            Query = " update CARDNUMBER set SC_CRD_RUN_STATUS='0' where SC_NUMBER='" + txtBillNo.Text.Trim() + "'";
                            OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            Query = " update CARDNUMBER set SC_CRD_RUN_STATUS='3' where SC_NUMBER='" + _CardNo + "'";
                            OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            if (OracleDb.ExecuteNonQuery(Query, Constr.constr) > 0)
                            {
                                MessageBox.Show("Card Reisssuance Completed");
                                this.Close();
                                return;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Canceled");
                        return;
                    }

                }
            }
            else
            {
                MessageBox.Show("PLEASE PUT CARD ON CARD READER");
            }
        }
        private void txtIndNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {
                btn_cardpunch.Focus();
            }
        }
    }
}
