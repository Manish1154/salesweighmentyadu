using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Classes.Weighment;
using VibrantLib.Speech;

namespace CaneDevelopment.Weighment
{
    public partial class MGrossWeighment : SForm
    {

        #region Object Creation
        VibrantLib.Classes.Weighment.PurGross Gross = new VibrantLib.Classes.Weighment.PurGross();
        VibrantLib.Classes.Weighment.Gross objGross = new VibrantLib.Classes.Weighment.Gross();
        VibrantLib.Classes.Weighment.TruckTGT tgt = new VibrantLib.Classes.Weighment.TruckTGT();
        VibrantLib.Classes.Weighment.Token ttok = new VibrantLib.Classes.Weighment.Token();
        VibrantLib.Classes.Center cent = new Center();
        VibrantLib.Classes.Clerks clerk = new Clerks();
        DigitizerType digitizer = new DigitizerType();
        VibrantLib.Classes.Transporter trans = new Transporter();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        VibrantLib.Classes.Truck truck = new Truck();
        VibrantLib.Classes.Cane canet = new Cane();
        VibrantLib.Classes.Weighment.TruckTGT trucktgt = new VibrantLib.Classes.Weighment.TruckTGT();
        VibrantLib.Classes.Weighment.PurTokenCaneWt token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.Season season = new Season();
        SerialPort port = new SerialPort();
        VibrantLib.Server.Command cmd = null;
        Speaker speaker = new Speaker();
        VibrantLib.Classes.ModeOfSupply mod = new ModeOfSupply();
        //SoundPlayer playingplayer = null;
        System.IO.StreamReader fileToPrint;
        System.Drawing.Font printFont;
        SerialPort TraficLightPort = new SerialPort();
        #endregion

        #region Variable Creation
        int LastWeigtReadTime = 0;
        string CounterNo = ""; Uri Cam1; Uri Cam2;
        bool Wtvalue = false;
        bool soundplaying = false;
        string CardNo = ""; string Mode = "";
        bool GreenBtnPrassed = false;
        public bool card = false;
        int soundlavel = 0; string MaxWt = "0.00"; string MinWt = "0.00";
        string btn = "0";
        public static int CameraMode = 0;
        public static string _CardNo = "";
        int timer1willstart = 1, Retry = 0;
        public string s = ""; int a = 0;
        DateTime CrDate;
        string FImagName = ""; string BImagName = "";
        int CountSWt = 0; string PWt = "0"; double GrossWt = 0;
        string TokImageF = ""; string TokImageB = "";
        string TokploatNill = ""; string DispatchTime = ""; DateTime tokDatetime; string TokKantaNo = ""; string TokImageName = ""; string TokCaneType = ""; string TokCounterNo = ""; string CrBy = ""; string TokShift = ""; string Loder = ""; DateTime ArrivalDate; string ArrivalTime = ""; int IsSeqAllow = 0;
        public static int CentreJoonaFlag = 0;
        public static bool IsAuditLog = true, IsReset = false;
        string ChallanNumber = "";
        int ModeGroup = 0;
        public static bool ReadWeightflg = false;
        public static bool F10KeyPress = false;
        public static int F10KeyPressCounter = 0;
        public static int RED_LIGHT_ON = 1;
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
        private void axVLCPlugin21_StreamStopped()
        {
            if (CameraMode == 0)
            {
                return;
            }
            if (CameraMode == 1 || CameraMode == 3)
            {
                axVLCPlugin21.Visible = false;
                // speaker.Speak(@"WAV\contact to IT to repair camera.wav");
                lblError.ForeColor = Color.Red;
                lblError.Text = "CAMERA NOT WORKING";
            }
        }
        private void axVLCPlugin21_StreamStarted()
        {
            axVLCPlugin21.Visible = true;
        }
        void axVLCPlugin22_StreamStopped()
        {
            if (CameraMode == 0)
            {
                return;
            }
            if (CameraMode == 2 || CameraMode == 3)
            {
                axVLCPlugin22.Visible = false;
                lblError.ForeColor = Color.Red;
                lblError.Text = "CAMERA NOT WORKING";
                //speaker.Speak(@"WAV\contact to IT to repair camera.wav");
            }
        }
        void axVLCPlugin22_StreamStarted()
        {
            axVLCPlugin22.Visible = true;
        }
        #endregion

        #region Main Code
        private void GrossWeighment_Load(object sender, EventArgs e)
        {
            //foreach (Control ct in groupBox1.Controls)
            //{
            //    if (typeof(TextBox) == ct.GetType())
            //    {
            //        TextBox t = (TextBox)ct;
            //        t.BackColor = SystemColors.Window;
            //    }
            //}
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
            LblPort.Text = "WEIGHTPORT:" + GWControl.KANTA_WEIGHTPORTNAME.ToString() + "   LPT:" + GWControl.KANTA_LPTCENTRE.ToString();
            PBTF.Image = null;
            PBTB.Image = null;
            san_form1.start();
            Wtvalue = true;
            if (GWControl.DIGITIZER_ONLINE != 2 || GWControl.KANTA_DIGITIZER_OFFLINE == 0)
            {
                txtMweight.Visible = false;
            }
            if (card)
            {
                groupBox1.Enabled = true;
                panel5.Visible = false;
            }
            else
            {
                groupBox1.Enabled = false;
                panel5.Visible = true;
            }
            string Mess = "";
            if (GWControl.KANTA_COUNTERNO != 0)
            {
                txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
                if (GWControl.KANTA_CGROSS != 1)
                {
                    MessageBox.Show("Transaction Not Allowed ");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
                }
                PlayCam();
            }
            else
            {
                Mess = "Counter No. Not Set";
            }
            if (GWControl.KANTA_WEIGHTPORTNAME != "")
            {
                port.PortName = GWControl.KANTA_WEIGHTPORTNAME.ToString();
            }
            else
            {
                Mess += "\n Set Weight indicator Port";
            }

            if (Mess == "")
            {
                try
                {
                    if (port.IsOpen)
                        port.Close();
                    port.BaudRate = GWControl.KANTA_BAUDRATE;
                    port.DataBits = 8;
                    port.StopBits = StopBits.One;
                    //port.RtsEnable = true;
                    //port.DtrEnable = true;
                    lblError.Text = "Indicator Not Connected";
                    port.Open();
                    port.DataReceived += new SerialDataReceivedEventHandler(port_DataReceived);
                }
                catch (Exception ex)
                {
                    lblError.Text = "Indicator Not Connected";
                }
                try
                {
                    if (GWControl.KANTA_TRAFFICLIGHT_PORT.Trim() != "")
                    {
                        TraficLightPort.PortName = GWControl.KANTA_TRAFFICLIGHT_PORT.ToString();
                        if (TraficLightPort.IsOpen)
                            TraficLightPort.Close();
                        TraficLightPort.BaudRate = 9600;
                        TraficLightPort.DataBits = 8;
                        TraficLightPort.StopBits = StopBits.None;
                        TraficLightPort.Open();
                    }
                }
                catch (Exception ex)
                {

                }

                timer1.Start();
            }
            else
            {
                MessageBox.Show(Mess);
            }
            /// start sound play watching
            //speaker.OnPlayComplete += speaker_OnPlayComplete;
            //speaker.OnPlayStarted += speaker_OnPlayStarted;

            if (CameraMode > 0)
            {
                if (GWControl.FACTORY_CODE == 51)
                {
                    ResizeVLC();
                }
                Thread.Sleep(200);
                if (CameraMode == 1 || CameraMode == 3)
                {
                    //Check Camera
                    if (!axVLCPlugin21.playlist.isPlaying)
                        axVLCPlugin21_StreamStopped();
                    else
                        axVLCPlugin21_StreamStarted();
                }
                if (CameraMode == 2 || CameraMode == 3)
                {
                    if (!axVLCPlugin22.playlist.isPlaying)
                        axVLCPlugin22_StreamStopped();
                    else
                        axVLCPlugin22_StreamStarted();
                }
            }
            txtCutwt.Visible = false;
            if (GWControl.F10_ACTIVE == 1)
            {
                this.KeyDown += MGrossWeighment_KeyDown;
            }
            else
            {
                this.KeyDown -= MGrossWeighment_KeyDown;
            }
            BoldControlText();

        }
        private void ResizeVLC()
        {
            axVLCPlugin21.Size = new Size(285, 260);
            axVLCPlugin22.Size = new Size(285, 260);
            // axVLCPlugin21.video.aspectRatio = "16:10";
            axVLCPlugin21.Location = new Point(715, 35);
            axVLCPlugin22.Location = new Point(1010, 36);
            PBTF.Location = new Point(812, 300);
            PBTB.Location = new Point(996, 300);
        }

        private void MGrossWeighment_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F10)
            {
                F10KeyPress = true;
                this.KeyDown -= MGrossWeighment_KeyDown;
                btnSave_Click(btnSave, new EventArgs());
                this.KeyDown += MGrossWeighment_KeyDown;
            }
        }
        void BoldControlText()
        {
            try
            {
                if (!groupBox1.Enabled)
                {
                    return;
                }
                foreach (Control item in groupBox1.Controls)
                {
                    if (item is TextBox)
                    {
                        TextBox tt = (TextBox)item;
                        if (tt.Enabled == false)
                        {
                            tt.Enabled = true;
                            tt.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
                            tt.ForeColor = Color.Black;
                            tt.BackColor = Color.White;
                            tt.ReadOnly = true;
                            tt.TabStop = false;
                            // tt.EnabledChanged += Tt_EnabledChanged;
                            // tt.Enabled = false;
                        }
                        if (tt.ReadOnly == false)
                        {
                            tt.ForeColor = Color.Black;
                            tt.BackColor = Color.LightYellow;
                            tt.TabStop = true;
                        }
                        else
                        {
                            tt.ForeColor = Color.Black;
                            tt.BackColor = Color.White;
                            tt.TabStop = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void txtTokenNo_Leave(object sender, EventArgs e)
        {
            if (txtTokenNo.Text.Trim() == "")
            {
                AllReset();
                return;
            }
            string s = objGross.checkTokenValid(txtTokenNo.Text.Trim());
            if (s != "" && s != null)
            {
                //speaker.Speak(@"WAV\CardAllRaedyWT.wav");
                MessageBox.Show("THIS TOKEN FOUND IN GROSS");
                txtTokenNo.Text = "";
                CardNo = "";
                txtTokenNo.Focus();
                AllReset();
                return;
            }
            AllReset();
            DataTable dt = ttok.GetTokenDetails(txtTokenNo.Text.Trim());
            if (dt.Rows.Count <= 0)
            {
                lblError.Text = "THIS TOKEN DATA NOT FOUND IN TOKEN";
                MessageBox.Show(lblError.Text);
                txtTokenNo.Text = "";
                CardNo = "";
                txtTokenNo.Focus();
                AllReset();
                return;
            }
            txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
            MinWt = dt.Rows[0]["MD_MIN_GR"].ToString();
            MaxWt = dt.Rows[0]["MD_MAX_GROSS"].ToString();
            txtTruckNo.Text = dt.Rows[0]["TT_TRUCK"].ToString();
            ChallanNumber = dt.Rows[0]["TT_CHLN"].ToString();
            txtCenterCode.Text = dt.Rows[0]["TT_CNT"].ToString();
            txtCenterName.Text = dt.Rows[0]["c_name"].ToString();
            txtTranCode.Text = dt.Rows[0]["TT_TP_CD"].ToString();
            txttranName.Text = dt.Rows[0]["TNAME"].ToString();
            txtLoaderCode.Text = dt.Rows[0]["TT_LD_CD"].ToString();
            txtLoaderName.Text = dt.Rows[0]["LNAME"].ToString();
            txtModeOfSupp.Text = dt.Rows[0]["MD_CODE"].ToString();
            txtSuppName.Text = dt.Rows[0]["MD_NAME"].ToString();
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
            txtBindingFlag.Text = dt.Rows[0]["TT_JOONA"].ToString();
            txtCaneType.Text = dt.Rows[0]["TT_CATEG"].ToString();
            TokImageF = dt.Rows[0]["TT_FIMG"].ToString();
            TokImageB = dt.Rows[0]["TT_BIMG"].ToString();
            txtCenterBalance.Text = dt.Rows[0]["TT_99BAL"].ToString();
            int.TryParse(dt.Rows[0]["C_JOONA"].ToString(), out CentreJoonaFlag);
            tokDatetime = Convert.ToDateTime(dt.Rows[0]["TT_DATE_TIME"].ToString());
            #region Validation
            if (GWControl.CENTRE_GROSS_MODE_WEBRIDGE_VALIDATE == 1)
            {
                if (!new PurTokenCaneWt().CheckModeforCounter(GWControl.KANTA_COUNTERNO, txtModeOfSupp.Text, ""))
                {
                    lblError.ForeColor = Color.Red;
                    lblError.Text = "Invalid Counter{" + GWControl.KANTA_COUNTERNO + "} For This Mode{" + txtModeOfSupp.Text + "}";
                    MessageBox.Show(lblError.Text);
                    txtTokenNo.Text = "";
                    txtTokenNo.Focus();
                    return;
                }
            }
            string MG = mod.GetModGroupForCentre(txtModeOfSupp.Text.Trim());
            int.TryParse(MG, out ModeGroup);
            if (ModeGroup > 2 || ModeGroup < 1)
            {
                lblError.ForeColor = Color.Red;
                lblError.Text = "Mode Group Not Found";
                MessageBox.Show(lblError.Text);
                txtTokenNo.Text = "";
                txtTokenNo.Focus();
                return;
            }
            IsSeqAllow = 0;
            bool ISAllowFound = GWControl.getTRANS_BYPASS(6, txtTokenNo.Text);
            if (ISAllowFound)
            {
                IsSeqAllow = 1;
            }
            if (GWControl.CENTRE_TOKEN_TO_GROSS_SEQUANCE_IMPLEMENT >= 1 && (!ISAllowFound))
            {
                if (GWControl.CENTRE_TOKEN_TO_GROSS_SEQUANCE_IMPLEMENT == 1)
                {
                    if (GWControl.CheckAbnormalStatus("2", txtTokenNo.Text, "52"))
                    {
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "ALREADY  TAG WITH REASON(52)  \" UNSERIAL TOKEN TO GROSS -RECEIPT\"";
                        MessageBox.Show(lblError.Text);
                        txtTokenNo.Text = "";
                        txtTokenNo.Focus();
                        return;
                    }
                }
                string JUMPF = "", JUMPB = "", last = ""; int DiffFind = 0;
                if (!objGross.CountTokenSer(txtTokenNo.Text.Trim(), ModeGroup.ToString(), out JUMPF, out JUMPB, out last, out DiffFind))
                {
                    string ABMSG = "";
                    if (DiffFind > 0)
                    {
                        ABMSG = "Token is Out of Sequence-Advance " + DiffFind + " Token Receipt:" + JUMPF + " - " + JUMPB;
                    }
                    else
                    {
                        ABMSG = "Token is Out of Sequence-Back " + DiffFind + " Token Receipt:" + JUMPF + " - " + JUMPB;
                    }
                    //GWControl.InsertAbnormal("2", txtTokenNo.Text, "0", "99", txtTruckNo.Text.Trim(), txtCounterNo.Text, "2", "52", txtCenterCode.Text, "0", ABMSG);
                    //if (GWControl.SetData(207).ToString() != txtTokenNo.Text.Trim())
                    if (!GWControl.CheckAbnormalAllow("2", txtTokenNo.Text, "52"))
                    {
                        lblError.ForeColor = Color.Red;
                        // lblError.Text = "PLEASE MAINTAIN SEQUENCE! SEQUANCE=" + DiffFind + " LAST TOK.=" + last + " JUMP ALLOW= +" + JUMPF + "-" + JUMPB;
                        if (DiffFind > 0)
                        {
                            //lblError.Text = "Token is Out of Sequence-Advance";
                            lblError.Text = "Want to Weighment Advance Token ! Then  Enter Challan No and Proceed.";
                        }
                        else
                        {
                            //lblError.Text = "Token is Out of Sequence-Back"; 25112021
                            lblError.Text = "";
                        }
                        if (lblError.Text.Length > 0)
                        {
                            MessageBox.Show(lblError.Text);
                        }
                        //txtTokenNo.Text = "";
                        //txtTokenNo.Focus();
                        //return;

                    }
                    else
                    {
                        IsSeqAllow = 1;
                    }
                }
                else
                {
                    IsSeqAllow = 0;
                }
            }
            #endregion
            try
            {
                if (TokImageF.Length > 5)
                {
                    PBTF.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, TokImageF));
                    PBTF.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                if (TokImageB.Length > 5)
                {
                    PBTB.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, TokImageB));
                    PBTB.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
            catch (Exception ex)
            {

            }
            DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
            dtpDate.Value = CDate;
            txtShiftCode.Text = GWControl.GetShift(CDate).ToString();
            BoldControlText();
        }

        private void txtTokenNo_TextChanged(object sender, EventArgs e)
        {
            AllReset();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (GWControl.F10_ACTIVE == 1)
            {
                if (!F10KeyPress)
                {
                    return;
                }
                F10KeyPress = false;
                if (!btnSave.Enabled)
                {
                    return;
                }
                Thread.Sleep(500);
                if (F10KeyPressCounter > 0)
                {
                    return;
                }
                F10KeyPressCounter++;
            }
            RetryInsert:
            try
            {
                _CardNo = "0";

                if (validate())
                {
                    #region Condition 
                    if (!(GWControl.DIGITIZER_ONLINE == 2 && GWControl.KANTA_DIGITIZER_OFFLINE == 1))
                    {
                        try
                        {
                            this.Cursor = Cursors.WaitCursor;
                            ReadWeightflg = false;
                            LastWeigtReadTime = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));
                            while (!ReadWeightflg)
                            {
                                Thread.Sleep(100);
                                ReadWeightflg = true;
                            }
                            int _diff = Convert.ToInt32(DateTime.Now.ToString("HHmmss")) - LastWeigtReadTime;
                            if (_diff > 5)
                            {
                                this.Cursor = Cursors.Default;
                                return;
                            }
                            this.Cursor = Cursors.Default;
                        }
                        catch (Exception ex)
                        {
                            this.Cursor = Cursors.Default;
                            MessageBox.Show("Weight Digitizer Not Connected");
                            return;
                        }
                    }
                    string _TempWeight = txtGrossWT.Text;
                    decimal twt;
                    decimal.TryParse(_TempWeight, out twt);
                    //if (txtGrossWT.Text.Trim() == "0" || txtGrossWT.Text.Trim() == "")
                    if (twt <= 0)
                    {
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "WEIGHT NOT FOUND";
                        MessageBox.Show(lblError.Text);
                        return;
                    }
                    if (lblGrossWT.ForeColor != Color.Green)
                    {
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "PLEASE WAIT FOR STABLE WEIGHT";
                        MessageBox.Show(lblError.Text);
                        return;
                    }

                    if (ModeGroup > 2 || ModeGroup < 1)
                    {
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "Mode Group Not Found";
                        MessageBox.Show(lblError.Text);
                        return;
                    }

                    IsSeqAllow = 0;
                    bool ISAllowFound = GWControl.getTRANS_BYPASS(6, txtTokenNo.Text);
                    if (ISAllowFound)
                    {
                        IsSeqAllow = 1;
                    }
                    if (GWControl.CENTRE_TOKEN_TO_GROSS_SEQUANCE_IMPLEMENT >= 1 && (!ISAllowFound))
                    {
                        if (GWControl.CENTRE_TOKEN_TO_GROSS_SEQUANCE_IMPLEMENT == 1)
                        {
                            if (GWControl.CheckAbnormalStatus("2", txtTokenNo.Text, "52"))
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALREADY  TAG WITH REASON(52)  \" UNSERIAL TOKEN TO GROSS -RECEIPT\"";
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                        }
                        string JUMPF = "", JUMPB = "", last = ""; int DiffFind = 0;
                        if (!objGross.CountTokenSer(txtTokenNo.Text.Trim(), ModeGroup.ToString(), out JUMPF, out JUMPB, out last, out DiffFind))
                        {
                            string ABMSG = "";
                            if (DiffFind > 0)
                            {
                                ABMSG = "Token is Out of Sequence-Advance " + DiffFind + " Token Receipt:" + JUMPF + " - " + JUMPB;
                            }
                            else
                            {
                                ABMSG = "Token is Out of Sequence-Back " + DiffFind + " Token Receipt:" + JUMPF + " - " + JUMPB;
                            }
                            GWControl.InsertAbnormal("2", txtTokenNo.Text, "0", "99", txtTruckNo.Text.Trim(), txtCounterNo.Text, "2", "52", txtCenterCode.Text, "0", ABMSG);
                            //if (GWControl.SetData(207).ToString() != txtTokenNo.Text.Trim())
                            if (!GWControl.CheckAbnormalAllow("2", txtTokenNo.Text, "52"))
                            {
                                lblError.ForeColor = Color.Red;
                                // lblError.Text = "PLEASE MAINTAIN SEQUENCE! SEQUANCE=" + DiffFind + " LAST TOK.=" + last + " JUMP ALLOW= +" + JUMPF + "-" + JUMPB;
                                if (DiffFind > 0)
                                {
                                    lblError.Text = "Token is Out of Sequence-Advance";
                                }
                                else
                                {
                                    lblError.Text = "Token is Out of Sequence-Back";
                                }
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                            else
                            {
                                IsSeqAllow = 1;
                            }
                        }
                        else
                        {
                            IsSeqAllow = 0;
                        }
                    }
                    if (GWControl.CENTRE_TOKEN_TO_GROSS_TIME_CHECK_IMPLEMENT >= 1)
                    {
                        if (GWControl.CENTRE_TOKEN_TO_GROSS_TIME_CHECK_IMPLEMENT == 1)
                        {
                            if (GWControl.CheckAbnormalStatus("2", txtTokenNo.Text.Trim(), "10"))
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALREADY TAG WITH  REASON(10)  \"MAX TIME GAP BETWEEN TOKEN GROSS TIME - RECEIPT\"";
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                            if (GWControl.CheckAbnormalStatus("2", txtTokenNo.Text.Trim(), "11"))
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALREADY TAG WITH  REASON(11)  \"MIN TIME GAP BETWEEN TOKEN GROSS TIME - RECEIPT\"";
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                        }
                        string DiffMin = "0"; int reason = 0;
                        if (!objGross.CheckValidDiffTokenToGr(tokDatetime, txtTokenNo.Text.Trim(), txtModeOfSupp.Text, txtCounterNo.Text, txtTruckNo.Text, out DiffMin, out reason, txtCenterCode.Text))
                        {
                            //int AllowToken = GWControl.SetData(204);
                            //if (AllowToken.ToString() != txtTokenNo.Text.Trim())
                            if (!GWControl.CheckAbnormalAllow("2", txtTokenNo.Text.Trim(), reason.ToString()))
                            {
                                lblError.ForeColor = Color.Red;
                                //lblError.Text = "YOUR TOKEN TO GROSS TIME IS " + DiffMin + " IT SHOULD BE BETWEEN " + GWControl.CENTRE_TOKEN_TO_GROSS_TIME__MINIMUM_MINUTS + " TO " + GWControl.CENTRE_TOKEN_TO_GROSS_TIME__MAXIMUM_MINUTS;
                                if (reason == 10)
                                {
                                    lblError.Text = "ABNORMALLY COMING LATE FOR GROSS";
                                }
                                else
                                {
                                    lblError.Text = "ABNORMALLY COMING EARLY FOR GROSS";
                                }
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                        }
                    }
                    if (GWControl.CENTRE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT >= 1)
                    {
                        bool IsAllow = true;
                        if (GWControl.CENTRE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT == 1)
                        {
                            if (GWControl.CheckAbnormalStatus("2", txtTokenNo.Text.Trim(), "16"))
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALREADY TAG WITH  REASON(16)  \"MAXIMUM GROSS FOR -RECEIPT\"";
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                            if (GWControl.CheckAbnormalStatus("2", txtTokenNo.Text.Trim(), "17"))
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALREADY TAG WITH  REASON(17)  \"MINIMUM GROSS FOR -RECEIPT\"";
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                        }
                        if (GWControl.CENTRE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT == 1)
                        {
                            IsAllow = true;
                        }
                        else
                        {
                            IsAllow = false;
                        }
                        if (Convert.ToDecimal(MaxWt) < (Convert.ToDecimal(_TempWeight) / 100))
                        {
                            /// weight grater then limit
                            ///   
                            GWControl.InsertAbnormal("2", txtTokenNo.Text.Trim(), "0", "99", txtTruckNo.Text.Trim(), txtCounterNo.Text, "2", "16", txtCenterCode.Text, "0", "Gross Weight:" + Math.Round((Convert.ToDecimal(_TempWeight) / 100), 2) + " Max Gross Weight:" + MaxWt + "");

                            // if (GWControl.SetData(213).ToString() != txtTokenNo.Text.Trim())
                            if (!GWControl.CheckAbnormalAllow("2", txtTokenNo.Text.Trim(), "16", IsAllow))
                            {
                                //  speaker.Speak(@"WAV\over weight.wav");
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALLOW MAXIMUM WEIGHT  " + MaxWt + " QUINTAL ";
                                MessageBox.Show(lblError.Text);
                                MaxWt = GWControl.GetModeData(txtModeOfSupp.Text, 2).ToString();
                                return;
                            }
                        }
                        else if (Convert.ToDecimal(MinWt) > (Convert.ToDecimal(_TempWeight) / 100))
                        {
                            GWControl.InsertAbnormal("2", txtTokenNo.Text.Trim(), "0", "99", txtTruckNo.Text.Trim(), txtCounterNo.Text, "2", "17", txtCenterCode.Text, "0", "Gross Weight:" + Math.Round((Convert.ToDecimal(_TempWeight) / 100), 2) + " Min Gross Weight:" + MinWt + "");
                            // if (GWControl.SetData(212).ToString() != txtTokenNo.Text.Trim())
                            if (!GWControl.CheckAbnormalAllow("2", txtTokenNo.Text.Trim(), "17", IsAllow))
                            {
                                /// weight less then limit
                                // speaker.Speak(@"WAV\less weight.wav");
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALLOW MINIMUM WEIGHT " + MinWt + " QUINTAL ";
                                MessageBox.Show(lblError.Text);
                                MinWt = GWControl.GetModeData(txtModeOfSupp.Text, 1).ToString();
                                return;
                            }
                        }
                    }
                    if (GWControl.CENTRE_MAXIMUM_TRUCK_AT_DONGA_IMPLEMENT == 1)
                    {
                        if (!GWControl.CheckCENTRE_MAXIMUM_TRUCK_AT_DONGA(ModeGroup.ToString()))
                        {
                            lblError.ForeColor = Color.Red;
                            if (ModeGroup == 1)
                            {
                                lblError.Text = "MAXIMUM TRUCK AT DONGA";
                            }
                            else
                            {
                                lblError.Text = "MAXIMUM TRALA AT DONGA";
                            }
                            MessageBox.Show(lblError.Text);
                            return;
                        }
                    }
                    if (GWControl.CENTRE_GROSS_CONSECUTIVE_WEIGHT_CHECK_IMPLEMENT == 1)
                    {
                        if (GWControl.CheckAbnormalStatus("2", txtTokenNo.Text.Trim(), "1"))
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "ALREADY TAG WITH  REASON (1) \" CONSECUTIVE GROSS WEIGHT DIFFRENCE-RECEIPT\"";
                            MessageBox.Show(lblError.Text);
                            return;
                        }
                        string Action = "", Anumber = "", RefCentre = "", RefChallan = "";
                        string PrToken = objGross.getLastGrossWt(out Action, out Anumber, out RefCentre, out RefChallan);
                        if (PrToken != "")
                        {
                            string Wt = GWControl.CENTRE_GROSS_CONSECUTIVE_WEIGHT_IN_KG.ToString();
                            Double diff = (Convert.ToDouble(_TempWeight) - Convert.ToDouble(PrToken) * 100);
                            Double DWT = Convert.ToDouble(Wt);
                            if (diff >= DWT || (diff + DWT) <= 0)
                            {
                            }
                            else
                            {
                                GWControl.InsertAbnormal("2", txtTokenNo.Text.Trim(), Anumber, "99", txtTruckNo.Text.Trim(), txtCounterNo.Text, "2", "1", txtCenterCode.Text, RefCentre, "Truck Gross(KG):" + _TempWeight + " Cons.Wt.Diff.(KG):" + Wt + "");
                                //if (GWControl.SetData(210).ToString() != txtTokenNo.Text.Trim())
                                if (!GWControl.CheckAbnormalAllow("2", txtTokenNo.Text.Trim(), "1"))
                                {
                                    // speaker.Speak(@"WAV\weightment done of this vehicle.wav");
                                    lblError.ForeColor = Color.Red;
                                    //lblError.Text = "CONSECUTIVE WEIGHT FOUND IN " + Action + " WEIGHT " + PrToken + " AND TOKEN " + Anumber;
                                    lblError.Text = "CONSECUTIVE GROSS WEIGHT FOUND WITH REFRENCE NO " + Anumber;
                                    MessageBox.Show(lblError.Text);
                                    return;
                                }
                            }
                        }
                    }
                    #endregion

                    #region Image Save
                    FImagName = " "; BImagName = " ";
                    if (Retry == 0)
                    {
                        if (CameraMode == 1 || CameraMode == 3)
                        {
                            if (!axVLCPlugin21.playlist.isPlaying)
                            {
                                axVLCPlugin21_StreamStopped();
                                Retry = 0;
                                return;
                            }
                            else
                            {
                                FImagName = txtChalanNo.Text + "-" + dtpDate.Value.ToString("yyyyMMdd_HHmmss") + "GF.bmp";
                                string msgerror = "";
                                cmd.SaveToPictures(axVLCPlugin21, FImagName, out msgerror);
                                if (msgerror.Length == 0)
                                {
                                    msgerror = "";
                                    if (!cmd.CopyImageToServer(FImagName, out msgerror))
                                    {
                                        Retry = 0;
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = msgerror + " IMAGE NOT COPY";
                                        return;
                                    }
                                    if (msgerror.Trim().Length > 0)
                                    {
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = msgerror + " IMAGE NOT COPY";
                                    }
                                }
                                else
                                {
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = msgerror + " IMAGE NOT SAVED";
                                }
                            }
                        }
                        if (CameraMode == 2 || CameraMode == 3)
                        {
                            if (!axVLCPlugin22.playlist.isPlaying)
                            {
                                axVLCPlugin22_StreamStopped();
                                Retry = 0;
                                return;
                            }
                            else
                            {
                                BImagName = txtChalanNo.Text + "-" + dtpDate.Value.ToString("yyyyMMdd_HHmmss") + "GB.bmp";
                                string msgerror = "";
                                cmd.SaveToPictures(axVLCPlugin22, BImagName, out msgerror);
                                if (msgerror.Length == 0)
                                {
                                    msgerror = "";
                                    if (!cmd.CopyImageToServer(BImagName, out msgerror))
                                    {
                                        Retry = 0;
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = msgerror + " IMAGE NOT COPPIED TO SERVER";
                                        return;
                                    }
                                    if (msgerror.Trim().Length > 0)
                                    {
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = msgerror + " IMAGE NOT COPPIED TO SERVER";
                                    }
                                }
                                else
                                {
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = msgerror + " IMAGE NOT SAVED";
                                }
                            }
                        }
                    }
                    #endregion

                    DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
                    dtpDate.Value = CDate;
                    txtShiftCode.Text = GWControl.GetShift(CDate).ToString();
                    if (CDate.TimeOfDay >= GWControl.CheDateTime)
                    {
                        dtpDate.Value = CDate;
                    }
                    else
                    {
                        CDate = CDate.AddDays(-1);
                        dtpDate.Value = CDate;
                    }
                    string GRTIME = dtpDate.Value.ToString("HHmm");
                    string D_GRTIME = dtpDate.Value.ToString("HH:mm");
                    double GWeight = 0;

                    GWeight = Convert.ToDouble(_TempWeight) / 100;
                    timer1.Stop();

                    #region Last
                    string s = ttok.CheckChallanValidForGross(txtChalanNo.Text.Trim());
                    if (s != null && s != "")
                    {
                        MessageBox.Show("CHALLAN ALREADY DONE " + s.ToUpper());
                        return;
                    }
                    #endregion

                    string Result = objGross.InsertGross(txtChalanNo.Text.Trim(), txtShiftCode.Text.Trim(), txtCounterNo.Text.Trim(), dtpDate.Value, GRTIME, txtTokenNo.Text.Trim(), txtTruckNo.Text.Trim(), GWeight.ToString(), FImagName, BImagName, IsSeqAllow.ToString(), Constr.currentuser, _CardNo, CentreJoonaFlag.ToString(), ModeGroup.ToString());
                    if (Result.Length > 0)
                    {
                        int temp;
                        if (!int.TryParse(Result, out temp))
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "ERROR:" + Result.ToString();
                            return;
                        }
                        Retry = 0;
                        txtGatePassNo.Text = Result;
                        lblError.ForeColor = Color.Green;
                        lblError.Text = "GROSS DONE GROSS SLIP NO IS " + Result;
                        #region Speak Weight
                        string wtq1 = ""; string chkwt = "";
                        double wt = Convert.ToDouble(_TempWeight) / 100;
                        string swt = VibrantLib.utility.utility.AddDecimal(Convert.ToDecimal(wt));
                        string wtq = swt.Substring(0, swt.IndexOf('.'));
                        if (wtq.Length > 2)
                        {
                            chkwt = wtq;
                            wtq = swt.ToString().Substring(0, 1);
                            wtq1 = swt.ToString().Substring(1, (swt.ToString().IndexOf('.')) - 1);
                        }
                        string Wq = wtq.ToString() + ".wav";
                        string Wk, ad;
                        ad = swt.ToString().Substring((swt.ToString().IndexOf('.')) + 1);
                        if (ad.ToString().Length == 1)
                        {
                            Wk = ad + "0" + ".wav";
                        }
                        else
                        {
                            Wk = ad.Substring(0, 2) + ".wav";
                        }
                        if (GWControl.KANTA_VOICE == 1)
                        {
                            /// Start playing "how much weight on weight indicator"
                            /// 
                            if (GWControl.MANUAL_WEIGHT_SPEAK == 1)
                            {
                                if (chkwt.Length > 2 && Convert.ToInt32(wtq1) > 0)
                                {
                                    Wq = wtq.ToString() + ".wav";
                                    string wq1 = wtq1.ToString() + ".wav";
                                    speaker.Speak(@"WAV\weigh done.wav", @"WAV\TotalVeWeight.wav", @"WAV\Common\" + Wq, @"WAV\Hun100.wav", @"WAV\Common\" + wq1, @"WAV\kuntal.wav", @"WAV\Common\" + Wk, @"WAV\kilo.wav", @"WAV\kripya kanta khali karen.wav");
                                }
                                else
                                {
                                    if (chkwt.Length > 2)
                                    {
                                        Wq = wtq.ToString() + ".wav";
                                        speaker.Speak(@"WAV\weigh done.wav", @"WAV\TotalVeWeight.wav", @"WAV\Common\" + Wq, @"WAV\Hun100.wav", @"WAV\kuntal.wav", @"WAV\Common\" + Wk, @"WAV\kilo.wav", @"WAV\kripya kanta khali karen.wav");
                                    }
                                    else
                                    {
                                        speaker.Speak(@"WAV\weigh done.wav", @"WAV\TotalVeWeight.wav", @"WAV\Common\" + Wq, @"WAV\kuntal.wav", @"WAV\Common\" + Wk, @"WAV\kilo.wav", @"WAV\kripya kanta khali karen.wav");
                                    }
                                }
                            }
                            else
                            {
                                speaker.Speak(@"WAV\weigh done.wav", @"WAV\kripya kanta khali karen.wav");
                            }
                        }
                        #endregion
                        string Aweight = _TempWeight;
                        txtGrossWT.Text = wt.ToString("0.00");
                        txtGrossTime.Text = D_GRTIME;
                        DongaUpdate();
                        UpdateLastData();
                        if (GWControl.AUDIT_LOG_IMPLEMENT == 1)
                        {
                            int wkg, txtnumber, Cardmode;
                            int.TryParse(Aweight, out wkg);
                            int.TryParse(txtTokenNo.Text.Trim(), out txtnumber);
                            string mg = AssCardNo.GetCardModebyCardNumber(_CardNo);
                            int.TryParse(mg, out Cardmode);
                            decimal Qtls = (decimal)wkg / 100;
                            GWControl.InsertAUDIT_TXN(txtnumber.ToString(), "2", Qtls.ToString(), txtCounterNo.Text.Trim(), Constr.currentuser, _CardNo.ToString(), Cardmode.ToString());
                            IsAuditLog = false;

                        }
                        // speaker.Speak(@"WAV\weigh done.wav");
                        CardNo = "";
                        groupBox1.Enabled = false;
                        panel2.Visible = true;
                        Wtvalue = true;
                        card = false;
                        IsReset = true;
                        GreenBtnPrassed = false;
                        btnSave.Enabled = false;
                        // Thread.Sleep(TimeSpan.FromSeconds(15));
                        if (GWControl.ALLOW_PRINT_TGROSS >= 1)
                        {
                        RePrint:
                            string Query = "SELECT * FROM VIEW_TGROSS_PRINT where t_gatepass=" + Result;
                            DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                            if (PurchyData != null && PurchyData.Rows.Count == 0)
                            {
                                MessageBox.Show("Data Not Found");
                                return;
                            }
                            GWControl Ctrl = new GWControl();
                            Ctrl.GetPurchyData(5, PurchyData);
                            if (GWControl.ALLOW_PRINT_TGROSS == 2)
                            {
                                DialogResult DRes = MessageBox.Show("Do You Want to Reprint?", "Print Confirmation", MessageBoxButtons.YesNo);
                                if (DRes == DialogResult.Yes)
                                {
                                    goto RePrint;
                                }
                            }
                        }         
                        //timer1.Interval = 1000 * 15;
                        if (!timer1.Enabled)
                        {
                            timer1.Start();
                            timer1willstart = 1;
                        }
                    }
                    else
                    {
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "ERROR:" + Result.ToString();
                    }
                }

            }
            catch (Exception ex)
            {
                string data = ex.Message;
                if (data.ToLower().Contains("unique") && Retry < 13)
                {
                    Retry = Retry + 1;
                    goto RetryInsert;
                }
                lblError.ForeColor = Color.Red;
                lblError.Text = "ERROR: WEIGHT NOT DONE";
                // speaker.Speak(@"WAV\weight no done.wav");
                if (port.IsOpen)
                    port.Close();
                if (timer1.Enabled)
                    timer1.Stop();

                MessageBox.Show(ex.ToString() + " Retry Times" + Retry);
            }
            finally
            {
                F10KeyPressCounter = 0;
            }
        }
        private void CardFirst()
        {
            #region timer code
            if (!soundplaying && !GreenBtnPrassed)
            {
                lblError.Text = "";
                try
                {
                    timer1.Stop();
                    #region CheckCamera
                    if (CameraMode == 1 || CameraMode == 3)
                    {
                        if (!axVLCPlugin21.playlist.isPlaying)
                        {
                            axVLCPlugin21_StreamStopped();
                            return;
                        }
                    }
                    if (CameraMode == 2 || CameraMode == 3)
                    {
                        if (!axVLCPlugin22.playlist.isPlaying)
                        {
                            axVLCPlugin22_StreamStopped();
                            return;
                        }
                    }
                    #endregion
                    string TempS = "";
                    if (s == null || s == "")
                    {
                        lblGrossWT.ForeColor = Color.Red;
                        //lblGrossWT.Text = "0" + "  KG";
                        lblGrossWT.Text = "INVALID";
                        return;
                    }
                    double TDouble = 0;
                    if (!Double.TryParse(s, out TDouble))
                    {
                        return;
                    }
                    else if (TDouble < 0)
                    {
                        lblGrossWT.ForeColor = Color.Red;
                        lblGrossWT.Text = TDouble + "  KG";
                        txtGrossWT.Text = "0";
                        return;
                    }
                    else
                    {
                        TempS = s;
                    }
                    if (panl1.Visible == false)
                    {
                        panl1.Visible = true;
                    }
                    if (GreenBtnPrassed)
                    {
                        return;
                    }
                    int _TEMPV = Convert.ToInt32(TempS) - Convert.ToInt32(PWt);
                    //if (PWt == TempS || Convert.ToInt32(PWt) + 5 >= Convert.ToInt32(TempS) || Convert.ToInt32(PWt) - 5 >= Convert.ToInt32(TempS))
                    if (_TEMPV >= -5 && _TEMPV <= 5)
                    {
                        CountSWt++;
                        CountSWt = CountSWt > 500 ? 500 : CountSWt;
                    }
                    else
                    {
                        CountSWt = 0;

                    }
                    PWt = TempS;
                    lblGrossWT.Text = TempS + "  KG";
                    if (CountSWt > 30 && TempS != "0")
                    {
                        if (!card)
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "KRIPYA KANTA KHALI KAREN";
                            //speaker.Speak(@"WAV\kripya kanta khali karen.wav");
                            return;
                        }
                        if (Double.TryParse(TempS, out TDouble))
                        {
                            txtGrossWT.Text = TempS;
                        }
                        else
                        {
                            return;
                        }
                        if (GWControl.AUDIT_LOG_IMPLEMENT == 1 & IsAuditLog)
                        {
                            int wkg, txtnumber;
                            int.TryParse(TempS, out wkg);
                            int.TryParse(txtTokenNo.Text.Trim(), out txtnumber);
                            if (wkg >= GWControl.AUDIT_MINIMUM_WEIGHT_IN_KG)
                            {
                                decimal Qtls = (decimal)wkg / 100;
                                GWControl.InsertAUDIT_TXN(txtnumber.ToString(), "2", Qtls.ToString(), txtCounterNo.Text.Trim(), Constr.currentuser, "0", "0");
                                IsAuditLog = false;
                            }
                        }
                        lblGrossWT.ForeColor = Color.Green;
                    }
                    else
                    {
                        if (TempS == "0")
                        {
                            txtGrossWT.Text = "0";
                        }
                        lblGrossWT.ForeColor = Color.Red;
                    }

                    if (lblLastGrossslip.Text.Trim().Length > 0 && Convert.ToInt32(TempS) == 0)
                    {
                        CountSWt = 500;
                    }
                    if (CountSWt > 20 && Convert.ToInt32(TempS) == 0 && Wtvalue == true)
                    {
                        groupBox1.Enabled = true;
                        panel5.Visible = false;
                        card = true;
                        /// calling for next vahicel
                        if (IsReset)
                        {
                            AllReset();
                            txtTokenNo.Text = "";
                            IsReset = false;
                            btnSave.Enabled = true;
                            txtTokenNo.Focus();
                        }
                        if (CountSWt < 25 && txtTokenNo.Text.Trim().Length == 0)
                        {
                            txtTokenNo.Focus();
                        }
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "KRIPYA APNA VAHAN KANTE PAR CHADYEN";
                        //speaker.Speak(@"WAV\kripya apna vahan kante pr chadyen.wav");
                        IsAuditLog = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    AllReset();
                    txtTokenNo.Text = "";

                }
                finally
                {
                    if (timer1willstart == 1)
                        timer1.Start();
                }
            }
            #endregion
        }
        private void TraficLightControl()
        {
            try
            {
                if (GWControl.KANTA_TRAFFICLIGHT_PORT.Trim() != "" && GWControl.CENTRE_GROSS_TRAFFIC_LIGHT == 1)
                {
                    if (TraficLightPort.IsOpen)
                    {
                        TraficLightPort.Write(RED_LIGHT_ON.ToString());
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        #endregion

        #region SimpleEvent
        private void WeightRead_Tick(object sender, EventArgs e)
        {
            //StreamReader sr = new StreamReader("weight.txt");
            //s = sr.ReadToEnd();
            //sr.Close();
            if (GWControl.DIGITIZER_ONLINE == 2 && GWControl.KANTA_DIGITIZER_OFFLINE == 1)
            {
                s = txtMweight.Text.Trim() == "" ? "0" : txtMweight.Text.Trim();
            }
            timer1.Interval = 100;
            if (s != null && s != "")
            {
                CardFirst();
            }
        }
        private void UpdateLastData()
        {
            lblLastGrossslip.Text = txtGatePassNo.Text.Trim();
            lblLastChallanNo.Text = txtChalanNo.Text.Trim();
            lblLastTokenNo.Text = txtTokenNo.Text.Trim();
            lblLastCentreCode.Text = txtCenterCode.Text.Trim();
            lblLastCentreName.Text = txtCenterName.Text.Trim();
            if (GWControl.FACTORY_CODE == 50)
            {
                lblLastGrossWeight.Text = "YYY";
            }
            else
            {
                lblLastGrossWeight.Text = txtGrossWT.Text.Trim();
            }            
            lblLastTranscode.Text = txtTranCode.Text.Trim();
            lblLastTransName.Text = txttranName.Text.Trim();
            lblLastTruck.Text = txtTruckNo.Text.Trim();
        }
        void DongaUpdate()
        {
            try
            {
                DataRow dr = Gross.getDongaCount();
                if (dr != null)
                {
                    int _DCart, _Dtrolley, _DTractorCart, _Dcentretrucks, _Dcentretrala;
                    int.TryParse(dr["cart"].ToString(), out _DCart);
                    int.TryParse(dr["trolley"].ToString(), out _Dtrolley);
                    int.TryParse(dr["tactorcart"].ToString(), out _DTractorCart);
                    int.TryParse(dr["centretrucks"].ToString(), out _Dcentretrucks);
                    int.TryParse(dr["centretrala"].ToString(), out _Dcentretrala);
                    lblnosofcart.Text = _DCart.ToString() + "/" + (GWControl.PURCHASE_MAXIMUM_CART_AT_DONGA - _DCart);
                    lblnosoftrolley.Text = _Dtrolley.ToString() + "/" + (GWControl.PURCHASE_MAXIMUM_TROLLEY_AT_DONGA - _Dtrolley);
                    lblnosoftactorcart.Text = _DTractorCart.ToString() + "/" + (GWControl.PURCHASE_MAXIMUM_TRACTORCART_AT_DONGA - _DTractorCart);
                    lblnosoftruck.Text = _Dcentretrucks.ToString() + "/" + (GWControl.CENTRE_MAXIMUM_TRUCK_AT_DONGA - _Dcentretrucks);
                    lblnosoftrala.Text = _Dcentretrala.ToString() + "/" + (GWControl.CENTRE_MAXIMUM_TRALA_AT_DONGA - _Dcentretrala);
                    if (_DCart < GWControl.PURCHASE_MAXIMUM_CART_AT_DONGA)
                    {
                        lblnosofcart.ForeColor = Color.Green;
                        lblnosofcart_Heading.ForeColor = Color.Green;
                    }
                    else
                    {
                        lblnosofcart.ForeColor = Color.Red;
                        lblnosofcart_Heading.ForeColor = Color.Red;
                    }
                    if (_Dtrolley < GWControl.PURCHASE_MAXIMUM_TROLLEY_AT_DONGA)
                    {
                        lblnosoftrolley.ForeColor = Color.Green;
                        lblnosoftrolley_Heading.ForeColor = Color.Green;
                    }
                    else
                    {
                        lblnosoftrolley.ForeColor = Color.Red;
                        lblnosoftrolley_Heading.ForeColor = Color.Red;
                    }

                    if (_DTractorCart < GWControl.PURCHASE_MAXIMUM_TRACTORCART_AT_DONGA)
                    {
                        lblnosoftactorcart.ForeColor = Color.Green;
                        lblnosoftactorcart_Heading.ForeColor = Color.Green;
                    }
                    else
                    {
                        lblnosoftactorcart.ForeColor = Color.Red;
                        lblnosoftactorcart_Heading.ForeColor = Color.Red;
                    }


                    if (_Dcentretrucks < GWControl.CENTRE_MAXIMUM_TRUCK_AT_DONGA)
                    {
                        lblnosoftruck.ForeColor = Color.Green;
                        lblnosoftruck_Heading.ForeColor = Color.Green;
                    }
                    else
                    {
                        lblnosoftruck.ForeColor = Color.Red;
                        lblnosoftruck_Heading.ForeColor = Color.Red;
                    }

                    if (_Dcentretrala < GWControl.CENTRE_MAXIMUM_TRALA_AT_DONGA)
                    {
                        lblnosoftrala.ForeColor = Color.Green;
                        lblnosoftrala_Heading.ForeColor = Color.Green;
                    }
                    else
                    {
                        lblnosoftrala.ForeColor = Color.Red;
                        lblnosoftrala_Heading.ForeColor = Color.Red;
                    }
                    if (GWControl.CENTRE_MAXIMUM_TRALA_AT_DONGA == 0)
                    {
                        lblnosoftrala.Visible = false;
                        lblnosoftrala_Heading.Visible = false;
                    }
                    if (GWControl.PURCHASE_MAXIMUM_TRACTORCART_AT_DONGA == 0)
                    {
                        lblnosoftactorcart.Visible = false;
                        lblnosoftactorcart_Heading.Visible = false;
                    }
                }
                else
                {
                    lblnosofcart.Text = "";
                    lblnosoftrolley.Text = "";
                    lblnosoftruck.Text = "";
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        //void speaker_OnPlayStarted(object sender, PlayEventArgs e)
        //{
        //    soundplaying = true;
        //    playingplayer = e.PlayingPlayer;
        //}
        //void speaker_OnPlayComplete(object sender, PlayEventArgs e)
        //{
        //    soundplaying = false;
        //    playingplayer = e.PlayingPlayer;
        //}
        private void port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                digitizer.getWeight(port, GWControl.KANTA_DIGITIZERTYPE, out s);
                ReadWeightflg = true;
            }
            catch (Exception ex)
            {
                ReadWeightflg = false;
                System.IO.File.AppendAllText("ErrorLog.txt", ex.Message + Environment.NewLine);
            }
        }
        private bool validate()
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
                errorProvider1.SetError(txtCenterCode, "Enter Valid Center");
                isvalidate = false;
            }
            if (txtShiftCode.Text == "")
            {
                errorProvider1.SetError(txtShiftCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTranCode.Text == "")
            {
                errorProvider1.SetError(txtTranCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txttranName.Text == "")
            {
                errorProvider1.SetError(txtTranCode, "Enter Valid Transporter");
                isvalidate = false;
            }

            if (txtTruckNo.Text == "")
            {
                errorProvider1.SetError(txtTruckNo, "Cannot Be Blank");
                isvalidate = false;
            }

            if (txtTokenNo.Text == "")
            {
                errorProvider1.SetError(txtTokenNo, "Cannot Be Blank");
                isvalidate = false;
            }
            //if (txtDriverName.Text == "")
            //{
            //    errorProvider1.SetError(txtDriverName, "Cannot Be Blank");
            //    isvalidate = false;
            //}
            if (txtChalanNo.Text == "")
            {
                errorProvider1.SetError(txtChalanNo, "Cannot Be Blank");
                isvalidate = false;
            }
            return isvalidate;
        }

        public void AllReset()
        {
            txtTruckNo.Text = "";
            txtTranCode.Text = "";
            txtBindingFlag.Text = "";
            txtCenterClerk.Text = "";
            txtManualTokenNo.Text = "";
            txtDepTime.Text = "";
            txtArrivalTime.Text = "";
            cbNillTrip.SelectedIndex = 0;
            cbPlotNill.SelectedIndex = 0;
            txtCenterBalance.Text = "";
            txtBindingFlag.Text = "";
            txtDriverName.Text = "";
            txtChalanNo.Text = "";
            txtModeOfSupp.Text = "";
            txtSuppName.Text = "";
            txtLoaderCode.Text = "";
            txtLoaderName.Text = "";
            dtpArrivalDate.Value = new DateTime(2001, 1, 1);
            dtpDispatchDate.Value = new DateTime(2001, 1, 1);
            txtCenterCode.Text = "";
            txtCenterName.Text = "";
            txtGrossTime.Text = "";
            txtGrossWT.Text = "";
            txtGatePassNo.Text = "";
            txtClerkName.Text = "";
            txttranName.Text = "";
            txtCaneType.Text = "";
        }
        private void PushButton_Tick(object sender, EventArgs e)
        {
        }
        private void GrossWeighment_FormClosed(object sender, FormClosedEventArgs e)
        {
            port.Close();
        }
        public MGrossWeighment()
        {
            GWControl.SetData(0);
            if (GWControl.KANTA_XP_SYSTEM == 1)
            {
                System.IO.File.WriteAllText("vibclose.txt", "");
                System.Diagnostics.Process.Start("CloseError.exe");
            }
            InitializeComponent();
        }


        private void dongatimer_Tick(object sender, EventArgs e)
        {
            dongatimer.Stop();
            try
            {
                DongaUpdate();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                dongatimer.Interval = 1000 * 10;
                dongatimer.Start();
            }
        }
        #endregion

        #region  NotUsed

        private void txtCutwt_Click(object sender, EventArgs e)
        {
            TextBox t = (TextBox)sender;
            t.SelectAll();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int WCO;
            int.TryParse(s, out WCO);
            if (WCO == 0)
            {
                this.Close();
            }
        }


        //private void txtTranCode_TextChanged(object sender, EventArgs e)
        //{
        //    txttranName.Text = "";
        //    if (txtTranCode.Text.Length > 0)
        //    {
        //        txttranName.Text = trans.GetTransportName(txtTranCode.Text.Trim());
        //    }
        //}

        //private void txtCenterClerk_TextChanged(object sender, EventArgs e)
        //{
        //    txtClerkName.Text = "";
        //    if (txtCenterClerk.Text.Length > 0)
        //    {
        //        txtClerkName.Text = clerk.GetUserName(txtCenterClerk.Text.Trim());
        //    }
        //}

        private void txtcenterbal_Click(object sender, EventArgs e)
        {
            TextBox t = (TextBox)sender;
            t.SelectAll();
        }

        private void PrintTokenNo()
        {
            DataSet Dset = null;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                DataTable dt = objGross.GetGrossSlipNO(txtGatePassNo.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    //FileStream fs2 = new FileStream("PrintTTGross.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);

                    //StreamWriter sr2;
                    //string gCode = dt.Rows[0]["tg_center_code"].ToString().Trim() + "/" + dt.Rows[0]["c_name"].ToString().Trim();
                    //string trCodeName = dt.Rows[0]["tg_clerk"].ToString().Trim() + "/" + dt.Rows[0]["u_name"].ToString().Trim();
                    //sr2 = new StreamWriter(fs2);
                    //sr2.WriteLine("                           RANA SUGARS LTD.. KARIMGANJ                                     ");
                    //sr2.WriteLine("             *  T R U C K   G R O S S   W E I G H M E N T   S I L P*                       ");
                    //sr2.WriteLine("                                                                                           ");
                    //sr2.WriteLine("===========================================================================================");
                    //sr2.WriteLine("  Year             : 2017-2018        Date          : " + DateTime.Now.ToString("dd/MM/yyyy").PadRight(10) + "  Time : " + DateTime.Now.ToShortTimeString() + "");
                    //sr2.WriteLine("  Truck Number     : " + dt.Rows[0]["tg_truck_no"].ToString().Trim().PadRight(15) + "  Gate Pass No. : " + dt.Rows[0]["tg_gate_pass_no"].ToString().Trim() + "");
                    //sr2.WriteLine("                                                                                           ");
                    //sr2.WriteLine("  Centre Code/Name : " + gCode.Trim().PadRight(25) + "  Challan       : " + dt.Rows[0]["tg_chalan_no"].ToString().Trim() + "");
                    //sr2.WriteLine("  Centre Clark     : " + trCodeName.Trim().PadRight(25) + "  Category      : " + dt.Rows[0]["tg_cane_type"].ToString().Trim() + "");
                    //sr2.WriteLine("  Gross Wt.        : " + dt.Rows[0]["tg_gross_Weight"].ToString().Trim().PadRight(25) + "  Billa  Number : " + dt.Rows[0]["tg_billno"].ToString().Trim() + "");
                    //sr2.WriteLine("                                                                                                     ");
                    //sr2.WriteLine("                                                                                                     ");
                    //sr2.WriteLine("      Signature Weighment Clark                                 Sig. Checking Clerk        ");
                    //sr2.WriteLine("                                                                                           ");
                    //sr2.WriteLine("===========================================================================================");
                    //sr2.WriteLine("                              To be filled by Gatekeeper                                   ");
                    //sr2.WriteLine("                                                                                           ");
                    //sr2.WriteLine("  Serial No        :                                                                       ");
                    //sr2.WriteLine("  Date & Time      :                                                                       ");
                    //sr2.WriteLine("  Signature        :                                                                       ");
                    //sr2.Close();
                    //fs2.Close();
                    //Cursor.Current = Cursors.Default;
                    //PrintToPrint();
                    //Weighments.FrmPrint frmprint = new Weighments.FrmPrint();
                    //Weighments.CrpeToken crReport = new Weighments.CrpeToken();
                    //frmprint.crystalReportViewer1.ReportSource = crReport;
                    //frmprint.crystalReportViewer1.RefreshReport();
                    //frmprint.ShowDialog();
                    //Cursor.Current = Cursors.Default;

                    StringBuilder strb = new StringBuilder();
                    string gCode = dt.Rows[0]["tg_center_code"].ToString().Trim() + "/" + dt.Rows[0]["c_name"].ToString().Trim();
                    string trCodeName = dt.Rows[0]["tg_clerk"].ToString().Trim() + "/" + dt.Rows[0]["u_name"].ToString().Trim();
                    string Header = season.GetUnitName();
                    strb.Append("                       " + Header.PadRight(34) + "                      ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("           *  T R U C K   G R O S S   W E I G H M E N T   S I L P*             ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("===============================================================================");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Year             : 2017-2018        Date         : " + DateTime.Now.ToString("dd/MM/yyyy").PadRight(10) + "  Time : " + DateTime.Now.ToShortTimeString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Truck Number     : " + dt.Rows[0]["tg_truck_no"].ToString().Trim().PadRight(15) + "  Gate Pass No. : " + dt.Rows[0]["tg_gate_pass_no"].ToString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Centre Code/Name : " + gCode.Trim().PadRight(20) + "  Challan       : " + dt.Rows[0]["tg_chalan_no"].ToString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Centre Clerk     : " + trCodeName.Trim().PadRight(20) + "  Category      : " + dt.Rows[0]["tg_cane_type"].ToString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Gross Wt.        : " + dt.Rows[0]["tg_gross_Weight"].ToString().Trim().PadRight(20) + "  Billa  Number : " + dt.Rows[0]["tg_billno"].ToString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      Signature Weighment Clerk                     Sig. Checking Clerk        ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("===============================================================================");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                        To be filled by Gatekeeper                             ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Serial No        :                                                           ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Date & Time      :                                                           ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Signature        :                                                           ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    VibrantLib.print.Printtolpt.Print(strb.ToString());
                    Cursor.Current = Cursors.Default;
                }
                else
                {
                    MessageBox.Show("Data Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (Dset != null) Dset = null;
                Cursor.Current = Cursors.Default;
            }
        }


        private void PrintToPrint()
        {
            fileToPrint = new System.IO.StreamReader("PrintTTGross.txt");
            printFont = new System.Drawing.Font("Lucida Console", 12);
            var lineCount = File.ReadAllLines("PrintTTGross.txt").Length;
            printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("PaperA4", 1000, 700);
            DialogResult dr = printDialog1.ShowDialog();
            if (dr == System.Windows.Forms.DialogResult.OK)
            {
                printDocument1.Print();
            }
            fileToPrint.Close();
        }



        public decimal TruncateDecimal(decimal value, int precision)
        {
            decimal step = (decimal)Math.Pow(10, precision);
            int tmp = (int)Math.Truncate(step * value);
            return tmp / step;
        }

        private void txtCaneCateg_TextChanged(object sender, EventArgs e)
        {
            //txtcbCaneType.Text = "";
            //if (txtCaneCateg.Text.Trim().Length > 0)
            //{
            //    txtcbCaneType.Text = canet.GetCaneType(txtCaneCateg.Text.Trim());
            //}
        }

        private void txtChalanNo_Leave(object sender, EventArgs e)
        {
            if (txtChalanNo.Text.Length > 0)
            {
                if (txtChalanNo.Text != ChallanNumber)
                {
                    MessageBox.Show("Invalid Challan");
                    txtChalanNo.Text = "";
                    txtChalanNo.Focus();
                }
                else
                {

                }
            }

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            DongaUpdate();
        }

        private void groupBox1_EnabledChanged(object sender, EventArgs e)
        {
            BoldControlText();
        }

        private void panl1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            float yPos = 0f;
            int count = 0;
            float leftMargin = 0;
            float topMargin = 25;
            string line = null;
            float linesPerPage = e.MarginBounds.Height / printFont.GetHeight(e.Graphics);
            while (count < linesPerPage)
            {
                line = fileToPrint.ReadLine();
                if (line == null)
                {
                    break;
                }
                yPos = topMargin + count * printFont.GetHeight(e.Graphics);
                e.Graphics.DrawString(line, printFont, Brushes.Black, leftMargin, yPos, new StringFormat());
                count++;
            }
            if (line != null)
            {
                e.HasMorePages = true;
            }
        }


        #endregion
    }
}
