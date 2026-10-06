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
    public partial class WeighmentsEnquiry : SForm
    {
        public WeighmentsEnquiry()
        {
            InitializeComponent();
        }
        SmartCard smCard = new SmartCard();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Server.Command cmd = new VibrantLib.Server.Command(); string TokenImag = ""; string GrossImage = ""; string TareImage = "";

        public static int CurVal = 0;
        public static int TotalRecord = 0;

        public static int CurValR = 0;
        public static int TotalRecordR = 0;



        public static int ISModify = 0;
        public static int ISDelete = 0;
        public static decimal GWeight = 0;
        public static decimal badcane = 0;
        string TN = ""; string INd = ""; string Sl = ""; string dv = "";


        public void ImagCam()
        {
        }
        private void WeighmentsEnquiry_Load(object sender, EventArgs e)
        {
            san_form1.start();
            ImagCam();
            txtIndNo.Focus();
            rbtnIndent.Checked = true;
            if (GWControl.MANUAL_WEIGHTMENT == 1)
            {
                btn_cardpunch.Visible = false;
                button1.Visible = false;
            }
            DataSet dt = OracleDb.get_Dataset("select -1 md_code,'All' md_name union all select md_code,md_name from vib_modes order by md_code ", Constr.constr); ;
            cbDelmode.DataSource = dt.Tables[0];
            cbDelmode.DisplayMember = "md_Name";
            cbDelmode.ValueMember = "md_code";
            cbDelmode.SelectedIndex = 0;
        }
        DataWork dw = new DataWork();
        private void txtIndNo_Leave(object sender, EventArgs e)
        {
            string val = txtIndNo.Text.Trim();
            bool Ind = rbtnIndent.Checked;
            bool MillPur = rbtnMillPur.Checked;
            bool isChecked = cbImage.Checked;
            new sql_san.DoBlank(this);
            lblGTGT.Text = "";
            lblWt.Text = "";
            lblBdcd.Text = "";
            lblCardNo.Text = "Card No. :";
            pictureFToken.Image = null;
            pictureBToken.Image = null;
            pictureBGross.Image = null;
            pictureFGross.Image = null;
            pictureFTare.Image = null;
            pictureBTare.Image = null;
            rbtnIndent.Checked = Ind;
            rbtnMillPur.Checked = MillPur;
            cbImage.Checked = isChecked;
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
                        if (rbtnIndent.Checked)
                        {
                            Query = @" select M_NUMBER,    M_VILL,  V_NAME,M_GROW, G_NAME,
                                    G_FATHER,  M_SOC,   M_CENTRE,  c_name ,M_DATE,     M_MODE,  MD_NAME,
                                    M_CATEG, VARGROUP.NAME AS CATEGNAME, M_VAR,  VR_NAME, M_IND_NO,    M_IND_DT,
                                    M_IND_CN,   M_GROSS,   M_TARE,    M_JOONA,  M_AMOUNT,   M_SMP_AMT,  M_PREMIUM, 
                                    M_O_GROSS,  M_O_TARE,  M_O_JOONA,  M_O_AMOUNT, M_O_SMPAMT,  M_BRIDG,  M_SHIFT,
                                    M_BAD_CANE,  M_TOK_NO,    M_TOK_OPR,   M_TOK_DT,  M_TOK_TM,    M_GROS_NO,
                                    M_GROS_OPR,    M_GROS_DT,   M_GROS_TM,  M_TARE_OPR,  M_TARE_DT,  M_TARE_TM,  
                                    M_TROLLEY,M_NAME,M_W_CLERK,  M_STAMP,    M_QUALITY, M_DRIVER,  M_RP,  M_REPRINT, 
                                    M_CARD_NO, M_GROSS_CATEG,  M_GROSS_BAD_CANE,    M_TOKEN_JOONA,   M_T_DATE_TIME,  M_GR_DATE_TIME,  M_TR_DATE_TIME, 
                                    M_T_WB_NO,  M_GR_WB_NO,  M_TR_WB_NO,   M_TR_MAKE,   M_VAR_C_CODE,  M_KACHA_NO,  M_FACT_VEH_NO,   M_FIMG,  
                                    M_BIMG,M_GR_FIMG,M_GR_BIMG, M_TK_FIMG,M_TK_BIMG,
                                    CropCondition.NAME AS CONDITIONNAME,
                                    Cane_type.CANE_TYPE_NAME AS RPNAME
,Format(M_T_DATE_TIME, 'dd-MM-yyyy HH:mm')TOKTM
,Format(M_GR_DATE_TIME, 'dd-MM-yyyy HH:mm')GRTM
,Format(M_TR_DATE_TIME, 'dd-MM-yyyy HH:mm')TRTM,
(m_gross-m_tare-m_joona)M_finalwt,vr_name
from VIB_Mill_pur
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
                        }
                        else if (rbtnMillPur.Checked)
                        {
                            Query = @"select M_NUMBER,    M_VILL,  V_NAME,M_GROW, G_NAME,
                                    G_FATHER,  M_SOC,   M_CENTRE,  c_name ,M_DATE,     M_MODE,  MD_NAME,
                                    M_CATEG, VARGROUP.NAME AS CATEGNAME, M_VAR,  VR_NAME, M_IND_NO,    M_IND_DT,
                                    M_IND_CN,   M_GROSS,   M_TARE,    M_JOONA,  M_AMOUNT,   M_SMP_AMT,  M_PREMIUM, 
                                    M_O_GROSS,  M_O_TARE,  M_O_JOONA,  M_O_AMOUNT, M_O_SMPAMT,  M_BRIDG,  M_SHIFT,
                                    M_BAD_CANE,  M_TOK_NO,    M_TOK_OPR,   M_TOK_DT,  M_TOK_TM,    M_GROS_NO,
                                    M_GROS_OPR,    M_GROS_DT,   M_GROS_TM,  M_TARE_OPR,  M_TARE_DT,  M_TARE_TM,  
                                    M_TROLLEY,M_NAME,M_W_CLERK,  M_STAMP,    M_QUALITY, M_DRIVER,  M_RP,  M_REPRINT, 
                                    M_CARD_NO, M_GROSS_CATEG,  M_GROSS_BAD_CANE,    M_TOKEN_JOONA,   M_T_DATE_TIME,  M_GR_DATE_TIME,  M_TR_DATE_TIME, 
                                    M_T_WB_NO,  M_GR_WB_NO,  M_TR_WB_NO,   M_TR_MAKE,   M_VAR_C_CODE,  M_KACHA_NO,  M_FACT_VEH_NO,   M_FIMG,  
                                    M_BIMG,M_GR_FIMG,M_GR_BIMG, M_TK_FIMG,M_TK_BIMG,
                                    CropCondition.NAME AS CONDITIONNAME,
                                    Cane_type.CANE_TYPE_NAME AS RPNAME,
,Format(M_T_DATE_TIME, 'dd-MM-yyyy HH:mm')TOKTM
,Format(M_GR_DATE_TIME, 'dd-MM-yyyy HH:mm')GRTM
,Format(M_TR_DATE_TIME, 'dd-MM-yyyy HH:mm')TRTM,
(m_gross-m_tare-m_joona)M_finalwt,vr_name
from VIB_Mill_pur
                                    LEFT OUTER JOIN VIB_VILLAGE ON V_CODE = M_VILL
                                    LEFT OUTER JOIN VIB_GROWER ON G_VILL = m_VILL AND G_CODE = m_GROW
                                    LEFT OUTER JOIN VIB_MODES ON VIB_MODES.MD_CODE = m_MODE
                                    LEFT OUTER JOIN VARGROUP ON VARGROUP.CODE = m_CATEG
                                    LEFT OUTER JOIN VIB_VARIETY ON VIB_VARIETY.VR_CODE = m_VAR
                                    LEFT OUTER JOIN CropCondition ON CropCondition.CODE = m_QUALITY
                                    LEFT OUTER JOIN VIB_CLERK ON VIB_CLERK.CL_CODE = m_VAR_C_CODE
                                    LEFT OUTER JOIN Cane_type ON Cane_type.CANE_TYPE_CD = m_RP
                                    LEFT OUTER JOIN VIB_Centre ON c_code = m_centre
                                    where  M_NUMBER ='" + txtIndNo.Text.Trim() + "'";
                        }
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

                            txtPTokenTime.Text ="TokTime: "+ dt.Rows[0]["TOKTM"].ToString();
                            txtPGrossTime.Text = "GrossTm: " + dt.Rows[0]["GRTM"].ToString();
                            txtPTareTime.Text = "TareTime: " + dt.Rows[0]["TRTM"].ToString();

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
                            dtpD.Value = Convert.ToDateTime(dt.Rows[0]["M_IND_DT"].ToString());
                            lblGrWt.Visible = true;
                            lblJoonaWt.Visible = true;
                            lblNetWt.Visible = true;
                            lblGrossSlip.Visible = true;
                            lblMillPurNo.Visible = true;
                            if (cbImage.Checked)
                            {
                                try
                                {
                                    if (dt.Rows[0]["M_FIMG"].ToString().Trim().Length > 5)
                                    {
                                        pictureFTare.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["M_FIMG"].ToString()));
                                        pictureFTare.SizeMode = PictureBoxSizeMode.StretchImage;
                                    }
                                    if (dt.Rows[0]["M_BIMG"].ToString().Trim().Length > 5)
                                    {
                                        pictureBTare.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["M_BIMG"].ToString()));
                                        pictureBTare.SizeMode = PictureBoxSizeMode.StretchImage;
                                    }

                                    if (dt.Rows[0]["M_GR_FIMG"].ToString().Trim().Length > 5)
                                    {
                                        pictureFGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["M_GR_FIMG"].ToString()));
                                        pictureFGross.SizeMode = PictureBoxSizeMode.StretchImage;
                                    }
                                    if (dt.Rows[0]["M_GR_BIMG"].ToString().Trim().Length > 5)
                                    {
                                        pictureBGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["M_GR_BIMG"].ToString()));
                                        pictureBGross.SizeMode = PictureBoxSizeMode.StretchImage;
                                    }
                                    if (dt.Rows[0]["M_TK_FIMG"].ToString().Trim().Length > 5)
                                    {
                                        pictureFToken.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["M_TK_FIMG"].ToString()));
                                        pictureFToken.SizeMode = PictureBoxSizeMode.StretchImage;
                                    }
                                    if (dt.Rows[0]["M_TK_BIMG"].ToString().Trim().Length > 5)
                                    {
                                        pictureBToken.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["M_TK_BIMG"].ToString()));
                                        pictureBToken.SizeMode = PictureBoxSizeMode.StretchImage;
                                    }
                                }
                                catch (Exception ex)
                                {

                                }
                            }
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
,Format(GR_T_DATE_TIME, 'dd-MM-yyyy HH:mm')TOKTM
,GR_DATE_TIME
,ISNULL(G_STATE, 0)G_STATE
,ISNULL(C_JOONA, 0)C_JOONA
,G_SOC_CD
,GR_CN_CD
,C_NAME
,GR_INDDT
,GR_TK_FIMG
,GR_TK_BIMG
FROM   VIB_GROSS
LEFT OUTER JOIN VIB_VILLAGE ON V_CODE = GR_VILL
LEFT OUTER JOIN VIB_GROWER ON G_VILL = GR_VILL AND G_CODE = VIB_GROSS.GR_GROWR
LEFT OUTER JOIN VIB_MODES ON VIB_MODES.MD_CODE = VIB_GROSS.GR_MODE
LEFT OUTER JOIN VARGROUP ON VARGROUP.CODE = GR_CATEG
LEFT OUTER JOIN VIB_VARIETY ON VIB_VARIETY.VR_CODE = GR_VAR
LEFT OUTER JOIN CropCondition ON CropCondition.CODE = GR_QUALITY
LEFT OUTER JOIN VIB_CLERK ON VIB_CLERK.CL_CODE = GR_VAR_C_CODE
LEFT OUTER JOIN Cane_type ON Cane_type.CANE_TYPE_CD = VIB_GROSS.GR_RP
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

                        txtPTokenTime.Text = "TokTime: " + dt.Rows[0]["TOKTM"].ToString();
                        txtPGrossTime.Text = "GrossTm: " + dt.Rows[0]["GROSSTM"].ToString();
                        txtPTareTime.Text = "";



                        txtCenterCode.Text = dt.Rows[0]["GR_CN_CD"].ToString();
                        txtCenterName.Text = dt.Rows[0]["C_NAME"].ToString();
                        txtCounterNo.Text = dt.Rows[0]["gr_BRIDG"].ToString();
                        CmbCaneQuality.Text = dt.Rows[0]["CONDITIONNAME"].ToString();
                        txtPlantID.Text = dt.Rows[0]["gr_RP"].ToString();
                        txtPlantName.Text = dt.Rows[0]["RPNAME"].ToString();
                        txtTokenNo.Text = dt.Rows[0]["gr_token"].ToString();
                        dtpDate.Value = Convert.ToDateTime(dt.Rows[0]["GR_DATE"].ToString());
                        dtpD.Value = Convert.ToDateTime(dt.Rows[0]["GR_INDDT"].ToString());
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
                        if (cbImage.Checked)
                        {
                            try
                            {
                                if (dt.Rows[0]["GR_FIMG"].ToString().Trim().Length > 5)
                                {
                                    pictureFGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["GR_FIMG"].ToString()));
                                    pictureFGross.SizeMode = PictureBoxSizeMode.StretchImage;
                                }
                                if (dt.Rows[0]["GR_BIMG"].ToString().Trim().Length > 5)
                                {
                                    pictureBGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["GR_BIMG"].ToString()));
                                    pictureBGross.SizeMode = PictureBoxSizeMode.StretchImage;
                                }
                                if (dt.Rows[0]["GR_TK_FIMG"].ToString().Trim().Length > 5)
                                {
                                    pictureFToken.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["GR_TK_FIMG"].ToString()));
                                    pictureFToken.SizeMode = PictureBoxSizeMode.StretchImage;
                                }
                                if (dt.Rows[0]["GR_TK_BIMG"].ToString().Trim().Length > 5)
                                {
                                    pictureBToken.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["GR_TK_BIMG"].ToString()));
                                    pictureBToken.SizeMode = PictureBoxSizeMode.StretchImage;
                                }
                            }
                            catch (Exception ex)
                            {

                            }
                        }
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
,Format(TK_DATE_TIME, 'dd-MM-yyyy HH:mm')TOKTM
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
                        txtPTokenTime.Text = "TokTime: " + dt.Rows[0]["TOKTM"].ToString();
                        txtPGrossTime.Text = "";
                        txtPTareTime.Text = "";

                        txtTokenNo.Text = dt.Rows[0]["TK_NO"].ToString();
                        txtShift.Text = dt.Rows[0]["TK_SHIFT"].ToString();
                        txtCenterCode.Text = dt.Rows[0]["TK_CN_CD"].ToString();
                        txtCenterName.Text = dt.Rows[0]["C_NAME"].ToString();
                        txtCounterNo.Text = dt.Rows[0]["TK_BRIDG"].ToString();
                        CmbCaneQuality.Text = dt.Rows[0]["CONDITIONNAME"].ToString();
                        txtPlantID.Text = dt.Rows[0]["TK_RP"].ToString();
                        txtPlantName.Text = dt.Rows[0]["RPNAME"].ToString();
                        dtpDate.Value = Convert.ToDateTime(dt.Rows[0]["TK_DATE"].ToString());
                        dtpD.Value = Convert.ToDateTime(dt.Rows[0]["TK_INDDT"].ToString());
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
                        if (cbImage.Checked)
                        {
                            try
                            {
                                if (dt.Rows[0]["TK_FIMG"].ToString().Trim().Length > 5)
                                {
                                    pictureFToken.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["TK_FIMG"].ToString()));
                                    pictureFToken.SizeMode = PictureBoxSizeMode.StretchImage;
                                }
                                if (dt.Rows[0]["TK_BIMG"].ToString().Trim().Length > 5)
                                {
                                    pictureBToken.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["TK_BIMG"].ToString()));
                                    pictureBToken.SizeMode = PictureBoxSizeMode.StretchImage;
                                }
                            }
                            catch (Exception ex)
                            {

                            }

                        }
                        lblGTGT.Text = "Token";
                    }
                }
                #endregion

                #region Overweight Data
                else if (GWControl.FACTORY_CODE==50)
                {
                   if(int.Parse(OracleDb.get_String("Select count(TK_INDNO) from vib_overweight where TK_INDNO= " + txtIndNo.Text.Trim() + "", Constr.constr)) > 0)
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
,MD_MAX_GROSS AS md_maxqty
,MD_MIN_GR AS md_min_Gr ,MD_SEQ_FREE,G_UNIQUE_CODE,TK_SLIPNO,TK_OV_WT,TK_GRTIME,TK_CN_CD,C_NAME
FROM   vib_overweight
LEFT OUTER JOIN VIB_VILLAGE ON V_CODE=TK_VILL
LEFT OUTER JOIN VIB_GROWER ON G_VILL=TK_VILL AND G_CODE= vib_overweight.TK_GROWER
LEFT OUTER JOIN VIB_MODES ON VIB_MODES.MD_CODE=vib_overweight.TK_MODE
LEFT OUTER JOIN VARGROUP ON VARGROUP.CODE=TK_CATEG
LEFT OUTER JOIN VIB_VARIETY ON VIB_VARIETY.VR_CODE=TK_VAR
LEFT OUTER JOIN CropCondition ON CropCondition.CODE=TK_QUALITY
LEFT OUTER JOIN VIB_CLERK ON VIB_CLERK.CL_CODE=TK_VAR_C_CODE
LEFT OUTER JOIN Cane_type ON Cane_type.CANE_TYPE_CD=vib_overweight.TK_RP
LEFT OUTER JOIN VIB_Centre ON c_code=tk_cn_cd
WHERE vib_overweight.TK_INDNO= " + txtIndNo.Text.Trim();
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
                            if (GWControl.FACTORY_CODE == 50)
                            {
                                lblCardNo.Text = "OWeight No.:";
                                txtBillNo.Text= dt.Rows[0]["TK_SLIPNO"].ToString(); 
                            }
                            txtPTokenTime.Text = "TokTime: " + dt.Rows[0]["TK_DATE_TIME"].ToString();
                            txtPGrossTime.Text = "OWTime: " + dt.Rows[0]["TK_GRTIME"].ToString();
                            txtPTareTime.Text = "";
                            txtTokenNo.Text = dt.Rows[0]["TK_NO"].ToString();
                            txtShift.Text = dt.Rows[0]["TK_SHIFT"].ToString();
                            txtCenterCode.Text = dt.Rows[0]["TK_CN_CD"].ToString();
                            txtCenterName.Text = dt.Rows[0]["C_NAME"].ToString();
                            txtCounterNo.Text = dt.Rows[0]["TK_BRIDG"].ToString();
                            CmbCaneQuality.Text = dt.Rows[0]["CONDITIONNAME"].ToString();
                            txtPlantID.Text = dt.Rows[0]["TK_RP"].ToString();
                            txtPlantName.Text = dt.Rows[0]["RPNAME"].ToString();
                            dtpDate.Value = Convert.ToDateTime(dt.Rows[0]["TK_DATE"].ToString());
                            //dtpD.Value = Convert.ToDateTime(dt.Rows[0]["TK_INDDT"].ToString());
                            panel9.Visible = true;
                            lblWt.Text = dt.Rows[0]["TK_OV_WT"].ToString();                           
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
                            if (cbImage.Checked)
                            {
                                try
                                {
                                    if (dt.Rows[0]["TK_FIMG"].ToString().Trim().Length > 5)
                                    {
                                        pictureFToken.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["TK_FIMG"].ToString()));
                                        pictureFToken.SizeMode = PictureBoxSizeMode.StretchImage;
                                    }
                                    if (dt.Rows[0]["TK_BIMG"].ToString().Trim().Length > 5)
                                    {
                                        pictureBToken.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["TK_BIMG"].ToString()));
                                        pictureBToken.SizeMode = PictureBoxSizeMode.StretchImage;
                                    }
                                }
                                catch (Exception ex)
                                {

                                }

                            }
                            lblGTGT.Text = "OverWeight";
                        }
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
                lblBdcd.ForeColor = Color.Red;
            }
        }
        string cardnumber = "";
        private void btn_cardpunch_Click(object sender, EventArgs e)
        {
            CardRead();
        }

        void CardRead()
        {
            rbtnIndent.Checked = true;
            bool IsConnected = false;
            string cardnumber = smCard.getCardNumber(out IsConnected);
            if (cardnumber.Length > 1)
            {
                string _CardNo = AssCardNo.GetCardNo(cardnumber);
                int _CardStatus = Token.CheckCardStatus(cardnumber);
                if (_CardNo == null || _CardNo == "")
                {
                    MessageBox.Show("INVALID CARD");
                    txtIndNo.Text = "";
                    txtIndNo_Leave(txtIndNo, new EventArgs());
                    return;
                }
                if (_CardStatus == 0)
                {
                    MessageBox.Show("CARD NOT ISSUED (CARD STATUS IS ZERO)");
                    txtIndNo.Text = "";
                    txtIndNo_Leave(txtIndNo, new EventArgs());
                    txtChaNo.Text = "";
                    txtChaNo_Leave(txtChaNo, new EventArgs());
                    return;
                }
                else if (_CardStatus == 1)
                {
                    tabControl2.SelectTab(tabPage1);
                    string indentNo = OracleDb.get_String("Select TK_INDNO from VIB_TOKEN WHERE tk_card_no='" + _CardNo + "'", Constr.constr);
                    if (indentNo != null && indentNo != "")
                    {
                        txtIndNo.Text = indentNo;
                        txtIndNo_Leave(txtIndNo, new EventArgs());
                    }
                    else
                    {
                        MessageBox.Show("DATA NOT FOUND IN TOKEN");
                        txtIndNo.Text = "";
                        txtIndNo_Leave(txtIndNo, new EventArgs());
                    }

                }
                else if (_CardStatus == 2)
                {
                    tabControl2.SelectTab(tabPage1);
                    string indentNo = OracleDb.get_String("Select GR_INDNO from VIB_GROSS WHERE GR_card_no='" + _CardNo + "'", Constr.constr);
                    if (indentNo != null && indentNo != "")
                    {
                        txtIndNo.Text = indentNo;
                        txtIndNo_Leave(txtIndNo, new EventArgs());

                    }
                    else
                    {
                        MessageBox.Show("DATA NOT FOUND IN GROSS");
                        txtIndNo.Text = "";
                        txtIndNo_Leave(txtIndNo, new EventArgs());
                    }
                }
                else if (_CardStatus == 3)
                {
                    tabControl2.SelectTab(tabPage1);
                    string indentNo = OracleDb.get_String("Select M_IND_NO from VIB_Mill_pur WHERE M_card_no='" + _CardNo + "' and M_EXIT_OPR=' '", Constr.constr);
                    if (indentNo != null && indentNo != "")
                    {
                        txtIndNo.Text = indentNo;
                        txtIndNo_Leave(txtIndNo, new EventArgs());

                    }
                    else
                    {
                        MessageBox.Show("DATA NOT FOUND IN TARE");
                        txtIndNo.Text = "";
                        txtIndNo_Leave(txtIndNo, new EventArgs());
                    }
                }
                else if (_CardStatus == 4)
                {
                    tabControl2.SelectTab(tabPage2);
                    string ChallanNO = OracleDb.get_String("Select TT_CHLN from VIB_T_TOKEN WHERE TT_CARD_NO='" + _CardNo + "'", Constr.constr);
                    if (ChallanNO != null && ChallanNO != "")
                    {
                        txtChaNo.Text = ChallanNO;
                        txtChaNo_Leave(txtChaNo, new EventArgs());
                    }
                    else
                    {
                        MessageBox.Show("DATA NOT FOUND IN TOKEN");
                        txtChaNo.Text = "";
                        txtChaNo_Leave(txtChaNo, new EventArgs());
                    }
                }
                else if (_CardStatus == 5)
                {
                    tabControl2.SelectTab(tabPage2);
                    string ChallanNO = OracleDb.get_String("Select T_CHALLAN from VIB_TRUCKDAT WHERE t_card_no='" + _CardNo + "' AND ISNULL(T_TARE,0)=0", Constr.constr);
                    if (ChallanNO != null && ChallanNO != "")
                    {
                        txtChaNo.Text = ChallanNO;
                        txtChaNo_Leave(txtChaNo, new EventArgs());
                    }
                    else
                    {
                        MessageBox.Show("DATA NOT FOUND IN GROSS");
                        txtChaNo.Text = "";
                        txtChaNo_Leave(txtChaNo, new EventArgs());
                    }
                }
                else if (_CardStatus == 6)
                {
                    tabControl2.SelectTab(tabPage2);
                    string ChallanNO = OracleDb.get_String("Select T_CHALLAN from VIB_TRUCKDAT WHERE t_card_no='" + _CardNo + "' AND T_EXIT_OPR=' '", Constr.constr);
                    if (ChallanNO != null && ChallanNO != "")
                    {
                        txtChaNo.Text = ChallanNO;
                        txtChaNo_Leave(txtChaNo, new EventArgs());
                    }
                    else
                    {
                        MessageBox.Show("DATA NOT FOUND IN TARE");
                        txtChaNo.Text = "";
                        txtChaNo_Leave(txtChaNo, new EventArgs());
                    }
                }
            }
            else
            {
                MessageBox.Show("PLEASE PUT CARD ON CARD READER");
                txtIndNo.Text = "";
                txtIndNo_Leave(txtIndNo, new EventArgs());
            }
        }
        private void tabControl2_SelectedIndexChanged(object sender, EventArgs e)
        {
            new sql_san.DoBlank(this);
            lblGTGT.Text = "";
            lblWt.Text = "";
            pictureFToken.Image = null;
            pictureBGross.Image = null;
            pictureFGross.Image = null;
            pictureFTare.Image = null;
            pictureBTare.Image = null;
            lblCTGT.Text = "";
            lblCWt.Text = "";
            if (tabControl2.SelectedIndex == 0)
            {
                txtIndNo.Focus();
            }
            else if (tabControl2.SelectedIndex == 1)
            {
                txtChaNo.Focus();
            }

            DtData = null;
            TotalRecord = 0;
            CurVal = 0;
            btnSearch.Text = "Search";
            lblSearch.Text = "Search: ";
            lblCurrent.Text = "Current: ";
            SImg();
            dv = "";

            DtChallan = null;
            TotalRecordR = 0;
            CurValR = 0;
            btnSearchChallan.Text = "Search";
            lblSearchR.Text = "Search: ";
            lblCurrentR.Text = "Current: ";
            SImgR();
            dv = "";


        }
        private void tabControl2_Click(object sender, EventArgs e)
        {
            if (tabControl2.SelectedIndex == 0)
            {
                rbtnIndent.Checked = true;
            }

        }
        private void txtChaNo_Leave(object sender, EventArgs e)
        {
            string val = txtChaNo.Text.Trim();
            bool isChecked = cbImage.Checked;
            new sql_san.DoBlank(this);
            lblGTGT.Text = "";
            lblCWt.Text = "";
            lblCTGT.Text = "";
            lblBdcd.Text = "";
            pictureFToken.Image = null;
            pictureBToken.Image = null;
            pictureBGross.Image = null;
            pictureFGross.Image = null;
            pictureFTare.Image = null;
            pictureBTare.Image = null;
            txtChaNo.Text = val;
            cbImage.Checked = isChecked;
            if (txtChaNo.Text.Trim() != "")
            {
                DataTable dt = null;
                #region  data in tare
                string Query = "";
                Query = "Select count(*) from VIB_TRUCKDAT where t_challan=" + txtChaNo.Text.Trim() + " and ISNULL(t_tare,0)>0";
                if (int.Parse(OracleDb.get_String(Query, Constr.constr)) > 0)
                {
                    try
                    {
                        Query = @"select T_GETPASS, T_TRUCK,      T_G_DATE,  T_CHALLAN,   T_CATEG,   T_A_CNDT,   T_A_CNT,   T_D_CNDT,  T_D_CNT,  
T_GROSS,  T_TP_CD,   T_LD_CD,  T_NILL,    T_99BAL,     T_CENTRE,  C_NAME,     T_CCLERK,      T_MODE,   T_TOKEN, 
T_DRIVER,   T_PLOTNILL,  T_TOKEN_JOONA,  
T_GR_DATE_TIME,       T_FACT_VEH_NO,   T_KACHA_NO,
MD_CODE,MD_NAME, cl_name,T.TP_NAME AS TNAME,l.LD_NAME AS LNAME
,ISNULL(MD_WEIGHT, 0) AS StSUPWT
, ISNULL(MD_MIN_TARE, 0) AS md_min_tr
, ISNULL(MD_MAX_TARE_LIMIT, 0) AS md_max_tr,
Format(T_GR_DATE_TIME, 'dd-MM-yyyy HH:mm')GROSSTM
,Format(T_TT_DATE_TIME, 'dd-MM-yyyy HH:mm')TokenTM
,T_GR_FIMG ,  T_GR_BIMG,C_JOONA,VIB_TRUCKS.TR_TARE AS STTARE,T_SHIFT,T_GR_WB_NO,T_G_DATE,T_CENTRE,T_CARD_NO,T_TK_FIMG,T_TK_BIMG,T_FIMG,T_BIMG,
T_TARE,T_JOONA,ROUND((T_GROSS-T_TARE-T_JOONA),2)NET,
Format(T_TR_DATE_TIME, 'dd-MM-yyyy HH:mm')TARETM
from VIB_TRUCKDAT
left outer join VIB_TRANS t on t.tp_code = T_TP_CD
left outer join VIB_LOADER l on l.LD_code = T_LD_CD
left outer join VIB_TRUCKS on T_TRUCK = TR_NO
left outer join VIB_MODES on T_MODE = MD_CODE
left outer join VIB_CENTRE_CLERK on cl_code = T_CCLERK
left outer join VIB_Centre on c_code = T_CENTRE where T_CHALLAN = '" + txtChaNo.Text + "'";
                        dt = OracleDb.get_Table(Query, Constr.constr);
                        if (dt.Rows.Count > 0)
                        {
                            txtCShift.Text = dt.Rows[0]["T_SHIFT"].ToString();
                            txtCCounter.Text = dt.Rows[0]["T_GR_WB_NO"].ToString();
                            dtpCDate.Value = Convert.ToDateTime(dt.Rows[0]["T_G_DATE"].ToString());
                            txtTruckNo.Text = dt.Rows[0]["T_TRUCK"].ToString();
                            txtCCode.Text = dt.Rows[0]["T_CENTRE"].ToString();
                            txtCName.Text = dt.Rows[0]["c_name"].ToString();
                            txtTransCode.Text = dt.Rows[0]["T_TP_CD"].ToString();
                            txtTransName.Text = dt.Rows[0]["TNAME"].ToString();
                            txtLoaderCode.Text = dt.Rows[0]["T_LD_CD"].ToString();
                            txtLoaderName.Text = dt.Rows[0]["LNAME"].ToString();
                            txtCModeCode.Text = dt.Rows[0]["MD_CODE"].ToString();
                            txtCmodeName.Text = dt.Rows[0]["MD_NAME"].ToString();
                            txtDriverName.Text = dt.Rows[0]["T_DRIVER"].ToString();
                            txtCenterClerk.Text = dt.Rows[0]["T_CCLERK"].ToString();
                            txtClerkName.Text = dt.Rows[0]["cl_name"].ToString();
                            dtpDispatchDate.Value = Convert.ToDateTime(dt.Rows[0]["T_D_CNDT"].ToString());
                            txtDepTime.Text = dt.Rows[0]["T_D_CNT"].ToString();
                            dtpArrivalDate.Value = Convert.ToDateTime(dt.Rows[0]["T_A_CNDT"].ToString());
                            txtArrivalTime.Text = dt.Rows[0]["T_A_CNT"].ToString();
                            cbNillTrip.SelectedIndex = Convert.ToInt16(dt.Rows[0]["T_NILL"].ToString());
                            cbPlotNill.SelectedIndex = Convert.ToInt16(dt.Rows[0]["T_PLOTNILL"].ToString());
                            txtManualTokenNo.Text = dt.Rows[0]["T_KACHA_NO"].ToString();
                            txtCtoken.Text = dt.Rows[0]["T_TOKEN"].ToString();
                            txtBindingFlag.Text = dt.Rows[0]["T_TOKEN_JOONA"].ToString();
                            txtCenterBalance.Text = dt.Rows[0]["T_99BAL"].ToString();
                            txtTokenTime.Text = dt.Rows[0]["TokenTM"].ToString();
                            txtCardNo.Text = dt.Rows[0]["T_CARD_NO"].ToString();
                            label47.Visible = true; txtGrossTime.Visible = true;
                            txtGrossTime.Text = dt.Rows[0]["GROSSTM"].ToString();
                            label26.Visible = true; txtGrossWT.Visible = true;
                            txtGrossWT.Text = dt.Rows[0]["T_GROSS"].ToString();
                            label44.Visible = true; txtTareWt.Visible = true;
                            txtTareWt.Text = dt.Rows[0]["T_TARE"].ToString();
                            label42.Visible = true; txtJoona.Visible = true;
                            txtJoona.Text = dt.Rows[0]["T_JOONA"].ToString();
                            label43.Visible = true; txtNetWeight.Visible = true;
                            txtNetWeight.Text = dt.Rows[0]["NET"].ToString();
                            label49.Visible = true; txtGatePassNO.Visible = true;
                            txtGatePassNO.Text = dt.Rows[0]["T_GETPASS"].ToString();
                            label31.Visible = true; txtTareTime.Visible = true;
                            txtTareTime.Text = dt.Rows[0]["TARETM"].ToString();
                            lblCWt.Text = dt.Rows[0]["T_TARE"].ToString();
                            lblCWt.ForeColor = Color.Red;
                            if (cbImage.Checked)
                            {
                                try
                                {
                                    if (dt.Rows[0]["T_FIMG"].ToString().Trim().Length > 5)
                                    {
                                        pictureFTare.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["T_FIMG"].ToString()));
                                        pictureFTare.SizeMode = PictureBoxSizeMode.StretchImage;
                                    }
                                    if (dt.Rows[0]["T_BIMG"].ToString().Trim().Length > 5)
                                    {
                                        pictureBTare.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["T_BIMG"].ToString()));
                                        pictureBTare.SizeMode = PictureBoxSizeMode.StretchImage;
                                    }

                                    if (dt.Rows[0]["T_GR_FIMG"].ToString().Trim().Length > 5)
                                    {
                                        pictureFGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["T_GR_FIMG"].ToString()));
                                        pictureFGross.SizeMode = PictureBoxSizeMode.StretchImage;
                                    }
                                    if (dt.Rows[0]["T_GR_BIMG"].ToString().Trim().Length > 5)
                                    {
                                        pictureBGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["T_GR_BIMG"].ToString()));
                                        pictureBGross.SizeMode = PictureBoxSizeMode.StretchImage;
                                    }
                                    if (dt.Rows[0]["T_TK_FIMG"].ToString().Trim().Length > 5)
                                    {
                                        pictureFToken.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["T_TK_FIMG"].ToString()));
                                        pictureFToken.SizeMode = PictureBoxSizeMode.StretchImage;
                                    }
                                    if (dt.Rows[0]["T_TK_BIMG"].ToString().Trim().Length > 5)
                                    {
                                        pictureBToken.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["T_TK_BIMG"].ToString()));
                                        pictureBToken.SizeMode = PictureBoxSizeMode.StretchImage;
                                    }
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                            information_panel2.Visible = true;
                            information_panel2.head_text = "Tare Weight";
                            lblCTGT.Text = "Tare";
                            lblCTGT.ForeColor = Color.Red;
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }
                #endregion

                #region for gross data
                else if (int.Parse(OracleDb.get_String("Select count(*) from VIB_TRUCKDAT where t_challan=" + txtChaNo.Text.Trim() + " and ISNULL(t_tare,0)=0", Constr.constr)) > 0)
                {
                    string GQuery = @"select T_GETPASS, T_TRUCK,      T_G_DATE,  T_CHALLAN,   T_CATEG,   T_A_CNDT,   T_A_CNT,   T_D_CNDT,  T_D_CNT,  
T_GROSS,  T_TP_CD,   T_LD_CD,  T_NILL,    T_99BAL,     T_CENTRE,  C_NAME,     T_CCLERK,      T_MODE,   T_TOKEN, 
T_DRIVER,   T_PLOTNILL,  T_TOKEN_JOONA,  
T_GR_DATE_TIME,       T_FACT_VEH_NO,   T_KACHA_NO,
MD_CODE,MD_NAME, cl_name,T.TP_NAME AS TNAME,l.LD_NAME AS LNAME
,ISNULL(MD_WEIGHT, 0) AS StSUPWT
, ISNULL(MD_MIN_TARE, 0) AS md_min_tr
, ISNULL(MD_MAX_TARE_LIMIT, 0) AS md_max_tr,
Format(T_GR_DATE_TIME, 'dd-MM-yyyy HH:mm')GROSSTM
,Format(T_TT_DATE_TIME, 'dd-MM-yyyy HH:mm')TokenTM
,T_GR_FIMG ,  T_GR_BIMG,C_JOONA,VIB_TRUCKS.TR_TARE AS STTARE,T_SHIFT,T_GR_WB_NO,T_G_DATE,T_CENTRE,T_CARD_NO,T_TK_FIMG,T_TK_BIMG
from VIB_TRUCKDAT
left outer join VIB_TRANS t on t.tp_code = T_TP_CD
left outer join VIB_LOADER l on l.LD_code = T_LD_CD
left outer join VIB_TRUCKS on T_TRUCK = TR_NO
left outer join VIB_MODES on T_MODE = MD_CODE
left outer join VIB_CENTRE_CLERK on cl_code = T_CCLERK
left outer join VIB_Centre on c_code = T_CENTRE where T_CHALLAN= '" + txtChaNo.Text + "'";
                    dt = OracleDb.get_Table(GQuery, Constr.constr);
                    if (dt.Rows.Count > 0)
                    {
                        txtCShift.Text = dt.Rows[0]["T_SHIFT"].ToString();
                        txtCCounter.Text = dt.Rows[0]["T_GR_WB_NO"].ToString();
                        dtpCDate.Value = Convert.ToDateTime(dt.Rows[0]["T_G_DATE"].ToString());
                        txtTruckNo.Text = dt.Rows[0]["T_TRUCK"].ToString();
                        txtCCode.Text = dt.Rows[0]["T_CENTRE"].ToString();
                        txtCName.Text = dt.Rows[0]["c_name"].ToString();
                        txtTransCode.Text = dt.Rows[0]["T_TP_CD"].ToString();
                        txtTransName.Text = dt.Rows[0]["TNAME"].ToString();
                        txtLoaderCode.Text = dt.Rows[0]["T_LD_CD"].ToString();
                        txtLoaderName.Text = dt.Rows[0]["LNAME"].ToString();
                        txtCModeCode.Text = dt.Rows[0]["MD_CODE"].ToString();
                        txtCmodeName.Text = dt.Rows[0]["MD_NAME"].ToString();
                        txtDriverName.Text = dt.Rows[0]["T_DRIVER"].ToString();
                        txtCenterClerk.Text = dt.Rows[0]["T_CCLERK"].ToString();
                        txtClerkName.Text = dt.Rows[0]["cl_name"].ToString();
                        dtpDispatchDate.Value = Convert.ToDateTime(dt.Rows[0]["T_D_CNDT"].ToString());
                        txtDepTime.Text = dt.Rows[0]["T_D_CNT"].ToString();
                        dtpArrivalDate.Value = Convert.ToDateTime(dt.Rows[0]["T_A_CNDT"].ToString());
                        txtArrivalTime.Text = dt.Rows[0]["T_A_CNT"].ToString();
                        cbNillTrip.SelectedIndex = Convert.ToInt16(dt.Rows[0]["T_NILL"].ToString());
                        cbPlotNill.SelectedIndex = Convert.ToInt16(dt.Rows[0]["T_PLOTNILL"].ToString());
                        txtManualTokenNo.Text = dt.Rows[0]["T_KACHA_NO"].ToString();
                        txtCtoken.Text = dt.Rows[0]["T_TOKEN"].ToString();
                        txtBindingFlag.Text = dt.Rows[0]["T_TOKEN_JOONA"].ToString();
                        txtCenterBalance.Text = dt.Rows[0]["T_99BAL"].ToString();
                        txtTokenTime.Text = dt.Rows[0]["TokenTM"].ToString();
                        txtCardNo.Text = dt.Rows[0]["T_CARD_NO"].ToString();
                        label47.Visible = true; txtGrossTime.Visible = true;
                        txtGrossTime.Text = dt.Rows[0]["GROSSTM"].ToString();
                        label26.Visible = true; txtGrossWT.Visible = true;
                        txtGrossWT.Text = dt.Rows[0]["T_GROSS"].ToString();
                        label44.Visible = false; txtTareWt.Visible = false;
                        label42.Visible = false; txtJoona.Visible = false;
                        label43.Visible = false; txtNetWeight.Visible = false;
                        label49.Visible = true; txtGatePassNO.Visible = true;
                        txtGatePassNO.Text = dt.Rows[0]["T_GETPASS"].ToString();
                        label31.Visible = false; txtTareTime.Visible = false;
                        lblCWt.Text = dt.Rows[0]["T_GROSS"].ToString();
                        lblCWt.ForeColor = Color.Red;
                        if (cbImage.Checked)
                        {
                            try
                            {
                                if (dt.Rows[0]["T_GR_FIMG"].ToString().Trim().Length > 5)
                                {
                                    pictureFGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["T_GR_FIMG"].ToString()));
                                    pictureFGross.SizeMode = PictureBoxSizeMode.StretchImage;
                                }
                                if (dt.Rows[0]["T_GR_BIMG"].ToString().Trim().Length > 5)
                                {
                                    pictureBGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["T_GR_BIMG"].ToString()));
                                    pictureBGross.SizeMode = PictureBoxSizeMode.StretchImage;
                                }
                                if (dt.Rows[0]["T_TK_FIMG"].ToString().Trim().Length > 5)
                                {
                                    pictureFToken.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["T_TK_FIMG"].ToString()));
                                    pictureFToken.SizeMode = PictureBoxSizeMode.StretchImage;
                                }
                                if (dt.Rows[0]["T_TK_BIMG"].ToString().Trim().Length > 5)
                                {
                                    pictureBToken.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["T_TK_BIMG"].ToString()));
                                    pictureBToken.SizeMode = PictureBoxSizeMode.StretchImage;
                                }
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                        information_panel2.Visible = true;
                        information_panel2.head_text = "Gross Weight";
                        lblCTGT.Text = "Gross";
                        lblCTGT.ForeColor = Color.Red;
                    }
                }
                #endregion

                #region Token Data
                else if (int.Parse(OracleDb.get_String("Select count(*) from VIB_T_TOKEN where TT_CHLN= " + txtChaNo.Text.Trim() + "", Constr.constr)) > 0)
                {
                    Query = @" SELECT
                        TT_NO,   TT_CHLN,  TT_CNT,  TT_TRUCK, c_name ,TT_TP_CD,  TT_LD_CD, TT_A_CDT,TT_A_CNT, TT_D_CDT,TT_D_CNT,TT_CATEG, TT_OPER, 
                        TT_DATE,TT_TIME,TT_BRIDG,TT_SHIFT,TT_DRIVER,TT_99BAL,TT_NILL,TT_CCLERK,TT_MILL,TT_C_WT,TT_PLOTNILL,TT_GTIME,TT_64BAL,TT_MODE,TT_CARD_NO,TT_GDATE,
                        TT_CHDATE,TT_CHTIME,TT_COUNTER,TT_JOONA,TT_DATE_TIME,TT_WB_NO,TT_C_TP_RATE,TT_FACT_VEH_NO,TT_KACHA_NO,TT_FIMG,TT_BIMG,TT_SHIFT,TT_COUNTER,
                        MD_CODE,MD_NAME, cl_name,T.TP_NAME AS TNAME ,L.LD_NAME AS LNAME,getdate() AS CruDate,ISNULL(MD_MIN_GR,0)MD_MIN_GR,ISNULL(MD_MAX_GROSS,0)MD_MAX_GROSS,ISNULL(C_JOONA,0)C_JOONA,Format(TT_DATE_TIME, 'dd-MM-yyyy HH:mm')TokenTM
                        FROM VIB_T_Token 
                        left outer join VIB_TRANS t on t.tp_code =TT_TP_CD
                        left outer join VIB_LOADER l on l.LD_code =TT_LD_CD
                        left outer join VIB_TRUCKS on TT_TRUCK = TR_NO
                        left outer join VIB_MODES on TT_MODE = MD_CODE
                        left outer join VIB_CLERK on cl_code = TT_CCLERK
                        left outer join VIB_Centre on c_code = TT_CNT
                       where TT_CHLN = '" + txtChaNo.Text + "'";

                    dt = OracleDb.get_Table(Query, Constr.constr);
                    if (dt.Rows.Count > 0)
                    {
                        txtCShift.Text = dt.Rows[0]["TT_SHIFT"].ToString();
                        txtCCounter.Text = dt.Rows[0]["TT_COUNTER"].ToString();
                        dtpCDate.Value = Convert.ToDateTime(dt.Rows[0]["TT_DATE"].ToString());
                        txtTruckNo.Text = dt.Rows[0]["TT_TRUCK"].ToString();
                        txtCCode.Text = dt.Rows[0]["TT_CNT"].ToString();
                        txtCName.Text = dt.Rows[0]["c_name"].ToString();
                        txtTransCode.Text = dt.Rows[0]["TT_TP_CD"].ToString();
                        txtTransName.Text = dt.Rows[0]["TNAME"].ToString();
                        txtLoaderCode.Text = dt.Rows[0]["TT_LD_CD"].ToString();
                        txtLoaderName.Text = dt.Rows[0]["LNAME"].ToString();
                        txtCModeCode.Text = dt.Rows[0]["MD_CODE"].ToString();
                        txtCmodeName.Text = dt.Rows[0]["MD_NAME"].ToString();
                        txtDriverName.Text = dt.Rows[0]["TT_DRIVER"].ToString();
                        txtCenterClerk.Text = dt.Rows[0]["TT_CCLERK"].ToString();
                        txtClerkName.Text = dt.Rows[0]["cl_name"].ToString();
                        dtpDispatchDate.Value = Convert.ToDateTime(dt.Rows[0]["TT_D_CDT"].ToString());
                        txtDepTime.Text = dt.Rows[0]["TT_D_CNT"].ToString();
                        dtpArrivalDate.Value = Convert.ToDateTime(dt.Rows[0]["TT_A_CDT"].ToString());
                        txtArrivalTime.Text = dt.Rows[0]["TT_A_CNT"].ToString();
                        cbNillTrip.SelectedIndex = Convert.ToInt16(dt.Rows[0]["TT_NILL"].ToString());
                        cbPlotNill.SelectedIndex = Convert.ToInt16(dt.Rows[0]["TT_PLOTNILL"].ToString());
                        txtManualTokenNo.Text = dt.Rows[0]["TT_KACHA_NO"].ToString();
                        txtCtoken.Text = dt.Rows[0]["TT_NO"].ToString();
                        txtBindingFlag.Text = dt.Rows[0]["TT_JOONA"].ToString();
                        txtCenterBalance.Text = dt.Rows[0]["TT_99BAL"].ToString();
                        txtTokenTime.Text = dt.Rows[0]["TokenTM"].ToString();
                        txtCardNo.Text = dt.Rows[0]["TT_CARD_NO"].ToString();
                        label47.Visible = false; txtGrossTime.Visible = false;
                        label26.Visible = false; txtGrossWT.Visible = false;
                        label44.Visible = false; txtTareWt.Visible = false;
                        label42.Visible = false; txtJoona.Visible = false;
                        label43.Visible = false; txtNetWeight.Visible = false;
                        label49.Visible = false; txtGatePassNO.Visible = false;
                        label31.Visible = false; txtTareTime.Visible = false;

                        information_panel2.Visible = false;
                        if (cbImage.Checked)
                        {
                            try
                            {
                                if (dt.Rows[0]["TT_FIMG"].ToString().Trim().Length > 5)
                                {
                                    pictureFToken.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["TT_FIMG"].ToString()));
                                    pictureFToken.SizeMode = PictureBoxSizeMode.StretchImage;
                                }
                                if (dt.Rows[0]["TT_BIMG"].ToString().Trim().Length > 5)
                                {
                                    pictureBToken.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["TT_BIMG"].ToString()));
                                    pictureBToken.SizeMode = PictureBoxSizeMode.StretchImage;
                                }
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                        lblCTGT.Text = "Token";
                        lblCTGT.ForeColor = Color.Red;
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Indent No");
                    txtChaNo.Text = "";
                    txtChaNo.Focus();
                }
                #endregion
                lblCTGT.ForeColor = Color.Red;
                lblBdcd.ForeColor = Color.Red;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CardRead();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Search();
        }
        DataSet DtData = null;
        public void Search()
        {
            try
            {
                if (btnSearch.Text.ToLower() == "search")
                {
                    this.Cursor = Cursors.WaitCursor;
                    string WhereCondition = "";
                    if (cbDelmode.SelectedIndex > 0)
                    {
                        WhereCondition = " and M_mode=" + cbDelmode.SelectedValue;
                    }
                    string Query = "select M_IND_NO from VIB_Mill_pur where   CAST(m_date AS DATE)='" + dtpSearchDt.Value.ToString("dd-MMM-yyyy") + "' and  m_centre=" + GWControl.MILL_GATE_CODE + " " + WhereCondition + " order by M_TARE_TM";
                    DataSet DS = OracleDb.get_Dataset(Query, Constr.constr);
                    if (DS != null && DS.Tables[0] != null && DS.Tables[0].Rows.Count > 0)
                    {
                        DtData = DS;
                        int count = DS.Tables[0].Rows.Count;
                        TotalRecord = count;
                        CurVal = 1;
                        DisplayRecord(DS);
                        lblSearch.Text = "Search: " + count;
                        btnSearch.Text = "Refresh";
                        SImg();
                    }
                    else
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("Data Not Found");
                    }
                    this.Cursor = Cursors.Default;
                }
                else
                {
                    DtData = null;
                    TotalRecord = 0;
                    CurVal = 0;
                    btnSearch.Text = "Search";
                    lblSearch.Text = "Search:";
                    lblCurrent.Text = "Current:";
                    SImg();
                    dv = "";
                }
            }
            catch (Exception Ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(Ex.Message);
            }
        }

        public void DisplayRecord(DataSet Ds)
        {
            lblCurrent.Text = "Current: " + CurVal;
            string d = Ds.Tables[0].Rows[CurVal - 1]["M_IND_NO"].ToString();
            txtIndNo.Text = d;
            txtIndNo_Leave(txtIndNo, new EventArgs());
        }

        public void SImg()
        {
            if (btnSearch.Text.ToLower() == "refresh")
            {
                btnSearch.Image = global::CaneDevelopment.Properties.Resources.refresh;
                btnSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            }
            else
            {
                btnSearch.Image = global::CaneDevelopment.Properties.Resources.search;
                btnSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            }
        }
        public void SImgR()
        {
            if (btnSearchChallan.Text.ToLower() == "refresh")
            {
                btnSearchChallan.Image = global::CaneDevelopment.Properties.Resources.refresh;
                btnSearchChallan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            }
            else
            {
                btnSearchChallan.Image = global::CaneDevelopment.Properties.Resources.search;
                btnSearchChallan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            }

        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (DtData != null && DtData.Tables[0].Rows.Count > 0 && TotalRecord > 0)
            {
                CurVal--;
                if (CurVal > 0)
                {
                    DisplayRecord(DtData);
                }
                else
                {
                    CurVal = 1;
                }
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (DtData != null && DtData.Tables[0].Rows.Count > 0 && TotalRecord > 0)
            {
                CurVal++;
                if (CurVal <= TotalRecord)
                {
                    DisplayRecord(DtData);
                }
                else
                {
                    CurVal = TotalRecord;
                }

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SearchChallan();
        }
        DataSet DtChallan = null;
        public void SearchChallan()
        {
            try
            {
                if (btnSearchChallan.Text.ToLower() == "search")
                {
                    this.Cursor = Cursors.WaitCursor;
                    string Query = "select T_challan from VIB_TRUCKDAT where t_tare>0 and CAST(T_date AS DATE)='" + dtpReDate.Value.ToString("dd-MMM-yyyy") + "' order by T_TIME";
                    DataSet DS = OracleDb.get_Dataset(Query, Constr.constr);
                    if (DS != null && DS.Tables[0] != null && DS.Tables[0].Rows.Count > 0)
                    {
                        DtChallan = DS;
                        int count = DS.Tables[0].Rows.Count;
                        TotalRecordR = count;
                        CurValR = 1;
                        DisplayRecordChallan(DS);
                        lblSearchR.Text = "Search: " + count;
                        btnSearchChallan.Text = "Refresh";
                        SImgR();
                    }
                    else
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("Data Not Found");
                    }
                    this.Cursor = Cursors.Default;
                }
                else
                {
                    DtChallan = null;
                    TotalRecordR = 0;
                    CurValR = 0;
                    btnSearchChallan.Text = "Search";
                    lblSearchR.Text = "Search: ";
                    lblCurrentR.Text = "Current: ";
                    SImgR();
                    dv = "";
                }
            }
            catch (Exception Ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(Ex.Message);
            }

        }


        public void DisplayRecordChallan(DataSet Ds)
        {
            lblCurrentR.Text = "Current: " + CurValR;
            string d = Ds.Tables[0].Rows[CurValR - 1]["T_challan"].ToString();
            txtChaNo.Text = d;
            txtChaNo_Leave(txtChaNo, new EventArgs());
        }


        private void button4_Click(object sender, EventArgs e)
        {
            if (DtChallan != null && DtChallan.Tables[0].Rows.Count > 0 && TotalRecordR > 0)
            {
                CurValR--;
                if (CurValR > 0)
                {
                    DisplayRecordChallan(DtChallan);
                }
                else
                {
                    CurValR = 1;

                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (DtChallan != null && DtChallan.Tables[0].Rows.Count > 0 && TotalRecordR > 0)
            {
                CurValR++;
                if (CurValR <= TotalRecordR)
                {
                    DisplayRecordChallan(DtChallan);
                }
                else
                {
                    CurValR = TotalRecordR;
                }
            }
        }

        private void pictureBToken_DoubleClick(object sender, EventArgs e)
        {
            PictureBox p = (PictureBox)sender;
            if (p.Image != null)
            {
                ShowImage(p);
            }
        }
        void ShowImage(PictureBox pbP)
        {
            using (Form form = new Form())
            {
                form.StartPosition = FormStartPosition.CenterScreen;
                form.Size = pbP.Image.Size;
                PictureBox pb = new PictureBox();
                pb.Dock = DockStyle.Fill;
                pb.Image = pbP.Image;
                pb.SizeMode = PictureBoxSizeMode.StretchImage;
                form.Controls.Add(pb);
                form.ShowDialog();
            }
        }
    }
}
