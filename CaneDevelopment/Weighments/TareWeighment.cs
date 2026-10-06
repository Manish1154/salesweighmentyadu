using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.IO.Ports;
using System.IO;
using System.Threading;
using VibrantLib.Classes;
using VibrantLib.Speech;
using System.Media;
using VibrantLib.utility;
using System.Configuration;
using System.Web;
using VibrantLib;
using NFCcardreader;
using VibrantLib.Classes.oracle;
using System.Diagnostics;
using VibrantLib.Classes.Weighment;

namespace CaneDevelopment.Weighment
{
    public partial class TareWeighment : SForm
    {
        #region Object Creation
        VibrantLib.Classes.Weighment.Tare t = new VibrantLib.Classes.Weighment.Tare();
        VibrantLib.Classes.Weighment.Gross Tgros = new VibrantLib.Classes.Weighment.Gross();
        VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.Weighment.TruckTGT tgt = new VibrantLib.Classes.Weighment.TruckTGT();
        VibrantLib.Classes.AssignCardNumber ACCardSt = new VibrantLib.Classes.AssignCardNumber();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        VibrantLib.Classes.Center cent = new Center();
        VibrantLib.Classes.Weighment.Token tok = new VibrantLib.Classes.Weighment.Token();
        VibrantLib.Classes.Transporter trans = new Transporter();
        DigitizerType digitizer = new DigitizerType();
        VibrantLib.Classes.Truck truck = new Truck();
        VibrantLib.Classes.Cane cane = new Cane();
        VibrantLib.Classes.Weighment.PurGross Gross = new VibrantLib.Classes.Weighment.PurGross();
        SerialPort port = new SerialPort();
        SerialPort Port1 = new SerialPort();
        SerialPort TraficLightPort = new SerialPort();
        VibrantLib.Classes.Weighment.PurTokenCaneWt Token1 = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        Speaker speaker = new Speaker();
        SoundPlayer playingplayer = null;
        SmartCard smCard = new SmartCard();
        Uri Cam1; Uri Cam2; VibrantLib.Server.Command cmd = null;
        System.IO.StreamReader fileToPrint;
        System.Drawing.Font printFont;        
        #endregion

        #region Variable Creation
        bool soundplaying = false;
        bool GreenBtnPrassed = false;
        bool Wtvalue = false; string CounterNo = "";
        public bool card = false;
        string CardNo = "";
        int soundlavel = 0; string MinTare = "", MaxTare = "", MinNet = "0";
        string MinSUPWT = ""; string STSUPWT = "";
        string SH_SUPWT = "0.00"; string EXC_SUPWT = "0.00";
        string btn = "0";
        int CameraMode = 0;
        public string s = ""; int a = 0;
        string FImagName = " ", BImagName = " ";
        int timer1willstart = 1;
        string GroFimage = "";
        string GroBImage = "";
        int CountSWt = 0; string PWt = "0"; decimal joona = 0; decimal NetWt = 0; decimal TareWt = 0;
        string Clerk = ""; DateTime DisDate; string DriverName = ""; string CaneCateg = ""; string BorderCode = ""; string PlotNill = ""; string DispTime = ""; string CaneType = ""; string TokTokenNo = ""; DateTime TokDatetime; string TokShift = ""; string TokCrby = ""; string TokKantaNo = ""; string TokImagName = ""; string TokCounterNo = ""; DateTime GroDatetime; string GroShift = ""; string GroCrby = ""; string GroCounterNo = ""; string GroFImagName = ""; string GroBImagName = "";
        string Loder = ""; DateTime ArrivalDate; string ArrivalTime = ""; double BDCDRate = 0;
        public static string _CardNo = "";
        public static int TokenJoonaFlag = 0;
        public static int CentreJoonaFlag = 0;
        public static double STANDARD_TARE_WEIGHT = 0;
        public static double TPRATE = 0;
        int Retry = 0;
        public static bool IsAuditLog = true;
        public static bool IsProceedPress = false;
        public static bool IsTRUCKCOMPL = false;
        public static string TruckNoVoice = "";
        public static bool ReadWeightflg = false;
        int LastWeigtReadTime = 0;
        public static int _PButtonClick = 0;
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

        #region Main Code
        private void TareWeighment_Load(object sender, EventArgs e)
        {
            if (GWControl.KANTA_COUNTERNO <= 0)
            {
                MessageBox.Show("COUNTER NO NOT SET");
                this.BeginInvoke(new MethodInvoker(Close));
                return;
            }
            lblPort.Text = "WEIGHTPORT:" + GWControl.KANTA_WEIGHTPORTNAME.ToString() + "BUTTONPORT:" + GWControl.KANTA_BUTTONPORTNAME.ToString() + "   LPT:" + GWControl.KANTA_LPTCENTRE.ToString() + "   TLPORT:" + GWControl.KANTA_TRAFFICLIGHT_PORT.ToString();
            string Mess = "";
            try
            {
                if (GWControl.KANTA_XP_SYSTEM == 1)
                {
                    System.IO.File.WriteAllText("vibclose.txt", "ok");
                }
                if (GWControl.KANTA_PROCEED_BTN == 1)
                {
                    button1.Enabled = true;
                }
                else
                {
                    button1.Enabled = false;
                }
                san_form1.start();
                Wtvalue = true;
                IsProceedPress = false;
                IsTRUCKCOMPL = false;
                if (GWControl.DIGITIZER_ONLINE != 2 || GWControl.KANTA_DIGITIZER_OFFLINE == 0)
                {
                    txtMweight.Visible = false;
                }
                if (card)
                {
                    groupBox1.Enabled = true;
                    panel2.Visible = false;
                }
                else
                {
                    groupBox1.Enabled = false;
                    panel2.Visible = true;
                }

                if (GWControl.KANTA_COUNTERNO != 0)
                {
                    txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
                    if (GWControl.KANTA_CTARE != 1)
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
                if (GWControl.KANTA_LPTCENTRE != "")
                {
                    VibrantLib.print.Printtolpt.LPT1 = GWControl.KANTA_LPTCENTRE.Trim().ToString();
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
                    Port1.PortName = GWControl.KANTA_BUTTONPORTNAME.Trim().ToString();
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
        private void btnSave_Click(object sender, EventArgs e)
        {
        #region Local
        //if (txtTareWt.Text.Trim() != "0" && txtTareWt.Text.Trim() != "")
        //{
        //    try
        //    {
        //        if (validate())
        //        {
        //        tokennew:
        //            if (txtTareSlipNo.Text.Trim() != "")
        //            {
        //                string GatePassNo = t.CheckValidTareSlipNO(txtTareSlipNo.Text.Trim());
        //                if (GatePassNo != "" && GatePassNo != null)
        //                {
        //                    //MessageBox.Show("This Tare Slip No Exist");
        //                    txtTareSlipNo.Text = "";
        //                    txtTareSlipNo.Focus();
        //                    return;
        //                }
        //            }
        //            else
        //            {
        //                FImagName = txtChalanNo.Text + "-" + mtbDate.Value.ToString("yyyyMMdd_HHmmss") + "TTF.bmp";
        //                BImagName = txtChalanNo.Text + "-" + mtbDate.Value.ToString("yyyyMMdd_HHmmss") + "TTB.bmp";
        //                string max = tgt.GetMaxTareNo();
        //                if (max == null || max == "")
        //                {
        //                    int tok = 0;
        //                    txtTareSlipNo.Text = season.GetTareSlipNo();
        //                    if (txtTareSlipNo.Text == "")
        //                    {
        //                        txtTareSlipNo.Text = "1";
        //                    }
        //                    else
        //                    {
        //                        tok = Convert.ToInt32(txtTareSlipNo.Text);
        //                        tok++;
        //                        txtTareSlipNo.Text = tok.ToString();
        //                    }
        //                }
        //                else
        //                {
        //                    int a = 0;
        //                    a = Convert.ToInt32(max);
        //                    a++;
        //                    txtTareSlipNo.Text = a.ToString();
        //                }
        //                if (!axVLCPlugin21.playlist.isPlaying || !axVLCPlugin22.playlist.isPlaying)
        //                {
        //                    speaker.Speak(@"WAV\contact to IT to repair camera.wav");
        //                    return;
        //                }
        //                if (Convert.ToDecimal(txtTareWt.Text.Trim()) >= Convert.ToDecimal(txtGrassWeight.Text.Trim()))
        //                {
        //                    speaker.Speak(@"WAV\over weight.wav");
        //                    soundlavel = 0;
        //                    return;
        //                }
        //                else if (Convert.ToDecimal(MinTare) > Convert.ToDecimal(txtTareWt.Text.Trim()))
        //                {
        //                    speaker.Speak(@"WAV\less weight.wav");
        //                    soundlavel = 0;
        //                    return;
        //                }
        //            }
        //        //using (SqlTransaction trans = Constr.TransCon.BeginTransaction())
        //        //{
        //        //    try
        //        //    {
        //        CopyImageToServer:
        //            cmd.SaveToPictures(axVLCPlugin21, FImagName);
        //            string msg = "";
        //            if (!cmd.CopyImageToServer(FImagName,out msg))
        //            {
        //                MessageBox.Show("Can't copy image to server try agin");
        //                goto CopyImageToServer;
        //            }
        //            cmd.SaveToPictures(axVLCPlugin22, BImagName);
        //            if (cmd.CopyImageToServer(BImagName, out msg))
        //            {
        //                t.Start(txtShift.Text.Trim(), mtbDate.Value, txtGatePassNO.Text.Trim(), txtTruckNo.Text.Trim(), txtChalanNo.Text.Trim(), txtCenterCode.Text.Trim(), cmbNillTrip.SelectedIndex.ToString(), txtTransCode.Text.Trim(), txtCenterBalance.Text.Trim(), txtGrassWeight.Text.Trim(), txtJoonaWeight.Text.Trim(), txtBillaNo.Text.Trim(), txtNetWeight.Text.Trim(), txtTareWt.Text.Trim(), txtTareSlipNo.Text, Clerk, DisDate, DriverName, CaneCateg, BorderCode, PlotNill, DispTime, CaneType, TokTokenNo, TokDatetime, TokShift, TokCrby, TokKantaNo, TokImagName, TokCounterNo, GroDatetime, GroShift, GroCrby, GroCounterNo, GroFImagName, GroBImagName, SH_SUPWT, EXC_SUPWT, CardNo, CounterNo, FImagName, BImagName, Loder, ArrivalDate, ArrivalTime, BDCDRate.ToString());
        //                if (t.insert())
        //                {

        //                    tgt.Start(txtChalanNo.Text.Trim(), "Tare", txtTareSlipNo.Text.Trim());
        //                    if (tgt.insert())
        //                    {
        //                        if (!ACCardSt.updateCardStatus(CardNo, "0"))
        //                            throw new Exception("Card Status Not UPdated");
        //                        if (!Tgros.deleteGross(txtGatePassNO.Text.Trim()))
        //                            throw new Exception("Gross Delete Feild");
        //                        speaker.Speak(@"WAV\weigh done.wav");
        //                        CardNo = "";
        //                        // PrintTokenNo();
        //                        string time = season.GetTruckTareTime();
        //                        if (time == null || time == "")
        //                        {
        //                        }
        //                        else if (time != "0" && time != "0.00")
        //                        {
        //                            Thread.Sleep(TimeSpan.FromMinutes(Convert.ToDouble(time)));
        //                        }
        //                        if (Convert.ToInt32(s) != 0)
        //                        {
        //                            groupBox1.Enabled = false;
        //                            panel2.Visible = true;
        //                            Wtvalue = true;
        //                            if (!timer1.Enabled)
        //                            {
        //                                timer1.Start();
        //                                timer1willstart = 1;
        //                            }
        //                        }
        //                        AllReset();
        //                        GreenBtnPrassed = false;
        //                        txtGatePassNO.Text = "";
        //                        txtGatePassNO.Focus();
        //                    }
        //                    else
        //                    {
        //                        throw new Exception("TGT Insert Feild");
        //                    }
        //                    //trans.Commit();
        //                }
        //                else
        //                {
        //                    if (((SqlException)t.dataException).Number == 2627)
        //                    {
        //                        goto tokennew;
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                MessageBox.Show("Can't copy image to server try agin");
        //                goto CopyImageToServer;
        //            }
        //            //    }
        //            //    catch (Exception ex)
        //            //    {
        //            //        trans.Rollback();
        //            //    }
        //            //}
        //        }
        //    }
        //    catch
        //    {
        //        speaker.Speak(@"WAV\weight no done.wav");

        //    }
        //}
        //else
        //{

        //}
        #endregion
        RetryInsert:
            try
            {
                if (txtTareWt.Text.Trim() != "0" && txtTareWt.Text.Trim() != "")
                {
                    IsProceedPress = true;
                    if (validate())
                    {
                        lblError.Text = "";
                        string SMPAmount = "0", AddiAmt = "0", BAmt = "0";

                        if (!(GWControl.DIGITIZER_ONLINE == 2 && GWControl.KANTA_DIGITIZER_OFFLINE == 1))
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

                        string TWtWQ = txtTareWt.Text.Substring(0, txtTareWt.Text.IndexOf('.'));
                        if (TWtWQ.Length > 3)
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "WEIGHT NOT MORE THAN 999 QUINTAL ";
                            speaker.Speak(@"WAV\over weight.wav");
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
                        if (GWControl.CENTRE_TARE_MODE_WEBRIDGE_VALIDATE == 1)
                        {
                            if (!new PurTokenCaneWt().CheckModeforCounter(GWControl.KANTA_COUNTERNO, txtModeOfSupp.Text, ""))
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
                        if (GWControl.CENTRE_GROSS_TO_TARE_TIME_CHECK_IMPLEMENT > 0)
                        {
                            if (GWControl.CENTRE_GROSS_TO_TARE_TIME_CHECK_IMPLEMENT == 1)
                            {
                                if (GWControl.CheckAbnormalStatus("2", txtGatePassNO.Text.Trim(), "6"))
                                {
                                    lblError.ForeColor = Color.Red;
                                    speaker.Speak(@"WAV\EARLY-COMMING.wav");
                                    lblError.Text = "ALREADY TAG WITH  REASON(6)  \"MIN TIME GAP BETWEEN GROSS TARE TIME - RECEIPT\"";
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
                                if (GWControl.CheckAbnormalStatus("2", txtGatePassNO.Text.Trim(), "7"))
                                {
                                    lblError.ForeColor = Color.Red;
                                    speaker.Speak(@"WAV\LATE-COMMING.wav");
                                    lblError.Text = "ALREADY TAG WITH  REASON(7)  \"MAX TIME GAP BETWEEN GROSS TARE TIME - RECEIPT\"";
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
                            string DiffMin = "0"; int reason = 0;
                            if (!t.CheckValidDiffTokenToGr(GroDatetime, txtGatePassNO.Text, txtModeOfSupp.Text, txtCounterNo.Text, txtTruckNo.Text, txtCenterCode.Text, out DiffMin, out reason))
                            {
                                //int AllowToken = GWControl.SetData(254);
                                //if (AllowToken.ToString() != txtToken.Text.Trim())
                                if (!GWControl.CheckAbnormalAllow("2", txtGatePassNO.Text.Trim(), reason.ToString()))
                                {
                                    lblError.ForeColor = Color.Red;
                                    //lblError.Text = "YOUR GROSS TO TARE TIME IS " + DiffMin + " IT SHOULD BE BETWEEN " + GWControl.CENTRE_GROSS_TO_TARE_TIME_MINIMUM_MINUTS + " TO " + GWControl.CENTRE_GROSS_TO_TARE_TIME_MAXIMUM_MINUTS;                                    
                                    if (reason == 6)
                                    {
                                        speaker.Speak(@"WAV\EARLY-COMMING.wav");
                                        lblError.Text = "ABNORMALLY COMING EARLY FOR TARE";
                                    }
                                    else
                                    {
                                        speaker.Speak(@"WAV\LATE-COMMING.wav");
                                        lblError.Text = "ABNORMALLY COMING LATE FOR TARE";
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
                        if (Convert.ToDecimal(txtTareWt.Text.Trim()) >= Convert.ToDecimal(txtGrossWT.Text.Trim()))
                        {
                            speaker.Speak(@"WAV\TARE_GREATER_THAN_GROSS.wav");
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
                        if (GWControl.CENTRE_TARE_HADA_WEIGHT_CHECK_IMPLEMENT == 1)
                        {

                            if (GWControl.CheckAbnormalStatus("2", txtGatePassNO.Text.Trim(), "18"))
                            {
                                speaker.Speak(@"WAV\less weight.wav");
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALREADY TAG WITH  REASON(18)  \"MINIMUM TARE FOR -RECEIPT\"";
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
                            if (GWControl.CheckAbnormalStatus("2", txtGatePassNO.Text.Trim(), "19"))
                            {
                                speaker.Speak(@"WAV\over weight.wav");
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALREADY TAG WITH  REASON(19)  \"MAXIMUM TARE FOR -RECEIPT\"";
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
                            if (Convert.ToDecimal(MinTare) > Convert.ToDecimal(txtTareWt.Text.Trim()))
                            {
                                GWControl.InsertAbnormal("2", txtGatePassNO.Text.Trim(), "0", "99", txtTruckNo.Text.Trim(), txtCounterNo.Text, "3", "18", txtCenterCode.Text, "0", "Tare Weight:" + Convert.ToDecimal(txtTareWt.Text.Trim()).ToString() + " Min Tare Weight:" + MinTare);
                                //if (GWControl.SetData(256).ToString() != txtToken.Text.Trim())
                                if (GWControl.CheckAbnormalStatus("2", txtGatePassNO.Text.Trim(), "18"))
                                {
                                    speaker.Speak(@"WAV\less weight.wav");
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = "ALLOW MINIMUM WEIGHT  " + MinTare + " QUINTAL ";
                                    MinTare = GWControl.GetModeData(txtModeOfSupp.Text, 3).ToString();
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
                                GWControl.InsertAbnormal("2", txtGatePassNO.Text.Trim(), "0", "99", txtTruckNo.Text.Trim(), txtCounterNo.Text, "3", "19", txtCenterCode.Text, "0", "Tare Weight:" + Convert.ToDecimal(txtTareWt.Text.Trim()).ToString() + " MAX Tare Weight:" + MaxTare);
                                // if (GWControl.SetData(257).ToString() != txtToken.Text.Trim())
                                if (GWControl.CheckAbnormalStatus("2", txtGatePassNO.Text.Trim(), "19"))
                                {
                                    speaker.Speak(@"WAV\over weight.wav");
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = "ALLOW MAXIMUM WEIGHT  " + MaxTare + " QUINTAL ";
                                    MaxTare = GWControl.GetModeData(txtModeOfSupp.Text, 4).ToString();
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
                        if (GWControl.CENTRE_STANDARD_TARE_WEIGHT_IMPLEMENT == 1)
                        {
                            if (GWControl.CheckAbnormalStatus("2", txtGatePassNO.Text.Trim(), "2"))
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALREADY TAG WITH  REASON (2) \" STANDARED CENTRE TRUCK TARE WEIGHT DIFFERENCE\"";
                                speaker.Speak(@"WAV\STD-WT.wav");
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
                            if (STANDARD_TARE_WEIGHT > 0)
                            {
                                string Wt = GWControl.CENTRE_STANDARD_TARE_WEIGHT_IN_KG.ToString();
                                Double diff = ((Convert.ToDouble(txtTareWt.Text) * 100) - (STANDARD_TARE_WEIGHT * 100));
                                Double DWT = Convert.ToDouble(Wt);
                                if (diff > DWT || (diff + DWT) < 0)
                                {
                                    GWControl.InsertAbnormal("2", txtGatePassNO.Text.Trim(), "0", "99", txtTruckNo.Text.Trim(), txtCounterNo.Text, "3", "2", txtCenterCode.Text, "0", "Truck Tare:" + txtTareWt.Text + " Std.Tare:" + STANDARD_TARE_WEIGHT + "Wt.Diff(KG):" + diff + " PRM(KG):" + Wt);
                                    //if (txtTokenNo.Text.Trim() != GWControl.SetData(262).ToString())
                                    if (!GWControl.CheckAbnormalAllow("2", txtGatePassNO.Text.Trim(), "2"))
                                    {
                                        speaker.Speak(@"WAV\STD-WT.wav");
                                        lblError.ForeColor = Color.Red;
                                        //lblError.Text = "S.TARE WEIGHT ALLOW +-" + DWT + " S.TARE WEIGHT " + STANDARD_TARE_WEIGHT + " AND DIFF IS " + Math.Round(diff, 2).ToString() + " KG";
                                        lblError.Text = "ABNORMAL WEIGHT OF TRUCK FROM STANDARD TARE WEIGHT";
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
                        }

                        MinNet = GWControl.GetModeData(txtModeOfSupp.Text, 5).ToString();
                        if (Convert.ToDecimal(txtNetWeight.Text.Trim()) < Convert.ToDecimal(MinNet))
                        {
                            speaker.Speak(@"WAV\NET_LESS_THAN_LIMIT.wav");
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
                        #endregion

                        #region Image Save
                        FImagName = " "; BImagName = " ";
                        string WriteStr = txtChalanNo.Text + "/" + (twt * 100).ToString("0");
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
                                    FImagName = txtChalanNo.Text + "-" + mtbDate.Value.ToString("yyyyMMdd_HHmmss") + "TF.bmp";
                                    string msgerror = "";
                                    cmd.SaveToPictures(axVLCPlugin21, FImagName, out msgerror, WriteStr);
                                    if (msgerror.Length == 0)
                                    {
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
                                    BImagName = txtChalanNo.Text + "-" + mtbDate.Value.ToString("yyyyMMdd_HHmmss") + "TB.bmp";
                                    string msgerror = "";
                                    cmd.SaveToPictures(axVLCPlugin22, BImagName, out msgerror, WriteStr);
                                    if (msgerror.Length == 0)
                                    {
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
                        #endregion

                        DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
                        mtbDate.Value = CDate;
                        txtShift.Text = GWControl.GetShift(CDate).ToString();
                        if (CDate.TimeOfDay >= GWControl.CheDateTime)
                        {
                            mtbDate.Value = CDate;
                        }
                        else
                        {
                            CDate = CDate.AddDays(-1);
                            mtbDate.Value = CDate;
                        }
                        string TRTIME = mtbDate.Value.ToString("HHmm");
                        string D_TRTIME = mtbDate.Value.ToString("HH:mm");

                        #region Last
                        string s = tok.CheckChallanValidForTare(txtChalanNo.Text.Trim());
                        if (s != null && s != "")
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "CHALLAN ALREADY DONE " + s.ToUpper();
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
                        #endregion

                        string Result = t.InsertTare(txtChalanNo.Text.Trim(), txtShift.Text.Trim(), txtCounterNo.Text.Trim(), mtbDate.Value, TRTIME, txtGatePassNO.Text.Trim(), txtGrossWT.Text.Trim(), txtTareWt.Text.Trim(), txtJoona.Text.Trim(),
                        txtNetWeight.Text.Trim(), FImagName, BImagName, GWControl.CENTRE_EXIT_COUNTER_IMPLEMENT.ToString(), Constr.currentuser, _CardNo, STANDARD_TARE_WEIGHT.ToString(), txtTruckNo.Text, TPRATE.ToString(),0);
                        if (Result.Length > 0)
                        {
                            int temp;
                            if (!int.TryParse(Result, out temp))
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ERROR:" + Result.ToString();
                                return;
                            }
                            txtGrossSlipF.Text = Result;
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

                            if (GWControl.CENTRE_PRINT_ON_TARE == 1)
                            {
                                string Query = "SELECT * FROM VIEW_TRUCK_PRINT where t_gatepass=" + Result;
                                DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                                if (PurchyData != null && PurchyData.Rows.Count == 0)
                                {
                                    MessageBox.Show("Data Not Found");
                                    return;
                                }
                                GWControl Ctrl = new GWControl();
                                Ctrl.GetPurchyData(6, PurchyData);
                            }
                            UpdateLastData();
                            DongaUpdate();
                            if (GWControl.AUDIT_LOG_IMPLEMENT == 1)
                            {
                                int txtnumber, Cardmode;
                                int.TryParse(txtGatePassNO.Text.Trim(), out txtnumber);
                                string mg = AssCardNo.GetCardModebyCardNumber(_CardNo);
                                int.TryParse(mg, out Cardmode);
                                decimal Qtls;
                                decimal.TryParse(txtTareWt.Text, out Qtls);
                                GWControl.InsertAUDIT_TXN(txtnumber.ToString(), "3", Qtls.ToString(), txtCounterNo.Text.Trim(), Constr.currentuser, _CardNo, Cardmode.ToString());
                                IsAuditLog = false;
                                //}
                            }
                            CardNo = "";
                            Retry = 0;
                            groupBox1.Enabled = false;
                            panel2.Visible = true;
                            Wtvalue = true;
                            card = false;
                            GreenBtnPrassed = false;
                            IsProceedPress = false;
                            IsTRUCKCOMPL = false;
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
                GWControl.ExceptionLog("========================CTare_FORM " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt") + "========================");
                GWControl.ExceptionLog(ex.ToString());
                MessageBox.Show(ex.ToString() + " Retry Times" + Retry);
            }
        }
        private void CardFirst()
        {
            #region OldCode

            //if (!soundplaying && !GreenBtnPrassed)
            //{
            //    try
            //    {
            //        if (!axVLCPlugin21.playlist.isPlaying || !axVLCPlugin22.playlist.isPlaying)
            //        {
            //            if (!axVLCPlugin21.playlist.isPlaying)
            //                streamPlayerControl1_StreamFailed();
            //            if (!axVLCPlugin22.playlist.isPlaying)
            //                streamPlayerControl2_StreamFailed();
            //            return;
            //        }
            //        else if (panl1.Visible == false)
            //        {
            //            panl1.Visible = true;
            //        }
            //        timer1.Stop();
            //        if (s != null && s != "")
            //        {
            //            if (GreenBtnPrassed)
            //            {
            //                return;
            //            }
            //            //txtTareWt.Text = s;
            //            if (PWt == s || Convert.ToInt32(PWt) + 5 >= Convert.ToInt32(s) || Convert.ToInt32(PWt) - 5 >= Convert.ToInt32(s))
            //            {
            //                CountSWt++;
            //            }
            //            else
            //            {
            //                CountSWt = 0;
            //                if (timer2.Enabled)
            //                {
            //                    timer2.Stop();
            //                    Port1.DiscardInBuffer();
            //                    Port1.DiscardOutBuffer();
            //                }
            //            }
            //            PWt = s;
            //            lblTAREWT.Text = s + "  KG";
            //            if (CountSWt > 30 && s != "0")
            //            {
            //                if (!card)
            //                {
            //                    //MessageBox.Show("कृप्या पलेटफारम खाली करे");
            //                    speaker.Speak(@"WAV\kripya kanta khali karen.wav");
            //                    return;
            //                }
            //                setallweight();
            //                //if ((!smCard.establishContext) && txtGatePassNO.Text == "")
            //                //{
            //                //    smCard.Ensure_CardReaderOpen();
            //                //}


            //                bool IsConnected = false;
            //                string _cardnumber = smCard.getCardNumber(out IsConnected);
            //                if (IsConnected && txtGatePassNO.Text.Length == 0)
            //                {
            //                    string cardnumber = _cardnumber;
            //                    if (CardNo != cardnumber)
            //                    {
            //                        CardNo = cardnumber;
            //                        txtGatePassNO.Text = "";
            //                        AllReset();
            //                        if (CardNo != null && CardNo != "")
            //                        {
            //                            //if (!Token1.CheckCardStatus(CardNo))
            //                            if (true)
            //                            {
            //                                string Tok = tok.checkCardValid(CardNo);
            //                                if (Tok != null && Tok != "")
            //                                {
            //                                    speaker.Speak(@"WAV\weight no done.wav");
            //                                    CardNo = "";
            //                                    //smCard.Close_CardReader();
            //                                    return;
            //                                }
            //                                string CNo = Tgros.CheckCardValid(CardNo);
            //                                if (CNo == null || CNo == "")
            //                                {
            //                                    speaker.Speak(@"WAV\CardAllRaedyWT.wav");
            //                                    CardNo = "";
            //                                    //smCard.Close_CardReader();
            //                                    return;
            //                                }
            //                                string CNo1 = t.CheckValidGatePassNo(CNo);
            //                                if (CNo1 != null && CNo1 != "")
            //                                {
            //                                    ///card allready weighted
            //                                    speaker.Speak(@"WAV\CardAllRaedyWT.wav");
            //                                    CardNo = "";
            //                                    //smCard.Close_CardReader();
            //                                    return;
            //                                }
            //                                else
            //                                {
            //                                    txtGatePassNO.Text = CNo;
            //                                    //smCard.Close_CardReader();
            //                                    //Wtvalue = false;
            //                                }
            //                            }
            //                            else
            //                            {
            //                                speaker.Speak(@"WAV\not issued card for weigh.wav");
            //                                CardNo = "";
            //                                //smCard.Close_CardReader();
            //                                return;
            //                            }
            //                        }
            //                        else
            //                        {
            //                            /// Card Card reader par rakhe
            //                            speaker.Speak(@"WAV\PUT TOKEN CARD FOR NEXT WEIGHMENT.wav");
            //                            //smCard.Close_CardReader();
            //                            return;
            //                        }
            //                    }
            //                    //smCard.Close_CardReader();
            //                }
            //                else if (IsConnected)
            //                {
            //                    //btnProceed.Enabled = false;
            //                    //smCard.Close_CardReader();
            //                    string cardnumber = _cardnumber;
            //                    if (CardNo == "" || cardnumber.Length == 0)
            //                    {
            //                        /// Card Card reader par rakhe
            //                        speaker.Speak(@"WAV\PUT TOKEN CARD FOR NEXT WEIGHMENT.wav");
            //                        return;
            //                    }
            //                }
            //                if (CountSWt > 31 && CardNo != null && CardNo != "")
            //                {
            //                    ///sound lavel => if weight will change then it will 0 and go inside the if 
            //                    ///otherwise bypass this if block
            //                    ///
            //                    string TWtQ, TWTQ1 = "", SPTW, SPTW2; string TwtK, ad, chkwt = "";
            //                    setallweight();
            //                    if (soundlavel < 1)
            //                    {
            //                        TWtQ = txtTareWt.Text.Substring(0, txtTareWt.Text.IndexOf('.'));
            //                        if (TWtQ.Length > 3)
            //                        {
            //                            speaker.Speak(@"WAV\over weight.wav");
            //                            return;
            //                        }
            //                        if (TWtQ.Length > 2)
            //                        {
            //                            chkwt = TWtQ;
            //                            TWtQ = txtTareWt.Text.Substring(0, 1);
            //                            TWTQ1 = txtTareWt.Text.Substring(1, (txtTareWt.Text.IndexOf('.')) - 1);
            //                        }
            //                        if (txtTareWt.Text.Contains("."))
            //                        {
            //                            ad = txtTareWt.Text.Substring(txtTareWt.Text.IndexOf('.') + 1);
            //                            if (ad.ToString().Length == 1)
            //                            {
            //                                TwtK = ad + "0" + ".wav";
            //                            }
            //                            else
            //                            {
            //                                TwtK = ad.Substring(0, 2) + ".wav";
            //                            }
            //                        }
            //                        else
            //                        {
            //                            TwtK = "0.wav";
            //                        }
            //                        if (chkwt.Length > 2 && Convert.ToInt32(TWTQ1) > 0)
            //                        {
            //                            SPTW = TWtQ + ".wav";
            //                            SPTW2 = TWTQ1 + ".wav";
            //                            speaker.Speak(@"WAV\tare weight is.wav", @"WAV\Common\" + SPTW, @"WAV\Hun100.wav", @"WAV\Common\" + SPTW2, @"WAV\kuntal.wav", @"WAV\Common\" + TwtK, @"WAV\kilo.wav");
            //                        }
            //                        else
            //                        {
            //                            if (chkwt.Length > 2)
            //                            {
            //                                SPTW = TWtQ + ".wav";
            //                                speaker.Speak(@"WAV\tare weight is.wav", @"WAV\Common\" + SPTW, @"WAV\Hun100.wav", @"WAV\kuntal.wav", @"WAV\Common\" + TwtK, @"WAV\kilo.wav");
            //                            }
            //                            else
            //                            {
            //                                SPTW = TWtQ + ".wav";
            //                                speaker.Speak(@"WAV\tare weight is.wav", @"WAV\Common\" + SPTW, @"WAV\kuntal.wav", @"WAV\Common\" + TwtK, @"WAV\kilo.wav");
            //                            }
            //                        }
            //                        soundlavel = 1;
            //                        return;
            //                    }
            //                    if (soundlavel < 2)
            //                    {
            //                        if (Convert.ToDecimal(txtTareWt.Text.Trim()) >= Convert.ToDecimal(txtGrossWT.Text.Trim()))
            //                        {
            //                            speaker.Speak(@"WAV\over weight.wav");
            //                            soundlavel = 0;
            //                            return;
            //                        }
            //                        else if (Convert.ToDecimal(MinTare) > Convert.ToDecimal(txtTareWt.Text.Trim()))
            //                        {
            //                            speaker.Speak(@"WAV\less weight.wav");
            //                            soundlavel = 0;
            //                            return;
            //                        }
            //                        TWtQ = txtNetWeight.Text.Substring(0, txtNetWeight.Text.IndexOf('.'));
            //                        if (TWtQ.Length > 2)
            //                        {
            //                            chkwt = TWtQ;
            //                            TWtQ = txtNetWeight.Text.Substring(0, 1);
            //                            TWTQ1 = txtNetWeight.Text.Substring(1, (txtNetWeight.Text.IndexOf('.')) - 1);
            //                        }
            //                        ad = txtNetWeight.Text.Substring(txtNetWeight.Text.IndexOf('.') + 1);
            //                        if (ad.ToString().Length == 1)
            //                        {
            //                            TwtK = ad + "0" + ".wav";
            //                        }
            //                        else
            //                        {
            //                            TwtK = ad.Substring(0, 2) + ".wav";
            //                        }
            //                        if (chkwt.Length > 2 && Convert.ToInt32(TWTQ1) > 0)
            //                        {
            //                            SPTW = TWtQ + ".wav";
            //                            SPTW2 = TWTQ1 + ".wav";
            //                            speaker.Speak(@"WAV\toal weight of cane.wav", @"WAV\Common\" + SPTW, @"WAV\Hun100.wav", @"WAV\Common\" + SPTW2, @"WAV\kuntal.wav", @"WAV\Common\" + TwtK, @"WAV\kilo.wav", @"WAV\HAI JO KEE.wav");
            //                        }
            //                        else
            //                        {
            //                            if (chkwt.Length > 2)
            //                            {
            //                                SPTW = TWtQ + ".wav";
            //                                speaker.Speak(@"WAV\toal weight of cane.wav", @"WAV\Common\" + SPTW, @"WAV\Hun100.wav", @"WAV\kuntal.wav", @"WAV\Common\" + TwtK, @"WAV\kilo.wav", @"WAV\HAI JO KEE.wav");
            //                            }
            //                            else
            //                            {
            //                                SPTW = TWtQ + ".wav";
            //                                speaker.Speak(@"WAV\toal weight of cane.wav", @"WAV\Common\" + SPTW, @"WAV\kuntal.wav", @"WAV\Common\" + TwtK, @"WAV\kilo.wav", @"WAV\HAI JO KEE.wav");
            //                            }
            //                        }
            //                        soundlavel = 2;
            //                        return;
            //                    }
            //                    if (!GreenBtnPrassed)
            //                    {
            //                        if (soundlavel < 3)
            //                        {
            //                            //if (Convert.ToDecimal(MinSUPWT) > Convert.ToDecimal(txtNetWeight.Text.Trim()))
            //                            //{
            //                            //    speaker.Speak(@"WAV\less weight.wav");
            //                            //    soundlavel = 1;
            //                            //    return;
            //                            //}
            //                            string Wt = season.GetTareWTDiff();
            //                            if (Wt == null || Wt == "")
            //                            {
            //                                Wt = "0";
            //                            }
            //                            string PrToken = t.GetLastTareWt(CounterNo);
            //                            if (PrToken != null && PrToken != "")
            //                            {
            //                                Double diff = (Convert.ToDouble(txtTareWt.Text) - Convert.ToDouble(PrToken)) * 100;
            //                                Double DWT = Convert.ToDouble(Wt);
            //                                if (diff >= DWT || (diff + DWT) <= 0)
            //                                {
            //                                }
            //                                else
            //                                {
            //                                    speaker.Speak(@"WAV\weightment done of this vehicle.wav");
            //                                    //AllReset();
            //                                    //txtGrossSlipNo.Text = "";
            //                                    //txtGrossSlipNo.Focus();
            //                                    return;
            //                                }
            //                            }
            //                            speaker.Speak(@"WAV\right weight.wav");
            //                            soundlavel++;
            //                            return;
            //                        }
            //                        //decimal a = Convert.ToDecimal(txtNetWeight.Text.Trim()) - Convert.ToDecimal(STSUPWT);
            //                        //if (a == 0)
            //                        //{
            //                        //    SH_SUPWT = "0.00";
            //                        //    EXC_SUPWT = "0.00";
            //                        //}
            //                        //else if (a > 0)
            //                        //{
            //                        //    EXC_SUPWT = a.ToString();
            //                        //    SH_SUPWT = "0.00";
            //                        //}
            //                        //else
            //                        //{
            //                        //    SH_SUPWT = Math.Abs(a).ToString();
            //                        //    EXC_SUPWT = "0.00";
            //                        //}
            //                        double b = Convert.ToDouble(txtTareWt.Text) * 100 - Convert.ToDouble(s);
            //                        b = Math.Abs(b);
            //                        if (!GreenBtnPrassed && b <= 5)
            //                        {
            //                            timer1willstart = 0;
            //                            timer2.Start();
            //                            //speaker.Speak(@"WAV\press green button for acceptance.wav");
            //                        }
            //                    }
            //                    ///timer 2 for check push button 
            //                    ///push button checking will stop when weight will change
            //                    ///
            //                    if (!timer2.Enabled)
            //                    {
            //                        timer2.Start();
            //                    }

            //                    //smCard = new clsSmartCardManager();
            //                    //smCard.Ensure_CardReaderOpen();
            //                    //if (smCard.GetCardHexaSno().Length > 0)
            //                    //{
            //                    //    if (CardNo == smCard.GetCardHexaSno().ToString())
            //                    //    {
            //                    //        btnProceed_Click(btnProceed, new EventArgs());
            //                    //    }
            //                    //    else
            //                    //    {
            //                    //        speaker.Speak(@"WAV\a_incorrect_card.wav");
            //                    //        smCard.Close_CardReader();
            //                    //        return;
            //                    //    }
            //                    //    smCard.Close_CardReader();
            //                    //}
            //                    //else if (smCard.g_isConnected)
            //                    //{
            //                    //    smCard.Close_CardReader();
            //                    //    speaker.Speak(@"WAV\a3_confirm.wav");
            //                    //    Port1.Write("0");
            //                    //    int da = Port1.ReadByte();
            //                    //    btn = da.ToString();
            //                    //    if (btn == "48")
            //                    //    {
            //                    //        btnProceed_Click(btnProceed, new EventArgs());
            //                    //    }
            //                    //}
            //                }
            //            }
            //            else
            //            {
            //                lblTAREWT.ForeColor = Color.Red;
            //                //btnProceed.Enabled = false;
            //                // sound lavel => if weight change during the process then set to 0 for speak weight agin after stable weight
            //                soundlavel = 0;
            //            }
            //            if (CountSWt > 20 && Convert.ToInt32(s) == 0 && Wtvalue == true)
            //            {
            //                groupBox1.Enabled = true;
            //                panel2.Visible = false;
            //                card = true;
            //                /// calling for next vahicel
            //                speaker.Speak(@"WAV\kripya apna vahan kante pr chadyen.wav");
            //            }
            //            //PWt = s;
            //            //lblTAREWT.Text = s + "  KG";
            //        }
            //        else
            //        {
            //            lblTAREWT.ForeColor = Color.Red;
            //            txtTareWt.Text = "0";
            //            lblTAREWT.Text = "0" + "  KG";
            //        }
            //    }
            //    catch (Exception ex)
            //    {

            //    }
            //    finally
            //    {
            //        if (timer1willstart == 1)
            //        {
            //            timer1.Start();
            //        }
            //    }
            //}

            #endregion

            _PButtonClick = 0;

            #region timer code
            if (!soundplaying && !GreenBtnPrassed)
            {
                try
                {
                    timer1.Stop();
                    RED_LIGHT_ON = 1;
                    lblError.Text = "";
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
                    else if (panel1.Visible == false)
                    {
                        panel1.Visible = true;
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
                        txtJoona.Text = "0";
                        txtNetWeight.Text = "0";
                        return;
                    }
                    else
                    {
                        TempS = s;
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
                            int.TryParse(txtGatePassNO.Text.Trim(), out txtnumber);
                            if (wkg >= GWControl.AUDIT_MINIMUM_WEIGHT_IN_KG)
                            {
                                //Qtls = Convert.ToInt32(Math.Round(Convert.ToDecimal(wkg / 100), 0));
                                decimal Qtls = (decimal)wkg / 100;
                                GWControl.InsertAUDIT_TXN(txtnumber.ToString(), "3", Qtls.ToString(), txtCounterNo.Text.Trim(), Constr.currentuser, "0", "0");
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
                        if (IsConnected && txtGatePassNO.Text.Length == 0)
                        {
                            string cardnumber = _cardnumber;
                            if (cardnumber.Length > 1)
                            {
                                CardNo = cardnumber;
                                txtGatePassNO.Text = "";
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
                                        DisposeForm();
                                        PurchaseTareCaneWeighment frm = new PurchaseTareCaneWeighment();
                                        frm.card = true;
                                        ((frmMain)this.MdiParent).CloseAndOpenform(frm, ((frmMain)this.MdiParent).purchaseTareToolStripMenuItem);
                                        timer1willstart = 0;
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
                                        //port.Close();
                                        //Port1.Close();
                                        //if (playingplayer != null)
                                        //    playingplayer.Stop();
                                        //if (timer1.Enabled)
                                        //{
                                        //    timer1.Stop();
                                        //}
                                        //if (timer2.Enabled)
                                        //{
                                        //    timer2.Stop();
                                        //}
                                        //timer1willstart = 0;
                                        //TareWeighment frm = new TareWeighment();
                                        //frm.card = true;
                                        //((frmMain)this.MdiParent).CloseAndOpenform(frm, ((frmMain)this.MdiParent).centreTareToolStripMenuItem);
                                        //this.Close();
                                        //return;
                                    }
                                    else if (_CardStatus == 6)//Card Centre Truck Tare Done
                                    {
                                        //OPEN CENTRE TRUCK EXIT COUNTER
                                    }
                                    #endregion
                                    string Tok = tok.checkCardValid(_CardNo);
                                    if (Tok != null && Tok != "")
                                    {
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "THIS CARD ALREADY FOUND IN TOKEN";
                                        speaker.Speak(@"WAV\weight no done.wav");
                                        CardNo = "";
                                        return;
                                    }
                                    string CNo = Tgros.CheckGrossSlipNoValid(_CardNo);
                                    if (CNo == null || CNo == "")
                                    {
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "THIS CARD NOT FOUND IN GROSS";
                                        speaker.Speak(@"WAV\CardAllRaedyWT.wav");
                                        CardNo = "";
                                        return;
                                    }
                                    txtGatePassNO.Text = CNo;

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
                                txtGatePassNO.Text = "";
                                soundlavel = 0;
                                return;
                            }
                        }
                        if (CountSWt > 31 && CardNo != null && CardNo != "")
                        {
                            string TWtQ, TWTQ1 = "", SPTW, SPTW2; string TwtK, ad, chkwt = "";
                            setallweight(TempS);
                            if (!IsTRUCKCOMPL)
                            {
                                int val;
                                if (TruckNoVoice.Length == 4 && int.TryParse(TruckNoVoice, out val))
                                {
                                    string Sounar = @"WAV\VECHILE-NUMBER.wav";
                                    foreach (char item in TruckNoVoice.ToCharArray())
                                    {
                                        Sounar += @",WAV\Common\" + item + ".wav";
                                    }
                                    speaker.Speak(Sounar.Split(','));
                                    IsTRUCKCOMPL = true;
                                    soundlavel = 0;
                                    timer1.Interval = 3000;
                                    return;
                                }
                            }
                            if (soundlavel < 1)
                            {
                                #region Validation                                
                                if (GWControl.CENTRE_TARE_MODE_WEBRIDGE_VALIDATE == 1)
                                {
                                    if (!new PurTokenCaneWt().CheckModeforCounter(GWControl.KANTA_COUNTERNO, txtModeOfSupp.Text, ""))
                                    {
                                        speaker.Speak(@"WAV\wb_validate.wav");
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "Invalid Counter{" + GWControl.KANTA_COUNTERNO + "} For This Mode{" + txtModeOfSupp.Text + "}";
                                        soundlavel = 0;
                                        timer1.Interval = 2000;
                                        return;
                                    }
                                }
                                if (IsProceedPress)
                                {
                                    string TWtWQ = txtTareWt.Text.Substring(0, txtTareWt.Text.IndexOf('.'));
                                    if (TWtWQ.Length > 3)
                                    {
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "WEIGHT NOT MORE THAN 999 QUINTAL ";
                                        speaker.Speak(@"WAV\over weight.wav");
                                        soundlavel = 0;
                                        timer1.Interval = 2000;
                                        return;
                                    }
                                    if (GWControl.CENTRE_GROSS_TO_TARE_TIME_CHECK_IMPLEMENT > 0)
                                    {
                                        if (GWControl.CENTRE_GROSS_TO_TARE_TIME_CHECK_IMPLEMENT == 1)
                                        {
                                            if (GWControl.CheckAbnormalStatus("2", txtGatePassNO.Text.Trim(), "6"))
                                            {
                                                lblError.ForeColor = Color.Red;
                                                speaker.Speak(@"WAV\EARLY-COMMING.wav");
                                                lblError.Text = "ALREADY TAG WITH  REASON(6)  \"MIN TIME GAP BETWEEN GROSS TARE TIME - RECEIPT\"";
                                                soundlavel = 0;
                                                timer1.Interval = 2000;
                                                return;
                                            }
                                            if (GWControl.CheckAbnormalStatus("2", txtGatePassNO.Text.Trim(), "7"))
                                            {
                                                lblError.ForeColor = Color.Red;
                                                speaker.Speak(@"WAV\LATE-COMMING.wav");
                                                lblError.Text = "ALREADY TAG WITH  REASON(7)  \"MAX TIME GAP BETWEEN GROSS TARE TIME - RECEIPT\"";
                                                soundlavel = 0;
                                                timer1.Interval = 2000;
                                                return;
                                            }
                                        }
                                        string DiffMin = "0"; int reason = 0;
                                        if (!t.CheckValidDiffTokenToGr(GroDatetime, txtGatePassNO.Text, txtModeOfSupp.Text, txtCounterNo.Text, txtTruckNo.Text, txtCenterCode.Text, out DiffMin, out reason))
                                        {
                                            //int AllowToken = GWControl.SetData(254);
                                            //if (AllowToken.ToString() != txtToken.Text.Trim())
                                            if (!GWControl.CheckAbnormalAllow("2", txtGatePassNO.Text.Trim(), reason.ToString()))
                                            {
                                                lblError.ForeColor = Color.Red;
                                                //lblError.Text = "YOUR GROSS TO TARE TIME IS " + DiffMin + " IT SHOULD BE BETWEEN " + GWControl.CENTRE_GROSS_TO_TARE_TIME_MINIMUM_MINUTS + " TO " + GWControl.CENTRE_GROSS_TO_TARE_TIME_MAXIMUM_MINUTS;                                                
                                                if (reason == 6)
                                                {
                                                    speaker.Speak(@"WAV\EARLY-COMMING.wav");
                                                    lblError.Text = "ABNORMALLY COMING EARLY FOR TARE";
                                                }
                                                else
                                                {
                                                    speaker.Speak(@"WAV\LATE-COMMING.wav");
                                                    lblError.Text = "ABNORMALLY COMING LATE FOR TARE";
                                                }

                                                soundlavel = 0;
                                                timer1.Interval = 2000;
                                                return;
                                            }
                                        }
                                    }
                                    if (Convert.ToDecimal(txtTareWt.Text.Trim()) >= Convert.ToDecimal(txtGrossWT.Text.Trim()))
                                    {
                                        speaker.Speak(@"WAV\TARE_GREATER_THAN_GROSS.wav");
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "TARE WEIGHT GREATER THAN GROSS WEIGHT ";
                                        soundlavel = 0;
                                        timer1.Interval = 2000;
                                        return;
                                    }
                                    if (GWControl.CENTRE_TARE_HADA_WEIGHT_CHECK_IMPLEMENT == 1)
                                    {

                                        if (GWControl.CheckAbnormalStatus("2", txtGatePassNO.Text.Trim(), "18"))
                                        {
                                            speaker.Speak(@"WAV\less weight.wav");
                                            lblError.ForeColor = Color.Red;
                                            lblError.Text = "ALREADY TAG WITH  REASON(18)  \"MINIMUM TARE FOR -RECEIPT\"";
                                            soundlavel = 0;
                                            timer1.Interval = 2000;
                                            return;
                                        }
                                        if (GWControl.CheckAbnormalStatus("2", txtGatePassNO.Text.Trim(), "19"))
                                        {
                                            speaker.Speak(@"WAV\over weight.wav");
                                            lblError.ForeColor = Color.Red;
                                            lblError.Text = "ALREADY TAG WITH  REASON(19)  \"MAXIMUM TARE FOR -RECEIPT\"";
                                            soundlavel = 0;
                                            timer1.Interval = 2000;
                                            return;
                                        }
                                        if (Convert.ToDecimal(MinTare) > Convert.ToDecimal(txtTareWt.Text.Trim()))
                                        {
                                            GWControl.InsertAbnormal("2", txtGatePassNO.Text.Trim(), "0", "99", txtTruckNo.Text.Trim(), txtCounterNo.Text, "3", "18", txtCenterCode.Text, "0", "Tare Weight:" + Convert.ToDecimal(txtTareWt.Text.Trim()).ToString() + " Min Tare Weight:" + MinTare);
                                            //if (GWControl.SetData(256).ToString() != txtToken.Text.Trim())
                                            if (GWControl.CheckAbnormalStatus("2", txtGatePassNO.Text.Trim(), "18"))
                                            {
                                                speaker.Speak(@"WAV\less weight.wav");
                                                lblError.ForeColor = Color.Red;
                                                lblError.Text = "ALLOW MINIMUM WEIGHT  " + MinTare + " QUINTAL ";
                                                MinTare = GWControl.GetModeData(txtModeOfSupp.Text, 3).ToString();
                                                soundlavel = 0;
                                                timer1.Interval = 2000;
                                                return;
                                            }
                                        }
                                        if (Convert.ToDecimal(txtTareWt.Text.Trim()) > Convert.ToDecimal(MaxTare))
                                        {
                                            GWControl.InsertAbnormal("2", txtGatePassNO.Text.Trim(), "0", "99", txtTruckNo.Text.Trim(), txtCounterNo.Text, "3", "19", txtCenterCode.Text, "0", "Tare Weight:" + Convert.ToDecimal(txtTareWt.Text.Trim()).ToString() + " MAX Tare Weight:" + MaxTare);
                                            // if (GWControl.SetData(257).ToString() != txtToken.Text.Trim())
                                            if (GWControl.CheckAbnormalStatus("2", txtGatePassNO.Text.Trim(), "19"))
                                            {
                                                speaker.Speak(@"WAV\over weight.wav");
                                                lblError.ForeColor = Color.Red;
                                                lblError.Text = "ALLOW MAXIMUM WEIGHT  " + MaxTare + " QUINTAL ";
                                                MaxTare = GWControl.GetModeData(txtModeOfSupp.Text, 4).ToString();
                                                soundlavel = 0;
                                                timer1.Interval = 2000;
                                                return;
                                            }
                                        }

                                    }
                                    if (GWControl.CENTRE_STANDARD_TARE_WEIGHT_IMPLEMENT == 1)
                                    {
                                        if (GWControl.CheckAbnormalStatus("2", txtGatePassNO.Text.Trim(), "2"))
                                        {
                                            lblError.ForeColor = Color.Red;
                                            lblError.Text = "ALREADY TAG WITH  REASON (2) \" STANDARED CENTRE TRUCK TARE WEIGHT DIFFERENCE\"";
                                            speaker.Speak(@"WAV\STD-WT.wav");
                                            soundlavel = 0;
                                            timer1.Interval = 2000;
                                            return;
                                        }
                                        if (STANDARD_TARE_WEIGHT > 0)
                                        {
                                            string Wt = GWControl.CENTRE_STANDARD_TARE_WEIGHT_IN_KG.ToString();
                                            Double diff = ((Convert.ToDouble(txtTareWt.Text) * 100) - (STANDARD_TARE_WEIGHT * 100));
                                            Double DWT = Convert.ToDouble(Wt);
                                            if (diff > DWT || (diff + DWT) < 0)
                                            {
                                                GWControl.InsertAbnormal("2", txtGatePassNO.Text.Trim(), "0", "99", txtTruckNo.Text.Trim(), txtCounterNo.Text, "3", "2", txtCenterCode.Text, "0", "Truck Tare:" + txtTareWt.Text + " Std.Tare:" + STANDARD_TARE_WEIGHT + "Wt.Diff(KG):" + diff + " PRM(KG):" + Wt);
                                                //if (txtTokenNo.Text.Trim() != GWControl.SetData(262).ToString())
                                                if (!GWControl.CheckAbnormalAllow("2", txtGatePassNO.Text.Trim(), "2"))
                                                {
                                                    speaker.Speak(@"WAV\STD-WT.wav");
                                                    lblError.ForeColor = Color.Red;
                                                    //lblError.Text = "S.TARE WEIGHT ALLOW +-" + DWT + " S.TARE WEIGHT " + STANDARD_TARE_WEIGHT + " AND DIFF IS " + Math.Round(diff, 2).ToString() + " KG";
                                                    lblError.Text = "ABNORMAL WEIGHT OF TRUCK FROM STANDARD TARE WEIGHT";
                                                    soundlavel = 0;
                                                    timer1.Interval = 2000;
                                                    return;
                                                }
                                            }
                                        }
                                    }

                                    MinNet = GWControl.GetModeData(txtModeOfSupp.Text, 5).ToString();
                                    if (Convert.ToDecimal(txtNetWeight.Text.Trim()) < Convert.ToDecimal(MinNet))
                                    {
                                        speaker.Speak(@"WAV\NET_LESS_THAN_LIMIT.wav");
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "NET WEIGHT LESS THAN LIMIT ";
                                        soundlavel = 0;
                                        timer1.Interval = 2000;
                                        return;
                                    }


                                }
                                #endregion
                                soundlavel = 1;
                                return;
                            }
                            if (soundlavel < 2)
                            {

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
                                    soundlavel++;
                                    return;
                                }
                                if (string.IsNullOrEmpty(s) || (!Double.TryParse(s, out TDouble)))
                                {
                                    //soundlavel = 0;
                                    //lblError.ForeColor = Color.Red;
                                    //lblError.Text = "Weight Not Found IN S 2";
                                    //timer1.Interval = 1000;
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
                    if (lblLastGrossslip.Text.Trim().Length > 0 && Convert.ToInt32(TempS) == 0)
                    {
                        CountSWt = 500;
                    }
                    if (CountSWt > 20 && Convert.ToInt32(TempS) == 0 && Wtvalue == true)
                    {
                        groupBox1.Enabled = true;
                        panel2.Visible = false;
                        card = true;
                        IsProceedPress = false;
                        AllReset();
                        txtGatePassNO.Text = "";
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
                    txtGatePassNO.Text = "";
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
       
        private void txtGatePassNO_TextChanged(object sender, EventArgs e)
        {
            if (txtGatePassNO.Text.Trim() == "")
            {
                AllReset();
                return;
            }
            AllReset();
            string sDATA = Tgros.CheckValidGrossSlipNo(txtGatePassNO.Text.Trim());
            if (sDATA != null && sDATA != "")
            {
                lblError.ForeColor = Color.Red;
                lblError.Text = "TARE ALREADY DONE";
                txtGatePassNO.Text = "";
                CardNo = "";
                AllReset();
                return;
            }
            DataTable dt = Tgros.GetTruckGrossDetail(txtGatePassNO.Text.Trim());
            if (dt.Rows.Count <= 0)
            {
                lblError.ForeColor = Color.Red;
                lblError.Text = "THIS TOKEN DATA NOT FOUND IN TRUCKDAT";
                txtGatePassNO.Text = "";
                CardNo = "";
                AllReset();
                return;
            }
            txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
            MinTare = dt.Rows[0]["md_min_tr"].ToString();
            MaxTare = dt.Rows[0]["md_max_tr"].ToString();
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
            txtArrivalTime.Text = dt.Rows[0]["T_A_CNT"].ToString();
            cbNillTrip.SelectedIndex = Convert.ToInt16(dt.Rows[0]["T_NILL"].ToString());
            cbPlotNill.SelectedIndex = Convert.ToInt16(dt.Rows[0]["T_PLOTNILL"].ToString());
            txtManualTokenNo.Text = dt.Rows[0]["T_KACHA_NO"].ToString();
            txtBindingFlag.Text = dt.Rows[0]["T_TOKEN_JOONA"].ToString();
            GroFimage = dt.Rows[0]["T_GR_FIMG"].ToString();
            GroBImage = dt.Rows[0]["T_GR_BIMG"].ToString();
            txtCenterBalance.Text = dt.Rows[0]["T_99BAL"].ToString();
            int.TryParse(dt.Rows[0]["C_JOONA"].ToString(), out CentreJoonaFlag);
            txtCaneType.Text = dt.Rows[0]["T_CATEG"].ToString();
            txtTokenNo.Text = dt.Rows[0]["T_TOKEN"].ToString();
            txtGrossWT.Text = dt.Rows[0]["T_GROSS"].ToString();
            GroDatetime = Convert.ToDateTime(dt.Rows[0]["T_GR_DATE_TIME"].ToString());
            txtGrossTime.Text = dt.Rows[0]["GROSSTM"].ToString();
            STANDARD_TARE_WEIGHT = Convert.ToDouble(dt.Rows[0]["STTARE"].ToString());
            TPRATE = Convert.ToDouble(dt.Rows[0]["C_TP_RATE"].ToString());
            TruckNoVoice = dt.Rows[0]["TR_NoVoice"].ToString();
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
            mtbDate.Value = CDate;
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

        #region Besic
        private void WeightRead_Tick(object sender, EventArgs e)
        {
            if (GWControl.DEVLOPMENT_MODE == 1)
            {
                StreamReader sr = new StreamReader("weight.txt");
                s = sr.ReadToEnd();
                sr.Close();
            }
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
            lblLastGrossslip.Text = txtGatePassNO.Text.Trim();
            lblLastChallanNo.Text = txtChalanNo.Text.Trim();
            lblLastTokenNo.Text = txtTokenNo.Text.Trim();
            lblLastCentreCode.Text = txtCenterCode.Text.Trim();
            lblLastCentreName.Text = txtCenterName.Text.Trim();
            lblLastGrossWeight.Text = txtGrossWT.Text;
            lblLastTranscode.Text = txtTransCode.Text.Trim();
            lblLastTransName.Text = txtTransName.Text.Trim();
            lblLastTruck.Text = txtTruckNo.Text.Trim();
            lblLastTareWeight.Text = txtTareWt.Text.Trim();
            lblLastJoonaWeight.Text = txtJoona.Text.Trim();
            lblLastNetWeight.Text = txtNetWeight.Text.Trim();
        }

        public void startport()
        {
            port.PortName = GWControl.KANTA_WEIGHTPORTNAME.ToString();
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

        private void port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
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
            if (txtShift.Text == "")
            {
                errorProvider1.SetError(txtShift, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTransCode.Text == "")
            {
                errorProvider1.SetError(txtTransCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTransName.Text == "")
            {
                errorProvider1.SetError(txtTransCode, "Enter Valid Transporter");
                isvalidate = false;
            }
            if (txtTruckNo.Text == "")
            {
                errorProvider1.SetError(txtTruckNo, "Cannot Be Blank");
                isvalidate = false;
            }

            return isvalidate;
        }
        private void setallweight(string TempS)
        {
            if (txtGatePassNO.Text.Trim().Length > 0)
            {
                txtTareWt.Text = TempS;
                TareWt = Convert.ToDecimal(txtTareWt.Text) / 100;
                txtTareWt.Text = utility.AddDecimal(TareWt);
                txtTareWt.Text = utility.TruncateDecimal(txtTareWt.Text, 2);
                lblTAREWT.ForeColor = Color.Green;
                if (CentreJoonaFlag == 1 || TokenJoonaFlag == 1)
                {
                    #region Old
                    //joona = (Convert.ToDecimal(txtGrossWT.Text.Trim()) - Convert.ToDecimal(txtTareWt.Text.Trim())) / 100;
                    //joona = joona * (GWControl.JOONA_PERCENT * 100);
                    //joona = Math.Round(joona);
                    //joona = joona / 100;
                    //txtJoona.Text = joona.ToString();
                    //txtJoona.Text = utility.TruncateDecimal(txtJoona.Text, 2);
                    #endregion
                    decimal Temp_Final_wt = (Convert.ToDecimal(txtGrossWT.Text.Trim()) - Convert.ToDecimal(txtTareWt.Text.Trim()));
                    Temp_Final_wt = Temp_Final_wt * 100;
                    decimal Mod = (Temp_Final_wt + 50) % 100;
                    Temp_Final_wt = ((Temp_Final_wt + 50) - Mod) / 100;
                    joona = (Temp_Final_wt * GWControl.JOONA_PERCENT) / 100;
                    joona = Math.Round(joona, 2);
                    txtJoona.Text = joona.ToString();
                    txtJoona.Text = utility.TruncateDecimal(txtJoona.Text, 2);
                }
                else
                {
                    txtJoona.Text = "0.00";
                    joona = 0;
                }
                NetWt = Convert.ToDecimal(txtGrossWT.Text.Trim()) - Convert.ToDecimal(txtTareWt.Text.Trim()) - joona;
                txtNetWeight.Text = utility.AddDecimal(NetWt);
                txtNetWeight.Text = utility.TruncateDecimal(txtNetWeight.Text, 2);
            }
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
            txtCaneType.Text = "";
            txtGrossWT.Text = "0.00";
            txtJoona.Text = "0.00";
            txtNetWeight.Text = "0.00";
            txtTareWt.Text = "0.00";
            txtGrossTime.Text = "";
            txtTareTime.Text = "";
            txtGrossSlipF.Text = "";
            txtChalanNo.Text = "";
            txtCenterCode.Text = "";
            txtTransCode.Text = "";
            txtCenterClerk.Text = "";
            txtCenterName.Text = "";
            pictureBox2.Image = null;
            pictureBox3.Image = null;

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
                btnSave_Click(btnSave, new EventArgs());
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
                        txtGatePassNO.Text = "";
                        soundlavel = 0;
                        IsTRUCKCOMPL = false;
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
                    // }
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
                        btnSave_Click(btnSave, new EventArgs());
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
                if (txtGatePassNO != null && txtGatePassNO.Text.Trim().Length > 0)
                {
                    timer2.Start();
                }

            }
        }
        private void button1_Click_2(object sender, EventArgs e)
        {
            _PButtonClick = 1;
        }
        private void TareWeighment_FormClosed(object sender, FormClosedEventArgs e)
        {
            port.Close();
            Port1.Close();
            if (GWControl.KANTA_TRAFFICLIGHT_PORT.Trim() != "")
            {
                TraficLightPort.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            this.Close();

        }

        public TareWeighment()
        {
            GWControl.SetData(0);
            if (GWControl.KANTA_XP_SYSTEM == 1)
            {
                System.IO.File.WriteAllText("vibclose.txt", "");
                System.Diagnostics.Process.Start("CloseError.exe");
            }
            InitializeComponent();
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

        #region  NotUsed
        //private void PrintTokenNo()
        //{
        //    DataSet Dset = null;
        //    try
        //    {
        //        Cursor.Current = Cursors.WaitCursor;
        //        DataTable dt = t.GetPrintTareSlipDetails("");
        //        if (dt.Rows.Count > 0)
        //        {
        //            StringBuilder strb = new StringBuilder();
        //            string a = Convert.ToDateTime(dt.Rows[0]["tt_GroDateTime"].ToString()).ToShortTimeString();
        //            string Loder = clerk.GetUserName(dt.Rows[0]["tt_loader"].ToString());
        //            string Clerk = clerk.GetUserName(dt.Rows[0]["tt_Clerk"].ToString());
        //            string gCode = dt.Rows[0]["tt_center"].ToString().Trim() + "/" + dt.Rows[0]["c_name"].ToString().Trim();
        //            string trCodeName = dt.Rows[0]["tt_trans"].ToString().Trim() + "/" + dt.Rows[0]["TR_NAME"].ToString().Trim();
        //            string Other = "Bo.Code  " + dt.Rows[0]["tt_BorderCode"].ToString().Trim();
        //            string Header = season.GetUnitName();
        //            string Header1 = Header.Substring(0, 25);
        //            string Header2 = Header.Substring(27);
        //            strb.Append("                " + Convert.ToChar(14).ToString() + "" + Header1.PadRight(34) + "");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("    " + Convert.ToChar(14).ToString() + "" + Header2.PadRight(34) + "");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("             *  T R U C K   T A R E   W E I G H M E N T   S L I P  *           ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("===============================================================================");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("  Year         : 2019-2020        Date         : " + DateTime.Parse(dt.Rows[0]["CrDate"].ToString()).ToString("dd/MM/yyyy").PadRight(10) + "  Time : " + DateTime.Parse(dt.Rows[0]["CrDate"].ToString()).ToShortTimeString() + "");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("  Truck Number : " + dt.Rows[0]["tt_truckno"].ToString().Trim().PadRight(11) + " " + Convert.ToChar(14).ToString() + "Tare Slip No. : " + dt.Rows[0]["tt_TareSlipNo"].ToString().Trim() + "");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("  Token No.        : " + dt.Rows[0]["tt_TokTokenNo"].ToString().PadRight(15) + "  Date    : " + DateTime.Parse(dt.Rows[0]["tt_TokDatetime"].ToString()).ToString("dd/MM/yyyy").PadRight(10) + "  Time : " + DateTime.Parse(dt.Rows[0]["tt_TokDatetime"].ToString()).ToShortTimeString() + "");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("  Challan No.      : " + dt.Rows[0]["tt_chalanNo"].ToString().PadRight(15) + "  Date    : " + DateTime.Parse(dt.Rows[0]["tt_DpDate"].ToString()).ToString("dd/MM/yyyy").PadRight(10) + "  Time : " + DateTime.Parse(dt.Rows[0]["tt_DispatchTime"].ToString()).ToShortTimeString() + "");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("  Centre Code/Name : " + gCode.Trim().PadRight(20) + "  ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("  Centre Clerk     : " + Clerk + "  ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("  Trans. code/Name : " + trCodeName.Trim().PadRight(20) + "  Category      : " + dt.Rows[0]["CaneCateg"].ToString().Trim() + "");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("  Loader Name      : " + Loder + "    ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("  Driver Name      : " + dt.Rows[0]["tt_DriverName"].ToString() + "    ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("  Other Info.      : " + Other + "    ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("  Gross Time       : " + a.PadRight(20) + "  ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("  Billa  Number    : " + dt.Rows[0]["tt_billano"].ToString().Trim().PadRight(15) + " " + Convert.ToChar(14).ToString() + "Gross Wt. : " + dt.Rows[0]["tt_grossWeight"].ToString().Trim().PadLeft(8) + "");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                     " + "".PadRight(15) + " " + Convert.ToChar(14).ToString() + "Tare  Wt. : " + dt.Rows[0]["tt_tareWeight"].ToString().Trim().PadLeft(8) + "");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                     " + "".PadRight(15) + " " + Convert.ToChar(14).ToString() + "Joona Wt. : " + dt.Rows[0]["tt_joonaWeight"].ToString().Trim().PadLeft(8) + "");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                     " + "".PadRight(15) + " " + Convert.ToChar(14).ToString() + "Net   Wt. : " + dt.Rows[0]["tt_netWeight"].ToString().Trim().PadLeft(8) + "");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("        (" + Constr.currentuserName + ")");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("      Signature Weighment Clerk                     Sig. Checking Clerk        ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("===============================================================================");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                          To be filled by Gatekeeper                           ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("  Serial No        :                                                           ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("  Date & Time      :                                                           ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("  Signature        :                                                           ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(VibrantLib.print.Printtolpt.crlf);
        //            //VibrantLib.print.Printtolpt.Print(strb.ToString());
        //            StreamWriter writer = new StreamWriter("PrintTTTare.txt");
        //            writer.Write(strb.ToString());
        //            writer.Close();
        //            PrintToPrint();
        //            Cursor.Current = Cursors.Default;
        //        }
        //        else
        //        {
        //            MessageBox.Show("Data Not Found");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //    finally
        //    {
        //        if (Dset != null) Dset = null;
        //        Cursor.Current = Cursors.Default;
        //    }
        //}

        private void PrintTokenNo2()
        {
            //DataSet Dset = null;
            //try
            //{
            //    Cursor.Current = Cursors.WaitCursor;
            //    DataTable dt = new DataWork().getdataset("SELECT tt_truckno,tt_gate_pass_no,tt_center,c_name,tt_chalanNo,tt_TareSlipNo,tt_trans,tt_loader,TR_NAME,tt_billano,tt_tareWeight,tt_netWeight,tt_grossWeight,tt_joonaWeight,tt_Clerk,tt_TokDatetime,tt_TokTokenNo,tt_DriverName,tt_BorderCode,tt_DpDate,tt_DispatchTime,CaneCateg,tt_GroDateTime,GetDate() as CrDate  FROM PrintTTareWt where tt_TareSlipNo='300003'").Tables[0];
            //    if (dt.Rows.Count > 0)
            //    {
            //        StringBuilder strb = new StringBuilder();
            //        string a = Convert.ToDateTime(dt.Rows[0]["tt_GroDateTime"].ToString()).ToShortTimeString();
            //        string Loder = new DataWork().gettextdata("Select u_name from Users where u_code =" + dt.Rows[0]["tt_loader"].ToString() + "");
            //        string Clerk = new DataWork().gettextdata("Select u_name from Users where u_code='" + dt.Rows[0]["tt_Clerk"].ToString() + "'");
            //        string gCode = dt.Rows[0]["tt_center"].ToString().Trim() + "/" + dt.Rows[0]["c_name"].ToString().Trim();
            //        string trCodeName = dt.Rows[0]["tt_trans"].ToString().Trim() + "/" + dt.Rows[0]["TR_NAME"].ToString().Trim();
            //        string Other = "Bo.Code  " + dt.Rows[0]["tt_BorderCode"].ToString().Trim();
            //        string Header = new DataWork().gettextdata("Select UnitName from unit");
            //        string Header1 = Header.Substring(0, 25);
            //        string Header2 = Header.Substring(27);
            //        strb.Append("                " + Convert.ToChar(14).ToString() + "" + Header1.PadRight(34) + "");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("    " + Convert.ToChar(14).ToString() + "" + Header2.PadRight(34) + "");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("             *  T R U C K   T A R E   W E I G H M E N T   S L I P  *           ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("===============================================================================");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("  Year         : 2017-2018        Date         : " + DateTime.Parse(dt.Rows[0]["CrDate"].ToString()).ToString("dd/MM/yyyy").PadRight(10) + "  Time : " + DateTime.Parse(dt.Rows[0]["CrDate"].ToString()).ToShortTimeString() + "");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("  Truck Number : " + dt.Rows[0]["tt_truckno"].ToString().Trim().PadRight(11) + " " + Convert.ToChar(14).ToString() + "Tare Slip No. : " + dt.Rows[0]["tt_TareSlipNo"].ToString().Trim() + "");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("  Token No.        : " + dt.Rows[0]["tt_TokTokenNo"].ToString().PadRight(15) + "  Date    : " + DateTime.Parse(dt.Rows[0]["tt_TokDatetime"].ToString()).ToString("dd/MM/yyyy").PadRight(10) + "  Time : " + DateTime.Parse(dt.Rows[0]["tt_TokDatetime"].ToString()).ToShortTimeString() + "");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("  Challan No.      : " + dt.Rows[0]["tt_chalanNo"].ToString().PadRight(15) + "  Date    : " + DateTime.Parse(dt.Rows[0]["tt_DpDate"].ToString()).ToString("dd/MM/yyyy").PadRight(10) + "  Time : " + DateTime.Parse(dt.Rows[0]["tt_DispatchTime"].ToString()).ToShortTimeString() + "");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("  Centre Code/Name : " + gCode.Trim().PadRight(20) + "  ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("  Centre Clerk     : " + Clerk + "  ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("  Trans. code/Name : " + trCodeName.Trim().PadRight(20) + "  Category      : " + dt.Rows[0]["CaneCateg"].ToString().Trim() + "");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("  Loader Name      : " + Loder + "    ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("  Driver Name      : " + dt.Rows[0]["tt_DriverName"].ToString() + "    ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("  Other Info.      : " + Other + "    ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("  Gross Time       : " + a.PadRight(20) + "  ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("  Billa  Number    : " + dt.Rows[0]["tt_billano"].ToString().Trim().PadRight(15) + " " + Convert.ToChar(14).ToString() + "Gross Wt. : " + dt.Rows[0]["tt_grossWeight"].ToString().Trim().PadLeft(8) + "");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                     " + "".PadRight(15) + " " + Convert.ToChar(14).ToString() + "Tare  Wt. : " + dt.Rows[0]["tt_tareWeight"].ToString().Trim().PadLeft(8) + "");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                     " + "".PadRight(15) + " " + Convert.ToChar(14).ToString() + "Joona Wt. : " + dt.Rows[0]["tt_joonaWeight"].ToString().Trim().PadLeft(8) + "");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                     " + "".PadRight(15) + " " + Convert.ToChar(14).ToString() + "Net   Wt. : " + dt.Rows[0]["tt_netWeight"].ToString().Trim().PadLeft(8) + "");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("        (" + Constr.currentuserName + ")");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("      Signature Weighment Clerk                     Sig. Checking Clerk        ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("===============================================================================");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                          To be filled by Gatekeeper                           ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("  Serial No        :                                                           ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("  Date & Time      :                                                           ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("  Signature        :                                                           ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        strb.Append("                                                                               ");
            //        strb.Append(VibrantLib.print.Printtolpt.crlf);
            //        VibrantLib.print.Printtolpt.Print(strb.ToString());
            //        Cursor.Current = Cursors.Default;
            //    }
            //    else
            //    {
            //        MessageBox.Show("Data Not Found");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
            //finally
            //{
            //    if (Dset != null) Dset = null;
            //    Cursor.Current = Cursors.Default;
            //}
        }

        private void PrintToPrint()
        {
            fileToPrint = new System.IO.StreamReader("PrintTTTare.txt");
            printFont = new System.Drawing.Font("Lucida Console", 10);
            var lineCount = File.ReadAllLines("PrintTTTare.txt").Length;
            printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("PaperA4", 1000, 500);
            //DialogResult dr = printDialog1.ShowDialog();
            //if (dr == System.Windows.Forms.DialogResult.OK)
            //{
            printDocument1.Print();
            //}
            fileToPrint.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            DongaUpdate();
        }

        public decimal TruncateDecimal(decimal value, int precision)
        {
            decimal step = (decimal)Math.Pow(10, precision);
            int tmp = (int)Math.Truncate(step * value);
            return tmp / step;
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

            e.Graphics.DrawString(fileToPrint.ReadToEnd(), printFont, Brushes.Black, 0, 0, new StringFormat());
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









        #endregion
    }
}
