using NFCcardreader;
using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Web;
using System.IO.Ports;
using System.Media;
using VibrantLib.Classes;
using VibrantLib.Classes.Weighment;
using VibrantLib.Speech;
using System.IO;

namespace CaneDevelopment.Weighments.Other
{

    public partial class Oth_GatePassSmart : SForm
    {
        OtherWeightment_BL objBL = new OtherWeightment_BL();
        PurTokenCaneWt objToken = new PurTokenCaneWt();
        
        SmartCard smCard = new SmartCard();
        Speaker speaker = new Speaker();
        public static int CameraMode = 0;
        int Retry = 0;
        string FImagName = ""; string BImagName = "";
        VibrantLib.Server.Command cmd = null;
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        string[] AnprUserList = new string[1];
        private static string LastAnprTruck = "";
        string CardNo = "";
        public Oth_GatePassSmart()
        {
            InitializeComponent();
        }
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
                    password =HttpUtility.UrlEncode(password);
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
        private void Oth_GatePass_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();
                bool data = rblsugar.Checked;
                if (GWControl.KANTA_COUNTERNO <= 0)
                {
                    MessageBox.Show("COUNTER NO NOT SET");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
                }
                if (GWControl.KANTA_COUNTERNO != 0)
                {   
                    PlayCam();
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
                DataTable dtItem = objBL.getItemList();
                if (dtItem == null || dtItem.Rows.Count == 0)
                {
                    MessageBox.Show("ITEM DATA NOT FOUND");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
                }
                DataTable dtcmny = objBL.getCompanyList();//need
                if (dtcmny == null || dtcmny.Rows.Count == 0)
                {
                    MessageBox.Show("Company DATA NOT FOUND");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
                }
                PSugar.Visible = false;
                DataTable dtTrcuk = objBL.getTruck();
                //cbCompany.DataSource = dtcmny;
                //cbCompany.DisplayMember = "c_name";
                //cbCompany.ValueMember = "c_code";
                bool IsConnected = false;
                string cardnumber = smCard.getCardNumber(out IsConnected);

                //string[] anpripdata = GWControl.KANTA_CameraI_IP.Split(new Char[] { ':' });
                //if (anpripdata.Length == 2)
                //{
                //    // string AnprUser = anpr.btnLogin_Click("172.16.2.168", "8000", "admin", "dsw@12345");
                //    string AnprUser = anpr.btnLogin_Click(anpripdata[0], anpripdata[1], GWControl.KANTA_CameraI_User, GWControl.KANTA_CameraI_Pass);
                //    AnprUserList[0] = AnprUser;
                //    anpr.btn_SetAlarm_Click(AnprUserList);
                //    anpr.btnStartListen_Click(GWControl.LocalIPAddress, "8081");
                //    timer1.Start();
                //}
                //else
                //{
                //    MessageBox.Show("Invalid Camera IP  & Port" + GWControl.KANTA_CameraI_IP);
                //}


                if (GWControl.FACTORY_CODE == 52)
                {
                    if (System.Configuration.ConfigurationManager.AppSettings["OthCompany"] != null)
                    {
                        //string _Comp = System.Configuration.ConfigurationManager.AppSettings["OthCompany"].ToString();
                        //int _Tcmp;
                        //if (int.TryParse(_Comp, out _Tcmp))
                        //{
                        //    if (_Tcmp == 1)
                        //    {
                        //        rblsugar.Checked = true;
                        //    }
                        //    if (_Tcmp == 2)
                        //    {
                        //        rbldistillery.Checked = true;
                        //    }
                        //}
                        //else
                        //{
                        //    MessageBox.Show("OthCompany Key Value Should be Numeric");
                        //    this.BeginInvoke(new MethodInvoker(Close));
                        //    return;
                        //}
                    }
                    else
                    {
                        MessageBox.Show("OthCompany Key Not Persent in AppConfig");
                        this.BeginInvoke(new MethodInvoker(Close));
                        return;
                    }
                }
                else
                {
                    //rblsugar.Checked = false;
                    //rbldistillery.Checked = false;
                }               
                //cbWtType.SelectedIndex = -1;
              
                //if (dtTrcuk != null && dtTrcuk.Rows.Count > 0)
                //{
                //    AutoCompleteStringCollection coll = new AutoCompleteStringCollection();

                //    foreach (DataRow truckCode in dtTrcuk.Rows)
                //    {
                //        coll.Add(truckCode["OTH_TRUCK"].ToString().Trim());
                //    }
                //    txtTruckNo.AutoCompleteMode = AutoCompleteMode.Suggest;
                //    txtTruckNo.AutoCompleteSource = AutoCompleteSource.CustomSource;
                //    txtTruckNo.AutoCompleteCustomSource = coll;
                //}
                if (GWControl.OTH_PARTY_MASTER_IMPLEMENT == 1)
                {
                    txtPartyCode.Visible = true;
                    //txtPartyName.Width = 198;
                    //txtPartyName.Location = new Point(213, 75);
                    //txtPartyCode.TabStop = true;
                    //txtPartyName.TabStop = false;
                    txtPartyName.ReadOnly = true;
                    //txtAddress.ReadOnly = true;
                    //txtAddress.TabStop = false;
                    txtPartyCode.ReadOnly = false;
                }
                else
                {
                    txtPartyCode.Visible = false;
                    //txtPartyName.Width = 271;
                    //txtPartyName.Location = new Point(140, 75);
                    //txtPartyCode.TabStop = false;
                   // txtPartyName.TabStop = true;
                    txtPartyName.ReadOnly = false;
                    txtAddress.ReadOnly = false;
                    //xtAddress.TabStop = true;
                    txtPartyCode.ReadOnly = true;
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
                //cbCompany.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            rblsugar.Focus();              
        }
       
        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void UpdateLastData()
        {
            lblLastToken.Text = txtToken.Text.Trim();
            //lblLastItem.Text = cbItem.SelectedValue.ToString().Trim() + "/" + cbItem.Text.Trim();
            lblLastTruck.Text = txtTruckNo.Text.Trim();
            //lblLastWtype.Text = cbWtType.Text.Trim();

        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (validate())
                {
                    if (MessageBox.Show("Do You Want Process?", "Process Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        #region Validate
                        string TruckMgs = "";
                        bool TruckValidate = objBL.CheckTruckForGatePass(txtTruckNo.Text.Trim(), out TruckMgs);
                        if (TruckValidate)
                        {

                            MessageBox.Show(TruckMgs);
                            txtTruckNo.Text = "";
                            txtTruckNo.Focus();
                            return;
                        }
                        #endregion
                        string Cno = "";
                        #region Card               
                        try
                        {
                            bool IsConnected = false;
                            string cardnumber = smCard.getCardNumber(out IsConnected);
                            if (cardnumber.Length < 1)
                            {
                                if (IsConnected)
                                {
                                    speaker.Speak(@"WAV\PUT TOKEN CARD FOR NEXT WEIGHMENT.wav");
                                    MessageBox.Show("Put the Card on Cardreader");
                                }
                                CardNo = "";
                                return;
                            }
                            CardNo = cardnumber;
                            int _mg;
                            string mg = AssCardNo.GetCardMode(CardNo);
                            Cno = AssCardNo.GetCardNo(CardNo);
                            if (mg == null || mg == "")
                            {
                                MessageBox.Show("This Card Not Valid");
                                CardNo = "";
                                return;
                            }
                            int.TryParse(mg, out _mg);
                            if (_mg != 8)
                            {
                                MessageBox.Show("This Card Not Vaild For Mode Group " + _mg);
                                CardNo = "";
                                return;
                            }
                            int _CardStatus = objToken.CheckCardStatus(CardNo);
                            if (_CardStatus > 0)
                            {
                                string _cardmode = "";
                                if (_CardStatus == 7)
                                    _cardmode = "Token";
                                else if (_CardStatus == 8)
                                    _cardmode = "Pending Transaction";
                                MessageBox.Show("This Card Allready On " + _cardmode);
                                CardNo = "";
                                return;
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                        }
                        //}

                        #endregion
                        DateTime TDate = VibrantLib.Classes.Constr.getDateTime();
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
                                    //timer1.Start();
                                    return;
                                }
                                else
                                {
                                    FImagName =  "Tok"+TDate.ToString("yyyyMMdd_HHmmss") + "OTHF.bmp";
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
                                            //timer1.Start();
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
                                    //timer1.Start();
                                    return;
                                }
                                else
                                {
                                    BImagName ="Tok"+TDate.ToString("yyyyMMdd_HHmmss") + "OTHB.bmp";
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
                                            //timer1.Start();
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
                        string TIME = TDate.ToString("HHmm");
                        if (GWControl.OTH_CRUSHING_DATE_IMPLEMENT == 1)
                        {
                            if (!(TDate.TimeOfDay >= GWControl.CheDateTime))
                            {
                                TDate = TDate.AddDays(-1);
                            }
                        }
                        int Inout = 0;
                        if (rblLoading.Checked==true)
                        {
                            Inout = 1;
                        }
                        if (rblunloading.Checked == true)
                        {
                            Inout = 2;
                        }
                        string Party = " ";
                        string Address = " ";
                        string Narretion = " ";
                        string ManualToken = "0";
                        string Driver = " ";
                        string _partyCode = " ";
                        int _NoofParty, N50BAG=0, N100BAG=0;
                        if (txtPartyName.Text.Trim().Length > 0) { Party = txtPartyName.Text.Trim(); }
                        if (txtAddress.Text.Trim().Length > 0) { Address = txtAddress.Text.Trim(); }
                        if (txtNarration.Text.Trim().Length > 0) { Narretion = txtNarration.Text.Trim(); }
                        if (txtPartyCode.Text.Trim().Length > 0)
                        {
                            _partyCode = txtPartyCode.Text.Trim();
                        }
                        if (txtManualToken.Text.Trim().Length > 0)
                        {
                            ManualToken = txtManualToken.Text.Trim();
                        }
                        if (txtDriverName.Text.Trim().Length > 0)
                        {
                            Driver = txtDriverName.Text.Trim();
                        }
                        int.TryParse(txtNoofParty.Text, out _NoofParty);
                        if(txt100Kgbag.Visible==true)
                        {
                            int.TryParse(txt50kgBag.Text,out N50BAG);
                            int.TryParse(txt100Kgbag.Text, out N100BAG);
                        }
                        int CompanyType = 0;
                        if (rblsugar.Checked == true)
                        {
                            CompanyType = 1050;
                        }
                        if (rbldistillery.Checked == true)
                        {
                            CompanyType = 1060;
                        }
                        int labtest = 0;
                        if (rblyes.Checked==true)
                        {
                            labtest = 1;
                        }
                        if (rblNo.Checked == true)
                        {
                            labtest = 0;
                        }
                        string Result = objBL.Proc_Call(CompanyType.ToString(), txtitemcode.Text.Trim(), txtTruckNo.Text, TDate, TIME, 1, Inout.ToString(),txtManualDocWt.Text.Trim(),txtvechiclecode.Text.Trim(),txttransname.Text.Trim(), labtest.ToString(), GWControl.KANTA_COUNTERNO.ToString(), Constr.currentuser, _NoofParty, Party, Address, Narretion, FIMG: FImagName, BIMG: BImagName, PartyCode: _partyCode,N100BAG: N100BAG.ToString(),N50BAG:N50BAG.ToString(), ManualToken:ManualToken,Driver:Driver,CardNo: Cno);
                        if (Result.Length > 0)
                        {
                            int temp;
                            if (!int.TryParse(Result, out temp))
                            {
                                MessageBox.Show("ERROR:" + Result.ToString());
                                return;
                            }
                            txtToken.Text = Result;
                            UpdateLastData();
                            if (GWControl.OTH_TOKEN_PRINT_IMPLEMENT == 0)
                            {
                                MessageBox.Show("This Token Successfully Issued Token No is " + Result);
                            }

                            if (GWControl.OTH_TOKEN_PRINT_IMPLEMENT == 1)
                            {
                                int PrintCount = 0;
                            RePrint:
                                if (GWControl.OTH_DIRECT_PRINT_ON_TOKEN_IMPLEMENT == 1 || PrintCount > 0)
                                {
                                    string Query = "SELECT * FROM VIEW_OTH_GATEPASS_PRINT where OTH_NO=" + Result;
                                    DataTable PurchyData = VibrantLib.Classes.oracle.OracleDb.get_Table(Query, Constr.constr);
                                    if (PurchyData != null && PurchyData.Rows.Count == 0)
                                    {
                                        MessageBox.Show("Data Not Found");
                                        return;
                                    }
                                    GWControl Ctrl = new GWControl();
                                    Ctrl.GetPurchyData(51, PurchyData);
                                }
                                PrintCount++;
                                if (GWControl.OTH_ASK_FOR_REPRINT_ON_TOKEN == 1)
                                {
                                    DialogResult DRes = MessageBox.Show("Do You Want to Reprint?", "Print Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                                    if (DRes == DialogResult.Yes)
                                    {
                                        goto RePrint;
                                    }
                                }
                            }  
                            txtToken.Text = "";
                            //cbWtType.SelectedIndex = 0;
                            //cbCompany.SelectedIndex = 0;
                            //cbItem.SelectedIndex = -1;
                            txtTruckNo.Text = "";
                            RefreshControl();
                            txtitemcode.Focus();
                            //cbItem.Focus();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (rblLoading.Checked==false && rblunloading.Checked==false)
            {
                MessageBox.Show("Please Check Weighment Type");
                isvalidate = false;
            }
            if (txtitemcode.Text.Trim() == "")
            {
                errorProvider1.SetError(txtitemcode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtitemname.Text.Trim() == "")
            {
                errorProvider1.SetError(txtitemname, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtPartyCode.Text.Trim() == "")
            {
                errorProvider1.SetError(txtPartyCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtPartyName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtPartyName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTruckNo.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTruckNo, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtvechiclecode.Text.Trim() == "")
            {
                errorProvider1.SetError(txtvechiclecode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtvehiclename.Text.Trim() == "")
            {
                errorProvider1.SetError(txtvehiclename, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txttransname.Text.Trim() == "")
            {
                errorProvider1.SetError(txttransname, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtDriverName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtDriverName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtAddress.Text.Trim() == "")
            {
                errorProvider1.SetError(txtAddress, "Cannot Be Blank");
                isvalidate = false;
            }
            if (rblyes.Checked == false && rblNo.Checked == false)
            {
                MessageBox.Show("Please Check Lab test");
                isvalidate = false;
            }
            if (txt50kgBag.Visible == true)
            {
                int N50BAG, N100BAG;
                int.TryParse(txt50kgBag.Text, out N50BAG);
                int.TryParse(txt100Kgbag.Text, out N100BAG);
                if (txt50kgBag.Text == "")
                {
                    errorProvider1.SetError(txt50kgBag, "Cannot Be Blank");
                    isvalidate = false;
                }
                if (txt100Kgbag.Text == "")
                {
                    errorProvider1.SetError(txt100Kgbag, "Cannot Be Blank");
                    isvalidate = false;
                }
                if ((N50BAG + N100BAG) <= 0)
                {
                    errorProvider1.SetError(txt50kgBag, "Value Should be Greater Than Zero");
                    errorProvider1.SetError(txt100Kgbag, "Value Should be Greater Than Zero");
                    isvalidate = false;
                }
            }
            return isvalidate;
        }

        private void txtTruckNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
            //// only allow A TO Z
            //if (!char.IsLetter(e.KeyChar))
            //{
            //    e.Handled = true;
            //}
        }

        //private void cbItem_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    cbWtType.SelectedIndex = -1;
        //    if (cbItem.SelectedIndex >= 0)
        //    {
        //        int _itemtype;
        //        string Data = cbItem.SelectedValue.ToString();
        //        string ItemString = objBL.getItemInOutFLG(Data);
        //        string SugarFlg = objBL.getSugarFlag(Data);
        //        int.TryParse(ItemString, out _itemtype);
        //        if (_itemtype > 0 && _itemtype <= 2)
        //        {
        //            cbWtType.SelectedIndex = (_itemtype - 1);
        //        }
        //        if (SugarFlg == "1")
        //        {
        //            PSugar.Visible = true;
        //            cbType.SelectedIndex = 0;
        //            txt50kgBag.Text = "0";
        //            txt100Kgbag.Text = "0";
        //        }
        //        else
        //        {
        //            PSugar.Visible = false;
        //            cbType.SelectedIndex = -1;
        //            txt50kgBag.Text = "";
        //            txt100Kgbag.Text = "";
        //        }
        //    }
        //}

        private void txtPartyCode_TextChanged(object sender, EventArgs e)
        {           
            txtPartyName.Text = "";
        }

        private void txtPartyCode_Leave(object sender, EventArgs e)
        {
            if (txtPartyCode.Text.Trim().Length > 0)
            {
                txtPartyName.Text = objBL.getPartyName(txtPartyCode.Text.Trim(),"0");
                txtAddress.Text = objBL.getPartyAddress(txtPartyCode.Text.Trim(), "0");
                if (txtPartyName.Text.Trim().Length == 0)
                {
                    txtPartyCode.Text = "";
                }
                txtPartyCode.Enabled = false;
                txtPartyName.Enabled = false;
            }
        }

        private void txtPartyCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (txtitemcode.Text == "" && txtitemname.Text == "")
            {
                MessageBox.Show("Please Enter Item");
                txtPartyCode.Text = "";
                txtitemcode.Focus();
                return;
            }
            if (e.KeyCode == Keys.F1)
            {
                txtPartyHelp();
            }
        }

        void txtPartyHelp()
        {
            DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT VD_CODE,VD_NAME FROM VIB_OTH_VENDOR ORDER BY VD_CODE", Constr.constr);
            helpdialog hvr = new helpdialog(dtHelp, txtPartyCode, 1);
            hvr.ShowDialog();
        }    

        private void txtPartyCode_DoubleClick_1(object sender, EventArgs e)
        {
            txtPartyHelp();
        }

        void ItemCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT IT_CODE,IT_DESC FROM VIB_OTHER_ITEM ORDER BY IT_DESC", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtitemcode, 1);
            hvr.ShowDialog();
        }

        private void txtitemcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (rblsugar.Checked==false && rbldistillery.Checked==false)
            {
                MessageBox.Show("Please Select Plant");
                return;
            }
            if (rblLoading.Checked == false && rblunloading.Checked == false)
            {
                MessageBox.Show("Please Select Weighment Type");
                return;
            }
            if (e.KeyCode == Keys.F1)
            {
                ItemCodeHelp();
            }
        }
        private void txtitemcode_TextChanged(object sender, EventArgs e)
        {            
            txtitemname.Text = "";
            if (txtitemcode.Text.Trim().Length > 0)
            {
                txtitemname.Text = objBL.getItemName(txtitemcode.Text.Trim());
                if (txtitemname.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Invalid Item Code");
                    txtitemcode.Text = "";
                    txtitemcode.Focus();
                    return;
                }
            }
        }
        private void rblsugar_CheckedChanged(object sender, EventArgs e)
        {
            if (rblsugar.Checked == true)
            {
                groupBox1.Enabled = false;
            }
        }
        private void rbldistillery_CheckedChanged(object sender, EventArgs e)
        {
            if (rbldistillery.Checked == true)
            {
                rblsugar.Enabled = false;
            }
            if (rblsugar.Checked == true)
            {
                groupBox1.Enabled = false;
            }
        }
        private void rblLoading_CheckedChanged(object sender, EventArgs e)
        {
            //if (rblsugar.Checked==false && rbldistillery.Checked==false)
            //{
            //    MessageBox.Show("Please Select Plant");
            //    rblLoading.Checked = false;
            //    return;
            //}
            if (rblLoading.Checked == true)
            {
                rblunloading.Enabled = false;
            }
            if (rblsugar.Checked == true || rbldistillery.Checked==true)
            {
                groupBox2.Enabled = false;
            }
            txtitemcode.Focus();
        }
        private void rblunloading_CheckedChanged(object sender, EventArgs e)
        {
            //if (rblsugar.Checked == false && rbldistillery.Checked == false)
            //{
            //    MessageBox.Show("Please Select Plant");
            //    rblunloading.Checked = false;
            //    return;
            //}
            if (rblunloading.Checked == true)
            {
                rblLoading.Enabled = false;
            }
            if (rblsugar.Checked == true || rbldistillery.Checked == true)
            {
                groupBox2.Enabled = false;
            }
            txtitemcode.Focus();
        }
        private void txtitemcode_Leave(object sender, EventArgs e)
        {
           if(txtitemcode.Text.Length>0)
            {
                txtitemcode.Enabled = false;
                txtitemname.Enabled = false;
            }
        }
        private void txtTruckNo_Leave(object sender, EventArgs e)
        {
            if (txtTruckNo.Text.Length>0)
            {
                if (txtPartyCode.Text=="" && txtPartyName.Text=="")
                {
                    MessageBox.Show("Please Enter Party");
                    txtTruckNo.Text = "";
                    txtPartyCode.Focus();
                    return;
                }
                string TruckNo = objBL.GetTruckNo(txtTruckNo.Text.Trim());
                if (TruckNo=="")                    
                {
                    MessageBox.Show("Truck Not Found In Truck Master");
                    txtTruckNo.Text = "";
                    return;
                }
                DataRow dr = objBL.getTruckData(txtTruckNo.Text.Trim());
                if (dr!=null)
                {
                    txtDriverName.Text = dr["Vehicle_driver"].ToString();
                    txtvechiclecode.Text = dr["Vehicle_type"].ToString();
                    txtdriverlicence.Text = dr["Driver_licence"].ToString();
                }
                txtTruckNo.Enabled = false;
            }
        }
        private void txtvechiclecode_Leave(object sender, EventArgs e)
        {
            if (txtvechiclecode.Text.Length>0)
            {
                txtvechiclecode.Enabled = false;
                txtvehiclename.Enabled = false;
            }
        }
        private void txtManualDocWt_Leave(object sender, EventArgs e)
        {
            if (txtManualDocWt.Text.Length>0)
            {
                if (txtManualDocWt.Text=="")
                {
                    MessageBox.Show("Please Enter Vehicle Type");
                    txtManualDocWt.Text = "";
                    txtvechiclecode.Focus();
                    return;
                }
                txtManualDocWt.Enabled = false;
            }
        }       
        private void txtDriverName_Leave(object sender, EventArgs e)
        {
            if (txttransname.Text=="")
            {
                MessageBox.Show("Please Enter Transporter Name");
                txtDriverName.Text = "";
                txttransname.Focus();
                return;
            }
            if (txtDriverName.Text.Length>0)
            {
                txtDriverName.Enabled = false;
            }
        }
        private void txtAddress_Leave(object sender, EventArgs e)
        {
            if(txtDriverName.Text=="")
            {
                MessageBox.Show("Please Enter Driver Name");
                txtAddress.Text = "";
                txtDriverName.Focus();
                return;
            }
            if (txtAddress.Text.Length>0)
            {
                txtAddress.Enabled = false;
            }
        }
        private void rblyes_CheckedChanged(object sender, EventArgs e)
        {
            if (txtAddress.Text=="")
            {
                MessageBox.Show("Please Enter Address");
                rblyes.Checked = true;
                return;
            }
            if (rblyes.Checked==true)
            {
                rblNo.Enabled = false;
            }
        }
        private void rblNo_CheckedChanged(object sender, EventArgs e)
        {
            if (txtAddress.Text == "")
            {
                MessageBox.Show("Please Enter Address");
                rblyes.Checked = true;
                return;
            }
            if (rblNo.Checked==true)
            {
                rblyes.Enabled = false;
            }
        }

        private void btnrefresh_Click(object sender, EventArgs e)
        {
            RefreshControl();
        }
        void RefreshControl()
        {
            rbldistillery.Enabled = true;
            rbldistillery.Checked = false;
            rblsugar.Enabled = true;
            rblsugar.Checked = false;
            rblunloading.Enabled = true;
            rblLoading.Enabled = true;
            rblunloading.Checked = false;
            rblLoading.Checked = false;
            txtitemcode.Enabled = true;
            rblyes.Checked = false;
            rblNo.Checked = false;
            //txtitemname.Enabled = true;
            txtPartyCode.Enabled = true;
            //txtPartyName.Enabled = true;
            txtTruckNo.Enabled = true;
            txtvechiclecode.Enabled = true;
            //txtvehiclename.Enabled = true;
            txtManualDocWt.Enabled = true;
            txttransname.Enabled = true;
            txtDriverName.Enabled = true;
            txtAddress.Enabled = true;
            rblNo.Enabled = true;
            rblyes.Enabled = true;
            groupBox1.Enabled = true;
            groupBox2.Enabled = true;
            txtitemcode.Text = "";
            txtitemname.Text = "";
            txtPartyCode.Text = "";
            txtPartyName.Text = "";
            txtTruckNo.Text = "";
            txtvechiclecode.Text = "";
            txtvehiclename.Text = "";
            txtManualDocWt.Text = "";
            txttransname.Text = "";
            txtDriverName.Text = "";
            txtAddress.Text = "";
            txtdriverlicence.Text = "";
        }
        void VehicleCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT VT_CODE,VT_NAME FROM VehicleType ORDER BY VT_CODE", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtvechiclecode, 1);
            hvr.ShowDialog();
        }

        private void txtvechiclecode_KeyDown(object sender, KeyEventArgs e)
        {
            if (txtTruckNo.Text=="")
            {
                MessageBox.Show("Please Enter Truck Number");
                txtvechiclecode.Text = "";
                txtvehiclename.Text = "";
                txtTruckNo.Focus();
            }
            if (e.KeyCode == Keys.F1)
            {
                VehicleCodeHelp();
            }
        }

        private void txtvechiclecode_TextChanged(object sender, EventArgs e)
        {
            txtvehiclename.Text = "";
            if (txtvechiclecode.Text.Trim().Length > 0)
            {
                txtvehiclename.Text = objBL.getvehicleName(txtvechiclecode.Text.Trim());
                if (txtvehiclename.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Invalid Vehicle Code");
                    txtvechiclecode.Text = "";
                    txtvehiclename.Text = "";
                    txtitemcode.Focus();
                    return;
                }
            }
        }

        private void txttransname_Leave(object sender, EventArgs e)
        {
            if (txttransname.Text.Length>0)
            {
                if (txtManualDocWt.Text=="")
                {
                    MessageBox.Show("Please Enter Doc Weight");
                    txttransname.Text = "";
                    txtManualDocWt.Focus();
                    return;
                }
                txttransname.Enabled = false;
            }
        }
        void TruckCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("Select [Vehicle_Code],[Vehicle_Owner],[Vehicle_driver] from TRUCK_MASTER", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtTruckNo, 0);
            hvr.ShowDialog();
        }
        private void txtTruckNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                TruckCodeHelp();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                timer1.Stop();
                string AnprText = GWControl.ANRTRUCK_NUMBER == null ? "" : GWControl.ANRTRUCK_NUMBER;
                //AnprText = "" + DateTime.Now.ToString("HH:mm:ss") + "^ITS_UserID_[0]_Pictype_0_Num1.jpg^ITS_UserID_[-1]_Pictype_1_Num1.jpg";
                string[] anprdata = AnprText.Split(new Char[] { '^' });
                if (anprdata.Length > 0)
                {
                    lblAnprTruck.Text = anprdata[0] + "  " + DateTime.Now.ToString("HH:mm:ss");
                    if (anprdata.Length == 3)
                    {
                        if (LastAnprTruck != anprdata[0])
                        {
                            try
                            {
                                if (PBTF.Image != null) PBTF.Image.Dispose();
                                PBTF.Image = null;
                                PBTF.Refresh();
                                if (PBTB.Image != null) PBTB.Image.Dispose();
                                PBTB.Image = null;
                                PBTB.Refresh();
                                if (File.Exists("P1.jpg"))
                                {
                                    try
                                    {
                                        File.Delete("P1.jpg");
                                    }
                                    catch (Exception ex)
                                    {
                                        //Do something
                                    }
                                }
                                if (File.Exists("P2.jpg"))
                                {
                                    try
                                    {
                                        File.Delete("P2.jpg");
                                    }
                                    catch (Exception ex)
                                    {
                                        //Do something
                                    }
                                }
                                File.Copy(anprdata[1], "P1.jpg", true);
                                File.Copy(anprdata[2], "P2.jpg", true);
                                PBTF.Image = Image.FromFile("P2.jpg");
                                PBTB.Image = Image.FromFile("P1.jpg");
                                var imageSize = PBTF.Image.Size;
                                var fitSize = PBTF.ClientSize;
                                PBTF.SizeMode = imageSize.Width > fitSize.Width || imageSize.Height > fitSize.Height ?
                                    PictureBoxSizeMode.Zoom : PictureBoxSizeMode.CenterImage;
                                PBTB.SizeMode = PictureBoxSizeMode.StretchImage;
                            }
                            catch (Exception ex)
                            {
                            }
                        }
                    }
                    LastAnprTruck = anprdata[0];
                }

            }
            catch (Exception ex)
            {
            }
            finally
            {
                timer1.Interval = 100;
                timer1.Start();
            }
        }
    }
}
