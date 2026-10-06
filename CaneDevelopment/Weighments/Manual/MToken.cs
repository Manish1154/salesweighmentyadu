using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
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
    public partial class MToken : SForm
    {
        #region Object Creation
        VibrantLib.Classes.Weighment.PurTokenCaneWt purtok = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.ModeOfSupply mod = new ModeOfSupply();
        VibrantLib.Classes.Weighment.TruckTGT tgt = new VibrantLib.Classes.Weighment.TruckTGT();
        VibrantLib.Classes.Payment.CashPayment.BorderRate Bd = new VibrantLib.Classes.Payment.CashPayment.BorderRate();
        VibrantLib.Classes.AssignCardNumber ACCardSt = new VibrantLib.Classes.AssignCardNumber();
        VibrantLib.Classes.ReceiptStationary TectStationary = new VibrantLib.Classes.ReceiptStationary();
        VibrantLib.Classes.Weighment.Border_Trans_Loder BodTansLod = new VibrantLib.Classes.Weighment.Border_Trans_Loder();
        VibrantLib.Classes.Weighment.PurTokenCaneWt PToken = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.Season season = new Season();
        VibrantLib.Classes.Transporter trans = new Transporter();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        VibrantLib.Classes.ReceiptStationary RecStationary = new ReceiptStationary();
        VibrantLib.Classes.Varity vari = new Varity();
        VibrantLib.Classes.Truck truck = new Truck();
        VibrantLib.Classes.Center cent = new Center();
        VibrantLib.Classes.Contractor Con = new Contractor();
        Speaker speaker = new Speaker();
        System.IO.StreamReader fileToPrint;
        System.Drawing.Font printFont;
        VibrantLib.Classes.Weighment.Token t = new VibrantLib.Classes.Weighment.Token();
        VibrantLib.Server.Command cmd = null;
        #endregion

        #region Variable creation
        string CardNo = ""; string CounterNo = "";
        bool soundplaying = false;
        string InsKatta = ""; string SpkKatta = ""; string Mode = "";
        string CaneType = ""; string CaneCateg = ""; DateTime CrDate;
        string Trn = ""; string Lod = "";
        public static int CameraMode = 0;
        public static int Retry = 0;
        public static int IsChallanManual = 0;
        string FImagName = " ", BImagName = " ";
        string ChallanCateg = "";
        static int KACHA_NO_UPDATE = 0;
        DateTime ChallanDate;
        string ChallanTime = "0";
        int TruckCateg = 0;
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
        private void Token_Load(object sender, EventArgs e)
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
            san_form1.start();
            if (GWControl.CENTRE_TOKEN_KACHA_TOKEN_IMPLEMENT == 0)
            {
                txtManualTokenNo.Enabled = false;
            }
            if (GWControl.CENTRE_FACTORY_VEHCLE_NO_IMPLEMENT == 0)
            {
                txtFactoryVehcleNo.Enabled = false;
            }
            if (GWControl.CENTRE_TOKEN_BINDING_FLAG_IMPLEMENT == 0)
            {
                txtBindingFlag.Enabled = false;
            }
            if (GWControl.CENTRE_TOKEN_UPDATE_DRIVER_NAME == 0)
            {
                txtDriverName.Enabled = false;
            }

            //
            //setLastToken();
            cbNillTrip.SelectedIndex = 0;
            cbPlotNill.SelectedIndex = 0;
            txtChallanNo.Focus();
            dtpDate.Value = DateTime.Now;
            if (GWControl.KANTA_COUNTERNO != 0)
            {
                txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
                if (GWControl.KANTA_CTOKEN != 1)
                {
                    MessageBox.Show("Transaction Not Allowed ");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
                }
                PlayCam();
            }
            else
            {
                MessageBox.Show("Please Set Counter No. from Setting");
                panel.Enabled = false;
            }
            //speaker.OnPlayComplete += speaker_OnPlayComplete;
            //speaker.OnPlayStarted += speaker_OnPlayStarted;           
            if (CameraMode > 0)
            {
                Thread.Sleep(200);
                if (CameraMode == 1 || CameraMode == 3)
                {
                    if (axVLCPlugin21.playlist.isPlaying)
                        streamPlayerControl1_StreamStarted();
                    else
                        streamPlayerControl1_StreamFailed();
                }
                if (CameraMode == 2 || CameraMode == 3)
                {
                    if (axVLCPlugin22.playlist.isPlaying)
                        streamPlayerControl2_StreamStarted();
                    else
                        streamPlayerControl2_StreamFailed();
                }
            }
            BoldControlText();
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
        RetryInsert:
            string Cno = "0";

            if (validate())
            {
                try
                {
                    if (GWControl.CENTRE_TOKEN_MODE_WEBRIDGE_VALIDATE == 1)
                    {
                        if (!new PurTokenCaneWt().CheckModeforCounter(GWControl.KANTA_COUNTERNO, txtModeOfSupp.Text, ""))
                        {
                            MessageBox.Show("Invalid Counter{" + GWControl.KANTA_COUNTERNO + "} For This Mode{" + txtModeOfSupp.Text + "}");
                            return;
                        }
                    }

                    if (TruckCateg == 1)
                    {
                        txtTruckNo.Enabled = true;
                        MessageBox.Show("Please Choose the Actual Truck No for Unknown");
                        txtTruckNo.Focus();
                        return;
                    }
                    int ModeGroup;
                    string MG = mod.GetModGroupForCentre(txtModeOfSupp.Text.Trim());
                    int.TryParse(MG, out ModeGroup);
                    if (ModeGroup > 2 || ModeGroup < 1)
                    {
                        MessageBox.Show("Mode Group Not Found");
                        return;
                    }
                    string refChallan = "0", refCentre = "0";
                    DateTime LastTareTime = t.getLastTruckTare(txtTruckNo.Text.Trim(), out refCentre, out refChallan);
                    int _cntSPL;
                    string CenSpl = new Center().get_splCentre(txtCenterCode.Text);
                    int.TryParse(CenSpl, out _cntSPL);
                    if (LastTareTime != new DateTime() && _cntSPL == 0)
                    {
                        TimeSpan day = Convert.ToDateTime(Constr.getDateTime()) - LastTareTime;
                        if (day.TotalMinutes < 0)
                        {
                            MessageBox.Show("Invalid Time");
                            return;
                        }
                        if (GWControl.CheckAbnormalStatus("2", txtChallanNo.Text.Trim(), "3"))
                        {
                            MessageBox.Show("ALREADY TAG WITH  REASON(3)  \"TARE TIME AND NEXT TOKEN TIME DIFFERENCE OF SAME CENTRE TRUCK\"");
                            return;
                        }
                        if (day.TotalMinutes < GWControl.CENTRE_TRUCK__MIN_TIME_DIFF_TARE_TO_TOKEN)
                        {
                            GWControl.InsertAbnormal("2", txtChallanNo.Text.Trim(), refChallan, "99", txtTruckNo.Text.Trim(), txtCounterNo.Text, "1", "3", txtCenterCode.Text, refCentre, "Mintues Diff:" + Convert.ToInt32(day.TotalMinutes) + "Min Gap For Its Next Wmnt:" + GWControl.CENTRE_TRUCK__MIN_TIME_DIFF_TARE_TO_TOKEN.ToString());
                            // if (txtChallanNo.Text.Trim() != GWControl.SetData(155).ToString())
                            if (!GWControl.CheckAbnormalAllow("2", txtChallanNo.Text.Trim(), "3"))
                            {
                                //MessageBox.Show("PLEASE WAIT  " + (int)(GWControl.CENTRE_TRUCK__MIN_TIME_DIFF_TARE_TO_TOKEN - day.TotalMinutes) + " MINUTES FOR NEXT TOKEN REF CENTRE "+refCentre+" REF CHALLAN"+refChallan);
                                MessageBox.Show("ABNORMALLY COMING EARLY FOR NEXT WEIGHMENT WITH REFRENCE NO " + refChallan);
                                return;
                            }
                        }
                    }

                    #region Image Save
                    FImagName = " "; BImagName = " ";
                    if (Retry == 0)
                    {
                        if (CameraMode == 1 || CameraMode == 3)
                        {
                            if (!axVLCPlugin21.playlist.isPlaying)
                            {
                                MessageBox.Show("Please Check Camera");
                                return;
                            }
                            else
                            {
                                FImagName = txtChallanNo.Text + "-" + dtpDate.Value.ToString("yyyyMMdd_HHmmss") + "TF.bmp";
                                string msgerror = "";
                                cmd.SaveToPictures(axVLCPlugin21, FImagName, out msgerror);
                                if (msgerror.Length == 0)
                                {
                                    msgerror = "";
                                    if (!cmd.CopyImageToServer(FImagName, out msgerror))
                                    {
                                        MessageBox.Show(msgerror + "IMAGE NOT COPPIED TO SERVER");
                                        return;
                                    }
                                    if (msgerror.Trim().Length > 0)
                                    {
                                        MessageBox.Show(msgerror + "IMAGE NOT COPPIED TO SERVER");
                                    }
                                }
                                else
                                {
                                    MessageBox.Show(msgerror + "IMAGE NOT SAVED");
                                }
                            }
                        }
                        if (CameraMode == 2 || CameraMode == 3)
                        {
                            if (!axVLCPlugin22.playlist.isPlaying)
                            {
                                MessageBox.Show("Please Check Camera");
                                return;
                            }
                            else
                            {
                                BImagName = txtChallanNo.Text + "-" + dtpDate.Value.ToString("yyyyMMdd_HHmmss") + "TB.bmp";
                                string msgerror = "";
                                cmd.SaveToPictures(axVLCPlugin22, BImagName, out msgerror);
                                if (msgerror.Length == 0)
                                {
                                    msgerror = "";
                                    if (!cmd.CopyImageToServer(BImagName, out msgerror))
                                    {
                                        MessageBox.Show(msgerror + "IMAGE NOT COPPIED TO SERVER");
                                        return;
                                    }
                                    if (msgerror.Trim().Length > 0)
                                    {
                                        MessageBox.Show(msgerror + "IMAGE NOT COPPIED TO SERVER");
                                    }
                                }
                                else
                                {
                                    MessageBox.Show(msgerror + "IMAGE NOT SAVED");
                                }
                            }
                        }
                    }
                    #endregion
                    string _BindingFlag = txtBindingFlag.Text.ToString();
                    string _DriverName = txtDriverName.Text.ToString();
                    string _ManualTokenNo = txtManualTokenNo.Text.ToString();
                    string _FactoryVehcleNo = txtFactoryVehcleNo.Text.ToString();
                    ChallanCateg = txtCaneType.Text;
                    if (_BindingFlag.Trim() == "")
                    {
                        _BindingFlag = "0";
                    }
                    if (_DriverName.Trim() == "")
                    {
                        _DriverName = " ";
                    }
                    if (_ManualTokenNo.Trim() == "")
                    {
                        _ManualTokenNo = "0";
                    }

                    if (_FactoryVehcleNo.Trim() == "")
                    {
                        _FactoryVehcleNo = "0";
                    }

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
                    string TKTIME = dtpDate.Value.ToString("HHmm");

                    #region Last Time
                    DataRow dr = truck.CheckValidTruckNo(txtTruckNo.Text.Trim());
                    if (dr == null)
                    {
                        MessageBox.Show("Invalid Truck Number");
                        return;
                    }
                    string s1 = t.CheckTruckInTGT(txtTruckNo.Text.Trim());
                    if (s1 != null && s1 != "")
                    {
                        MessageBox.Show("THIS TRUCK ALREADY ON" + s1.ToUpper());
                        return;
                    }

                    if (txtManualTokenNo.Text.Trim().Length > 0 && GWControl.CENTRE_TOKEN_KACHA_TOKEN_IMPLEMENT == 1)
                    {
                        //Check in Token Gross and Tare
                        int Status = t.CheckManualTokenNoInTGT(txtManualTokenNo.Text.Trim());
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
                            }
                            MessageBox.Show(mgs);
                            return;
                        }
                        //Check in Token Master
                        if (!t.CheckManualTokenNo(txtManualTokenNo.Text.Trim()))
                        {
                            MessageBox.Show("Manual Token NOT FOUND");
                            return;
                        }
                    }
                    string s = t.CheckChallanValid(txtChallanNo.Text.Trim());
                    if (s != null && s != "")
                    {
                        MessageBox.Show("CHALLAN ALREADY DONE " + s.ToUpper());
                        return;
                    }
                    #endregion


                    string Result = t.InsertToken(Cno, FImagName, BImagName, txtShift.Text.Trim(), dtpDate.Value, TKTIME, Constr.currentuser, ChallanCateg, ChallanDate, ChallanTime, dtpArrivalDate.Value, txtArrivalTime.Text, dtpDispatchDate.Value, txtDepTime.Text, txtModeOfSupp.Text, txtLoaderCode.Text, txtTransCode.Text, txtTruckNo.Text.Trim(), txtCenterCode.Text, txtChallanNo.Text, txtCounterNo.Text, _DriverName, _BindingFlag, _ManualTokenNo, cbNillTrip.SelectedIndex.ToString(), txtCenterBalance.Text, txtCenterClerkCode.Text, cbPlotNill.SelectedIndex.ToString(), KACHA_NO_UPDATE.ToString(), _FactoryVehcleNo, ModeGroup.ToString());
                    if (Result.Length > 0)
                    {
                        int temp;
                        if (!int.TryParse(Result, out temp))
                        {
                            MessageBox.Show("ERROR:" + Result.ToString());
                            return;
                        }
                        txtTokenNO.Text = Result;
                        Retry = 0;
                        KACHA_NO_UPDATE = 0;
                        // setLastToken();
                        UpdateLastData();
                        if (GWControl.KANTA_VOICE == 1)
                        {
                            speaker.Speak(@"WAV\token issued.wav");
                        }
                        if (GWControl.ALLOW_PRINT_TTOKEN == 0)
                        {
                            MessageBox.Show("This Token Successfully Issued  Token No is " + txtTokenNO.Text);
                        }

                        if (GWControl.ALLOW_PRINT_TTOKEN >= 1)
                        {
                        RePrint:
                            string Query = "SELECT * FROM VIEW_TTOKEN_PRINT where tt_no=" + Result;
                            DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                            if (PurchyData != null && PurchyData.Rows.Count == 0)
                            {
                                MessageBox.Show("Data Not Found");
                                return;
                            }
                            GWControl Ctrl = new GWControl();
                            Ctrl.GetPurchyData(4, PurchyData);
                            if (GWControl.ALLOW_PRINT_TTOKEN == 2)
                            {
                                DialogResult DRes = MessageBox.Show("Do You Want to Reprint?", "Print Confirmation", MessageBoxButtons.YesNo);
                                if (DRes == DialogResult.Yes)
                                {
                                    goto RePrint;
                                }
                            }
                        }
                        txtCenterCode.Text = "";
                        AllReset();
                        txtCenterCode.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Token Not Found From Procedure");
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
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void UpdateLastData()
        {
            lblLastChallanNo.Text = txtChallanNo.Text.Trim();
            lblLastTokenNo.Text = txtTokenNO.Text.Trim();
            lblLastCentreCode.Text = txtCenterCode.Text.Trim();
            lblLastCentreName.Text = txtCenterName.Text.Trim();
            lblLastTranscode.Text = txtTransCode.Text.Trim();
            lblLastTransName.Text = txtTransportName.Text.Trim();
            lblLastTruck.Text = txtTruckNo.Text.Trim();
        }

        private void txtChallanNo_Leave(object sender, EventArgs e)
        {
            try
            {
                txtChallanNo.Leave -= txtChallanNo_Leave;
                if (txtChallanNo.Text.Trim() == "")
                {
                    return;
                }
                if (txtCenterCode.Text.Trim() == "" || txtCenterName.Text.Trim() == "")
                {
                    txtChallanNo.Text = "";
                    txtCenterCode.Text = "";
                    txtCenterName.Text = "";
                    txtCenterCode.Focus();
                    return;
                }
                string s = t.CheckChallanValid(txtChallanNo.Text.Trim());
                if (s != null && s != "")
                {
                    MessageBox.Show("CHALLAN ALREADY DONE " + s.ToUpper());
                    txtChallanNo.Text = "";
                    txtChallanNo.Focus();
                    return;
                }
                AllReset();
                if (GWControl.CENTRE_TOKEN_ST_CHALLAN_VALIDATE == 1)
                {
                    int RCountStchallan = RecStationary.CheckChallanInSt_challanInManual(txtChallanNo.Text.Trim(), txtCenterCode.Text.Trim());
                    if (RCountStchallan == 0)
                    {
                        MessageBox.Show("CHALLAN NOT FOUND IN ST CHALLAN");
                        txtChallanNo.Text = "";
                        txtChallanNo.Focus();
                        return;
                    }
                }
                if (GWControl.CENTRE_TOKEN_UPDATE_TRUCK_NO == 1) { txtTruckNo.Enabled = true; } else { txtTruckNo.Enabled = false; }
                if (GWControl.CENTRE_TOKEN_UPDATE_CENTRE_CLERK == 1) { txtCenterClerkCode.Enabled = true; } else { txtCenterClerkCode.Enabled = false; }
                if (GWControl.CENTRE_TOKEN_UPDATE_TARNSPOTER == 1) { txtTransCode.Enabled = true; } else { txtTransCode.Enabled = false; }
                if (GWControl.CENTRE_TOKEN_UPDATE_LOADER == 1) { txtLoaderCode.Enabled = true; } else { txtLoaderCode.Enabled = false; }
                if (GWControl.CENTRE_TOKEN_UPDATE_DISPACH_DATE == 1) { dtpDispatchDate.Enabled = true; } else { dtpDispatchDate.Enabled = false; }
                if (GWControl.CENTRE_TOKEN_UPDATE_DISPACHTIME == 1) { txtDepTime.Enabled = true; } else { txtDepTime.Enabled = false; }
                if (GWControl.CENTRE_TOKEN_UPDATE_ARRIVAL_DATE == 1) { dtpArrivalDate.Enabled = true; } else { dtpArrivalDate.Enabled = false; }
                if (GWControl.CENTRE_TOKEN_UPDATE_ARRIVAL_TTIME == 1) { txtArrivalTime.Enabled = true; } else { txtArrivalTime.Enabled = false; }
                if (GWControl.CENTRE_TOKEN_UPDATE_NILL_TRIP == 1) { cbNillTrip.Enabled = true; } else { cbNillTrip.Enabled = false; }
                if (GWControl.CENTRE_TOKEN_UPDATE_PROT_NILL == 1) { cbPlotNill.Enabled = true; } else { cbPlotNill.Enabled = false; }
                if (GWControl.CENTRE_TOKEN_UPDATE_CENTRE_BAL == 1) { txtCenterBalance.Enabled = true; } else { txtCenterBalance.Enabled = false; }
                BoldControlText();
                txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
                DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
                dtpDate.Value = CDate;
                txtShift.Text = GWControl.GetShift(CDate).ToString();
                DataTable dt = RecStationary.GetChallanDetail(txtChallanNo.Text.Trim(), txtCenterCode.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    TimeSpan day = Convert.ToDateTime(dt.Rows[0]["CruDate"].ToString()) - Convert.ToDateTime(dt.Rows[0]["CCH_DATE"].ToString());
                    if (day.TotalHours < 0)
                    {
                        MessageBox.Show("CHALLAN DATE '" + DateTime.Parse(dt.Rows[0]["CCH_DATE"].ToString()).ToString("dd/MM/yyyy") + "'");
                        txtChallanNo.Text = "";
                        txtChallanNo.Focus();
                        return;
                    }
                    if (dt.Rows[0]["CCH_WEIGHT_FLAG"].ToString() != "0")
                    {
                        MessageBox.Show("CHALLAN FLAG ALREADY WEIGHTED");
                        txtChallanNo.Text = "";
                        txtChallanNo.Focus();
                        return;
                    }
                    string S_SetTokValidDay = (GWControl.CENTRE_TOKEN_CHALLAN_VALID_DAYS * 24).ToString();
                    bool Isallow = false;
                    if (GWControl.getTRANS_BYPASS(4, txtChallanNo.Text.Trim()))
                    {
                        Isallow = true;
                    }
                    if (day.TotalHours <= Convert.ToInt32(S_SetTokValidDay) || Isallow)
                    {
                        IsChallanManual = 0;
                        txtTruckNo.Text = dt.Rows[0]["CCH_TRUCK_NO"].ToString();
                        txtModeOfSupp.Text = dt.Rows[0]["MD_CODE"].ToString();
                        txtSuppName.Text = dt.Rows[0]["MD_NAME"].ToString();
                        txtCenterClerkCode.Text = dt.Rows[0]["CCH_CLERK"].ToString();
                        txtCenterClerkName.Text = dt.Rows[0]["cl_name"].ToString();
                        txtTransCode.Text = dt.Rows[0]["CCH_TRANSPORTER_CODE"].ToString();
                        txtTransportName.Text = dt.Rows[0]["TNAME"].ToString();
                        txtLoaderCode.Text = dt.Rows[0]["CCH_LOADER_CODE"].ToString();
                        txtLoaderName.Text = dt.Rows[0]["LNAME"].ToString();
                        txtCenterBalance.Text = dt.Rows[0]["CCH_BALANCE_QTY"].ToString();
                        dtpDispatchDate.Value = Convert.ToDateTime(dt.Rows[0]["CCH_CNT_DEP_DT"].ToString());
                        dtpArrivalDate.Value = Convert.ToDateTime(dt.Rows[0]["CCH_CNT_ARR_DT"].ToString());
                        txtDepTime.Text = dt.Rows[0]["CCH_CNT_DEP_TM"].ToString();
                        txtArrivalTime.Text = dt.Rows[0]["CCH_CNT_ARR_TM"].ToString();
                        ChallanCateg = dt.Rows[0]["CCH_CANE_TYPE"].ToString();
                        txtCaneType.Text = dt.Rows[0]["CCH_CANE_TYPE"].ToString();
                        ChallanDate = Convert.ToDateTime(dt.Rows[0]["CCH_DATE"].ToString());
                        ChallanTime = dt.Rows[0]["CTIME"].ToString();
                        if (dt.Rows[0]["CCH_PLOT_NILL"].ToString().Trim() == "0")
                        {
                            cbPlotNill.SelectedIndex = 0;
                        }
                        else
                        {
                            cbPlotNill.SelectedIndex = 1;
                        }
                        if (dt.Rows[0]["CCH_NILL_TRIP"].ToString().Trim() == "0")
                        {
                            cbNillTrip.SelectedIndex = 0;
                        }
                        else
                        {
                            cbNillTrip.SelectedIndex = 1;
                        }
                        txtCenterBalance.Text = dt.Rows[0]["CCH_BALANCE_QTY"].ToString();
                        txtBindingFlag.Text = "0";
                        int.TryParse(dt.Rows[0]["TR_CATEG"].ToString(), out TruckCateg);
                        if (TruckCateg == 1)
                        {
                            txtChallanNo.Leave -= txtChallanNo_Leave;
                            txtTruckNo.Enabled = true;
                            txtTruckNo.ReadOnly = false;
                            txtTruckNo.BackColor = Color.LightYellow;
                            txtTruckNo.Focus();
                            txtChallanNo.Leave += txtChallanNo_Leave;
                        }
                        else
                        {
                            if (GWControl.CENTRE_TOKEN_UPDATE_TRUCK_NO == 0)
                            {
                                DataRow dr = truck.CheckValidTruckNo(txtTruckNo.Text.Trim());
                                if (dr == null)
                                {
                                    MessageBox.Show("Invalid Truck Number");
                                    txtChallanNo.Text = "";
                                    txtChallanNo.Focus();
                                    return;
                                }
                                string s1 = t.CheckTruckInTGT(txtTruckNo.Text.Trim());
                                if (s1 != null && s1 != "")
                                {
                                    MessageBox.Show("THIS TRUCK ALREADY ON " + s1.ToUpper());
                                    txtChallanNo.Text = "";
                                    txtChallanNo.Focus();
                                    return;
                                }
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("THIS CHALLAN HAS BEEN EXPIRED.");
                        txtChallanNo.Text = "";
                        txtChallanNo.Focus();
                        return;
                    }
                }
                else
                {
                    if (GWControl.CENTRE_TOKEN_HHT_CHALLAN_IMPLIMENTED == 1)
                    {
                        MessageBox.Show("INVALID CHALLAN NO");
                        txtChallanNo.Text = "";
                        txtChallanNo.Focus();
                        return;
                    }
                    else
                    {
                        DataRow drChallan = RecStationary.GetChallanDetailsInSt_challan(txtChallanNo.Text.Trim(), txtCenterCode.Text.Trim());
                        if (drChallan != null)
                        {
                            IsChallanManual = 1;
                            txtTruckNo.Enabled = true;
                            txtTruckNo.ReadOnly = false;
                            txtCenterClerkCode.Enabled = true;
                            txtCenterClerkCode.ReadOnly = false;
                            txtTransCode.Enabled = true;
                            txtTransCode.ReadOnly = false;
                            txtLoaderCode.Enabled = true;
                            txtLoaderCode.ReadOnly = false;
                            dtpDispatchDate.Enabled = true;
                            txtDepTime.Enabled = true;
                            txtDepTime.ReadOnly = false;
                            dtpArrivalDate.Enabled = true;
                            txtArrivalTime.Enabled = true;
                            txtArrivalTime.ReadOnly = false;
                            cbNillTrip.Enabled = true;
                            cbPlotNill.Enabled = true;
                            txtCenterBalance.Enabled = true;
                            txtCenterBalance.ReadOnly = false;
                            if (GWControl.CENTRE_TOKEN_UPDATE_TARNSPOTER == 1) { txtTransCode.Enabled = true; } else { txtTransCode.Enabled = false; }
                            ChallanCateg = drChallan["CH_CATEG"].ToString();
                            txtCaneType.Text = drChallan["CH_CATEG"].ToString();
                            ChallanDate = new DateTime(2000, 1, 1);
                            ChallanTime = "0";
                            txtBindingFlag.Text = "0";
                            dtpArrivalDate.Value = CDate;
                            dtpDispatchDate.Value = CDate;
                            txtArrivalTime.Text = CDate.ToString("HHmm");
                            txtDepTime.Text = CDate.ToString("HHmm");
                            txtTruckNo.Focus();
                        }
                        else
                        {
                            MessageBox.Show("CHALLAN DATA NOT FOUND IN ST CHALLAN");
                            txtChallanNo.Text = "";
                            txtChallanNo.Focus();
                            return;
                        }
                    }
                }
                BoldControlText();
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }
            finally
            {
                txtChallanNo.Leave -= txtChallanNo_Leave;
                txtChallanNo.Leave += txtChallanNo_Leave;
            }
        }
        #endregion

        #region Besic
        //void speaker_OnPlayStarted(object sender, PlayEventArgs e)
        //{
        //    soundplaying = true;
        //}

        //void speaker_OnPlayComplete(object sender, PlayEventArgs e)
        //{
        //    soundplaying = false;
        //}


        void setLastToken()
        {
            DataRow dr = t.getLastToken();
            if (dr != null)
            {
                lblLastCart.Text = dr["Truck"].ToString();
                lblLastTactorCart.Text = dr["TRALLA"].ToString();
            }
        }

        private void txtFactoryVehcleNo_Leave(object sender, EventArgs e)
        {
            if (txtFactoryVehcleNo.Text.Trim().Length > 0 && GWControl.CENTRE_FACTORY_VEHCLE_NO_IMPLEMENT == 1)
            {
                int Status = t.CheckFACTORYVEHCLENOInTG(txtFactoryVehcleNo.Text.Trim());
                if (Status > 0)
                {
                    string mgs = "";
                    switch (Status)
                    {
                        case 1:
                            mgs = "THIS VEHCLE IN TOKEN"; break;
                        case 2:
                            mgs = "THIS VEHCLE IN GROSS"; break;
                    }
                    MessageBox.Show(mgs);
                    txtFactoryVehcleNo.Text = "";
                    txtFactoryVehcleNo.Focus();
                    return;
                }
            }
        }

        public void AllReset()
        {
            try
            {
                txtTruckNo.Text = "";
                txtTransCode.Text = "";
                txtBindingFlag.Text = "";
                txtLoaderCode.Text = "";
                txtCenterClerkCode.Text = "";
                txtManualTokenNo.Text = "";
                txtLoaderCode.Text = "";
                txtDepTime.Text = "";
                txtArrivalTime.Text = "";
                cbNillTrip.SelectedIndex = 0;
                cbPlotNill.SelectedIndex = 0;
                txtCenterBalance.Text = "";
                txtBindingFlag.Text = "0";
                txtDriverName.Text = "";
                txtTokenNO.Text = "";
                txtFactoryVehcleNo.Text = "";
                txtCaneType.Text = "";
            }
            catch (Exception ex)
            {
            }

        }
        private bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtCenterCode.Text.Trim() == "")
            {
                errorProvider1.SetError(txtCenterCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtCenterName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtCenterCode, "Enter Valid Center");
                isvalidate = false;
            }
            if (txtShift.Text.Trim() == "")
            {
                errorProvider1.SetError(txtShift, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTruckNo.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTruckNo, "Cannot Be Blank");
                isvalidate = false;
            }

            if (txtChallanNo.Text.Trim() == "")
            {
                errorProvider1.SetError(txtChallanNo, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTruckNo.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTruckNo, "Cannot Be Blank");
                isvalidate = false;
            }
            if (!(txtCaneType.Text == "10" || txtCaneType.Text == "20" || txtCaneType.Text == "30"))
            {
                errorProvider1.SetError(txtCaneType, "Value Should be 10 or 20 or 30");
                isvalidate = false;
            }
            if (txtModeOfSupp.Text.Trim() == "")
            {
                errorProvider1.SetError(txtModeOfSupp, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtSuppName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtModeOfSupp, "Enter Valid Mode");
                isvalidate = false;
            }
            if (txtCenterClerkCode.Text.Trim() == "")
            {
                errorProvider1.SetError(txtCenterClerkCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtCenterClerkName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtCenterClerkCode, "Enter Valid Center Clerk");
                isvalidate = false;
            }
            if (txtTransCode.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTransCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTransportName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTransCode, "Enter Valid Transporter");
                isvalidate = false;
            }
            if (txtLoaderCode.Text.Trim() == "")
            {
                errorProvider1.SetError(txtLoaderCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtLoaderName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtLoaderCode, "Enter Valid Loader");
                isvalidate = false;
            }
            //if (txtDriverName.Text == "")
            //{
            //    errorProvider1.SetError(txtDriverName, "Enter Valid Driver Name");
            //    isvalidate = false;
            //}

            if (txtDepTime.Text.Trim().Length >= 3)
            {
                if (txtDepTime.Text.Trim().Length == 3)
                {
                    int _HH, _MM;
                    int.TryParse(txtDepTime.Text.Trim().Substring(0, 1), out _HH);
                    int.TryParse(txtDepTime.Text.Trim().Substring(1, 2), out _MM);
                    if (_HH > 23)
                    {
                        errorProvider1.SetError(txtDepTime, "HOUR VALUE SHOULD BE LESS THEN 24");
                        isvalidate = false;
                    }
                    if (_MM > 59)
                    {
                        errorProvider1.SetError(txtDepTime, "MINUTE VALUE SHOULD BE LESS THEN 60");
                        isvalidate = false;
                    }

                }
                else if (txtDepTime.Text.Trim().Length == 4)
                {
                    int _HH, _MM;
                    int.TryParse(txtDepTime.Text.Trim().Substring(0, 2), out _HH);
                    int.TryParse(txtDepTime.Text.Trim().Substring(2, 2), out _MM);
                    if (_HH > 23)
                    {
                        errorProvider1.SetError(txtDepTime, "HOUR VALUE SHOULD BE LESS THEN 24");
                        isvalidate = false;
                    }
                    if (_MM > 59)
                    {
                        errorProvider1.SetError(txtDepTime, "MINUTE VALUE SHOULD BE LESS THEN 60");
                        isvalidate = false;
                    }
                }
                else
                {
                    errorProvider1.SetError(txtDepTime, "LENGTH SHOULD BE GREATER THEN OR EQUAL TO 3");
                    isvalidate = false;
                }
            }
            else if (txtDepTime.Text.Trim().Length > 0)
            {
                int _MM;
                int.TryParse(txtDepTime.Text.Trim(), out _MM);
                if (_MM > 59)
                {
                    errorProvider1.SetError(txtDepTime, "MINUTE VALUE SHOULD BE LESS THEN 60");
                    isvalidate = false;
                }
            }
            else
            {
                errorProvider1.SetError(txtDepTime, "LENGTH SHOULD BE GREATER THEN OR EQUAL TO 3");
                isvalidate = false;
            }


            if (txtArrivalTime.Text.Trim().Length >= 3)
            {
                if (txtArrivalTime.Text.Trim().Length == 3)
                {
                    int _HH, _MM;
                    int.TryParse(txtArrivalTime.Text.Trim().Substring(0, 1), out _HH);
                    int.TryParse(txtArrivalTime.Text.Trim().Substring(1, 2), out _MM);
                    if (_HH > 23)
                    {
                        errorProvider1.SetError(txtArrivalTime, "HOUR VALUE SHOULD BE LESS THEN 24");
                        isvalidate = false;
                    }
                    if (_MM > 59)
                    {
                        errorProvider1.SetError(txtArrivalTime, "MINUTE VALUE SHOULD BE LESS THEN 60");
                        isvalidate = false;
                    }

                }
                else if (txtArrivalTime.Text.Trim().Length == 4)
                {
                    int _HH, _MM;
                    int.TryParse(txtArrivalTime.Text.Trim().Substring(0, 2), out _HH);
                    int.TryParse(txtArrivalTime.Text.Trim().Substring(2, 2), out _MM);
                    if (_HH > 23)
                    {
                        errorProvider1.SetError(txtArrivalTime, "HOUR VALUE SHOULD BE LESS THEN 24");
                        isvalidate = false;
                    }
                    if (_MM > 59)
                    {
                        errorProvider1.SetError(txtArrivalTime, "MINUTE VALUE SHOULD BE LESS THEN 60");
                        isvalidate = false;
                    }
                }
                else
                {
                    errorProvider1.SetError(txtArrivalTime, "LENGTH SHOULD BE GREATER THEN OR EQUAL TO 3");
                    isvalidate = false;
                }
            }
            else if (txtArrivalTime.Text.Trim().Length > 0)
            {
                int _MM;
                int.TryParse(txtArrivalTime.Text.Trim(), out _MM);
                if (_MM > 59)
                {
                    errorProvider1.SetError(txtArrivalTime, "MINUTE VALUE SHOULD BE LESS THEN 60");
                    isvalidate = false;
                }
            }
            else
            {
                errorProvider1.SetError(txtArrivalTime, "LENGTH SHOULD BE GREATER THEN OR EQUAL TO 3");
                isvalidate = false;
            }

            if (txtBindingFlag.Text.Trim() == "")
            {
                errorProvider1.SetError(txtBindingFlag, "Cannot Be Blank");
                isvalidate = false;
            }

            if (GWControl.CENTRE_TOKEN_KACHA_TOKEN_IMPLEMENT >= 1)
            {
                if (txtManualTokenNo.Text.Trim() == "")
                {
                    errorProvider1.SetError(txtManualTokenNo, "Cannot Be Blank");
                    isvalidate = false;
                }
            }
            if (GWControl.CENTRE_FACTORY_VEHCLE_NO_IMPLEMENT == 1)
            {
                if (txtFactoryVehcleNo.Text.Trim() == "")
                {
                    errorProvider1.SetError(txtFactoryVehcleNo, "Cannot Be Blank");
                    isvalidate = false;
                }
            }
            if (IsChallanManual==1)
            {
                int _TDepTime, _TArrTime;
                int.TryParse(txtDepTime.Text, out _TDepTime);
                int.TryParse(txtArrivalTime.Text, out _TArrTime);
                string DepTime = ("0000" + _TDepTime.ToString()).Substring(("0000" + _TDepTime.ToString()).Length-4);
                string ArrTime = ("0000" + _TArrTime.ToString()).Substring(("0000" + _TArrTime.ToString()).Length-4);
                DateTime CrDateTime = Constr.getDateTime();
               
                string _DEPDATE1 = dtpDispatchDate.Value.Date.ToString("dd/MM/yyyy").Replace("-", "/")+" "+ DepTime;
                string _ArrivalDate1 = dtpArrivalDate.Value.Date.ToString("dd/MM/yyyy").Replace("-", "/")+" "+ ArrTime;
                //MessageBox.Show(_DEPDATE1);
                //MessageBox.Show(_ArrivalDate1);
                DateTime dtDepTime = DateTime.ParseExact(_DEPDATE1, "dd/MM/yyyy HHmm", CultureInfo.InvariantCulture);
                DateTime dtArrTime = DateTime.ParseExact(_ArrivalDate1, "dd/MM/yyyy HHmm", CultureInfo.InvariantCulture);
                TimeSpan timeDiff = CrDateTime.Subtract(dtDepTime);
                TimeSpan TimeDiffArr = dtArrTime.Subtract(dtDepTime);
                if (timeDiff.TotalMinutes<180)
                {
                    MessageBox.Show("Dispatch Date Should Be Greater Than Current DateTime(Before 180 Minutes)");
                    isvalidate = false;
                    return isvalidate;
                }
                if (timeDiff.TotalDays >GWControl.CENTRE_TOKEN_CHALLAN_VALID_DAYS)
                {
                    MessageBox.Show("Dispatch Date Should CHALLAN Valid DAYS Range");
                    isvalidate = false;
                    return isvalidate;
                }
                if (dtArrTime > dtDepTime)
                {
                    MessageBox.Show("Arrival Date Should be Greater Than Dispatch Date");
                    isvalidate = false;
                    return isvalidate;
                }
                if (TimeDiffArr.TotalDays > 1)
                {
                    MessageBox.Show("Arrival Date Should be Less Than Or Equal To 1 Day");
                    isvalidate = false;
                    return isvalidate;
                }
            }
            return isvalidate;
        }
        private void txtCenterCode_TextChanged(object sender, EventArgs e)
        {
            txtCenterName.Text = "";
            txtChallanNo.Text = "";
            if (txtCenterCode.Text.Length > 0)
            {
                txtCenterName.Text = cent.get_CentreNameForCentreToken(txtCenterCode.Text.Trim());
            }
        }

        private void txtTruckNo_Click(object sender, EventArgs e)
        {
            TextBox t = (TextBox)sender;
            t.SelectAll();
        }
        private void txtLoaderCode_TextChanged(object sender, EventArgs e)
        {
            txtLoaderName.Text = "";
            if (txtLoaderCode.Text.Length > 0)
            {
                txtLoaderName.Text = trans.GetLoaderName(txtLoaderCode.Text.Trim());
            }
        }
        private void txtTruckNo_Leave(object sender, EventArgs e)
        {
            txtTransCode.Text = "";
            if (txtTruckNo.Text.Length > 0)
            {
                DataRow dr = truck.CheckValidTruckNo(txtTruckNo.Text.Trim());
                if (dr == null)
                {
                    MessageBox.Show("Invalid Truck Number");
                    txtTruckNo.Text = "";
                    txtTruckNo.Focus();
                    return;
                }
                string s = t.CheckTruckInTGT(txtTruckNo.Text.Trim());
                if (s != null && s != "")
                {
                    MessageBox.Show("THIS TRUCK ALREADY ON " + s.ToUpper());
                    txtTruckNo.Text = "";
                    txtTruckNo.Focus();
                    return;
                }

                txtModeOfSupp.Text = dr["MD_CODE"].ToString();
                txtSuppName.Text = dr["MD_NAME"].ToString();
                txtTransCode.Text = dr["TR_TP_CD"].ToString();
                txtTransportName.Text = dr["TP_NAME"].ToString();
                int.TryParse(dr["TR_CATEG"].ToString(), out TruckCateg);
                if (TruckCateg == 1)
                {
                    txtTruckNo.Enabled = true;
                    MessageBox.Show("Please Choose the Actual Truck No for Unknown");
                    txtTruckNo.Text = "";
                    txtTruckNo.Focus();
                }

            }
        }
        private void txtCenterClerkCode_TextChanged(object sender, EventArgs e)
        {
            txtCenterClerkName.Text = "";
            if (txtCenterClerkCode.Text.Length > 0)
            {
                string val = txtCenterClerkCode.Text.Trim().Replace('\'', ' ');
                txtCenterClerkName.Text = vari.GetCentreCLerkName(val);
            }
        }
        private void txtTruckNo_Enter(object sender, EventArgs e)
        {
            if (txtChallanNo.Text.Trim() == "")
            {
                txtChallanNo.Focus();
            }
        }
        private void txtCenterClerkCode_Enter(object sender, EventArgs e)
        {
            if (txtTruckNo.Text.Trim() == "")
            {
                txtTruckNo.Focus();
            }
        }
        private void txtTransCode_Enter(object sender, EventArgs e)
        {
            if (txtCenterClerkCode.Text.Trim() == "")
            {
                txtCenterClerkCode.Focus();
            }
        }
        private void txtLoaderCode_Enter(object sender, EventArgs e)
        {
        }
        private void txtBorderCode_Enter(object sender, EventArgs e)
        {
            if (txtBindingFlag.Text.Trim() == "")
            {
                txtBindingFlag.Focus();
            }
        }
        private void mtbDispatchDate_Enter(object sender, EventArgs e)
        {
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtCenterClerkCode_Leave(object sender, EventArgs e)
        {
            if (txtCenterClerkCode.Text.Trim().Length > 0)
                txtCenterClerkCode.Text = txtCenterClerkCode.Text.Trim().Replace('\'', ' ');

            if (txtCenterClerkName.Text.Trim() == "" && txtCenterClerkCode.Text.Trim() != "")
            {
                MessageBox.Show("Center Clerk Not Valid");
                txtCenterClerkCode.Text = "";
            }
            else if (txtCenterClerkCode.Text.Trim() == "")
            {
                txtCenterClerkCode.Text = "";
            }
        }

        private void txtTransCode_Leave(object sender, EventArgs e)
        {
            if (txtTransportName.Text.Trim() == "" && txtTransCode.Text.Trim() != "")
            {
                MessageBox.Show("Transport Not Valid");
                txtTransCode.Text = "";
            }
        }

        private void txtLoaderCode_Leave(object sender, EventArgs e)
        {
            if (txtLoaderName.Text.Trim() == "" && txtLoaderCode.Text.Trim() != "")
            {
                MessageBox.Show("Loader Not Valid");
                txtLoaderCode.Text = "";
            }
        }

        private void txtBillana_Enter(object sender, EventArgs e)
        {
        }


        private void txtDriverName_Enter(object sender, EventArgs e)
        {
            if (txtLoaderCode.Text.Trim() == "")
            {
                txtLoaderCode.Focus();
            }
        }
        private void txtTruckNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtTruckNoHelp();
            }
        }
        private void txtTruckNo_DoubleClick(object sender, EventArgs e)
        {
            txtTruckNoHelp();
        }
        void txtTruckNoHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select tr_no,cast(TR_TP_CD as varchar(10)) TR_TP_CD,TP_NAME from VIB_TRUCKS  left outer join VIB_TRANS on tp_code = VIB_TRUCKS.TR_TP_CD order by tr_no", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtTruckNo, 0);
            hvr.ShowDialog();
        }
        private void txtLoaderCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtLoaderCodeHelp();
            }
        }
        private void txtLoaderCode_DoubleClick(object sender, EventArgs e)
        {
            txtLoaderCodeHelp();
        }
        void txtLoaderCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("Select cast(LD_CODE as varchar(10))tp_code, LD_NAME AS tp_name from VIB_LOADER order by LD_CODE", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtLoaderCode, 1);
            hvr.ShowDialog();
        }
        private void txtChallanNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                ChallanHelp();
            }
        }

        private void txtChallanNo_DoubleClick(object sender, EventArgs e)
        {
            ChallanHelp();
        }

        void ChallanHelp()
        {
            if (txtCenterName.Text.Trim() == "" || txtCenterCode.Text.Trim() == "")
            {
                txtCenterCode.Focus();
                return;
            }

            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select cast(cch_challan_no as varchar(10)) cch_challan_no,cch_centre,cch_truck_no from VIB_CNT_CHALLAN_HHT where cch_centre=" + txtCenterCode.Text.Trim() + " AND CCH_WEIGHT_FLAG=0 order by cch_challan_no", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtChallanNo, 0);
            hvr.ShowDialog();
        }

        private void txtCenterCode_DoubleClick(object sender, EventArgs e)
        {
            CenterCodeHelp();
        }
        private void txtCenterCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                CenterCodeHelp();
            }
        }
        void CenterCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select cast(C_code as varchar(10))C_code,C_name from VIB_Centre where C_inactive=0 order by C_code", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtCenterCode, 1);
            hvr.ShowDialog();
        }
        public MToken()
        {
            GWControl.SetData(0);
            if (GWControl.KANTA_XP_SYSTEM == 1)
            {
                System.IO.File.WriteAllText("vibclose.txt", "");
                System.Diagnostics.Process.Start("CloseError.exe");
            }
            InitializeComponent();
        }
        private void txtChallanNo_Enter(object sender, EventArgs e)
        {
            if (txtCenterCode.Text.Trim() == "" || txtCenterName.Text.Trim() == "")
            {
                txtCenterCode.Focus();
            }
        }

        private void txtChallanNo_TextChanged(object sender, EventArgs e)
        {
            AllReset();
        }

        private void txtTruckNo_TextChanged(object sender, EventArgs e)
        {
            txtModeOfSupp.Text = "";
            txtSuppName.Text = "";
            txtTransCode.Text = "";
            txtTransportName.Text = "";
        }

        private void txtCenterClerkCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtCenterClerkCodeHelp();
            }
        }
        private void txtCenterClerkCode_DoubleClick(object sender, EventArgs e)
        {
            txtCenterClerkCodeHelp();
        }
        void txtCenterClerkCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select cast(cl_code as varchar(10))Code,cast(cl_name as varchar(100))CName from VIB_CENTRE_CLERK order by cl_code", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtCenterClerkCode, 1);
            hvr.ShowDialog();
        }

        private void txtTransCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtTransCodeHelp();
            }
        }
        private void txtTransCode_DoubleClick(object sender, EventArgs e)
        {
            txtTransCodeHelp();
        }
        void txtTransCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select cast(tp_code as varchar(10))tp_code,cast(tp_Name as varchar(100))tp_Name from VIB_TRANS order by tp_code", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtTransCode, 1);
            hvr.ShowDialog();
        }
        private void txtTransCode_TextChanged(object sender, EventArgs e)
        {
            txtTransportName.Text = "";
            if (txtTransCode.Text.Trim().Length > 0)
            {
                txtTransportName.Text = trans.GetTransportName(txtTransCode.Text.Trim());
            }
        }

        private void txtDepTime_Leave(object sender, EventArgs e)
        {
            if (txtDepTime.Text.Trim().Length < 3)
            {
                MessageBox.Show("TIME VALUE NOT VALID MIN LENGTH SHOULD BE 3 DIGIT");
                txtDepTime.Focus();
            }
        }

        private void txtArrivalTime_Leave(object sender, EventArgs e)
        {
            if (txtArrivalTime.Text.Trim().Length < 3)
            {
                MessageBox.Show("TIME VALUE NOT VALID MIN LENGTH SHOULD BE 3 DIGIT");
                txtArrivalTime.Focus();
            }
        }

        private void txtBindingFlag_Leave(object sender, EventArgs e)
        {
            if (txtBindingFlag.Text.Trim() == "")
            {
                txtBindingFlag.Text = "0";
            }
            else if (txtBindingFlag.Text.Trim() != "0" && txtBindingFlag.Text.Trim() != "1")
            {
                MessageBox.Show("Value Should be 1 or 0");
                txtBindingFlag.Text = "0";
                txtBindingFlag.Focus();
            }
        }
        private void txtManualTokenNo_Leave(object sender, EventArgs e)
        {

            if (txtManualTokenNo.Text.Trim().Length > 0 && GWControl.CENTRE_TOKEN_KACHA_TOKEN_IMPLEMENT >= 1)
            {
                KACHA_NO_UPDATE = 1;

                //Check in Token Gross and Tare
                int Status = t.CheckManualTokenNoInTGT(txtManualTokenNo.Text.Trim());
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
                    }
                    MessageBox.Show(mgs);
                    txtManualTokenNo.Text = "";
                    txtManualTokenNo.Focus();
                    return;
                }
                //Check in Token Master
                if (!t.CheckManualTokenNo(txtManualTokenNo.Text.Trim()))
                {
                    MessageBox.Show("Manual Token NOT FOUND");
                    txtManualTokenNo.Text = "";
                    txtManualTokenNo.Focus();
                    return;
                }

                //Check in SEQUANCE
                if (GWControl.CENTRE_TOKEN_KACHA_TOKEN_SEQUANCE_IMPLEMENT == 1)
                {
                    if (GWControl.CENTRE_TOKEN_KACHA_TOKEN_JUMP_ALLOWED > 0)
                    {
                        if (!t.CheckManualTokenJump(txtManualTokenNo.Text.Trim(), txtModeOfSupp.Text.Trim(), GWControl.CENTRE_TOKEN_KACHA_TOKEN_JUMP_ALLOWED))
                        {
                            int AllowToken = GWControl.SetData(159);
                            if (txtManualTokenNo.Text.Trim() != AllowToken.ToString())
                            {
                                MessageBox.Show("MANUAL TOKEN  OUT OF SEQUANCE");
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
                        MessageBox.Show("Manual Token INVALID JUMP VALUES" + GWControl.CENTRE_TOKEN_KACHA_TOKEN_JUMP_ALLOWED);
                        txtManualTokenNo.Text = "";
                        txtManualTokenNo.Focus();
                        return;
                    }
                }
            }
        }


        #endregion

        #region  NotUsed
        private void PrintTokenNo()
        {
            DataSet Dset = null;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                DataTable dt = t.PrintToken("");
                if (dt.Rows.Count > 0)
                {
                    //FileStream fs2 = new FileStream("PrintTToken.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);

                    //StreamWriter sr2;
                    //string gCode = dt.Rows[0]["tt_CenterCode"].ToString().Trim() + "/" + dt.Rows[0]["c_name"].ToString().Trim();
                    //string trCodeName = dt.Rows[0]["tt_transporter"].ToString().Trim() + "/" + dt.Rows[0]["TR_NAME"].ToString().Trim();
                    //sr2 = new StreamWriter(fs2);
                    //sr2.WriteLine("                           RANA SUGARS LTD.. KARIMGANJ                                     ");
                    //sr2.WriteLine("                          *  T R U C K  -  T O K E N  *                                    ");
                    //sr2.WriteLine("                                                                                           ");
                    //sr2.WriteLine("===========================================================================================");
                    //sr2.WriteLine("  Year             : 2017-2018        Date        : " + DateTime.Now.ToString("dd/MM/yyyy").PadRight(10) + "  Time : " + DateTime.Now.ToShortTimeString() + "");
                    //sr2.WriteLine("  G.P/Token No.    : " + dt.Rows[0]["tt_TokenNo"].ToString().Trim().PadRight(15) + "  Challan No. : " + dt.Rows[0]["tt_Challan_No"].ToString().Trim() + "");
                    //sr2.WriteLine("                                                                                           ");
                    //sr2.WriteLine("  T  R  U  C  K     N  U  M  B  E  R    : " + dt.Rows[0]["tt_truck_No"].ToString().Trim() + "  ");
                    //sr2.WriteLine("                                                                                           ");
                    //sr2.WriteLine("  Centre Code/Name : " + gCode.Trim().PadRight(25) + "  Nill Trip   : " + dt.Rows[0]["tt_NillTrip"].ToString().Trim() + "");
                    //sr2.WriteLine("  Transporter      : "+trCodeName.Trim().PadRight(25)+"  ");
                    //sr2.WriteLine("  Loading Cont.    : ");
                    //sr2.WriteLine("  Variety          : " + dt.Rows[0]["tt_CaneType"].ToString().Trim().PadRight(20) + "  Cane Bal. Centre : " + dt.Rows[0]["tt_centerBalance"].ToString().Trim() + "");
                    //sr2.WriteLine("  Billa  Number    : " + dt.Rows[0]["tt_billaNo"].ToString().Trim().PadRight(25) + "  ");
                    //sr2.WriteLine("  Operator         : " + dt.Rows[0]["u_name"].ToString().Trim().PadRight(25) + "  ");
                    //sr2.WriteLine("                                                                                                     ");
                    //sr2.WriteLine("                                                                                                     ");
                    //sr2.WriteLine("                                                                Signature----------------- ");
                    //sr2.WriteLine("                                                                                           ");
                    //sr2.WriteLine("===========================================================================================");
                    //sr2.WriteLine("                                                                                                     ");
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
                    string gCode = dt.Rows[0]["tt_CenterCode"].ToString().Trim() + "/" + dt.Rows[0]["c_name"].ToString().Trim();
                    string trCodeName = dt.Rows[0]["tt_transporter"].ToString().Trim() + "/" + dt.Rows[0]["TR_NAME"].ToString().Trim();
                    string Header = t.getUnitName();
                    strb.Append("                       " + Header.PadRight(34) + "                      ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                        *  T R U C K  -  T O K E N  *                          ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("===============================================================================");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Year             : 2017-2018      Date        : " + DateTime.Now.ToString("dd/MM/yyyy").PadRight(10) + "  Time : " + DateTime.Now.ToShortTimeString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  G.P/Token No.    : " + dt.Rows[0]["tt_TokenNo"].ToString().Trim().PadRight(15) + "  Challan No. : " + dt.Rows[0]["tt_Challan_No"].ToString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                                           ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  T  R  U  C  K     N  U  M  B  E  R    : " + dt.Rows[0]["tt_truck_No"].ToString().Trim() + "  ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                                           ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Centre Code/Name : " + gCode.Trim().PadRight(20) + "  Nill Trip   : " + dt.Rows[0]["tt_NillTrip"].ToString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Transporter      : " + trCodeName.Trim().PadRight(20) + "  ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Loading Cont.    : " + dt.Rows[0]["co_name"].ToString() + "'");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Variety          : " + dt.Rows[0]["tt_CaneType"].ToString().Trim().PadRight(20) + "  Cane Bal. Centre : " + dt.Rows[0]["tt_centerBalance"].ToString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Billa  Number    : " + dt.Rows[0]["tt_billaNo"].ToString().Trim().PadRight(20) + "  ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Operator         : " + dt.Rows[0]["u_name"].ToString().Trim().PadRight(20) + "           Signature----------------- ");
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
                    strb.Append(VibrantLib.print.Printtolpt.Print(strb.ToString()));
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
            fileToPrint = new System.IO.StreamReader("PrintToken.txt");
            printFont = new System.Drawing.Font("Lucida Console", 12);
            var lineCount = File.ReadAllLines("PrintToken.txt").Length;
            printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("PaperA4", 1000, 700);
            DialogResult dr = printDialog1.ShowDialog();
            if (dr == System.Windows.Forms.DialogResult.OK)
            {
                printDocument1.Print();
            }
            fileToPrint.Close();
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

        private void txtCenterCode_Leave(object sender, EventArgs e)
        {
            if (txtCenterName.Text.Trim() == "" && txtCenterCode.Text.Trim() != "")
            {
                MessageBox.Show("Centre Not Valid");
                txtCenterCode.Text = "";
                txtCenterCode.Focus();
            }
        }

        private void txtCenterBalance_Leave(object sender, EventArgs e)
        {
            if (txtCenterBalance.Text.Trim().Length > 0)
            {
                decimal bal;
                decimal.TryParse(txtCenterBalance.Text.Trim(), out bal);
                if (bal > 9999)
                {
                    MessageBox.Show("CENTER BALANCE SHOULD BE LESS THAN OR EQUAL TO 9999");
                    txtCenterBalance.Text = "";
                    txtCenterBalance.Focus();
                }
            }
        }


        private void groupBox2_EnabledChanged(object sender, EventArgs e)
        {
            BoldControlText();
        }

        
        #endregion

    }
}
