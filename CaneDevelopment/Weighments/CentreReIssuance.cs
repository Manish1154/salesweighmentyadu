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
    public partial class CentreReIssuance : SForm
    {
        public CentreReIssuance()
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
            txtChaNo.Focus();

        }
        DataWork dw = new DataWork();
        string cardnumber = "";
        private void btn_cardpunch_Click(object sender, EventArgs e)
        {
            if (txtChaNo.Text.Trim().Length == 0)
            {
                MessageBox.Show("Please Enter Challan NO");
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
                if (_CardNo == txtChaNo.Text.Trim())
                {
                    MessageBox.Show("THIS CARD ALREADY ACTIVE ON THIS Challan");
                    return;
                }
                if (_CardStatus != 0)
                {
                    MessageBox.Show("THIS CARD ALREADY IN USE");
                    return;
                }
                else if (_CardStatus == 0)
                {
                    string checkTran = OracleDb.get_String("SELECT 0 FROM CARDNUMBER WHERE SC_NUMBER='" + txtCardNo.Text.Trim() + "'  AND SC_CRD_RUN_STATUS!=0", Constr.constr);
                    if (checkTran != "0")
                    {
                        MessageBox.Show("TRANSACTION COMPLETED OF THIS CHALLAN");
                        return;
                    }
                    int _oldcardmg;
                    int _newcardmg;
                    string mg = AssCardNo.GetCardModebyCardNumber(txtCardNo.Text.Trim());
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
                            string Query = "update VIB_T_TOKEN set TT_CARD_NO='" + _CardNo + "' where TT_CHLN='" + txtChaNo.Text.Trim() + "'";
                            int main = OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            Query = " update CARDNUMBER set SC_CRD_RUN_STATUS='0' where SC_NUMBER='" + txtCardNo.Text.Trim() + "'";
                            OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            Query = " update CARDNUMBER set SC_CRD_RUN_STATUS='4' where SC_NUMBER='" + _CardNo + "'";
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
                            string Query = "UPDATE VIB_TRUCKDAT SET T_CARD_NO='" + _CardNo + "' where T_CHALLAN='" + txtChaNo.Text.Trim() + "'";
                            int main = OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            Query = " update CARDNUMBER set SC_CRD_RUN_STATUS='0' where SC_NUMBER='" + txtCardNo.Text.Trim() + "'";
                            int stzero = OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            Query = " update CARDNUMBER set SC_CRD_RUN_STATUS='5' where SC_NUMBER='" + _CardNo + "'";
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
                            string Query = "UPDATE VIB_TRUCKDAT SET T_CARD_NO='" + _CardNo + "' where T_CHALLAN='" + txtChaNo.Text.Trim() + "'";
                            int main = OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            Query = " update CARDNUMBER set SC_CRD_RUN_STATUS='0' where SC_NUMBER='" + txtCardNo.Text.Trim() + "'";
                            OracleDb.ExecuteNonQuery(Query, Constr.constr);
                            Query = " update CARDNUMBER set SC_CRD_RUN_STATUS='6' where SC_NUMBER='" + _CardNo + "'";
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


        private void txtChaNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {
                btn_cardpunch.Focus();
            }
        }

        private void txtChaNo_Leave(object sender, EventArgs e)
        {
            string val = txtChaNo.Text.Trim();
            new sql_san.DoBlank(this);
            lblGTGT.Text = "";
            lblCWt.Text = "";
            txtChaNo.Text = val;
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
left outer join VIB_Centre on c_code = T_CENTRE where T_CHALLAN= '" + txtChaNo.Text + "'";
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
                            information_panel2.Visible = true;
                            information_panel2.head_text = "Tare Weight";
                            lblGTGT.Text = "Tare";
                            lblGTGT.ForeColor = Color.Red;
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
                        information_panel2.Visible = true;
                        information_panel2.head_text = "Gross Weight";
                        lblGTGT.Text = "Gross";
                        lblGTGT.ForeColor = Color.Red;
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
                        MD_CODE,MD_NAME, cl_name,T.TP_NAME AS TNAME ,L.LD_NAME AS LNAME,GETDATE() AS CruDate,ISNULL(MD_MIN_GR,0)MD_MIN_GR,ISNULL(MD_MAX_GROSS,0)MD_MAX_GROSS,ISNULL(C_JOONA,0)C_JOONA,Format(TT_DATE_TIME, 'dd-MM-yyyy HH:mm')TokenTM
                        FROM VIB_T_Token 
                        left outer join VIB_TRANS t on t.tp_code =TT_TP_CD
                        left outer join VIB_LOADER l on l.LD_code =TT_LD_CD
                        left outer join VIB_TRUCKS on TT_TRUCK = TR_NO
                        left outer join VIB_MODES on TT_MODE = MD_CODE
                        left outer join VIB_CENTRE_CLERK on cl_code = TT_CCLERK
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
                        lblGTGT.Text = "Token";
                        lblGTGT.ForeColor = Color.Red;
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Indent No");
                    txtChaNo.Text = "";
                    txtChaNo.Focus();
                }
                #endregion
                lblGTGT.ForeColor = Color.Red;
            }
        }
    }
}
