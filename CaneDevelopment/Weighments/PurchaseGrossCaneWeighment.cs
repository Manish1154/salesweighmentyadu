using NFCcardreader;
using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Media;
using System.Text;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Speech;

namespace CaneDevelopment.Weighment
{

    public partial class PurchaseGrossCaneWeighment : SForm
    {
        #region Object Creation
        VibrantLib.Classes.Weighment.PurGross Gross = new VibrantLib.Classes.Weighment.PurGross();
        VibrantLib.Classes.Weighment.TGT tgt = new VibrantLib.Classes.Weighment.TGT();
        VibrantLib.Classes.Weighment.PurTokenCaneWt tok = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.Weighment.PurTokenCaneWt token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        DigitizerType digitizer = new DigitizerType();
        VibrantLib.Classes.Cane cane = new Cane();
        VibrantLib.Classes.Varity varity = new Varity();
        VibrantLib.Classes.ModeOfSupply Mod = new ModeOfSupply();
        VibrantLib.Classes.Season season = new Season();
        SerialPort port = new SerialPort();
        SerialPort Port1 = new SerialPort();
        Speaker speaker = new Speaker();
        System.IO.StreamReader fileToPrint;
        System.Drawing.Font printFont;
        SmartCard smCard = new SmartCard();
        SerialPort TraficLightPort = new SerialPort();
        #endregion

        #region Variable creation
        bool GreenBtnPrassed = false;
        bool Wtvalue = false; VibrantLib.Server.Command cmd = null;
        string btn = "0";
        public string s = "";
        int CountSWt = 0; string PWt = "0";
        string FImagName = " ", BImagName = " ";
        string Grow = "";
        string MaxWt = "0.00"; string MinWt = "0.00", Max_To_Max = "0.00";
        string CardNo = "";
        bool soundplaying = false;
        SoundPlayer playingplayer = null;
        int soundlavel = 0;
        public static int CameraMode = 0;
        public static int Mode_Seq_Free = 0;
        public static string _CardNo = "";
        public bool card = false;
        int timer1willstart = 1, Retry = 0;
        string tokNO = ""; DateTime tokDatetime; string TokImageF = ""; string TokImageB = ""; string ModeGroup = "0"; int IsSeqAllow = 0;
        public static bool IsAuditLog = true;
        public static bool IsProceedPress = false;
        public static bool ReadWeightflg = false;
        int LastWeigtReadTime = 0;
        public static int _PButtonClick = 0;
        public static string _SubDelMode = "0";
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
                    if (axVLCPlugin21.playlist.itemCount <= 0)
                    {
                        axVLCPlugin21.playlist.add(convertedURI);
                        axVLCPlugin21.playlist.play();
                    }
                    else
                    {
                        axVLCPlugin21.playlist.stop();
                        Thread.Sleep(3000);
                        axVLCPlugin21.playlist.play();
                    }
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
                    if (axVLCPlugin22.playlist.itemCount <= 0)
                    {
                        axVLCPlugin22.playlist.add(convertedURI2);
                        axVLCPlugin22.playlist.play();
                    }
                    else
                    {
                        axVLCPlugin22.playlist.stop();
                        Thread.Sleep(3000);
                        axVLCPlugin22.playlist.play();
                    }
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
                speaker.Speak(@"WAV\contact to IT to repair camera.wav");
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
                speaker.Speak(@"WAV\contact to IT to repair camera.wav");
            }
        }
        void axVLCPlugin22_StreamStarted()
        {
            axVLCPlugin22.Visible = true;
        }
        #endregion

        #region SpeakerEvent
        void speaker_OnPlayComplete(object sender, PlayEventArgs e)
        {
            soundplaying = false;
            playingplayer = e.PlayingPlayer;
        }
        void speaker_OnPlayStarted(object sender, PlayEventArgs e)
        {
            soundplaying = true;
            playingplayer = e.PlayingPlayer;
        }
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
            if (GWControl.KANTA_PROCEED_BTN == 1)
            {
                savebtn1.Enabled = true;
            }
            else
            {
                savebtn1.Enabled = false;
            }
            label30.Text = "WEIGHTPORT:" + GWControl.KANTA_WEIGHTPORTNAME.ToString() + "   BUTTONPORT:" + GWControl.KANTA_BUTTONPORTNAME.ToString() + "   LPT:" + GWControl.KANTA_LPTPURCHASE.ToString() + "   TLPORT:" + GWControl.KANTA_TRAFFICLIGHT_PORT.ToString(); 
            PBTF.Image = null;
            PBTB.Image = null;
            san_form1.start();
            Wtvalue = true;
            IsProceedPress = false;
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
                    speaker.Speak(@"WAV\Transaction Not Allow.wav");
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
            if (GWControl.KANTA_BUTTONPORTNAME != "")
            {
                try
                {
                    Port1.PortName = GWControl.KANTA_BUTTONPORTNAME.ToString();
                }
                catch (Exception ex)
                {

                }

            }
            else
            {
                Mess += "\n Set push Button Port";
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
                    lblError.Text = "Indicator Not Connected";
                    //port.RtsEnable = true;
                    //port.DtrEnable = true;
                    port.Open();
                    port.DataReceived += new SerialDataReceivedEventHandler(port_DataReceived);
                }
                catch (Exception ex)
                {
                    lblError.Text = "Indicator Not Connected";
                }
                try
                {
                    if (Port1.IsOpen)
                        Port1.Close();
                    Port1.RtsEnable = true;
                    Port1.Open();
                    Port1.ReadTimeout = 500;
                }
                catch (Exception ex)
                {

                }
                try
                {
                    if ( GWControl.KANTA_TRAFFICLIGHT_PORT.Trim() != "" && GWControl.KANTA_TRAFFIC_LIGHT_IMPLEMENT==1)
                    {
                        TraficLightPort.PortName = GWControl.KANTA_TRAFFICLIGHT_PORT.ToString();
                        if (TraficLightPort.IsOpen)
                            TraficLightPort.Close();
                        TraficLightPort.BaudRate = 9600;
                        TraficLightPort.DataBits = 8;
                        TraficLightPort.StopBits = StopBits.One;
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
            speaker.OnPlayComplete += speaker_OnPlayComplete;
            speaker.OnPlayStarted += speaker_OnPlayStarted;
            bool IsConnected = false;
            string cardnumber = smCard.getCardNumber(out IsConnected);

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
            txtCutwt.Visible = false;
        }
        private void CardFirst()
        {
            #region timer code
            _PButtonClick = 0;
            if (!soundplaying && !GreenBtnPrassed)
            {

                try
                {
                    timer1.Stop();
                    RED_LIGHT_ON = 1;
                    lblError.Text = "";
                    #region CheckCamera
                    if (CameraMode == 1 || CameraMode == 3)
                    {
                        if (!axVLCPlugin21.playlist.isPlaying)
                        {
                            axVLCPlugin21_StreamStopped();
                            Thread.Sleep(1000 * 2);
                            PlayCam();
                            Thread.Sleep(1000 * 5);
                            return;
                        }
                    }
                    if (CameraMode == 2 || CameraMode == 3)
                    {
                        if (!axVLCPlugin22.playlist.isPlaying)
                        {
                            axVLCPlugin22_StreamStopped();
                            Thread.Sleep(1000 * 2);
                            PlayCam();
                            Thread.Sleep(1000 * 5);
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
                        if (timer2.Enabled)
                        {
                            timer2.Stop();
                            Port1.DiscardInBuffer();
                            Port1.DiscardOutBuffer();
                        }
                    }
                    PWt = TempS;
                    lblGrossWT.Text = TempS + " KG";
                    if (CountSWt > 30 && TempS != "0")
                    {
                        if (!card)
                        {
                            lblError.ForeColor = Color.YellowGreen;
                            lblError.Text = "KRIPYA KANTA KHALI KAREN";
                            speaker.Speak(@"WAV\kripya kanta khali karen.wav");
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
                        //min weight
                        if (Convert.ToInt32(TempS) < GWControl.SMART_MIN_WEIGHT)
                        {
                            return;
                        }
                        bool IsConnected = false;
                        string _cardnumber = smCard.getCardNumber(out IsConnected);
                        if (IsConnected && txtTokenNo.Text == "")
                        {
                            string cardnumber = _cardnumber;
                            if (cardnumber.Length > 1)
                            {
                                CardNo = cardnumber;
                                txtTokenNo.Text = "";
                                if (CardNo != null && CardNo != "")
                                {
                                    _CardNo = AssCardNo.GetCardNo(CardNo);
                                    int _CardStatus = token.CheckCardStatus(CardNo);

                                    #region CARD FENCING
                                    if (_CardStatus == 0)//Card Is free
                                    {
                                        speaker.Speak(@"WAV\not issued card for weigh.wav");
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "CARD NOT ISSUED (CARD STATUS IS ZERO)";
                                        CardNo = "";
                                        return;
                                    }
                                    else if (_CardStatus == 1)//Card Purchase Token Done
                                    {
                                        //OPEN PURCHASE GROSS
                                        //PurchaseGrossCaneWeighment frm = new PurchaseGrossCaneWeighment();
                                        //frm.card = true;
                                        //((frmMain)this.MdiParent).CloseAndOpenform(frm, ((frmMain)this.MdiParent).purchaseGrossToolStripMenuItem);
                                        //timer1willstart = 0;
                                        //this.Close();
                                    }
                                    else if (_CardStatus == 2)//Card Purchase Gross Done
                                    {
                                        //OPEN PURCHASE TARE
                                        DisposeForm();
                                        PurchaseTareCaneWeighment frm = new PurchaseTareCaneWeighment();
                                        frm.card = true;
                                        ((frmMain)this.MdiParent).CloseAndOpenform(frm, ((frmMain)this.MdiParent).purchaseTareToolStripMenuItem);
                                        this.Close();
                                        return;
                                    }
                                    else if (_CardStatus == 3)//Card Purchase Tare Done
                                    {
                                        //OPEN PURCHASE EXIT COUNTER
                                    }
                                    else if (_CardStatus == 4)//Card Centre Truck Token Done
                                    {
                                        //OPEN CENTRE TRUCK GROSS
                                        DisposeForm();
                                        GrossWeighment frm = new GrossWeighment();
                                        frm.card = true;
                                        ((frmMain)this.MdiParent).CloseAndOpenform(frm, ((frmMain)this.MdiParent).centreGrossToolStripMenuItem);
                                        this.Close();
                                        return;
                                    }
                                    else if (_CardStatus == 5)//Card Centre Truck Gross Done
                                    {
                                        //OPEN CENTRE TRUCK TARE
                                        DisposeForm();
                                        TareWeighment frm = new TareWeighment();
                                        frm.card = true;
                                        ((frmMain)this.MdiParent).CloseAndOpenform(frm, ((frmMain)this.MdiParent).centreTareToolStripMenuItem);
                                        this.Close();
                                        return;
                                    }
                                    else if (_CardStatus == 6)//Card Centre Truck Tare Done
                                    {
                                        //OPEN CENTRE TRUCK EXIT COUNTER
                                    }
                                    #endregion
                                    string CNo = token.checkTokenvalid(_CardNo);
                                    if (CNo == null || CNo == "")
                                    {
                                        speaker.Speak(@"WAV\CardAllRaedyWT.wav");
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "THIS CARD NOT FOUND IN TOKEN";
                                        CardNo = "";
                                        return;
                                    }
                                    else
                                    {
                                        txtTokenNo.Text = CNo;
                                    }

                                }
                                else
                                {
                                    lblError.ForeColor = Color.YellowGreen;
                                    lblError.Text = "PUT TOKEN CARD ON CARD READER FOR NEXT WEIGHMENT";
                                    speaker.Speak(@"WAV\PUT TOKEN CARD FOR NEXT WEIGHMENT.wav");
                                    return;
                                }
                            }
                            else
                            {
                                lblError.ForeColor = Color.YellowGreen;
                                lblError.Text = "PUT TOKEN CARD ON CARD READER FOR NEXT WEIGHMENT";
                                speaker.Speak(@"WAV\PUT TOKEN CARD FOR NEXT WEIGHMENT.wav");
                                return;
                            }

                        }
                        else if (IsConnected)
                        {
                            string cardnumber = _cardnumber;
                            if (CardNo == "" || cardnumber.Length == 0)
                            {
                                /// Card Card reader par rakhe
                                /// 
                                lblError.ForeColor = Color.YellowGreen;
                                lblError.Text = "PUT TOKEN CARD ON CARD READER FOR NEXT WEIGHMENT";
                                speaker.Speak(@"WAV\PUT TOKEN CARD FOR NEXT WEIGHMENT.wav");
                                AllReset();
                                txtTokenNo.Text = "";
                                soundlavel = 0;
                                return;
                            }
                        }
                        if (CountSWt > 31 && CardNo != null && CardNo != "")
                        {
                            ///sound lavel => if weight will change then it will 0 and go inside the if 
                            ///otherwise bypass this if block
                            ///

                            if (soundlavel < 1)
                            {
                                #region Validation
                                if (GWControl.GROSS_MODE_WEBRIDGE_VALIDATE == 1)
                                {
                                    if (!token.CheckModeforCounter(GWControl.KANTA_COUNTERNO, txtModeOfSupp.Text, txtVillCode.Text))
                                    {
                                        speaker.Speak(@"WAV\wb_validate.wav");
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "Invalid Counter{" + GWControl.KANTA_COUNTERNO + "} For This Mode{" + txtModeOfSupp.Text + "}";
                                        timer1.Interval = 2000;
                                        soundlavel = 0;
                                        return;
                                    }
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
                                            speaker.Speak(@"WAV\maintain queue.wav");
                                            lblError.ForeColor = Color.Red;
                                            lblError.Text = "ALREADY  TAG WITH REASON(51)  \" UNSERIAL TOKEN TO GROSS -PURCHASE\"";
                                            timer1.Interval = 2000;
                                            soundlavel = 0;
                                            return;
                                        }
                                    }

                                    if (txtCategCode.Text.ToUpper().Trim() != "0")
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
                                                    lblError.Text = "Token is Out of Sequence-Advance";
                                                }
                                                else
                                                {
                                                    lblError.Text = "Token is Out of Sequence-Back";
                                                }
                                                speaker.Speak(@"WAV\maintain queue.wav");
                                                timer1.Interval = 2000;
                                                soundlavel = 0;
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

                                if (GWControl.PURCHASE_MAXIMUM_CART_OR_TROLLEY_AT_DONGA_IMPLEMENT == 1)
                                {
                                    if (!GWControl.CheckPURCHASE_MAXIMUM_CART_OR_TROLLEY_AT_DONGA(txtTokenNo.Text, ModeGroup))
                                    {
                                        speaker.Speak(@"WAV\MAX-DONGA.wav");
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "MAXIMUM CART OR TROLLEY AT DONGA";
                                        timer1.Interval = 2000;
                                        soundlavel = 0;
                                        return;
                                    }
                                }

                                if (IsProceedPress)
                                {

                                    if (GWControl.PURCHASE_GROSS_CONSECUTIVE_WEIGHT_CHECK_IMPLEMENT == 1)
                                    {
                                        if (GWControl.CheckAbnormalStatus("1", txtTokenNo.Text.Trim(), "21"))
                                        {
                                            lblError.ForeColor = Color.Red;
                                            lblError.Text = "ALREADY TAG WITH  REASON(21)  \"CONSECUTIVE GROSS WEIGHT DIFFRENCE-PURCHASE\"";
                                            speaker.Speak(@"WAV\CONSECUTIVE.wav");
                                            timer1.Interval = 2000;
                                            soundlavel = 0;
                                            return;
                                        }
                                        string Action = "", Anumber = "", RefIndent = "0";
                                        string PrToken = Gross.getLastGrossWt(ModeGroup, out Action, out Anumber, out RefIndent);
                                        if (PrToken != "")
                                        {
                                            string Wt = GWControl.PURCHASE_GROSS_CONSECUTIVE_WEIGHT_IN_KG.ToString();
                                            Double diff = (Convert.ToDouble(txtGrossWt.Text) - Convert.ToDouble(PrToken) * 100);
                                            Double DWT = Convert.ToDouble(Wt);
                                            if (diff >= DWT || (diff + DWT) <= 0)
                                            {
                                            }
                                            else
                                            {
                                                GWControl.InsertAbnormal("1", txtTokenNo.Text.Trim(), Anumber, "99", "0", txtCounterNo.Text, "2", "21", "0", "0", "Purchase Gross(KG):" + txtGrossWt.Text + " Cons.Wt.Diff.(KG):" + Wt + "");
                                                //if (GWControl.SetData(61).ToString() != txtTokenNo.Text.Trim())
                                                if (!GWControl.CheckAbnormalAllow("1", txtTokenNo.Text.Trim(), "21"))
                                                {
                                                    //speaker.Speak(@"WAV\weightment done of this vehicle.wav");
                                                    speaker.Speak(@"WAV\CONSECUTIVE.wav");
                                                    lblError.ForeColor = Color.Red;
                                                    //lblError.Text = "CONSECUTIVE WEIGHT FOUND IN " + Action + " WEIGHT " + PrToken + " AND TOKEN " + Anumber;
                                                    lblError.Text = "CONSECUTIVE GROSS WEIGHT FOUND WITH REFRENCE NO " + Anumber;
                                                    timer1.Interval = 2000;
                                                    soundlavel = 0;
                                                    return;
                                                }
                                            }
                                        }
                                    }
                                    if (GWControl.TOKEN_TO_GROSS_TIME_CHECK_IMPLEMENT >= 1)
                                    {
                                        if (GWControl.TOKEN_TO_GROSS_TIME_CHECK_IMPLEMENT == 1)
                                        {
                                            if (GWControl.CheckAbnormalStatus("1", txtTokenNo.Text.Trim(), "8"))
                                            {
                                                lblError.ForeColor = Color.Red;
                                                speaker.Speak(@"WAV\LATE-COMMING.wav");
                                                lblError.Text = "ALREADY TAG WITH  REASON(8)  \"MAX TIME GAP BETWEEN TOKEN GROSS TIME - PURCHASE  \"";
                                                timer1.Interval = 2000;
                                                soundlavel = 0;
                                                return;
                                            }
                                            if (GWControl.CheckAbnormalStatus("1", txtTokenNo.Text.Trim(), "9"))
                                            {
                                                lblError.ForeColor = Color.Red;
                                                speaker.Speak(@"WAV\EARLY-COMMING.wav");
                                                lblError.Text = "ALREADY TAG WITH  REASON(9)  \"MIN TIME GAP BETWEEN TOKEN GROSS TIME - PURCHASE  \"";
                                                timer1.Interval = 2000;
                                                soundlavel = 0;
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
                                                    speaker.Speak(@"WAV\LATE-COMMING.wav");
                                                    lblError.Text = "ABNORMALLY COMING LATE FOR GROSS";
                                                }
                                                else
                                                {
                                                    speaker.Speak(@"WAV\EARLY-COMMING.wav");
                                                    lblError.Text = "ABNORMALLY COMING EARLY FOR GROSS";
                                                }
                                                timer1.Interval = 2000;
                                                soundlavel = 0;
                                                return;
                                            }
                                        }
                                    }
                                    bool CheckHada = true;
                                    if (GWControl.BURNT_CANE_HADA_FREE == 1 && txtCategCode.Text.ToUpper().Trim() == "0")
                                    {
                                        CheckHada = false;
                                    }
                                    if (GWControl.PURCHASE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT >= 1 && CheckHada)
                                    {
                                        bool IsAllow = true;
                                        if (GWControl.PURCHASE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT == 1)
                                        {
                                            if (GWControl.CheckAbnormalStatus("1", txtTokenNo.Text.Trim(), "14"))
                                            {
                                                speaker.Speak(@"WAV\over weight.wav");
                                                lblError.ForeColor = Color.Red;
                                                lblError.Text = "ALREADY TAG WITH  REASON(14)  \"MAXIMUM GROSS WEIGHT FOR PURCHASE\"";
                                                timer1.Interval = 2000;
                                                soundlavel = 0;
                                                return;
                                            }
                                            if (GWControl.CheckAbnormalStatus("1", txtTokenNo.Text.Trim(), "15"))
                                            {
                                                speaker.Speak(@"WAV\less weight.wav");
                                                lblError.ForeColor = Color.Red;
                                                lblError.Text = "ALREADY TAG WITH  REASON(15)  \"MINIMUM GROSS WEIGHT FOR PURCHASE\"";
                                                timer1.Interval = 2000;
                                                soundlavel = 0;
                                                return;
                                            }
                                        }
                                        if (GWControl.PURCHASE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT == 1 || txtCategCode.Text.ToUpper().Trim() == "0")
                                        {
                                            IsAllow = true;
                                        }
                                        else
                                        {
                                            IsAllow = false;
                                        }

                                        if (Convert.ToDecimal(MaxWt) < (Convert.ToDecimal(txtGrossWt.Text) / 100))
                                        {
                                            /// weight grater then limit
                                            ///   "Gross Wt:292.2 Max Gross Wt: 140"

                                            GWControl.InsertAbnormal("1", txtTokenNo.Text.Trim(), "0", txtModeOfSupp.Text.Trim(), "0", txtCounterNo.Text, "2", "14", "0", "0", "Gross Wt:" + Math.Round((Convert.ToDecimal(txtGrossWt.Text) / 100), 2) + " Max Gross Wt:" + MaxWt + "");
                                            //if (GWControl.SetData(64).ToString() != txtTokenNo.Text.Trim())
                                            if (!GWControl.CheckAbnormalAllow("1", txtTokenNo.Text.Trim(), "14", IsAllow))
                                            {
                                                speaker.Speak(@"WAV\over weight.wav");
                                                lblError.ForeColor = Color.Red;
                                                lblError.Text = "ALLOW MAXIMUM WEIGHT  " + MaxWt + " QUINTAL ";
                                                if (GWControl.SubDelMode == 1)
                                                {
                                                    MaxWt = GWControl.GetModeData(_SubDelMode, 2).ToString();
                                                }
                                                else
                                                {
                                                    MaxWt = GWControl.GetModeData(txtModeOfSupp.Text, 2).ToString();
                                                }
                                                timer1.Interval = 2000;
                                                soundlavel = 0;
                                                return;
                                            }
                                        }
                                        else if (Convert.ToDecimal(MinWt) > (Convert.ToDecimal(txtGrossWt.Text) / 100))
                                        {

                                            //if (GWControl.SetData(63).ToString() != txtTokenNo.Text.Trim())
                                            GWControl.InsertAbnormal("1", txtTokenNo.Text.Trim(), "0", txtModeOfSupp.Text.Trim(), "0", txtCounterNo.Text, "2", "15", "0", "0", "Gross Wt:" + Math.Round((Convert.ToDecimal(txtGrossWt.Text) / 100), 2) + " Min Gross Wt:" + MinWt + "");
                                            if (!GWControl.CheckAbnormalAllow("1", txtTokenNo.Text.Trim(), "15", IsAllow))
                                            {
                                                /// weight less then limit
                                                speaker.Speak(@"WAV\less weight.wav");
                                                lblError.ForeColor = Color.Red;
                                                lblError.Text = "ALLOW MINIMUM WEIGHT " + MinWt + " QUINTAL ";
                                                if (GWControl.SubDelMode == 1)
                                                {
                                                    MinWt = GWControl.GetModeData(_SubDelMode, 1).ToString();
                                                }
                                                else
                                                {
                                                    MinWt = GWControl.GetModeData(txtModeOfSupp.Text, 1).ToString();
                                                }
                                                timer1.Interval = 2000;
                                                soundlavel = 0;
                                                return;
                                            }
                                        }
                                    }
                                    if (GWControl.FACTORY_CODE == 54 && txtCategCode.Text.ToUpper().Trim() != "0")
                                    {
                                        if (GWControl.SubDelMode == 1)
                                        {
                                            Max_To_Max = GWControl.GetModeData(_SubDelMode, 6).ToString();
                                        }
                                        else
                                        {
                                            Max_To_Max = GWControl.GetModeData(txtModeOfSupp.Text, 6).ToString();
                                        }
                                        if (Convert.ToDecimal(Max_To_Max) < (Convert.ToDecimal(txtGrossWt.Text) / 100))
                                        {
                                            lblError.Text = "ALLOW MAX TO MAX WEIGHT  " + Max_To_Max + " QUINTAL ";
                                            speaker.Speak(@"WAV\over weight.wav");
                                            lblError.ForeColor = Color.Red;
                                            lblError.Text = "ALLOW MAX TO MAX WEIGHT  " + Max_To_Max + " QUINTAL ";
                                            timer1.Interval = 2000;
                                            soundlavel = 0;
                                            return;
                                        }
                                    }
                                }
                                #endregion
                                soundlavel = 1;
                                return;
                            }
                            /// " jo ki sahi hai "
                            if (!GreenBtnPrassed)
                            {
                                if (soundlavel < 2)
                                {
                                    if (string.IsNullOrEmpty(TempS) || (!Double.TryParse(TempS, out TDouble)))
                                    {
                                        //lblError.ForeColor = Color.Red;
                                        //lblError.Text = "Weight Not Found IN S";
                                        //timer1.Interval = 1000;
                                        //soundlavel = 0;
                                        //return;
                                        s = txtGrossWt.Text;
                                    }
                                    double currentwt = Convert.ToDouble(TempS);
                                    if (Convert.ToDouble(txtGrossWt.Text) != currentwt)
                                    {
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "Weight Not Match(" + txtGrossWt.Text + " Current " + currentwt + ")";
                                        timer1.Interval = 1000;
                                        soundlavel = 0;
                                        return;
                                    }
                                    //speaker.Speak(@"WAV\right weight.wav");
                                    soundlavel++;
                                    return;
                                }
                                if (string.IsNullOrEmpty(s) || (!Double.TryParse(s, out TDouble)))
                                {
                                    //lblError.ForeColor = Color.Red;
                                    //lblError.Text = "Weight Not Found IN S 2";
                                    //timer1.Interval = 1000;
                                    //soundlavel = 0;
                                    //return;
                                    s = txtGrossWt.Text;
                                }
                                double b = Convert.ToDouble(txtGrossWt.Text) - Convert.ToDouble(s);
                                b = Math.Abs(b);
                                if (!GreenBtnPrassed && b <= 5)
                                {
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = "TIMER2 CALL 1";
                                    timer1willstart = 0;
                                    timer2.Start();
                                }
                            }
                            if (!timer2.Enabled)
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "TIMER2 CALL 2";
                                timer2.Start();
                            }
                        }
                    }
                    else
                    {
                        lblGrossWT.ForeColor = Color.Red;
                        // sound lavel => if weight change during the process then set to 0 for speak weight agin after stable weight
                        soundlavel = 0;
                        //btnProceed.Enabled = false;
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
                        AllReset();
                        txtTokenNo.Text = "";
                        IsProceedPress = false;
                        lblError.ForeColor = Color.YellowGreen;
                        lblError.Text = "KRIPYA APNA VAHAN KANTE PAR CHADYEN";
                        speaker.Speak(@"WAV\kripya apna vahan kante pr chadyen.wav");
                        IsAuditLog = true;
                        RED_LIGHT_ON = 0;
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
                    TraficLightControl();
                    if (timer1willstart == 1)
                        timer1.Start();
                }
            }
            #endregion
        }
        private void btnProceed_Click(object sender, EventArgs e)
        {
        RetryInsert:
            try
            {
                // lblError.Text = "Proceed Click";
                if (txtGrossWt.Text.Trim() != "0" && txtGrossWt.Text.Trim() != "")
                {
                    IsProceedPress = true;
                    if (validate())
                    {
                        if (!(GWControl.DIGITIZER_ONLINE == 1 && GWControl.KANTA_DIGITIZER_OFFLINE == 1))
                        {
                            try
                            {
                                this.Cursor = Cursors.WaitCursor;
                                ReadWeightflg = false;
                                LastWeigtReadTime = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));
                                if (GWControl.DEVLOPMENT_MODE == 1)
                                {
                                    ReadWeightflg = true;
                                }
                                while (!ReadWeightflg)
                                {
                                    Thread.Sleep(100);
                                }
                                int _diff = Convert.ToInt32(DateTime.Now.ToString("HHmmss")) - LastWeigtReadTime;
                                if (_diff > 5)
                                {
                                    this.Cursor = Cursors.Default;
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = "WEIGHT DIGITIZER NOT CONNECTED";
                                    if (timer2.Enabled)
                                    {
                                        timer2.Stop();
                                    }
                                    GreenBtnPrassed = false;
                                    card = true;
                                    soundlavel = 0;
                                    Retry = 0;
                                    DongaUpdate();
                                    timer1.Interval = 1000 * 2;
                                    timer1willstart = 1;
                                    timer1.Start();
                                    return;
                                }
                                this.Cursor = Cursors.Default;
                            }
                            catch (Exception ex)
                            {
                                this.Cursor = Cursors.Default;
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "WEIGHT DIGITIZER NOT CONNECTED";
                                if (timer2.Enabled)
                                {
                                    timer2.Stop();
                                }
                                GreenBtnPrassed = false;
                                card = true;
                                soundlavel = 0;
                                Retry = 0;
                                DongaUpdate();
                                timer1.Interval = 1000 * 2;
                                timer1willstart = 1;
                                timer1.Start();
                                return;
                            }
                        }
                        lblError.Text = "";
                        #region Validation
                        decimal twt;
                        decimal.TryParse(txtGrossWt.Text.Trim(), out twt);
                        if (twt <= 0)
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "WEIGHT NOT FOUND";
                            if (timer2.Enabled)
                            {
                                timer2.Stop();
                            }
                            GreenBtnPrassed = false;
                            card = true;
                            soundlavel = 0;
                            Retry = 0;
                            DongaUpdate();
                            timer1.Interval = 1000 * 2;
                            timer1willstart = 1;
                            timer1.Start();
                            return;
                        }
                        if (GWControl.PURCHASE_MAXIMUM_CART_OR_TROLLEY_AT_DONGA_IMPLEMENT == 1)
                        {
                            if (!GWControl.CheckPURCHASE_MAXIMUM_CART_OR_TROLLEY_AT_DONGA(txtTokenNo.Text, ModeGroup))
                            {
                                //speaker.Speak(@"WAV\weightment done of this vehicle.wav");
                                speaker.Speak(@"WAV\MAX-DONGA.wav");
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "MAXIMUM CART OR TROLLEY AT DONGA";
                                if (timer2.Enabled)
                                {
                                    timer2.Stop();
                                }
                                GreenBtnPrassed = false;
                                card = true;
                                soundlavel = 0;
                                Retry = 0;
                                DongaUpdate();
                                timer1.Interval = 1000 * 2;
                                timer1willstart = 1;
                                timer1.Start();
                                return;

                            }
                        }
                        if (GWControl.PURCHASE_GROSS_CONSECUTIVE_WEIGHT_CHECK_IMPLEMENT == 1)
                        {
                            if (GWControl.CheckAbnormalStatus("1", txtTokenNo.Text.Trim(), "21"))
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALREADY TAG WITH  REASON(21)  \"CONSECUTIVE GROSS WEIGHT DIFFRENCE-PURCHASE\"";
                                speaker.Speak(@"WAV\CONSECUTIVE.wav");
                                if (timer2.Enabled)
                                {
                                    timer2.Stop();
                                }
                                GreenBtnPrassed = false;
                                card = true;
                                soundlavel = 0;
                                Retry = 0;
                                DongaUpdate();
                                timer1.Interval = 1000 * 2;
                                timer1willstart = 1;
                                timer1.Start();
                                return;
                            }
                            string Action = "", Anumber = "", RefIndent = "0";
                            string PrToken = Gross.getLastGrossWt(ModeGroup, out Action, out Anumber, out RefIndent);
                            if (PrToken != "")
                            {
                                string Wt = GWControl.PURCHASE_GROSS_CONSECUTIVE_WEIGHT_IN_KG.ToString();
                                Double diff = (Convert.ToDouble(txtGrossWt.Text) - Convert.ToDouble(PrToken) * 100);
                                Double DWT = Convert.ToDouble(Wt);
                                if (diff >= DWT || (diff + DWT) <= 0)
                                {
                                }
                                else
                                {
                                    GWControl.InsertAbnormal("1", txtTokenNo.Text.Trim(), Anumber, "99", "0", txtCounterNo.Text, "2", "21", "0", "0", "Purchase Gross(KG):" + txtGrossWt.Text + " Cons.Wt.Diff.(KG):" + Wt + "");
                                    //if (GWControl.SetData(61).ToString() != txtTokenNo.Text.Trim())
                                    if (!GWControl.CheckAbnormalAllow("1", txtTokenNo.Text.Trim(), "21"))
                                    {
                                        //speaker.Speak(@"WAV\weightment done of this vehicle.wav");
                                        speaker.Speak(@"WAV\CONSECUTIVE.wav");
                                        lblError.ForeColor = Color.Red;
                                        //lblError.Text = "CONSECUTIVE WEIGHT FOUND IN " + Action + " WEIGHT " + PrToken + " AND TOKEN " + Anumber;
                                        lblError.Text = "CONSECUTIVE GROSS WEIGHT FOUND WITH REFRENCE NO " + Anumber;
                                        if (timer2.Enabled)
                                        {
                                            timer2.Stop();
                                        }
                                        GreenBtnPrassed = false;
                                        card = true;
                                        soundlavel = 0;
                                        Retry = 0;
                                        DongaUpdate();
                                        timer1.Interval = 1000 * 2;
                                        timer1willstart = 1;
                                        timer1.Start();
                                        return;
                                    }
                                }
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
                                    speaker.Speak(@"WAV\LATE-COMMING.wav");
                                    if (timer2.Enabled)
                                    {
                                        timer2.Stop();
                                    }
                                    GreenBtnPrassed = false;
                                    card = true;
                                    soundlavel = 0;
                                    Retry = 0;
                                    DongaUpdate();
                                    timer1.Interval = 1000 * 2;
                                    timer1willstart = 1;
                                    timer1.Start();
                                    return;
                                }
                                if (GWControl.CheckAbnormalStatus("1", txtTokenNo.Text.Trim(), "9"))
                                {
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = "ALREADY TAG WITH  REASON(9)  \"MIN TIME GAP BETWEEN TOKEN GROSS TIME - PURCHASE  \"";
                                    speaker.Speak(@"WAV\EARLY-COMMING.wav");
                                    if (timer2.Enabled)
                                    {
                                        timer2.Stop();
                                    }
                                    GreenBtnPrassed = false;
                                    card = true;
                                    soundlavel = 0;
                                    Retry = 0;
                                    DongaUpdate();
                                    timer1.Interval = 1000 * 2;
                                    timer1willstart = 1;
                                    timer1.Start();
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
                                        speaker.Speak(@"WAV\LATE-COMMING.wav");
                                        lblError.Text = "ABNORMALLY COMING LATE FOR GROSS";
                                    }
                                    else
                                    {
                                        speaker.Speak(@"WAV\EARLY-COMMING.wav");
                                        lblError.Text = "ABNORMALLY COMING EARLY FOR GROSS";
                                    }
                                    if (timer2.Enabled)
                                    {
                                        timer2.Stop();
                                    }
                                    GreenBtnPrassed = false;
                                    card = true;
                                    soundlavel = 0;
                                    Retry = 0;
                                    DongaUpdate();
                                    timer1.Interval = 1000 * 2;
                                    timer1willstart = 1;
                                    timer1.Start();
                                    return;
                                }
                            }
                        }
                        if (GWControl.GROSS_MODE_WEBRIDGE_VALIDATE == 1)
                        {
                            if (!token.CheckModeforCounter(GWControl.KANTA_COUNTERNO, txtModeOfSupp.Text, txtVillCode.Text))
                            {
                                speaker.Speak(@"WAV\wb_validate.wav");
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "Invalid Counter{" + GWControl.KANTA_COUNTERNO + "} For This Mode{" + txtModeOfSupp.Text + "}";
                                if (timer2.Enabled)
                                {
                                    timer2.Stop();
                                }
                                GreenBtnPrassed = false;
                                card = true;
                                soundlavel = 0;
                                Retry = 0;
                                DongaUpdate();
                                timer1.Interval = 1000 * 2;
                                timer1willstart = 1;
                                timer1.Start();
                                return;
                            }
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
                                    speaker.Speak(@"WAV\maintain queue.wav");
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = "ALREADY  TAG WITH REASON(51)  \" UNSERIAL TOKEN TO GROSS -PURCHASE\"";
                                    if (timer2.Enabled)
                                    {
                                        timer2.Stop();
                                    }
                                    GreenBtnPrassed = false;
                                    card = true;
                                    soundlavel = 0;
                                    Retry = 0;
                                    DongaUpdate();
                                    timer1.Interval = 1000 * 2;
                                    timer1willstart = 1;
                                    timer1.Start();
                                    return;
                                }
                            }

                            if (txtCategCode.Text.ToUpper().Trim() != "0")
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
                                            lblError.Text = "Token is Out of Sequence-Advance";
                                        }
                                        else
                                        {
                                            lblError.Text = "Token is Out of Sequence-Back";
                                        }
                                        speaker.Speak(@"WAV\maintain queue.wav");
                                        if (timer2.Enabled)
                                        {
                                            timer2.Stop();
                                        }
                                        GreenBtnPrassed = false;
                                        card = true;
                                        soundlavel = 0;
                                        Retry = 0;
                                        DongaUpdate();
                                        timer1.Interval = 1000 * 5;
                                        timer1willstart = 1;
                                        timer1.Start();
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

                        bool CheckHada = true;
                        if (GWControl.BURNT_CANE_HADA_FREE == 1 && txtCategCode.Text.ToUpper().Trim() == "0")
                        {
                            CheckHada = false;
                        }
                        if (GWControl.PURCHASE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT >= 1 && CheckHada)
                        {
                            bool IsAllow = true;
                            if (GWControl.PURCHASE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT == 1)
                            {
                                if (GWControl.CheckAbnormalStatus("1", txtTokenNo.Text.Trim(), "14"))
                                {
                                    speaker.Speak(@"WAV\over weight.wav");
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = "ALREADY TAG WITH  REASON(14)  \"MAXIMUM GROSS WEIGHT FOR PURCHASE\"";
                                    if (timer2.Enabled)
                                    {
                                        timer2.Stop();
                                    }
                                    GreenBtnPrassed = false;
                                    card = true;
                                    soundlavel = 0;
                                    Retry = 0;
                                    DongaUpdate();
                                    timer1.Interval = 1000 * 2;
                                    timer1willstart = 1;
                                    timer1.Start();
                                    return;
                                }
                                if (GWControl.CheckAbnormalStatus("1", txtTokenNo.Text.Trim(), "15"))
                                {
                                    speaker.Speak(@"WAV\less weight.wav");
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = "ALREADY TAG WITH  REASON(15)  \"MINIMUM GROSS WEIGHT FOR PURCHASE\"";
                                    if (timer2.Enabled)
                                    {
                                        timer2.Stop();
                                    }
                                    GreenBtnPrassed = false;
                                    card = true;
                                    soundlavel = 0;
                                    Retry = 0;
                                    DongaUpdate();
                                    timer1.Interval = 1000 * 2;
                                    timer1willstart = 1;
                                    timer1.Start();
                                    return;
                                }
                            }
                            if (GWControl.PURCHASE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT == 1 || txtCategCode.Text.ToUpper().Trim() == "0")
                            {
                                IsAllow = true;
                            }
                            else
                            {
                                IsAllow = false;
                            }

                            if (Convert.ToDecimal(MaxWt) < (Convert.ToDecimal(txtGrossWt.Text) / 100))
                            {
                                /// weight grater then limit
                                ///   "Gross Wt:292.2 Max Gross Wt: 140"

                                GWControl.InsertAbnormal("1", txtTokenNo.Text.Trim(), "0", txtModeOfSupp.Text.Trim(), "0", txtCounterNo.Text, "2", "14", "0", "0", "Gross Wt:" + Math.Round((Convert.ToDecimal(txtGrossWt.Text) / 100), 2) + " Max Gross Wt:" + MaxWt + "");
                                //if (GWControl.SetData(64).ToString() != txtTokenNo.Text.Trim())
                                if (!GWControl.CheckAbnormalAllow("1", txtTokenNo.Text.Trim(), "14", IsAllow))
                                {
                                    speaker.Speak(@"WAV\over weight.wav");
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = "ALLOW MAXIMUM WEIGHT  " + MaxWt + " QUINTAL ";
                                    if (GWControl.SubDelMode == 1)
                                    {
                                        MaxWt = GWControl.GetModeData(_SubDelMode, 2).ToString();
                                    }
                                    else
                                    {
                                        MaxWt = GWControl.GetModeData(txtModeOfSupp.Text, 2).ToString();
                                    }
                                    if (timer2.Enabled)
                                    {
                                        timer2.Stop();
                                    }
                                    GreenBtnPrassed = false;
                                    card = true;
                                    soundlavel = 0;
                                    Retry = 0;
                                    DongaUpdate();
                                    timer1.Interval = 1000 * 5;
                                    timer1willstart = 1;
                                    timer1.Start();
                                    return;
                                }
                            }
                            else if (Convert.ToDecimal(MinWt) > (Convert.ToDecimal(txtGrossWt.Text) / 100))
                            {

                                //if (GWControl.SetData(63).ToString() != txtTokenNo.Text.Trim())
                                GWControl.InsertAbnormal("1", txtTokenNo.Text.Trim(), "0", txtModeOfSupp.Text.Trim(), "0", txtCounterNo.Text, "2", "15", "0", "0", "Gross Wt:" + Math.Round((Convert.ToDecimal(txtGrossWt.Text) / 100), 2) + " Min Gross Wt:" + MinWt + "");
                                if (!GWControl.CheckAbnormalAllow("1", txtTokenNo.Text.Trim(), "15", IsAllow))
                                {
                                    /// weight less then limit
                                    speaker.Speak(@"WAV\less weight.wav");
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = "ALLOW MINIMUM WEIGHT " + MinWt + " QUINTAL ";
                                    if (GWControl.SubDelMode == 1)
                                    {
                                        MinWt = GWControl.GetModeData(_SubDelMode, 1).ToString();
                                    }
                                    else
                                    {
                                        MinWt = GWControl.GetModeData(txtModeOfSupp.Text, 1).ToString();
                                    }
                                    if (timer2.Enabled)
                                    {
                                        timer2.Stop();
                                    }
                                    GreenBtnPrassed = false;
                                    card = true;
                                    soundlavel = 0;
                                    Retry = 0;
                                    DongaUpdate();
                                    timer1.Interval = 1000 * 5;
                                    timer1willstart = 1;
                                    timer1.Start();
                                    return;
                                }
                            }
                        }

                        if (GWControl.FACTORY_CODE == 54 && txtCategCode.Text.ToUpper().Trim() != "0")
                        {
                            if (GWControl.SubDelMode == 1)
                            {
                                Max_To_Max = GWControl.GetModeData(_SubDelMode, 6).ToString();
                            }
                            else
                            {
                                Max_To_Max = GWControl.GetModeData(txtModeOfSupp.Text, 6).ToString();
                            }
                            if (Convert.ToDecimal(Max_To_Max) < (Convert.ToDecimal(txtGrossWt.Text) / 100))
                            {
                                speaker.Speak(@"WAV\over weight.wav");
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALLOW MAX TO MAX WEIGHT  " + Max_To_Max + " QUINTAL ";
                                if (timer2.Enabled)
                                {
                                    timer2.Stop();
                                }
                                GreenBtnPrassed = false;
                                card = true;
                                soundlavel = 0;
                                Retry = 0;
                                DongaUpdate();
                                timer1.Interval = 1000 * 5;
                                timer1willstart = 1;
                                timer1.Start();
                                return;

                            }
                        }


                        #endregion

                        #region Image Save
                        FImagName = " "; BImagName = " ";
                        string WriteStr = txtIndent.Text + "/" + twt.ToString("0");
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
                                    FImagName = txtIndent.Text + "-" + dtpDate.Value.ToString("yyyyMMdd_HHmmss") + "GF.bmp";
                                    string msgerror = "";
                                    cmd.SaveToPictures(axVLCPlugin21, FImagName, out msgerror, WriteStr);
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
                                    BImagName = txtIndent.Text + "-" + dtpDate.Value.ToString("yyyyMMdd_HHmmss") + "GB.bmp";
                                    string msgerror = "";
                                    cmd.SaveToPictures(axVLCPlugin22, BImagName, out msgerror, WriteStr);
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
                        GWeight = Convert.ToDouble(txtGrossWt.Text) / 100;
                        if (!token.CheckExistIndent(txtIndent.Text.Trim(), 2))
                        {
                            speaker.Speak(@"WAV\indent_weighted.wav");
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "THIS INDENT ALREADY WEIGHTED";
                            if (timer2.Enabled)
                            {
                                timer2.Stop();
                            }
                            GreenBtnPrassed = false;
                            card = true;
                            soundlavel = 0;
                            Retry = 0;
                            DongaUpdate();
                            timer1.Interval = 1000 * 2;
                            timer1willstart = 1;
                            timer1.Start();
                            return;
                        }

                        string Result = Gross.InsertGross(txtIndent.Text, txtShift.Text, txtCounterNo.Text, dtpDate.Value, GRTIME, txtTokenNo.Text, txtVillCode.Text, txtGrowerCode.Text, GWeight.ToString(), FImagName, BImagName, IsSeqAllow.ToString(), ModeGroup, Constr.currentuser, _CardNo, "0", "0", " ", "0", 0, "0", "0", "0", " ");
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
                            txtGrossSlipNo.Text = Result;
                            lblError.ForeColor = Color.Green;
                            lblError.Text = "GROSS DONE GROSS SLIP NO IS " + Result;
                            int Timer1Wait = 15;
                            #region Speak Weight
                            string wtq1 = ""; string chkwt = "";
                            double wt = Convert.ToDouble(txtGrossWt.Text) / 100;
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
                            /// Start playing "how much weight on weight indicator"
                            if (chkwt.Length > 2 && Convert.ToInt32(wtq1) > 0)
                            {
                                Wq = wtq.ToString() + ".wav";
                                string wq1 = wtq1.ToString() + ".wav";
                                speaker.Speak(@"WAV\weigh done.wav", @"WAV\TotalVeWeight.wav", @"WAV\Common\" + Wq, @"WAV\Hun100.wav", @"WAV\Common\" + wq1, @"WAV\kuntal.wav", @"WAV\Common\" + Wk, @"WAV\kilo.wav");
                                Timer1Wait = 17;
                            }
                            else
                            {
                                if (chkwt.Length > 2)
                                {
                                    Wq = wtq.ToString() + ".wav";
                                    speaker.Speak(@"WAV\weigh done.wav", @"WAV\TotalVeWeight.wav", @"WAV\Common\" + Wq, @"WAV\Hun100.wav", @"WAV\kuntal.wav", @"WAV\Common\" + Wk, @"WAV\kilo.wav");
                                    Timer1Wait = 17;
                                }
                                else
                                {
                                    speaker.Speak(@"WAV\weigh done.wav", @"WAV\TotalVeWeight.wav", @"WAV\Common\" + Wq, @"WAV\kuntal.wav", @"WAV\Common\" + Wk, @"WAV\kilo.wav");
                                    Timer1Wait = 15;
                                }
                            }
                            #endregion
                            string Aweight = txtGrossWt.Text;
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
                                decimal Qtls = (decimal)wkg / 100;
                                GWControl.InsertAUDIT_TXN(txtnumber.ToString(), "0", Qtls.ToString(), txtCounterNo.Text.Trim(), Constr.currentuser, _CardNo.ToString(), Cardmode.ToString());
                                IsAuditLog = false;
                            }
                            // speaker.Speak(@"WAV\weigh done.wav");
                            CardNo = "";
                            groupBox3.Enabled = false;
                            panel2.Visible = true;
                            Wtvalue = true;
                            card = false;
                            GreenBtnPrassed = false;
                            IsProceedPress = false;
                            _PButtonClick = 0;
                            if (timer2.Enabled)
                            {
                                timer2.Stop();
                            }
                            if (GWControl.ALLOW_PRINT_GROSS == 1)
                            {
                                string Query = "SELECT * FROM VIEW_GROSS_PRINT where gr_no=" + Result;
                                DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                                if (PurchyData != null && PurchyData.Rows.Count == 0)
                                {
                                    MessageBox.Show("Data Not Found");
                                    return;
                                }
                                GWControl Ctrl = new GWControl();
                                Ctrl.GetPurchyData(2, PurchyData);
                            }
                            //Thread.Sleep(TimeSpan.FromSeconds(15));
                            timer1.Interval = 1000 * Timer1Wait;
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
                speaker.Speak(@"WAV\weight no done.wav");
                if (Port1.IsOpen)
                    Port1.Close();
                if (port.IsOpen)
                    port.Close();
                if (timer1.Enabled)
                    timer1.Stop();
                if (timer2.Enabled)
                    timer2.Stop();
                MessageBox.Show(ex.ToString() + " Retry Times" + Retry);
            }

        }
        private void txtTokenNo_TextChanged(object sender, EventArgs e)
        {
            if (txtTokenNo.Text == "")
            {
                AllReset();
                return;
            }
            string sd = Gross.CheckTokenduplicate(txtTokenNo.Text.Trim());
            if (sd != "" && sd != null)
            {
                speaker.Speak(@"WAV\CardAllRaedyWT.wav");
                txtTokenNo.Text = "";
                CardNo = "";
                txtTokenNo.Focus();
                AllReset();
                return;
            }
            DataTable dt = token.GetTokenDetail1(txtTokenNo.Text.Trim());
            if (dt.Rows.Count <= 0)
            {
                lblError.Text = "THIS TOKEN DATA NOT FOUND IN TOKEN";
                txtTokenNo.Text = "";
                CardNo = "";
                txtTokenNo.Focus();
                AllReset();
                return;
            }
            tokDatetime = Convert.ToDateTime(dt.Rows[0]["TK_DATE_TIME"].ToString());
            ModeGroup = dt.Rows[0]["MD_GROUP"].ToString();
            txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
            MaxWt = dt.Rows[0]["md_maxqty"].ToString();
            MinWt = dt.Rows[0]["md_min_Gr"].ToString();
            _SubDelMode = "0";
            if (GWControl.SubDelMode == 1)
            {
                DataRow drSubdel = Gross.GetSubModeData(txtTokenNo.Text.Trim(), 0);
                if (drSubdel == null)
                {
                    lblError.Text = "SUB DEL MODE DATA NOT FOUND";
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
            txtGrowerCode.Text = dt.Rows[0]["TK_GROWER"].ToString();
            txtGrowerName.Text = dt.Rows[0]["G_NAME"].ToString();
            txtSoHo.Text = dt.Rows[0]["G_FATHER"].ToString();
            txtCategCode.Text = dt.Rows[0]["TK_CATEG"].ToString();
            txtCategName.Text = dt.Rows[0]["CATEGNAME"].ToString();
            txtVarietyCode.Text = dt.Rows[0]["TK_VAR"].ToString();
            txtVarietyName.Text = dt.Rows[0]["VR_NAME"].ToString();
            txtCanetypeCode.Text = dt.Rows[0]["TK_RP"].ToString();
            txtCaneTypeName.Text = dt.Rows[0]["RPNAME"].ToString();
            txtCaneQualityCode.Text = dt.Rows[0]["TK_QUALITY"].ToString();
            txtCaneQualityName.Text = dt.Rows[0]["CONDITIONNAME"].ToString();
            txtModeOfSupp.Text = dt.Rows[0]["TK_MODE"].ToString();
            txtSuppName.Text = dt.Rows[0]["MD_NAME"].ToString();
            txtBindingFlag.Text = dt.Rows[0]["T_TOKEN_JOONA"].ToString();
            txtVarietyCheckerCode.Text = dt.Rows[0]["TK_VAR_C_CODE"].ToString();
            txtVarietyCheckerName.Text = dt.Rows[0]["CL_NAME"].ToString();
            txtManualTokenNo.Text = dt.Rows[0]["TK_KACHA_NO"].ToString();
            txtTrolleyMake.Text = dt.Rows[0]["TK_TR_MAKE"].ToString();
            txtFactoryVehcleNo.Text = dt.Rows[0]["TK_FACT_VEH_NO"].ToString();
            TokImageF = dt.Rows[0]["TK_FIMG"].ToString();
            TokImageB = dt.Rows[0]["TK_BIMG"].ToString();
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

        }

        private void TraficLightControl()
        {
            try
            {
                if (GWControl.KANTA_TRAFFIC_LIGHT_IMPLEMENT == 1 && GWControl.KANTA_TRAFFICLIGHT_PORT.Trim() != "" && GWControl.PURCHASE_GROSS_TRAFFIC_LIGHT == 1)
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
                LastWeigtReadTime = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));
            }
            catch (Exception ex)
            {
                ReadWeightflg = false;
                System.IO.File.AppendAllText("ErrorLog.txt", ex.Message + Environment.NewLine);
            }
        }
        private void WeightRead_Tick(object sender, EventArgs e)
        {
            if (GWControl.DEVLOPMENT_MODE == 1)
            {
                StreamReader sr = new StreamReader("weight.txt");
                s = sr.ReadToEnd();
                sr.Close();
            }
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
            if (txtCategCode.Text == "")
            {
                errorProvider1.SetError(txtCategCode, "Cannot Be Blank");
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

            if (txtTokenNo.Text == "")
            {
                errorProvider1.SetError(txtTokenNo, "Cannot Be Blank");
                isvalidate = false;
            }
            //if(txtGrossSlipNo.Text=="")
            //{
            //    errorProvider1.SetError(txtGrossSlipNo, "Cannot Be Blank");
            //    isvalidate = false;
            //}

            return isvalidate;
        }
        private void PushButton_Tick(object sender, EventArgs e)
        {

            if (_PButtonClick == 1)
            {
                GreenBtnPrassed = true;
                if (timer2.Enabled)
                {
                    timer2.Stop();
                }
                if (timer1.Enabled)
                {
                    timer1.Stop();
                }
                btnProceed_Click(btnProceed, new EventArgs());
                return;
            }

            if (CameraMode == 1 || CameraMode == 3)
            {
                if (!axVLCPlugin21.playlist.isPlaying)
                {
                    axVLCPlugin21_StreamStopped();
                    soundlavel = 0;
                    timer2.Stop();
                    timer1.Interval = 1000 * 2;
                    timer1willstart = 1;
                    timer1.Start();
                    return;
                }
            }
            if (CameraMode == 2 || CameraMode == 3)
            {
                if (!axVLCPlugin22.playlist.isPlaying)
                {
                    axVLCPlugin22_StreamStopped();
                    soundlavel = 0;
                    timer2.Stop();
                    timer1.Interval = 1000 * 2;
                    timer1willstart = 1;
                    timer1.Start();
                    return;
                }
            }
            try
            {
                timer2.Stop();
                lblError.Text = "Timer 2 Started";
                bool IsConnected = false;
                string _cardnumber = smCard.getCardNumber(out IsConnected);
                if (IsConnected)
                {
                    string cardnumber = _cardnumber;
                    if (CardNo == "" || cardnumber.Length == 0)
                    {
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "CARD NOT FOUND IN TIMER 2";
                        timer1.Interval = 1000 * 2;
                        AllReset();
                        txtTokenNo.Text = "";
                        soundlavel = 0;
                        timer1willstart = 1;
                        timer1.Start();
                        return;
                    }
                }
                int _diff = Convert.ToInt32(DateTime.Now.ToString("HHmmss")) - LastWeigtReadTime;
                if (GWControl.DEVLOPMENT_MODE == 1)
                {
                    _diff = 1;
                }
                if (_diff > 7)
                {
                    lblError.ForeColor = Color.Red;
                    lblError.Text = "Weight Digitizer Not Connected";
                    timer2.Stop();
                    timer1.Interval = 1000 * 2;
                    timer1willstart = 1;
                    timer1.Start();
                    return;
                }
                //if (GWControl.KANTA_PROCEED_BTN == 0)
                //{
                if (PWt == s || s == "")
                {
                    CountSWt++;
                    CountSWt = CountSWt > 500 ? 500 : CountSWt;
                }
                else
                {
                    CountSWt = 0;
                    //if (timer2.Enabled)
                    //{
                    //    timer2.Stop();
                    lblError.ForeColor = Color.Red;
                    lblError.Text = "WEIGHT NOT MATCH IN TIMER 2";
                    timer1.Interval = 1000 * 2;
                    timer1willstart = 1;
                    timer1.Start();
                    Port1.DiscardInBuffer();
                    Port1.DiscardOutBuffer();
                    return;
                    //}
                }
                Application.DoEvents();
                Port1.Write("0");
                int da = Port1.ReadByte();
                btn = da.ToString();
                if (s == "")
                {
                    s = txtGrossWt.Text;
                }
                double b = Convert.ToDouble(txtGrossWt.Text) - Convert.ToDouble(s);
                b = Math.Abs(b);
                Application.DoEvents();
                if (b <= 5)
                {
                }
                else
                {
                    if (timer2.Enabled)
                    {
                        timer2.Stop();
                        timer1willstart = 1;
                        timer1.Start();
                        Port1.DiscardInBuffer();
                        Port1.DiscardOutBuffer();
                        return;
                    }
                }
                if (btn == "48")
                {
                    GreenBtnPrassed = true;
                    if (playingplayer != null)
                        playingplayer.Stop();
                    //speaker.Speak(@"WAV\Thanku.wav");
                    if (timer2.Enabled)
                    {
                        timer2.Stop();
                        timer1willstart = 1;
                        timer1.Start();
                    }
                    b = Convert.ToDouble(txtGrossWt.Text) - Convert.ToDouble(s);
                    b = Math.Abs(b);
                    if (b <= 5)
                    {
                        timer1.Stop();
                        btnProceed_Click(btnProceed, new EventArgs());
                    }
                    else
                    {
                        GreenBtnPrassed = false;
                    }
                }
                else
                {
                    timer2.Start();
                }
                //}
                //else
                //{
                //    if (!soundplaying)
                //    {
                //        speaker.Speak(@"WAV\press green button for acceptance.wav");
                //    }
                //    timer2.Start();
                //}
            }
            catch (Exception ex)
            {
                if (!soundplaying)
                {
                    speaker.Speak(@"WAV\press green button for acceptance.wav");
                }
                if (txtTokenNo != null && txtTokenNo.Text.Trim().Length > 0)
                {
                    timer2.Start();
                }

            }
        }
        private void savebtn1_Click(object sender, EventArgs e)
        {
            _PButtonClick = 1;
        }
        public PurchaseGrossCaneWeighment()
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
            txtVillName.Text = "";
            txtGrowerCode.Text = "";
            txtGrowerName.Text = "";
            txtSoHo.Text = "";
            txtVarietyCode.Text = "";
            txtVarietyName.Text = "";
            txtModeOfSupp.Text = "";
            txtSuppName.Text = "";
            txtCategCode.Text = "";
            txtCategName.Text = "";
            txtBindingFlag.Text = "";
            txtGrossSlipNo.Text = "";
            txtGrossWt.Text = "";
            txtVarietyCode.Text = "";
            txtVarietyName.Text = "";
            txtManualTokenNo.Text = "";
            txtTrolleyMake.Text = "";
            txtFactoryVehcleNo.Text = "";
            txtCutwt.Text = "0";
            txtCanetypeCode.Text = "";
            txtCaneTypeName.Text = "";
            txtCaneQualityCode.Text = "";
            txtCaneQualityName.Text = "";
            txtVarietyCheckerCode.Text = "";
            txtVarietyCheckerName.Text = "";
            txtGrossTime.Text = "";
            Grow = "";
            MaxWt = "0.00";
            MinWt = "0.00";
            PBTF.Image = null;
            PBTB.Image = null;
            IsSeqAllow = 0;
            txtSubmode.Text = "";
            _SubDelMode = "0";
        }
        private void PurchaseGrossCaneWeighment_FormClosed(object sender, FormClosedEventArgs e)
        {
            port.Close();
            Port1.Close();
            if (GWControl.KANTA_TRAFFICLIGHT_PORT.Trim() != "")
            {
                TraficLightPort.Close();
            }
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

        void DisposeForm()
        {
            if (axVLCPlugin21.playlist.isPlaying) { axVLCPlugin21.playlist.stop(); axVLCPlugin21.Dispose(); }
            if (axVLCPlugin22.playlist.isPlaying) { axVLCPlugin22.playlist.stop(); axVLCPlugin22.Dispose(); }
            if (port.IsOpen) port.Close();
            if (Port1.IsOpen) Port1.Close();
            if (playingplayer != null) playingplayer.Stop();
            if (timer1.Enabled) { timer1.Stop(); }
            if (timer2.Enabled) { timer2.Stop(); }
            Thread.Sleep(4000);
            timer1willstart = 0;
        }
        #endregion

        #region NotUsed

        private void VechileFirst()
        {
            #region timer code

            if (!soundplaying && !GreenBtnPrassed)
            {
                try
                {

                    timer1.Stop();
                    if (s != null && s != "")
                    {
                        if (GreenBtnPrassed)
                        {
                            return;
                        }
                        #region VechileFirst
                        if (s == "0")
                        {
                            //if ((!smCard.g_isConnected) && txtTokenNo.Text == "")
                            //{
                            //    smCard.Ensure_CardReaderOpen();
                            //}


                            bool IsConnected = false;
                            string _cardnumber = smCard.getCardNumber(out IsConnected);
                            if (IsConnected && txtTokenNo.Text.Length == 0)
                            {
                                string cardnumber = _cardnumber;
                                if (CardNo != cardnumber && cardnumber.Length > 1)
                                {
                                    CardNo = cardnumber;
                                    txtTokenNo.Text = "";
                                    if (CardNo != null && CardNo != "")
                                    {
                                        // if (!tok.CheckCardStatus(CardNo))
                                        if (true)
                                        {
                                            string CNo = token.checkTokenvalid(CardNo);
                                            if (CNo == null || CNo == "")
                                            {
                                                speaker.Speak(@"WAV\CardAllRaedyWT.wav");
                                                CardNo = "";
                                                //smCard.Close_CardReader();
                                                return;
                                            }
                                            string CNo1 = Gross.checkGrossValid(CNo);
                                            if (CNo1 != null && CNo1 != "")
                                            {
                                                ///card allready weighted
                                                speaker.Speak(@"WAV\CardAllRaedyWT.wav");
                                                CardNo = "";
                                                //smCard.Close_CardReader();
                                                return;
                                            }
                                            else
                                            {
                                                txtTokenNo.Text = CNo;
                                                //smCard.Close_CardReader();
                                                //Wtvalue = false;
                                            }
                                        }
                                        else
                                        {
                                            speaker.Speak(@"WAV\not issued card for weigh.wav");
                                            CardNo = "";
                                            //smCard.Close_CardReader();
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        /// Card Card reader par rakhe
                                        speaker.Speak(@"WAV\PUT TOKEN CARD FOR NEXT WEIGHMENT.wav");
                                        //smCard.Close_CardReader();
                                        return;
                                    }
                                }
                                else
                                {
                                    /// Card Card reader par rakhe
                                    speaker.Speak(@"WAV\PUT TOKEN CARD FOR NEXT WEIGHMENT.wav");
                                    //smCard.Close_CardReader();
                                    return;
                                }
                                //smCard.Close_CardReader();
                            }
                            else if (IsConnected)
                            {
                                //btnProceed.Enabled = false;
                                //smCard.Close_CardReader();
                                string cardnumber = _cardnumber;
                                if (CardNo == "" || cardnumber.Length == 0)
                                {
                                    /// Card Card reader par rakhe
                                    speaker.Speak(@"WAV\PUT TOKEN CARD FOR NEXT WEIGHMENT.wav");
                                    return;
                                }
                            }
                        }
                        #endregion
                        //txtGrossWt.Text = s;
                        if (PWt == s || Convert.ToInt32(PWt) + 5 >= Convert.ToInt32(s) || Convert.ToInt32(PWt) - 5 >= Convert.ToInt32(s))
                        {
                            CountSWt++;
                            CountSWt = CountSWt > 500 ? 500 : CountSWt;
                        }
                        else
                        {
                            CountSWt = 0;
                            if (timer2.Enabled)
                            {
                                timer2.Stop();
                                Port1.DiscardInBuffer();
                                Port1.DiscardOutBuffer();
                            }

                        }
                        PWt = s;
                        lblGrossWT.Text = s + "  KG";
                        if (CountSWt > 30 && s != "0")
                        {
                            if (!card)
                            {

                                speaker.Speak(@"WAV\kripya kanta khali karen.wav");
                                return;
                            }
                            txtGrossWt.Text = s;
                            lblGrossWT.ForeColor = Color.Green;
                            if (CountSWt > 31 && CardNo != null && CardNo != "")
                            {
                                ///sound lavel => if weight will change then it will 0 and go inside the if 
                                ///otherwise bypass this if block
                                ///
                                if (soundlavel < 1)
                                {
                                    string wtq1 = ""; string chkwt = "";
                                    double wt = Convert.ToDouble(txtGrossWt.Text) / 100;
                                    string swt = VibrantLib.utility.utility.AddDecimal(Convert.ToDecimal(wt));
                                    string wtq = swt.Substring(0, swt.IndexOf('.'));
                                    if (wtq.Length > 3)
                                    {
                                        speaker.Speak(@"WAV\over weight.wav");
                                        return;
                                    }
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
                                    /// Start playing "how much weight on weight indicator"
                                    /// 
                                    if (chkwt.Length > 2 && Convert.ToInt32(wtq1) > 0)
                                    {
                                        Wq = wtq.ToString() + ".wav";
                                        string wq1 = wtq1.ToString() + ".wav";
                                        speaker.Speak(@"WAV\TotalVeWeight.wav", @"WAV\Common\" + Wq, @"WAV\Hun100.wav", @"WAV\Common\" + wq1, @"WAV\kuntal.wav", @"WAV\Common\" + Wk, @"WAV\kilo.wav", @"WAV\HAI JO KEE.wav");
                                    }
                                    else
                                    {
                                        if (chkwt.Length > 2)
                                        {
                                            Wq = wtq.ToString() + ".wav";
                                            speaker.Speak(@"WAV\TotalVeWeight.wav", @"WAV\Common\" + Wq, @"WAV\Hun100.wav", @"WAV\kuntal.wav", @"WAV\Common\" + Wk, @"WAV\kilo.wav", @"WAV\HAI JO KEE.wav");
                                        }
                                        else
                                        {
                                            speaker.Speak(@"WAV\TotalVeWeight.wav", @"WAV\Common\" + Wq, @"WAV\kuntal.wav", @"WAV\Common\" + Wk, @"WAV\kilo.wav", @"WAV\HAI JO KEE.wav");
                                        }
                                    }

                                    soundlavel = 1;
                                    return;
                                }
                                if (Convert.ToDecimal(MaxWt) < (Convert.ToDecimal(txtGrossWt.Text) / 100))
                                {
                                    /// weight grater then limit
                                    /// 
                                    speaker.Speak(@"WAV\over weight.wav");
                                    soundlavel = 0;
                                    return;
                                }
                                else if (Convert.ToDecimal(MinWt) > (Convert.ToDecimal(txtGrossWt.Text) / 100))
                                {
                                    /// weight less then limit
                                    speaker.Speak(@"WAV\less weight.wav");
                                    soundlavel = 0;
                                    return;
                                }

                                /// " jo ki sahi hai "
                                if (!GreenBtnPrassed)
                                {
                                    if (soundlavel < 2)
                                    {
                                        double currentwt = Convert.ToDouble(s);
                                        if (Convert.ToDouble(txtGrossWt.Text) != currentwt)
                                        {
                                            soundlavel = 0;
                                            return;
                                        }
                                        speaker.Speak(@"WAV\right weight.wav");
                                        soundlavel++;
                                        return;
                                    }
                                    string Wt = season.getGrossWeightDiff();
                                    if (Wt == null || Wt == "")
                                    {
                                        Wt = "0";
                                    }
                                    string Action = "", Anumber = "", k = "";
                                    string PrToken = Gross.getLastGrossWt(ModeGroup, out Action, out Anumber, out k);
                                    if (PrToken != null && PrToken != "")
                                    {
                                        Double diff = (Convert.ToDouble(txtGrossWt.Text) - Convert.ToDouble(PrToken) * 100);
                                        Double DWT = Convert.ToDouble(Wt);
                                        if (diff >= DWT || (diff + DWT) <= 0)
                                        {
                                        }
                                        else
                                        {
                                            speaker.Speak(@"WAV\weightment done of this vehicle.wav");
                                            //AllReset();
                                            //txtTokenNo.Text = "";
                                            //txtTokenNo.Focus();
                                            return;
                                        }
                                    }
                                    double b = Convert.ToDouble(txtGrossWt.Text) - Convert.ToDouble(s);
                                    b = Math.Abs(b);
                                    if (!GreenBtnPrassed && b <= 5)
                                    {

                                        timer1willstart = 0;
                                        timer2.Start();
                                    }
                                }
                                ///timer 2 for check push button 
                                ///push button checking will stop when weight will change
                                ///
                                if (!timer2.Enabled)
                                {
                                    timer2.Start();
                                }

                                #region Code for Card Conformation
                                //smCard = new clsSmartCardManager();
                                //smCard.Ensure_CardReaderOpen();
                                //if (smCard.GetCardHexaSno().Length > 0)
                                //{
                                //    if (CardNo == smCard.GetCardHexaSno().ToString())
                                //    {
                                //        btnProceed_Click(btnProceed, new EventArgs());
                                //    }
                                //    else
                                //    {
                                //        speaker.Speak(@"WAV\a_incorrect_card.wav");
                                //        smCard.Close_CardReader();
                                //        return;
                                //    }
                                //    smCard.Close_CardReader();
                                //}
                                //else if (smCard.g_isConnected)
                                //{
                                //    smCard.Close_CardReader();
                                //    speaker.Speak(@"WAV\a3_confirm.wav");

                                //    ///timer 2 for check push button 
                                //    ///push button checking will stop when weight will change
                                //    ///
                                //    timer2.Start();

                                //}
                                #endregion
                            }
                        }
                        else
                        {
                            lblGrossWT.ForeColor = Color.Red;
                            // sound lavel => if weight change during the process then set to 0 for speak weight agin after stable weight
                            soundlavel = 0;
                            //btnProceed.Enabled = false;
                        }
                        if (CountSWt > 20 && Convert.ToInt32(s) == 0 && Wtvalue == true)
                        {
                            groupBox3.Enabled = true;
                            panel2.Visible = false;
                            card = true;
                            /// calling for next vahicel
                            speaker.Speak(@"WAV\kripya apna vahan kante pr chadyen.wav");
                        }
                        //PWt = s;
                        //lblGrossWT.Text = s + "  KG";
                    }
                    else
                    {
                        lblGrossWT.ForeColor = Color.Red;
                        txtGrossWt.Text = "0";
                        lblGrossWT.Text = "0" + "  KG";
                    }
                }
                catch (Exception ex)
                {

                }
                finally
                {
                    if (timer1willstart == 1)
                        timer1.Start();
                }
            }

            #endregion
        }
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
        private void txtVillCode_TextChanged(object sender, EventArgs e)
        {
            txtVillName.Text = new Village().get_village_Name(txtVillCode.Text.Trim());
        }
        private void txtIndent_Leave(object sender, EventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            DongaUpdate();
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
