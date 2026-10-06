
using CaneDevelopment.Weighments;
using CaneDevelopment.Weighments.Other;
using sql_san;
using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Classes.Weighment;
using VibrantLib.Speech;

namespace CaneDevelopment.Weighment.Other
{
    public partial class Oth_SugarWeight : SForm
    {

        #region Object Creation
        DigitizerType digitizer = new DigitizerType();
        SerialPort port = new SerialPort();
     
        private uint iLastErr = 0;
        OtherWeightment_BL objBL = new OtherWeightment_BL();
        VibrantLib.Server.Command cmd = new VibrantLib.Server.Command();
        private Int32 m_lRealHandle1 = -1;
        private Int32 m_lRealHandle2 = -1;
        #endregion

        #region Variable Creation
        int LastWeigtReadTime = 0;
        bool Wtvalue = false;
        bool soundplaying = false;
        bool GreenBtnPrassed = false;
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
        int ModeGroup = 0;
        public static bool ReadWeightflg = false;
        string FImagName = ""; string BImagName = "";
        #endregion

        #region Camera Code     
        //public void PlayCam()
        //{
        //    cmd = new VibrantLib.Server.Command();

        //    if (GWControl.KANTA_COUNTERNO != 0)
        //    {
        //        string CMode = GWControl.KANTA_CAMERA_MODE.ToString();
        //        int.TryParse(CMode, out CameraMode);
        //        axVLCPlugin21.Visible = false;
        //        axVLCPlugin22.Visible = false;
        //        if (CameraMode == 0)
        //        {
        //            return;
        //        }
        //        if (CameraMode == 1 || CameraMode == 3)
        //        {
        //            string userid = GWControl.KANTA_CameraI_User.ToString();
        //            string password = GWControl.KANTA_CameraI_Pass.ToString();
        //            string ip = GWControl.KANTA_CameraI_IP.ToString();
        //            password = HttpUtility.UrlEncode(password);
        //            userid = HttpUtility.UrlEncode(userid);
        //            string url = string.Format(GWControl.VLCFRONT, userid, password, ip);
        //            var uri = new Uri(url);
        //            axVLCPlugin21.Visible = true;
        //            var convertedURI = uri.AbsoluteUri;
        //            if (axVLCPlugin21.playlist.itemCount <= 0)
        //            {
        //                axVLCPlugin21.playlist.add(convertedURI);
        //                axVLCPlugin21.playlist.play();
        //            }
        //            else
        //            {
        //                axVLCPlugin21.playlist.stop();
        //                Thread.Sleep(3000);
        //                axVLCPlugin21.playlist.play();
        //            }
        //        }
        //        if (CameraMode == 2 || CameraMode == 3)
        //        {
        //            string userid2 = GWControl.KANTA_CameraII_User.ToString();
        //            string password2 = GWControl.KANTA_CameraII_Pass.ToString();
        //            string ip2 = GWControl.KANTA_CameraII_IP.ToString();
        //            password2 = HttpUtility.UrlEncode(password2);
        //            userid2 = HttpUtility.UrlEncode(userid2);
        //            string url2 = string.Format(GWControl.VLCBACK, userid2, password2, ip2);
        //            var uri2 = new Uri(url2);
        //            axVLCPlugin22.Visible = true;
        //            var convertedURI2 = uri2.AbsoluteUri;
        //            if (axVLCPlugin22.playlist.itemCount <= 0)
        //            {
        //                axVLCPlugin22.playlist.add(convertedURI2);
        //                axVLCPlugin22.playlist.play();
        //            }
        //            else
        //            {
        //                axVLCPlugin22.playlist.stop();
        //                Thread.Sleep(3000);
        //                axVLCPlugin22.playlist.play();
        //            }
        //        }
        //    }
        //}
        //private void axVLCPlugin21_StreamStopped()
        //{
        //    if (CameraMode == 0)
        //    {
        //        return;
        //    }
        //    if (CameraMode == 1 || CameraMode == 3)
        //    {
        //        axVLCPlugin21.Visible = false;
        //        // speaker.Speak(@"WAV\contact to IT to repair camera.wav");
        //        lblError.ForeColor = Color.Red;
        //        lblError.Text = "CAMERA NOT WORKING";
        //    }
        //}
        //private void axVLCPlugin21_StreamStarted()
        //{
        //    axVLCPlugin21.Visible = true;
        //}
        //void axVLCPlugin22_StreamStopped()
        //{
        //    if (CameraMode == 0)
        //    {
        //        return;
        //    }
        //    if (CameraMode == 2 || CameraMode == 3)
        //    {
        //        axVLCPlugin22.Visible = false;
        //        lblError.ForeColor = Color.Red;
        //        lblError.Text = "CAMERA NOT WORKING";
        //        //speaker.Speak(@"WAV\contact to IT to repair camera.wav");
        //    }
        //}
        //void axVLCPlugin22_StreamStarted()
        //{
        //    axVLCPlugin22.Visible = true;
        //}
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
            if (GWControl.KANTA_XP_SYSTEM == 1)
            {
                System.IO.File.WriteAllText("vibclose.txt", "ok");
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
                //txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
                //if (GWControl.KANTA_CGROSS != 1)
                //{
                //    MessageBox.Show("Transaction Not Allowed ");
                //    this.BeginInvoke(new MethodInvoker(Close));
                //    return;
                //}    
                // PlayCam();

                CameraMode = GWControl.KANTA_CAMERA_MODE;
              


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

                    if (GWControl.KANTA_DIGITIZERTYPE == 8)
                    {
                        port.BaudRate = GWControl.KANTA_BAUDRATE;
                        port.DataBits = 7;
                        port.StopBits = StopBits.One;
                        port.Parity = Parity.Even;
                        port.DtrEnable = true;
                    }
                    else
                    {
                        port.BaudRate = GWControl.KANTA_BAUDRATE;
                        port.DataBits = 8;
                        port.StopBits = StopBits.One;
                    }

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

            if (CameraMode > 0)
            {
                //Thread.Sleep(200);
                //if (CameraMode == 1 || CameraMode == 3)
                //{
                //    //Check Camera
                //    if (!axVLCPlugin21.playlist.isPlaying)
                //        axVLCPlugin21_StreamStopped();
                //    else
                //        axVLCPlugin21_StreamStarted();
                //}
                //if (CameraMode == 2 || CameraMode == 3)
                //{
                //    if (!axVLCPlugin22.playlist.isPlaying)
                //        axVLCPlugin22_StreamStopped();
                //    else
                //        axVLCPlugin22_StreamStarted();
                //}
            }
            PSugar.Visible = false;
            cbType.SelectedIndex = -1;
            if (GWControl.OTH_PARTY_MASTER_IMPLEMENT == 1)
            {
                txtPartyCode.Visible = true;
                //txtPartyName.Width = 198;
              //  txtPartyName.Location = new Point(245, 100);
                txtPartyCode.TabStop = true;
                txtPartyName.TabStop = false;
                txtPartyName.ReadOnly = true;
                //txtAddress.ReadOnly = true;
                //txtAddress.TabStop = false;
            }
            else
            {
                txtPartyCode.Visible = false;
                txtPartyName.Width = 245;
               // txtPartyName.Location = new Point(170, 100);
                txtPartyCode.TabStop = false;
                txtPartyName.TabStop = true;
                txtPartyName.ReadOnly = false;
                //txtAddress.ReadOnly = false;
                //txtAddress.TabStop = true;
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

            if (GWControl.OTH_MANUAL_TOKEN_IMPLETEMENT == 1)
            {
                txtIGPNO.ReadOnly = false;
                txtIGPNO.TabStop = true;
            }
            else
            {
                txtIGPNO.ReadOnly = true;
                txtIGPNO.TabStop = false;
            }
            lblWeight.Visible = true;
            lblGrossWeight.Visible = false;
            lblTareWeight.Visible = false;
            lblWeight2.Visible = true;
            lblGrossWeight2.Visible = false;
            lblTareWeight2.Visible = false;
            txtTokenNo.Focus();
        }
        DataRow drdata = null;
       


     



        public void RealDataCallBack(Int32 lRealHandle, UInt32 dwDataType, IntPtr pBuffer, UInt32 dwBufSize, IntPtr pUser)
        {
            if (dwBufSize > 0)
            {
                byte[] sData = new byte[dwBufSize];
                Marshal.Copy(pBuffer, sData, 0, (Int32)dwBufSize);

                string str = "ÊµÊ±Á÷Êý¾Ý.ps";
                FileStream fs = new FileStream(str, FileMode.Create);
                int iLen = (int)dwBufSize;
                fs.Write(sData, 0, iLen);
                fs.Close();
            }
        }

        public void RealDataCallBack2(Int32 lRealHandle, UInt32 dwDataType, IntPtr pBuffer, UInt32 dwBufSize, IntPtr pUser)
        {
            if (dwBufSize > 0)
            {
                byte[] sData = new byte[dwBufSize];
                Marshal.Copy(pBuffer, sData, 0, (Int32)dwBufSize);

                string str = "ÊµÊ±Á÷Êý¾Ý.ps";
                FileStream fs = new FileStream(str, FileMode.Create);
                int iLen = (int)dwBufSize;
                fs.Write(sData, 0, iLen);
                fs.Close();
            }
        }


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
                    MessageBox.Show("THIS TOKEN ALREADEY CANCELED");
                    txtTokenNo.Text = "";
                    txtTokenNo.Focus();
                    AllReset();
                    return;
                }

                AllReset();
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
                if (_GROSS > 0 || _TARE > 0)
                {
                    int DISP_FLAG = objBL.CheckDipWeightItem(drdata["IT_CODE"].ToString().Trim());
                    if (DISP_FLAG>0)
                    {
                        
                        if (drdata["OTH_DISP_FLAG"].ToString().Trim() != "1")
                        {
                            if (DISP_FLAG == 1)
                            {
                                MessageBox.Show("THIS TOKEN CL DISPATCH VERIFICATION NOT DONE");
                                txtTokenNo.Text = "";
                                txtTokenNo.Focus();
                                AllReset();
                                return;
                            }
                            else if (DISP_FLAG == 2)
                            {
                                MessageBox.Show("THIS TOKEN COMMERCIAL VERIFICATION NOT DONE");
                                txtTokenNo.Text = "";
                                txtTokenNo.Focus();
                                AllReset();
                                return;
                            }
                            else if (DISP_FLAG == 5)
                            {
                                MessageBox.Show("THIS TOKEN FL DISPATCH VERIFICATION NOT DONE");
                                txtTokenNo.Text = "";
                                txtTokenNo.Focus();
                                AllReset();
                                return;
                            }

                        }
                    }
                }
                DataTable dt = objBL.getTruckForWeight();
                //if (dt != null && dt.Rows.Count > 0)
                //{
                //    cbTruckNO.DataSource = dt;
                //    cbTruckNO.DisplayMember = "OTH_TRUCK";
                //    cbTruckNO.ValueMember = "OTH_TRUCK";
                //}
                //cbTruckNO.SelectedIndex = -1;                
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
                if (dt != null && dt.Rows.Count > 0)
                {
                    AutoCompleteStringCollection coll = new AutoCompleteStringCollection();
                    foreach (DataRow truckCode in dt.Rows)
                    {
                        coll.Add(truckCode["OTH_TRUCK"].ToString().Trim());
                    }
                    txtTruckNo.AutoCompleteMode = AutoCompleteMode.Suggest;
                    txtTruckNo.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    txtTruckNo.AutoCompleteCustomSource = coll;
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
            txtTruckNo.Text = "";
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
        RetryInsert:
            try
            {
                _CardNo = "0";
                Decimal _BAGWEIGHT = 0;
                Decimal _BAGWEIGHTDIFF = 0;
                string _partyCode = " ";
                int WFirst_Second = 0;
                if (validate())
                {
                    //if (!(GWControl.DIGITIZER_ONLINE == 2 && GWControl.KANTA_DIGITIZER_OFFLINE == 1))
                    //{
                    try
                    {
                        this.Cursor = Cursors.WaitCursor;
                        lblError.Text = "";
                        ReadWeightflg = false;//temp
                                              //ReadWeightflg = false;//temp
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
                    // }
                    string _TempWeight = txtWeight.Text;
                    decimal twt;
                    decimal.TryParse(_TempWeight, out twt);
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
                    #region Condition      
                    DataRow drtemp = objBL.getDataForWeight(txtTokenNo.Text.Trim());
                    if (drtemp == null)
                    {
                        MessageBox.Show("THIS TOKEN NOT FOUND");
                        return;
                    }
                    int ISCANCEL;
                    int.TryParse(drtemp["OTH_CANCEL"].ToString(), out ISCANCEL);
                    if (ISCANCEL > 0)
                    {
                        MessageBox.Show("THIS TOKEN ALREADEY CANCELED");
                        return;
                    }
                    decimal _GROSS, _TARE;
                    decimal.TryParse(drdata["OTH_GROSS"].ToString(), out _GROSS);
                    decimal.TryParse(drdata["OTH_TARE"].ToString(), out _TARE);
                    if (_GROSS > 0 && _TARE > 0)
                    {
                        lblError.ForeColor = Color.Red;
                        lblError.Text = "TRANSACTION ALREADY COMPLETED";
                        MessageBox.Show(lblError.Text);
                        return;
                    }
                    double Weight = Convert.ToDouble(_TempWeight);
                    timer1.Stop();
                    int Inout = 0;
                    if (cbWeightmentType.SelectedItem.ToString().ToLower() == "outward")
                    {
                        Inout = 1;
                    }
                    else
                    {
                        Inout = 2;
                    }

                    string Gweight = "0", Tweight = "0";
                    int TranType = 0;
                    if (Inout == 1)
                    {
                        if (_TARE == 0 && _GROSS > 0)
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "OUTWARD GROSS DONE BEFORE TARE";
                            timer1.Start();
                            MessageBox.Show(lblError.Text);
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
                                lblError.Text = "GROSS WEIGHT SHOULD BE LESS THAN TARE WEIGHT";
                                timer1.Start();
                                MessageBox.Show(lblError.Text);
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
                            timer1.Start();
                            MessageBox.Show(lblError.Text);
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
                                lblError.Text = "GROSS WEIGHT SHOULD BE GREATER THAN TARE WEIGHT";
                                timer1.Start();
                                MessageBox.Show(lblError.Text);
                                return;
                            }
                        }
                    }

                    if (WFirst_Second == 2)
                    {
                        int _Temp_perty;
                        int.TryParse(txtNoofParty.Text, out _Temp_perty);
                        if (_Temp_perty < 1)
                        {
                            //lblError.Text = "NO OF PARTY SHOULD BE GREATER THAN ZERO";
                            //timer1.Start();
                            //MessageBox.Show(lblError.Text);
                            //return;
                        }
                    }
                    int N50BAG, N100BAG;
                    int.TryParse(txt50kgBag.Text, out N50BAG);
                    int.TryParse(txt100Kgbag.Text, out N100BAG);
                    /*
              
                   if (WFirst_Second == 1 && GWControl.OTH_MAX_TIME_GAP_BETWEEN_TOKEN_TO_FIRST_WEIGHT_IN_MINUTES > 0)
                   {
                       if (GWControl.CheckAbnormalStatus_OTH(txtTokenNo.Text.Trim(), "3"))
                       {
                           lblError.ForeColor = Color.Red;
                           lblError.Text = "ALREADY TAG WITH  REASON(4)  \"MAX TIME GAP BETWEEN TOKEN TO FIRSTWEIGHT TIME\"";
                           timer1.Start();
                           MessageBox.Show(lblError.Text);
                           return;
                       }
                       DateTime tokDatetime = Convert.ToDateTime(drdata["OTH_TOKENDATETIME"].ToString());
                       string DiffMin = "0"; int reason = 0;
                       if (!objBL.CheckValidDiffTokenToFirstWeight(tokDatetime, txtTokenNo.Text.Trim(), GWControl.KANTA_COUNTERNO.ToString(), txtTruckNo.Text.Trim(), out DiffMin, out reason))
                       {
                           if (!GWControl.CheckAbnormalAllow_Oth(txtTokenNo.Text.Trim(), reason.ToString()))
                           {
                               lblError.ForeColor = Color.Red;
                               lblError.Text = "ABNORMALLY COMING LATE FOR FIRST WEIGHT";
                               timer1.Start();
                               MessageBox.Show(lblError.Text);
                               return;
                           }
                       }
                   }
                   else if (WFirst_Second == 2 && GWControl.OTH_MAX_TIME_GAP_BETWEEN_FIRST_TO_SECOND_WEIGHT_IN_MINUTES > 0)
                   {

                       if (GWControl.CheckAbnormalStatus_OTH(txtTokenNo.Text.Trim(), "4"))
                       {
                           lblError.ForeColor = Color.Red;
                           lblError.Text = "ALREADY TAG WITH  REASON(4)  \"MAX TIME GAP BETWEEN FIRSTWEIGHT TO SECONDWEIGHT TIME\"";
                           timer1.Start();
                           MessageBox.Show(lblError.Text);
                           return;
                       }
                       DateTime tokTrandt = new DateTime();
                       if (TranType == 2)
                       {
                           tokTrandt = Convert.ToDateTime(drdata["OTH_TAREDATETIME"].ToString());
                       }
                       else
                       {
                           tokTrandt = Convert.ToDateTime(drdata["OTH_GROSSDATETIME"].ToString());
                       }
                       string DiffMin = "0"; int reason = 0;
                       if (!objBL.CheckValidDiffFirstToSecond(tokTrandt, txtTokenNo.Text.Trim(), GWControl.KANTA_COUNTERNO.ToString(), txtTruckNo.Text.Trim(), out DiffMin, out reason))
                       {
                           if (!GWControl.CheckAbnormalAllow_Oth(txtTokenNo.Text.Trim(), reason.ToString()))
                           {
                               lblError.ForeColor = Color.Red;
                               lblError.Text = "ABNORMALLY COMING LATE FOR SECOND WEIGHT";
                               timer1.Start();
                               MessageBox.Show(lblError.Text);
                               return;
                           }
                       }
                   }
                   if (Convert.ToDouble(Tweight) > 0 && GWControl.OTH_TRUCK_STANDARD_TARE_WEIGHT_IN_KG > 0)
                   {
                       if (GWControl.CheckAbnormalStatus_OTH(txtTokenNo.Text, "1"))
                       {
                           lblError.ForeColor = Color.Red;
                           lblError.Text = "ALREADY  TAG WITH REASON(1)  \" ABNORMAL WEIGHT OF TRUCK FROM STANDARD TARE WEIGHT\"";
                           timer1.Start();
                           MessageBox.Show(lblError.Text);
                           return;
                       }
                       string ReTokNo = "0";
                       decimal LastWTare = objBL.getTrcukLastTareWeight(txtTruckNo.Text.Trim(), out ReTokNo);
                       if (LastWTare > 0)
                       {
                           string Wt = GWControl.OTH_TRUCK_STANDARD_TARE_WEIGHT_IN_KG.ToString();
                           decimal diff = (Convert.ToDecimal(Tweight) * 100) - (LastWTare * 100);
                           decimal DWT = Convert.ToDecimal(Wt);
                           if (diff > DWT || (diff + DWT) < 0)
                           {
                               GWControl.InsertAbnormal_Oth(txtTokenNo.Text, ReTokNo, txtTruckNo.Text, GWControl.KANTA_COUNTERNO.ToString(), "0", "1", "ABNORMAL WEIGHT OF TRUCK FROM STANDARD TARE WEIGHT(" + diff + ")");
                               if (!GWControl.CheckAbnormalAllow_Oth(txtTokenNo.Text, "1"))
                               {

                                   lblError.ForeColor = Color.Red;
                                   timer1.Start();
                                   lblError.Text = "ABNORMAL WEIGHT OF TRUCK FROM STANDARD TARE WEIGHT(" + diff + ")";
                                   MessageBox.Show(lblError.Text);
                                   return;
                               }
                           }
                       }
                   }
                   if (txt50kgBag.Visible == true)
                   {
                       if (GWControl.OTH_SUGAR_WEIGHT_ABNORMAL_IMPLEMENT > 0)
                       {
                           if (GWControl.CheckAbnormalStatus_OTH(txtTokenNo.Text, "2"))
                           {
                               lblError.ForeColor = Color.Red;
                               lblError.Text = "ALREADY  TAG WITH REASON(2)  \" ABNORMAL SUGAR WEIGHT FOUND\"";
                               timer1.Start();
                               MessageBox.Show(lblError.Text);
                               return;
                           }
                       }
                       decimal Gross;
                       decimal.TryParse(Gweight, out Gross);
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
                       decimal DWT = Convert.ToDecimal(GWControl.OTH_ALLOW_SUGAR_WEIGHT_DIFF_IN_KG);
                       if (GWControl.FACTORY_CODE == 55 && txtItemCode.Text.Trim() == "32")
                       {
                           DWT = Convert.ToDecimal(GWControl.OTH_ALLOW_SUGAR_WEIGHT_DIFF_IN_KG_2);
                       }
                       _BAGWEIGHT = Convert.ToDecimal(SweightWBag) / 100;
                       _BAGWEIGHTDIFF = diff / 100;
                       if (diff > DWT || (diff + DWT) < 0)
                       {
                           if (GWControl.OTH_SUGAR_WEIGHT_ABNORMAL_IMPLEMENT > 0)
                           {
                               GWControl.InsertAbnormal_Oth(txtTokenNo.Text, "0", txtTruckNo.Text, GWControl.KANTA_COUNTERNO.ToString(), "0", "2", "ABNORMAL SUGAR WEIGHT FOUND " + SweightWBag + "/" + Convert.ToInt32(Fweight * 100), ((int)diff).ToString());
                               bool IsAllowByUser = GWControl.CheckAbnormalAllow_Oth(txtTokenNo.Text, "2");
                               if (!IsAllowByUser)
                               {
                                   lblError.ForeColor = Color.Red;
                                   timer1.Start();
                                   lblError.Text = "ABNORMAL SUGAR WEIGHT FOUND " + SweightWBag + "/" + Convert.ToInt32(Fweight * 100);
                                   timer1.Start();
                                   MessageBox.Show(lblError.Text);
                                   return;
                               }
                               if (GWControl.OTH_SUGAR_WEIGHT_ABNORMAL_IMPLEMENT == 2)
                               {
                                   int DbAllowSugDiff = GWControl.GetAllowSugarDiff_Oth(txtTokenNo.Text, "2");
                                   if (diff > DbAllowSugDiff || (diff + DbAllowSugDiff) < 0)
                                   {
                                       lblError.ForeColor = Color.Red;
                                       timer1.Start();
                                       lblError.Text = " ABNORMAL SUGAR WEIGHT FOUND \n ALLOW DIFF=> " + DbAllowSugDiff + " KG \n DIFF FOUND=> " + (int)diff + " KG";
                                       timer1.Start();
                                       MessageBox.Show(lblError.Text);
                                       return;
                                   }
                               }

                           }
                           else
                           {
                               lblError.ForeColor = Color.Red;
                               timer1.Start();
                               lblError.Text = "ABNORMAL SUGAR WEIGHT FOUND " + SweightWBag + "/" + Convert.ToInt32(Fweight * 100);
                               timer1.Start();
                               MessageBox.Show(lblError.Text);
                               return;
                           }
                       }
                      
                }
                   */
                    #endregion

                    DateTime TDate = VibrantLib.Classes.Constr.getDateTime();
                    #region Image Save
                    FImagName = " "; BImagName = " ";
                    if (Retry == 0)
                    {
                        if (CameraMode == 1 || CameraMode == 3)
                        {
                            //if (!axVLCPlugin21.playlist.isPlaying)
                            //{
                            //    axVLCPlugin21_StreamStopped();
                            //    Retry = 0;
                            //    timer1.Start();
                            //    return;
                            //}
                            //else
                            //{
                            FImagName = txtTokenNo.Text + "-" + TDate.ToString("yyyyMMdd_HHmmss") + "OTHF.bmp";
                            string msgerror = "";
                            SaveToPictures(m_lRealHandle1, FImagName, out msgerror);
                            if (msgerror.Length == 0)
                            {
                                msgerror = "";
                                if (!cmd.CopyImageToServer(FImagName, out msgerror))
                                {
                                    Retry = 0;
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = msgerror + " IMAGE NOT COPY";
                                    timer1.Start();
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
                            //}
                        }
                        if (CameraMode == 2 || CameraMode == 3)
                        {
                            //if (!axVLCPlugin22.playlist.isPlaying)
                            //{
                            //    axVLCPlugin22_StreamStopped();
                            //    Retry = 0;
                            //    timer1.Start();
                            //    return;
                            //}
                            //else
                            //{
                            BImagName = txtTokenNo.Text + "-" + TDate.ToString("yyyyMMdd_HHmmss") + "OTHB.bmp";
                            string msgerror = "";
                            //  cmd.SaveToPictures(axVLCPlugin22, BImagName, out msgerror);
                            SaveToPictures(m_lRealHandle2, BImagName, out msgerror);
                            if (msgerror.Length == 0)
                            {
                                msgerror = "";
                                if (!cmd.CopyImageToServer(BImagName, out msgerror))
                                {
                                    Retry = 0;
                                    lblError.ForeColor = Color.Red;
                                    lblError.Text = msgerror + " IMAGE NOT COPPIED TO SERVER";
                                    timer1.Start();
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
                            //}
                        }
                    }
                    #endregion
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
                    if (txtIGPNO.Text.Trim().Length > 0)
                    {
                        ManualToken = txtIGPNO.Text.Trim();
                    }
                    ManualToken = "0";
                    if (txtDriverName.Text.Trim().Length > 0)
                    {
                        Driver = txtDriverName.Text.Trim();
                    }
                    int.TryParse(txtNoofParty.Text, out _NoofParty);
                    string Result = objBL.Proc_Call(drdata["oth_unit"].ToString(), txtItemCode.Text, txtTruckNo.Text.Trim(), TDate, TIME, TranType, Inout.ToString(), txtDriverMobile.Text, cbVehicleType.Text, txtTranspoter.Text, "0", GWControl.KANTA_COUNTERNO.ToString(), Constr.currentuser, _NoofParty, Party, Address, Narretion, Gweight, Tweight, txtTokenNo.Text, N50BAG.ToString(), N100BAG.ToString(), _BAGWEIGHT.ToString(), _BAGWEIGHTDIFF.ToString(), FImagName, BImagName, _partyCode.ToString(), ManualToken, Driver, DriverDl: txtDL.Text);
                    if (Result.Length > 0)
                    {
                        SapTextWrite tw = new SapTextWrite();
                        int temp;
                        if (!int.TryParse(Result, out temp))
                        {
                            lblError.ForeColor = Color.Red;
                            lblError.Text = "ERROR:" + Result.ToString();
                            timer1.Start();
                            return;
                        }
                        UpdateLastData();
                        Retry = 0;
                        //lblError.ForeColor = Color.Green;
                        //lblError.Text = "GROSS DONE GROSS SLIP NO IS " + Result;                       
                        string Query1 = "update VIB_OTHER_CANE set oth_trans='" + txtTrans.Text.Replace("'", "") + "' where OTH_NO=" + Result;
                        VibrantLib.Classes.oracle.OracleDb.ExecuteNonQuery(Query1, Constr.constr);
                       string msg= tw.AppendOtherWeightOnSap(txtTokenNo.Text.Trim());
                        if (msg != "done")
                        {
                            MessageBox.Show(msg);
                        }
                        groupBox1.Enabled = false;
                        panel2.Visible = true;
                        Wtvalue = true;
                        card = false;
                        IsReset = true;
                        GreenBtnPrassed = false;
                        btnSave.Enabled = false;
                        if (GWControl.OTH_AUDIT_LOG_IMPLEMENT == 1)
                        {
                            int txtnumber;
                            int.TryParse(txtTokenNo.Text.Trim(), out txtnumber);
                            double Qtls = Weight;
                            GWControl.InsertAUDIT_TXN_OTHER(txtnumber.ToString(), "2", Qtls.ToString(), GWControl.KANTA_COUNTERNO.ToString(), Constr.currentuser, "0");
                            IsAuditLog = false;
                        }
                        if (WFirst_Second == GWControl.OTH_WEIGHT_PRINT_MODE || GWControl.OTH_WEIGHT_PRINT_MODE == 3)
                        {
                            int PrintCount = 0;
                        RePrint:
                            if (GWControl.OTH_DIRECT_PRINT_ON__WEIGHT_IMPLEMENT == 1 || PrintCount > 0)
                            {
                                if (PrintCount == 0)
                                {
                                    DialogResult DRes = MessageBox.Show("Do You Want to Print?", "Print Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                                    if (DRes != DialogResult.Yes)
                                    {
                                        goto PrintExit;
                                    }
                                }

                                if (GWControl.FACTORY_CODE == 99)
                                {
                                    PrintImg _PRINT = new PrintImg(txtTokenNo.Text.Trim());
                                    _PRINT.ShowDialog();

                                }
                                else
                                {
                                    string Query = "SELECT * FROM VIEW_OTH_WEIGHT_PRINT where OTH_NO=" + Result;
                                    DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                                    if (PurchyData != null && PurchyData.Rows.Count == 0)
                                    {
                                        MessageBox.Show("Data Not Found");
                                        timer1.Start();
                                        return;
                                    }
                                    GWControl Ctrl = new GWControl();
                                    Ctrl.GetPurchyData(52, PurchyData);
                                }
                            }
                            PrintCount++;
                            if (GWControl.OTH_ASK_FOR_REPRINT_ON_WEIGHT == 1)
                            {
                                DialogResult DRes = MessageBox.Show("Do You Want to Reprint?", "Print Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                                if (DRes == DialogResult.Yes)
                                {
                                    goto RePrint;
                                }
                            }

                           
                        }
                    PrintExit:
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
        }

        void SaveToPictures(Int32 m_lRealHandle, string sBmpPicFileName, out string msgerror)
        {
            msgerror = "";
            //string filepathNew = @"ImgFileBackup/" + sBmpPicFileName;
            //if (!CHCNetSDK.NET_DVR_CapturePicture(m_lRealHandle, filepathNew))
            //{
            //    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
            //    msgerror = "NET_DVR_CapturePicture failed, error code= " + iLastErr;
            //    return;
            //}
            //return;

        }
        private void UpdateLastData()
        {
            lblLastToken.Text = txtTokenNo.Text.Trim();
            lblLastItem.Text = txtItemCode.Text.ToString().Trim() + "/" + txtItemName.Text.Trim();
            lblLastTruck.Text = txtTruckNo.Text.Trim();
            lblLastWtype.Text = cbWeightmentType.Text.Trim();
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
                lblLastGross.Text = Convert.ToDecimal(dr["OTH_GROSS"].ToString()).ToString("0");
                lblLastTare.Text = Convert.ToDecimal(dr["OTH_TARE"].ToString()).ToString("0");
                if(dr["GrossTime"].ToString().Trim().Length>5)
                txtGrossTime.Text = "Gross Time: " + dr["GrossTime"].ToString().Trim();
                if (dr["TareTime"].ToString().Trim().Length > 5)
                    txtTareTime.Text = "Tare Time: " + dr["TareTime"].ToString().Trim();
            }
            lbllASTFinalWeight.Text = txtFinalWeight.Text.Trim();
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
                    //if (CameraMode == 1 || CameraMode == 3)
                    //{
                    //    if (!axVLCPlugin21.playlist.isPlaying)
                    //    {
                    //        axVLCPlugin21_StreamStopped();
                    //        Thread.Sleep(1000 * 2);
                    //        PlayCam();
                    //        Thread.Sleep(1000 * 5);
                    //        return;
                    //    }
                    //}
                    //if (CameraMode == 2 || CameraMode == 3)
                    //{
                    //    if (!axVLCPlugin22.playlist.isPlaying)
                    //    {
                    //        axVLCPlugin22_StreamStopped();
                    //        Thread.Sleep(1000 * 2);
                    //        PlayCam();
                    //        Thread.Sleep(1000 * 5);
                    //        return;
                    //    }
                    //}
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
                    lblGrossWT.Text = TempS + " KG";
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
                            //txtWeight.Text = (Convert.ToDouble(TempS) / 100).ToString("0.00");
                            txtWeight.Text = (Convert.ToDouble(TempS)).ToString("0");
                            DisplaySugarWeight();
                        }
                        else
                        {
                            return;
                        }
                        //if (GWControl.AUDIT_LOG_IMPLEMENT == 1 & IsAuditLog)
                        //{
                        //    int wkg, txtnumber;
                        //    int.TryParse(TempS, out wkg);
                        //    int.TryParse(txtTokenNo.Text.Trim(), out txtnumber);
                        //    if (wkg >= GWControl.AUDIT_MINIMUM_WEIGHT_IN_KG)
                        //    {
                        //        decimal Qtls = (decimal)wkg / 100;
                        //        GWControl.InsertAUDIT_TXN(txtnumber.ToString(), "2", Qtls.ToString(), txtCounterNo.Text.Trim(), Constr.currentuser, "0", "0");
                        //        IsAuditLog = false;
                        //    }
                        //}
                        lblGrossWT.ForeColor = Color.Green;
                    }
                    else
                    {
                        if (TempS == "0")
                        {
                            txtWeight.Text = "0";
                        }
                        lblGrossWT.ForeColor = Color.Red;
                    }
                    //if (lblLastToken.Text.Trim().Length > 0 && Convert.ToInt32(TempS) == 0)
                    //{
                    //    CountSWt = 500;
                    //}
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
                    //var st = new StackTrace(ex, true);
                    //// Get the top stack frame
                    //var frame = st.GetFrame(0);
                    //// Get the line number from the stack frame
                    //var line = frame.GetFileLineNumber();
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
            //StreamReader sr = new StreamReader("weight.txt");
            //s = sr.ReadToEnd();
            //sr.Close();
            //if (GWControl.DIGITIZER_ONLINE == 2 && GWControl.KANTA_DIGITIZER_OFFLINE == 1)
            //{
            //    s = txtMweight.Text.Trim() == "" ? "0" : txtMweight.Text.Trim();
            //}
            timer1.Interval = 100;
            if (s != null && s != "")
            {
                CardFirst();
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
            //if (txt50kgBag.Visible == true)
            //{
            //    if (GWControl.OTH_ZERO_SUGAR_BAG_ALLOW != 1)
            //    {
            //        int N50BAG, N100BAG;
            //        int.TryParse(txt50kgBag.Text, out N50BAG);
            //        int.TryParse(txt100Kgbag.Text, out N100BAG);
            //        if (txt50kgBag.Text == "")
            //        {
            //            errorProvider1.SetError(txt50kgBag, "Cannot Be Blank");
            //            isvalidate = false;
            //        }
            //        if (txt100Kgbag.Text == "")
            //        {
            //            errorProvider1.SetError(txt100Kgbag, "Cannot Be Blank");
            //            isvalidate = false;
            //        }
            //        if ((N50BAG + N100BAG) <= 0)
            //        {
            //            errorProvider1.SetError(txt50kgBag, "Value Should be Greater Than Zero");
            //            errorProvider1.SetError(txt100Kgbag, "Value Should be Greater Than Zero");
            //            isvalidate = false;
            //        }
            //    }
            //}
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
        }

        private void GrossWeighment_FormClosed(object sender, FormClosedEventArgs e)
        {
            port.Close();
        }

        private void cbTruckNO_Leave(object sender, EventArgs e)
        {

        }

        private void cbTruckNO_SelectedIndexChanged(object sender, EventArgs e)
        {
            AllReset();
        }

        private void txt100Kgbag_TextChanged(object sender, EventArgs e)
        {
            DisplaySugarWeight();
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

        private void txtPartyCode_TextChanged(object sender, EventArgs e)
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

        private void txtPartyCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtPartyHelp();
            }
        }

        void txtPartyHelp()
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
            if (Inout == 1)
            {
                DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT VD_CODE,VD_NAME FROM VIB_OTH_VENDOR WHERE VD_TYPE=3 ORDER BY VD_CODE", Constr.constr);
                helpdialog hvr = new helpdialog(dtHelp, txtPartyCode, 1);
                hvr.ShowDialog();
            }
            else
            {
                DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT VD_CODE,VD_NAME FROM VIB_OTH_VENDOR WHERE VD_TYPE=2 ORDER BY VD_CODE", Constr.constr);
                helpdialog hvr = new helpdialog(dtHelp, txtPartyCode, 1);
                hvr.ShowDialog();
                //return oracle.OracleDb.get_String("select vd_name from VIB_OTH_VENDOR where vd_code='" + partyCode + "' and VD_TYPE=2", Constr.constr);
            }


          
           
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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtNarration_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTrans_TextChanged(object sender, EventArgs e)
        {
            txtTranspoter.Text = "";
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

        private void txtTrans_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtTranspoterHelp();
            }
        }

        private void txtTrans_DoubleClick(object sender, EventArgs e)
        {
            txtTranspoterHelp();
        }
        void txtTranspoterHelp()
        {
            DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT VD_CODE,VD_NAME FROM VIB_OTH_VENDOR where VD_TYPE=1 ORDER BY VD_CODE", Constr.constr);
            helpdialog hvr = new helpdialog(dtHelp, txtTrans, 1);
            hvr.ShowDialog();
        }

        private void txtTokenNo_DoubleClick(object sender, EventArgs e)
        {
            txtHelp();
        }

        private void txtTokenNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtHelp();
            }
        }
        private void txtHelp()
        {
            DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table("Select OTH_NO,OTH_TRUCK,(cast(OTH_NO as varchar)+'_'+OTH_TRUCK)TranData,format(OTH_TOKENDATETIME,'dd/MM/yyyy')TokenDate,OTH_gross Gross,oth_tare Tare from VIB_OTHER_CANE where (oth_gross = 0 or oth_tare = 0) and oth_cancel = 0 order by OTH_NO desc", Constr.constr);
            helpdialog hvr = new helpdialog(dtHelp, txtTokenNo, 2);
            hvr.ShowDialog();
        }

        public Oth_SugarWeight()
        {
            GWControl.SetData(0);
            //if (GWControl.KANTA_XP_SYSTEM == 1)
            //{
            //    System.IO.File.WriteAllText("vibclose.txt", "");
            //    System.Diagnostics.Process.Start("CloseError.exe");
            //}
            InitializeComponent();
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
