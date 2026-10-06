using NFCcardreader;
using sql_san;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Enquiry
{
    public partial class PurchaseCancel : SForm
    {
        public PurchaseCancel()
        {
            InitializeComponent();
        }
        SmartCard smCard = new SmartCard();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Server.Command cmd = new VibrantLib.Server.Command(); string TokenImag = ""; string GrossImage = ""; string TareImage = "";
        string Code = "";
        string Name = "";
        string Father = "";

        private void WeighmentsEnquiry_Load(object sender, EventArgs e)
        {
            san_form1.start();
            txtIndNo.Focus();

        }
        DataWork dw = new DataWork();
        private void txtIndNo_Leave(object sender, EventArgs e)
        {
            Code = "";
            Name = "";
            Father = "";
            string val = txtIndNo.Text.Trim();
            new sql_san.DoBlank(this);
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
                        Query = @"select M_NUMBER,    M_VILL,  V_NAME,   M_GROW, G_NAME,
                                    G_FATHER,  M_SOC,   M_CENTRE,  c_name ,M_DATE,     M_MODE,  MD_NAME,
                                    M_CATEG, VARGROUP.NAME AS CATEGNAME,
                                    M_VAR,  VR_NAME, M_IND_NO,    M_IND_DT,    M_IND_CN,   M_GROSS,   M_TARE,    M_JOONA,  M_AMOUNT,   M_SMP_AMT,  M_PREMIUM,  M_O_GROSS,  M_O_TARE,  M_O_JOONA,  M_O_AMOUNT,    
                                    M_O_SMPAMT,      M_BRIDG,  M_SHIFT,  M_BAD_CANE,      M_TOK_NO,    M_TOK_OPR,   M_TOK_DT,  M_TOK_TM,    M_GROS_NO,  M_GROS_OPR,    M_GROS_DT,   M_GROS_TM,  M_TARE_OPR,  M_TARE_DT,  M_TARE_TM,    M_TROLLEY,         M_NAME,    M_W_CLERK,  M_STAMP,    M_QUALITY,       M_DRIVER,      M_RP,  M_REPRINT,  M_CARD_NO,      M_GROSS_CATEG,  M_GROSS_BAD_CANE,    M_TOKEN_JOONA,   M_T_DATE_TIME,  M_GR_DATE_TIME,  M_TR_DATE_TIME,
                                    M_T_WB_NO,  M_GR_WB_NO,  M_TR_WB_NO,    M_TR_MAKE,   M_VAR_C_CODE,  M_KACHA_NO,  M_FACT_VEH_NO,   M_FIMG,  
                                    M_BIMG,M_GR_FIMG,M_GR_BIMG, M_TK_FIMG,M_TK_BIMG,
                                    CropCondition.NAME AS CONDITIONNAME,
                                    Cane_type.CANE_TYPE_NAME AS RPNAME,
(m_gross-m_tare-m_joona)M_finalwt,vr_name,
Format(M_GR_DATE_TIME, 'dd-MM-yyyy HH:mm')GROSSTM,
                                    Format(M_TR_DATE_TIME, 'dd-MM-yyyy HH:mm')TARETM,
                                    Format(M_T_DATE_TIME, 'dd-MM-yyyy HH:mm')TOKEN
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


                        dt = OracleDb.get_Table(Query, Constr.constr);
                        if (dt.Rows.Count > 0)
                        {
                            txtVillCode.Text = dt.Rows[0]["M_VILL"].ToString();
                            txtVillName.Text = dt.Rows[0]["v_name"].ToString();
                            //txtGrowerCode.Text = dt.Rows[0]["M_GROW"].ToString();
                            //txtGrowerName.Text = dt.Rows[0]["G_NAME"].ToString();
                            //txtSoHo.Text = dt.Rows[0]["G_FATHER"].ToString();
                            Code = dt.Rows[0]["M_GROW"].ToString();
                            Name = dt.Rows[0]["G_NAME"].ToString();
                            Father = dt.Rows[0]["G_FATHER"].ToString();
                            txtModeOfSupp.Text = dt.Rows[0]["M_MODE"].ToString();
                            txtSuppName.Text = dt.Rows[0]["MD_NAME"].ToString();
                            txtVarietyCode.Text = dt.Rows[0]["M_VAR"].ToString();
                            txtVarietyName.Text = dt.Rows[0]["vr_name"].ToString();
                            CmbCaneCategory.Text = dt.Rows[0]["CATEGNAME"].ToString();
                            txtBillNo.Text = dt.Rows[0]["M_CARD_NO"].ToString();
                            txtHologramNo.Text = dt.Rows[0]["M_KACHA_NO"].ToString();
                            txtTrollyNo.Text = dt.Rows[0]["M_TROLLEY"].ToString();
                            txtTokenNo.Text = dt.Rows[0]["M_TOK_NO"].ToString();
                            txtCenterCode.Text = dt.Rows[0]["M_CENTRE"].ToString();
                            txtCenterName.Text = dt.Rows[0]["C_NAME"].ToString();
                            CmbCaneQuality.Text = dt.Rows[0]["CONDITIONNAME"].ToString();
                            txtPlantID.Text = dt.Rows[0]["M_RP"].ToString();
                            txtPlantName.Text = dt.Rows[0]["RPNAME"].ToString();
                            txtTokenNo.Text = dt.Rows[0]["M_TOK_NO"].ToString();
                            panel9.Visible = true;
                            lblWt.Text = dt.Rows[0]["M_TARE"].ToString();
                            lblWt.ForeColor = Color.Red;
                            txtGGrossWt.Visible = true;
                            txtGGrossWt.Text = dt.Rows[0]["M_GROSS"].ToString();
                            txtJoonaWt.Visible = true;
                            txtJoonaWt.Text = dt.Rows[0]["M_JOONA"].ToString();
                            txtNetWt.Visible = true;
                            txtNetWt.Text = dt.Rows[0]["M_finalwt"].ToString();
                            txtGrossSlipNo.Visible = true;
                            txtGrossSlipNo.Text = dt.Rows[0]["M_GROS_NO"].ToString();
                            txtMillPurNo.Visible = true;
                            txtMillPurNo.Text = dt.Rows[0]["M_NUMBER"].ToString();
                            txtTokenTime.Text = dt.Rows[0]["TOKEN"].ToString();
                            txtGrossTime.Text = dt.Rows[0]["GROSSTM"].ToString();
                            txtTareTime.Text = dt.Rows[0]["TARETM"].ToString();
                            lblGrWt.Visible = true;
                            lblJoonaWt.Visible = true;
                            lblNetWt.Visible = true;
                            lblGrossSlip.Visible = true;
                            lblMillPurNo.Visible = true;
                            lblGrossTime.Visible = true;
                            txtGrossTime.Visible = true;
                            lbltaretime.Visible = true;
                            txtTareTime.Visible = true;
                            txtGrossTime.Visible = true;
                            information_panel1.head_text = "Tare Weight";
                            btnCancel.Text = "Tare Cancel";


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
,GR_INDDT
      , FORMAT(GR_DATE_TIME, 'dd-MM-yyyy HH:mm')GROSSTM
, FORMAT(GR_T_DATE_TIME, 'dd-MM-yyyy HH:mm')TOKENTM
,GR_DATE_TIME
,ISNULL(G_STATE, 0)G_STATE
,ISNULL(C_JOONA, 0)C_JOONA
,G_SOC_CD
,GR_CN_CD
,C_NAME
,GR_INDDT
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

                        txtVillCode.Text = dt.Rows[0]["GR_VILL"].ToString();
                        txtVillName.Text = dt.Rows[0]["V_NAME"].ToString();
                        //txtGrowerCode.Text = dt.Rows[0]["GR_GROWR"].ToString();
                        //txtGrowerName.Text = dt.Rows[0]["G_NAME"].ToString();
                        //txtSoHo.Text = dt.Rows[0]["G_FATHER"].ToString();
                        Code = dt.Rows[0]["GR_GROWR"].ToString();
                        Name = dt.Rows[0]["G_NAME"].ToString();
                        Father = dt.Rows[0]["G_FATHER"].ToString();
                        txtModeOfSupp.Text = dt.Rows[0]["GR_MODE"].ToString();
                        txtSuppName.Text = dt.Rows[0]["MD_NAME"].ToString();
                        txtVarietyCode.Text = dt.Rows[0]["GR_VAR"].ToString();
                        txtVarietyName.Text = dt.Rows[0]["vr_name"].ToString();
                        CmbCaneCategory.Text = dt.Rows[0]["CATEGNAME"].ToString();
                        txtBillNo.Text = dt.Rows[0]["GR_CARD_NO"].ToString();
                        txtHologramNo.Text = dt.Rows[0]["gr_KACHA_NO"].ToString();
                        txtTrollyNo.Text = dt.Rows[0]["gr_TROLLEY"].ToString();
                        txtTokenNo.Text = dt.Rows[0]["gr_TOKen"].ToString();
                        txtCenterCode.Text = dt.Rows[0]["GR_CN_CD"].ToString();
                        txtCenterName.Text = dt.Rows[0]["C_NAME"].ToString();
                        CmbCaneQuality.Text = dt.Rows[0]["CONDITIONNAME"].ToString();
                        txtPlantID.Text = dt.Rows[0]["gr_RP"].ToString();
                        txtPlantName.Text = dt.Rows[0]["RPNAME"].ToString();
                        txtTokenTime.Text = dt.Rows[0]["TOKENTM"].ToString();
                        txtGrossTime.Text = dt.Rows[0]["GROSSTM"].ToString();
                        txtTokenNo.Text = dt.Rows[0]["gr_token"].ToString();
                        txtGrossSlipNo.Text = dt.Rows[0]["GR_NO"].ToString();
                        lblGrossTime.Visible = true;
                        txtGrossTime.Visible = true;
                        panel9.Visible = true;
                        lblWt.Text = dt.Rows[0]["gr_qty"].ToString();
                        txtGGrossWt.Visible = false;
                        txtJoonaWt.Visible = false;
                        txtNetWt.Visible = false;
                        txtGrossSlipNo.Visible = true;
                        txtMillPurNo.Visible = false;
                        lblGrWt.Visible = false;
                        lblJoonaWt.Visible = false;
                        lblNetWt.Visible = false;
                        lblGrossSlip.Visible = true;
                        lblMillPurNo.Visible = false;
                        lbltaretime.Visible = false;
                        txtTareTime.Visible = false;
                        information_panel1.head_text = "Gross Weight";
                        btnCancel.Text = "Gross Cancel";


                    }
                }
                #endregion

                #region Token Data
                else if (int.Parse(OracleDb.get_String("Select count(TK_INDNO) from VIB_Token where TK_INDNO= " + txtIndNo.Text.Trim() + "", Constr.constr)) > 0)
                {
                    string GQuery = @" SELECT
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
,c_name,tk_inddt
,Format(tk_date_time, 'dd-MM-yyyy HH:mm')TOKENTIME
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

                        txtVillCode.Text = dt.Rows[0]["TK_VILL"].ToString();
                        txtVillName.Text = dt.Rows[0]["V_NAME"].ToString();
                        //txtGrowerCode.Text = dt.Rows[0]["TK_GROWER"].ToString();
                        //txtGrowerName.Text = dt.Rows[0]["G_NAME"].ToString();
                        //txtSoHo.Text = dt.Rows[0]["G_FATHER"].ToString();
                        Code = dt.Rows[0]["TK_GROWER"].ToString();
                        Name = dt.Rows[0]["G_NAME"].ToString();
                        Father = dt.Rows[0]["G_FATHER"].ToString();
                        txtModeOfSupp.Text = dt.Rows[0]["TK_MODE"].ToString();
                        txtSuppName.Text = dt.Rows[0]["MD_NAME"].ToString();
                        txtVarietyCode.Text = dt.Rows[0]["TK_VAR"].ToString();
                        txtVarietyName.Text = dt.Rows[0]["vr_name"].ToString();
                        CmbCaneCategory.Text = dt.Rows[0]["CATEGNAME"].ToString();
                        txtBillNo.Text = dt.Rows[0]["TK_CARD_NO"].ToString();
                        txtHologramNo.Text = dt.Rows[0]["TK_KACHA_NO"].ToString();
                        txtTrollyNo.Text = dt.Rows[0]["TK_TROLLEY"].ToString();
                        txtTokenNo.Text = dt.Rows[0]["TK_NO"].ToString();
                        txtCenterCode.Text = dt.Rows[0]["TK_CN_CD"].ToString();
                        txtCenterName.Text = dt.Rows[0]["C_NAME"].ToString();
                        CmbCaneQuality.Text = dt.Rows[0]["CONDITIONNAME"].ToString();
                        txtPlantID.Text = dt.Rows[0]["TK_RP"].ToString();
                        txtPlantName.Text = dt.Rows[0]["RPNAME"].ToString();
                        dtpD.Value = Convert.ToDateTime(dt.Rows[0]["tk_inddt"].ToString());
                        txtTokenTime.Text = dt.Rows[0]["TOKENTIME"].ToString();
                        lblGrossTime.Visible = false;
                        txtGrossTime.Visible = false;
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
                        lbltaretime.Visible = false;
                        txtTareTime.Visible = false;
                        btnCancel.Text = "Token Cancel";
                    }
                }
                else
                {
                    btnCancel.Text = "Token Cancel";
                    MessageBox.Show("Invalid Indent No");
                    txtIndNo.Text = "";
                    txtIndNo.Focus();
                }
                #endregion


            }
        }

        private void txtGrowerCode_TextChanged(object sender, EventArgs e)
        {
            txtGrowerName.Text = "";
            txtSoHo.Text = "";
        }

        private void txtGrowerCode_Leave(object sender, EventArgs e)
        {
            txtGrowerName.Text = "";
            txtSoHo.Text = "";

            if (txtGrowerCode.Text.Trim().Length == 0)
            {
                return;
            }
            if (txtGrowerCode.Text.Trim() != Code)
            {
                MessageBox.Show("Grower Code Not Match");
                txtGrowerCode.Focus();
                return;
            }
            txtGrowerName.Text = Name;
            txtSoHo.Text = Father;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtCenterCode.Text == "")
            {
                errorProvider1.SetError(txtCenterCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtCenterName.Text == "")
            {
                errorProvider1.SetError(txtCenterName, "Cannot Be Blank");
                isvalidate = false;
            }

            if (txtIndNo.Text == "")
            {
                errorProvider1.SetError(txtIndNo, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtVillCode.Text == "")
            {
                errorProvider1.SetError(txtVillCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtVillName.Text == "")
            {
                errorProvider1.SetError(txtVillName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtGrowerCode.Text == "")
            {
                errorProvider1.SetError(txtGrowerCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtGrowerName.Text == "")
            {
                errorProvider1.SetError(txtGrowerName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtModeOfSupp.Text == "")
            {
                errorProvider1.SetError(txtModeOfSupp, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtSuppName.Text == "")
            {
                errorProvider1.SetError(txtSuppName, "Cannot Be Blank");
                isvalidate = false;
            }

            if (GWControl.FACTORY_CODE != 50)
            {
                if (txtVarietyCode.Text == "")
                {
                    errorProvider1.SetError(txtVarietyCode, "Cannot Be Blank");
                    isvalidate = false;
                }
                if (txtVarietyName.Text == "")
                {
                    errorProvider1.SetError(txtVarietyName, "Cannot Be Blank");
                    isvalidate = false;
                }
            }

            return isvalidate;
        }

        public string CalcelProc(string tokenno, string wmnt_type, string trans_type, string GrossSlipNo,string cardno,string indentno,string Challan)
        {
            try
            {
                cardno = cardno.Length == 0 ? " " : cardno;
                using (SqlConnection con = new SqlConnection(Constr.constr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "GW_CANCEL";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.Parameters.Add(new SqlParameter("tokenno", tokenno));
                    cmd.Parameters.Add(new SqlParameter("wmnt_type", wmnt_type));
                    cmd.Parameters.Add(new SqlParameter("trans_type", trans_type));
                    cmd.Parameters.Add(new SqlParameter("cuser", Constr.currentuser));
                    //SqlParameter spDate = new SqlParameter("CDate", Constr.currentuser);
                    //spDate.DbType = DbType.DateTime;
                    //cmd.Parameters.Add(spDate);
                    cmd.Parameters.Add(new SqlParameter("GrossSlipNo", GrossSlipNo));
                    cmd.Parameters.Add(new SqlParameter("cardno", cardno));
                    cmd.Parameters.Add(new SqlParameter("indentno", indentno));
                    cmd.Parameters.Add(new SqlParameter("Challan", Challan));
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
                        VibrantLib.Classes.oracle.OracleDb.LogQuery("Cancel Tran", "GW_CANCEL", sb.ToString());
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
                MessageBox.Show(ex.Message);
            }
            return "";
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                string CancelTran = btnCancel.Text.Trim();
                if (CancelTran.ToLower().Trim() == "token cancel")
                {
                    if (MessageBox.Show("Do You Want Cancel Token ?", "Token Cancel Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        //string Query = "delete from VIB_token where tk_no=" + txtTokenNo.Text + " and tk_grower=" + txtGrowerCode.Text+"  ";
                        //OracleDb.ExecuteNonQuery(Query, Constr.constr);
                        //Query = " update CARDNUMBER set SC_CRD_RUN_STATUS=0 where SC_NUMBER="+ txtBillNo.Text + "";
                        //OracleDb.ExecuteNonQuery(Query, Constr.constr);
                        //Query = " update VIB_issued set is_status=0 where  is_no="+txtIndNo.Text+"";
                        //OracleDb.ExecuteNonQuery(Query, Constr.constr);
                        //MessageBox.Show("Token Cancelled");
                        string Msg = CalcelProc(txtTokenNo.Text, "1", "1", "0",txtBillNo.Text,txtIndNo.Text,"0");
                        MessageBox.Show(Msg);
                        new sql_san.DoBlank(this);
                        lblWt.Text = "";
                        txtIndNo.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Transaction Abort");
                        return;
                    }
                }
                else if (CancelTran.ToLower().Trim() == "gross cancel")
                {
                    if (MessageBox.Show("Do You Want Cancel Gross ?", "Gross Cancel Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {                        
                        string Msg = CalcelProc(txtTokenNo.Text, "1", "2", txtGrossSlipNo.Text, txtBillNo.Text, txtIndNo.Text, "0");
                        MessageBox.Show(Msg);
                        new sql_san.DoBlank(this);
                        lblWt.Text = "";
                        txtIndNo.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Transaction Abort");
                        return;
                    }
                }
                else if (CancelTran.ToLower().Trim() == "tare cancel")
                {
                    if (MessageBox.Show("Do You Want Cancel Tare ?", "Tare Cancel Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        string Msg = CalcelProc(txtTokenNo.Text, "1", "3", txtGrossSlipNo.Text, txtBillNo.Text, txtIndNo.Text, "0");
                        MessageBox.Show(Msg);
                        new sql_san.DoBlank(this);
                        lblWt.Text = "";
                        txtIndNo.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Transaction Abort");
                        return;
                    }
                }
            }
        }
    }
}
