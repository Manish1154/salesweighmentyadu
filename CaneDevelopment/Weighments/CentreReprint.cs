using NFCcardreader;
using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Weighment
{
    public partial class CentreReprint : SForm
    {
        #region Object Creation
        VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        SmartCard smCard = new SmartCard();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        #endregion

        string Code = "";
        string CName = "";
        string Challan = "";

        #region Main Code
        private void PurchaseTokenCaneWeighment_Load(object sender, EventArgs e)
        {
            san_form1.start();
            
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                try
                {
                    if (MessageBox.Show("Do You Want Process ?", "Process Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        GWControl.SetData(265);
                        if (GWControl.ALLOW_CENTRE_TKENNO_REPRINT.ToString() == txtTokenNo.Text.Trim() )
                        {
                            string Query = "UPDATE  VIB_TRUCKDAT SET T_REPRINT=ISNULL(T_REPRINT,0)+1 WHERE T_GETPASS=" + txtGatePassNO.Text.Trim();
                            OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            GWControl.ResetValue("265", "0", GWControl.ALLOW_CENTRE_TKENNO_REPRINT);
                            Query = "SELECT * FROM VIEW_TRUCK_PRINT where t_gatepass=" + txtGatePassNO.Text;
                            DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                            if (PurchyData != null && PurchyData.Rows.Count == 0)
                            {
                                MessageBox.Show("Data Not Found");
                                return;
                            }
                            GWControl Ctrl = new GWControl();
                            Ctrl.GetPurchyData(6, PurchyData);                            
                            AllReset();
                            txtGatePassNO.Text = "";
                            txtGatePassNO.Focus();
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
            if (txtChaNo.Text == "")
            {
                errorProvider1.SetError(txtChaNo, "Cannot Be Blank");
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
            return isvalidate;
        }

        public void AllReset()
        {
            txtTruckNo.Text = "";
            txtModeOfSupp.Text = "";
            txtSuppName.Text = "";
            txtCenterName.Text = "";
            txtTransName.Text = "";
            txtCenterCode.Text = "";
            txtCenterName.Text = "";
            txtLoaderCode.Text = "";
            txtLoaderName.Text = "";
            txtDriverName.Text = "";
            txtTokenNo.Text = "";
            dtpArrivalDate.Value = new DateTime(2001, 1, 1);
            dtpDispatchDate.Value = new DateTime(2001, 1, 1);
            txtDepTime.Text = "";
            txtArrivalTime.Text = "";
            cbNillTrip.SelectedIndex = 0;
            cbPlotNill.SelectedIndex = 0;
            txtCenterBalance.Text = "";
            txtManualTokenNo.Text = "";
            txtBindingFlag.Text = "";
            txtGrossWT.Text = "0.00";
            txtJoona.Text = "0.00";
            txtNetWeight.Text = "0.00";
            txtTareWt.Text = "0.00";
            txtGrossTime.Text = "";
            txtTareTime.Text = "";            
            txtChaNo.Text = "";
            txtCenterCode.Text = "";
            txtTransCode.Text = "";
            txtCenterClerk.Text = "";
            txtClerkName.Text = "";
            txtCardNo.Text = "";
            txtTokenTime.Text = "";
        }     

        public CentreReprint()
        {
            InitializeComponent();
        }
        #endregion

        private void txtGatePassNO_Leave(object sender, EventArgs e)
        {
            AllReset();
            Code = "";
            CName = "";
           
            if (txtGatePassNO.Text.Trim().Length == 0)
            {              
                return;
            }
            string Query = 
                @"Select T_GETPASS, T_TRUCK,      T_G_DATE,  T_CHALLAN,   T_CATEG,   T_A_CNDT,   T_A_CNT,   T_D_CNDT,  T_D_CNT,  
                              T_GROSS,  T_TP_CD,   T_LD_CD,  T_NILL,    T_99BAL,     T_CENTRE,  C_NAME,     T_CCLERK,      T_MODE,   T_TOKEN, 
                              T_DRIVER,   T_PLOTNILL,  T_TOKEN_JOONA,  
                              T_GR_DATE_TIME,       T_FACT_VEH_NO,   T_KACHA_NO,
                              MD_CODE,MD_NAME, cl_name,T.TP_NAME AS TNAME,l.LD_NAME AS LNAME
                              ,ISNULL(MD_WEIGHT, 0) AS StSUPWT
                              , ISNULL(MD_MIN_TARE, 0) AS md_min_tr
                              , ISNULL(MD_MAX_TARE_LIMIT, 0) AS md_max_tr,
                              Format(T_GR_DATE_TIME, 'dd-MM-yyyy HH:mm')GROSSTM
                              ,Format(T_TT_DATE_TIME, 'dd-MM-yyyy HH:mm')TokenTM
                              ,T_FIMG ,  T_BIMG,C_JOONA,VIB_TRUCKS.TR_TARE AS STTARE,T_TARE,T_JOONA,ROUND((T_GROSS-T_TARE-T_JOONA),2)NET,
                              Format(T_TR_DATE_TIME, 'dd-MM-yyyy HH:mm')TARETM,t_shift,T_CARD_NO
                              from VIB_TRUCKDAT
                              left outer join VIB_TRANS t on t.tp_code = T_TP_CD
                              left outer join VIB_LOADER l on l.LD_code = T_LD_CD
                              left outer join VIB_TRUCKS on T_TRUCK = TR_NO
                              left outer join VIB_MODES on T_MODE = MD_CODE
                              left outer join VIB_CENTRE_CLERK on cl_code = T_CCLERK
                              left outer join VIB_Centre on c_code = T_CENTRE
                              where T_GETPASS = '" + txtGatePassNO.Text + "'";
            DataTable dt = OracleDb.get_Table(Query, Constr.constr);
            if (dt.Rows.Count > 0)
            {            
                txtTruckNo.Text = dt.Rows[0]["T_TRUCK"].ToString();
                //txtChalanNo.Text = dt.Rows[0]["T_CHALLAN"].ToString();
                //txtCenterCode.Text = dt.Rows[0]["T_CENTRE"].ToString();
                //txtCenterName.Text = dt.Rows[0]["C_NAME"].ToString();
                Code= dt.Rows[0]["T_CENTRE"].ToString();
                CName = dt.Rows[0]["C_NAME"].ToString();
                Challan = dt.Rows[0]["T_CHALLAN"].ToString();
                txtTransCode.Text = dt.Rows[0]["T_TP_CD"].ToString();
                txtTransName.Text = dt.Rows[0]["TNAME"].ToString();
                txtLoaderCode.Text = dt.Rows[0]["T_LD_CD"].ToString();
                txtLoaderName.Text = dt.Rows[0]["LNAME"].ToString();
                txtModeOfSupp.Text = dt.Rows[0]["MD_CODE"].ToString();
                txtSuppName.Text = dt.Rows[0]["MD_NAME"].ToString();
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
                txtBindingFlag.Text = dt.Rows[0]["T_TOKEN_JOONA"].ToString();
                string TFimage = dt.Rows[0]["T_FIMG"].ToString();
                string TBImage = dt.Rows[0]["T_BIMG"].ToString();
                txtCenterBalance.Text = dt.Rows[0]["T_99BAL"].ToString();
                txtTokenNo.Text = dt.Rows[0]["T_TOKEN"].ToString();
                txtGrossWT.Text = dt.Rows[0]["T_GROSS"].ToString();
                txtGrossTime.Text = dt.Rows[0]["GROSSTM"].ToString();
                txtTareWt.Text = dt.Rows[0]["T_TARE"].ToString();
                txtJoona.Text = dt.Rows[0]["T_JOONA"].ToString();
                txtNetWeight.Text = dt.Rows[0]["NET"].ToString();
                txtTareTime.Text = dt.Rows[0]["TARETM"].ToString(); 
                txtCardNo.Text = dt.Rows[0]["T_CARD_NO"].ToString();
                txtTokenTime.Text= dt.Rows[0]["TokenTM"].ToString(); 
            }
            else
            {
                MessageBox.Show("NO DATA FOUND IN TARE FOR INDENT NO " + txtGatePassNO.Text);
                return;
            }
        }

        private void txtChalanNo_TextChanged(object sender, EventArgs e)
        {
            txtCenterCode.Text = "";
            txtCenterName.Text = "";
        }

        private void txtChalanNo_Leave(object sender, EventArgs e)
        {
            txtCenterCode.Text = "";
            txtCenterName.Text = "";

            if (txtChaNo.Text.Trim().Length == 0)
            {
                return;
            }
            if (txtChaNo.Text.Trim() != Challan)
            {
                MessageBox.Show("Challan Not Match");
                txtChaNo.Focus();
                return;
            }
            txtCenterCode.Text = Code;
            txtCenterName.Text = CName;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void printtest_Click(object sender, EventArgs e)
        {
            //token
            if (textBox1.Text.Trim().Length > 0)
            {
                string Query = "SELECT * FROM VIEW_TTOKEN_PRINT where tt_no=" + textBox1.Text.Trim();
                DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                if (PurchyData != null && PurchyData.Rows.Count == 0)
                {
                    MessageBox.Show("Data Not Found");
                    return;
                }
                GWControl Ctrl = new GWControl();
                Ctrl.GetPurchyData(4, PurchyData);
            }
        }

        private void btnGross_Click(object sender, EventArgs e)
        {
            //gross
            if (textBox2.Text.Trim().Length > 0)
            {
                string Query = "SELECT * FROM VIEW_TGROSS_PRINT where t_gatepass=" + textBox2.Text.Trim();
                DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                if (PurchyData != null && PurchyData.Rows.Count == 0)
                {
                    MessageBox.Show("Data Not Found");
                    return;
                }
                GWControl Ctrl = new GWControl();
                Ctrl.GetPurchyData(5, PurchyData);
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
                    txtGatePassNO.Text = "";
                    txtGatePassNO_Leave(txtGatePassNO, new EventArgs());
                    return;
                }
                if (_CardStatus != 0)
                {
                    MessageBox.Show("CARD ALREADY ISSUED (CARD STATUS IS " + _CardStatus + ")");
                    txtGatePassNO.Text = "";
                    txtGatePassNO_Leave(txtGatePassNO, new EventArgs());
                    return;
                }
                else if (_CardStatus == 0)
                {
                    string GatePassNO = OracleDb.get_String("SELECT TOP(1) T_GETPASS  FROM VIB_TRUCKDAT WHERE T_CARD_NO='" + _CardNo + "' ORDER BY T_TR_DATE_TIME DESC", Constr.constr);
                    if (GatePassNO != null && GatePassNO != "")
                    {
                        txtGatePassNO.Text = GatePassNO;
                        txtGatePassNO_Leave(txtGatePassNO, new EventArgs());
                        txtChaNo.Text = Challan;
                        txtChalanNo_Leave(txtChaNo.Text, new EventArgs());
                    }
                    else
                    {
                        MessageBox.Show("DATA NOT FOUND IN MILL_PUR");
                        txtGatePassNO.Text = "";
                        txtGatePassNO_Leave(txtGatePassNO, new EventArgs());
                        return;
                    }
                }                                  
            }
            else
            {
                MessageBox.Show("PLEASE PUT CARD ON CARD READER");
                txtGatePassNO.Text = "";
                txtGatePassNO_Leave(txtGatePassNO, new EventArgs());
            }
        }
    }
}
