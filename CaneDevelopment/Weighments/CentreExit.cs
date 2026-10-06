using NFCcardreader;
using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Speech;

namespace CaneDevelopment.Weighment
{
    public partial class CentreExit : SForm
    {
        #region Object Creation
        VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        SmartCard smCard = new SmartCard();
        Speaker speaker = new Speaker();
        VibrantLib.Server.Command cmd = new VibrantLib.Server.Command();
        #endregion

        #region Variable creation  
        bool soundplaying = false;
        string TokKantaFlg = "";
        public static int CameraMode = 0;
        public static int ModeGroup = 0;
        string FImagName = " ", BImagName = " ";
        int KACHA_NO_UPDATE = 0;
        int Retry = 0;
        string CardNo = "";
        string istype = "";
        DateTime dttAREdt = new DateTime();
        #endregion

        #region Camera Code     
        public void PlayCam()
        {
            cmd = new VibrantLib.Server.Command();

            if (GWControl.KANTA_COUNTERNO != 0)
            {
                string CMode = GWControl.KANTA_CAMERA_MODE.ToString();
                int.TryParse(CMode, out CameraMode);
                axVLCPlugin21.Visible = false;
                axVLCPlugin22.Visible = false;
                if (CameraMode == 0)
                {
                    return;
                }
                if (CameraMode == 1 || CameraMode == 3)
                {
                    string userid = GWControl.KANTA_CameraI_User.ToString();
                    string password = GWControl.KANTA_CameraI_Pass.ToString();
                    string ip = GWControl.KANTA_CameraI_IP.ToString();
                    password = HttpUtility.UrlEncode(password);
                    userid = HttpUtility.UrlEncode(userid);
                    string url = string.Format(GWControl.VLCFRONT, userid, password, ip);
                    var uri = new Uri(url);
                    axVLCPlugin21.Visible = true;
                    var convertedURI = uri.AbsoluteUri;
                    axVLCPlugin21.playlist.add(convertedURI);
                    axVLCPlugin21.playlist.play();
                }
                if (CameraMode == 2 || CameraMode == 3)
                {
                    string userid2 = GWControl.KANTA_CameraII_User.ToString();
                    string password2 = GWControl.KANTA_CameraII_Pass.ToString();
                    string ip2 = GWControl.KANTA_CameraII_IP.ToString();
                    password2 = HttpUtility.UrlEncode(password2);
                    userid2 = HttpUtility.UrlEncode(userid2);
                    string url2 = string.Format(GWControl.VLCBACK, userid2, password2, ip2);
                    var uri2 = new Uri(url2);
                    axVLCPlugin22.Visible = true;
                    var convertedURI2 = uri2.AbsoluteUri;
                    axVLCPlugin22.playlist.add(convertedURI2);
                    axVLCPlugin22.playlist.play();
                }
            }
        }
        void streamPlayerControl1_StreamStarted()
        {
            panel2.Visible = true;
            axVLCPlugin21.Visible = true;
        }
        private void streamPlayerControl1_StreamFailed()
        {
            if (CameraMode == 0)
            {
                return;
            }
            if (CameraMode == 1 || CameraMode == 3)
            {
                axVLCPlugin21.Visible = false;
                panel2.Visible = false;
                MessageBox.Show("Please Check Camera");
            }

        }
        void streamPlayerControl2_StreamStarted()
        {
            panel2.Visible = true;
            axVLCPlugin22.Visible = true;
        }
        private void streamPlayerControl2_StreamFailed()
        {
            if (CameraMode == 0)
            {
                return;
            }
            if (CameraMode == 2 || CameraMode == 3)
            {
                axVLCPlugin22.Visible = false;
                panel2.Visible = false;
                MessageBox.Show("Please Check Camera");
            }
        }
        #endregion

        #region Main Code
        private void PurchaseTokenCaneWeighment_Load(object sender, EventArgs e)
        {
            if (GWControl.KANTA_COUNTERNO <= 0)
            {
                MessageBox.Show("COUNTER NO NOT SET");
                this.BeginInvoke(new MethodInvoker(Close));
                return;
            }
            if (GWControl.KANTA_XP_SYSTEM == 1)
            {
                System.IO.File.WriteAllText("vibclose.txt", "ok");
            }
            lblPort.Text = "LPT:" + GWControl.KANTA_LPTCENTRE.ToString();
            san_form1.start();
            if (GWControl.KANTA_COUNTERNO != 0)
            {
                txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
                if (GWControl.KANTA_CEXITCOUNTER != 1)
                {
                    MessageBox.Show("Transaction Not Allowed ");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
                }
                // PlayCam();

            }
            else
            {
                MessageBox.Show("Please Set Counter No. from Setting");
                panel2.Enabled = false;
            }
            speaker.OnPlayComplete += speaker_OnPlayComplete;
            speaker.OnPlayStarted += speaker_OnPlayStarted;
            bool IsConnected = false;
            string cardnumber = smCard.getCardNumber(out IsConnected);
            if (CameraMode > 0)
            {
                Thread.Sleep(200);
                //if (CameraMode == 1 || CameraMode == 3)
                //{
                //    if (axVLCPlugin21.playlist.isPlaying)
                //        streamPlayerControl1_StreamStarted();
                //    else
                //        streamPlayerControl1_StreamFailed();
                //}
                //if (CameraMode == 2 || CameraMode == 3)
                //{
                //    if (axVLCPlugin22.playlist.isPlaying)
                //        streamPlayerControl2_StreamStarted();
                //    else
                //        streamPlayerControl2_StreamFailed();
                //}
            }
            panel2.Visible = true;
            axVLCPlugin21.Visible = false;
            axVLCPlugin22.Visible = false;
        }

        private void btn_cardpunch_Click(object sender, EventArgs e)
        {
            #region Card               
            try
            {
                errorProvider1.Clear();
                bool IsConnected = false;
                string cardnumber = smCard.getCardNumber(out IsConnected);
                if (cardnumber.Length < 1)
                {
                    if (IsConnected)
                        MessageBox.Show("Put the Card on Cardreader");
                    CardNo = "";
                    return;
                }
                CardNo = cardnumber;
                string Cno = AssCardNo.GetCardNo(CardNo);
                int _CardStatus = Token.CheckCardStatus(CardNo);
                if (_CardStatus > 0)
                {
                    string _cardmode = "";
                    if (_CardStatus == 4)
                        _cardmode = "Token";
                    else if (_CardStatus == 5)
                        _cardmode = "Gross";
                    else if (_CardStatus == 6)
                    {
                        string GatePassNo = OracleDb.get_String("SELECT T_GETPASS FROM VIB_TRUCKDAT WHERE T_CARD_NO='" + Cno + "' AND T_EXIT_OPR=' '", Constr.constr);
                        if (GatePassNo.Trim().Length == 0)
                        {
                            MessageBox.Show("DATA NOT FOUND IN TARE FOR THIS CARD " + Cno);
                            return;
                        }
                        string Query = @" select T_GETPASS, T_TRUCK,      T_G_DATE,  T_CHALLAN,   T_CATEG,   T_A_CNDT,   T_A_CNT,   T_D_CNDT,  T_D_CNT,  
                                            T_GROSS,  T_TP_CD,   T_LD_CD,  T_NILL,    T_99BAL,     T_CENTRE,  C_NAME,     T_CCLERK,      T_MODE,   T_TOKEN, 
                                            T_DRIVER,   T_PLOTNILL,  T_TOKEN_JOONA,  
                                            T_GR_DATE_TIME,       T_FACT_VEH_NO,   T_KACHA_NO,
                                            MD_CODE,MD_NAME, cl_name,T.TP_NAME AS TNAME,l.LD_NAME AS LNAME
                                            ,ISNULL(MD_WEIGHT, 0) AS StSUPWT
                                            , ISNULL(MD_MIN_TARE, 0) AS md_min_tr
                                            , ISNULL(MD_MAX_TARE_LIMIT, 0) AS md_max_tr,
                                            Format(T_GR_DATE_TIME, 'dd-MM-yyyy HH:mm')GROSSTM
                                            ,T_FIMG ,  T_BIMG,C_JOONA,VIB_TRUCKS.TR_TARE AS STTARE,T_TARE,T_JOONA,ROUND((T_GROSS-T_TARE-T_JOONA),2)NET,
                                            Format(T_TR_DATE_TIME, 'dd-MM-yyyy HH:mm')TARETM,T_TR_DATE_TIME
                                            from VIB_TRUCKDAT
                                            left outer join VIB_TRANS t on t.tp_code = T_TP_CD
                                            left outer join VIB_LOADER l on l.LD_code = T_LD_CD
                                            left outer join VIB_TRUCKS on T_TRUCK = TR_NO
                                            left outer join VIB_MODES on T_MODE = MD_CODE
                                            left outer join VIB_CENTRE_CLERK on cl_code = T_CCLERK
                                            left outer join VIB_Centre on c_code = T_CENTRE
                                            where T_GETPASS = '" + GatePassNo + "'";
                        DataTable dt = OracleDb.get_Table(Query, Constr.constr);
                        if (dt.Rows.Count > 0)
                        {
                            txtGatePassNO.Text = GatePassNo;
                            txtTruckNo.Text = dt.Rows[0]["T_TRUCK"].ToString();
                            txtChalanNo.Text = dt.Rows[0]["T_CHALLAN"].ToString();
                            txtCenterCode.Text = dt.Rows[0]["T_CENTRE"].ToString();
                            txtCenterName.Text = dt.Rows[0]["C_NAME"].ToString();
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
                            dttAREdt= Convert.ToDateTime(dt.Rows[0]["T_TR_DATE_TIME"].ToString()); 
                            txtArrivalTime.Text = dt.Rows[0]["T_A_CNT"].ToString();
                            cbNillTrip.SelectedIndex = Convert.ToInt16(dt.Rows[0]["T_NILL"].ToString());
                            cbPlotNill.SelectedIndex = Convert.ToInt16(dt.Rows[0]["T_PLOTNILL"].ToString());
                            txtManualTokenNo.Text = dt.Rows[0]["T_KACHA_NO"].ToString();
                            txtBindingFlag.Text = dt.Rows[0]["T_TOKEN_JOONA"].ToString();
                            string TFimage = dt.Rows[0]["T_FIMG"].ToString();
                            string TBImage = dt.Rows[0]["T_BIMG"].ToString();
                            txtCenterBalance.Text = dt.Rows[0]["T_99BAL"].ToString();
                            txtTokenNo.Text = dt.Rows[0]["T_TOKEN"].ToString();
                            txtGrossTime.Text = dt.Rows[0]["GROSSTM"].ToString();
                            if (GWControl.CENTRE_WEIGHT_NOT_SHOW_ON_EXIT_COUNTER == 1)
                            {
                                txtGrossWT.Text = "Done";
                                txtTareWt.Text = "Done";
                                txtJoona.Text = "Done";
                                txtNetWeight.Text = "Done";

                            }
                            else
                            {
                                txtGrossWT.Text = dt.Rows[0]["T_GROSS"].ToString();
                                txtTareWt.Text = dt.Rows[0]["T_TARE"].ToString();
                                txtJoona.Text = dt.Rows[0]["T_JOONA"].ToString();
                                txtNetWeight.Text = dt.Rows[0]["NET"].ToString();
                            }
                            txtTareTime.Text = dt.Rows[0]["TARETM"].ToString();
                            txtCardNo.Text = Cno;
                            try
                            {
                                if (TFimage.Trim().Length > 5)
                                {
                                    pictureFTare.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, TFimage));
                                    pictureFTare.SizeMode = PictureBoxSizeMode.StretchImage;
                                }
                                if (TBImage.Trim().Length > 5)
                                {
                                    pictureBTare.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, TBImage));
                                    pictureBTare.SizeMode = PictureBoxSizeMode.StretchImage;
                                }
                            }
                            catch (Exception ex)
                            {
                            }
                            DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
                            dtpDate.Value = CDate;
                            txtShift.Text = GWControl.GetShift(CDate).ToString();

                        }
                        else
                        {
                            MessageBox.Show("NO DATA FOUND IN TARE FOR INDENT NO " + GatePassNo);
                            return;
                        }
                    }
                    else if (_CardStatus < 4)
                    {
                        MessageBox.Show("THIS CARD NOT VALID IN CENTRE PURCHSE");
                        return;
                    }
                    if (_cardmode != "")
                    {
                        MessageBox.Show("This Card Allready On " + _cardmode);
                        return;
                    }
                    CardNo = "";
                }
                else
                {
                    MessageBox.Show("CARD NOT ISSUED (CARD STATUS IS ZERO");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return;
            }
            #endregion
        }
        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                try
                {
                    if (MessageBox.Show("Do You Want Process ?", "Process Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {

                        if (GWControl.CENTRE_MAXIMUM_EXIT_COUNTER_TIME_MINUTE > 0)
                        {
                            if (GWControl.CheckAbnormalStatus("2", txtGatePassNO.Text.Trim(), "23"))
                            {
                                string SMS = "ALREADY TAG WITH  REASON(23)  \"MAX TIME GAP BETWEEN TATE TO EXIT TIME - RECEIPT  \"";
                                MessageBox.Show(SMS);
                                return;
                            }
                            DateTime currenttime = Constr.getDateTime();
                            TimeSpan diff = currenttime.Subtract(dttAREdt);
                            if (diff.TotalMinutes > GWControl.CENTRE_MAXIMUM_EXIT_COUNTER_TIME_MINUTE)
                            {
                                if (!GWControl.CheckAbnormalAllow("2", txtGatePassNO.Text.Trim(), "23"))
                                {
                                    GWControl.InsertAbnormal("2", txtGatePassNO.Text, "0", "0", txtTruckNo.Text, txtCounterNo.Text, "3", "23", txtCenterCode.Text, "0", "Mintues Diff:" + Convert.ToInt32(diff.TotalMinutes) + " MAX GAP TARE TO EXIT:" + GWControl.CENTRE_MAXIMUM_EXIT_COUNTER_TIME_MINUTE);
                                    MessageBox.Show("ABNORMALLY COMING LATE FOR EXIT");
                                    return;
                                }
                            }
                        }
                        //Print Data
                        string Query = "update VIB_TRUCKDAT set T_EXIT_OPR='" + Constr.currentuser + "',T_EXIT_DT=CAST(GETDATE() AS DATE),  T_EXIT_TM=Format(GETDATE(),'HHmm') where T_GETPASS ='" + txtGatePassNO.Text.Trim() + "'";
                        OracleDb.ExecuteNonQuery(Query, Constr.constr);
                        Query = "update CARDNUMBER set SC_CRD_RUN_STATUS=0 where SC_NUMBER='" + txtCardNo.Text + "'";
                        OracleDb.ExecuteNonQuery(Query, Constr.constr);
                        Query = "update ABNORMAL_WMNT set AW_TRAN_CMP=1 where AW_TYPE='2' AND AW_DOC_NO='" + txtGatePassNO.Text + "' AND AW_REASON='23'";
                        OracleDb.ExecuteNonQuery(Query, Constr.constr);
                        if (GWControl.ALLOW_PRINT_TTARE_ON_EXIT == 1)
                        {
                            Query = "SELECT * FROM VIEW_TRUCK_PRINT where t_gatepass=" + txtGatePassNO.Text;
                            DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                            if (PurchyData != null && PurchyData.Rows.Count == 0)
                            {
                                MessageBox.Show("Data Not Found");
                                return;
                            }
                            GWControl Ctrl = new GWControl();
                            Ctrl.GetPurchyData(6, PurchyData);
                        }
                        AllReset();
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
            if (txtShift.Text == "")
            {
                errorProvider1.SetError(txtShift, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtCounterNo.Text == "")
            {
                errorProvider1.SetError(txtCounterNo, "Cannot Be Blank");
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
            txtChalanNo.Text = "";
            txtCenterCode.Text = "";
            txtTransCode.Text = "";
            txtCenterClerk.Text = "";
            txtClerkName.Text = "";
            txtCardNo.Text = "";
            txtGatePassNO.Text = "";
            pictureFTare.Image = null;
            pictureBTare.Image = null;
        }
        void speaker_OnPlayComplete(object sender, PlayEventArgs e)
        {
            soundplaying = false;
        }
        void speaker_OnPlayStarted(object sender, PlayEventArgs e)
        {
            soundplaying = true;
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
        public CentreExit()
        {
            GWControl.SetData(0);
            if (GWControl.KANTA_XP_SYSTEM == 1)
            {
                System.IO.File.WriteAllText("vibclose.txt", "");
                System.Diagnostics.Process.Start("CloseError.exe");
            }
            InitializeComponent();
        }
        #endregion

        #region  NotUsed

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

    }
}
