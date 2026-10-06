using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
//using System.Media;
using System.Text;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Speech;

namespace CaneDevelopment.Weighment
{
    public partial class MPurchaseGrossCaneWeighment_Gola : SForm
    {
        #region Object Creation
        VibrantLib.Classes.Weighment.PurGross Gross = new VibrantLib.Classes.Weighment.PurGross();
        VibrantLib.Classes.Weighment.TGT tgt = new VibrantLib.Classes.Weighment.TGT();
        VibrantLib.Classes.Weighment.PurTokenCaneWt tok = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.Weighment.PurTokenCaneWt token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        VibrantLib.Classes.Grower gro = new VibrantLib.Classes.Grower();
        DigitizerType digitizer = new DigitizerType();
        VibrantLib.Classes.Cane cane = new Cane();
        VibrantLib.Classes.Varity varity = new Varity();
        VibrantLib.Classes.ModeOfSupply Mod = new ModeOfSupply();
        VibrantLib.Classes.Season season = new Season();
        VibrantLib.Classes.CropCondition CropCon = new CropCondition();
        VibrantLib.Classes.ActivitySmall Acti = new ActivitySmall();
        SerialPort port = new SerialPort();
        Speaker speaker = new Speaker();
        System.IO.StreamReader fileToPrint;
        System.Drawing.Font printFont;

        #endregion

        #region Variable creation
        bool GreenBtnPrassed = false;
        bool Wtvalue = false; VibrantLib.Server.Command cmd = null;
        string btn = "0";
        public string s = "";
        int CountSWt = 0; string PWt = "0";
        string FImagName = " ", BImagName = " "; string Unicode = "";
        string Grow = "";
        string MaxWt = "0.00"; string MinWt = "0.00";
        string CardNo = "";
        bool soundplaying = false;
        int LastWeigtReadTime = 0;
        //  SoundPlayer playingplayer = null;
        public static int CameraMode = 0;
        public static int Mode_Seq_Free = 0;
        public static string _CardNo = "";
        public bool card = false;
        int timer1willstart = 1, Retry = 0;
        string tokNO = ""; DateTime tokDatetime; string TokImageF = ""; string TokImageB = ""; string ModeGroup = "0"; int IsSeqAllow = 0;
        public static bool IsAuditLog = true, IsReset = false;
        string GrowerCode = "", GrowerName = "", GrowerFather = "";
        public static bool ReadWeightflg = false;
        public static bool F10KeyPress = false;
        public static string _SubDelMode = "0";
        int KACHA_NO_UPDATE = 0;
        int OverWeight_Table = 0;
        int OverWeight_Found = 0;
        string istype = "";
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
                Panl1.Visible = false;
                //speaker.Speak(@"WAV\contact to IT to repair camera.wav");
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
                Panl1.Visible = false;
                lblError.ForeColor = Color.Red;
                lblError.Text = "CAMERA NOT WORKING";
                // speaker.Speak(@"WAV\contact to IT to repair camera.wav");
            }
        }
        void axVLCPlugin22_StreamStarted()
        {
            axVLCPlugin22.Visible = true;
        }
        #endregion

        #region SpeakerEvent
        //void speaker_OnPlayComplete(object sender, PlayEventArgs e)
        //{
        //    soundplaying = false;
        //    playingplayer = e.PlayingPlayer;
        //}
        //void speaker_OnPlayStarted(object sender, PlayEventArgs e)
        //{
        //    soundplaying = true;
        //    playingplayer = e.PlayingPlayer;
        //}
        #endregion

        #region Main Code      
        private void PurchaseGrossCaneWeighment_Load(object sender, EventArgs e)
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

            label30.Text = "WEIGHTPORT(Gola):" + GWControl.KANTA_WEIGHTPORTNAME.ToString() + "   LPT:" + GWControl.KANTA_LPTPURCHASE.ToString();
            PBTF.Image = null;
            PBTB.Image = null;
            btnExitGatepass.Visible = false;
            DataSet dttm = CropCon.getTractorMake();
            CBTrolleyMake.DataSource = dttm.Tables[0];
            CBTrolleyMake.DisplayMember = "TM_NAME";
            if (CBTrolleyMake.Items.Count > 0) CBTrolleyMake.SelectedIndex = 0;
            san_form1.start();
            Wtvalue = true;
            if (GWControl.DIGITIZER_ONLINE != 1 || GWControl.KANTA_DIGITIZER_OFFLINE == 0)
            {
                txtMweight.Visible = false;
            }
            if (card)
            {
                groupBox3.Enabled = true;
                panel2.Visible = false;
            }
            else
            {
                groupBox3.Enabled = false;
                panel2.Visible = true;
            }
            string Mess = "";
            if (GWControl.KANTA_COUNTERNO != 0)
            {
                txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
                if (GWControl.KANTA_PGROSS != 1)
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
            if (GWControl.PURCHASE_MAXIMUM_CART_OR_TROLLEY_AT_DONGA_IMPLEMENT == 2)
            {
                groupBox4.Text = "AT DONGA(COUNTER WISE LIMIT)";
            }
            else
            {
                groupBox4.Text = "AT DONGA(MIX LIMIT)";
            }
            txtCutwt.Visible = false;
            if (GWControl.UGC_IMPLEMENT == 1)
            {
                //lblUnicode.Visible = true;
                //txtUnicode.Visible = true;
                txtUnicode.TabStop = true;
                txtGrowerCode.Enabled = false;
                txtGrowerCode.TabStop = false;
                //lblGrowUnicode.Visible = true;
            }
            else
            {
                //lblUnicode.Visible = false;
                //txtUnicode.Visible = false;
                txtUnicode.TabStop = false;
                txtUnicode.Enabled = false;
                //lblGrowUnicode.Visible = false;
            }
            if (GWControl.FACTORY_CODE == 50)
            {
                txtVarietyCode.Enabled = true;
                if (GWControl.VARIETY_CHECKER_IMPLEMENT != 0)
                {
                    txtVarietyCheckerCode.Enabled = true;
                }
                if (GWControl.KACHA_TOKEN_IMPLEMENT != 0)
                {
                    txtManualTokenNo.Enabled = true;
                }
                if (GWControl.FACTORY_VEHCLE_NO_IMPLEMENT == 1)
                {
                    txtFactoryVehcleNo.Enabled = true;
                }
                txtCanetypeCode.Enabled = true;
            }
            if (GWControl.F10_ACTIVE == 1)
            {
                this.KeyDown += MPurchaseGrossCaneWeighment_KeyDown;
            }
            else
            {
                this.KeyDown -= MPurchaseGrossCaneWeighment_KeyDown;
            }

            DataSet dt = CropCon.getcropNames();
            CmbCaneQuality.DataSource = dt.Tables[0];
            CmbCaneQuality.DisplayMember = "cc_Name";
            CmbCaneQuality.ValueMember = "cc_code";
            CmbCaneQuality.SelectedIndex = 3;


            BoldControlText();
            txtTokenNo.Focus();
        }

        private void MPurchaseGrossCaneWeighment_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F10)
            {
                F10KeyPress = true;
                btnProceed_Click(btnProceed, new EventArgs());
            }
        }

        void BoldControlText()
        {
            try
            {
                if (!groupBox2.Enabled)
                {
                    return;
                }
                foreach (Control item in groupBox2.Controls)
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


        private void txtTokenNo_TextLeave(object sender, EventArgs e)
        {
            btnExitGatepass.Visible = false;
            if (txtTokenNo.Text == "")
            {
                AllReset();
                return;
            }
            string sd = Gross.CheckTokenduplicate(txtTokenNo.Text.Trim());
            if (sd != "" && sd != null)
            {
                // speaker.Speak(@"WAV\CardAllRaedyWT.wav");
                MessageBox.Show("THIS TOKEN FOUND IN GROSS");
                txtTokenNo.Text = "";
                CardNo = "";
                txtTokenNo.Focus();
                AllReset();
                return;
            }
            DataTable dt = token.GetTokenDetail1(txtTokenNo.Text.Trim());
            OverWeight_Table = 0;
            if (dt.Rows.Count <= 0)
            {
                dt = token.GetTokenDetail1_OverWeight(txtTokenNo.Text.Trim());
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
                OverWeight_Table = 1;
            }
            tokDatetime = Convert.ToDateTime(dt.Rows[0]["TK_DATE_TIME"].ToString());
            ModeGroup = dt.Rows[0]["MD_GROUP"].ToString();
            txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
            MaxWt = dt.Rows[0]["md_maxqty"].ToString();
            MinWt = dt.Rows[0]["md_min_Gr"].ToString();
            _SubDelMode = "0";
            if (GWControl.SubDelMode == 1)
            {
                DataRow drSubdel = Gross.GetSubModeData(txtTokenNo.Text.Trim(), OverWeight_Table);
                if (drSubdel == null)
                {
                    lblError.Text = "SUB DEL MODE DATA NOT FOUND";
                    MessageBox.Show(lblError.Text);
                    txtTokenNo.Text = "";
                    CardNo = "";
                    txtTokenNo.Focus();
                    AllReset();
                    return;
                }
                txtSubmode.Text = drSubdel["MD_NAME"].ToString();
                _SubDelMode = drSubdel["MD_CODE"].ToString();
                MaxWt = drSubdel["md_maxqty"].ToString();
                MinWt = drSubdel["md_min_Gr"].ToString();
            }
            Grow = dt.Rows[0]["TK_GROWER"].ToString();
            int.TryParse(dt.Rows[0]["MD_SEQ_FREE"].ToString(), out Mode_Seq_Free);
            txtIndent.Text = dt.Rows[0]["TK_INDNO"].ToString();
            tokNO = dt.Rows[0]["TK_NO"].ToString();
            txtVillCode.Text = dt.Rows[0]["TK_VILL"].ToString();
            txtVillName.Text = dt.Rows[0]["V_NAME"].ToString();
            GrowerCode = dt.Rows[0]["TK_GROWER"].ToString();
            GrowerName = dt.Rows[0]["G_NAME"].ToString();
            GrowerFather = dt.Rows[0]["G_FATHER"].ToString();
            Unicode = dt.Rows[0]["G_UNIQUE_CODE"].ToString();
            //txtGrowerCode.Text = GrowerCode;
            //txtGrowerName.Text = GrowerName;
            //txtSoHo.Text = GrowerFather;
            //txtCategCode.Text = dt.Rows[0]["TK_CATEG"].ToString();
            //txtCategName.Text = dt.Rows[0]["CATEGNAME"].ToString();
            txtVarietyCode.Text = dt.Rows[0]["TK_VAR"].ToString();
            txtVarietyName.Text = dt.Rows[0]["VR_NAME"].ToString();
            txtCanetypeCode.Text = dt.Rows[0]["TK_RP"].ToString();
            txtCaneTypeName.Text = dt.Rows[0]["RPNAME"].ToString();
            //txtCaneQualityCode.Text = dt.Rows[0]["TK_QUALITY"].ToString();
            //txtCaneQualityName.Text = dt.Rows[0]["CONDITIONNAME"].ToString();
            txtModeOfSupp.Text = dt.Rows[0]["TK_MODE"].ToString();
            txtSuppName.Text = dt.Rows[0]["MD_NAME"].ToString();
            txtBindingFlag.Text = dt.Rows[0]["T_TOKEN_JOONA"].ToString();
            txtVarietyCheckerCode.Text = dt.Rows[0]["TK_VAR_C_CODE"].ToString();
            txtVarietyCheckerName.Text = dt.Rows[0]["CL_NAME"].ToString();
            txtManualTokenNo.Text = dt.Rows[0]["TK_KACHA_NO"].ToString();
            //txtTrolleyMake.Text = dt.Rows[0]["TK_TR_MAKE"].ToString();
            // CBTrolleyMake.Text = dt.Rows[0]["TK_TR_MAKE"].ToString();
            //if (GWControl.PURCHASE_GROSS_TROLLEY_MAKE_UPDATE == 1)
            //{
            //    CBTrolleyMake.Enabled = true;
            //}
            //else
            //{
            //    CBTrolleyMake.Enabled = false;
            //}
            CBTrolleyMake.Enabled = true;
            txtFactoryVehcleNo.Text = dt.Rows[0]["TK_FACT_VEH_NO"].ToString();
            TokImageF = dt.Rows[0]["TK_FIMG"].ToString();
            TokImageB = dt.Rows[0]["TK_BIMG"].ToString();
            if (GWControl.FACTORY_CODE == 50)
            {
                if (OverWeight_Table == 0)
                {
                    txtVarietyCode.Text = "";
                    txtVarietyName.Text = "";
                    txtVarietyCheckerCode.Text = "";
                    txtVarietyCheckerName.Text = "";
                    txtManualTokenNo.Text = "";
                    txtFactoryVehcleNo.Text = "";
                    txtVarietyCode.Enabled = true;
                    txtVarietyCode.ReadOnly = false;
                    txtVarietyCheckerCode.Enabled = true;
                    txtVarietyCheckerCode.ReadOnly = false;
                    txtManualTokenNo.Enabled = true;
                    txtManualTokenNo.ReadOnly = false;
                    txtFactoryVehcleNo.Enabled = true;
                    txtFactoryVehcleNo.ReadOnly = false;
                    if (ModeGroup == "1")
                    {
                        txtFactoryVehcleNo.Enabled = false;
                        txtFactoryVehcleNo.ReadOnly = true;
                    }
                }
                else
                {
                    txtVarietyCode.Enabled = false;
                    txtVarietyCheckerCode.Enabled = false;
                    txtManualTokenNo.Enabled = false;
                    txtFactoryVehcleNo.Enabled = false;
                }
            }
            txtCategCode.Enabled = false;
            string CCode = dt.Rows[0]["TK_CATEG"].ToString();
            if (CCode == "0")
            {
                istype = "BURNT";
                CmbCaneQuality.SelectedIndex = 6;
                CmbCaneQuality.Enabled = false;
            }
            else
            {
                CmbCaneQuality.SelectedIndex = 3;
                CmbCaneQuality.Enabled = true;
                istype = "";
            }

            if (Convert.ToInt32(CCode) != 0)
            {
                DataRow dr = token.getValidCateg(CCode);
                if (dr != null)
                {
                    txtCategCode.Items.Clear();

                    if (dr["ERLY_ALLOWED"].ToString() == "1")
                    {
                        txtCategCode.Items.Add("EARLY");
                        txtCategCode.Enabled = true;
                    }
                    if (dr["GEN_ALLOWED"].ToString() == "1")
                    {
                        txtCategCode.Items.Add("GENERAL");
                        txtCategCode.Enabled = true;
                    }
                    if (dr["REJ_ALLOWED"].ToString() == "1")
                    {
                        txtCategCode.Items.Add("REJECTED");
                        txtCategCode.Enabled = true;
                    }
                }
                if (txtCategCode.Items.Count > 0)
                {
                    txtCategCode.SelectedIndex = 0;
                }
            }
            else if (Convert.ToInt32(CCode) == 0)
            {
                txtCategCode.Items.Clear();
                txtCategCode.Items.Add("BURNT");
                txtCategCode.SelectedIndex = 0;
                txtCategCode.Enabled = false;
            }
            //if (GWControl.UPDATE_VARIETY_GROUP_BY_USER == 1 && istype != "BURNT")
            if (istype != "BURNT")
            {
                txtCategCode.Enabled = true;
            }
            else
            {
                txtCategCode.Enabled = false;
            }
            if (OverWeight_Table == 1)
            {
                txtCategCode.Enabled = false;
                txtCanetypeCode.Enabled = false;
                int _qcode;
                int.TryParse(dt.Rows[0]["TK_QUALITY"].ToString(), out _qcode);
                string QName = Gross.GetQName(_qcode.ToString());
                if (QName.Trim().Length > 0)
                {
                    CmbCaneQuality.Text = QName;
                }
                CmbCaneQuality.Enabled = false;
                txtVarietyCode.Text = dt.Rows[0]["TK_VAR"].ToString();
                txtVarietyName.Text = dt.Rows[0]["VR_NAME"].ToString();
                CBTrolleyMake.Text = dt.Rows[0]["TK_TR_MAKE"].ToString();
                CBTrolleyMake.Enabled = false;
            }
            #region Validation
            if (GWControl.GROSS_MODE_WEBRIDGE_VALIDATE == 1)
            {
                if (!token.CheckModeforCounter(GWControl.KANTA_COUNTERNO, txtModeOfSupp.Text, txtVillCode.Text))
                {
                    MessageBox.Show("Invalid Counter{" + GWControl.KANTA_COUNTERNO + "} For This Mode{" + txtModeOfSupp.Text + "}");
                    txtTokenNo.Text = "";
                    txtTokenNo.Focus();
                    return;
                }
            }
            if (!token.CheckExistIndent(txtIndent.Text.Trim(), 2))
            {
                MessageBox.Show("THIS INDENT ALREADY WEIGHTED ");
                txtTokenNo.Text = "";
                txtTokenNo.Focus();
                return;
            }
            IsSeqAllow = 0;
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
            txtShift.Text = GWControl.GetShift(CDate).ToString();
            BoldControlText();
            if (GWControl.UGC_IMPLEMENT == 1)
            {
                txtUnicode.Focus();
            }
            else
            {
                txtGrowerCode.Focus();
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
                        txtGrossWt.Text = "0";
                        return;
                    }
                    else
                    {
                        TempS = s;
                    }
                    if (Panl1.Visible == false)
                    {
                        Panl1.Visible = true;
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
                            // speaker.Speak(@"WAV\kripya kanta khali karen.wav");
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
                                GWControl.InsertAUDIT_TXN(txtnumber.ToString(), "0", Qtls.ToString(), txtCounterNo.Text.Trim(), Constr.currentuser, "0", "0");
                                IsAuditLog = false;
                            }
                        }
                        txtGrossWt.Text = TempS;
                        lblGrossWT.ForeColor = Color.Green;
                        bool CheckHada = true;
                        if (GWControl.BURNT_CANE_HADA_FREE == 1 && txtct.Text.ToUpper().Trim() == "0")
                        {
                            CheckHada = false;
                        }
                        if (GWControl.PURCHASE_GROSS_EXIT_GATE_IMPLEMENT == 1 && txtTokenNo.Text.Length > 0 && txtIndent.Text.Length > 0 && CheckHada)
                        {


                            if (Convert.ToDecimal(MaxWt) < (Convert.ToDecimal(txtGrossWt.Text) / 100))
                            {
                                btnExitGatepass.Visible = true;
                                lblStatus.Text = "OVER WEIGHT";
                            }
                            else
                            {
                                btnExitGatepass.Visible = false;
                                if (lblStatus.Text == "OVER WEIGHT")
                                {
                                    lblStatus.Text = "";
                                }
                            }
                        }

                    }
                    else
                    {
                        if (TempS == "0")
                        {
                            txtGrossWt.Text = "0";
                        }
                        lblGrossWT.ForeColor = Color.Red;
                    }
                    if (lblLastGrossslip.Text.Trim().Length > 0 && Convert.ToInt32(TempS) == 0)
                    {
                        CountSWt = 500;
                    }
                    if (CountSWt > 20 && Convert.ToInt32(TempS) == 0 && Wtvalue == true)
                    {
                        groupBox3.Enabled = true;
                        panel2.Visible = false;
                        card = true;
                        /// calling for next vahicel
                        if (IsReset)
                        {
                            AllReset();
                            txtTokenNo.Text = "";
                            btnProceed.Enabled = true;
                            IsReset = false;
                            txtTokenNo.Focus();
                        }
                        if (CountSWt < 25 && txtTokenNo.Text.Trim().Length == 0)
                        {
                            txtTokenNo.Focus();
                        }
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "KRIPYA APNA VAHAN KANTE PAR CHADYEN";
                        timer1.Interval = 1000;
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
        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (GWControl.F10_ACTIVE == 1)
            {
                if (!F10KeyPress)
                {
                    return;
                }
                F10KeyPress = false;
            }
        RetryInsert:
            try
            {
                _CardNo = "0";

                if (validate())
                {

                    #region Condition    
                    if (!(GWControl.DIGITIZER_ONLINE == 1 && GWControl.KANTA_DIGITIZER_OFFLINE == 1))
                    {
                        try
                        {
                            this.Cursor = Cursors.WaitCursor;
                            ReadWeightflg = false;
                            LastWeigtReadTime = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));
                            while (!ReadWeightflg)
                            {
                                Thread.Sleep(100);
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
                    string _TempWeight = txtGrossWt.Text;
                    decimal twt;
                    decimal.TryParse(_TempWeight, out twt);
                    // if (txtGrossWt.Text.Trim() == "0" || txtGrossWt.Text.Trim() == "")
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

                    if (GWControl.FACTORY_VEHCLE_NO_IMPLEMENT == 1 && ModeGroup != "1")
                    {
                        int _tempval;
                        int.TryParse(txtFactoryVehcleNo.Text, out _tempval);
                        if (_tempval < 1000)
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "Factory VehcleNo Should be greater than 1000";
                            MessageBox.Show(lblError.Text);
                            return;
                        }
                        int Status = token.CheckFACTORYVEHCLENOInGoss(txtFactoryVehcleNo.Text.Trim());
                        if (Status > 0)
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "THIS VEHCLE IN GROSS";
                            MessageBox.Show(lblError.Text);
                            return;
                        }
                        Status = token.CheckFACTORYVEHCLENOInOverWeight(txtFactoryVehcleNo.Text.Trim(), txtTokenNo.Text.Trim());
                        if (Status > 0)
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "THIS VEHCLE IN OVERWEIGHT";
                            MessageBox.Show(lblError.Text);
                            return;
                        }

                        DateTime LastTareTime = token.getLastFactoryVehcletare(txtFactoryVehcleNo.Text.Trim());
                        if (LastTareTime != new DateTime())
                        {
                            TimeSpan day = Convert.ToDateTime(Constr.getDateTime()) - LastTareTime;
                            if (day.TotalMinutes < 0)
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "LAST TARE DATE '" + LastTareTime.ToString("dd/MM/yyyy tt") + "'";
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                            if (day.TotalMinutes < GWControl.FACTORY_VEHCLE_MIN_TIME_DIFF_TARE_TO_TOKEN)
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "PLEASE WAIT  " + (int)(GWControl.FACTORY_VEHCLE_MIN_TIME_DIFF_TARE_TO_TOKEN - day.TotalMinutes) + " MINUTES FOR NEXT TOKEN";
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                        }
                    }

                    if (GWControl.KACHA_TOKEN_IMPLEMENT != 0)
                    {
                        VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
                        if (!Token.CheckManualTokenNo(txtManualTokenNo.Text.Trim(), "0", "0", 0))
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "Manual Token NOT FOUND";
                            MessageBox.Show(lblError.Text);
                            return;
                        }                    
                        int Status = Token.CheckManualTokenNoInTGT_Gola(txtManualTokenNo.Text.Trim(), txtTokenNo.Text);
                        if (Status > 0)
                        {
                            string mgs = "";
                            switch (Status)
                            {
                                case 1:
                                    mgs = "MANUAL TOKEN NO IN TOKEN"; break;
                                case 2:
                                    mgs = "MANUAL TOKEN NO IN GROSS"; break;
                                case 3:
                                    mgs = "MANUAL TOKEN NO IN TARE"; break;
                                case 4:
                                    mgs = "MANUAL TOKEN NO IN OVERWEIGHT"; break;
                            }
                            MessageBox.Show(mgs);
                            return;
                        }
                        if (GWControl.KACHA_TOKEN_SEQUANCE == 1 && OverWeight_Table==0)
                        {
                            int _LastToken;
                            Token.CheckManualTokenJumpGola(txtManualTokenNo.Text.Trim(), GWControl.KACHA_TOKEN_JUMP, out _LastToken);
                            if (_LastToken > 0)
                            {
                                int _temp;
                                int.TryParse(txtManualTokenNo.Text.Trim(), out _temp);
                                if ((_LastToken + 1) != _temp)
                                {
                                    MessageBox.Show("MANUAL TOKEN  OUT OF SEQUANCE \n Last:"+ _LastToken.ToString()+" Current:"+ _temp);
                                    return;
                                }
                            }
                        }
                    }
                    if (OverWeight_Table == 1)
                    {
                        IsSeqAllow = 9;
                        goto CheckHadaPoint;
                    }
                    IsSeqAllow = 0;
                    int SpecialVill = Convert.ToInt32(new Village().get_SPECIAL_Flag(txtVillCode.Text));
                    bool ISAllowFound = GWControl.getTRANS_BYPASS(5, txtTokenNo.Text);
                    if (SpecialVill == 1 || Mode_Seq_Free == 1 || GWControl.KANTA_SEQ_FREE == 1 || ISAllowFound)
                    {
                        IsSeqAllow = 1;
                    }
                    if (GWControl.PURCHASE_TOKEN_TO_GROSS_SEQUANCE_IMPLEMENT >= 1 && SpecialVill != 1 && Mode_Seq_Free != 1 && GWControl.KANTA_SEQ_FREE != 1 && (!ISAllowFound))
                    {
                        if (GWControl.PURCHASE_TOKEN_TO_GROSS_SEQUANCE_IMPLEMENT == 1)
                        {
                            if (GWControl.CheckAbnormalStatus("1", txtTokenNo.Text.Trim(), "51"))
                            {
                                if (GWControl.PURCHASE_GROSS_EXIT_GATE_IMPLEMENT == 1)
                                {
                                    string JUMPF = "", JUMPB = "", last = ""; int DiffFind = 0;
                                    if (!Gross.CountTokenSer(txtTokenNo.Text.Trim(), ModeGroup, out JUMPF, out JUMPB, out last, out DiffFind))
                                    {
                                        if (DiffFind > 0)
                                        {
                                            btnExitGatepass.Visible = true;
                                        }
                                    }
                                }
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALREADY  TAG WITH REASON(51)  \" UNSERIAL TOKEN TO GROSS -PURCHASE\"";
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                        }
                        if (txtct.Text.ToUpper().Trim() != "0")
                        {
                            string JUMPF = "", JUMPB = "", last = ""; int DiffFind = 0;
                            if (!Gross.CountTokenSer(txtTokenNo.Text.Trim(), ModeGroup, out JUMPF, out JUMPB, out last, out DiffFind))
                            {
                                string ABMSG = "";
                                if (DiffFind > 0)
                                {
                                    ABMSG = "Token is Out of Sequence-Advance " + DiffFind + " Token Purchase:" + JUMPF + " - " + JUMPB;
                                }
                                else
                                {
                                    ABMSG = "Token is Out of Sequence-Back " + DiffFind + " Token Purchase:" + JUMPF + " - " + JUMPB;
                                }

                                GWControl.InsertAbnormal("1", txtTokenNo.Text.Trim(), "0", txtModeOfSupp.Text.Trim(), "0", txtCounterNo.Text, "2", "51", "0", "0", ABMSG);
                                //if (GWControl.SetData(58).ToString() != txtTokenNo.Text.Trim())
                                if (!GWControl.CheckAbnormalAllow("1", txtTokenNo.Text.Trim(), "51"))
                                {
                                    lblError.ForeColor = Color.Red;
                                    //lblError.Text = "PLEASE MAINTAIN SEQUENCE! SEQUANCE=" + DiffFind + " LAST TOK.=" + last + " JUMP ALLOW= +" + JUMPF + " - " + JUMPB;
                                    if (DiffFind > 0)
                                    {
                                        if (GWControl.PURCHASE_GROSS_EXIT_GATE_IMPLEMENT == 1)
                                        {
                                            btnExitGatepass.Visible = true;
                                        }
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
                        else
                        {
                            IsSeqAllow = 1;
                        }
                    }
                    if (GWControl.TOKEN_TO_GROSS_TIME_CHECK_IMPLEMENT >= 1)
                    {
                        if (GWControl.TOKEN_TO_GROSS_TIME_CHECK_IMPLEMENT == 1)
                        {
                            if (GWControl.CheckAbnormalStatus("1", txtTokenNo.Text.Trim(), "8"))
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALREADY TAG WITH  REASON(8)  \"MAX TIME GAP BETWEEN TOKEN GROSS TIME - PURCHASE  \"";
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                            if (GWControl.CheckAbnormalStatus("1", txtTokenNo.Text.Trim(), "9"))
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALREADY TAG WITH  REASON(9)  \"MIN TIME GAP BETWEEN TOKEN GROSS TIME - PURCHASE  \"";
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                        }
                        string DiffMin = "0"; int reagion = 0;
                        if (!Gross.CheckValidDiffTokenToGr(tokDatetime, txtTokenNo.Text, txtModeOfSupp.Text, txtCounterNo.Text, out DiffMin, out reagion))
                        {
                            //int AllowToken = GWControl.SetData(54);
                            //if (AllowToken.ToString() != txtTokenNo.Text.Trim())
                            if (!GWControl.CheckAbnormalAllow("1", txtTokenNo.Text.Trim(), reagion.ToString()))
                            {
                                lblError.ForeColor = Color.Red;
                                //lblError.Text = "YOUR TOKEN TO GROSS TIME IS " + DiffMin + " IT SHOULD BE BETWEEN " + GWControl.TOKEN_TO_GROSS_TIME_MINIMUM_MINUTS + " TO " + GWControl.TOKEN_TO_GROSS_TIME_MAXIMUM_MINUTS;
                                if (reagion == 8)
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
                    if (GWControl.PURCHASE_GROSS_CONSECUTIVE_WEIGHT_CHECK_IMPLEMENT == 1 && OverWeight_Found == 0)
                    {
                        if (GWControl.CheckAbnormalStatus("1", txtTokenNo.Text.Trim(), "21"))
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "ALREADY TAG WITH  REASON(21)  \"CONSECUTIVE GROSS WEIGHT DIFFRENCE-PURCHASE\"";
                            MessageBox.Show(lblError.Text);
                            return;
                        }
                        string Action = "", Anumber = "", RefIndent = "0";
                        string PrToken = Gross.getLastGrossWt(ModeGroup, out Action, out Anumber, out RefIndent);
                        if (PrToken != "")
                        {
                            string Wt = GWControl.PURCHASE_GROSS_CONSECUTIVE_WEIGHT_IN_KG.ToString();
                            Double diff = (Convert.ToDouble(_TempWeight) - Convert.ToDouble(PrToken) * 100);
                            Double DWT = Convert.ToDouble(Wt);
                            if (diff >= DWT || (diff + DWT) <= 0)
                            {
                            }
                            else
                            {
                                GWControl.InsertAbnormal("1", txtTokenNo.Text.Trim(), Anumber, "99", "0", txtCounterNo.Text, "2", "21", "0", "0", "Purchase Gross(KG):" + _TempWeight + " Cons.Wt.Diff.(KG):" + Wt + "");
                                //if (GWControl.SetData(61).ToString() != txtTokenNo.Text.Trim())
                                if (!GWControl.CheckAbnormalAllow("1", txtTokenNo.Text.Trim(), "21"))
                                {
                                    //   speaker.Speak(@"WAV\weightment done of this vehicle.wav");
                                    lblError.ForeColor = Color.Red;
                                    //lblError.Text = "CONSECUTIVE WEIGHT FOUND IN " + Action + " WEIGHT " + PrToken + " AND TOKEN " + Anumber;
                                    lblError.Text = "CONSECUTIVE GROSS WEIGHT FOUND WITH REFRENCE NO " + Anumber;
                                    MessageBox.Show(lblError.Text);
                                    return;
                                }
                            }
                        }
                    }

                CheckHadaPoint:
                    OverWeight_Found = 0;
                    bool CheckHada = true;
                    if (GWControl.BURNT_CANE_HADA_FREE == 1 && txtct.Text.ToUpper().Trim() == "0")
                    {
                        CheckHada = false;
                    }
                    if (GWControl.PURCHASE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT >= 1 & CheckHada)
                    {
                        bool IsAllow = true;
                        if (GWControl.PURCHASE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT == 1)
                        {
                            if (GWControl.CheckAbnormalStatus("1", txtTokenNo.Text.Trim(), "14"))
                            {
                                if (GWControl.PURCHASE_GROSS_EXIT_GATE_IMPLEMENT == 1)
                                {
                                    btnExitGatepass.Visible = true;
                                }
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALREADY TAG WITH  REASON(14)  \"MAXIMUM GROSS WEIGHT FOR PURCHASE\"";
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                            if (GWControl.CheckAbnormalStatus("1", txtTokenNo.Text.Trim(), "15"))
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALREADY TAG WITH  REASON(15)  \"MINIMUM GROSS WEIGHT FOR PURCHASE\"";
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                        }

                        if (GWControl.PURCHASE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT == 1 || txtct.Text.ToUpper().Trim() == "0")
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
                            ///   "Gross Wt:292.2 Max Gross Wt: 140"

                            GWControl.InsertAbnormal("1", txtTokenNo.Text.Trim(), "0", txtModeOfSupp.Text.Trim(), "0", txtCounterNo.Text, "2", "14", "0", "0", "Gross Wt:" + Math.Round((Convert.ToDecimal(_TempWeight) / 100), 2) + " Max Gross Wt:" + MaxWt + "");
                            //if (GWControl.SetData(64).ToString() != txtTokenNo.Text.Trim())
                            if (!GWControl.CheckAbnormalAllow("1", txtTokenNo.Text.Trim(), "14", IsAllow))
                            {
                                //   speaker.Speak(@"WAV\over weight.wav");
                                //if (GWControl.PURCHASE_GROSS_EXIT_GATE_IMPLEMENT == 1)
                                //{
                                //    btnExitGatepass.Visible = true;
                                //}
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALLOW MAXIMUM WEIGHT  " + MaxWt + " QUINTAL ";
                                OverWeight_Found = 1;
                                //MessageBox.Show(lblError.Text);
                                if (GWControl.SubDelMode == 1)
                                {
                                    MaxWt = GWControl.GetModeData(_SubDelMode, 2).ToString();
                                }
                                else
                                {
                                    MaxWt = GWControl.GetModeData(txtModeOfSupp.Text, 2).ToString();
                                }
                                goto SaveBreakPoint;
                                //return;
                            }

                        }
                        else if (Convert.ToDecimal(MinWt) > (Convert.ToDecimal(_TempWeight) / 100))
                        {

                            //if (GWControl.SetData(63).ToString() != txtTokenNo.Text.Trim())
                            GWControl.InsertAbnormal("1", txtTokenNo.Text.Trim(), "0", txtModeOfSupp.Text.Trim(), "0", txtCounterNo.Text, "2", "15", "0", "0", "Gross Wt:" + Math.Round((Convert.ToDecimal(_TempWeight) / 100), 2) + " Min Gross Wt:" + MinWt + "");
                            if (!GWControl.CheckAbnormalAllow("1", txtTokenNo.Text.Trim(), "15", IsAllow))
                            {
                                /// weight less then limit
                                ///speaker.Speak(@"WAV\less weight.wav");
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALLOW MINIMUM WEIGHT " + MinWt + " QUINTAL ";
                                MessageBox.Show(lblError.Text);
                                if (GWControl.SubDelMode == 1)
                                {
                                    MinWt = GWControl.GetModeData(_SubDelMode, 1).ToString();
                                }
                                else
                                {
                                    MinWt = GWControl.GetModeData(txtModeOfSupp.Text, 1).ToString();
                                }
                                return;
                            }
                        }
                    }

                    if (GWControl.PURCHASE_MAXIMUM_CART_OR_TROLLEY_AT_DONGA_IMPLEMENT >= 1)
                    {
                        if (!GWControl.CheckPURCHASE_MAXIMUM_CART_OR_TROLLEY_AT_DONGA(txtTokenNo.Text, ModeGroup))
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "MAXIMUM CART OR TROLLEY AT DONGA";
                            MessageBox.Show(lblError.Text);
                            return;
                        }
                    }
                SaveBreakPoint:
                    string _CategCode = txtct.Text;
                    string _VarietyCode = txtVarietyCode.Text.Trim();
                    string _VarietyCheckerCode = txtVarietyCheckerCode.Text == "" ? " " : txtVarietyCheckerCode.Text;
                    string _KatchaToken = txtManualTokenNo.Text == "" ? "0" : txtManualTokenNo.Text;

                    string _Cane_Type = txtCanetypeCode.Text == "" ? "0" : txtCanetypeCode.Text;
                    string _Cane_Quality = CmbCaneQuality.SelectedValue.ToString();
                    string _Factory_Vehcle = txtFactoryVehcleNo.Text == "" ? "0" : txtFactoryVehcleNo.Text;
                    string _Tractor_Make = CBTrolleyMake.Text.ToString() == "" ? " " : CBTrolleyMake.Text.ToString();
                    #endregion

                    #region Image Save
                    FImagName = " "; BImagName = " ";
                    if (Retry == 0 && OverWeight_Found == 0)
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
                                if (OverWeight_Found > 0)
                                {
                                    FImagName = txtIndent.Text + "-" + dtpDate.Value.ToString("yyyyMMdd_HHmmss") + "OF.bmp";
                                }
                                {
                                    FImagName = txtIndent.Text + "-" + dtpDate.Value.ToString("yyyyMMdd_HHmmss") + "GF.bmp";
                                }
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
                                if (OverWeight_Found > 0)
                                {
                                    BImagName = txtIndent.Text + "-" + dtpDate.Value.ToString("yyyyMMdd_HHmmss") + "OB.bmp";
                                }
                                else
                                {
                                    BImagName = txtIndent.Text + "-" + dtpDate.Value.ToString("yyyyMMdd_HHmmss") + "GB.bmp";
                                }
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
                    txtShift.Text = GWControl.GetShift(CDate).ToString();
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
                    double OverGWeight = 0;
                    GWeight = Convert.ToDouble(_TempWeight) / 100;
                    OverGWeight = Convert.ToDouble(MaxWt);
                    if (!token.CheckExistIndent(txtIndent.Text.Trim(), 2))
                    {
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "THIS INDENT ALREADY WEIGHTED";
                        MessageBox.Show(lblError.Text);
                        return;
                    }
                    timer1.Stop();
                    string Result = "";
                    if (OverWeight_Found == 0)
                    {
                        Result = Gross.InsertGross(txtIndent.Text, txtShift.Text, txtCounterNo.Text, dtpDate.Value, GRTIME, txtTokenNo.Text, txtVillCode.Text, txtGrowerCode.Text, GWeight.ToString(), FImagName, BImagName, IsSeqAllow.ToString(), ModeGroup, Constr.currentuser, _CardNo, _CategCode, _VarietyCode, _VarietyCheckerCode, _KatchaToken, KACHA_NO_UPDATE, _Cane_Type, _Cane_Quality, _Factory_Vehcle, _Tractor_Make);
                    }
                    else
                    {
                        Result = Gross.InsertOverWeight(txtIndent.Text, txtShift.Text, txtCounterNo.Text, dtpDate.Value, GRTIME, txtTokenNo.Text, txtVillCode.Text, txtGrowerCode.Text, GWeight.ToString(), FImagName, BImagName, IsSeqAllow.ToString(), ModeGroup, Constr.currentuser, _CardNo, _CategCode, _VarietyCode, _VarietyCheckerCode, _KatchaToken, KACHA_NO_UPDATE, _Cane_Type, _Cane_Quality, _Factory_Vehcle, _Tractor_Make, OverGWeight.ToString());
                    }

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
                        if (OverWeight_Found == 0)
                        {
                            txtGrossSlipNo.Text = Result;
                            lblError.ForeColor = Color.Green;
                            lblError.Text = "GROSS DONE GROSS SLIP NO IS " + Result;

                            if (GWControl.PURCHASE_GROSS_TROLLEY_MAKE_UPDATE == 1)
                            {
                                OracleDb.ExecuteNonQuery("UPDATE VIB_GROSS SET GR_TR_GMAKE='" + CBTrolleyMake.Text + "' WHERE GR_NO='" + Result + "'", Constr.constr);
                            }
                        }
                        else
                        {
                            txtGrossSlipNo.Text = "0";
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "OVER WEIGHT GENERATED  NO IS " + Result;
                        }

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
                        if (GWControl.KANTA_VOICE == 1 && OverWeight_Found == 0)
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
                        txtGrossWt.Text = wt.ToString("0.00");
                        txtGrossTime.Text = D_GRTIME;
                        UpdateLastData();
                        if (GWControl.AUDIT_LOG_IMPLEMENT == 1)
                        {
                            int wkg, txtnumber, Cardmode;
                            int.TryParse(Aweight, out wkg);
                            int.TryParse(txtTokenNo.Text.Trim(), out txtnumber);
                            string mg = AssCardNo.GetCardModebyCardNumber(_CardNo);
                            int.TryParse(mg, out Cardmode);
                            //if (wkg >= GWControl.AUDIT_MINIMUM_WEIGHT_IN_KG)
                            //{
                            decimal Qtls = (decimal)wkg / 100;
                            GWControl.InsertAUDIT_TXN(txtnumber.ToString(), "0", Qtls.ToString(), txtCounterNo.Text.Trim(), Constr.currentuser, _CardNo.ToString(), Cardmode.ToString());
                            IsAuditLog = false;
                            //}
                        }

                        // speaker.Speak(@"WAV\weigh done.wav");
                        CardNo = "";
                        groupBox3.Enabled = false;
                        panel2.Visible = true;
                        Wtvalue = true;
                        card = false;
                        GreenBtnPrassed = false;
                        btnProceed.Enabled = false;
                        btnExitGatepass.Visible = false;
                        IsReset = true;
                        //if (timer2.Enabled)
                        //{
                        //    timer2.Stop();
                        //}                        
                        if (GWControl.ALLOW_PRINT_GROSS >= 1 && OverWeight_Found == 0)
                        {
                        RePrint:
                            string Query = "SELECT * FROM VIEW_GROSS_PRINT where gr_no=" + Result;
                            DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                            if (PurchyData != null && PurchyData.Rows.Count == 0)
                            {
                                MessageBox.Show("Data Not Found");
                                return;
                            }
                            GWControl Ctrl = new GWControl();
                            Ctrl.GetPurchyData(2, PurchyData);
                            if (GWControl.ALLOW_PRINT_GROSS == 2)
                            {
                                DialogResult DRes = MessageBox.Show("Do You Want to Reprint?", "Print Confirmation", MessageBoxButtons.YesNo);
                                if (DRes == DialogResult.Yes)
                                {
                                    goto RePrint;
                                }
                            }
                        }
                        if (OverWeight_Found == 1)
                        {
                            if (GWControl.KANTA_VOICE == 1)
                            {
                                speaker.Speak(@"WAV\OverWeightDone.wav");
                            }
                            MessageBox.Show("THIS VEHICLE IS OVERWEIGHT");
                        RePrintOver:
                            string Query = "SELECT * from VIEW_EXITGATEPASS_PRINT WHERE EX_GATEPASS='" + Result + "'";
                            DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                            if (PurchyData != null && PurchyData.Rows.Count == 0)
                            {
                                MessageBox.Show("Data Not Found");
                                return;
                            }
                            GWControl Ctrl = new GWControl();
                            Ctrl.GetPurchyData(7, PurchyData);
                            if (GWControl.PURCHASE_GROSS_EXIT_GATE_PRINT == 2)
                            {
                                DialogResult DRes = MessageBox.Show("Do You Want to Reprint?", "Print Confirmation", MessageBoxButtons.YesNo);
                                if (DRes == DialogResult.Yes)
                                {
                                    goto RePrintOver;
                                }
                            }
                        }
                        //Thread.Sleep(TimeSpan.FromSeconds(15));
                        //timer1.Interval = 1000 * 3;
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
                //speaker.Speak(@"WAV\weight no done.wav");
                if (port.IsOpen)
                    port.Close();
                if (timer1.Enabled)
                    timer1.Stop();
                MessageBox.Show(ex.ToString() + " Retry Times" + Retry);
            }

        }
        #endregion

        #region Simple Event
        private void port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            //try
            //{
            //    if (!port.IsOpen)
            //        port.Open();
            //    //port.DiscardInBuffer();
            //    //port.DiscardOutBuffer();
            //    string weightStr = port.ReadTo("+");
            //    string k = weightStr.Substring(0, 6);
            //    int data = Convert.ToInt32(k);
            //    s = data.ToString();
            //}
            //catch (Exception ex)
            //{

            //}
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
        private void WeightRead_Tick(object sender, EventArgs e)
        {
            //StreamReader sr = new StreamReader("weight.txt");
            //s = sr.ReadToEnd();
            //sr.Close();
            if (GWControl.DIGITIZER_ONLINE == 1 && GWControl.KANTA_DIGITIZER_OFFLINE == 1)
            {
                s = txtMweight.Text.Trim() == "" ? "0" : txtMweight.Text.Trim();
            }
            timer1.Interval = 100;
            if (s != null && s != "")
            {

                CardFirst();
                //old 13/08/2020
                //if (VehicleValidation == "0")
                //{
                //    CardFirst();
                //}
                //else if (VehicleValidation == "1")
                //{
                //    VechileFirst();
                //}
            }
        }
        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;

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
            //if (txtCategCode.Text == "")
            //{
            //    errorProvider1.SetError(txtCategCode, "Cannot Be Blank");
            //    isvalidate = false;
            //}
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

            if (txtTokenNo.Text == "")
            {
                errorProvider1.SetError(txtTokenNo, "Cannot Be Blank");
                isvalidate = false;
            }
            if (GWControl.FACTORY_CODE == 50)
            {
                if (GWControl.VARIETY_CHECKER_IMPLEMENT != 0)
                {
                    if (txtVarietyCheckerCode.Text == "")
                    {
                        errorProvider1.SetError(txtVarietyCheckerCode, "Cannot Be Blank");
                        isvalidate = false;
                    }

                    if (txtVarietyCheckerName.Text == "")
                    {
                        errorProvider1.SetError(txtVarietyCheckerCode, "Cannot Be Blank");
                        isvalidate = false;
                    }
                }
                if (GWControl.KACHA_TOKEN_IMPLEMENT != 0)
                {
                    if (txtManualTokenNo.Text == "")
                    {
                        errorProvider1.SetError(txtManualTokenNo, "Cannot Be Blank");
                        isvalidate = false;
                    }
                }
                if (GWControl.FACTORY_VEHCLE_NO_IMPLEMENT != 0 && ModeGroup != "1")
                {
                    if (txtFactoryVehcleNo.Text == "")
                    {
                        errorProvider1.SetError(txtFactoryVehcleNo, "Cannot Be Blank");
                        isvalidate = false;
                    }
                }
                if (txtCanetypeCode.Text == "")
                {
                    errorProvider1.SetError(txtCanetypeCode, "Cannot Be Blank");
                    isvalidate = false;
                }
            }

            return isvalidate;
        }

        public MPurchaseGrossCaneWeighment_Gola()
        {
            GWControl.SetData(0);
            if (GWControl.KANTA_XP_SYSTEM == 1)
            {
                System.IO.File.WriteAllText("vibclose.txt", "");
                System.Diagnostics.Process.Start("CloseError.exe");
            }
            InitializeComponent();
        }
        public void AllReset()
        {
            txtIndent.Text = "";
            txtVillCode.Text = "";
            txtUnicode.Text = "";
            txtVillName.Text = "";
            txtGrowerCode.Text = "";
            txtGrowerName.Text = "";
            txtSoHo.Text = "";
            txtVarietyCode.Text = "";
            txtVarietyName.Text = "";
            txtModeOfSupp.Text = "";
            txtSuppName.Text = "";
            txtBindingFlag.Text = "";
            txtGrossSlipNo.Text = "";
            txtGrossWt.Text = "";
            txtVarietyCode.Text = "";
            txtVarietyName.Text = "";
            txtManualTokenNo.Text = "";
            //txtTrolleyMake.Text = "";
            CBTrolleyMake.SelectedIndex = -1;
            txtFactoryVehcleNo.Text = "";
            txtCutwt.Text = "0";
            txtCanetypeCode.Text = "";
            txtCaneTypeName.Text = "";
            txtVarietyCheckerCode.Text = "";
            txtVarietyCheckerName.Text = "";
            txtGrossTime.Text = "";
            Grow = "";
            MaxWt = "0.00";
            MinWt = "0.00";
            PBTF.Image = null;
            PBTB.Image = null;
            IsSeqAllow = 0;
            lblStatus.Text = "";
            txtSubmode.Text = "";
            _SubDelMode = "0";
        }
        private void PurchaseGrossCaneWeighment_FormClosed(object sender, FormClosedEventArgs e)
        {
            port.Close();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtCutwt_Click(object sender, EventArgs e)
        {
            TextBox t = (TextBox)sender;
            t.SelectAll();
        }
        private void txtGrowerCode_TextChanged_1(object sender, EventArgs e)
        {
            txtGrowerName.Text = "";
            txtSoHo.Text = "";
        }
        private void txtTokenNo_TextChanged(object sender, EventArgs e)
        {
            AllReset();
        }
        private void txtGrowerCode_Leave(object sender, EventArgs e)
        {
            if (txtGrowerCode.Text.Trim().Length > 0)
            {
                if (txtGrowerCode.Text.Trim() == GrowerCode)
                {
                    txtGrowerName.Text = GrowerName;
                    txtSoHo.Text = GrowerFather;
                    if (GWControl.UGC_IMPLEMENT != 1)
                    {
                        txtUnicode.Text = new Grower().get_Grower_UniCode(txtGrowerCode.Text, txtVillCode.Text.Trim());
                    }

                }
                else
                {
                    MessageBox.Show("Invalid Grower");
                    txtGrowerCode.Text = "";
                    txtGrowerCode.Focus();
                }
            }
        }

        #endregion

        #region NotUsed
        private void printDocument1_PrintPage_1(object sender, System.Drawing.Printing.PrintPageEventArgs e)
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
        private void PrintGrossNo()
        {
            DataSet Dset = null;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                DataTable dt = Gross.PrintGrossSlipNo(txtGrossSlipNo.Text);
                if (dt.Rows.Count > 0)
                {
                    //FileStream fs2 = new FileStream("PrintGrossWt.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);

                    //StreamWriter sr2;
                    //string gCode = dt.Rows[0]["G_VillCode"].ToString().Trim() + "/" + dt.Rows[0]["G_GrowerCode"].ToString().Trim();
                    //sr2 = new StreamWriter(fs2);
                    //sr2.WriteLine("                           RANA SUGARS LTD.. KARIMGANJ                                     ");
                    //sr2.WriteLine("                   * G R O S S   W E I G H M E N T   S L I P*                              ");
                    //sr2.WriteLine("                                                                                           ");
                    //sr2.WriteLine("===========================================================================================");
                    //sr2.WriteLine("  Society Name     : " + dt.Rows[0]["so_name"].ToString().Trim().PadRight(25) + "  Time         : " + DateTime.Now.ToShortTimeString() + "");
                    //sr2.WriteLine("  Date             : " + DateTime.Now.ToString("dd/MM/yyyy").PadRight(25) + "  Year         : 2017-2018");
                    //sr2.WriteLine("  Indent No.       : " + dt.Rows[0]["G_IndentNo"].ToString().Trim().PadRight(25) + "  Cane Variety : " + dt.Rows[0]["G_CaneCategory"].ToString().Trim() + "");
                    //sr2.WriteLine("  Grower  Code     : " + gCode.PadRight(25) + "  Supply Mode  : " + dt.Rows[0]["md_name"].ToString().Trim() + "");
                    //sr2.WriteLine("  Grower  Name     : " + dt.Rows[0]["g_name"].ToString().Trim().PadRight(25) + "  Gross Wt     : " + dt.Rows[0]["G_GrossWt"].ToString().Trim() + " (Qtls.)");
                    //sr2.WriteLine("  Father  Name     : " + dt.Rows[0]["g_father"].ToString().Trim().PadRight(25) + "  Hologram No. : " + dt.Rows[0]["G_HologramNo"].ToString().Trim() + "");
                    //sr2.WriteLine("  Village  Name    : " + dt.Rows[0]["v_name"].ToString().Trim().PadRight(25) + "   ");
                    //sr2.WriteLine("  Unique Code      : " + "".PadRight(25) + "  Billa Number : " + dt.Rows[0]["G_BillNo"].ToString().Trim() + "");
                    //sr2.WriteLine("  Gross Slip No.   : " + dt.Rows[0]["G_GrossSlipNo"].ToString().Trim().PadRight(25) + "  ");
                    //sr2.WriteLine("                                                                                                     ");
                    //sr2.WriteLine("                                                                                                     ");
                    //sr2.WriteLine("                                                                                                     ");
                    //sr2.WriteLine("        Sig. Of Wmnt. Clerk                                  Sig. Of Checking Clerk        ");
                    //sr2.WriteLine("===========================================================================================");
                    //sr2.WriteLine("                                                                                                     ");
                    //sr2.Close();
                    //fs2.Close();
                    //Cursor.Current = Cursors.Default;
                    //PrintToPrint();
                    //FrmPrint frmprint = new FrmPrint();
                    //CrptGrossWt crReport = new CrptGrossWt();
                    //crReport.SetDataSource(dt);
                    //frmprint.crystalReportViewer1.ReportSource = crReport;
                    //frmprint.crystalReportViewer1.RefreshReport();
                    //frmprint.ShowDialog();
                    //Cursor.Current = Cursors.Default;
                    StringBuilder strb = new StringBuilder();
                    string gCode = dt.Rows[0]["G_VillCode"].ToString().Trim() + "/" + dt.Rows[0]["G_GrowerCode"].ToString().Trim();
                    string Header = Gross.GetUnitName();
                    strb.Append("                       " + Header.PadRight(34) + "                      ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                  * G R O S S   W E I G H M E N T   S L I P*                   ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("===============================================================================");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Society Name     : " + dt.Rows[0]["so_name"].ToString().Trim().PadRight(20) + "  Time         : " + DateTime.Now.ToShortTimeString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Date             : " + DateTime.Now.ToString("dd/MM/yyyy").PadRight(20) + "  Year         : 2017-2018");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Indent No.       : " + dt.Rows[0]["G_IndentNo"].ToString().Trim().PadRight(20) + "  Cane Variety : " + dt.Rows[0]["Name"].ToString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Grower  Code     : " + gCode.PadRight(20) + "  Supply Mode  : " + dt.Rows[0]["md_name"].ToString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Grower  Name     : " + dt.Rows[0]["g_name"].ToString().Trim().PadRight(20) + "  Gross Wt     : " + dt.Rows[0]["G_GrossWt"].ToString().Trim() + " (Qtls.)");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Father  Name     : " + dt.Rows[0]["g_father"].ToString().Trim().PadRight(20) + "  Hologram No. : " + dt.Rows[0]["G_HologramNo"].ToString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Village  Name    : " + dt.Rows[0]["v_name"].ToString().Trim().PadRight(20) + "   ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Unique Code      : " + dt.Rows[0]["g_Uni_Code"].ToString().PadRight(20) + "  Billa Number : " + dt.Rows[0]["G_BillNo"].ToString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Gross Slip No.   : " + dt.Rows[0]["G_GrossSlipNo"].ToString().Trim().PadRight(20) + "  ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("   Sig. Of Wmnt. Clerk                                Sig. Of Checking Clerk   ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("===============================================================================");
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

                    lblError.Text = "Data Not Found";
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
                //lblError.Text = ex.Message;
            }
            finally
            {
                if (Dset != null) Dset = null;
                Cursor.Current = Cursors.Default;
            }
        }
        private void PrintToPrint()
        {
            fileToPrint = new System.IO.StreamReader("PrintGrossWt.txt");
            printFont = new System.Drawing.Font("Lucida Console", 12);
            var lineCount = File.ReadAllLines("PrintGrossWt.txt").Length;
            printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("PaperA4", 1000, 700);
            DialogResult dr = printDialog1.ShowDialog();
            if (dr == System.Windows.Forms.DialogResult.OK)
            {
                printDocument1.Print();
            }
            fileToPrint.Close();
        }
        private void txtGrowerCode_TextChanged(object sender, EventArgs e)
        {
            if (Grow == txtGrowerCode.Text)
            {
                txtGrowerName.Text = ""; //new Grower().get_Grower_name(txtGrowerCode.Text, txtVillCode.Text.Trim());
                txtSoHo.Text = ""; //new Grower().get_Grower_Fname(txtGrowerCode.Text, txtVillCode.Text.Trim());
            }
            else
            {
                txtGrowerName.Text = "";
                txtSoHo.Text = "";
            }
        }
        private void txtVarietyCode_TextChanged(object sender, EventArgs e)
        {
            txtVarietyName.Text = varity.get_Variety_name(txtVarietyCode.Text.Trim());
        }
        private void txtModeOfSupp_TextChanged(object sender, EventArgs e)
        {
            txtSuppName.Text = Mod.getModeName(txtModeOfSupp.Text.Trim());
        }
        private void label6_Click(object sender, EventArgs e)
        {

        }
        private void txtGrossWt_TextChanged(object sender, EventArgs e)
        {

        }
        private void timerDonga_Tick(object sender, EventArgs e)
        {
            timerDonga.Stop();
            try
            {
                DongaUpdate();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                timerDonga.Interval = 1000 * 10;
                timerDonga.Start();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            DongaUpdate();
        }

        private void btnExitGatepass_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                if (GWControl.PURCHASE_GROSS_EXIT_GATE_IMPLEMENT != 1)
                {
                    MessageBox.Show("EXIT GATE PASS NOT IMPLEMENTED");
                    return;
                }
                int EMode = CheckGetepass();
                if (EMode == 0)
                {
                    MessageBox.Show("Exit Gate Pass Not Allow");
                    return;
                }
                else
                {
                    string Msms = EMode == 1 ? "Advance Token" : "Over Weight";
                    string isFound = OracleDb.get_String("select count(*) from EXIT_GATEPASS where EX_TOKEN='" + txtTokenNo.Text + "' and EX_GATEPASS_MODE='" + EMode + "'", Constr.constr);
                    int _isFound; int.TryParse(isFound, out _isFound);
                    if (_isFound > 0)
                    {
                        MessageBox.Show(Msms.ToUpper() + " EXIT GATEPASS ALREADY GENERATED");
                        return;
                    }
                    if (MessageBox.Show("Do You Want Generate Exit GatePass Against " + Msms + " ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        string EgatePass = OracleDb.get_String("SELECT EXITGATEPASS FROM SEASON", Constr.constr);
                        int _EgatePass;
                        int.TryParse(EgatePass, out _EgatePass);
                        _EgatePass++;
                        string Query = "INSERT INTO EXIT_GATEPASS(EX_GATEPASS,EX_TOKEN,                        EX_VILL,                      EX_GROWR,                  EX_INDNO,                       EX_MODE,                     EX_QTY,                   EX_OPR,                     EX_WB_NO,  EX_TIMESTAMP,  EX_GATEPASS_MODE) " +
                                            "VALUES('" + _EgatePass + "','" + txtTokenNo.Text + "',  '" + txtVillCode.Text + "',  '" + txtGrowerCode.Text + "',  '" + txtIndent.Text + "',  '" + txtModeOfSupp.Text + "',  '" + (Convert.ToDecimal(txtGrossWt.Text) / 100) + "',  '" + Constr.currentuser + "',  '" + txtCounterNo.Text + "',  GETDATE(),       '" + EMode + "')";
                        int _count = OracleDb.ExecuteNonQuery(Query, Constr.constr);
                        if (_count > 0)
                        {
                            Query = "UPDATE SEASON SET EXITGATEPASS=ISNULL((SELECT MAX(EX_GATEPASS) FROM EXIT_GATEPASS),0)";
                            OracleDb.ExecuteNonQuery(Query, Constr.constr);

                            if (GWControl.AUDIT_LOG_IMPLEMENT == 1)
                            {
                                int wkg, txtnumber;
                                int.TryParse(txtGrossWt.Text, out wkg);
                                int.TryParse(txtTokenNo.Text.Trim(), out txtnumber);
                                if (wkg >= GWControl.AUDIT_MINIMUM_WEIGHT_IN_KG)
                                {
                                    decimal Qtls = (decimal)wkg / 100;
                                    GWControl.InsertAUDIT_TXN(txtnumber.ToString(), "0", Qtls.ToString(), txtCounterNo.Text.Trim(), Constr.currentuser, "0", "0");
                                    IsAuditLog = false;
                                }
                            }

                            MessageBox.Show("Exit GatePass Generated Sucessfully Gatepass No is:" + _EgatePass);
                            if (GWControl.PURCHASE_GROSS_EXIT_GATE_PRINT >= 1)
                            {
                            RePrint:
                                Query = "SELECT * from VIEW_EXITGATEPASS_PRINT WHERE EX_GATEPASS='" + _EgatePass + "'";
                                DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                                if (PurchyData != null && PurchyData.Rows.Count == 0)
                                {
                                    MessageBox.Show("Data Not Found");
                                    return;
                                }
                                GWControl Ctrl = new GWControl();
                                Ctrl.GetPurchyData(7, PurchyData);
                                if (GWControl.PURCHASE_GROSS_EXIT_GATE_PRINT == 2)
                                {
                                    DialogResult DRes = MessageBox.Show("Do You Want to Reprint?", "Print Confirmation", MessageBoxButtons.YesNo);
                                    if (DRes == DialogResult.Yes)
                                    {
                                        goto RePrint;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        int CheckGetepass()
        {
            int Emode = 0;
            if (GWControl.PURCHASE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT >= 1)
            {
                if (Convert.ToDecimal(MaxWt) < (Convert.ToDecimal(txtGrossWt.Text) / 100))
                {
                    if (GWControl.SubDelMode == 1)
                    {
                        MaxWt = GWControl.GetModeData(_SubDelMode, 2).ToString();
                    }
                    else
                    {
                        MaxWt = GWControl.GetModeData(txtModeOfSupp.Text, 2).ToString();
                    }
                    return 2;
                }
            }
            return Emode;
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {

            int WCO;
            int.TryParse(s, out WCO);
            if (WCO == 0)
            {
                this.Close();
            }
        }

        private void groupBox2_EnabledChanged(object sender, EventArgs e)
        {
            BoldControlText();
        }

        private void txtUnicode_TextChanged(object sender, EventArgs e)
        {
            if (GWControl.UGC_IMPLEMENT == 1)
            {
                txtGrowerCode.Text = "";
            }
        }

        private void txtUnicode_Leave(object sender, EventArgs e)
        {
            if (txtVillName.Text.Trim().Length > 0 && txtUnicode.Text.Trim().Length > 0 && GWControl.UGC_IMPLEMENT == 1)
            {

                if (txtUnicode.Text.Trim().Length < 5)
                {
                    //Check Only Grower
                    string DSMS;
                    if (gro.CheckGrower_ByCode(txtUnicode.Text, GrowerCode, out DSMS, false))
                    {
                        txtGrowerCode.Text = GrowerCode;
                        txtGrowerCode_Leave(txtGrowerCode, new EventArgs());
                    }
                    else
                    {
                        MessageBox.Show(DSMS);
                        txtUnicode.Text = "";
                        txtUnicode.Focus();
                    }
                }
                else
                {
                    if (!gro.CheckUnicode(txtUnicode.Text, Unicode))
                    {
                        string DSMS;
                        if (gro.CheckGrower_ByCode(txtUnicode.Text, GrowerCode, out DSMS, true))
                        {
                            txtGrowerCode.Text = GrowerCode;
                            txtGrowerCode_Leave(txtGrowerCode, new EventArgs());
                        }
                        else
                        {
                            MessageBox.Show(DSMS);
                            txtUnicode.Text = "";
                            txtUnicode.Focus();
                        }
                    }
                    else
                    {
                        txtGrowerCode.Text = GrowerCode;
                        txtGrowerCode_Leave(txtGrowerCode, new EventArgs());
                    }
                }

            }
        }

        private void txtUnicode_Enter(object sender, EventArgs e)
        {
            if (txtTokenNo.Text.Trim() == "")
            {
                txtTokenNo.Focus();
            }
        }
        private void txtVarietyCheckerCode_TextChanged(object sender, EventArgs e)
        {
            if (GWControl.FACTORY_CODE == 50)
            {
                VibrantLib.Classes.Varity vari = new Varity();
                if (txtVarietyCheckerCode.Text.Trim().Length > 0)
                {
                    string val = txtVarietyCheckerCode.Text.Trim().Replace('\'', ' ');
                    txtVarietyCheckerName.Text = vari.GetCLerkName(val);
                }
                else
                {
                    txtVarietyCheckerName.Text = "";
                }
            }
        }
        private void txtVarietyCheckerCode_Leave(object sender, EventArgs e)
        {
            if (GWControl.FACTORY_CODE == 50)
            {
                if (txtVarietyCheckerCode.Text.Trim().Length > 0)
                    txtVarietyCheckerCode.Text = txtVarietyCheckerCode.Text.Trim().Replace('\'', ' ');

                if (txtVarietyCheckerName.Text.Trim() == "" && txtVarietyCheckerCode.Text.Trim() != "")
                {
                    MessageBox.Show("Variety Checker Not Valid");
                    txtVarietyCheckerCode.Text = "";
                }
                else if (txtVarietyCheckerCode.Text.Trim() == "")
                {
                    txtVarietyCheckerName.Text = "";
                }
            }
        }
        private void txtVarietyCheckerCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (GWControl.FACTORY_CODE == 50)
            {
                if (e.KeyCode == Keys.F1)
                {
                    txtVarietyCheckerCodeHelp();
                }
            }
        }
        void txtVarietyCheckerCodeHelp()
        {
            if (GWControl.VARIETY_CHECKER_IMPLEMENT == 1)
            {
                DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select cast(cl_code as VARCHAR(10))Code,cast(cl_name as VARCHAR(100))CName from VIB_CLERK order by cl_code", Constr.constr);
                helpdialog hvr = new helpdialog(dt, txtVarietyCheckerCode, 1);
                hvr.ShowDialog();
            }
        }
        private void txtVarietyCheckerCode_Enter(object sender, EventArgs e)
        {
            if (GWControl.FACTORY_CODE == 50 && txtVarietyCheckerCode.Text.Trim() == "")
            {
                txtVarietyCheckerCode.Focus();
            }
        }
        private void txtVarietyCheckerCode_DoubleClick(object sender, EventArgs e)
        {
            if (GWControl.FACTORY_CODE == 50)
            {
                txtVarietyCheckerCodeHelp();
            }
        }

        private void txtManualTokenNo_Leave(object sender, EventArgs e)
        {
            if (txtManualTokenNo.Text.Trim().Length > 0 && GWControl.KACHA_TOKEN_IMPLEMENT != 0)
            {
                if (txtTokenNo.Text.Length <= 0)
                {
                    MessageBox.Show("Token NOT FOUND");
                    txtManualTokenNo.Text = "";
                    txtManualTokenNo.Focus();
                    return;
                }

                KACHA_NO_UPDATE = 1;
                VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
                //Check in Token Gross and Tare
                int Status = Token.CheckManualTokenNoInTGT_Gola(txtManualTokenNo.Text.Trim(), txtTokenNo.Text);
                if (Status > 0)
                {
                    string mgs = "";
                    switch (Status)
                    {
                        case 1:
                            mgs = "MANUAL TOKEN NO IN TOKEN"; break;
                        case 2:
                            mgs = "MANUAL TOKEN NO IN GROSS"; break;
                        case 3:
                            mgs = "MANUAL TOKEN NO IN TARE"; break;
                        case 4:
                            mgs = "MANUAL TOKEN NO IN OVERWEIGHT"; break;
                    }
                    MessageBox.Show(mgs);
                    txtManualTokenNo.Text = "";
                    txtManualTokenNo.Focus();
                    return;
                }
                //select * from vib_overweight where tk_no!=200150 and tk_kacha_no=119477
                //Check in Token Master
                if (!Token.CheckManualTokenNo(txtManualTokenNo.Text.Trim(), "0", "0", 0))
                {
                    MessageBox.Show("Manual Token NOT FOUND");
                    txtManualTokenNo.Text = "";
                    txtManualTokenNo.Focus();
                    return;
                }
                //Check in SEQUANCE
                if (GWControl.KACHA_TOKEN_SEQUANCE == 1)
                {
                    if (GWControl.KACHA_TOKEN_JUMP > 0)
                    {
                        int _LastToken;
                        if (!Token.CheckManualTokenJumpGola(txtManualTokenNo.Text.Trim(), GWControl.KACHA_TOKEN_JUMP, out _LastToken))
                        {
                            int AllowToken = GWControl.SetData(4);
                            if (txtManualTokenNo.Text.Trim() != AllowToken.ToString())
                            {
                                MessageBox.Show("MANUAL TOKEN  OUT OF SEQUANCE LAST:" + _LastToken + " /CURRENT:" + txtManualTokenNo.Text.Trim() + " /JUMP:" + GWControl.KACHA_TOKEN_JUMP);
                                txtManualTokenNo.Text = "";
                                txtManualTokenNo.Focus();
                                return;
                            }
                            else
                            {
                                KACHA_NO_UPDATE = 0;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Manual Token INVALID JUMP VALUES" + GWControl.KACHA_TOKEN_JUMP);
                        txtManualTokenNo.Text = "";
                        txtManualTokenNo.Focus();
                        return;
                    }
                }

            }
        }

        private void txtVarietyCode_TextChanged_1(object sender, EventArgs e)
        {
            if (txtct.Text.Length > 0)
            {
                string Cate = txtct.Text.Substring(0, 1);
                txtVarietyName.Text = varity.GetVarityName(txtVarietyCode.Text.Trim(), Cate);
            }
        }

        private void txtVarietyCode_Leave(object sender, EventArgs e)
        {
            if (GWControl.FACTORY_CODE == 50)
            {
                if (txtVarietyName.Text.Trim() == "" && txtVarietyCode.Text.Trim() != "")
                {
                    MessageBox.Show("Variety Not Valid");
                    txtVarietyCode.Text = "";
                    txtVarietyCode.Focus();
                }
            }
        }
        private void txtVarietyCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtVarietyCodeHelp();
            }
        }
        void txtVarietyCodeHelp()
        {
            if (txtct.Text.Length > 0)
            {
                string Cate = txtct.Text.Substring(0, 1);
                string Query = "select cast(vr_code as VARCHAR(10))vr_code,cast(vr_name as VARCHAR(100))vr_name from vib_Variety where vr_catg = '" + Cate + "' order by cast(vr_code as int)";
                if (Cate == "0")
                {
                    Query = "select cast(vr_code as VARCHAR(10))vr_code,cast(vr_name as VARCHAR(100))vr_name from vib_Variety order by cast(vr_code as int)";
                }
                DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table(Query, Constr.constr);
                helpdialog hvr = new helpdialog(dt, txtVarietyCode, 1);
                hvr.ShowDialog();
            }
        }
        private void txtVarietyCode_DoubleClick(object sender, EventArgs e)
        {
            txtVarietyCodeHelp();
        }

        private void txtCanetypeCode_TextChanged(object sender, EventArgs e)
        {
            txtCaneTypeName.Text = "";
            if (txtCanetypeCode.Text.Trim().Length > 0)
            {
                txtCaneTypeName.Text = Acti.GetActivityNameTOPlantCode(txtCanetypeCode.Text.Trim());
            }
        }

        private void txtCanetypeCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtPlantIDHelp();
            }
        }

        private void txtCanetypeCode_DoubleClick(object sender, EventArgs e)
        {
            txtPlantIDHelp();
        }

        private void txtCanetypeCode_Leave(object sender, EventArgs e)
        {
            if (txtCaneTypeName.Text.Trim() == "" && txtCanetypeCode.Text.Trim() != "")
            {
                MessageBox.Show("Cane Type Not Valid");
                txtCanetypeCode.Text = "";
            }
        }
        void txtPlantIDHelp()
        {

            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select cast(cane_type_cd as VARCHAR(10))ct_code,cast(cane_type_name as VARCHAR(100))ct_name  from cane_type ", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtCanetypeCode, 1);
            hvr.ShowDialog();

        }

        private void txtCategCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtVarietyCode.Text = "";
            string Data = txtCategCode.SelectedItem.ToString();
            if (Data.Length > 0)
            {
                txtct.Text = cane.GetCaneTypeCode(Data);
            }
        }

        void DongaUpdate()
        {
            try
            {
                DataRow dr = Gross.getDongaCount();
                if (dr != null)
                {
                    int _DCart, _Dtrolley, _DTractorCart, _Dcentretrucks, _Dcentretrala;
                    int.TryParse(dr["centretrucks"].ToString(), out _Dcentretrucks);
                    int.TryParse(dr["centretrala"].ToString(), out _Dcentretrala);
                    lblnosoftruck.Text = _Dcentretrucks.ToString() + "/" + (GWControl.CENTRE_MAXIMUM_TRUCK_AT_DONGA - _Dcentretrucks);
                    lblnosoftrala.Text = _Dcentretrala.ToString() + "/" + (GWControl.CENTRE_MAXIMUM_TRALA_AT_DONGA - _Dcentretrala);
                    if (GWControl.PURCHASE_MAXIMUM_CART_OR_TROLLEY_AT_DONGA_IMPLEMENT == 1)
                    {
                        int.TryParse(dr["cart"].ToString(), out _DCart);
                        int.TryParse(dr["trolley"].ToString(), out _Dtrolley);
                        int.TryParse(dr["tactorcart"].ToString(), out _DTractorCart);
                        lblnosofcart.Text = _DCart.ToString() + "/" + (GWControl.PURCHASE_MAXIMUM_CART_AT_DONGA - _DCart);
                        lblnosoftrolley.Text = _Dtrolley.ToString() + "/" + (GWControl.PURCHASE_MAXIMUM_TROLLEY_AT_DONGA - _Dtrolley);
                        lblnosoftactorcart.Text = _DTractorCart.ToString() + "/" + (GWControl.PURCHASE_MAXIMUM_TRACTORCART_AT_DONGA - _DTractorCart);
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
                        if (GWControl.PURCHASE_MAXIMUM_TRACTORCART_AT_DONGA == 0)
                        {
                            lblnosoftactorcart.Visible = false;
                            lblnosoftactorcart_Heading.Visible = false;
                        }

                    }
                    else if (GWControl.PURCHASE_MAXIMUM_CART_OR_TROLLEY_AT_DONGA_IMPLEMENT == 2)
                    {
                        DataRow drCounter = Gross.getDongaCountByCounter();
                        if (drCounter != null)
                        {
                            int PURCHASE_MAXIMUM_CART_AT_DONGA = 0;
                            int PURCHASE_MAXIMUM_TROLLEY_AT_DONGA = 0;
                            int PURCHASE_MAXIMUM_TRACTORCART_AT_DONGA = 0;
                            DataTable dtLimit = Gross.getDongaLimitByCounter();
                            if (dtLimit != null && dtLimit.Rows.Count > 0)
                            {
                                foreach (DataRow drLimit in dtLimit.Rows)
                                {
                                    if (drLimit["VY_MODE_GROUP"].ToString() == "1")
                                    {
                                        int.TryParse(drLimit["VY_MAX_COUNT"].ToString(), out PURCHASE_MAXIMUM_CART_AT_DONGA);
                                    }
                                    else if (drLimit["VY_MODE_GROUP"].ToString() == "2")
                                    {
                                        int.TryParse(drLimit["VY_MAX_COUNT"].ToString(), out PURCHASE_MAXIMUM_TROLLEY_AT_DONGA);
                                    }
                                    else if (drLimit["VY_MODE_GROUP"].ToString() == "3")
                                    {
                                        int.TryParse(drLimit["VY_MAX_COUNT"].ToString(), out PURCHASE_MAXIMUM_TRACTORCART_AT_DONGA);
                                    }
                                }

                            }
                            int.TryParse(drCounter["cart"].ToString(), out _DCart);
                            int.TryParse(drCounter["trolley"].ToString(), out _Dtrolley);
                            int.TryParse(drCounter["tactorcart"].ToString(), out _DTractorCart);
                            lblnosofcart.Text = _DCart.ToString() + "/" + (PURCHASE_MAXIMUM_CART_AT_DONGA - _DCart);
                            lblnosoftrolley.Text = _Dtrolley.ToString() + "/" + (PURCHASE_MAXIMUM_TROLLEY_AT_DONGA - _Dtrolley);
                            lblnosoftactorcart.Text = _DTractorCart.ToString() + "/" + (PURCHASE_MAXIMUM_TRACTORCART_AT_DONGA - _DTractorCart);
                            if (_DCart < PURCHASE_MAXIMUM_CART_AT_DONGA)
                            {
                                lblnosofcart.ForeColor = Color.Green;
                                lblnosofcart_Heading.ForeColor = Color.Green;
                            }
                            else
                            {
                                lblnosofcart.ForeColor = Color.Red;
                                lblnosofcart_Heading.ForeColor = Color.Red;
                            }
                            if (_Dtrolley < PURCHASE_MAXIMUM_TROLLEY_AT_DONGA)
                            {
                                lblnosoftrolley.ForeColor = Color.Green;
                                lblnosoftrolley_Heading.ForeColor = Color.Green;
                            }
                            else
                            {
                                lblnosoftrolley.ForeColor = Color.Red;
                                lblnosoftrolley_Heading.ForeColor = Color.Red;
                            }

                            if (_DTractorCart < PURCHASE_MAXIMUM_TRACTORCART_AT_DONGA)
                            {
                                lblnosoftactorcart.ForeColor = Color.Green;
                                lblnosoftactorcart_Heading.ForeColor = Color.Green;
                            }
                            else
                            {
                                lblnosoftactorcart.ForeColor = Color.Red;
                                lblnosoftactorcart_Heading.ForeColor = Color.Red;
                            }
                            if (PURCHASE_MAXIMUM_TRACTORCART_AT_DONGA == 0)
                            {
                                lblnosoftactorcart.Visible = false;
                                lblnosoftactorcart_Heading.Visible = false;
                            }
                        }
                    }

                    #region Centre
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
                    #endregion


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



        private void txtVillCode_TextChanged(object sender, EventArgs e)
        {
            txtVillName.Text = new Village().get_village_Name(txtVillCode.Text.Trim());
        }
        private void txtIndent_Leave(object sender, EventArgs e)
        {

        }

        private void txtCaneCatCode_TextChanged(object sender, EventArgs e)
        {
            //CmbCaneCategory.Text = "";
            //if (txtCaneCatCode.Text.Trim().Length > 0)
            //{
            //    CmbCaneCategory.Text = cane.GetCaneType(txtCaneCatCode.Text.Trim());
            //}
        }
        void UpdateLastData()
        {
            lblLastGrossslip.Text = txtGrossSlipNo.Text;
            lblLastIndentNo.Text = txtIndent.Text;
            lblLastTokenNo.Text = txtTokenNo.Text;
            lblLastVillCode.Text = txtVillCode.Text;
            lblLastVillageName.Text = txtVillName.Text;
            lblLastGrossWeight.Text = txtGrossWt.Text;
            lblLastGrowercode.Text = txtGrowerCode.Text;
            lblLastGrowerName.Text = (txtGrowerName.Text + " S/O " + txtSoHo.Text).ToString().ToUpper();
        }
        #endregion
    }
}
