using NFCcardreader;
using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Weighment
{
    public partial class PurchaseReprint : SForm
    {
        #region Object Creation
        VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        SmartCard smCard = new SmartCard();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        #endregion

        string Code = "";
        string Name = "";
        string Father = "";



        #region Main Code
        private void PurchaseTokenCaneWeighment_Load(object sender, EventArgs e)
        {
            san_form1.start();
            if (GWControl.MANUAL_WEIGHTMENT == 1)
            {
                btn_cardpunch.Visible = false;
            }
            if (GWControl.TARE_PRE_PRINTED_SLIP == 1 && GWControl.FACTORY_CODE!=50)
            {
                lblSlipNo.Visible = true;
                txtSlipno.Visible = true;
            }
            else
            {
                lblSlipNo.Visible = false;
                txtSlipno.Visible = false;
            }
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                try
                {
                    if (MessageBox.Show("Do You Want Reprint ?", "Reprint Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        GWControl.SetData(113);
                        if (GWControl.ALLOW_PURCHASE_TKENNO_REPRINT.ToString() == txtTokenNo.Text.Trim())
                        {
                            if (GWControl.TARE_PRE_PRINTED_SLIP == 1 && GWControl.FACTORY_CODE!=50)
                            {
                                string SqlQuery = "";
                                if (GWControl.FACTORY_CODE == 53)
                                {
                                    SqlQuery = "SELECT STATUS,ST_NO from STAT_CONTROL_GATE WHERE ST_NO='" + txtSlipno.Text + "' AND ST_MODE IN(SELECT MD_GROUP FROM VIB_MODES WHERE MD_CODE='" + txtModeOfSupp.Text + "')";
                                }
                                else
                                {
                                    SqlQuery = "SELECT STATUS,ST_NO from VIB_STAT_CONTROL WHERE ST_NO='" + txtSlipno.Text + "'";
                                }
                                DataRow dr = OracleDb.get_DataRow(SqlQuery, Constr.constr);
                                if (dr != null)
                                {
                                    if (dr["STATUS"].ToString().ToUpper() == "Y")
                                    {
                                        MessageBox.Show("THIS SLIP ALREADEY IN USED");
                                        return;
                                    }
                                    else if (dr["STATUS"].ToString().ToUpper() == "C")
                                    {
                                        MessageBox.Show("THIS SLIP ALREADEY CANCEL");
                                        return;
                                    }
                                    else if (dr["STATUS"].ToString().ToUpper().Length > 0)
                                    {
                                        MessageBox.Show("INVALID STATUS FOUND IN THIS SLIP NO");
                                        return;
                                    }
                                    SqlQuery = "select M_STATNO from VIB_MILL_PUR  WHERE M_NUMBER=" + txtMillPurNo.Text.Trim();
                                    string Lastst = OracleDb.get_String(SqlQuery, Constr.constr);
                                    if (GWControl.FACTORY_CODE == 53)
                                    {
                                        SqlQuery = "update STAT_CONTROL_GATE set STATUS='C' where ST_NO='" + Lastst + "'";
                                        OracleDb.ExecuteNonQuery(SqlQuery, Constr.constr);
                                        SqlQuery = "update STAT_CONTROL_GATE set STATUS='Y' where ST_NO='" + txtSlipno.Text + "'";
                                        OracleDb.ExecuteNonQuery(SqlQuery, Constr.constr);
                                    }
                                    else
                                    {
                                        SqlQuery = "update VIB_STAT_CONTROL set STATUS='C' where ST_NO='" + Lastst + "'";
                                        OracleDb.ExecuteNonQuery(SqlQuery, Constr.constr);
                                        SqlQuery = "update VIB_STAT_CONTROL set STATUS='Y' where ST_NO='" + txtSlipno.Text + "'";
                                        OracleDb.ExecuteNonQuery(SqlQuery, Constr.constr);
                                    }

                                }
                                else
                                {
                                    MessageBox.Show("SLIP NO NOT FOUND");
                                    return;
                                }
                            }
                            string Query = "";
                            if (GWControl.TARE_PRE_PRINTED_SLIP == 1)
                            {
                                Query = "UPDATE  VIB_MILL_PUR SET M_REPRINT=ISNULL(M_REPRINT,0)+1,M_STATNO='" + txtSlipno.Text + "' WHERE M_NUMBER=" + txtMillPurNo.Text.Trim();
                            }
                            else
                            {
                                Query = "UPDATE  VIB_MILL_PUR SET M_REPRINT=ISNULL(M_REPRINT,0)+1 WHERE M_NUMBER=" + txtMillPurNo.Text.Trim();
                            }
                            OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            GWControl.ResetValue("113", "0", GWControl.ALLOW_PURCHASE_TKENNO_REPRINT);
                            Query = "SELECT * FROM VIEW_MILLPUR_PRINT where m_number=" + txtMillPurNo.Text.Trim();
                            DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                            if (PurchyData != null && PurchyData.Rows.Count == 0)
                            {
                                MessageBox.Show("Data Not Found");
                                return;
                            }
                            GWControl Ctrl = new GWControl();
                            Ctrl.GetPurchyData(3, PurchyData);
                            AllReset();
                            txtIndent.Text = "";
                            txtIndent.Focus();
                        }
                        else
                        {
                            MessageBox.Show("Please Contact Your Administrator");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Canceled");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }
        #endregion

        #region Besic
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

            if (txtIndent.Text == "")
            {
                errorProvider1.SetError(txtIndent, "Cannot Be Blank");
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
            if (GWControl.TARE_PRE_PRINTED_SLIP == 1&& GWControl.FACTORY_CODE != 50)
            {
                if (txtSlipno.Text == "")
                {
                    errorProvider1.SetError(txtSlipno, "Cannot Be Blank");
                    isvalidate = false;
                }
            }
            return isvalidate;
        }

        public void AllReset()
        {
            txtVillCode.Text = "";
            txtVillName.Text = "";
            txtGrowerCode.Text = "";
            txtGrowerName.Text = "";
            txtSoHo.Text = "";
            txtModeOfSupp.Text = "";
            txtSuppName.Text = "";
            txtVarietyCode.Text = "";
            txtVarietyName.Text = "";
            txtCategory.Text = "";
            txtCardNo.Text = "";
            txtManualTokenNo.Text = "";
            txtTrollyNo.Text = "";
            txtTokenNo.Text = "";

            txtCenterCode.Text = "";
            txtCenterName.Text = "";

            txtPlantID.Text = "";
            txtPlantName.Text = "";
            txtQuality.Text = "";

            txtTokenNo.Text = "";
            txtTareWt.Text = "";
            txtGrossWt.Text = "";
            txtJoonaWt.Text = "";
            txtFinalWt.Text = "";
            txtDriverName.Text = "";
            txtGrossSlipNo.Text = "";
            txtMillPurNo.Text = "";
            txtVarietyCheckerCode.Text = "";
            txtVarietyCheckerName.Text = "";
            txtTrolleyMake.Text = "";
            txtFactoryVehcleNo.Text = "";
            txtPurchyAmount.Text = "";
            txtTokenTime.Text = "";
            txtGrossTime.Text = "";
            txtTareTime.Text = "";
        }


        public PurchaseReprint()
        {
            InitializeComponent();
        }

        private void txtIndent_Leave(object sender, EventArgs e)
        {
            AllReset();
            Code = "";
            Name = "";
            Father = "";
            if (txtIndent.Text.Trim().Length == 0)
            {
                return;
            }
            string Query = @" select M_NUMBER,    M_VILL,  V_NAME,   M_GROW, G_NAME,
                                    G_FATHER,  M_SOC,   M_CENTRE,  c_name ,M_DATE,     M_MODE,  MD_NAME,
                                    M_CATEG, VARGROUP.NAME AS CATEGNAME,
                                    M_VAR,  VR_NAME, M_IND_NO,    M_IND_DT,    M_IND_CN,   M_GROSS,   M_TARE,    M_JOONA,  M_AMOUNT,   M_SMP_AMT,  M_PREMIUM,  M_O_GROSS,  M_O_TARE,  M_O_JOONA,  M_O_AMOUNT,     
                                    M_O_SMPAMT,       M_BRIDG,  M_SHIFT,  M_BAD_CANE,     M_TOK_NO,    M_TOK_OPR,   M_TOK_DT,  M_TOK_TM,    M_GROS_NO,  M_GROS_OPR,    M_GROS_DT,   M_GROS_TM,  M_TARE_OPR,  M_TARE_DT,  M_TARE_TM,    M_TROLLEY,        M_NAME,    M_W_CLERK,  M_STAMP,    M_QUALITY,      M_DRIVER,      M_RP,  M_REPRINT,  M_CARD_NO,      M_GROSS_CATEG,  M_GROSS_BAD_CANE,    M_TOKEN_JOONA,   M_T_DATE_TIME,  M_GR_DATE_TIME,  M_TR_DATE_TIME, 
                                    M_T_WB_NO,  M_GR_WB_NO,  M_TR_WB_NO,    M_TR_MAKE,   M_VAR_C_CODE,  M_KACHA_NO,  M_FACT_VEH_NO,   M_FIMG,  
                                    M_BIMG,M_GR_FIMG,M_GR_BIMG, M_TK_FIMG,M_TK_BIMG,
                                    CropCondition.NAME AS CONDITIONNAME,
                                    Cane_type.CANE_TYPE_NAME AS RPNAME,
                                    (m_gross-m_tare-m_joona)M_finalwt,vr_name,CL_NAME,M_TR_MAKE,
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
                                    where M_ind_no= '" + txtIndent.Text.Trim() + "'";
            DataTable dt = OracleDb.get_Table(Query, Constr.constr);
            if (dt.Rows.Count > 0)
            {
                txtIndent.Text = dt.Rows[0]["M_IND_NO"].ToString();
                txtVillCode.Text = dt.Rows[0]["M_VILL"].ToString();
                txtVillName.Text = dt.Rows[0]["v_name"].ToString();

                Code = dt.Rows[0]["M_GROW"].ToString();
                Name = dt.Rows[0]["G_NAME"].ToString();
                Father = dt.Rows[0]["G_FATHER"].ToString();
                txtModeOfSupp.Text = dt.Rows[0]["M_MODE"].ToString();
                txtSuppName.Text = dt.Rows[0]["MD_NAME"].ToString();
                txtVarietyCode.Text = dt.Rows[0]["M_VAR"].ToString();
                txtVarietyName.Text = dt.Rows[0]["vr_name"].ToString();
                txtCategory.Text = dt.Rows[0]["CATEGNAME"].ToString();
                txtCardNo.Text = dt.Rows[0]["M_CARD_NO"].ToString();
                txtManualTokenNo.Text = dt.Rows[0]["M_KACHA_NO"].ToString();
                txtTrollyNo.Text = dt.Rows[0]["M_TROLLEY"].ToString();
                txtTokenNo.Text = dt.Rows[0]["M_TOK_NO"].ToString();
                txtCenterCode.Text = dt.Rows[0]["M_CENTRE"].ToString();
                txtCenterName.Text = dt.Rows[0]["C_NAME"].ToString();
                txtPlantID.Text = dt.Rows[0]["M_RP"].ToString();
                txtPlantName.Text = dt.Rows[0]["RPNAME"].ToString();
                txtQuality.Text = dt.Rows[0]["CONDITIONNAME"].ToString();
                txtTokenNo.Text = dt.Rows[0]["M_TOK_NO"].ToString();
                txtTareWt.Text = dt.Rows[0]["M_TARE"].ToString();
                txtGrossWt.Text = dt.Rows[0]["M_GROSS"].ToString();
                txtJoonaWt.Text = dt.Rows[0]["M_JOONA"].ToString();
                txtFinalWt.Text = dt.Rows[0]["M_finalwt"].ToString();
                txtDriverName.Text = dt.Rows[0]["M_DRIVER"].ToString();
                txtGrossSlipNo.Text = dt.Rows[0]["M_GROS_NO"].ToString();
                txtMillPurNo.Text = dt.Rows[0]["M_NUMBER"].ToString();
                dtpD.Value = Convert.ToDateTime(dt.Rows[0]["M_IND_DT"].ToString());
                txtVarietyCheckerCode.Text = dt.Rows[0]["m_VAR_C_CODE"].ToString();
                txtVarietyCheckerName.Text = dt.Rows[0]["CL_NAME"].ToString();
                txtTrolleyMake.Text = dt.Rows[0]["M_TR_MAKE"].ToString();
                txtFactoryVehcleNo.Text = dt.Rows[0]["M_FACT_VEH_NO"].ToString();
                txtPurchyAmount.Text = dt.Rows[0]["M_AMOUNT"].ToString();
                txtTokenTime.Text = dt.Rows[0]["TOKEN"].ToString();
                txtGrossTime.Text = dt.Rows[0]["GROSSTM"].ToString();
                txtTareTime.Text = dt.Rows[0]["TARETM"].ToString();
            }
            else
            {
                MessageBox.Show("NO DATA FOUND IN TARE FOR INDENT NO " + txtIndent.Text.Trim());
                return;
            }

        }



        #endregion

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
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

        private void printtest_Click(object sender, EventArgs e)
        {
            if (txtTokenRep.Text.Trim().Length > 0)
            {
                string Query = "SELECT * FROM VIEW_TOKEN_PRINT where tk_no=" + txtTokenRep.Text.Trim();
                DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                if (PurchyData != null && PurchyData.Rows.Count == 0)
                {
                    MessageBox.Show("Data Not Found");
                    return;
                }
                GWControl Ctrl = new GWControl();
                Ctrl.GetPurchyData(1, PurchyData);
            }
        }

        private void btnGross_Click(object sender, EventArgs e)
        {
            if (textBox2.Text.Trim().Length > 0)
            {                
                    string Query = "SELECT * FROM VIEW_GROSS_PRINT where gr_no=" + textBox2.Text.Trim();
                    DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                    if (PurchyData != null && PurchyData.Rows.Count == 0)
                    {
                        MessageBox.Show("Data Not Found");
                        return;
                    }
                    GWControl Ctrl = new GWControl();
                    Ctrl.GetPurchyData(2, PurchyData);                                
            }
        }

        private void btn_cardpunch_Click(object sender, EventArgs e)
        {
            CardRead();
        }

        void CardRead()
        {
            bool IsConnected = false;
            string cardnumber = smCard.getCardNumber(out IsConnected);
            if (cardnumber.Length > 1)
            {
                string _CardNo = AssCardNo.GetCardNo(cardnumber);
                int _CardStatus = Token.CheckCardStatus(cardnumber);
                if (_CardNo == null || _CardNo == "")
                {
                    MessageBox.Show("INVALID CARD");
                    txtIndent.Text = "";
                    txtIndent_Leave(txtIndent, new EventArgs());
                    return;
                }
                if (_CardStatus != 0)
                {
                    MessageBox.Show("CARD ALREADY ISSUED (CARD STATUS IS " + _CardStatus + ")");
                    txtIndent.Text = "";
                    txtIndent_Leave(txtIndent, new EventArgs());
                    return;
                }
                else if (_CardStatus == 0)
                {
                    string indentNo = OracleDb.get_String(" SELECT TOP(1) M_IND_NO  FROM VIB_MILL_PUR WHERE M_CARD_NO='" + _CardNo + "' ORDER BY M_TR_DATE_TIME DESC", Constr.constr);
                    if (indentNo != null && indentNo != "")
                    {
                        txtIndent.Text = indentNo;
                        txtIndent_Leave(txtIndent, new EventArgs());
                        txtGrowerCode.Text = Code;
                        txtGrowerCode_Leave(txtGrowerCode.Text, new EventArgs());
                    }
                    else
                    {
                        MessageBox.Show("DATA NOT FOUND IN MILL_PUR");
                        txtIndent.Text = "";
                        txtIndent_Leave(txtIndent, new EventArgs());
                    }

                }


            }
            else
            {
                MessageBox.Show("PLEASE PUT CARD ON CARD READER");
                txtIndent.Text = "";
                txtIndent_Leave(txtIndent, new EventArgs());
            }
        }

        private void savebtn1_Click(object sender, EventArgs e)
        {
            if (txtOverWeightNo.Text.Trim().Length > 0)
            {
                if (GWControl.FACTORY_CODE == 50)
                {
                    string Query = "SELECT * from VIEW_EXITGATEPASS_PRINT WHERE EX_GATEPASS='" + txtOverWeightNo.Text + "'";
                    DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                    if (PurchyData != null && PurchyData.Rows.Count == 0)
                    {
                        MessageBox.Show("Data Not Found");
                        return;
                    }
                    GWControl Ctrl = new GWControl();
                    Ctrl.GetPurchyData(7, PurchyData);
                }
            }
        }
    }
}
