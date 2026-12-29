using NFCcardreader;
using sql_san;
using System;
using System.Data;
using System.Diagnostics;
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
using VibrantLib.Classes.Weighment;
using VibrantLib.Speech;
using System.Threading.Tasks;
using CaneDevelopment.Weighments.Other;
using System.Runtime.InteropServices;
using LibVLCSharp.Shared;
using CaneDevelopment.Weighments;
using ReaderB;
using System.Net.Sockets;
using System.Net.Http;
using System.Configuration;
using Newtonsoft.Json;

namespace CaneDevelopment.Weighment.Other
{
    public partial class Oth_SugarWeightSmart : SForm
    {
        #region Object Creation
        string DeviceID_1 = "";
        string DeviceID_2 = "";
        MediaPlayer mediaPlayer1;
        MediaPlayer mediaPlayer2;
        DigitizerType digitizer = new DigitizerType();
        HttpCam httpCam = new HttpCam();
        SerialPort port = new SerialPort();
        OtherWeightment_BL objBL = new OtherWeightment_BL();
        AutoToken_BL objAutoToken = new AutoToken_BL();
        VibrantLib.Server.Command cmd = new VibrantLib.Server.Command();
        Speaker speaker = new Speaker();
        VibrantLib.Classes.Weighment.PurTokenCaneWt token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        SoundPlayer playingplayer = null;
        int KgWeightAllow = 0;
        bool ISgreenButtonSpeak = false;

        #endregion

        #region Variable Creation
        int LastWeigtReadTime = 0;
        bool Wtvalue = false;
        bool soundplaying = false;
        bool GreenBtnPrassed = false;
        bool isFormClose = false;
        public bool card = false;
        string MaxWt = "0.00"; string MinWt = "0.00";
        public static int CameraMode = 0;
        public static string _CardNo = "";
        int timer1willstart = 1, Retry = 0;
        public string s = ""; int a = 0;
        int CountSWt = 0; string PWt = "0";
        public static int CentreJoonaFlag = 0;
        public static bool IsAuditLog = true, IsReset = false;
        string ChallanNumber = "";
        int soundlavel = 0;
        int ModeGroup = 0;
        public static bool ReadWeightflg = false;
        public static int _PButtonClick = 0;
        string btn = "0";
        public static bool IsProceedPress = false;
        string FImagName = ""; string BImagName = "";
        string CardNo = "";
        string autoTokenError = "";
        static int WFirst_Second = 0;
        static int TranType = 0;
        static string Gweight = "0", Tweight = "0";
        public static int RED_LIGHT_ON = 1;
        public static int LastValueTrafficLight = 99;
        int LastVoiceTime = 0;
        static TcpClient client_Controller;
        static NetworkStream stream_Controller;
        private static int SensorWFLGCounter = 0;
        private static int SensorGreenBTNCounter = 0;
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

        private void GrossWeighment_Load(object sender, EventArgs e)
        {
            if (GWControl.KANTA_COUNTERNO <= 0)
            {
                MessageBox.Show("COUNTER NO NOT SET");
                this.BeginInvoke(new MethodInvoker(Close));
                return;
            }
            KgWeightAllow = objBL.getKGLimit();
            string Query = "Select K_ANPR_FIRST from KANTA where k_id=" + GWControl.KANTA_COUNTERNO;
            DeviceID_1 = VibrantLib.Classes.oracle.OracleDb.get_String(Query, Constr.constr);
            Query = "Select K_ANPR_Second from KANTA where k_id=" + GWControl.KANTA_COUNTERNO;
            DeviceID_2 = VibrantLib.Classes.oracle.OracleDb.get_String(Query, Constr.constr);

            string UHF1IP = "";
            string UHF1Port = "";
            string UHF2IP = "";
            string UHF2Port = "";
            string ControllerIP = "";
            string ControllerPort = "";

            Query = "select [K_UHFIIP], [K_UHFIIIP], [K_CONTROLLERIP], [K_UHFIPORT], [K_UHFIIPORT], [K_CONTROLLERPORT] FROM KANTA WHERE K_ID>0 and  K_ID=" + GWControl.KANTA_COUNTERNO;
            DataRow KKantaRow = VibrantLib.Classes.oracle.OracleDb.get_DataRow(Query, Constr.constr);
            if (KKantaRow != null)
            {
                UHF1IP = KKantaRow["K_UHFIIP"].ToString();
                UHF1Port = KKantaRow["K_UHFIPORT"].ToString();
                UHF2IP = KKantaRow["K_UHFIIIP"].ToString();
                UHF2Port = KKantaRow["K_UHFIIPORT"].ToString();
                ControllerIP = KKantaRow["K_CONTROLLERIP"].ToString();
                ControllerPort = KKantaRow["K_CONTROLLERPORT"].ToString();
            }
            if (ControllerIP.Length > 5)
            {
                client_Controller = new TcpClient();
                int _ControllerPort = Convert.ToInt32(ControllerPort);
                client_Controller.Connect(ControllerIP, _ControllerPort);
                stream_Controller = client_Controller.GetStream();
                client_Controller.ReceiveTimeout = 10 * 1000;
                StartControllerReader();
            }
            ModeMasterCla Mod = new ModeMasterCla();
            DataSet dtmode = Mod.GetvehicleDetails();
            if (dtmode == null || dtmode.Tables[0].Rows.Count == 0)
            {
                MessageBox.Show("Vehicle Type Not Found");
                this.BeginInvoke(new MethodInvoker(Close));
                return;
            }
            if (dtmode != null && dtmode.Tables[0].Rows.Count > 0)
            {
                cbVehicleType.DataSource = dtmode.Tables[0];
                cbVehicleType.DisplayMember = "VT_NAME";
                cbVehicleType.ValueMember = "VT_CODE";
            }
            LblPort.Text = "WEIGHTPORT:" + GWControl.KANTA_WEIGHTPORTNAME.ToString() + "   LPT:" + GWControl.KANTA_LPTCENTRE.ToString();
            //san_form1.start();
            Wtvalue = true;
            if (GWControl.DIGITIZER_ONLINE != 2 || GWControl.KANTA_DIGITIZER_OFFLINE == 0)
            {
                txtMweight.Visible = false;
            }
            if (card)
            {
                panl1.Enabled = true;
                panel5.Visible = false;
            }
            else
            {
                panl1.Enabled = false;
                panel5.Visible = true;
            }
            string Mess = "";
            if (GWControl.KANTA_COUNTERNO != 0)
            {
                videoView1.Visible = false;
                videoView2.Visible = false;
                CameraMode = GWControl.KANTA_CAMERA_MODE;
                if (CameraMode >= 1)
                {
                    if (CameraMode == 1 || CameraMode == 3)
                    {
                        string[] anpripdata = GWControl.KANTA_CameraI_IP.Split(new Char[] { ':' });
                        if (anpripdata.Length == 2)
                        {
                            string[] camtype = anpripdata[1].Split(new Char[] { '@' });
                            anpripdata[1] = camtype[0];
                            videoView1.Visible = true;
                            string Port = camtype[0];
                            string password = HttpUtility.UrlEncode(GWControl.KANTA_CameraI_Pass);
                            string userid = HttpUtility.UrlEncode(GWControl.KANTA_CameraI_User);
                            string url = string.Format(GWControl.VLCFRONT, userid, password, anpripdata[0] + ":" + Port);
                            var uri = new Uri(url);
                            var convertedURI = uri.AbsoluteUri;
                            string rtspUrl = convertedURI;// "rtsp://admin:Vibrant@2017@192.168.2.251:554/video/live?channel=1&amp;subtype=1";
                            LibVLC libVLC1 = new LibVLC();
                            mediaPlayer1 = new MediaPlayer(libVLC1);
                            videoView1.MediaPlayer = mediaPlayer1;
                            var media1 = new Media(libVLC1, rtspUrl, FromType.FromLocation);
                            mediaPlayer1.Play(media1);
                        }
                        else
                        {
                            MessageBox.Show("Invalid Camera IP  & Port" + GWControl.KANTA_CameraI_IP);
                        }
                    }
                    if (CameraMode == 2 || CameraMode == 3)
                    {
                        string[] anpripdata = GWControl.KANTA_CameraII_IP.Split(new Char[] { ':' });
                        if (anpripdata.Length == 2)
                        {
                            string[] camtype = anpripdata[1].Split(new Char[] { '@' });
                            anpripdata[1] = camtype[0];

                            videoView2.Visible = true;
                            string Port = camtype[0];
                            string password = HttpUtility.UrlEncode(GWControl.KANTA_CameraII_Pass);
                            string userid = HttpUtility.UrlEncode(GWControl.KANTA_CameraII_User);
                            string url = string.Format(GWControl.VLCFRONT, userid, password, anpripdata[0] + ":" + Port);
                            var uri = new Uri(url);
                            var convertedURI = uri.AbsoluteUri;
                            string rtspUrl = convertedURI;// "rtsp://admin:Vibrant@2017@192.168.2.251:554/video/live?channel=1&amp;subtype=1";
                            LibVLC libVLC2 = new LibVLC();
                            mediaPlayer2 = new MediaPlayer(libVLC2);
                            videoView2.MediaPlayer = mediaPlayer2;
                            var media = new Media(libVLC2, rtspUrl, FromType.FromLocation);
                            mediaPlayer2.Play(media);
                        }
                        else
                        {
                            MessageBox.Show("Invalid Camera IP  & Port" + GWControl.KANTA_CameraI_IP);
                        }
                    }
                }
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
            if (GWControl.KANTA_PROCEED_BTN == 1)
            {
                button2.Enabled = true;
            }
            else
            {
                button2.Enabled = false;
            }
            //if (GWControl.KANTA_BUTTONPORTNAME != "")
            //{
            //    try
            //    {
            //        Port1.PortName = GWControl.KANTA_BUTTONPORTNAME.ToString();
            //    }
            //    catch (Exception ex)
            //    {

            //    }
            //}
            //else
            //{
            //    Mess += "\n Set push Button Port";
            //}
            if (Mess == "")
            {
                try
                {
                    if (port.IsOpen)
                        port.Close();
                    if (GWControl.KANTA_DIGITIZERTYPE == 9)
                    {
                        port.BaudRate = GWControl.KANTA_BAUDRATE;
                        port.DataBits = 8;
                        port.Parity = Parity.None;
                        port.StopBits = StopBits.One;
                        // port.DtrEnable = true;
                    }
                    else
                    {
                        port.BaudRate = GWControl.KANTA_BAUDRATE;
                        port.DataBits = 8;
                        port.StopBits = StopBits.One;
                    }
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
            speaker.OnPlayComplete += speaker_OnPlayComplete;
            speaker.OnPlayStarted += speaker_OnPlayStarted;
            //bool IsConnected = false;
            //string cardnumber = smCard.getCardNumber(out IsConnected);
            //if (CameraMode > 0)
            //{
            //    Thread.Sleep(200);               
            //}
            PSugar.Visible = false;
            cbType.SelectedIndex = -1;
            if (GWControl.OTH_PARTY_MASTER_IMPLEMENT == 1)
            {
                txtPartyCode.Visible = true;
                //txtPartyName.Width = 198;
                //txtPartyName.Location = new Point(206, 100);
                txtPartyCode.TabStop = true;
                txtPartyName.TabStop = false;
                txtPartyName.ReadOnly = true;
                txtAddress.ReadOnly = true;
                txtAddress.TabStop = false;
            }
            else
            {
                txtPartyCode.Visible = false;
                //txtPartyName.Width = 271;
                //txtPartyName.Location = new Point(133, 100);
                txtPartyCode.TabStop = false;
                txtPartyName.TabStop = true;
                txtPartyName.ReadOnly = false;
                txtAddress.ReadOnly = false;
                txtAddress.TabStop = true;
                DataTable dtParty = objBL.getParty();
                if (dtParty != null && dtParty.Rows.Count > 0)
                {
                    AutoCompleteStringCollection coll = new AutoCompleteStringCollection();

                    foreach (DataRow drpar in dtParty.Rows)
                    {
                        coll.Add(drpar["OTH_PARTY_NAME"].ToString().Trim());
                    }
                    txtPartyName.AutoCompleteMode = AutoCompleteMode.Suggest;
                    txtPartyName.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    txtPartyName.AutoCompleteCustomSource = coll;
                }
            }
            DataTable dtAdd = objBL.getAddress();
            if (dtAdd != null && dtAdd.Rows.Count > 0)
            {
                AutoCompleteStringCollection coll = new AutoCompleteStringCollection();

                foreach (DataRow dradd in dtAdd.Rows)
                {
                    coll.Add(dradd["OTH_ADD"].ToString().Trim());
                }
                txtAddress.AutoCompleteMode = AutoCompleteMode.Suggest;
                txtAddress.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtAddress.AutoCompleteCustomSource = coll;
            }

            DataTable dtNarretion = objBL.getNarretion();
            if (dtNarretion != null && dtNarretion.Rows.Count > 0)
            {
                AutoCompleteStringCollection coll = new AutoCompleteStringCollection();

                foreach (DataRow drNarr in dtNarretion.Rows)
                {
                    coll.Add(drNarr["OTH_NARRATION"].ToString().Trim());
                }
                txtNarration.AutoCompleteMode = AutoCompleteMode.Suggest;
                txtNarration.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtNarration.AutoCompleteCustomSource = coll;
            }
            DataTable dtDriver = objBL.getDriver();
            if (dtDriver != null && dtDriver.Rows.Count > 0)
            {
                AutoCompleteStringCollection coll = new AutoCompleteStringCollection();
                foreach (DataRow drDriver in dtDriver.Rows)
                {
                    coll.Add(drDriver["OTH_DRIVER"].ToString().Trim());
                }
                txtDriverName.AutoCompleteMode = AutoCompleteMode.Suggest;
                txtDriverName.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtDriverName.AutoCompleteCustomSource = coll;
            }

            lblWeight.Visible = true;
            lblGrossWeight.Visible = false;
            lblTareWeight.Visible = false;
            lblWeight2.Visible = true;
            lblGrossWeight2.Visible = false;
            lblTareWeight2.Visible = false;
            txtTokenNo.Focus();
        }

        private void StartControllerReader()
        {
            Task.Run(() =>
            {
                while (client_Controller != null && client_Controller.Connected)
                {
                    getControllerData();
                    Thread.Sleep(500);
                }
            });
        }
        private void getControllerData()
        {
            try
            {
                if (client_Controller == null || !client_Controller.Connected)
                {
                    UpdateSensorLog("No Data Found SensorLog");
                    return;
                }

                // 500 ms timeout

                byte[] buffer = new byte[4096];

                int count = stream_Controller.Read(buffer, 0, buffer.Length);

                if (count <= 0)
                {
                    UpdateSensorLog("NO Data Found Controller:");
                    return;
                }

                string data = Encoding.ASCII.GetString(buffer, 0, count)
                                            .Replace("\r", "")
                                            .Replace("\n", "");

                // Sensor W/IN/OUT
                if (data.Contains("IW") || data.Contains("OW"))
                {
                    SensorWFLGCounter = 0;
                    GWControl.SensorWFLG = 1;
                }
                else
                {
                    SensorWFLGCounter++;

                    if (SensorWFLGCounter > 20)
                        GWControl.SensorWFLG = 0;
                }

                // Green button
                if (data.Contains("%") && !data.Contains("?"))
                {
                    SensorGreenBTNCounter = 0;
                    GWControl.GreenButtonPressed = 1;
                }
                else
                {
                    SensorGreenBTNCounter++;

                    if (SensorGreenBTNCounter > 5)
                        GWControl.GreenButtonPressed = 0;
                }
                UpdateSensorLog(data);
            }
            catch (IOException)
            {
                UpdateSensorLog("Controller Read Timeout");
            }
            catch (SocketException ex)
            {
                UpdateSensorLog("Controller Socket Error: " + ex.SocketErrorCode);
            }
            catch (Exception ex)
            {
                UpdateSensorLog("Controller Error: " + ex.Message);
            }
        }

        private void UpdateSensorLog(string message)
        {
            if (this.IsDisposed || !this.IsHandleCreated)
                return;

            this.BeginInvoke(new MethodInvoker(() =>
            {
                lblSensorLog.Text = message + " " + DateTime.Now.ToString("HHmmss");
            }));
        }


        DataRow drdata = null;

        private void txtTokenNo_Leave(object sender, EventArgs e)
        {
            try
            {
                txtTokenNo.Leave -= txtTokenNo_Leave;
                if (txtTokenNo.Text.Trim() == "")
                {
                    AllReset();
                    return;
                }
                drdata = null;
                drdata = objBL.getDataForWeight(txtTokenNo.Text.Trim());
                if (drdata == null)
                {
                    MessageBox.Show("THIS TOKEN NOT FOUND");
                    txtTokenNo.Text = "";
                    txtTokenNo.Focus();
                    AllReset();
                    return;
                }
                int ISCANCEL;
                int.TryParse(drdata["OTH_CANCEL"].ToString(), out ISCANCEL);
                if (ISCANCEL > 0)
                {
                    MessageBox.Show("THIS TOKEN ALREADY CANCELED");
                    txtTokenNo.Text = "";
                    txtTokenNo.Focus();
                    AllReset();
                    return;
                }

                //AllReset();
                decimal _GROSS, _TARE;
                decimal.TryParse(drdata["OTH_GROSS"].ToString(), out _GROSS);
                decimal.TryParse(drdata["OTH_TARE"].ToString(), out _TARE);
                if (_GROSS > 0 && _TARE > 0)
                {
                    MessageBox.Show("TRANSACTION ALREADY COMPLETED");
                    txtTokenNo.Text = "";
                    txtTokenNo.Focus();
                    AllReset();
                    return;
                }
                //if (_GROSS > 0 || _TARE > 0)
                //{
                //    int DISP_FLAG = objBL.CheckDipWeightItem(drdata["IT_CODE"].ToString().Trim());
                //    if (DISP_FLAG > 0)
                //    {

                //        if (drdata["OTH_DISP_FLAG"].ToString().Trim() != "1")
                //        {
                //            if (DISP_FLAG == 1)
                //            {
                //                MessageBox.Show("THIS TOKEN DISPATCH VERIFICATION NOT DONE");
                //                txtTokenNo.Text = "";
                //                txtTokenNo.Focus();
                //                AllReset();
                //                return;
                //            }
                //            else if (DISP_FLAG == 2)
                //            {
                //                MessageBox.Show("THIS TOKEN COMMERCIAL VERIFICATION NOT DONE");
                //                txtTokenNo.Text = "";
                //                txtTokenNo.Focus();
                //                AllReset();
                //                return;
                //            }
                //        }
                //    }
                //}
                //DataTable dt = objBL.getTruckForWeight();                             
                if (GWControl.OTH_AUDIT_LOG_IMPLEMENT == 1)
                {
                    int wkg, txtnumber;
                    int.TryParse(s, out wkg);
                    int.TryParse(txtTokenNo.Text.Trim(), out txtnumber);
                    if (wkg >= GWControl.OTH_AUDIT_LOG_MINIMUM_KG)
                    {
                        decimal Qtls = (decimal)wkg / 100;
                        GWControl.InsertAUDIT_TXN_OTHER(txtnumber.ToString(), "1", Qtls.ToString(), GWControl.KANTA_COUNTERNO.ToString(), Constr.currentuser, "0");
                        IsAuditLog = false;
                    }
                    else
                    {
                        MessageBox.Show("Weight Not Found");
                        txtTokenNo.Text = "";
                        txtTokenNo.Focus();
                        AllReset();
                        return;
                    }
                }
                if (GWControl.OTH_DOUBLE_STEP_VALIDATION_IMPLEMENT == 0)
                {
                    txtTruckNo.Text = drdata["oth_truck"].ToString().ToUpper().Trim();
                    txtTruckNo_Leave(txtTruckNo, new EventArgs());
                }
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }
            finally
            {
                txtTokenNo.Leave -= txtTokenNo_Leave;
                txtTokenNo.Leave += txtTokenNo_Leave;
            }
        }
        private void txtTokenNo_TextChanged(object sender, EventArgs e)
        {

        }
        private void btnSave_Click(object sender, EventArgs e)
        {
        RetryInsert:
            try
            {
                //_CardNo = "0";
                Decimal _BAGWEIGHT = 0;
                Decimal _BAGWEIGHTDIFF = 0;
                string _partyCode = " ";
                WFirst_Second = 0;
                if (validate())
                {
                    try
                    {
                        IsProceedPress = true;
                        this.Cursor = Cursors.WaitCursor;
                        lblError.Text = "";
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
                        _diff = 4;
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
                        timer1.Interval = 1000 * 2;
                        timer1willstart = 1;
                        timer1.Start();
                        return;
                    }
                    string _TempWeight = txtWeight.Text;
                    decimal twt;
                    decimal.TryParse(_TempWeight, out twt);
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
                        timer1.Interval = 1000 * 2;
                        timer1willstart = 1;
                        timer1.Start();
                        return;
                    }
                    #region Condition      
                    DataRow drtemp = objBL.getDataForWeight(txtTokenNo.Text.Trim());
                    if (drtemp == null)
                    {
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "THIS TOKEN NOT FOUND";
                        speaker.Speak(@"WAV\other\tokan jari nahi hua hai.wav");
                        if (timer2.Enabled)
                        {
                            timer2.Stop();
                        }
                        GreenBtnPrassed = false;
                        card = true;
                        soundlavel = 0;
                        Retry = 0;
                        timer1.Interval = 1000 * 2;
                        timer1willstart = 1;
                        timer1.Start();
                        return;
                    }
                    int ISCANCEL;
                    int.TryParse(drtemp["OTH_CANCEL"].ToString(), out ISCANCEL);
                    if (ISCANCEL > 0)
                    {
                        lblError.ForeColor = Color.Red;
                        speaker.Speak(@"WAV\other\Token Cancel.wav");
                        lblError.Text = "THIS TOKEN ALREADY CANCELED";
                        if (timer2.Enabled)
                        {
                            timer2.Stop();
                        }
                        GreenBtnPrassed = false;
                        card = true;
                        soundlavel = 0;
                        Retry = 0;
                        timer1.Interval = 1000 * 2;
                        timer1willstart = 1;
                        timer1.Start();
                        return;
                    }
                    decimal _GROSS, _TARE;
                    decimal.TryParse(drdata["OTH_GROSS"].ToString(), out _GROSS);
                    decimal.TryParse(drdata["OTH_TARE"].ToString(), out _TARE);
                    if (_GROSS > 0 && _TARE > 0)
                    {
                        speaker.Speak(@"WAV\other\Token Weighted.wav");
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "TRANSACTION ALREADY COMPLETED";
                        if (timer2.Enabled)
                        {
                            timer2.Stop();
                        }
                        GreenBtnPrassed = false;
                        card = true;
                        soundlavel = 0;
                        Retry = 0;
                        timer1.Interval = 1000 * 2;
                        timer1willstart = 1;
                        timer1.Start();
                        return;
                    }
                    if (_GROSS > 0 || _TARE > 0)
                    {
                        int DISP_FLAG = objBL.CheckDipWeightItem(drdata["IT_CODE"].ToString().Trim());
                        if (DISP_FLAG > 0)
                        {
                            if (drtemp["OTH_DISP_FLAG"].ToString().Trim() != "1")
                            {
                                if (DISP_FLAG == 1)
                                {
                                    speaker.Speak(@"WAV\other\exp1.wav");
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = "THIS TOKEN CL DISPATCH VERIFICATION NOT DONE";
                                    if (timer2.Enabled)
                                    {
                                        timer2.Stop();
                                    }
                                    GreenBtnPrassed = false;
                                    card = true;
                                    soundlavel = 0;
                                    Retry = 0;
                                    timer1.Interval = 1000 * 2;
                                    timer1willstart = 1;
                                    timer1.Start();
                                    return;
                                }
                                else if (DISP_FLAG == 2)
                                {
                                    speaker.Speak(@"WAV\other\exp2.wav");
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = "THIS TOKEN COMMERCIAL VERIFICATION NOT DONE";
                                    if (timer2.Enabled)
                                    {
                                        timer2.Stop();
                                    }
                                    GreenBtnPrassed = false;
                                    card = true;
                                    soundlavel = 0;
                                    Retry = 0;
                                    timer1.Interval = 1000 * 2;
                                    timer1willstart = 1;
                                    timer1.Start();
                                    return;
                                }
                                if (DISP_FLAG == 5)
                                {
                                    speaker.Speak(@"WAV\other\exp1.wav");
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = "THIS TOKEN FL DISPATCH VERIFICATION NOT DONE";
                                    if (timer2.Enabled)
                                    {
                                        timer2.Stop();
                                    }
                                    GreenBtnPrassed = false;
                                    card = true;
                                    soundlavel = 0;
                                    Retry = 0;
                                    timer1.Interval = 1000 * 2;
                                    timer1willstart = 1;
                                    timer1.Start();
                                    return;
                                }



                            }
                        }
                    }
                    double Weight = Convert.ToDouble(_TempWeight);
                    timer1.Stop();
                    int Inout = 1;
                    if (cbWeightmentType.SelectedItem.ToString().ToLower() == "outward")
                    {
                        Inout = 1;
                    }
                    else
                    {
                        Inout = 2;
                    }

                    if (Inout == 1)
                    {
                        if (_TARE == 0 && _GROSS > 0)
                        {
                            speaker.Speak(@"WAV\other\Outward Taul.wav");
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "OUTWARD GROSS DONE BEFORE TARE";
                            if (timer2.Enabled)
                            {
                                timer2.Stop();
                            }
                            GreenBtnPrassed = false;
                            card = true;
                            soundlavel = 0;
                            Retry = 0;
                            timer1.Interval = 1000 * 2;
                            timer1willstart = 1;
                            timer1.Start();
                            return;
                        }
                        else if (_TARE == 0 && _GROSS == 0)
                        {
                            Tweight = Weight.ToString();
                            TranType = 3;
                            WFirst_Second = 1;
                        }
                        else if (_TARE > 0 && _GROSS == 0)
                        {
                            Gweight = Weight.ToString();
                            TranType = 2;
                            WFirst_Second = 2;
                            if (_TARE > Convert.ToDecimal(Gweight))
                            {
                                speaker.Speak(@"WAV\other\Gross Tare Same wt.wav");
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "TARE WEIGHT SHOULD BE LESS THAN GROSS WEIGHT";
                                if (timer2.Enabled)
                                {
                                    timer2.Stop();
                                }
                                GreenBtnPrassed = false;
                                card = true;
                                soundlavel = 0;
                                Retry = 0;
                                timer1.Interval = 1000 * 2;
                                timer1willstart = 1;
                                timer1.Start();
                                return;
                            }
                        }
                    }
                    else
                    {
                        if (_TARE > 0 && _GROSS == 0)
                        {
                            speaker.Speak(@"WAV\other\Inword Taul.wav");
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "INWARD TARE DONE BEFORE GROSS";
                            if (timer2.Enabled)
                            {
                                timer2.Stop();
                            }
                            GreenBtnPrassed = false;
                            card = true;
                            soundlavel = 0;
                            Retry = 0;
                            timer1.Interval = 1000 * 2;
                            timer1willstart = 1;
                            timer1.Start();
                            return;
                        }
                        else if (_TARE == 0 && _GROSS == 0)
                        {
                            WFirst_Second = 1;
                            Gweight = Weight.ToString();
                            TranType = 2;
                        }
                        else if (_GROSS > 0 && _TARE == 0)
                        {
                            Tweight = Weight.ToString();
                            TranType = 3;
                            WFirst_Second = 2;
                            if (Convert.ToDecimal(Tweight) > _GROSS)
                            {
                                speaker.Speak(@"WAV\other\Gross Tare Same wt.wav");
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "GROSS WEIGHT SHOULD BE GREATER THAN TARE WEIGHT";
                                if (timer2.Enabled)
                                {
                                    timer2.Stop();
                                }
                                GreenBtnPrassed = false;
                                card = true;
                                soundlavel = 0;
                                Retry = 0;
                                timer1.Interval = 1000 * 2;
                                timer1willstart = 1;
                                timer1.Start();
                                return;
                            }
                        }
                    }
                    #endregion
                    int N50BAG, N100BAG;
                    int.TryParse(txt50kgBag.Text, out N50BAG);
                    int.TryParse(txt100Kgbag.Text, out N100BAG);
                    double challanwt;
                    double.TryParse(drtemp["oth_challanwt"].ToString(), out challanwt);
                    if ((_GROSS > 0 || _TARE > 0) && challanwt > 0)
                    {
                        double _GW = 0;
                        double _TW = 0;
                        if (_GROSS > 0)
                        {
                            _GW = Convert.ToDouble(_GROSS);
                            _TW = Convert.ToDouble(Tweight);
                        }
                        else
                        {
                            _GW = Convert.ToDouble(Gweight);
                            _TW = Convert.ToDouble(_TARE);
                        }
                        if (_GW > 0 && _TW > 0)
                        {
                            double _Nw = _GW - _TW;
                            double __Diff = _Nw - challanwt;
                            if (__Diff > KgWeightAllow)
                            {
                                speaker.Speak(@"WAV\other\Check Sugar Bag.wav");
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ABNORMAL  WEIGHT FOUND " + _Nw + "/ " + challanwt;
                                if (timer2.Enabled)
                                {
                                    timer2.Stop();
                                }
                                GreenBtnPrassed = false;
                                card = true;
                                soundlavel = 0;
                                Retry = 0;
                                timer1.Interval = 1000 * 2;
                                timer1willstart = 1;
                                timer1.Start();
                                return;
                            }
                        }
                    }
                    bool CheckVehicle = string.Equals(drtemp["OTHER_license"].ToString().Trim(), "AUTO_TOKEN", StringComparison.OrdinalIgnoreCase);
                    if (txtTruckNo.Text.Trim() == lblANPR1.Text.Trim())
                    {
                        CheckVehicle = true;
                    }
                    if (!CheckVehicle)
                    {
                        if (txtTruckNo.Text.Trim() == lblANPR2.Text.Trim())
                        {
                            CheckVehicle = true;
                        }
                    }
                    if (!CheckVehicle)
                    {
                        speaker.Speak(@"WAV\sahi se khadi kre.wav");
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "VEHICLE NOT MATCH WITH ANPR";
                        if (timer2.Enabled)
                        {
                            timer2.Stop();
                        }
                        GreenBtnPrassed = false;
                        card = true;
                        soundlavel = 0;
                        Retry = 0;
                        timer1.Interval = 1000 * 2;
                        timer1willstart = 1;
                        timer1.Start();
                        return;
                    }
                    DateTime TDate = VibrantLib.Classes.Constr.getDateTime();
                    bool aiCheckRequired = GWControl.KANTA_AI == 1 &&
                        ((TranType == 2 && GWControl.SALES_GROSS_AI_IMPLEMENT == 1) ||
                         (TranType == 3 && GWControl.SALES_TARE_AI_IMPLEMENT == 1));
                    string imageSuffix = aiCheckRequired ? "_" + Guid.NewGuid().ToString("N").Substring(0, 8) : "";
                    #region Image Save
                    FImagName = " "; BImagName = " ";
                    if (Retry == 0 || aiCheckRequired)
                    {
                        if (CameraMode == 1 || CameraMode == 3)
                        {
                            string[] anpripdata = GWControl.KANTA_CameraI_IP.Split(new Char[] { ':' });
                            FImagName = txtTokenNo.Text + "-" + TDate.ToString("yyyyMMdd_HHmmss") + imageSuffix + "OTHF.bmp";
                            //string OurResponse = httpCam.CaptureScreenCPWebRequest(FImagName, anpripdata[0], GWControl.KANTA_CameraI_User, GWControl.KANTA_CameraI_Pass);
                            string OurResponse = "";
                            SaveToPictures(mediaPlayer1, FImagName, out OurResponse);
                            if (OurResponse != "OK")
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = OurResponse;
                                FImagName = "";
                                //MessageBox.Show(lblError.Text);
                                speaker.Speak(@"WAV\contact to IT to repair camera.wav");
                                if (timer2.Enabled)
                                {
                                    timer2.Stop();
                                }
                                GreenBtnPrassed = false;
                                card = true;
                                soundlavel = 0;
                                Retry = 0;
                                timer1.Interval = 1000 * 2;
                                timer1willstart = 1;
                                timer1.Start();
                                return;
                            }
                        }
                        if (CameraMode == 2 || CameraMode == 3)
                        {
                            BImagName = txtTokenNo.Text + "-" + TDate.ToString("yyyyMMdd_HHmmss") + imageSuffix + "OTHB.bmp";
                            string[] anpripdata = GWControl.KANTA_CameraII_IP.Split(new Char[] { ':' });
                            // string OurResponse = httpCam.CaptureScreenCPWebRequest(BImagName, anpripdata[0], GWControl.KANTA_CameraII_User, GWControl.KANTA_CameraII_Pass);
                            string OurResponse = "";
                            SaveToPictures(mediaPlayer2, BImagName, out OurResponse);
                            if (OurResponse != "OK")
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = OurResponse;
                                FImagName = "";
                                //MessageBox.Show(lblError.Text);
                                speaker.Speak(@"WAV\contact to IT to repair camera.wav");
                                if (timer2.Enabled)
                                {
                                    timer2.Stop();
                                }
                                GreenBtnPrassed = false;
                                card = true;
                                soundlavel = 0;
                                Retry = 0;
                                timer1.Interval = 1000 * 2;
                                timer1willstart = 1;
                                timer1.Start();
                                return;
                            }
                        }
                    }
                    #endregion
                    if (aiCheckRequired && !CheckSalesAi(TranType))
                        return;
                    TDate = VibrantLib.Classes.Constr.getDateTime();
                    if (GWControl.OTH_CRUSHING_DATE_IMPLEMENT == 1)
                    {
                        if (!(TDate.TimeOfDay >= GWControl.CheDateTime))
                        {
                            TDate = TDate.AddDays(-1);
                        }
                    }
                    string TIME = TDate.ToString("HHmm");
                    string Party = " ";
                    string Address = " ";
                    string Narretion = " ";
                    string ManualToken = "0";
                    string Driver = " ";
                    int _NoofParty;
                    if (txtPartyName.Text.Trim().Length > 0) { Party = txtPartyName.Text.Trim(); }
                    if (txtAddress.Text.Trim().Length > 0) { Address = txtAddress.Text.Trim(); }
                    if (txtNarration.Text.Trim().Length > 0) { Narretion = txtNarration.Text.Trim(); }
                    if (txtPartyCode.Text.Trim().Length > 0)
                    {
                        _partyCode = txtPartyCode.Text.Trim();
                    }

                    if (txtDriverName.Text.Trim().Length > 0)
                    {
                        Driver = txtDriverName.Text.Trim();
                    }
                    int Labtest = 0;

                    int.TryParse(txtNoofParty.Text, out _NoofParty);
                    string Result = objBL.Proc_Call(drdata["oth_unit"].ToString(), txtItemCode.Text, txtTruckNo.Text.Trim(), TDate, TIME, TranType, Inout.ToString(), txtDriverMobile.Text, cbVehicleType.Text, txtTranspoter.Text, "0", GWControl.KANTA_COUNTERNO.ToString(), Constr.currentuser, _NoofParty, Party, Address, Narretion, Gweight, Tweight, txtTokenNo.Text, N50BAG.ToString(), N100BAG.ToString(), _BAGWEIGHT.ToString(), _BAGWEIGHTDIFF.ToString(), FImagName, BImagName, _partyCode.ToString(), ManualToken, Driver, DriverDl: txtDL.Text, CardNo: _CardNo);
                    if (Result.Length > 0)
                    {
                        SapTextWrite tw = new SapTextWrite();
                        int temp;
                        if (!int.TryParse(Result, out temp))
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "ERROR:" + Result.ToString();
                            if (timer2.Enabled)
                            {
                                timer2.Stop();
                            }
                            GreenBtnPrassed = false;
                            card = true;
                            soundlavel = 0;
                            Retry = 0;
                            timer1.Interval = 1000 * 2;
                            timer1willstart = 1;
                            timer1.Start();
                            return;
                        }
                        try
                        {
                            SyncSalesWeighment(drtemp, twt, TranType == 3, TDate, Narretion);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Weighment token " + txtTokenNo.Text.Trim() +
                                " was saved locally, but the Oracle sales update failed. " +
                                "Reconcile it manually; do not weigh the vehicle again.\n\n" + ex.Message,
                                "Oracle sales update failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        UpdateLastData();
                        Retry = 0;
                        //lblError.ForeColor = Color.Green;
                        //lblError.Text = "GROSS DONE GROSS SLIP NO IS " + Result;    
                        //string msg = tw.AppendOtherWeightOnSap(txtTokenNo.Text.Trim());
                        //if (msg != "done")
                        //{
                        //    MessageBox.Show(msg);
                        //}
                        panl1.Enabled = false;
                        panel2.Visible = true;
                        Wtvalue = true;
                        card = false;
                        IsReset = true;
                        GreenBtnPrassed = false;
                        btnSave.Enabled = false;
                        _PButtonClick = 0;
                        GWControl.GreenButtonPressed = 0;
                        speaker.Speak(@"WAV\other\Vehicle Weighted.wav");
                        LastValueTrafficLight = 99;
                        GWControl.UHFNO1 = "";
                        GWControl.UHFNO2 = "";
                        if (WFirst_Second == GWControl.OTH_WEIGHT_PRINT_MODE || GWControl.OTH_WEIGHT_PRINT_MODE == 3)
                        {
                            PrintImg _PRINT = new PrintImg(Result);
                            _PRINT.ShowDialog();
                        }
                        timer1.Interval = 1000 * 3;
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
        }

        private bool CheckSalesAi(int transactionType)
        {
            bool isGross = transactionType == 2;
            string reason = isGross ? "5" : "6";
            string tokenNo = txtTokenNo.Text.Trim().Replace("'", "''");
            try
            {
                if (GWControl.CheckAbnormalStatus_OTH(tokenNo, reason))
                    return RejectSalesAi("AI " + (isGross ? "GROSS" : "TARE") + " IS AWAITING APPROVAL (" + reason + ")");
                if (GWControl.CheckAbnormalAllow_Oth(tokenNo, reason))
                    return true;
                if (GWControl.CheckAbnormal_OTH(tokenNo, reason))
                    return RejectSalesAi("AI " + (isGross ? "GROSS" : "TARE") + " IS NOT APPROVED (" + reason + ")");
                if (CameraMode < 1 || CameraMode > 3)
                    return RejectSalesAi("AI CHECK REQUIRES A CONFIGURED CAMERA");

                string imageDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImgFileBackup");
                string frontImage = CameraMode == 1 || CameraMode == 3 ? Path.Combine(imageDirectory, FImagName) : "";
                string backImage = CameraMode == 2 || CameraMode == 3 ? Path.Combine(imageDirectory, BImagName) : "";
                lblError.ForeColor = Color.Red;
                lblError.Text = "AI CHECK IN PROGRESS";
                lblError.Refresh();
                SalesAiResult result = SalesWeighmentAi.CheckAsync(isGross ? "GROSS" : "TARE", frontImage, backImage)
                    .GetAwaiter().GetResult();
                if (result.IsSafe)
                    return true;

                string remark = string.IsNullOrWhiteSpace(result.Remark) ? "AI marked transaction unsafe" : result.Remark.Trim();
                if (remark.Length > 50)
                    remark = remark.Substring(0, 50);
                bool inserted = GWControl.InsertAbnormal_Oth(tokenNo, "0",
                    txtTruckNo.Text.Trim().Replace("'", "''"), GWControl.KANTA_COUNTERNO.ToString(),
                    "0", reason, remark.Replace("'", "''"));
                if (!inserted)
                    return RejectSalesAi("AI UNSAFE: FAILED TO RECORD ABNORMAL REASON " + reason);
                return RejectSalesAi("AI " + (isGross ? "GROSS" : "TARE") + " UNSAFE; APPROVAL REQUIRED (" + reason + "): " + remark);
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException ||
                ex is IOException || ex is UnauthorizedAccessException || ex is JsonException ||
                ex is InvalidOperationException || ex is ArgumentException || ex is FormatException ||
                ex is ConfigurationErrorsException)
            {
                return RejectSalesAi("AI CHECK FAILED: " + ex.Message);
            }
        }

        private bool RejectSalesAi(string message)
        {
            lblError.ForeColor = Color.Red;
            lblError.Text = message;
            if (timer2.Enabled)
                timer2.Stop();
            GreenBtnPrassed = false;
            card = true;
            soundlavel = 0;
            Retry = 0;
            timer1.Interval = 1000 * 2;
            timer1willstart = 1;
            timer1.Start();
            return false;
        }

        private void SyncSalesWeighment(DataRow tokenData, decimal weight, bool isTare, DateTime date, string narration)
        {
            bool isAutoToken = string.Equals(tokenData["OTHER_license"].ToString().Trim(), "AUTO_TOKEN", StringComparison.OrdinalIgnoreCase);
            string unit = tokenData["OTH_UNIT"].ToString().Trim();
            DataTable companies = objBL.getCompanyList();
            string factory = null;
            if (companies != null)
            {
                foreach (DataRow company in companies.Rows)
                {
                    if (string.Equals(company["C_CODE"].ToString().Trim(), unit, StringComparison.OrdinalIgnoreCase))
                    {
                        if (factory != null)
                            throw new InvalidOperationException("Multiple companies match unit " + unit + ".");
                        factory = company["C_NAME"].ToString().Trim();
                    }
                }
            }
            if (string.IsNullOrEmpty(factory))
                throw new InvalidOperationException("Company not found for unit " + unit + ".");

            string itemCode = tokenData["IT_CODE"].ToString().Trim();
            string item = objBL.getSCode(itemCode);
            if (string.IsNullOrWhiteSpace(item))
                throw new InvalidOperationException("Oracle item code is missing for item " + tokenData["IT_CODE"] + ".");
            bool isSugar = false;
            bool hasDeliveryOrder = false;
            if (!isAutoToken)
            {
                string sugarFlag = tokenData["IT_SUGAR_FLAG"].ToString().Trim();
                string igpFlag = objBL.getISIGPFLG(itemCode);
                if (sugarFlag != "0" && sugarFlag != "1")
                    throw new InvalidOperationException("Invalid sugar flag for item " + itemCode + ".");
                if (igpFlag != null)
                    igpFlag = igpFlag.Trim();
                if (igpFlag != "0" && igpFlag != "1")
                    throw new InvalidOperationException("Invalid IGP flag for item " + itemCode + ".");
                isSugar = sugarFlag == "1";
                hasDeliveryOrder = igpFlag == "1";
            }
            SalesOracleWeighmentSync.Record(tokenData, factory, item, isSugar, hasDeliveryOrder,
                decimal.Round(weight / 100m, 2, MidpointRounding.AwayFromZero), isTare, date, narration, Constr.currentuser);
        }







        void SaveToPictures(MediaPlayer m_Player, string sBmpPicFileName, out string msgerror)
        {
            msgerror = "";
            string filepathNew = @"ImgFileBackup/" + sBmpPicFileName;
            string filepath = AppDomain.CurrentDomain.BaseDirectory + "ImgFileBackup\\" + sBmpPicFileName;
            if (m_Player == null)
            {
                msgerror = "Video is not playing NULL";
                return;
            }
            if (!m_Player.IsPlaying)
            {
                msgerror = "Video is not playing";
                return;
            }
            bool ISCapture = m_Player.TakeSnapshot(0, filepath, 1280, 720);
            if (!ISCapture)
            {
                msgerror = "IMAGE NOT CAPTURE";
                return;
            }
            msgerror = "OK";
            return;
        }

        private void UpdateLastData()
        {
            lblLastToken.Text = txtTokenNo.Text.Trim();
            lblLastItem.Text = txtItemCode.Text.ToString().Trim() + "/" + txtItemName.Text.Trim();
            lblLastTruck.Text = txtTruckNo.Text.Trim();

            lblLastNarration.Text = txtNarration.Text.Trim();
            if (txtPartyCode.Text.Trim().Length > 0) { lbllASTParty.Text = txtPartyCode.Text.ToString().Trim() + "/" + txtPartyName.Text.Trim(); }
            else { lbllASTParty.Text = txtPartyName.Text.Trim(); }
            //if (cbWeightmentType.SelectedIndex == 0)
            //{
            //    lblLastGross.Text = txtWeight2.Text.Trim();
            //    lblLastTare.Text = txtWeight.Text.Trim();
            //}
            //else
            //{
            //    lblLastGross.Text = txtWeight.Text.Trim();
            //    lblLastTare.Text = txtWeight2.Text.Trim();
            //}
            DataRow dr = objBL.getDataForWeight(txtTokenNo.Text.Trim());
            if (dr != null)
            {
                lblLastGross.Text = Convert.ToDecimal(dr["OTH_GROSS"].ToString()).ToString("0.00");
                lblLastTare.Text = Convert.ToDecimal(dr["OTH_TARE"].ToString()).ToString("0.00");
            }
            lbllASTFinalWeight.Text = txtFinalWeight.Text.Trim();
        }


        private void CardFirst()
        {
            #region timer code
            _PButtonClick = 0;
            ISgreenButtonSpeak = false;
            //GWControl.SensorWFLG = 0;
            if (!soundplaying && !GreenBtnPrassed)
            {
                try
                {
                    timer1.Stop();
                    #region ANPR DATA
                    string Query = "select top(1) VehicleNumber from ANPR_Passages where deviceid = '" + DeviceID_1 + "' and len(VehicleNumber)>6 order by id desc";
                    string VehicleNO = VibrantLib.Classes.oracle.OracleDb.get_StringWL(Query, Constr.constr);

                    //VehicleNO = "Up16";
                    lblANPR1.Text = VehicleNO.ToString();

                    Query = "select top(1) VehicleNumber from ANPR_Passages where deviceid = '" + DeviceID_2 + "' and len(VehicleNumber)>6 order by id desc";
                    VehicleNO = VibrantLib.Classes.oracle.OracleDb.get_StringWL(Query, Constr.constr);
                    // VehicleNO = "Up17";
                    lblANPR2.Text = VehicleNO.ToString();

                    lblUHF.Text = "UHF=>" + GWControl.getUHFWT();

                    #endregion
                   
                    lblError.Text = "";
                    RED_LIGHT_ON = 1;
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
                        lblGrossWT.Text = TDouble + " KG";
                        txtWeight.Text = "0";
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
                    panl1.Enabled = true;
                    panel5.Visible = false;

                    if (GreenBtnPrassed)
                    {
                        return;
                    }
                    int _TEMPV = Convert.ToInt32(TempS) - Convert.ToInt32(PWt);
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
                            //Port1.DiscardInBuffer();
                            //Port1.DiscardOutBuffer();
                        }
                    }
                    PWt = TempS;
                    lblGrossWT.Text = TempS + "  KG";
                    if (CountSWt > 30 && TempS != "0")
                    {
                        GWControl.UHF_LIMIT = 100;
                        if (!card)
                        {
                            lblError.ForeColor = Color.YellowGreen;
                            lblError.Text = "KRIPYA KANTA KHALI KAREN";
                            speaker.Speak(@"WAV\kripya kanta khali karen.wav");
                            return;
                        }
                        //txtWeight.Text = (Convert.ToDouble(TempS) / 100).ToString("0.00");
                        txtWeight.Text = (Convert.ToDouble(TempS)).ToString("0");
                        lblGrossWT.ForeColor = Color.Green;
                        DisplaySugarWeight();
                        //min weight
                        if (Convert.ToInt32(TempS) < GWControl.SMART_MIN_WEIGHT)
                        {
                            return;
                        }
                        if (GWControl.GreenButtonPressed == 1)
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "GREEN BUTTON NOT WORKING!!!!";
                            speaker.Speak(@"WAV\GREEN_BUTTON_ISSUE.wav");
                            timer1.Interval = 1000 *3;
                            return;
                        }
                        bool IsConnected = true;
                        //string _cardnumber = smCard.getCardNumber(out IsConnected);
                        string _cardnumber = GWControl.getUHFWT();
                        if (autoTokenError.Length > 0)
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = autoTokenError;
                            return;
                        }
                        if (IsConnected && txtTokenNo.Text == "")
                        {
                            string cardnumber = _cardnumber;
                            if (cardnumber.Length > 1)
                            {
                                CardNo = cardnumber;
                                txtTokenNo.Text = "";
                                if (CardNo != null && CardNo != "")
                                {
                                    //_CardNo = AssCardNo.GetCardNo(CardNo);
                                    _CardNo = CardNo;
                                    // int _CardStatus = token.CheckCardStatus(CardNo);
                                    #region CARD FENCING
                                    //if (_CardStatus == 0)//Card Is free
                                    //{
                                    //    speaker.Speak(@"WAV\not issued card for weigh.wav");
                                    //    lblError.ForeColor = Color.Red;
                                    //    lblError.Text = "CARD NOT ISSUED (CARD STATUS IS ZERO)";
                                    //    CardNo = "";
                                    //    return;
                                    //}
                                    #endregion
                                    string CNo = objBL.checkTokenvalid(_CardNo);
                                    if (string.IsNullOrEmpty(CNo))
                                    {
                                        try
                                        {
                                            CNo = CreateAutoTokenForDetectedUhf(out _CardNo);
                                            if (!string.IsNullOrEmpty(CNo))
                                            {
                                                CardNo = _CardNo;
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            autoTokenError = "AUTO TOKEN ERROR: " + ex.Message + " - CLEAR THE WEIGHBRIDGE BEFORE RETRYING";
                                            lblError.ForeColor = Color.Red;
                                            lblError.Text = autoTokenError;
                                            CardNo = "";
                                            return;
                                        }
                                    }
                                    if (CNo == null || CNo == "")
                                    {
                                        speaker.Speak(@"WAV\CardAllRaedyWT.wav");
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "THIS CARD NOT FOUND IN PENDING TRAN.";
                                        CardNo = "";
                                        return;
                                    }
                                    else
                                    {
                                        txtTokenNo.Text = CNo;
                                        txtTokenNo_Leave(txtTokenNo, new EventArgs());
                                        txtTruckNo_Leave(txtTruckNo, new EventArgs());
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
                                if (IsProceedPress)
                                {
                                    DataRow drtemp = objBL.getDataForWeight(txtTokenNo.Text.Trim());
                                    if (drtemp == null)
                                    {
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "THIS TOKEN NOT FOUND";
                                        speaker.Speak(@"WAV\other\tokan jari nahi hua hai.wav");
                                        soundlavel = 0;
                                        timer1.Interval = 1000 * 2;
                                        return;
                                    }
                                    int ISCANCEL;
                                    int.TryParse(drtemp["OTH_CANCEL"].ToString(), out ISCANCEL);
                                    if (ISCANCEL > 0)
                                    {
                                        lblError.ForeColor = Color.Red;
                                        speaker.Speak(@"WAV\other\Token Cancel.wav");
                                        lblError.Text = "THIS TOKEN ALREADY CANCELED";
                                        soundlavel = 0;
                                        timer1.Interval = 1000 * 2;
                                        return;
                                    }
                                    decimal _GROSS, _TARE;
                                    decimal.TryParse(drdata["OTH_GROSS"].ToString(), out _GROSS);
                                    decimal.TryParse(drdata["OTH_TARE"].ToString(), out _TARE);
                                    if (_GROSS > 0 && _TARE > 0)
                                    {
                                        speaker.Speak(@"WAV\other\Token Weighted.wav");
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "TRANSACTION ALREADY COMPLETED";
                                        soundlavel = 0;
                                        timer1.Interval = 1000 * 2;
                                        return;
                                    }

                                    if (_GROSS > 0 || _TARE > 0)
                                    {
                                        int DISP_FLAG = objBL.CheckDipWeightItem(drdata["IT_CODE"].ToString().Trim());
                                        if (DISP_FLAG > 0)
                                        {
                                            if (drtemp["OTH_DISP_FLAG"].ToString().Trim() != "1")
                                            {
                                                if (DISP_FLAG == 1)
                                                {
                                                    speaker.Speak(@"WAV\other\exp1.wav");
                                                    lblError.ForeColor = Color.Red;
                                                    lblError.Text = "THIS TOKEN DISPATCH VERIFICATION NOT DONE";
                                                    soundlavel = 0;
                                                    timer1.Interval = 1000 * 2;
                                                    return;
                                                }
                                                else if (DISP_FLAG == 2)
                                                {
                                                    speaker.Speak(@"WAV\other\exp2.wav");
                                                    lblError.ForeColor = Color.Red;
                                                    lblError.Text = "THIS TOKEN COMMERCIAL VERIFICATION NOT DONE";
                                                    soundlavel = 0;
                                                    timer1.Interval = 1000 * 2;
                                                    return;

                                                }
                                            }
                                        }
                                    }
                                    string _TempWeight = txtWeight.Text;
                                    double Weight = Convert.ToDouble(_TempWeight);
                                    int Inout = 1;
                                    if (cbWeightmentType.SelectedItem.ToString().ToLower() == "outward")
                                    {
                                        Inout = 1;
                                    }
                                    else
                                    {
                                        Inout = 2;
                                    }
                                    if (Inout == 1)
                                    {
                                        if (_TARE == 0 && _GROSS > 0)
                                        {
                                            speaker.Speak(@"WAV\other\Outward Taul.wav");
                                            lblError.ForeColor = Color.Red;
                                            lblError.Text = "OUTWARD GROSS DONE BEFORE TARE";
                                            soundlavel = 0;
                                            timer1.Interval = 1000 * 2;
                                            return;
                                        }
                                        else if (_TARE == 0 && _GROSS == 0)
                                        {
                                            Tweight = Weight.ToString();
                                            TranType = 3;
                                            WFirst_Second = 1;
                                        }
                                        else if (_TARE > 0 && _GROSS == 0)
                                        {
                                            Gweight = Weight.ToString();
                                            TranType = 2;
                                            WFirst_Second = 2;
                                            if (_TARE > Convert.ToDecimal(Gweight))
                                            {
                                                speaker.Speak(@"WAV\other\Gross Tare Same wt.wav");
                                                lblError.ForeColor = Color.Red;
                                                lblError.Text = "GROSS WEIGHT SHOULD BE LESS THAN TARE WEIGHT";
                                                soundlavel = 0;
                                                timer1.Interval = 1000 * 2;
                                                return;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (_TARE > 0 && _GROSS == 0)
                                        {
                                            lblError.ForeColor = Color.Red;
                                            lblError.Text = "INWARD TARE DONE BEFORE GROSS";
                                            soundlavel = 0;
                                            timer1.Interval = 1000 * 2;
                                            return;
                                        }
                                        else if (_TARE == 0 && _GROSS == 0)
                                        {
                                            WFirst_Second = 1;
                                            Gweight = Weight.ToString();
                                            TranType = 2;
                                        }
                                        else if (_GROSS > 0 && _TARE == 0)
                                        {
                                            Tweight = Weight.ToString();
                                            TranType = 3;
                                            WFirst_Second = 2;
                                            if (Convert.ToDecimal(Tweight) > _GROSS)
                                            {
                                                speaker.Speak(@"WAV\other\Gross Tare Same wt.wav");
                                                lblError.ForeColor = Color.Red;
                                                lblError.Text = "GROSS WEIGHT SHOULD BE GREATER THAN TARE WEIGHT";
                                                soundlavel = 0;
                                                timer1.Interval = 1000 * 2;
                                                return;
                                            }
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
                                        s = txtWeight.Text;
                                    }
                                    double currentwt = Convert.ToDouble(TempS);
                                    currentwt = Math.Round(currentwt, 0);
                                    double _oldwt = Math.Round((Convert.ToDouble(txtWeight.Text)), 0);
                                    if (_oldwt != currentwt)
                                    {
                                        lblError.ForeColor = Color.Red;
                                        lblError.Text = "Weight Not Match" +
                                            "(" + txtWeight.Text + " Current " + currentwt + ")";
                                        timer1.Interval = 1000;
                                        soundlavel = 0;
                                        return;
                                    }
                                    soundlavel++;
                                    return;
                                }
                                if (string.IsNullOrEmpty(s) || (!Double.TryParse(s, out TDouble)))
                                {
                                    s = txtWeight.Text;
                                }
                                double b = Convert.ToDouble(txtWeight.Text) - Convert.ToDouble(s);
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
                        GWControl.UHF_LIMIT = 1;
                        lblGrossWT.ForeColor = Color.Red;
                        soundlavel = 0;
                    }
                    if (lblLastItem.Text.Trim().Length > 0 && Convert.ToInt32(TempS) == 0)
                    {
                        CountSWt = 500;
                    }
                    if (CountSWt > 20 && Convert.ToInt32(TempS) == 0 && Wtvalue == true)
                    {
                        autoTokenError = "";
                        groupBox3.Enabled = true;
                        panel2.Visible = true;
                        card = true;
                        AllReset();
                        txtTokenNo.Text = "";
                        IsProceedPress = false;
                        WFirst_Second = 0;
                        TranType = 0;
                        Gweight = "0"; Tweight = "0";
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
        #endregion

        private string CreateAutoTokenForDetectedUhf(out string uhfId)
        {
            uhfId = "";
            DataRow registration = null;
            string[] readings = { GWControl.UHFNO1, GWControl.UHFNO2 };
            foreach (string reading in readings)
            {
                if (string.IsNullOrEmpty(reading))
                    continue;

                registration = objAutoToken.GetAutoTokenByUHF(reading);
                if (registration != null)
                {
                    uhfId = reading;
                    break;
                }

                if (reading.Length > 26)
                {
                    for (int position = 0; position + 26 <= reading.Length; position += 26)
                    {
                        string candidate = reading.Substring(position, 26);
                        registration = objAutoToken.GetAutoTokenByUHF(candidate);
                        if (registration != null)
                        {
                            uhfId = candidate;
                            break;
                        }
                    }
                    if (registration != null)
                        break;
                }
            }

            if (registration == null)
                return "";

            string pendingToken = objBL.checkTokenvalid(uhfId);
            if (!string.IsNullOrEmpty(pendingToken))
                return pendingToken;

            string vehicleNo = registration["AT_VEHICLE_NO"].ToString().Trim();
            string itemCode = registration["AT_ITEM_CODE"].ToString().Trim();
            if (vehicleNo.Length == 0 || itemCode.Length == 0)
                throw new InvalidOperationException("The registration has no vehicle or item");

            string direction = objBL.getItemInOutFLG(itemCode).Trim();
            if (direction != "1" && direction != "2")
                throw new InvalidOperationException("The registered item has an invalid transaction direction");

            DateTime transactionDate = Constr.getDateTime();
            string time = transactionDate.ToString("HHmm");
            if (GWControl.OTH_CRUSHING_DATE_IMPLEMENT == 1 && transactionDate.TimeOfDay < GWControl.CheDateTime)
                transactionDate = transactionDate.AddDays(-1);

            string result = objBL.Proc_Call(
                "1", itemCode, vehicleNo, transactionDate, time, 1, direction,
                "9999999999", "NA", "NA", "0", GWControl.KANTA_COUNTERNO.ToString(),
                Constr.currentuser, 0, PressmudRef: "0", Driver: "AUTO TOKEN",
                DriverDl: "NA", CardNo: uhfId);

            int tokenNumber;
            if (!int.TryParse(result, out tokenNumber) || tokenNumber <= 0)
                throw new InvalidOperationException("Token creation failed: " + result);

            string supplier = direction == "1" ? "AutoOut" : "AutoIn";
            string query = "update VIB_OTHER_CANE set OTHER_IGP='AUTO',OTHER_license='AUTO_TOKEN',oth_gate='GATE – 1',oth_trans='1',OTH_ADD='AUTO TOKEN REGISTRATION',OTH_PARTY_NAME='AUTO TOKEN VEHICLE',OTH_SUPPLIER='" + supplier + "',oth_GateRemark='AUTOMATICALLY CREATED FROM AUTO TOKEN',OTH_OT_CUSTOMER='AUTO',OTH_OT_TRANS='NA',OTH_CHALLANWT='0' where OTH_NO=" + tokenNumber;
            if (OracleDb.ExecuteNonQuery(query, Constr.constr) != 1)
                throw new InvalidOperationException("Could not update auto token " + tokenNumber);

            pendingToken = objBL.checkTokenvalid(uhfId);
            int validatedTokenNumber;
            if (!int.TryParse(pendingToken, out validatedTokenNumber) || validatedTokenNumber != tokenNumber)
                throw new InvalidOperationException("Created token " + tokenNumber + " could not be revalidated for UHF " + uhfId);

            return pendingToken;
        }

        #region SimpleEvent
        private void WeightRead_Tick(object sender, EventArgs e)
        {
            if (GWControl.DEVLOPMENT_MODE == 1)
            {
                StreamReader sr = new StreamReader("weight.txt");
                s = sr.ReadToEnd();
                sr.Close();
            }
            timer1.Interval = 100;
            //s = "09980";
            if (s != null && s != "")
            {
                CardFirst();
            }
            //getControllerData();
        }
        public static void SendText(string txt)
        {
            try
            {
                if (client_Controller != null && client_Controller.Connected)
                {
                    string command = txt;
                    byte[] data = Encoding.ASCII.GetBytes(command);
                    stream_Controller.WriteAsync(data, 0, data.Length);
                    stream_Controller.FlushAsync();
                }
            }
            catch (Exception ex)
            {
            }
        }
        private void port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                digitizer.getWeight(port, GWControl.KANTA_DIGITIZERTYPE, out s);
                LastWeigtReadTime = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));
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
            if (txtItemCode.Text == "")
            {
                errorProvider1.SetError(txtItemCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtItemName.Text == "")
            {
                errorProvider1.SetError(txtItemCode, "Enter Valid Center");
                isvalidate = false;
            }
            if (txtTokenNo.Text == "")
            {
                errorProvider1.SetError(txtTokenNo, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTruckNo.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTruckNo, "Cannot Be Blank");
                isvalidate = false;
            }
            if (cbVehicleType.SelectedIndex <= 0)
            {
                errorProvider1.SetError(cbVehicleType, "Cannot Be Blank");
                isvalidate = false;
            }
            if (cbWeightmentType.Text == "")
            {
                errorProvider1.SetError(cbWeightmentType, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtDriverMobile.Text == "")
            {
                errorProvider1.SetError(txtDriverMobile, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtDriverMobile.Text.Length != 10)
            {
                errorProvider1.SetError(txtDriverMobile, "Mobile Should be 10 digit");
                isvalidate = false;
            }
            if (txtDL.Text == "")
            {
                errorProvider1.SetError(txtDL, "Cannot Be Blank");
                isvalidate = false;
            }

            if (txtDriverName.Text == "")
            {
                errorProvider1.SetError(txtDriverName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTrans.Text == "")
            {
                errorProvider1.SetError(txtTrans, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTranspoter.Text == "")
            {
                errorProvider1.SetError(txtTrans, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtPartyCode.Text == "")
            {
                errorProvider1.SetError(txtPartyCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtPartyName.Text == "")
            {
                errorProvider1.SetError(txtPartyCode, "Cannot Be Blank");
                isvalidate = false;
            }
            return isvalidate;
        }

        public void AllReset()
        {
            txtIGPNO.Text = "";
            txtNoofParty.Text = "";
            txtDriverName.Text = "";
            txtTokenRemak.Text = "";
            txtAddress.Text = "";
            txtItemCode.Text = "";
            txtItemName.Text = "";
            txtWeight.Text = "";
            txtPartyName.Text = "";
            txtPartyCode.Text = "";
            txtNarration.Text = "";
            lblSugarWeight.Text = "";
            PSugar.Visible = false;
            cbType.SelectedIndex = -1;
            lblWeight.Visible = true;
            lblGrossWeight.Visible = false;
            lblTareWeight.Visible = false;
            lblWeight2.Visible = true;
            lblGrossWeight2.Visible = false;
            lblTareWeight2.Visible = false;
            txtWeight2.Text = "";
            txtFinalWeight.Text = "";
            txtTranspoter.Text = "";
            txtTrans.Text = "";
            txtDriverMobile.Text = "";
            cbVehicleType.SelectedIndex = 0;
            txtDL.Text = "";
            txtTareTime.Text = "";
            txtGrossTime.Text = "";
            txtSupOneTime.Text = "";
            txtTransOneTime.Text = "";
            txtTruckNo.Text = "";

        }

        private void GrossWeighment_FormClosed(object sender, FormClosedEventArgs e)
        {
            isFormClose = true;
            port.Close();

        }

        private void cbTruckNO_Leave(object sender, EventArgs e)
        {

        }

        private void cbTruckNO_SelectedIndexChanged(object sender, EventArgs e)
        {
            AllReset();
        }



        private void txtPartyCode_TextChanged(object sender, EventArgs e)
        {
            // txtPartyName.Text = "";
        }

        void txtPartyHelp()
        {
            //DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT VD_CODE,VD_NAME FROM VIB_OTH_VENDOR ORDER BY VD_CODE", Constr.constr);
            //helpdialog hvr = new helpdialog(dtHelp, txtPartyCode, 1);
            //hvr.ShowDialog();
        }

        private void txtPartyCode_DoubleClick(object sender, EventArgs e)
        {
            txtPartyHelp();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtTokenReprint.Text.Trim().Length > 0)
            {
                string Query = "SELECT * FROM VIEW_OTH_WEIGHT_PRINT where OTH_NO='" + txtTokenReprint.Text.Trim() + "'";
                DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                if (PurchyData != null && PurchyData.Rows.Count == 0)
                {
                    MessageBox.Show("Data Not Found");
                    return;
                }
                GWControl Ctrl = new GWControl();
                Ctrl.GetPurchyData(52, PurchyData);
            }
        }

        private void txtTruckNo_TextChanged(object sender, EventArgs e)
        {
            AllReset();
        }

        private void txtTruckNo_Leave(object sender, EventArgs e)
        {
            try
            {
                txtTruckNo.Leave -= txtTruckNo_Leave;
                if (txtTruckNo.Text.Trim().Length > 0)
                {
                    if (txtTruckNo.Text.Trim().ToUpper().Trim() == drdata["oth_truck"].ToString().ToUpper().Trim())
                    {
                        txtItemCode.Text = drdata["IT_CODE"].ToString().Trim();
                        txtItemName.Text = drdata["IT_DESC"].ToString().Trim();
                        txtNarration.Text = drdata["OTH_NARRATION"].ToString().Trim();
                        txtPartyName.Text = drdata["oth_party_name"].ToString().Trim();
                        txt50kgBag.Text = drdata["OTH_50_BAGS"].ToString().Trim();
                        txt100Kgbag.Text = drdata["OTH_100_BAGS"].ToString().Trim();
                        txtDriverName.Text = drdata["oth_driver"].ToString().Trim();
                        txtTokenRemak.Text = drdata["oth_GateRemark"].ToString().Trim();
                        txtIGPNO.Text = drdata["OTHER_IGP"].ToString().Trim();
                        txtDriverMobile.Text = drdata["OTH_DRIVERMOB"].ToString().Trim();
                        txtTrans.Text = drdata["oth_trans"].ToString().Trim();
                        txtTranspoter.Text = drdata["OTH_TRANSPORTER"].ToString().Trim();
                        cbVehicleType.Text = drdata["OTH_VEHICLE"].ToString().Trim();
                        txtDL.Text = drdata["oth_driverdl"].ToString().Trim();
                        txtSupOneTime.Text = drdata["OTH_OT_CUSTOMER"].ToString().Trim();
                        txtTransOneTime.Text = drdata["OTH_OT_TRANS"].ToString().Trim();
                        if (drdata["GrossTime"].ToString().Trim().Length > 5)
                        {
                            txtGrossTime.Text = "Gross Time: " + drdata["GrossTime"].ToString().Trim();
                        }
                        if (drdata["TareTime"].ToString().Trim().Length > 5)
                        {
                            txtTareTime.Text = "Tare Time: " + drdata["TareTime"].ToString().Trim();
                        }
                        int Inout = 1;
                        if (drdata["OTH_WMNT_TYPE"].ToString().ToLower() == "1")
                        {
                            Inout = 1;
                        }
                        else
                        {
                            Inout = 2;
                        }

                        if (GWControl.OTH_PARTY_MASTER_IMPLEMENT == 1)
                        {
                            txtPartyCode.Text = drdata["OTH_SUPPLIER"].ToString().Trim();
                            txtPartyName.Text = objBL.getPartyName(txtPartyCode.Text.Trim(), Inout.ToString());
                            txtPartyCode.ReadOnly = false;
                            txtPartyName.ReadOnly = true;
                            // txtAddress.Text = objBL.getPartyAddress(txtPartyCode.Text.Trim(), Inout.ToString());
                            txtAddress.Text = drdata["OTH_ADD"].ToString().Trim();
                        }
                        else
                        {
                            txtPartyName.Text = drdata["OTH_PARTY_NAME"].ToString().Trim();
                            txtAddress.Text = drdata["OTH_ADD"].ToString().Trim();
                            txtPartyCode.ReadOnly = true;
                            txtPartyName.ReadOnly = false;
                        }
                        decimal _GROSS, _TARE;
                        decimal.TryParse(drdata["OTH_GROSS"].ToString(), out _GROSS);
                        decimal.TryParse(drdata["OTH_TARE"].ToString(), out _TARE);
                        int _noparty;
                        txtNoofParty.Text = drdata["oth_no_party"].ToString();
                        //int.TryParse(txtNoofParty.Text, out _noparty);
                        //if (_GROSS > 0 || _TARE > 0)
                        //{
                        //    if (_noparty == 0)
                        //    {
                        //        txtNoofParty.Text = "1";
                        //    }
                        //}
                        if (drdata["OTH_WMNT_TYPE"].ToString() == "1")
                        {
                            cbWeightmentType.SelectedIndex = 0;
                            if (_TARE > 0)
                            {
                                lblWeight.Visible = false;
                                lblGrossWeight.Visible = true;
                                lblTareWeight.Visible = false;

                                lblWeight2.Visible = false;
                                lblGrossWeight2.Visible = false;
                                lblTareWeight2.Visible = true;
                                txtWeight2.Text = _TARE.ToString("0");

                            }
                            else
                            {
                                lblWeight.Visible = false;
                                lblGrossWeight.Visible = false;
                                lblTareWeight.Visible = true;

                                lblWeight2.Visible = false;
                                lblGrossWeight2.Visible = true;
                                lblTareWeight2.Visible = false;
                                txtWeight2.Text = "0";
                            }
                        }
                        else
                        {
                            cbWeightmentType.SelectedIndex = 1;
                            if (_GROSS > 0)
                            {
                                lblWeight.Visible = false;
                                lblGrossWeight.Visible = false;
                                lblTareWeight.Visible = true;

                                lblWeight2.Visible = false;
                                lblGrossWeight2.Visible = true;
                                lblTareWeight2.Visible = false;
                                txtWeight2.Text = _GROSS.ToString("0");
                            }
                            else
                            {
                                lblWeight.Visible = false;
                                lblGrossWeight.Visible = true;
                                lblTareWeight.Visible = false;

                                lblWeight2.Visible = false;
                                lblGrossWeight2.Visible = false;
                                lblTareWeight2.Visible = true;
                                txtWeight2.Text = "0";
                            }
                        }
                        if (drdata["IT_SUGAR_FLAG"].ToString() == "1" && _TARE > 0)
                        {
                            PSugar.Visible = true;
                            cbType.SelectedIndex = 0;
                            txt50kgBag.Text = "0";
                            txt100Kgbag.Text = "0";
                        }
                        else
                        {
                            PSugar.Visible = false;
                            cbType.SelectedIndex = -1;
                            txt50kgBag.Text = "";
                            txt100Kgbag.Text = "";
                        }
                        string FIMGName = drdata["OTH_TR_FIMG"].ToString().Trim().Length > drdata["OTH_GR_FIMG"].ToString().Trim().Length ? drdata["OTH_TR_FIMG"].ToString().Trim() : drdata["OTH_GR_FIMG"].ToString().Trim();
                        string BIMGName = drdata["OTH_TR_BIMG"].ToString().Trim().Length > drdata["OTH_GR_BIMG"].ToString().Trim().Length ? drdata["OTH_TR_BIMG"].ToString().Trim() : drdata["OTH_GR_BIMG"].ToString().Trim();
                        try
                        {
                            if (FIMGName.Length > 5)
                            {
                                //PBTF.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, FIMGName));
                                //PBTF.SizeMode = PictureBoxSizeMode.StretchImage;
                            }
                            if (BIMGName.Length > 5)
                            {
                                //PBTB.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, BIMGName));
                                //PBTB.SizeMode = PictureBoxSizeMode.StretchImage;
                            }
                            lblLastTranDate.Text = "";
                            lblLastTareWeight.Text = "";
                            DataRow drLast = objBL.getLastTareWeight(txtTruckNo.Text.Trim().ToUpper().Trim());
                            if (drLast != null)
                            {
                                decimal _tareW;
                                decimal.TryParse(drLast["oth_tare"].ToString(), out _tareW);
                                lblLastTranDate.Text = drLast["tare_date"].ToString();
                                lblLastTareWeight.Text = _tareW.ToString("0");
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                    else
                    {
                        MessageBox.Show("Truck No Not Match");
                        txtTruckNo.Text = "";
                        txtTruckNo.Focus();
                    }
                }

            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }
            finally
            {
                txtTruckNo.Leave -= txtTruckNo_Leave;
                txtTruckNo.Leave += txtTruckNo_Leave;
            }
        }

        private void TraficLightControl()
        {
            try
            {
                if (RED_LIGHT_ON == 1)
                {
                    if (LastValueTrafficLight != RED_LIGHT_ON)
                    {
                        //frmMain.SendText("%");
                        SendText("%");
                    }
                    LastValueTrafficLight = RED_LIGHT_ON;
                }
                else
                {
                    if (LastValueTrafficLight != RED_LIGHT_ON)
                    {
                        //frmMain.SendText("@");
                        SendText("@");
                    }
                    LastValueTrafficLight = RED_LIGHT_ON;
                }
            }
            catch (Exception ex)
            {

            }
        }



        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }


        void DisplaySugarWeight()
        {
            if (GWControl.OTH_DISPLAY_SUGAR_BAG_WEIGHT == 1 && txt50kgBag.Visible == true)
            {
                decimal _TARE;
                decimal.TryParse(drdata["OTH_TARE"].ToString(), out _TARE);
                int N50BAG, N100BAG;
                int.TryParse(txt50kgBag.Text, out N50BAG);
                int.TryParse(txt100Kgbag.Text, out N100BAG);
                decimal Gross;
                decimal.TryParse(txtWeight.Text, out Gross);
                if (Gross <= 0) { return; }
                decimal Fweight = Gross - _TARE;
                int B50WS = N50BAG * 50;
                int B100WS = N100BAG * 50;
                int SugarW = B50WS + B100WS;
                int B50W = (int)(N50BAG * GWControl.OTH_PP_50_KG_BAG_WEIGHT_IN_GRAM) / 1000;
                if (GWControl.FACTORY_CODE == 55 && txtItemCode.Text.Trim() == "32")
                {
                    B50W = (int)(N50BAG * GWControl.OTH_PP_50_KG_BAG_WEIGHT_IN_GRAM_2) / 1000;
                }
                int B100W = (int)(N100BAG * GWControl.OTH_PP_100_KG_BAG_WEIGHT_IN_GRAM) / 1000;
                int BagTWeight = B50W + B100W;
                int SweightWBag = SugarW + BagTWeight;
                decimal diff = (Fweight * 100) - SweightWBag;
                //lblSugarWeight.Text = "Sugar Weight=>" + SugarW + " BagWeight=>" + BagTWeight + " SugarWeightWBag=>" + SweightWBag + " NetWeight=>" + (Fweight * 100) + " Diff=>" + diff;
                lblSugarWeight.Text = "SugarWeightWBag=> " + SweightWBag + " NetWeight=> " + Convert.ToInt32((Fweight * 100)) + " Diff=> " + Convert.ToInt32(diff);
            }
            decimal _First, _Second;
            decimal.TryParse(txtWeight.Text, out _First);
            decimal.TryParse(txtWeight2.Text, out _Second);
            if (_First > 0 && _Second > 0)
            {
                decimal Final = 0;
                if (cbWeightmentType.SelectedIndex == 0)
                {
                    Final = _First - _Second;
                }
                else
                {
                    Final = _Second - _First;
                }
                if (Final > 0)
                {
                    txtFinalWeight.Text = Final.ToString("0");
                }
            }
        }


        private void timer2_Tick(object sender, EventArgs e)
        {
            // getControllerData();
            if (GWControl.OTHER_SENSOR_IMPLEMENT == 1 && GWControl.KANTA_TOKWB == 1)
            {
                if (GWControl.SensorWFLG != 1)
                {
                    speaker.Speak(@"WAV\sahi se khadi kre.wav");
                    lblError.ForeColor = Color.Red;
                    lblError.Text = "VEHICLE SAHI SE KHADI KARE";
                    timer2.Stop();
                    timer1.Interval = 1000 * 2;
                    timer1willstart = 1;
                    timer1.Start();
                    return;
                }
            }
            _PButtonClick = GWControl.GreenButtonPressed;
            if (_PButtonClick == 1& ISgreenButtonSpeak)
            {
                if (playingplayer != null) playingplayer.Stop();
                speaker.Speak(@"WAV\bell.wav");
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
            try
            {
                timer2.Stop();
                lblError.Text = "Timer 2 Started";
                //bool IsConnected = false;              
                //if (IsConnected)
                //{
                //    string cardnumber = _cardnumber;
                //    if (CardNo == "" || cardnumber.Length == 0)
                //    {
                //        lblError.ForeColor = Color.Red;
                //        lblError.Text = "CARD NOT FOUND IN TIMER 2";
                //        timer1.Interval = 1000 * 2;
                //        AllReset();
                //        txtTokenNo.Text = "";
                //        soundlavel = 0;
                //        timer1willstart = 1;
                //        timer1.Start();
                //        return;
                //    }
                //}
                int _diff = Convert.ToInt32(DateTime.Now.ToString("HHmmss")) - LastWeigtReadTime;
                if (GWControl.DEVLOPMENT_MODE == 1)
                {
                    _diff = 0;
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
                if (PWt == s || s == "")
                {
                    CountSWt++;
                    CountSWt = CountSWt > 500 ? 500 : CountSWt;
                }
                else
                {
                    if (GWControl.DEVLOPMENT_MODE == 0)
                    {
                        CountSWt = 0;
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "WEIGHT NOT MATCH IN TIMER 2";
                        timer1.Interval = 1000 * 2;
                        timer1willstart = 1;
                        timer1.Start();
                        return;
                    }

                }
                Application.DoEvents();
                if (s == "")
                {
                    s = txtWeight.Text;
                }
                double b = Convert.ToDouble(txtWeight.Text) - Convert.ToDouble(s);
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
                        return;
                    }
                }
                if (!soundplaying)
                {
                    if (getVoiceFlag())
                    {
                        speaker.Speak(@"WAV\press green button for acceptance.wav");
                        if (!ISgreenButtonSpeak)
                        {
                            Thread.Sleep(1000 * 2);
                        }
                        ISgreenButtonSpeak = true;
                    }
                }
                timer2.Start();
            }
            catch (Exception ex)
            {
                if (!soundplaying)
                {
                    speaker.Speak(@"WAV\press green button for acceptance.wav");
                    ISgreenButtonSpeak = true;
                }
                if (txtTokenNo != null && txtTokenNo.Text.Trim().Length > 0)
                {
                    timer2.Start();
                }

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string SoundLoc = @"WAV\other\Gross Tare Same wt.wav";
            if (!File.Exists(SoundLoc))
            {
                MessageBox.Show(SoundLoc);
            }
            speaker.Speak(SoundLoc);
            return;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void txtTrans_Leave(object sender, EventArgs e)
        {
            if (txtTrans.Text.Trim().Length > 0)
            {
                txtTranspoter.Text = objBL.getTransName(txtTrans.Text.Trim());
                if (txtTranspoter.Text.Trim().Length == 0)
                {
                    txtTrans.Text = "";
                }
            }
        }

        private void txtTrans_TextChanged(object sender, EventArgs e)
        {
            txtTranspoter.Text = "";
        }

        private void txtPartyCode_TextChanged_1(object sender, EventArgs e)
        {
            txtPartyName.Text = "";
        }

        private void txtPartyCode_Leave(object sender, EventArgs e)
        {
            int Inout = 1;
            if (cbWeightmentType.SelectedItem.ToString().ToLower() == "outward")
            {
                Inout = 1;
            }
            else
            {
                Inout = 2;
            }
            if (txtPartyCode.Text.Trim().Length > 0)
            {
                txtPartyName.Text = objBL.getPartyName(txtPartyCode.Text.Trim(), Inout.ToString());
                // txtAddress.Text = objBL.getPartyAddress(txtPartyCode.Text.Trim(), Inout.ToString());
                if (txtPartyName.Text.Trim().Length == 0)
                {
                    txtPartyCode.Text = "";
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //_PButtonClick = 1;
        }

        private void label38_Click(object sender, EventArgs e)
        {

        }

        public Oth_SugarWeightSmart()
        {
            GWControl.SetData(0);
            InitializeComponent();
        }


        public bool getVoiceFlag()
        {
            int _diffVoice = Convert.ToInt32(DateTime.Now.ToString("HHmmss")) - LastVoiceTime;
            if (_diffVoice > 15 || _diffVoice < 0)
            {
                LastVoiceTime = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));
                return true;
            }
            return false;

        }




        #endregion

        #region  NotUsed
        private void btnDelete_Click(object sender, EventArgs e)
        {
            int WCO;
            int.TryParse(s, out WCO);
            if (WCO == 0)
            {
                this.Close();
            }
        }
        #endregion
    }
}
