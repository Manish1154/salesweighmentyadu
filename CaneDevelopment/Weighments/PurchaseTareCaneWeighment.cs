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
using VibrantLib.utility;

namespace CaneDevelopment.Weighment
{
    public partial class PurchaseTareCaneWeighment : SForm
    {
        #region Object Creation
        VibrantLib.Classes.Weighment.PurTare Tare = new VibrantLib.Classes.Weighment.PurTare();
        VibrantLib.Classes.Weighment.TGT tgt = new VibrantLib.Classes.Weighment.TGT();
        VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.Weighment.PurGross Gross = new VibrantLib.Classes.Weighment.PurGross();
        VibrantLib.Classes.Payment.CashPayment.BorderRate BRate = new VibrantLib.Classes.Payment.CashPayment.BorderRate();
        VibrantLib.Classes.Grower gro = new VibrantLib.Classes.Grower();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        DigitizerType digitizer = new DigitizerType();
        VibrantLib.Classes.Season season = new Season();
        VibrantLib.Classes.Center cnt = new Center();
        VibrantLib.Classes.Cane cane = new Cane();
        VibrantLib.Classes.ModeOfSupply mod = new ModeOfSupply();
        VibrantLib.Classes.Varity varity = new Varity();
        VibrantLib.Classes.Parameter.NumericParameter NumPar = new VibrantLib.Classes.Parameter.NumericParameter();
        SerialPort port = new SerialPort();
        SerialPort Port1 = new SerialPort();
        System.IO.StreamReader fileToPrint;
        System.Drawing.Font printFont;
        SerialPort TraficLightPort = new SerialPort();
        #endregion

        #region Variable creation
        public static int CameraMode = 0;
        SmartCard smCard = new SmartCard();
        Speaker speaker = new Speaker();
        bool soundplaying = false;
        bool GreenBtnPrassed = false;
        SoundPlayer playingplayer = null;
        public bool card = false;
        int soundlavel = 0;
        public string s = "";
        string FImagName = " ", BImagName = " ";
        string Rate = "";
        string btn = "0";
        int CountSWt = 0;
        string PWt = "0";
        decimal joona = 0;
        decimal NetWt = 0;
        decimal TareWt = 0;
        int timer1willstart = 1, STATE = 0, SOCCD = 0;
        string CardNo = "";
        DateTime GroDatetime;
        string GroFimage = "";
        string GroBImage = "";
        string MinTare = "0";
        string MaxTare = "0";
        string MinNet = "0";
        string MaxNet = "0";
        string STSUPWT = "0";
        string MinSUPWT = "0";
        string ModeGroup = "0";
        double BDCDRate = 0;
        bool Wtvalue = false; VibrantLib.Server.Command cmd = null;
        public static string _CardNo = "";
        int Retry = 0;
        public static int TokenJoonaFlag = 0;
        public static int CentreJoonaFlag = 0;
        public static int DongaUnloadFlag = 0;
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
                speaker.Speak(@"WAV\contact to IT to repair camera.wav");
                lblError.ForeColor = Color.Red;
                lblError.Text = "CAMERA NOT WORKING";
            }
        }
        void axVLCPlugin22_StreamStarted()
        {
            axVLCPlugin22.Visible = true;
        }
        #endregion

        #region SpeakerEvent
        void speaker_OnPlayStarted(object sender, PlayEventArgs e)
        {
            soundplaying = true;
            playingplayer = e.PlayingPlayer;
        }
        void speaker_OnPlayComplete(object sender, PlayEventArgs e)
        {
            soundplaying = false;
            playingplayer = e.PlayingPlayer;
        }
        #endregion

        #region Main Code
        private void PurchaseTareCaneWeighment_Load(object sender, EventArgs e)
        {
            if (GWControl.KANTA_COUNTERNO <= 0)
            {
                MessageBox.Show("COUNTER NO NOT SET");
                this.BeginInvoke(new MethodInvoker(Close));
                return;
            }
            lblPort.Text = "WEIGHTPORT:" + GWControl.KANTA_WEIGHTPORTNAME.ToString() + "   BUTTONPORT:" + GWControl.KANTA_BUTTONPORTNAME.ToString() + "   LPT:" + GWControl.KANTA_LPTPURCHASE.ToString() + "   TLPORT:" + GWControl.KANTA_TRAFFICLIGHT_PORT.ToString();
            string Mess = "";
            try
            {
                if (GWControl.KANTA_XP_SYSTEM == 1)
                {
                    System.IO.File.WriteAllText("vibclose.txt", "ok");
                }
                //if (GWControl.KANTA_PROCEED_BTN == 1)
                //{
                //    savebtn1.Enabled = true;
                //}
                //else
                //{
                //    savebtn1.Enabled = false;
                //}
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
                if (GWControl.KANTA_COUNTERNO != 0)
                {
                    txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
                    if (GWControl.KANTA_PTARE != 1)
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
                if (GWControl.KANTA_LPTPURCHASE != "")
                {
                    VibrantLib.print.Printtolpt.LPT1 = GWControl.KANTA_LPTPURCHASE.Trim();
                    VibrantLib.print.Printtolpt.LPT1 += ":";
                }
                else
                {
                    Mess = "\n Printer Port Not Set";
                }
                if (GWControl.KANTA_WEIGHTPORTNAME != "")
                {
                    startport();
                }
                else
                {
                    Mess += "\n Set Weight indicator Port";
                }
                if (GWControl.KANTA_BUTTONPORTNAME != "")
                {
                    Port1.PortName = GWControl.KANTA_BUTTONPORTNAME.Trim();
                }
                else
                {
                    Mess += "\n Set push Button Port";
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
                    if (GWControl.KANTA_TRAFFICLIGHT_PORT.Trim() != "" && GWControl.KANTA_TRAFFIC_LIGHT_IMPLEMENT == 1)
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
                if (Mess == "")
                {
                    timer1.Start();
                }
                else
                {
                    MessageBox.Show(Mess);
                }
            }
            catch
            {
                if (Mess == "")
                {
                    timer1.Start();
                }
                else
                {
                    MessageBox.Show(Mess);
                }
            }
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
        }
        private void btnProceed_Click(object sender, EventArgs e)
        {
        RetryInsert:
            try
            {
                lblstatusError.Text = "Button Pressed";
                Rate = "";
                if (txtTareWt.Text.Trim() != "0" && txtTareWt.Text.Trim() != "")
                {
                    IsProceedPress = true;
                    if (validate())
                    {
                        lblstatusError.Text = "Form Validate Complete";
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
                                lblstatusError.Text = "Wait For Digitizer Check";
                                while (!ReadWeightflg)
                                {
                                    Thread.Sleep(100);
                                }
                                int _diff = Convert.ToInt32(DateTime.Now.ToString("HHmmss")) - LastWeigtReadTime;
                                if (_diff > 5)
                                {
                                    this.Cursor = Cursors.Default;
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = "Weight Digitizer Not Connected";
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
                                lblError.Text = "Weight Digitizer Not Connected";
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
                        lblstatusError.Text = "Wait For Digitizer Check Complete";
                        lblError.Text = "";
                        string SMPAmount = "0", AddiAmt = "0", BAmt = "0";
                        #region Validation
                        decimal twt;
                        decimal.TryParse(txtTareWt.Text.Trim(), out twt);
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
                        lblstatusError.Text = "WEIGHT NOT FOUND Check Complete";
                        if (GWControl.DONGA_STUMPING_CHECK_IMPLEMENT == 1)
                        {
                            if (DongaUnloadFlag == 0)
                            {
                                speaker.Speak(@"WAV\Donga_stamping.wav");
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "DONGA STUMPING NOT COMPLETED";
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
                        lblstatusError.Text = "DONGA STUMPING Check Complete";
                        if (GWControl.TARE_MODE_WEBRIDGE_VALIDATE == 1)
                        {
                            if (!Token.CheckModeforCounter(GWControl.KANTA_COUNTERNO, txtModeOfSupp.Text, txtVillCode.Text))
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
                        lblstatusError.Text = "Invalid Counter Check Complete";
                        if (GWControl.GROSS_TO_TARE_TIME_CHECK_IMPLEMENT > 0)
                        {
                            if (GWControl.GROSS_TO_TARE_TIME_CHECK_IMPLEMENT == 1)
                            {
                                if (GWControl.CheckAbnormalStatus("1", txtGrossSlipNo.Text.Trim(), "4"))
                                {
                                    lblError.ForeColor = Color.Red;
                                    speaker.Speak(@"WAV\EARLY-COMMING.wav");
                                    lblError.Text = "ALREADY TAG WITH  REASON (4) \"MIN TIME GAP BETWEEN GROSS TARE TIME - PURCHASE\"";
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
                                if (GWControl.CheckAbnormalStatus("1", txtGrossSlipNo.Text.Trim(), "5"))
                                {
                                    lblError.ForeColor = Color.Red;
                                    speaker.Speak(@"WAV\LATE-COMMING.wav");
                                    lblError.Text = "ALREADY TAG WITH  REASON(5)  \"MAX TIME GAP BETWEEN GROSS TARE TIME - PURCHASE\"";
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
                            string DiffMin = "0"; int region = 0;
                            if (!Tare.CheckValidDiffTokenToGr(GroDatetime, txtGrossSlipNo.Text, txtModeOfSupp.Text, txtCounterNo.Text, out DiffMin, out region))
                            {
                                //int AllowToken = GWControl.SetData(104);
                                //if (AllowToken.ToString() != txtToken.Text.Trim())
                                if (!GWControl.CheckAbnormalAllow("1", txtGrossSlipNo.Text.Trim(), region.ToString()))
                                {
                                    lblError.ForeColor = Color.Red;
                                    //lblError.Text = "YOUR GROSS TO TARE TIME IS " + DiffMin + " IT SHOULD BE BETWEEN " + GWControl.GROSS_TO_TARE_TIME_MINIMUM_MINUTS + " TO " + GWControl.GROSS_TO_TARE_TIME_MAXIMUM_MINUTS;
                                    if (region == 5)
                                    {
                                        speaker.Speak(@"WAV\LATE-COMMING.wav");
                                        lblError.Text = "ABNORMALLY COMING LATE FOR TARE";
                                    }
                                    else
                                    {
                                        speaker.Speak(@"WAV\EARLY-COMMING.wav");
                                        lblError.Text = "ABNORMALLY COMING EARLY FOR TARE";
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
                        lblstatusError.Text = "EARLY Late Comming Check Complete";
                        if (Convert.ToDecimal(txtTareWt.Text.Trim()) >= Convert.ToDecimal(txtGrossWt.Text.Trim()))
                        {
                            speaker.Speak(@"WAV\TARE_GREATER_THAN_GROSS.wav");
                            soundlavel = 0;
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "TARE WEIGHT GREATER THAN GROSS WEIGHT ";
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
                        lblstatusError.Text = "ARE WEIGHT GREATER THAN GROSS WEIGHT Check Complete";
                        if (GWControl.PURCHASE_TARE_HADA_WEIGHT_CHECK_IMPLEMENT == 1)
                        {
                            if (GWControl.CheckAbnormalStatus("1", txtGrossSlipNo.Text.Trim(), "12"))
                            {
                                lblError.ForeColor = Color.Red;
                                speaker.Speak(@"WAV\less weight.wav");
                                lblError.Text = "ALREADY TAG WITH  REASON(12) \"MINIMUM TARE WEIGHT FOR PURCHASE\"";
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
                            if (GWControl.CheckAbnormalStatus("1", txtGrossSlipNo.Text.Trim(), "13"))
                            {
                                lblError.ForeColor = Color.Red;
                                speaker.Speak(@"WAV\over weight.wav");
                                lblError.Text = "ALREADY TAG WITH  REASON(13) \"MAXIMUM TARE WEIGHT FOR PURCHASE\"";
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


                            if (Convert.ToDecimal(MinTare) > Convert.ToDecimal(txtTareWt.Text.Trim()))
                            {
                                GWControl.InsertAbnormal("1", txtGrossSlipNo.Text.Trim(), "0", txtModeOfSupp.Text.Trim(), "0", txtCounterNo.Text, "3", "12", "0", "0", "Tare Wt:" + Math.Round(Convert.ToDecimal(txtTareWt.Text), 2) + " Min Tare Wt:" + MinTare + "");
                                //if (GWControl.SetData(106).ToString() != txtTokenNo.Text.Trim())
                                if (!GWControl.CheckAbnormalAllow("1", txtGrossSlipNo.Text.Trim(), "12"))
                                {
                                    speaker.Speak(@"WAV\less weight.wav");
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = "ALLOW MINIMUM WEIGHT  " + MinTare + " QUINTAL ";
                                    if (GWControl.SubDelMode == 1)
                                    {
                                        MinTare = GWControl.GetModeData(_SubDelMode, 3).ToString();
                                    }
                                    else
                                    {
                                        MinTare = GWControl.GetModeData(txtModeOfSupp.Text, 3).ToString();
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
                            if (Convert.ToDecimal(txtTareWt.Text.Trim()) > Convert.ToDecimal(MaxTare))
                            {
                                GWControl.InsertAbnormal("1", txtGrossSlipNo.Text.Trim(), "0", txtModeOfSupp.Text.Trim(), "0", txtCounterNo.Text, "3", "13", "0", "0", "Tare Wt:" + Math.Round(Convert.ToDecimal(txtTareWt.Text), 2) + " Max Tare Wt:" + MaxTare + "");
                                //if (GWControl.SetData(107).ToString() != txtToken.Text.Trim())
                                if (!GWControl.CheckAbnormalAllow("1", txtGrossSlipNo.Text.Trim(), "13"))
                                {
                                    speaker.Speak(@"WAV\over weight.wav");
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = "ALLOW MAXIMUM WEIGHT  " + MaxTare + " QUINTAL ";
                                    if (GWControl.SubDelMode == 1)
                                    {
                                        MaxTare = GWControl.GetModeData(_SubDelMode, 4).ToString();
                                    }
                                    else
                                    {
                                        MaxTare = GWControl.GetModeData(txtModeOfSupp.Text, 4).ToString();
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
                        lblstatusError.Text = "TATE HADA WEIGHT Check Complete";
                        if (GWControl.SubDelMode == 1)
                        {
                            MinNet = GWControl.GetModeData(_SubDelMode, 5).ToString();
                        }
                        else
                        {
                            MinNet = GWControl.GetModeData(txtModeOfSupp.Text, 5).ToString();
                        }
                        if (Convert.ToDecimal(txtFinalWt.Text.Trim()) < Convert.ToDecimal(MinNet))
                        {
                            speaker.Speak(@"WAV\NET_LESS_THAN_LIMIT.wav");
                            soundlavel = 0;
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "NET WEIGHT LESS THAN LIMIT ";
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
                        lblstatusError.Text = "NET WEIGHT LESS THAN LIMIT  Check Complete";

                        if (GWControl.SubDelMode == 1)
                        {
                            MaxNet = GWControl.GetModeData(_SubDelMode, 7).ToString();
                        }
                        else
                        {
                            MaxNet = GWControl.GetModeData(txtModeOfSupp.Text, 7).ToString();
                        }
                        if (Convert.ToDecimal(txtFinalWt.Text.Trim()) > Convert.ToDecimal(MaxNet))
                        {
                            decimal Diff = Convert.ToDecimal(txtFinalWt.Text.Trim())-Convert.ToDecimal(MaxNet);
                            speaker.Speak(@"WAV\NET_MAX_THAN_LIMIT.wav");
                            soundlavel = 0;
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "NET WEIGHT MAX THAN LIMIT DIFF=>"+Diff.ToString("0.00");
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
                        lblstatusError.Text = "NET WEIGHT MAX THAN LIMIT  CHECK COMPLETE";
                        #endregion


                        #region Image Save
                        FImagName = " "; BImagName = " ";
                        string WriteStr = txtIndent.Text + "/" + (twt * 100).ToString("0");
                        if (Retry == 0)
                        {
                            if (CameraMode == 1 || CameraMode == 3)
                            {
                                if (!axVLCPlugin21.playlist.isPlaying)
                                {
                                    axVLCPlugin21_StreamStopped();
                                    return;
                                }
                                else
                                {
                                    FImagName = txtIndent.Text + "-" + dtpDate.Value.ToString("yyyyMMdd_HHmmss") + "TF.bmp";
                                    string msgerror = "";
                                    cmd.SaveToPictures(axVLCPlugin21, FImagName, out msgerror, WriteStr);
                                    if (msgerror.Length == 0)
                                    {
                                        msgerror = "";
                                        if (!cmd.CopyImageToServer(FImagName, out msgerror))
                                        {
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
                            if (CameraMode == 2 || CameraMode == 3)
                            {
                                if (!axVLCPlugin22.playlist.isPlaying)
                                {
                                    axVLCPlugin22_StreamStopped();
                                    return;
                                }
                                else
                                {
                                    BImagName = txtIndent.Text + "-" + dtpDate.Value.ToString("yyyyMMdd_HHmmss") + "TB.bmp";
                                    string msgerror = "";
                                    cmd.SaveToPictures(axVLCPlugin22, BImagName, out msgerror, WriteStr);
                                    if (msgerror.Length == 0)
                                    {
                                        msgerror = "";
                                        if (!cmd.CopyImageToServer(BImagName, out msgerror))
                                        {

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
                        lblstatusError.Text = "NET WEIGHT LESS THAN LIMIT  Check Complete";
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
                        string TRTIME = dtpDate.Value.ToString("HHmm");
                        string D_TRTIME = dtpDate.Value.ToString("HH:mm");
                        if (txtCategCode.Text.Trim() != "0" && txtCategCode.Text.Trim().ToUpper() != "BURNT")
                        {
                            double SMPAmt = 0; double TotalAmt = 0;
                            if (txtCategName.Text.ToUpper() == "EARLY")
                            {
                                if (STATE == 0)
                                {
                                    SMPAmt = GWControl.UP_SMP_EARLY_RATE;
                                    TotalAmt = GWControl.UP_TOT_EARLY_RATE;
                                }
                                else
                                {
                                    SMPAmt = GWControl.BIHAR_SMP_EARLY_RATE;
                                    TotalAmt = GWControl.BIHAR_TOT_EARLY_RATE;
                                }
                            }
                            else if (txtCategName.Text.ToUpper() == "GENERAL")
                            {
                                if (STATE == 0)
                                {
                                    SMPAmt = GWControl.UP_SMP_GENERAL_RATE;
                                    TotalAmt = GWControl.UP_TOT_GENERAL_RATE;
                                }
                                else
                                {
                                    SMPAmt = GWControl.BIHAR_SMP_GENERAL_RATE;
                                    TotalAmt = GWControl.BIHAR_TOT_GENERAL_RATE;
                                }
                            }
                            else if (txtCategName.Text.ToUpper() == "REJECTED")
                            {
                                if (STATE == 0)
                                {
                                    SMPAmt = GWControl.UP_SMP_REJECTED_RATE;
                                    TotalAmt = GWControl.UP_TOT_REJECTED_RATE;
                                }
                                else
                                {
                                    SMPAmt = GWControl.BIHAR_SMP_REJECTED_RATE;
                                    TotalAmt = GWControl.BIHAR_TOT_REJECTED_RATE;
                                }
                            }
                            Double PurAmount = 0;
                            PurAmount = Convert.ToDouble(txtFinalWt.Text) * Convert.ToDouble(SMPAmt);
                            SMPAmount = PurAmount.ToString();
                            PurAmount = Convert.ToDouble(txtFinalWt.Text) * Convert.ToDouble(TotalAmt);
                            txtPurchyAmount.Text = PurAmount.ToString();
                            PurAmount = Convert.ToDouble(txtPurchyAmount.Text) - Convert.ToDouble(SMPAmount);
                            AddiAmt = PurAmount.ToString();
                            PurAmount = Convert.ToDouble(txtFinalWt.Text) * Convert.ToDouble(BDCDRate);
                            BAmt = PurAmount.ToString();
                        }
                        if (!Token.CheckExistIndent(txtIndent.Text.Trim(), 3))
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
                        lblstatusError.Text = "THIS INDENT ALREADY WEIGHTED Check Complete";
                        string Result = Tare.InsertTare(txtIndent.Text, txtShift.Text, txtCounterNo.Text, dtpDate.Value, TRTIME, txtGrossSlipNo.Text, txtVillCode.Text, txtGrowerCode.Text, txtGrossWt.Text.ToString(), txtTareWt.Text.ToString(), txtJoonaWt.Text.ToString(), txtFinalWt.Text.ToString(), FImagName, BImagName, txtPurchyAmount.Text, SMPAmount.ToString(), ModeGroup, STATE.ToString(), GWControl.PURCHASE_EXIT_COUNTER_IMPLEMENT.ToString(), Constr.currentuser, _CardNo, SOCCD.ToString(), 0,0);
                        lblstatusError.Text = "Proc Call Complete";
                        if (Result.Length > 0)
                        {
                            int temp;
                            if (!int.TryParse(Result, out temp))
                            {
                                // MessageBox.Show("ERROR:" + Result.ToString());
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ERROR:" + Result.ToString();
                                return;
                            }
                            txtTareSlipNo.Text = Result;
                            lblError.ForeColor = Color.Green;
                            lblError.Text = "TARE DONE TARE SLIP NO IS " + Result;
                            txtTareTime.Text = D_TRTIME;
                            int Timer1Wait = 1;
                            #region Speak Weight
                            string TWtQ, TWTQ1 = "", SPTW, SPTW2; string TwtK, ad, chkwt = "";
                            TWtQ = txtTareWt.Text.Substring(0, txtTareWt.Text.IndexOf('.'));
                            if (TWtQ.Length > 2)
                            {
                                chkwt = TWtQ;
                                TWtQ = txtTareWt.Text.Substring(0, 1);
                                TWTQ1 = txtTareWt.Text.Substring(1, (txtTareWt.Text.IndexOf('.')) - 1);
                            }
                            if (txtTareWt.Text.Contains("."))
                            {
                                ad = txtTareWt.Text.Substring(txtTareWt.Text.IndexOf('.') + 1);
                                if (ad.ToString().Length == 1)
                                {
                                    TwtK = ad + "0" + ".wav";
                                }
                                else
                                {
                                    TwtK = ad.Substring(0, 2) + ".wav";
                                }
                            }
                            else
                            {
                                TwtK = "0.wav";
                            }
                            if (chkwt.Length > 2 && Convert.ToInt32(TWTQ1) > 0)
                            {
                                SPTW = TWtQ + ".wav";
                                SPTW2 = TWTQ1 + ".wav";
                                speaker.Speak(@"WAV\weigh done.wav", @"WAV\tare weight is.wav", @"WAV\Common\" + SPTW, @"WAV\Hun100.wav", @"WAV\Common\" + SPTW2, @"WAV\kuntal.wav", @"WAV\Common\" + TwtK, @"WAV\kilo.wav");
                                Timer1Wait = 17;
                            }
                            else
                            {
                                if (chkwt.Length > 2)
                                {
                                    SPTW = TWtQ + ".wav";
                                    speaker.Speak(@"WAV\weigh done.wav", @"WAV\tare weight is.wav", @"WAV\Common\" + SPTW, @"WAV\Hun100.wav", @"WAV\kuntal.wav", @"WAV\Common\" + TwtK, @"WAV\kilo.wav");
                                    Timer1Wait = 17;
                                }
                                else
                                {
                                    SPTW = TWtQ + ".wav";
                                    speaker.Speak(@"WAV\weigh done.wav", @"WAV\tare weight is.wav", @"WAV\Common\" + SPTW, @"WAV\kuntal.wav", @"WAV\Common\" + TwtK, @"WAV\kilo.wav");
                                    Timer1Wait = 15;
                                }
                            }


                            #endregion
                            // speaker.Speak(@"WAV\weigh done.wav");
                            if (GWControl.PURCHASE_PRINT_ON_TARE == 1)
                            {
                                string Query = "SELECT * FROM VIEW_MILLPUR_PRINT where m_number=" + Result;
                                DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                                if (PurchyData != null && PurchyData.Rows.Count == 0)
                                {
                                    MessageBox.Show("Data Not Found");
                                    return;
                                }
                                GWControl Ctrl = new GWControl();
                                Ctrl.GetPurchyData(3, PurchyData);
                            }
                            UpdateLastData();
                            DongaUpdate();
                            if (GWControl.AUDIT_LOG_IMPLEMENT == 1)
                            {
                                int txtnumber, Cardmode;
                                int.TryParse(txtGrossSlipNo.Text.Trim(), out txtnumber);
                                string mg = AssCardNo.GetCardModebyCardNumber(_CardNo);
                                int.TryParse(mg, out Cardmode);
                                decimal Qtls;
                                decimal.TryParse(txtTareWt.Text, out Qtls);
                                GWControl.InsertAUDIT_TXN(txtnumber.ToString(), "1", Qtls.ToString(), txtCounterNo.Text.Trim(), Constr.currentuser, _CardNo, Cardmode.ToString());
                                IsAuditLog = false;

                            }

                            CardNo = "";
                            Retry = 0;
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
                            lblError.ForeColor = Color.Green;
                            lblError.Text = "TARE DONE TARE SLIP NO IS " + Result;
                            //Thread.Sleep(TimeSpan.FromSeconds(15));
                            timer1.Interval = 1000 * Timer1Wait;
                            if (!timer1.Enabled)
                            {
                                timer1.Start();
                                timer1willstart = 1;
                            }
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
                    lblstatusError.Text = "Timer1 Started";
                    lblError.Text = "";
                    // textBox1.AppendText("Timer1=>" + s + Environment.NewLine);
                    if (CameraMode > 0)
                    {
                        if (CameraMode == 1 || CameraMode == 3)
                        {
                            //Check Camera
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
                    }
                    string TempS = "";
                    if (s == null || s == "")
                    {
                        lblTAREWT.ForeColor = Color.Red;
                        lblTAREWT.Text = "INVALID";
                        return;
                    }
                    double TDouble = 0;
                    if (!Double.TryParse(s, out TDouble))
                    {
                        return;
                    }
                    else if (TDouble < 0)
                    {
                        lblTAREWT.ForeColor = Color.Red;
                        lblTAREWT.Text = TDouble + "  KG";
                        txtTareWt.Text = "0";
                        txtJoonaWt.Text = "0";
                        txtFinalWt.Text = "0";
                        return;
                    }
                    else
                    {
                        TempS = s;
                    }
                    if (Panl.Visible == false)
                    {
                        Panl.Visible = true;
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
                    lblTAREWT.Text = TempS + "  KG";
                    if (CountSWt > 30 && TempS != "0")
                    {

                        //groupBox3.Enabled = true;
                        //panel2.Visible = false;
                        //card = true;
                        if (!card)
                        {
                            lblError.ForeColor = Color.YellowGreen;
                            lblError.Text = "KRIPYA KANTA KHALI KAREN";
                            speaker.Speak(@"WAV\kripya kanta khali karen.wav");
                            return;
                        }
                        setallweight(TempS);
                        if (GWControl.AUDIT_LOG_IMPLEMENT == 1 & IsAuditLog)
                        {
                            int wkg, txtnumber;
                            int.TryParse(TempS, out wkg);
                            int.TryParse(txtGrossSlipNo.Text.Trim(), out txtnumber);
                            if (wkg >= GWControl.AUDIT_MINIMUM_WEIGHT_IN_KG)
                            {
                                decimal Qtls = (decimal)wkg / 100;
                                GWControl.InsertAUDIT_TXN(txtnumber.ToString(), "1", Qtls.ToString(), txtCounterNo.Text.Trim(), Constr.currentuser, "0", "0");
                                IsAuditLog = false;
                            }
                        }

                        bool IsConnected = false;
                        //min weight
                        if (Convert.ToInt32(TempS) < GWControl.SMART_MIN_WEIGHT)
                        {
                            return;
                        }
                        string _cardnumber = smCard.getCardNumber(out IsConnected);
                        if (IsConnected && txtGrossSlipNo.Text.Length == 0)
                        {
                            string cardnumber = _cardnumber;
                            if (cardnumber.Length > 1)
                            {
                                CardNo = cardnumber;
                                txtGrossSlipNo.Text = "";
                                AllReset();
                                if (CardNo != null && CardNo != "")
                                {
                                    _CardNo = AssCardNo.GetCardNo(CardNo);
                                    int _CardStatus = Token.CheckCardStatus(CardNo);
                                    #region CARD FENCING
                                    if (_CardStatus == 0)//Card Is free
                                    {
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "CARD NOT ISSUED (CARD STATUS IS ZERO)";
                                        speaker.Speak(@"WAV\not issued card for weigh.wav");
                                        CardNo = "";
                                        return;
                                    }
                                    else if (_CardStatus == 1)//Card Purchase Token Done
                                    {
                                        //OPEN PURCHASE GROSS
                                        DisposeForm();
                                        PurchaseGrossCaneWeighment frm = new PurchaseGrossCaneWeighment();
                                        frm.card = true;
                                        ((frmMain)this.MdiParent).CloseAndOpenform(frm, ((frmMain)this.MdiParent).purchaseGrossToolStripMenuItem);
                                        this.Close();
                                        return;
                                    }
                                    else if (_CardStatus == 2)//Card Purchase Gross Done
                                    {
                                        //OPEN PURCHASE TARE
                                        //PurchaseTareCaneWeighment frm = new PurchaseTareCaneWeighment();
                                        //frm.card = true;
                                        //((frmMain)this.MdiParent).CloseAndOpenform(frm, ((frmMain)this.MdiParent).purchaseTareToolStripMenuItem);
                                        //timer1willstart = 0;
                                        //this.Close();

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

                                    string Tok = Token.checkTokenvalid(_CardNo);
                                    if (Tok != null && Tok != "")
                                    {
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "THIS CARD ALREADY FOUND IN TOKEN";
                                        speaker.Speak(@"WAV\weight no done.wav");
                                        CardNo = "";
                                        return;
                                    }
                                    string CNo = Gross.CheckGrossSlipNoValid(_CardNo);
                                    if (CNo == null || CNo == "")
                                    {
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "THIS CARD NOT FOUND IN GROSS";
                                        speaker.Speak(@"WAV\CardAllRaedyWT.wav");
                                        CardNo = "";
                                        return;
                                    }
                                    string CNo1 = Tare.CheckValidGrossSlipNo(CNo);
                                    if (CNo1 != null && CNo1 != "")
                                    {
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "GROSS SLIP NO ALREADY FOUND IN MILL PUR";
                                        speaker.Speak(@"WAV\CardAllRaedyWT.wav");
                                        CardNo = "";
                                        return;
                                    }
                                    else
                                    {
                                        txtGrossSlipNo.Text = CNo;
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
                                lblError.ForeColor = Color.YellowGreen;
                                lblError.Text = "PUT TOKEN CARD ON CARD READER FOR NEXT WEIGHMENT";
                                speaker.Speak(@"WAV\PUT TOKEN CARD FOR NEXT WEIGHMENT.wav");
                                AllReset();
                                txtGrossSlipNo.Text = "";
                                soundlavel = 0;
                                return;
                            }
                        }
                        if (CountSWt > 31 && CardNo != null && CardNo != "")
                        {
                            string TWtQ, TWTQ1 = "", SPTW, SPTW2; string TwtK, ad, chkwt = "";
                            setallweight(TempS);
                            if (soundlavel < 1)
                            {
                                #region Validation
                                if (GWControl.DONGA_STUMPING_CHECK_IMPLEMENT == 1)
                                {
                                    if (DongaUnloadFlag == 0)
                                    {
                                        speaker.Speak(@"WAV\Donga_stamping.wav");
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "DONGA STUMPING NOT COMPLETED";
                                        timer1.Interval = 2000;
                                        soundlavel = 0;
                                        return;
                                    }
                                }
                                if (GWControl.TARE_MODE_WEBRIDGE_VALIDATE == 1)
                                {
                                    if (!Token.CheckModeforCounter(GWControl.KANTA_COUNTERNO, txtModeOfSupp.Text, txtVillCode.Text))
                                    {
                                        speaker.Speak(@"WAV\wb_validate.wav");
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "Invalid Counter{" + GWControl.KANTA_COUNTERNO + "} For This Mode{" + txtModeOfSupp.Text + "}";
                                        timer1.Interval = 2000;
                                        soundlavel = 0;
                                        return;
                                    }
                                }
                                if (IsProceedPress)
                                {
                                    if (GWControl.GROSS_TO_TARE_TIME_CHECK_IMPLEMENT > 0)
                                    {
                                        if (GWControl.GROSS_TO_TARE_TIME_CHECK_IMPLEMENT == 1)
                                        {
                                            if (GWControl.CheckAbnormalStatus("1", txtGrossSlipNo.Text.Trim(), "4"))
                                            {
                                                lblError.ForeColor = Color.Red;
                                                speaker.Speak(@"WAV\EARLY-COMMING.wav");
                                                lblError.Text = "ALREADY TAG WITH  REASON (4) \"MIN TIME GAP BETWEEN GROSS TARE TIME - PURCHASE\"";
                                                timer1.Interval = 2000;
                                                soundlavel = 0;
                                                return;
                                            }
                                            if (GWControl.CheckAbnormalStatus("1", txtGrossSlipNo.Text.Trim(), "5"))
                                            {
                                                lblError.ForeColor = Color.Red;
                                                speaker.Speak(@"WAV\LATE-COMMING.wav");
                                                lblError.Text = "ALREADY TAG WITH  REASON(5)  \"MAX TIME GAP BETWEEN GROSS TARE TIME - PURCHASE\"";
                                                timer1.Interval = 2000;
                                                soundlavel = 0;
                                                return;
                                            }
                                        }
                                        string DiffMin = "0"; int region = 0;
                                        if (!Tare.CheckValidDiffTokenToGr(GroDatetime, txtGrossSlipNo.Text, txtModeOfSupp.Text, txtCounterNo.Text, out DiffMin, out region))
                                        {
                                            //int AllowToken = GWControl.SetData(104);
                                            //if (AllowToken.ToString() != txtToken.Text.Trim())
                                            if (!GWControl.CheckAbnormalAllow("1", txtGrossSlipNo.Text.Trim(), region.ToString()))
                                            {
                                                lblError.ForeColor = Color.Red;
                                                //lblError.Text = "YOUR GROSS TO TARE TIME IS " + DiffMin + " IT SHOULD BE BETWEEN " + GWControl.GROSS_TO_TARE_TIME_MINIMUM_MINUTS + " TO " + GWControl.GROSS_TO_TARE_TIME_MAXIMUM_MINUTS;
                                                if (region == 5)
                                                {
                                                    speaker.Speak(@"WAV\LATE-COMMING.wav");
                                                    lblError.Text = "ABNORMALLY COMING LATE FOR TARE";
                                                }
                                                else
                                                {
                                                    speaker.Speak(@"WAV\EARLY-COMMING.wav");
                                                    lblError.Text = "ABNORMALLY COMING EARLY FOR TARE";
                                                }
                                                timer1.Interval = 2000;
                                                soundlavel = 0;
                                                return;
                                            }
                                        }
                                    }
                                    if (Convert.ToDecimal(txtTareWt.Text.Trim()) >= Convert.ToDecimal(txtGrossWt.Text.Trim()))
                                    {
                                        speaker.Speak(@"WAV\TARE_GREATER_THAN_GROSS.wav");
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "TARE WEIGHT GREATER THAN GROSS WEIGHT ";
                                        timer1.Interval = 2000;
                                        soundlavel = 0;
                                        return;
                                    }
                                    if (GWControl.PURCHASE_TARE_HADA_WEIGHT_CHECK_IMPLEMENT == 1)
                                    {
                                        if (GWControl.CheckAbnormalStatus("1", txtGrossSlipNo.Text.Trim(), "12"))
                                        {
                                            speaker.Speak(@"WAV\less weight.wav");
                                            lblError.ForeColor = Color.Red;
                                            lblError.Text = "ALREADY TAG WITH  REASON(12) \"MINIMUM TARE WEIGHT FOR PURCHASE\"";
                                            timer1.Interval = 2000;
                                            soundlavel = 0;
                                            return;
                                        }
                                        if (GWControl.CheckAbnormalStatus("1", txtGrossSlipNo.Text.Trim(), "13"))
                                        {
                                            speaker.Speak(@"WAV\over weight.wav");
                                            lblError.ForeColor = Color.Red;
                                            lblError.Text = "ALREADY TAG WITH  REASON(13) \"MAXIMUM TARE WEIGHT FOR PURCHASE\"";
                                            timer1.Interval = 2000;
                                            soundlavel = 0;
                                            return;
                                        }


                                        if (Convert.ToDecimal(MinTare) > Convert.ToDecimal(txtTareWt.Text.Trim()))
                                        {
                                            GWControl.InsertAbnormal("1", txtGrossSlipNo.Text.Trim(), "0", txtModeOfSupp.Text.Trim(), "0", txtCounterNo.Text, "3", "12", "0", "0", "Tare Wt:" + Math.Round(Convert.ToDecimal(txtTareWt.Text), 2) + " Min Tare Wt:" + MinTare + "");
                                            //if (GWControl.SetData(106).ToString() != txtTokenNo.Text.Trim())
                                            if (!GWControl.CheckAbnormalAllow("1", txtGrossSlipNo.Text.Trim(), "12"))
                                            {
                                                speaker.Speak(@"WAV\less weight.wav");
                                                lblError.ForeColor = Color.Red;
                                                lblError.Text = "ALLOW MINIMUM WEIGHT  " + MinTare + " QUINTAL ";
                                                if (GWControl.SubDelMode == 1)
                                                {
                                                    MinTare = GWControl.GetModeData(_SubDelMode, 3).ToString();
                                                }
                                                else
                                                {
                                                    MinTare = GWControl.GetModeData(txtModeOfSupp.Text, 3).ToString();
                                                }
                                                timer1.Interval = 2000;
                                                soundlavel = 0;
                                                return;
                                            }
                                        }
                                        if (Convert.ToDecimal(txtTareWt.Text.Trim()) > Convert.ToDecimal(MaxTare))
                                        {
                                            GWControl.InsertAbnormal("1", txtGrossSlipNo.Text.Trim(), "0", txtModeOfSupp.Text.Trim(), "0", txtCounterNo.Text, "3", "13", "0", "0", "Tare Wt:" + Math.Round(Convert.ToDecimal(txtTareWt.Text), 2) + " Max Tare Wt:" + MaxTare + "");
                                            //if (GWControl.SetData(107).ToString() != txtToken.Text.Trim())
                                            if (!GWControl.CheckAbnormalAllow("1", txtGrossSlipNo.Text.Trim(), "13"))
                                            {
                                                speaker.Speak(@"WAV\over weight.wav");
                                                lblError.ForeColor = Color.Red;
                                                lblError.Text = "ALLOW MAXIMUM WEIGHT  " + MaxTare + " QUINTAL ";
                                                if (GWControl.SubDelMode == 1)
                                                {
                                                    MaxTare = GWControl.GetModeData(_SubDelMode, 4).ToString();
                                                }
                                                else
                                                {
                                                    MaxTare = GWControl.GetModeData(txtModeOfSupp.Text, 4).ToString();
                                                }
                                                timer1.Interval = 2000;
                                                soundlavel = 0;
                                                return;
                                            }
                                        }
                                    }
                                    if (GWControl.SubDelMode == 1)
                                    {
                                        MinNet = GWControl.GetModeData(_SubDelMode, 5).ToString();
                                    }
                                    else
                                    {
                                        MinNet = GWControl.GetModeData(txtModeOfSupp.Text, 5).ToString();
                                    }
                                    if (Convert.ToDecimal(txtFinalWt.Text.Trim()) < Convert.ToDecimal(MinNet))
                                    {
                                        speaker.Speak(@"WAV\NET_LESS_THAN_LIMIT.wav");
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "NET WEIGHT LESS THAN LIMIT ";
                                        timer1.Interval = 2000;
                                        soundlavel = 0;
                                        return;
                                    }

                                }
                                #endregion
                                soundlavel = 1;
                                return;
                            }
                            if (soundlavel < 2)
                            {
                                //DongaUnloadFlag

                                soundlavel = 2;
                                return;
                            }
                            if (!GreenBtnPrassed)
                            {
                                if (soundlavel < 3)
                                {
                                    if (string.IsNullOrEmpty(s) || (!Double.TryParse(s, out TDouble)))
                                    {
                                        //lblError.ForeColor = Color.Red;
                                        //lblError.Text = "Weight Not Found IN S";
                                        //timer1.Interval = 1000;
                                        //soundlavel = 0;
                                        //return;
                                        s = (Convert.ToDouble(txtTareWt.Text) * 100).ToString();
                                    }
                                    double currentwt = Convert.ToDouble(s) / 100;
                                    if (Convert.ToDouble(txtTareWt.Text) != currentwt)
                                    {
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "Weight Not Match(" + txtTareWt.Text + " Current " + currentwt + ")";
                                        timer1.Interval = 1000;
                                        soundlavel = 0;
                                        return;
                                    }
                                    // speaker.Speak(@"WAV\right weight.wav");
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
                                    s = (Convert.ToDouble(txtTareWt.Text) * 100).ToString();
                                }
                                double b = Convert.ToDouble(txtTareWt.Text) * 100 - Convert.ToDouble(s);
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
                        lblTAREWT.ForeColor = Color.Red;
                        //btnProceed.Enabled = false;
                        // sound lavel => if weight change during the process then set to 0 for speak weight agin after stable weight
                        soundlavel = 0;
                    }
                    if (lblMillPurchyNo.Text.Trim().Length > 0 && Convert.ToInt32(TempS) == 0)
                    {
                        CountSWt = 500;
                    }
                    if (CountSWt > 20 && Convert.ToInt32(TempS) == 0 && Wtvalue == true)
                    {
                        groupBox3.Enabled = true;
                        panel2.Visible = false;
                        card = true;
                        IsProceedPress = false;
                        AllReset();
                        txtGrossSlipNo.Text = "";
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
                    CardNo = "";
                    txtGrossSlipNo.Text = "";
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
        private void txtGrossSlipNo_TextChanged(object sender, EventArgs e)
        {
            if (txtGrossSlipNo.Text == "")
            {
                AllReset();
                return;
            }
            string s = Tare.CheckValidGrossSlipNo(txtGrossSlipNo.Text.Trim());
            if (s != null && s != "")
            {
                lblError.ForeColor = Color.Red;
                lblError.Text = "GROSS SLIP NO ALREADY IN MILLPUR CHECK AT GROSS SLIP NO CHNAGE";
                speaker.Speak(@"WAV\CardAllRaedyWT.wav");
                txtGrossSlipNo.Text = "";
                CardNo = "";
                txtGrossSlipNo.Focus();
                AllReset();
                return;
            }
            AllReset();
            DataTable dt = Gross.getGrossSlipnoDetails(txtGrossSlipNo.Text.Trim());
            if (dt.Rows.Count <= 0)
            {
                //MessageBox.Show("THIS TOKEN DATA NOT FOUND IN GROSS");
                lblError.ForeColor = Color.Red;
                lblError.Text = "THIS TOKEN DATA NOT FOUND IN GROSS CHECK AT GROSS SLIP NO CHNAGE";
                txtGrossSlipNo.Text = "";
                CardNo = "";
                AllReset();
                return;
            }
            string indentno = dt.Rows[0]["GR_INDNO"].ToString();
            txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
            BDCDRate = 0;
            MinSUPWT = dt.Rows[0]["MinSUPWt"].ToString();
            STSUPWT = dt.Rows[0]["StSUPWT"].ToString();
            MinTare = dt.Rows[0]["md_min_tr"].ToString();
            MaxTare = dt.Rows[0]["md_max_tr"].ToString();
            _SubDelMode = "0";
            if (GWControl.SubDelMode == 1)
            {
                DataRow drSubdel = Gross.GetSubModeDataTare(dt.Rows[0]["GR_NO"].ToString());
                if (drSubdel == null)
                {
                    lblError.ForeColor = Color.Red;
                    lblError.Text = "SUB DEL MODE DATA NOT FOUND";
                    txtGrossSlipNo.Text = "";
                    CardNo = "";
                    AllReset();
                    return;
                }
                txtSubmode.Text = drSubdel["MD_NAME"].ToString();
                _SubDelMode = drSubdel["MD_CODE"].ToString();
                MinTare = drSubdel["md_min_tr"].ToString();
                MaxTare = drSubdel["md_max_tr"].ToString();
            }
            ModeGroup = dt.Rows[0]["MD_GROUP"].ToString();
            txtIndent.Text = dt.Rows[0]["GR_INDNO"].ToString();
            txtVillCode.Text = dt.Rows[0]["GR_VILL"].ToString();
            txtVillName.Text = dt.Rows[0]["V_NAME"].ToString();
            txtGrowerCode.Text = dt.Rows[0]["GR_GROWR"].ToString();
            txtGrowerName.Text = dt.Rows[0]["G_NAME"].ToString();
            txtSoHo.Text = dt.Rows[0]["G_FATHER"].ToString();
            txtCategCode.Text = dt.Rows[0]["GR_CATEG"].ToString();
            txtCategName.Text = dt.Rows[0]["CATEGNAME"].ToString();
            txtVarietyCode.Text = dt.Rows[0]["GR_VAR"].ToString();
            txtVarietyName.Text = dt.Rows[0]["VR_NAME"].ToString();
            txtCanetypeCode.Text = dt.Rows[0]["GR_RP"].ToString();
            txtCaneTypeName.Text = dt.Rows[0]["RPNAME"].ToString();
            txtCaneQualityCode.Text = dt.Rows[0]["GR_QUALITY"].ToString();
            txtCaneQualityName.Text = dt.Rows[0]["CONDITIONNAME"].ToString();
            txtModeOfSupp.Text = dt.Rows[0]["GR_MODE"].ToString();
            txtSuppName.Text = dt.Rows[0]["MD_NAME"].ToString();
            txtVarietyCheckerCode.Text = dt.Rows[0]["GR_VAR_C_CODE"].ToString();
            txtVarietyCheckerName.Text = dt.Rows[0]["CL_NAME"].ToString();
            txtManualTokenNo.Text = dt.Rows[0]["GR_KACHA_NO"].ToString();
            txtTrolleyMake.Text = dt.Rows[0]["GR_TR_MAKE"].ToString();
            txtFactoryVehcleNo.Text = dt.Rows[0]["GR_FACT_VEH_NO"].ToString();
            GroFimage = dt.Rows[0]["GR_FIMG"].ToString();
            GroBImage = dt.Rows[0]["GR_BIMG"].ToString();
            txtTokenNo.Text = dt.Rows[0]["Gr_Token"].ToString();
            txtGrossWt.Text = dt.Rows[0]["GR_QTY"].ToString();
            txtGrossTime.Text = dt.Rows[0]["GROSSTM"].ToString();
            GroDatetime = Convert.ToDateTime(dt.Rows[0]["GR_DATE_TIME"].ToString());
            int.TryParse(dt.Rows[0]["GR_JOONA"].ToString(), out TokenJoonaFlag);
            int.TryParse(dt.Rows[0]["C_JOONA"].ToString(), out CentreJoonaFlag);
            int.TryParse(dt.Rows[0]["GR_DONGA_UNLD"].ToString(), out DongaUnloadFlag);
            string st = dt.Rows[0]["G_STATE"].ToString();
            int.TryParse(st, out STATE);
            st = dt.Rows[0]["G_SOC_CD"].ToString();
            int.TryParse(st, out SOCCD);
            try
            {
                if (GroFimage.Trim().Length > 5)
                {
                    pictureBox2.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, GroFimage));
                    pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                if (GroBImage.Trim().Length > 5)
                {
                    pictureBox3.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, GroBImage));
                    pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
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
                if (GWControl.KANTA_TRAFFIC_LIGHT_IMPLEMENT == 1 && GWControl.KANTA_TRAFFICLIGHT_PORT.Trim() != "" && GWControl.PURCHSE_TARE_TRAFFIC_LIGHT == 1)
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
            }
        }
        public void startport()
        {
            port.PortName = GWControl.KANTA_WEIGHTPORTNAME.Trim();
            try
            {
                if (port.IsOpen)
                    port.Close();
                port.BaudRate = GWControl.KANTA_BAUDRATE;
                lblError.Text = "Indicator Not Connected";
                port.Open();
                port.DataReceived += new SerialDataReceivedEventHandler(port_DataReceived);
                //break;
            }
            catch (Exception ex)
            {
                lblError.Text = "Indicator Not Connected";
            }
        }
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
                //textBox1.Text = "DataReceived=>" + s + Environment.NewLine;
            }
            catch (Exception ex)
            {
                ReadWeightflg = false;
                System.IO.File.AppendAllText("ErrorLog.txt", ex.Message + Environment.NewLine);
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
            if (txtGrossSlipNo.Text == "")
            {
                errorProvider1.SetError(txtGrossSlipNo, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtGrossWt.Text == "")
            {
                errorProvider1.SetError(txtGrossWt, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTareWt.Text == "")
            {
                errorProvider1.SetError(txtTareWt, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtJoonaWt.Text == "")
            {
                errorProvider1.SetError(txtJoonaWt, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtFinalWt.Text == "")
            {
                errorProvider1.SetError(txtFinalWt, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtPurchyAmount.Text == "")
            {
                errorProvider1.SetError(txtPurchyAmount, "Cannot Be Blank");
                isvalidate = false;
            }
            return isvalidate;
        }
        public void AllReset()
        {
            txtIndent.Text = "";
            txtVillCode.Text = "";
            txtGrowerCode.Text = "";
            txtModeOfSupp.Text = "";
            txtVillName.Text = "";
            txtGrowerName.Text = "";
            txtSoHo.Text = "";
            txtCategCode.Text = "";
            txtCategName.Text = "";
            txtVarietyCode.Text = "";
            txtVarietyName.Text = "";
            txtCanetypeCode.Text = "";
            txtCaneTypeName.Text = "";
            txtCaneQualityCode.Text = "";
            txtCaneQualityName.Text = "";
            txtSuppName.Text = "";
            txtTrolleyMake.Text = "";
            txtManualTokenNo.Text = "";
            txtTokenNo.Text = "";
            txtVarietyCheckerCode.Text = "";
            txtVarietyCheckerName.Text = "";
            txtGrossTime.Text = "";
            txtTareTime.Text = "";
            txtGrossWt.Text = "0.00";
            txtJoonaWt.Text = "0.00";
            txtFinalWt.Text = "0.00";
            txtTareWt.Text = "";
            txtPurchyAmount.Text = "0.00";
            txtTareSlipNo.Text = "";
            pictureBox2.Image = null;
            pictureBox3.Image = null;
            txtSubmode.Text = "";
            _SubDelMode = "0";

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
        private void GreenButton_Tick(object sender, EventArgs e)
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
            if (CameraMode > 0)
            {
                if (CameraMode == 1 || CameraMode == 3)
                {
                    //Check Camera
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
            }
            try
            {
                timer2.Stop();
                lblError.Text = "Timer 2 Started";
                lblstatusError.Text = "Timer2 Started";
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
                        txtGrossSlipNo.Text = "";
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

                //  textBox1.AppendText( "Timer2=>" + s + " =>"+PWt+Environment.NewLine);
                //if (GWControl.KANTA_PROCEED_BTN == 0)
                //{
                if (PWt == s || s == "")
                {
                    CountSWt++;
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
                    s = txtTareWt.Text;
                }
                double b = Convert.ToDouble(txtTareWt.Text) * 100 - Convert.ToDouble(s);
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
                    b = Convert.ToDouble(txtTareWt.Text) * 100 - Convert.ToDouble(s);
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
                    if (!GreenBtnPrassed)
                    {
                        timer2.Start();
                    }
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
                if (txtGrossSlipNo != null && txtGrossSlipNo.Text.Trim().Length > 0)
                {
                    if (!GreenBtnPrassed)
                    {
                        timer2.Start();
                    }
                }
            }
        }
        private void setallweight(string TempS)
        {
            if (txtGrossSlipNo.Text.Trim().Length > 0)
            {
                txtTareWt.Text = TempS;
                TareWt = Convert.ToDecimal(txtTareWt.Text) / 100;
                txtTareWt.Text = utility.AddDecimal(TareWt);
                txtTareWt.Text = utility.TruncateDecimal(txtTareWt.Text, 2);
                lblTAREWT.ForeColor = Color.Green;
                if (CentreJoonaFlag == 1 || TokenJoonaFlag == 1)
                {
                    #region Old
                    //joona = (Convert.ToDecimal(txtGrossWt.Text.Trim()) - Convert.ToDecimal(txtTareWt.Text.Trim())) / 100;
                    //joona = joona * (GWControl.JOONA_PERCENT * 100);
                    //joona = Math.Round(joona);
                    //joona = joona / 100;
                    //txtJoonaWt.Text = joona.ToString();
                    //txtJoonaWt.Text = utility.TruncateDecimal(txtJoonaWt.Text, 2);
                    #endregion
                    decimal Temp_Final_wt = (Convert.ToDecimal(txtGrossWt.Text.Trim()) - Convert.ToDecimal(txtTareWt.Text.Trim()));
                    Temp_Final_wt = Temp_Final_wt * 100;
                    decimal Mod = (Temp_Final_wt + 50) % 100;
                    Temp_Final_wt = ((Temp_Final_wt + 50) - Mod) / 100;
                    joona = (Temp_Final_wt * GWControl.JOONA_PERCENT) / 100;
                    joona = Math.Round(joona, 2);
                    txtJoonaWt.Text = joona.ToString();
                    txtJoonaWt.Text = utility.TruncateDecimal(txtJoonaWt.Text, 2);
                }
                else
                {
                    txtJoonaWt.Text = "0.00";
                    joona = 0;
                }
                NetWt = Convert.ToDecimal(txtGrossWt.Text.Trim()) - Convert.ToDecimal(txtTareWt.Text.Trim()) - joona;
                txtFinalWt.Text = utility.AddDecimal(NetWt);
                txtFinalWt.Text = utility.TruncateDecimal(txtFinalWt.Text, 2);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            PrintTokenNo1();
        }
        private void PurchaseTareCaneWeighment_KeyDown_1(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter && timer2.Enabled)
            //{
            //    GreenBtnPrassed = true;
            //    if (timer2.Enabled)
            //    {
            //        timer2.Stop();
            //    }
            //    btnProceed_Click(btnProceed, new EventArgs());
            //}
        }
        private void savebtn1_Click(object sender, EventArgs e)
        {
            _PButtonClick = 1;
        }
        public PurchaseTareCaneWeighment()
        {
            GWControl.SetData(0);
            if (GWControl.KANTA_XP_SYSTEM == 1)
            {
                System.IO.File.WriteAllText("vibclose.txt", "");
                System.Diagnostics.Process.Start("CloseError.exe");
            }
            InitializeComponent();
        }
        void UpdateLastData()
        {
            lblLastGrossslip.Text = txtGrossSlipNo.Text;
            lblLastIndentNo.Text = txtIndent.Text;
            lblMillPurchyNo.Text = txtTareSlipNo.Text;
            lblLastVillCode.Text = txtVillCode.Text;
            lblLastVillageName.Text = txtVillName.Text;
            lblLastGrossWeight.Text = txtGrossWt.Text;
            lblLastGrowercode.Text = txtGrowerCode.Text;
            lblLastGrowerName.Text = (txtGrowerName.Text + " S/O " + txtSoHo.Text).ToString().ToUpper();
            lblLastGrossWeight.Text = txtGrossWt.Text;
            lblTareWeight.Text = txtTareWt.Text;
            lblFinalWeight.Text = txtFinalWt.Text;
            lblAmount.Text = txtPurchyAmount.Text;

        }
        #endregion

        #region Not Used        
        private void PurchaseTareCaneWeighment_FormClosed(object sender, FormClosedEventArgs e)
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
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            string printdata = fileToPrint.ReadToEnd();
            e.Graphics.DrawString(printdata, printFont, Brushes.Black, 0, 0, new StringFormat());

            //float yPos = 0f;
            //int count = 0;
            //float leftMargin = 0;
            //float topMargin = 25;
            //string line = null;
            //float linesPerPage = e.MarginBounds.Height / printFont.GetHeight(e.Graphics);
            //while (count < linesPerPage)
            //{
            //    line = fileToPrint.ReadLine();
            //    if (line == null)
            //    {
            //        break;
            //    }
            //    yPos = topMargin + count * printFont.GetHeight(e.Graphics);
            //    e.Graphics.DrawString(line, printFont, Brushes.Black, leftMargin, yPos, new StringFormat());
            //    count++;
            //}
            //if (line != null)
            //{
            //    e.HasMorePages = true;
            //}
        }
        private void PrintToPrint()
        {
            try
            {
                //string filepath = Application.StartupPath + @"\PritnTearWt.txt";
                //Process pro = Process.Start("Notepad.exe /p " + filepath);
                //System.Threading.Thread.Sleep(100);

                //pro.Close();
                fileToPrint = new System.IO.StreamReader("PritnTearWt.txt");
                printFont = new System.Drawing.Font("Lucida Console", 12);
                var lineCount = File.ReadAllLines("PritnTearWt.txt").Length;
                printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("PaperA4", 1000, 600);
                //DialogResult dr = printDialog1.ShowDialog();
                //if (dr == System.Windows.Forms.DialogResult.OK)
                //{
                printDocument1.Print();
                //}
                fileToPrint.Close();
            }
            catch (Exception ex)
            {


            }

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

        private void groupBox3_Enter(object sender, EventArgs e)
        {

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
        private void PrintTokenNo()
        {
            DataSet Dset = null;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                DataTable dt = Tare.MillPurPrint(txtTareSlipNo.Text);
                if (dt.Rows.Count > 0)
                {
                    string PrintorNot = NumPar.AmountPrinOrNot();
                    string GDate = DateTime.Parse(dt.Rows[0]["G_Date1"].ToString()).ToString("dd/MM/yyyy");
                    string GDate1 = DateTime.Parse(dt.Rows[0]["G_Date1"].ToString()).ToString("hh:mm tt");
                    string TDate = DateTime.Parse(dt.Rows[0]["M_DATE"].ToString()).ToString("dd/MM/yyyy");
                    string TDate1 = DateTime.Parse(dt.Rows[0]["M_DATE"].ToString()).ToString("hh:mm tt");
                    string Date1 = DateTime.Parse(dt.Rows[0]["T_Date1"].ToString()).ToString("dd/MM/yyyy");
                    string tDated = DateTime.Parse(dt.Rows[0]["T_Dated"].ToString()).ToString("dd/MM/yyyy");
                    Double WtWithJu = Convert.ToDouble(dt.Rows[0]["M_GROSS"].ToString()) - Convert.ToDouble(dt.Rows[0]["M_TARE"].ToString());
                    string VGCode = dt.Rows[0]["g_vill"].ToString().Trim() + "/" + dt.Rows[0]["g_code"].ToString().Trim();
                    StringBuilder strb = new StringBuilder();
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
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
                    strb.Append("2019-2020        " + dt.Rows[0]["M_NUMBER"].ToString().Trim().PadRight(10) + "  " + TDate.Trim().PadRight(10) + "    2019-2020       " + dt.Rows[0]["M_NUMBER"].ToString().Trim().PadRight(10) + " " + TDate.Trim().PadRight(10) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("MILL GATE       " + ((dt.Rows[0]["Name"].ToString().Trim() + "/" + dt.Rows[0]["vr_name"].ToString()).Length > 19 ? (dt.Rows[0]["Name"].ToString().Trim() + "/" + dt.Rows[0]["vr_name"].ToString()).Substring(0, 19).PadRight(19) : (dt.Rows[0]["Name"].ToString().Trim() + "/" + dt.Rows[0]["vr_name"].ToString()).PadRight(19)) + "        MILL GATE       " + ((dt.Rows[0]["Name"].ToString().Trim() + "/" + dt.Rows[0]["vr_name"].ToString()).Length > 15 ? (dt.Rows[0]["Name"].ToString().Trim() + "/" + dt.Rows[0]["vr_name"].ToString()).Substring(0, 15).PadRight(15) : (dt.Rows[0]["Name"].ToString().Trim() + "/" + dt.Rows[0]["vr_name"].ToString()).PadRight(15)) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                        " + dt.Rows[0]["md_name"].ToString().PadRight(15) + "                        " + dt.Rows[0]["md_name"].ToString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  " + dt.Rows[0]["M_IND_NO"].ToString().Trim().PadRight(12) + " " + tDated.PadRight(10) + "  " + (dt.Rows[0]["so_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["so_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["so_name"].ToString().Trim().PadRight(15)) + "  " + dt.Rows[0]["M_IND_NO"].ToString().Trim().PadRight(15) + " " + tDated.PadRight(10) + "  " + (dt.Rows[0]["so_name"].ToString().Trim().Length > 8 ? dt.Rows[0]["so_name"].ToString().Trim().Substring(0, 8).PadRight(8) : dt.Rows[0]["so_name"].ToString().Trim().PadRight(8)) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  " + dt.Rows[0]["T_TokenNo"].ToString().Trim().PadRight(12) + "    " + Date1.Trim().PadRight(10) + "                     " + dt.Rows[0]["T_TokenNo"].ToString().Trim().PadRight(15) + "    " + Date1.Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("    " + (dt.Rows[0]["g_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["g_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["g_name"].ToString().Trim().PadRight(15)) + "  " + (dt.Rows[0]["g_father"].ToString().Trim().Length > 14 ? dt.Rows[0]["g_father"].ToString().Trim().Substring(0, 14).PadRight(14) : dt.Rows[0]["g_father"].ToString().Trim().PadRight(14)) + "              " + (dt.Rows[0]["g_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["g_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["g_name"].ToString().Trim().PadRight(15)) + "  " + (dt.Rows[0]["g_father"].ToString().Trim().Length > 14 ? dt.Rows[0]["g_father"].ToString().Trim().Substring(0, 14).PadRight(14) : dt.Rows[0]["g_father"].ToString().Trim().PadRight(14)) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("    " + dt.Rows[0]["g_accnum"].ToString().PadRight(39) + "    " + dt.Rows[0]["g_accnum"].ToString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("" + (dt.Rows[0]["v_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["v_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["v_name"].ToString().Trim().PadRight(15)) + "      " + VGCode.PadRight(11) + "              " + (dt.Rows[0]["v_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["v_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["v_name"].ToString().Trim().PadRight(15)) + "       " + VGCode.PadRight(11) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + dt.Rows[0]["M_GROSS"].ToString().Trim().PadLeft(7) + "         " + GDate1.PadRight(8) + "                     " + dt.Rows[0]["M_GROSS"].ToString().Trim().PadLeft(7) + "         " + GDate1.PadRight(8) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + dt.Rows[0]["M_TARE"].ToString().Trim().PadLeft(7) + "         " + TDate1.PadRight(8) + "                     " + dt.Rows[0]["M_TARE"].ToString().Trim().PadLeft(7) + "         " + TDate1.PadRight(8) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + WtWithJu.ToString().PadLeft(7) + "                                      " + WtWithJu.ToString().PadLeft(7) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + dt.Rows[0]["M_JOONA"].ToString().Trim().PadLeft(7) + "                                      " + dt.Rows[0]["M_JOONA"].ToString().Trim().PadLeft(7) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + dt.Rows[0]["M_FinalWt"].ToString().Trim().PadLeft(7) + "                                      " + dt.Rows[0]["M_FinalWt"].ToString().Trim().PadLeft(7) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    if (PrintorNot == "1")
                    {
                        strb.Append("                     " + Rate.Trim().PadRight(6) + "  " + dt.Rows[0]["M_AMOUNT"].ToString().Trim().PadRight(8) + "                            " + Rate.Trim().PadRight(6) + "  " + dt.Rows[0]["M_AMOUNT"].ToString().Trim() + "");
                    }
                    else
                    {
                        strb.Append("                     ");
                    }
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    if (dt.Rows[0]["M_BD_CD"].ToString() != "0")
                    {
                        strb.Append("                             ||                                               ||");
                    }
                    else
                    {
                        strb.Append("                                                                               ");
                    }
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
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //VibrantLib.print.Printtolpt.Print(strb.ToString());
                    StreamWriter writer = new StreamWriter("PritnTearWt.txt");
                    writer.Write(strb.ToString());
                    writer.Close();
                    PrintToPrint();
                    Cursor.Current = Cursors.Default;
                }
                else
                {
                    //MessageBox.Show("Data Not Found");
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
        private void PrintTokenNo1()
        {
            DataSet Dset = null;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                DataTable dt = Tare.MillPurPrint("80000001");
                if (dt.Rows.Count > 0)
                {
                    string PrintorNot = NumPar.AmountPrinOrNot();
                    //string printcommands = "";
                    //printcommands += Convert.ToChar(27).ToString() + Convert.ToChar(106).ToString() + Convert.ToChar(10).ToString();
                    //VibrantLib.print.Printtolpt.Print(printcommands);
                    // FileStream fs2 = new FileStream("PritnTearWt.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);

                    // StreamWriter sr2;
                    //// string gCode = dt.Rows[0]["T_VillCode"].ToString().Trim() + "/" + dt.Rows[0]["T_GrowerCode"].ToString().Trim();
                    // sr2 = new StreamWriter(fs2);
                    // sr2.WriteLine("                                                                                           ");
                    // sr2.WriteLine("                                                                                           ");
                    // sr2.WriteLine("                                                                                           ");
                    // sr2.WriteLine("===========================================================================================");
                    // sr2.WriteLine("         2017-2018            " + dt.Rows[0]["M_NUMBER"].ToString().Trim().PadRight(10) + "  " + dt.Rows[0]["M_DATE"].ToString().Trim().PadRight(10) + "      2017-2018            " + dt.Rows[0]["M_NUMBER"].ToString().Trim().PadRight(10) + "  " + dt.Rows[0]["M_DATE"].ToString().Trim().PadRight(10) + "");
                    // sr2.WriteLine("            MILL GATE           " + dt.Rows[0]["M_CATEG"].ToString().Trim().PadRight(15) + "              MILL GATE           " + dt.Rows[0]["M_CATEG"].ToString().Trim().PadRight(15) + "");
                    // sr2.WriteLine("                                " + dt.Rows[0]["md_name"].ToString().PadRight(45) + "    " + dt.Rows[0]["md_name"].ToString() + "");
                    // sr2.WriteLine("                " + dt.Rows[0]["M_IND_NO"].ToString().Trim().PadRight(45) + "     " + dt.Rows[0]["M_IND_NO"].ToString().Trim() + "");
                    // sr2.WriteLine("                              " + dt.Rows[0]["T_Date1"].ToString().PadRight(10) + "  " + dt.Rows[0]["so_name"].ToString().Trim().PadRight(36) + " " + dt.Rows[0]["T_Date1"].ToString().PadRight(10) + "  " + dt.Rows[0]["so_name"].ToString().Trim() + "");
                    // sr2.WriteLine("              " + dt.Rows[0]["T_TokenNo"].ToString().Trim().PadRight(15) + "     " + dt.Rows[0]["T_Date1"].ToString().Trim().PadRight(27) + "  " + dt.Rows[0]["T_TokenNo"].ToString().Trim().PadRight(15) + "     " + dt.Rows[0]["T_Date1"].ToString().Trim() + "");
                    // sr2.WriteLine("                   " + dt.Rows[0]["g_name"].ToString().Trim().PadRight(25) + "  " + dt.Rows[0]["g_father"].ToString().Trim() + "  " + dt.Rows[0]["g_name"].ToString().Trim().PadRight(25) + "  " + dt.Rows[0]["g_father"].ToString().Trim() + "");
                    // sr2.WriteLine("               " + "123".PadRight(25) + "");
                    // sr2.WriteLine("             " + dt.Rows[0]["v_name"].ToString().Trim().PadRight(25) + "   " + dt.Rows[0]["g_code"].ToString().Trim() + "/" + dt.Rows[0]["g_vill"].ToString().Trim() + "  " + dt.Rows[0]["v_name"].ToString().Trim().PadRight(25) + "   " + dt.Rows[0]["g_code"].ToString().Trim() + "/" + dt.Rows[0]["g_vill"].ToString().Trim() + "");
                    // sr2.WriteLine("             " + dt.Rows[0]["M_GROSS"].ToString().Trim().PadRight(25) + "  " + dt.Rows[0]["M_GROSS"].ToString().Trim().PadRight(25) + "");
                    // sr2.WriteLine("             " + dt.Rows[0]["M_TARE"].ToString().Trim().PadRight(25) + "  " + dt.Rows[0]["M_TARE"].ToString().Trim().PadRight(25) + "");
                    // sr2.WriteLine("             " + dt.Rows[0]["M_JOONA"].ToString().Trim().PadRight(25) + "  " + dt.Rows[0]["M_JOONA"].ToString().Trim().PadRight(25) + "");
                    // sr2.WriteLine("                                                                                           ");
                    // sr2.WriteLine("             " + dt.Rows[0]["M_FinalWt"].ToString().Trim().PadRight(25) + "  " + dt.Rows[0]["M_FinalWt"].ToString().Trim().PadRight(25) + "");
                    // sr2.WriteLine("                                                                                           ");
                    // sr2.WriteLine("===========================================================================================");
                    // sr2.WriteLine("                                                                                           ");
                    // sr2.Close();
                    // fs2.Close();
                    // //FrmPrint frmprint = new FrmPrint();
                    // //CrpeToken crReport = new CrpeToken();
                    // //crReport.SetDataSource(dt);
                    // //frmprint.crystalReportViewer1.ReportSource = crReport;
                    // //frmprint.crystalReportViewer1.RefreshReport();
                    // //frmprint.ShowDialog();
                    // Cursor.Current = Cursors.Default;
                    //PrintToPrint();
                    // string gCode = dt.Rows[0]["T_VillCode"].ToString().Trim() + "/" + dt.Rows[0]["T_GrowerCode"].ToString().Trim();
                    string GDate = DateTime.Parse(dt.Rows[0]["G_Date1"].ToString()).ToString("dd/MM/yyyy");
                    string GDate1 = DateTime.Parse(dt.Rows[0]["G_Date1"].ToString()).ToString("hh:mm tt");
                    string TDate = DateTime.Parse(dt.Rows[0]["M_DATE"].ToString()).ToString("dd/MM/yyyy");
                    string TDate1 = DateTime.Parse(dt.Rows[0]["M_DATE"].ToString()).ToString("hh:mm tt");
                    string Date1 = DateTime.Parse(dt.Rows[0]["T_Date1"].ToString()).ToString("dd/MM/yyyy");
                    string tDated = DateTime.Parse(dt.Rows[0]["T_Dated"].ToString()).ToString("dd/MM/yyyy");
                    Double WtWithJu = Convert.ToDouble(dt.Rows[0]["M_GROSS"].ToString()) - Convert.ToDouble(dt.Rows[0]["M_TARE"].ToString());
                    string VGCode = dt.Rows[0]["g_vill"].ToString().Trim() + "/" + dt.Rows[0]["g_code"].ToString().Trim();
                    StringBuilder strb = new StringBuilder();
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);                    
                    strb.Append(TDate.Trim().PadRight(10) + "                  2019-2020          " + TDate.Trim().PadRight(10) + "            2019-2020       ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("       " + VGCode.ToString().Trim().PadRight(10) + dt.Rows[0]["T_TokenNo"].ToString().Trim().PadRight(12) + "                        " + VGCode.ToString().Trim().PadRight(10) + "     " + dt.Rows[0]["T_TokenNo"].ToString().Trim().PadRight(12));
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("       " + (dt.Rows[0]["g_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["g_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["g_name"].ToString().Trim().PadRight(15)) + "".ToString().Trim().PadRight(15) + "              " + (dt.Rows[0]["g_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["g_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["g_name"].ToString().Trim().PadRight(15)));
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("       " + (dt.Rows[0]["g_father"].ToString().Trim().Length > 15 ? dt.Rows[0]["g_father"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["g_father"].ToString().Trim().PadRight(15)) + dt.Rows[0]["M_IND_NO"].ToString().Trim().PadRight(15) + "              " + (dt.Rows[0]["g_father"].ToString().Trim().Length > 15 ? dt.Rows[0]["g_father"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["g_father"].ToString().Trim().PadRight(15)) + "" + dt.Rows[0]["M_IND_NO"].ToString().Trim().PadRight(15));
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("       MILL GATE         " + ((dt.Rows[0]["M_NUMBER"].ToString().Trim() + "".PadRight(18))) + "MILL GATE " + dt.Rows[0]["M_NUMBER"].ToString().Trim());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("       " + (dt.Rows[0]["v_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["v_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["v_name"].ToString().Trim().PadRight(15)) + " " + dt.Rows[0]["md_name"].ToString().PadRight(15) + "  " + (dt.Rows[0]["v_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["v_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["v_name"].ToString().Trim().PadRight(15)) + " " + dt.Rows[0]["md_name"].ToString().PadRight(15) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("       " + ((dt.Rows[0]["Name"].ToString().Trim().PadRight(19))) + "                             " + ((dt.Rows[0]["Name"].ToString().Trim())));
                    strb.Append("    " + dt.Rows[0]["g_accnum"].ToString().PadRight(39) + "    " + dt.Rows[0]["g_accnum"].ToString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + dt.Rows[0]["M_GROSS"].ToString().Trim().PadLeft(7) + "         " + GDate1.PadRight(8) + "                     " + dt.Rows[0]["M_GROSS"].ToString().Trim().PadLeft(7) + "         " + GDate1.PadRight(8) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + dt.Rows[0]["M_TARE"].ToString().Trim().PadLeft(7) + "         " + TDate1.PadRight(8) + "                     " + dt.Rows[0]["M_TARE"].ToString().Trim().PadLeft(7) + "         " + TDate1.PadRight(8) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("      " + WtWithJu.ToString().PadLeft(7) + "                                      " + WtWithJu.ToString().PadLeft(7) + "");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + dt.Rows[0]["M_JOONA"].ToString().Trim().PadLeft(7) + "                                      " + dt.Rows[0]["M_JOONA"].ToString().Trim().PadLeft(7) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + dt.Rows[0]["M_FinalWt"].ToString().Trim().PadLeft(7) + "                                      " + dt.Rows[0]["M_FinalWt"].ToString().Trim().PadLeft(7) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //select M_NUMBER,M_DATE,M_CATEG,M_IND_NO,md_name,so_name,T_TokenNo,T_Date1,g_name,g_father,g_accnum,v_name,g_vill,g_code,M_GROSS,M_TARE,M_JOONA,M_AMOUNT,M_FinalWt,G_Date1,T_Dated,vr_name,g_accnum,Name,M_BD_CD                                                                            
                    if (PrintorNot == "1")
                    {
                        strb.Append("                     " + Rate.Trim().PadRight(6) + "  " + dt.Rows[0]["M_AMOUNT"].ToString().Trim().PadRight(8) + "                     " + Rate.Trim().PadRight(6) + "  " + dt.Rows[0]["M_AMOUNT"].ToString().Trim() + "");
                    }
                    else
                    {
                        strb.Append("                     ");
                    }
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //if (dt.Rows[0]["M_BD_CD"].ToString() != "0")
                    //{
                    //    strb.Append("                             ||                                               ||");
                    //}
                    //else
                    //{
                    //    strb.Append("                                                                               ");
                    //}
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //VibrantLib.print.Printtolpt.Print(strb.ToString());
                    StreamWriter writer = new StreamWriter("PritnTearWt.txt");
                    writer.Write(strb.ToString());
                    writer.Close();
                    PrintToPrint();
                    Cursor.Current = Cursors.Default;
                }
                else
                {
                    //MessageBox.Show("Data Not Found");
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
        #endregion

    }
}
