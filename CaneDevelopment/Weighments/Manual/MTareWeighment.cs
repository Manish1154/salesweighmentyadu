using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
//using System.Media;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Classes.Weighment;
using VibrantLib.Speech;
using VibrantLib.utility;

namespace CaneDevelopment.Weighment
{
    public partial class MTareWeighment : SForm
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
        VibrantLib.Classes.Weighment.PurTokenCaneWt Token1 = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        Speaker speaker = new Speaker();
        //SoundPlayer playingplayer = null;
        Uri Cam1; Uri Cam2; VibrantLib.Server.Command cmd = null;
        System.IO.StreamReader fileToPrint;
        System.Drawing.Font printFont;
        #endregion

        #region Variable Creation
        int LastWeigtReadTime = 0;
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
        public static bool IsAuditLog = true, IsReset = false;
        string ChallanNumber = "";
        public static bool ReadWeightflg = false;
        public static bool F10KeyPress = false;
        public static int F10KeyPressCounter = 0;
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
                // speaker.Speak(@"WAV\contact to IT to repair camera.wav");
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
            if (GWControl.KANTA_XP_SYSTEM == 1)
            {
                System.IO.File.WriteAllText("vibclose.txt", "ok");
            }
            lblPort.Text = "WEIGHTPORT:" + GWControl.KANTA_WEIGHTPORTNAME.ToString() + "   LPT:" + GWControl.KANTA_LPTCENTRE.ToString();
            string Mess = "";
            try
            {
                san_form1.start();
                Wtvalue = true;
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
            if (GWControl.CENTRE_TARE_UNLOAD_MST == 1)
            {
                cbUnloadType.Enabled = true;
                DataSet dt = t.getUnloadMSt();
                if (dt == null || dt.Tables[0].Rows.Count <= 0)
                {
                    MessageBox.Show("Unload Master Not Found ");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
                }
                cbUnloadType.DataSource = dt.Tables[0];
                cbUnloadType.DisplayMember = "Name";
                cbUnloadType.ValueMember = "Code";
                cbUnloadType.SelectedIndex = -1;
            }
            else
            {
                cbUnloadType.Enabled = false;
            }

            if (GWControl.F10_ACTIVE == 1)
            {
                this.KeyDown += MTareWeighment_KeyDown;
            }
            else
            {
                this.KeyDown -= MTareWeighment_KeyDown;
            }
            BoldControlText();
        }

        private void ResizeVLC()
        {
            axVLCPlugin21.Size = new Size(275, 250);
            axVLCPlugin22.Size = new Size(275, 250);
            // axVLCPlugin21.video.aspectRatio = "16:10";
            axVLCPlugin21.Location = new Point(730, 35);
            axVLCPlugin22.Location = new Point(1015, 36);
            pictureBox2.Location = new Point(812, 300);
            pictureBox3.Location = new Point(996, 300);
        }

        private void MTareWeighment_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F10)
            {
                F10KeyPress = true;
                this.KeyDown -= MTareWeighment_KeyDown;
                btnSave_Click(btnSave, new EventArgs());
                this.KeyDown += MTareWeighment_KeyDown;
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
                        //if (tt.Name == "txtTruckNo")
                        //{
                        //    int a = 10;
                        //}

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
                        else
                        {
                            if (tt.ReadOnly == false)
                            {
                                tt.ForeColor = Color.Black;
                                tt.BackColor = Color.LightYellow;
                                tt.TabStop = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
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


                    //if (txtTareWt.Text.Trim() == "0" || txtTareWt.Text.Trim() == "" || txtTareWt.Text.Trim() == "0.00")
                    //{
                    //    lblError.ForeColor = Color.Red;
                    //    lblError.Text = "WEIGHT NOT FOUND";
                    //    MessageBox.Show(lblError.Text);
                    //    return;
                    //}
                    decimal twt;
                    decimal.TryParse(txtTareWt.Text.Trim(), out twt);
                    if (twt <= 0)
                    {
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "WEIGHT NOT FOUND";
                        MessageBox.Show(lblError.Text);
                        return;
                    }
                    if (lblTAREWT.ForeColor != Color.Green)
                    {
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "PLEASE WAIT FOR STABLE WEIGHT";
                        MessageBox.Show(lblError.Text);
                        return;
                    }
                    if (Convert.ToDecimal(txtTareWt.Text.Trim()) >= Convert.ToDecimal(txtGrossWT.Text.Trim()))
                    {
                        // speaker.Speak(@"WAV\over weight.wav");
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "TARE WEIGHT GREATER THAN GROSS WEIGHT ";
                        MessageBox.Show(lblError.Text);
                        return;
                    }

                    if (GWControl.CENTRE_GROSS_TO_TARE_TIME_CHECK_IMPLEMENT > 0)
                    {
                        if (GWControl.CENTRE_GROSS_TO_TARE_TIME_CHECK_IMPLEMENT == 1)
                        {
                            if (GWControl.CheckAbnormalStatus("2", txtGatePass.Text.Trim(), "6"))
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALREADY TAG WITH  REASON(6)  \"MIN TIME GAP BETWEEN GROSS TARE TIME - RECEIPT\"";
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                            if (GWControl.CheckAbnormalStatus("2", txtGatePass.Text.Trim(), "7"))
                            {
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALREADY TAG WITH  REASON(7)  \"MAX TIME GAP BETWEEN GROSS TARE TIME - RECEIPT\"";
                                MessageBox.Show(lblError.Text);

                                return;
                            }
                        }
                        string DiffMin = "0"; int reason = 0;
                        if (!t.CheckValidDiffTokenToGr(GroDatetime, txtGatePass.Text, txtModeOfSupp.Text, txtCounterNo.Text, txtTruckNo.Text, txtCenterCode.Text, out DiffMin, out reason))
                        {
                            //int AllowToken = GWControl.SetData(254);
                            //if (AllowToken.ToString() != txtToken.Text.Trim())
                            if (!GWControl.CheckAbnormalAllow("2", txtGatePass.Text.Trim(), reason.ToString()))
                            {
                                lblError.ForeColor = Color.Red;
                                //lblError.Text = "YOUR GROSS TO TARE TIME IS " + DiffMin + " IT SHOULD BE BETWEEN " + GWControl.CENTRE_GROSS_TO_TARE_TIME_MINIMUM_MINUTS + " TO " + GWControl.CENTRE_GROSS_TO_TARE_TIME_MAXIMUM_MINUTS;
                                if (reason == 6)
                                {
                                    lblError.Text = "ABNORMALLY COMING EARLY FOR TARE";
                                }
                                else
                                {
                                    lblError.Text = "ABNORMALLY COMING LATE FOR TARE";
                                }
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                        }
                    }


                    if (GWControl.CENTRE_TARE_HADA_WEIGHT_CHECK_IMPLEMENT == 1)
                    {
                        if (GWControl.CheckAbnormalStatus("2", txtGatePass.Text.Trim(), "18"))
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "ALREADY TAG WITH  REASON(18)  \"MINIMUM TARE FOR -RECEIPT\"";
                            MessageBox.Show(lblError.Text);
                            return;
                        }
                        if (GWControl.CheckAbnormalStatus("2", txtGatePass.Text.Trim(), "19"))
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "ALREADY TAG WITH  REASON(19)  \"MAXIMUM TARE FOR -RECEIPT\"";
                            MessageBox.Show(lblError.Text);
                            return;
                        }

                        if (Convert.ToDecimal(MinTare) > Convert.ToDecimal(txtTareWt.Text.Trim()))
                        {
                            GWControl.InsertAbnormal("2", txtGatePass.Text.Trim(), "0", "99", txtTruckNo.Text.Trim(), txtCounterNo.Text, "3", "18", txtCenterCode.Text, "0", "Tare Weight:" + Convert.ToDecimal(txtTareWt.Text.Trim()).ToString() + " Min Tare Weight:" + MinTare);
                            //if (GWControl.SetData(256).ToString() != txtToken.Text.Trim())
                            if (GWControl.CheckAbnormalStatus("2", txtGatePass.Text.Trim(), "18"))
                            {
                                // speaker.Speak(@"WAV\less weight.wav");
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALLOW MINIMUM WEIGHT  " + MinTare + " QUINTAL ";
                                MessageBox.Show(lblError.Text);
                                MinTare = GWControl.GetModeData(txtModeOfSupp.Text, 3).ToString();
                                return;
                            }
                        }
                        if (Convert.ToDecimal(txtTareWt.Text.Trim()) > Convert.ToDecimal(MaxTare))
                        {
                            GWControl.InsertAbnormal("2", txtGatePass.Text.Trim(), "0", "99", txtTruckNo.Text.Trim(), txtCounterNo.Text, "3", "19", txtCenterCode.Text, "0", "Tare Weight:" + Convert.ToDecimal(txtTareWt.Text.Trim()).ToString() + " MAX Tare Weight:" + MaxTare);
                            // if (GWControl.SetData(257).ToString() != txtToken.Text.Trim())
                            if (GWControl.CheckAbnormalStatus("2", txtGatePass.Text.Trim(), "19"))
                            {
                                //  speaker.Speak(@"WAV\over weight.wav");
                                lblError.ForeColor = Color.Red;
                                lblError.Text = "ALLOW MAXIMUM WEIGHT  " + MaxTare + " QUINTAL ";
                                MessageBox.Show(lblError.Text);
                                MaxTare = GWControl.GetModeData(txtModeOfSupp.Text, 4).ToString();
                                return;
                            }
                        }
                    }
                    if (GWControl.CENTRE_STANDARD_TARE_WEIGHT_IMPLEMENT == 1)
                    {
                        if (GWControl.CheckAbnormalStatus("2", txtGatePass.Text.Trim(), "2"))
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "ALREADY TAG WITH  REASON (2) \" STANDARED CENTRE TRUCK TARE WEIGHT DIFFERENCE\"";
                            MessageBox.Show(lblError.Text);
                            return;
                        }
                        if (STANDARD_TARE_WEIGHT > 0)
                        {
                            string Wt = GWControl.CENTRE_STANDARD_TARE_WEIGHT_IN_KG.ToString();
                            Double diff = ((Convert.ToDouble(txtTareWt.Text) * 100) - (STANDARD_TARE_WEIGHT * 100));
                            Double DWT = Convert.ToDouble(Wt);
                            if (diff > DWT || (diff + DWT) < 0)
                            {
                                GWControl.InsertAbnormal("2", txtGatePass.Text.Trim(), "0", "99", txtTruckNo.Text.Trim(), txtCounterNo.Text, "3", "2", txtCenterCode.Text, "0", "Truck Tare:" + txtTareWt.Text + " Std.Tare:" + STANDARD_TARE_WEIGHT + "Wt.Diff(KG):" + diff + " PRM(KG):" + Wt);
                                // if (txtToken.Text.Trim() != GWControl.SetData(262).ToString())
                                if (!GWControl.CheckAbnormalAllow("2", txtGatePass.Text.Trim(), "2"))
                                {
                                    // speaker.Speak(@"WAV\weightment done of this vehicle.wav");
                                    lblError.ForeColor = Color.Red;
                                    //lblError.Text = "S.TARE WEIGHT ALLOW +-" + DWT + " S.TARE WEIGHT " + STANDARD_TARE_WEIGHT + " AND DIFF IS " + Math.Round(diff, 2).ToString() + " KG";
                                    lblError.Text = "ABNORMAL WEIGHT OF TRUCK FROM STANDARD TARE WEIGHT(" + STANDARD_TARE_WEIGHT + ")";
                                    MessageBox.Show(lblError.Text);
                                    return;
                                }
                            }
                        }
                    }
                    MinNet = GWControl.GetModeData(txtModeOfSupp.Text, 5).ToString();
                    if (Convert.ToDecimal(txtNetWeight.Text.Trim()) < Convert.ToDecimal(MinNet))
                    {
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "NET WEIGHT LESS THAN LIMIT ";
                        MessageBox.Show(lblError.Text);
                        return;
                    }
                    int _UnloadType = 0;
                    if (GWControl.CENTRE_TARE_UNLOAD_MST == 1)
                    {
                        int.TryParse(cbUnloadType.SelectedValue.ToString(), out _UnloadType);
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
                                return;
                            }
                            else
                            {
                                FImagName = txtChalanNo.Text + "-" + mtbDate.Value.ToString("yyyyMMdd_HHmmss") + "TF.bmp";
                                string msgerror = "";
                                cmd.SaveToPictures(axVLCPlugin21, FImagName, out msgerror);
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
                                BImagName = txtChalanNo.Text + "-" + mtbDate.Value.ToString("yyyyMMdd_HHmmss") + "TB.bmp";
                                string msgerror = "";
                                cmd.SaveToPictures(axVLCPlugin22, BImagName, out msgerror);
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
                    timer1.Stop();
                    #region Last
                    string s = tok.CheckChallanValidForTare(txtChalanNo.Text.Trim());
                    if (s != null && s != "")
                    {
                        MessageBox.Show("CHALLAN ALREADY DONE " + s.ToUpper());
                        return;
                    }
                    #endregion

                    string Result = t.InsertTare(txtChalanNo.Text.Trim(), txtShift.Text.Trim(), txtCounterNo.Text.Trim(), mtbDate.Value, TRTIME, txtGatePass.Text.Trim(), txtGrossWT.Text.Trim(), txtTareWt.Text.Trim(), txtJoona.Text.Trim(),
                     txtNetWeight.Text.Trim(), FImagName, BImagName, GWControl.CENTRE_EXIT_COUNTER_IMPLEMENT.ToString(), Constr.currentuser, _CardNo, STANDARD_TARE_WEIGHT.ToString(), txtTruckNo.Text, TPRATE.ToString(), _UnloadType);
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
                        if (GWControl.KANTA_VOICE == 1)
                        {
                            if (GWControl.MANUAL_WEIGHT_SPEAK == 1)
                            {
                                if (chkwt.Length > 2 && Convert.ToInt32(TWTQ1) > 0)
                                {
                                    SPTW = TWtQ + ".wav";
                                    SPTW2 = TWTQ1 + ".wav";
                                    speaker.Speak(@"WAV\weigh done.wav", @"WAV\tare weight is.wav", @"WAV\Common\" + SPTW, @"WAV\Hun100.wav", @"WAV\Common\" + SPTW2, @"WAV\kuntal.wav", @"WAV\Common\" + TwtK, @"WAV\kilo.wav", @"WAV\kripya kanta khali karen.wav");
                                }
                                else
                                {
                                    if (chkwt.Length > 2)
                                    {
                                        SPTW = TWtQ + ".wav";
                                        speaker.Speak(@"WAV\weigh done.wav", @"WAV\tare weight is.wav", @"WAV\Common\" + SPTW, @"WAV\Hun100.wav", @"WAV\kuntal.wav", @"WAV\Common\" + TwtK, @"WAV\kilo.wav", @"WAV\kripya kanta khali karen.wav");
                                    }
                                    else
                                    {
                                        SPTW = TWtQ + ".wav";
                                        speaker.Speak(@"WAV\weigh done.wav", @"WAV\tare weight is.wav", @"WAV\Common\" + SPTW, @"WAV\kuntal.wav", @"WAV\Common\" + TwtK, @"WAV\kilo.wav", @"WAV\kripya kanta khali karen.wav");
                                    }
                                }
                            }
                            else
                            {
                                speaker.Speak(@"WAV\weigh done.wav", @"WAV\kripya kanta khali karen.wav");
                            }
                        }
                        #endregion

                        DongaUpdate();
                        UpdateLastData();
                       
                        if (GWControl.AUDIT_LOG_IMPLEMENT == 1)
                        {
                            int txtnumber, Cardmode;
                            int.TryParse(txtToken.Text.Trim(), out txtnumber);
                            string mg = AssCardNo.GetCardModebyCardNumber(_CardNo);
                            int.TryParse(mg, out Cardmode);
                            decimal Qtls;
                            decimal.TryParse(txtTareWt.Text, out Qtls);
                            GWControl.InsertAUDIT_TXN(txtnumber.ToString(), "3", Qtls.ToString(), txtCounterNo.Text.Trim(), Constr.currentuser, _CardNo, Cardmode.ToString());
                            IsAuditLog = false;
                        }
                        CardNo = "";
                        Retry = 0;
                        groupBox1.Enabled = false;
                        panel2.Visible = true;
                        Wtvalue = true;
                        card = false;
                        GreenBtnPrassed = false;
                        IsReset = true;
                        btnSave.Enabled = false;
                        lblError.ForeColor = Color.Green;
                        lblError.Text = "TARE DONE TARE SLIP NO IS " + Result;
                        if (GWControl.CENTRE_PRINT_ON_TARE >= 1)
                        {
                            int Reprint = 0;
                        RePrint:
                            if (GWControl.ALLOW_CENTRE_TKENNO_REPRINT.ToString() == txtToken.Text.Trim() || Reprint == 0)
                            {
                                if (Reprint > 0)
                                {
                                    string Query1 = "UPDATE  VIB_TRUCKDAT SET T_REPRINT=ISNULL(T_REPRINT,0)+1 WHERE T_GETPASS=" + txtGrossSlipF.Text.Trim();
                                    OracleDb.ExecuteNonQuery(Query1, Constr.constr);
                                    GWControl.ResetValue("265", "0", GWControl.ALLOW_CENTRE_TKENNO_REPRINT);
                                }
                                string Query = "SELECT * FROM VIEW_TRUCK_PRINT WHERE T_GATEPASS=" + Result;
                                DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                                if (PurchyData != null && PurchyData.Rows.Count == 0)
                                {
                                    MessageBox.Show("Data Not Found");
                                    return;
                                }
                                GWControl Ctrl = new GWControl();
                                Ctrl.GetPurchyData(6, PurchyData);
                                Reprint++;
                            }
                            else
                            {
                                MessageBox.Show("Please Contact Your Administrator");
                            }
                            if (GWControl.CENTRE_PRINT_ON_TARE == 2)
                            {
                                DialogResult DRes = MessageBox.Show("Do You Want to Reprint?", "Print Confirmation", MessageBoxButtons.YesNo);
                                if (DRes == DialogResult.Yes)
                                {
                                    GWControl.SetData(265);
                                    goto RePrint;
                                }
                            }
                        }

                        if (!timer1.Enabled)
                        {
                            timer1.Start();
                            timer1willstart = 1;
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
                //speaker.Speak(@"WAV\weight no done.wav");

                if (port.IsOpen)
                    port.Close();
                if (timer1.Enabled)
                    timer1.Stop();
                GWControl.ExceptionLog("========================CTare_FORM " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt") + "========================");
                GWControl.ExceptionLog(ex.ToString());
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
                try
                {
                    timer1.Stop();
                    lblError.Text = "";
                    #region CheckCamera
                    if (CameraMode > 0)
                    {
                        if (CameraMode == 1 || CameraMode == 3)
                        {
                            //Check Camera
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
                    }
                    #endregion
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
                    }
                    PWt = TempS;
                    lblTAREWT.Text = TempS + "  KG";
                    if (CountSWt > 30 && TempS != "0")
                    {
                        if (!card)
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "KRIPYA KANTA KHALI KAREN";
                            //speaker.Speak(@"WAV\kripya kanta khali karen.wav");
                            return;
                        }
                        setallweight(TempS);
                        if (GWControl.AUDIT_LOG_IMPLEMENT == 1 & IsAuditLog)
                        {
                            int wkg, txtnumber;
                            int.TryParse(TempS, out wkg);
                            int.TryParse(txtToken.Text.Trim(), out txtnumber);
                            if (wkg >= GWControl.AUDIT_MINIMUM_WEIGHT_IN_KG)
                            {
                                decimal Qtls = (decimal)wkg / 100;
                                GWControl.InsertAUDIT_TXN(txtnumber.ToString(), "3", Qtls.ToString(), txtCounterNo.Text.Trim(), Constr.currentuser, "0", "0");
                                IsAuditLog = false;
                            }
                        }
                    }
                    else
                    {
                        if (TempS == "0")
                        {
                            txtTareWt.Text = "0";
                            txtJoona.Text = "0";
                            txtNetWeight.Text = "0";
                        }
                        lblTAREWT.ForeColor = Color.Red;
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
                        if (IsReset)
                        {
                            AllReset();
                            txtGatePass.Text = "";
                            IsReset = false;
                            btnSave.Enabled = true;
                            txtGatePass.Focus();
                        }
                        if (CountSWt < 25 && txtGatePass.Text.Trim().Length == 0)
                        {
                            txtGatePass.Focus();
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
                    CardNo = "";
                    txtGatePass.Text = "";
                }
                finally
                {
                    if (timer1willstart == 1)
                        timer1.Start();
                }
            }
            #endregion
        }
        private void txtTokenNo_Leave(object sender, EventArgs e)
        {
            if (txtGatePass.Text.Trim() == "")
            {
                AllReset();
                return;
            }
            string sDATA = Tgros.CheckValidGrossSlipNo(txtGatePass.Text.Trim());
            if (sDATA != null && sDATA != "")
            {
                lblError.ForeColor = Color.Red;
                lblError.Text = "TARE ALREADY DONE";
                MessageBox.Show(lblError.Text);
                txtGatePass.Text = "";
                CardNo = "";
                txtGatePass.Focus();
                AllReset();
                return;
            }

            DataTable dt = Tgros.GetTruckGrossDetail(txtGatePass.Text.Trim());
            if (dt.Rows.Count <= 0)
            {
                lblError.ForeColor = Color.Red;
                lblError.Text = "THIS GROSS SLIP NOT FOUND IN TRUCK DAT";
                MessageBox.Show(lblError.Text);
                txtGatePass.Text = "";
                CardNo = "";
                txtGatePass.Focus();
                AllReset();
                return;
            }
            txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
            MinTare = dt.Rows[0]["md_min_tr"].ToString();
            MaxTare = dt.Rows[0]["md_max_tr"].ToString();
            txtTruckNo.Text = dt.Rows[0]["T_TRUCK"].ToString();
            ChallanNumber = dt.Rows[0]["T_CHALLAN"].ToString();
            txtToken.Text = dt.Rows[0]["T_TOKEN"].ToString();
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
            txtCaneType.Text = dt.Rows[0]["T_CATEG"].ToString();
            GroFimage = dt.Rows[0]["T_GR_FIMG"].ToString();
            GroBImage = dt.Rows[0]["T_GR_BIMG"].ToString();
            txtCenterBalance.Text = dt.Rows[0]["T_99BAL"].ToString();
            int.TryParse(dt.Rows[0]["C_JOONA"].ToString(), out CentreJoonaFlag);
            txtGrossWT.Text = dt.Rows[0]["T_GROSS"].ToString();
            GroDatetime = Convert.ToDateTime(dt.Rows[0]["T_GR_DATE_TIME"].ToString());
            txtGrossTime.Text = dt.Rows[0]["GROSSTM"].ToString();
            STANDARD_TARE_WEIGHT = Convert.ToDouble(dt.Rows[0]["STTARE"].ToString());
            if (GWControl.FACTORY_CODE == 55)
            {
                LBLSTareWeight.Text = "STARE WEIGHT:" + STANDARD_TARE_WEIGHT.ToString("0.00");
            }
            TPRATE = Convert.ToDouble(dt.Rows[0]["C_TP_RATE"].ToString());
            if (GWControl.CENTRE_TARE_UNLOAD_MST == 1)
            {
                string _unload = Tgros.getTruckUnloadMode(dt.Rows[0]["T_TRUCK"].ToString());
                int _unloadcode;
                int.TryParse(_unload, out _unloadcode);
                if (_unloadcode > 0)
                {
                    cbUnloadType.SelectedValue = _unloadcode;
                }
            }
            #region Validation
            if (GWControl.CENTRE_TARE_MODE_WEBRIDGE_VALIDATE == 1)
            {
                if (!new PurTokenCaneWt().CheckModeforCounter(GWControl.KANTA_COUNTERNO, txtModeOfSupp.Text, ""))
                {
                    lblError.ForeColor = Color.Red;
                    lblError.Text = "Invalid Counter{" + GWControl.KANTA_COUNTERNO + "} For This Mode{" + txtModeOfSupp.Text + "}";
                    MessageBox.Show(lblError.Text);
                    txtGatePass.Text = "";
                    txtGatePass.Focus();
                    return;
                }
            }


            #endregion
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
            BoldControlText();
        }
        #endregion

        #region Besic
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
            lblLastGrossslip.Text = txtGatePass.Text.Trim();
            lblLastChallanNo.Text = txtChalanNo.Text.Trim();
            lblLastTokenNo.Text = txtToken.Text.Trim();
            lblLastCentreCode.Text = txtCenterCode.Text.Trim();
            lblLastCentreName.Text = txtCenterName.Text.Trim();
            if (GWControl.FACTORY_CODE == 50)
            {
                lblLastGrossWeight.Text = "YYY";
                lblLastTareWeight.Text = "YYY";
                lblLastJoonaWeight.Text = "YYY";
                lblLastNetWeight.Text = "YYY";
            }
            else
            {
                lblLastGrossWeight.Text = txtGrossWT.Text.Trim();
                lblLastTareWeight.Text = txtTareWt.Text.Trim();
                lblLastJoonaWeight.Text = txtJoona.Text.Trim();
                lblLastNetWeight.Text = txtNetWeight.Text.Trim();
            }
            lblLastTranscode.Text = txtTransCode.Text.Trim();
            lblLastTransName.Text = txtTransName.Text.Trim();
            lblLastTruck.Text = txtTruckNo.Text.Trim();

        }
        private void txtTokenNo_TextChanged(object sender, EventArgs e)
        {
            AllReset();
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
            }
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
                if (GWControl.FACTORY_CODE == 51)
                {
                    DateTime DtCrush = GWControl.GetCrussDate();
                    string _i= DtCrush.ToString("HH");
                    decimal Pwt = 0, RWt = 0,TWt=0;
                    string getdt = DtCrush.ToString("dd-MMM-yyyy").Replace("/", "-");
                    int i;
                    int.TryParse(_i,out i);
                    int a = i * 100;
                    int b = (i + 1) * 100;                    
                    dr = OracleDb.get_DataRowWL(@"select ISNULL(sum(m_gross-m_tare-M_joona),0) as Net_wt from vib_mill_pur where TRUNC(m_date)='" + getdt + "' and m_centre in (100,98) and CAST(m_tare_tm AS NUMBER) >='" + a + "' and  CAST(m_tare_tm AS NUMBER) <'" + b + "'", Constr.constr);
                    if (dr != null)
                    {
                        decimal.TryParse(dr["Net_wt"].ToString(), out Pwt);
                    }
                    dr = OracleDb.get_DataRowWL(@"select ISNULL(sum(t_gross-t_tare-t_joona),0) as Net_wt from vib_truckdat where t_tare >0  and TRUNC(t_date) ='" + getdt + "' and CAST(t_time AS NUMBER) >='" + a + "' and CAST(t_time AS NUMBER) <'" + b + "'", Constr.constr);
                    if (dr != null)
                    {
                        decimal.TryParse(dr["Net_wt"].ToString(), out RWt);
                    }
                    TWt = Pwt + RWt;
                    lblCWeight.Text =_i+" Hrs Crush is "+ TWt.ToString("0.00")+" Qtls";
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
            if (txtChalanNo.Text == "")
            {
                errorProvider1.SetError(txtChalanNo, "Cannot Be Blank");
                isvalidate = false;
            }
            if (GWControl.CENTRE_TARE_UNLOAD_MST == 1)
            {
                if (cbUnloadType.SelectedIndex < 0)
                {
                    errorProvider1.SetError(cbUnloadType, "Cannot Be Blank");
                    isvalidate = false;
                }
            }
            return isvalidate;
        }
        private void setallweight(string TempS)
        {
            if (txtToken.Text.Trim().Length > 0)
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
            txtToken.Text = "";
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
            LBLSTareWeight.Text = "";
            cbUnloadType.SelectedIndex = -1;
            pictureBox2.Image = null;
            pictureBox3.Image = null;
        }

        private void GreenButton_Tick(object sender, EventArgs e)
        {
        }
        private void button1_Click_2(object sender, EventArgs e)
        {
        }
        private void TareWeighment_FormClosed(object sender, FormClosedEventArgs e)
        {
            port.Close();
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
        public MTareWeighment()
        {
            GWControl.SetData(0);
            if (GWControl.KANTA_XP_SYSTEM == 1)
            {
                System.IO.File.WriteAllText("vibclose.txt", "");
                System.Diagnostics.Process.Start("CloseError.exe");
            }
            InitializeComponent();
        }

        private void groupBox1_EnabledChanged(object sender, EventArgs e)
        {
            BoldControlText();
        }

        private void pictureBox2_DoubleClick(object sender, EventArgs e)
        {
            PictureBox p = (PictureBox)sender;
            if (p.Image != null)
            {
                ShowImage(p);
            }
        }
        void ShowImage(PictureBox pbP)
        {
            using (Form form = new Form())
            {
                form.StartPosition = FormStartPosition.CenterScreen;
                form.Size = pbP.Image.Size;
                PictureBox pb = new PictureBox();
                pb.Dock = DockStyle.Fill;
                pb.Image = pbP.Image;
                pb.SizeMode = PictureBoxSizeMode.StretchImage;
                form.Controls.Add(pb);
                form.ShowDialog();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            DongaUpdate();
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
