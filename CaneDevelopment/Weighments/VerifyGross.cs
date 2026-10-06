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
    public partial class VerifyGross : SForm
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
                timer1.Start();
                Wtvalue = true;
                IsProceedPress = false;
                if (GWControl.DIGITIZER_ONLINE != 1 || GWControl.KANTA_DIGITIZER_OFFLINE == 0)
                {
                    txtMweight.Visible = false;
                }
                card = true;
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
                // timer1.Stop();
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
                //if (Mess == "")
                //{
                //    timer1.Start();
                //}
                //else
                //{
                //    MessageBox.Show(Mess);
                //}
            }
            catch
            {
                //if (Mess == "")
                //{
                //    timer1.Start();
                //}
                //else
                //{
                //    MessageBox.Show(Mess);
                //}
            }
            speaker.OnPlayComplete += speaker_OnPlayComplete;
            speaker.OnPlayStarted += speaker_OnPlayStarted;

            bool IsConnected = false;
            string cardnumber = smCard.getCardNumber(out IsConnected);
            if (IsConnected == false)
            {
                txtGrossSlipNo.Enabled = true;
                txtGrossSlipNo.Focus();
            }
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
                //if (txtGrossSlipNo.Text == "")
                //{
                //    CardFirst();
                //    return;
                //}
                Rate = "";
                IsProceedPress = true;
                if (validate())
                {
                    #region Image Save
                    FImagName = " "; BImagName = " ";
                    string WriteStr = txtIndent.Text + "/"/* + (twt * 100).ToString("0")*/;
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
                                FImagName = txtIndent.Text + "-" + dtpDate.Value.ToString("yyyyMMdd_HHmmss") + "VF.bmp";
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
                                BImagName = txtIndent.Text + "-" + dtpDate.Value.ToString("yyyyMMdd_HHmmss") + "VB.bmp";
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
                    #endregion

                    //lblstatusError.Text = "THIS INDENT ALREADY WEIGHTED Check Complete";
                    string Result = "0";// Tare.InsertTare(txtIndent.Text, txtShift.Text, txtCounterNo.Text, dtpDate.Value, TRTIME, txtGrossSlipNo.Text, txtVillCode.Text, txtGrowerCode.Text, txtGrossWt.Text.ToString(), txtTareWt.Text.ToString(), txtJoonaWt.Text.ToString(), txtFinalWt.Text.ToString(), FImagName, BImagName, txtPurchyAmount.Text, SMPAmount.ToString(), ModeGroup, STATE.ToString(), GWControl.PURCHASE_EXIT_COUNTER_IMPLEMENT.ToString(), Constr.currentuser, _CardNo, SOCCD.ToString(), 0,0);
                                        //--Alter table Gross add GR_VERFIY_FIMG VARCHAR(500)
                                        //--Alter table Gross add GR_VERFIY_BIMG VARCHAR(500)
                                        //--Alter table Gross add GR_VERFIY_DATETIME DATETIME
                                        //--Alter table Gross add GR_VERFIY_USER varchar(100)

                    Result = Gross.UpdateGrossVerfication(txtGrossSlipNo.Text.Trim(),txtCaneQualityCode.Text.Trim(), BImagName, FImagName);
                    lblstatusError.Text = "Proc Call Complete";
                    if (Result.Length > 0)
                    {
                        lblError.ForeColor = Color.Green;
                        lblError.Text = "Gross Verified Successfully";
                        //MessageBox.Show(lblError.Text);
                        AllReset();
                        txtGrossSlipNo.Text = "";
                        //Thread.Sleep(TimeSpan.FromSeconds(15));
                        //timer1.Interval = 1000 /** Timer1Wait*/;
                        //if (!timer1.Enabled)
                        //{
                        //    timer1.Start();
                        //    timer1willstart = 1;
                        //}
                    }
                }

            }
            catch (Exception ex)
            {
                string data = ex.Message;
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
                    //timer1.Stop();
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

                    bool IsConnected = false;

                    string _cardnumber = smCard.getCardNumber(out IsConnected);
                    if (IsConnected == false)
                    {
                        txtGrossSlipNo.Enabled = true;
                    }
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
                                lblError.Text = "PUT TOKEN CARD ON CARD READER FOR NEXT VERIFICATION";
                                speaker.Speak(@"WAV\PUT TOKEN CARD FOR NEXT WEIGHMENT.wav");
                                return;
                            }
                        }
                        else
                        {
                            lblError.ForeColor = Color.YellowGreen;
                            lblError.Text = "PUT TOKEN CARD ON CARD READER FOR NEXT NEXT VERIFICATION";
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
                            lblError.Text = "PUT TOKEN CARD ON CARD READER FOR NEXT NEXT VERIFICATION";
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
                        // setallweight(TempS);

                        if (soundlavel < 2)
                        {
                            //DongaUnloadFlag

                            soundlavel = 2;
                            return;
                        }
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
                }
            }

            #endregion
        }
        private void txtGrossSlipNo_TextChanged(object sender, EventArgs e)
        {
            if (txtGrossSlipNo.Text=="")
            {
                AllReset();
            }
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
            txtGrossWt.Text = "0.00";
            pictureGF.Image = null;
            pictureGB.Image = null;
            pictureTF.Image = null;
            pictureTB.Image = null;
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
            Thread.Sleep(4000);
            timer1willstart = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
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
        public VerifyGross()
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
            lblLastVillCode.Text = txtVillCode.Text;
            lblLastVillageName.Text = txtVillName.Text;
            lblLastGrossWeight.Text = txtGrossWt.Text;
            lblLastGrowercode.Text = txtGrowerCode.Text;
            lblLastGrowerName.Text = (txtGrowerName.Text + " S/O " + txtSoHo.Text).ToString().ToUpper();
            lblLastGrossWeight.Text = txtGrossWt.Text;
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

        private void WeightRead_Tick(object sender, EventArgs e)
        {
            CardFirst();
        }

        private void btn_cardpunch_Click(object sender, EventArgs e)
        {
            #region Card               
            try
            {
                errorProvider1.Clear();
                bool IsConnected = false;
                string cardnumber = smCard.getCardNumber(out IsConnected);
                if (IsConnected == true)
                {
                    txtGrossSlipNo.Enabled = false;
                }
                else
                {
                    txtGrossSlipNo.Enabled = true;
                    lblError.Text = "";
                    txtGrossSlipNo.Focus();
                }
                if (cardnumber.Length < 1)
                {
                    if (IsConnected)
                        lblError.Text = "Put the Card on Cardreader";
                    CardNo = "";
                    return;
                }
                CardNo = cardnumber;
                string Cno = AssCardNo.GetCardNo(CardNo);
                int _CardStatus = Token.CheckCardStatus(CardNo);

                if (_CardStatus > 0)
                {
                    string _cardmode = "";

                    if (_CardStatus == 1)
                        _cardmode = "Token";
                    else if (_CardStatus == 2)
                    {
                        string GrNo = OracleDb.get_String($"Select GR_NO from VIB_GROSS where GR_CARD_NO='{Cno}'", Constr.constr);

                        if (GrNo.Trim().Length == 0)
                        {
                            MessageBox.Show("DATA NOT FOUND IN TARE FOR THIS CARD" + Cno);
                            return;
                        }
                        txtGrossSlipNo.Text = GrNo;
                        if (txtGrossSlipNo.Text == "")
                        {
                            AllReset();
                            return;
                        }
                        int Verification = Convert.ToInt32(OracleDb.get_String($"Select GR_DONGA_UNLD from VIB_GROSS where GR_NO='" + txtGrossSlipNo.Text.Trim() + "'", Constr.constr));
                        if (Verification > 0)
                        {
                            lblError.Text = "GROSS SLIP NO ALREADY VERIFED";
                            txtGrossSlipNo.Text = "";
                            return;
                        }
                        string s = Tare.CheckValidGrossSlipNo(txtGrossSlipNo.Text.Trim());

                        if (!string.IsNullOrEmpty(s))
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
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "THIS TOKEN DATA NOT FOUND IN GROSS CHECK AT GROSS SLIP NO CHNAGE";
                            txtGrossSlipNo.Text = "";
                            CardNo = "";
                            AllReset();
                            return;
                        }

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
                        try
                        {
                            if (dt.Rows[0]["GR_FIMG"].ToString().Trim().Length > 5)
                            {
                                //pictureF.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["GR_FIMG"].ToString()));                              
                                pictureGF.Image = Image.FromFile(Path.Combine(dt.Rows[0]["GR_FIMG"].ToString(), "1008-20240824_171432TF.bmp"));
                                pictureGF.SizeMode = PictureBoxSizeMode.StretchImage;
                            }
                            if (dt.Rows[0]["GR_BIMG"].ToString().Trim().Length > 5)
                            {
                                pictureGB.Image = Image.FromFile(Path.Combine(dt.Rows[0]["GR_BIMG"].ToString(), "1008-20240824_171432TF.bmp"));
                                //pictureB.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["GR_BIMG"].ToString()));
                                pictureGB.SizeMode = PictureBoxSizeMode.StretchImage;
                            }
                            if (dt.Rows[0]["GR_TK_FIMG"].ToString().Trim().Length > 5)
                            {
                                //pictureTF.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0][" GR_TK_FIMG"].ToString()));                              
                                pictureTF.Image = Image.FromFile(Path.Combine(dt.Rows[0]["GR_TK_FIMG"].ToString(), "1008-20240824_171432TF.bmp"));
                                pictureGF.SizeMode = PictureBoxSizeMode.StretchImage;
                            }
                            if (dt.Rows[0]["GR_TK_BIMG"].ToString().Trim().Length > 5)
                            {
                                pictureTB.Image = Image.FromFile(Path.Combine(dt.Rows[0]["GR_TK_BIMG"].ToString(), "1008-20240824_171432TF.bmp"));
                                //pictureTB.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0][" GR_TK_BIMG"].ToString()));
                                pictureGB.SizeMode = PictureBoxSizeMode.StretchImage;
                            }
                        }
                        catch (Exception ex)
                        {
                            // Handle image load exceptions if necessary
                        }
                        DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
                        dtpDate.Value = CDate;
                        txtShift.Text = GWControl.GetShift(CDate).ToString();
                        txtCaneQualityCode.Enabled = true;
                        txtCaneQualityCode.Focus();
                    }
                    else if (_CardStatus > 2)
                    {
                        MessageBox.Show("THIS CARD NOT VALID IN PURCHASE");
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
                    MessageBox.Show("CARD NOT ISSUED (CARD STATUS IS ZERO)");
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

        private void txtGrossSlipNo_Leave(object sender, EventArgs e)
        {
            try 
            {
            if (txtGrossSlipNo.Text == "")
            {
                AllReset();
                return;
            }
            int Verification = Convert.ToInt32(OracleDb.get_String($"Select GR_DONGA_UNLD from VIB_GROSS where GR_NO='" + txtGrossSlipNo.Text.Trim() + "'", Constr.constr));
            if (Verification > 0)
            {
                lblError.Text = "GROSS SLIP NO ALREADY VERIFED";
                txtGrossSlipNo.Text = "";
                return;
            }
            string s = Tare.CheckValidGrossSlipNo(txtGrossSlipNo.Text.Trim());

            if (!string.IsNullOrEmpty(s))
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
                lblError.ForeColor = Color.Red;
                lblError.Text = "THIS TOKEN DATA NOT FOUND IN GROSS CHECK AT GROSS SLIP NO CHNAGE";
                txtGrossSlipNo.Text = "";
                CardNo = "";
                AllReset();
                return;
            }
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
            try
            {
                if (dt.Rows[0]["GR_FIMG"].ToString().Trim().Length > 5)
                {
                    //pictureF.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["GR_FIMG"].ToString()));                              
                    pictureGF.Image = Image.FromFile(Path.Combine(dt.Rows[0]["GR_FIMG"].ToString(), "1008-20240824_171432TF.bmp"));
                    pictureGF.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                if (dt.Rows[0]["GR_BIMG"].ToString().Trim().Length > 5)
                {
                    pictureGB.Image = Image.FromFile(Path.Combine(dt.Rows[0]["GR_BIMG"].ToString(), "1008-20240824_171432TF.bmp"));
                    //pictureB.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["GR_BIMG"].ToString()));
                    pictureGB.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                if (dt.Rows[0]["GR_TK_FIMG"].ToString().Trim().Length > 5)
                {
                    //pictureTF.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0][" GR_TK_FIMG"].ToString()));                              
                    pictureTF.Image = Image.FromFile(Path.Combine(dt.Rows[0]["GR_TK_FIMG"].ToString(), "1008-20240824_171432TF.bmp"));
                    pictureGF.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                if (dt.Rows[0]["GR_TK_BIMG"].ToString().Trim().Length > 5)
                {
                    pictureTB.Image = Image.FromFile(Path.Combine(dt.Rows[0]["GR_TK_BIMG"].ToString(), "1008-20240824_171432TF.bmp"));
                    //pictureTB.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0][" GR_TK_BIMG"].ToString()));
                    pictureGB.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
            catch (Exception ex)
            {
                // Handle image load exceptions if necessary
            }
            DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
            dtpDate.Value = CDate;
            txtShift.Text = GWControl.GetShift(CDate).ToString();
                txtCaneQualityCode.Enabled = true;
                txtCaneQualityCode.Focus();
            }    
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                      return;
            }
        }
        void HelpQuality()
        { 
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("Select Code,NAME from CropCondition", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtCaneQualityCode, 1);
            hvr.ShowDialog();
            
        }

        private void txtCaneQualityCode_TextChanged(object sender, EventArgs e)
        {
            if (txtCaneQualityCode.Text.Length>0)
            {
                txtCaneQualityName.Text = Gross.GetQName(txtCaneQualityCode.Text);
            }
        }

        private void txtCaneQualityCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                HelpQuality(); 
            }           
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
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
        #endregion

    }
}
