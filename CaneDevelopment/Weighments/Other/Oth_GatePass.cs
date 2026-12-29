
using sql_san;
using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.Weighment;
using Newtonsoft.Json; // Install-Package Newtonsoft.Json
using Newtonsoft.Json.Linq;
using System.Globalization;
using NFCcardreader;
using VibrantLib.Speech;
using Oracle.ManagedDataAccess.Client;
using System.Web;
using LibVLCSharp.Shared;

namespace CaneDevelopment.Weighments.Other
{
    public partial class Oth_GatePass : SForm
    {
        public static int CameraMode = 0;
        MediaPlayer mediaPlayer1;
        OtherWeightment_BL objBL = new OtherWeightment_BL();       
        SmartCard smCard = new SmartCard();
        PurTokenCaneWt objToken = new PurTokenCaneWt();
        Speaker speaker = new Speaker();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        private static string LastAnprTruck = "";
        private uint iLastErr = 0;
        private Int32 m_lRealHandle = -1;
        string CardNo = "";
        string DeviceID = "";
        string[] AnprUserList = new string[1];
        public Oth_GatePass()
        {
            InitializeComponent();
        }

        private void Oth_GatePass_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();
                txtPressMudRef.Enabled = false;
                if (GWControl.KANTA_COUNTERNO <= 0)
                {
                    MessageBox.Show("COUNTER NO NOT SET");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
                }
                if (GWControl.ANPRNUMBERAUTO == 1)
                {
                    cbAnpr.Checked = true;
                }
                else
                {
                    cbAnpr.Checked = false;
                }
                cbAnpr.Enabled = false;
                
                txtDriverName.ShortcutsEnabled = true;
                //txtDriverMobile.ShortcutsEnabled = true;
                //txtDL.ShortcutsEnabled = true;
                DataTable dtItem = objBL.getItemList();
                if (dtItem == null || dtItem.Rows.Count == 0)
                {
                    MessageBox.Show("ITEM DATA NOT FOUND");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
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
                DataTable dtcmny = objBL.getCompanyList();
                if (dtcmny == null || dtcmny.Rows.Count == 0)
                {
                    MessageBox.Show("Company DATA NOT FOUND");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
                }
                videoView1.Visible = false;           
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
                            string rtspUrl = convertedURI;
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
                   
                }
              //  cbGate.SelectedIndex = 0;
                DataTable dtTrcuk = objBL.getTruck();
                cbCompany.DataSource = dtcmny;
                cbCompany.DisplayMember = "c_name";
                cbCompany.ValueMember = "c_code";
                if (GWControl.FACTORY_CODE == 52)
                {
                    if (System.Configuration.ConfigurationManager.AppSettings["OthCompany"] != null)
                    {
                        string _Comp = System.Configuration.ConfigurationManager.AppSettings["OthCompany"].ToString();
                        int _Tcmp;
                        if (int.TryParse(_Comp, out _Tcmp))
                        {
                            cbCompany.SelectedValue = _Tcmp.ToString();
                        }
                        else
                        {
                            MessageBox.Show("OthCompany Key Value Should be Numeric");
                            this.BeginInvoke(new MethodInvoker(Close));
                            return;
                        }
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
                    cbCompany.SelectedIndex = 0;
                }
                cbItem.SelectedIndexChanged -= cbItem_SelectedIndexChanged;

                cbItem.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cbItem.AutoCompleteSource = AutoCompleteSource.ListItems;
                cbItem.DataSource = dtItem;
                cbItem.DisplayMember = "IT_DESC";
                cbItem.ValueMember = "IT_CODE";
                if (GWControl.FACTORY_CODE == 51)
                {
                    cbItem.DropDownStyle = ComboBoxStyle.DropDown;
                    cbItem.AutoCompleteMode = AutoCompleteMode.Suggest;
                    cbItem.AutoCompleteSource = AutoCompleteSource.ListItems;
                }
                cbWtType.SelectedIndex = -1;
                cbItem.SelectedIndex = -1;
                cbItem.SelectedIndexChanged += cbItem_SelectedIndexChanged;
                if (dtTrcuk != null && dtTrcuk.Rows.Count > 0)
                {
                    AutoCompleteStringCollection coll = new AutoCompleteStringCollection();

                    foreach (DataRow truckCode in dtTrcuk.Rows)
                    {
                        coll.Add(truckCode["OTH_TRUCK"].ToString().Trim());
                    }
                    txtTruckNo.AutoCompleteMode = AutoCompleteMode.Suggest;
                    txtTruckNo.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    txtTruckNo.AutoCompleteCustomSource = coll;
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
                dtDriver = objBL.getDriverMobile();
                //if (dtDriver != null && dtDriver.Rows.Count > 0)
                //{
                //    AutoCompleteStringCollection coll = new AutoCompleteStringCollection();
                //    foreach (DataRow drDriver in dtDriver.Rows)
                //    {
                //        coll.Add(drDriver["OTH_DRIVERMOB"].ToString().Trim());
                //    }
                //    txtDriverMobile.AutoCompleteMode = AutoCompleteMode.Suggest;
                //    txtDriverMobile.AutoCompleteSource = AutoCompleteSource.CustomSource;
                //    txtDriverMobile.AutoCompleteCustomSource = coll;
                //}
                dtDriver = objBL.getOTH_TRANSPORTER();
                //if (dtDriver != null && dtDriver.Rows.Count > 0)
                //{
                //    AutoCompleteStringCollection coll = new AutoCompleteStringCollection();
                //    foreach (DataRow drDriver in dtDriver.Rows)
                //    {
                //        coll.Add(drDriver["OTH_TRANSPORTER"].ToString().Trim());
                //    }
                //    txtTranspoter.AutoCompleteMode = AutoCompleteMode.Suggest;
                //    txtTranspoter.AutoCompleteSource = AutoCompleteSource.CustomSource;
                //    txtTranspoter.AutoCompleteCustomSource = coll;
                //}
                int _Gate1 = 0;
                string Gate = "";
                try
                {
                    Gate = ConfigurationManager.AppSettings["Gate"].ToString();
                    int.TryParse(Gate, out _Gate1);
                }
                catch (Exception ex11)
                {

                }

                string Query = "Select K_ANPR_FIRST from KANTA where k_id="+GWControl.KANTA_COUNTERNO;
                 DeviceID = VibrantLib.Classes.oracle.OracleDb.get_String(Query, Constr.constr);                
                if (_Gate1 > 2) _Gate1 = 2;
                if (_Gate1 < 1) _Gate1 = 1;
                //cbGate.SelectedIndex = (_Gate1 - 1);
                //if (Gate.Length > 0) cbGate.Enabled = false;
                cbCompany.Focus();

                timer1.Start();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


      



    
        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void UpdateLastData()
        {
            lblLastToken.Text = txtToken.Text.Trim();
            lblLastItem.Text = cbItem.SelectedValue.ToString().Trim() + "/" + cbItem.Text.Trim();
            lblLastTruck.Text = txtTruckNo.Text.Trim();
            lblLastWtype.Text = cbWtType.Text.Trim();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {               
                string Cno = "0";
                if (validate())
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
                    #region Card                       
                        try
                        {
                            bool IsConnected = true;
                            string cardnumber = GWControl.getUHF1();
                            if (cardnumber.Length < 5)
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
                            
                            int _CardStatus = objToken.CheckUHFStatus(CardNo);
                            if (_CardStatus > 0)
                            {                                
                                MessageBox.Show("Pending Transaction For This UHF, Tran NO" + _CardStatus);
                                CardNo = "";
                                return;
                            }
                        Cno = CardNo;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                        }
                    #endregion

                    if (Cno.Length < 5)
                    {
                        MessageBox.Show("UHF NOT FOund");
                        return;
                    }
                    lblUHF.Text = "UHF=>" + Cno;
                    string PressMudRefNo = "0";
                    if (txtPressMudRef.Enabled)
                    {
                        if (!CheckPressMudRef(txtPressMudRef.Text.Trim(), true))
                        {
                            return;
                        }
                        PressMudRefNo = txtPressMudRef.Text;
                    }
                  
                    if (txtIgpNo.Text.Trim().Length > 0 && txtIgpNo.Enabled)
                    {
                        if (cbWtType.SelectedIndex < 0)
                        {
                            MessageBox.Show("Please Select Item");
                            return;
                        }
                        string TranType = cbWtType.SelectedItem.ToString().ToLower().Trim();
                        string ITEMData = cbItem.SelectedValue.ToString();
                        if (ITEMData.Length <= 0)
                        {
                            MessageBox.Show("Please Select Item");                          
                            return;
                        }
                        string DOTruckNO = "";
                        decimal calculatedWeight = 0;
                        int SUGFlag_ = Convert.ToInt32(objBL.getSugarFlag(ITEMData));
                        string SCode_ = objBL.getSCode(ITEMData);                    
                        bool isValid = CheckFromDO(txtIgpNo.Text.Trim(), SUGFlag_, SCode_, ITEMData, out DOTruckNO, out calculatedWeight);
                        if (!isValid)
                        {
                            txtIgpNo.Focus();
                            return;
                        }
                        if (DOTruckNO.Trim() != txtTruckNo.Text.Trim())
                        {
                            MessageBox.Show("Truck Not Not Match From DO " + DOTruckNO.Trim() + " / " + txtTruckNo.Text.Trim());
                            txtTruckNo.Focus();
                            return;
                        }
                    }
                    if (txtChallanwt.Text == "")
                    {
                        txtChallanwt.Text = "0.00";
                    }


                    //string Data = cbItem.SelectedValue.ToString();
                    //int ItemWTFlag = Convert.ToInt32(objBL.getItemWTFlag(Data));
                    //int.TryParse(txtChallanwt.Text, out CHallanwt);
                    //if (ItemWTFlag == 1)
                    //{
                    //    if (CHallanwt <= 0)
                    //    {
                    //        MessageBox.Show("Please Enter Challan wt");
                    //        txtChallanwt.Focus();
                    //        return;
                    //    }
                    //    if (CHallanwt < GWControl.ChallanMIN_WT)
                    //    {
                    //        MessageBox.Show("CHALLAN WEIGHT SHOULD BE GREATER THAN OR EQUEL TO:" + GWControl.ChallanMIN_WT);
                    //        txtChallanwt.Focus();
                    //        return;
                    //    }
                    //}

                    #endregion

                    if (MessageBox.Show("Do You Want Process?", "Process Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {

                        //if (GWControl.KANTA_VOICE == 1)
                        //{
                        //    UhfTag = lblUHFDATA.Text.Trim();
                        //    if (UhfTag.Length < 5)
                        //    {
                        //        MessageBox.Show("UHF Tag Not Found");
                        //        return;
                        //    }
                        //    string Res = VibrantLib.Classes.oracle.OracleDb.get_String("sELECT top(1) OTH_NO FROM [dbo].[VIB_OTHER_CANE] where OTH_UHF='"+UhfTag+"' and OTH_CANCEL=0 and (OTH_GROSS=0 or OTH_TARE=0)", Constr.constr);
                        //    if (Res.Length > 0)
                        //    {
                        //        MessageBox.Show("THIS TAG ALREADY USE IN "+ Res);
                        //        return;
                        //    }
                        //}
                        DateTime TDate = VibrantLib.Classes.Constr.getDateTime();
                        string TIME = TDate.ToString("HHmm");
                        if (GWControl.OTH_CRUSHING_DATE_IMPLEMENT == 1)
                        {
                            if (!(TDate.TimeOfDay >= GWControl.CheDateTime))
                            {
                                TDate = TDate.AddDays(-1);
                            }
                        }
                        string FImagName = " ", BImagName = " ";
                        //string Query = "select COUNT(*) from Vib_Oth_License where license_NO='" + txtLicenseNo.Text.Trim() + "' and GETDATE() between STARTDT and ENDDATE";
                        //string Countdata = VibrantLib.Classes.oracle.OracleDb.get_String(Query, Constr.constr);
                        //if (Countdata == "0")
                        //{
                        //    Query = "select 'License not valid, Allow only From '+format(STARTDT,'dd/MM/yyyy hh:mm tt')+' To '+format(ENDDATE,'dd/MM/yyyy hh:mm tt') from Vib_Oth_License where license_NO='" + txtLicenseNo.Text.Trim() + "'";
                        //    Countdata = VibrantLib.Classes.oracle.OracleDb.get_String(Query, Constr.constr);
                        //    Countdata = Countdata.Length == 0 ? "License not valid" : Countdata;
                        //    MessageBox.Show(Countdata);
                        //    return;
                        //}
                        if (CameraMode == 1 || CameraMode == 3)
                        {                          
                            string[] anpripdata = GWControl.KANTA_CameraI_IP.Split(new Char[] { ':' });
                            FImagName = txtTruckNo.Text + "-" + TDate.ToString("yyyyMMdd_HHmmss") + "OTHEXIT.bmp";
                            //string OurResponse = httpCam.CaptureScreenCPWebRequest(FImagName, anpripdata[0], GWControl.KANTA_CameraI_User, GWControl.KANTA_CameraI_Pass);
                            string OurResponse = "";
                            SaveToPictures(mediaPlayer1, FImagName, out OurResponse);
                            if (OurResponse != "OK")
                            {
                                MessageBox.Show("Camera Error:" + OurResponse);
                                return;
                            }
                        }
                        
                        int Inout = 0;
                        if (cbWtType.SelectedItem.ToString().ToLower() == "outward")
                        {
                            Inout = 1;
                        }
                        else
                        {
                            Inout = 2;
                        }
                        string Result = objBL.Proc_Call(cbCompany.SelectedValue.ToString(), cbItem.SelectedValue.ToString(), txtTruckNo.Text, TDate, TIME, 1, Inout.ToString(), "9999999999", cbVehicleType.Text, "NA", "0", GWControl.KANTA_COUNTERNO.ToString(), Constr.currentuser, 0, PressmudRef: PressMudRefNo, Driver: txtDriverName.Text, DriverDl: "NA", CardNo: Cno);
                        if (Result.Length > 0)
                        {
                            int temp;
                            if (!int.TryParse(Result, out temp))
                            {
                                MessageBox.Show("ERROR:" + Result.ToString());
                                return;
                            }
                            txtToken.Text = Result;
                           string Query1 = "update VIB_OTHER_CANE set OTH_TOK_FIMG='"+FImagName+"',OTHER_IGP='" + txtIgpNo.Text.Trim().Replace("'", "") + "',OTHER_license='NA',oth_gate='GATE – 1',oth_trans='1',OTH_ADD='" + txtAddress.Text.Replace("'", "") + "',OTH_PARTY_NAME='" + txtPartyName.Text.Replace("'", "") + "',OTH_SUPPLIER='" + txtPartyCode.Text.Replace("'", "") + "',oth_GateRemark='" + txtNarration.Text.Replace("'", "") + "',OTH_OT_CUSTOMER='" + txtSupOneTime.Text.Trim().Replace("'", "") + "',OTH_OT_TRANS='NA',OTH_CHALLANWT='" + txtChallanwt.Text + "' where OTH_NO=" + Result;
                            VibrantLib.Classes.oracle.OracleDb.ExecuteNonQuery(Query1, Constr.constr);
                            UpdateLastData();
                            if (GWControl.OTH_TOKEN_PRINT_IMPLEMENT == 0)
                            {
                                MessageBox.Show("This Token Successfully Issued  Token No is " + Result);
                            }
                            GWControl.UHFNO1 = "";
                            GWControl.UHFNO2 = "";
                            if (GWControl.OTH_TOKEN_PRINT_IMPLEMENT == 1)
                            {
                                int PrintCount = 0;
                            RePrint:
                                if (GWControl.OTH_DIRECT_PRINT_ON_TOKEN_IMPLEMENT == 1 || PrintCount > 0)
                                {

                                    PrintImgGatePass _PRINT = new PrintImgGatePass(Result);
                                    _PRINT.ShowDialog();

                                    //if (PrintCount == 0)
                                    //{
                                    //    DialogResult DRes = MessageBox.Show("Do You Want to Print?", "Print Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                                    //    if (DRes != DialogResult.Yes)
                                    //    {
                                    //        goto PrintExit;
                                    //    }
                                    //}

                                    //Query = "SELECT * FROM VIEW_OTH_GATEPASS_PRINT where OTH_NO=" + Result;
                                    //DataTable PurchyData = VibrantLib.Classes.oracle.OracleDb.get_Table(Query, Constr.constr);
                                    //if (PurchyData != null && PurchyData.Rows.Count == 0)
                                    //{
                                    //    MessageBox.Show("Data Not Found");
                                    //    return;
                                    //}
                                    //GWControl Ctrl = new GWControl();
                                    //Ctrl.GetPurchyData(51, PurchyData);
                                }
                                //PrintCount++;
                                //if (GWControl.OTH_ASK_FOR_REPRINT_ON_TOKEN == 1)
                                //{
                                //    DialogResult DRes = MessageBox.Show("Do You Want to Reprint?", "Print Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                                //    if (DRes == DialogResult.Yes)
                                //    {
                                //        goto RePrint;
                                //    }
                                //}
                            }
                        PrintExit:
                            txtToken.Text = "";
                            cbWtType.SelectedIndex = 0;
                            //cbCompany.SelectedIndex = 0;
                            cbItem.SelectedIndex = -1;
                            txtTruckNo.Text = "";
                            txtPressMudRef.Text = "";
                           // txtDriverMobile.Text = "";
                            txtDriverName.Text = "";
                            cbVehicleType.SelectedIndex = 0;
                          //  txtTranspoter.Text = "";
                            txtPressMudRef.Text = "";
                            cbVehicleType.SelectedIndex = 0;
                          //  txtDL.Text = "";
                           // txtLicenseNo.Text = "";
                            txtIgpNo.Text = "";
                        //    txtTrans.Text = "";
                            //   cbGate.SelectedIndex = 0;
                            txtPartyCode.Text = "";
                            txtPartyName.Text = "";
                            txtNarration.Text = "";
                            txtAddress.Text = "";
                            txtSupOneTime.Text = "";
                            txtChallanwt.Text=string.Empty;

                           // txtTransOneTime.Text = "";
                            lblUHF.Text = "";
                            cbItem.Focus();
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
            if (cbItem.SelectedIndex < 0)
            {
                errorProvider1.SetError(cbItem, "Cannot Be Blank");
                isvalidate = false;
            }
            if (cbWtType.SelectedIndex < 0)
            {
                errorProvider1.SetError(cbWtType, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTruckNo.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTruckNo, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtDriverName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtDriverName, "Cannot Be Blank");
                isvalidate = false;
            }
            //if (txtDriverMobile.Text.Trim() == "")
            //{
            //    errorProvider1.SetError(txtDriverMobile, "Cannot Be Blank");
            //    isvalidate = false;
            //}
            //if (txtDriverMobile.Text.Length != 10)
            //{
            //    errorProvider1.SetError(txtDriverMobile, "Mobile Should be 10 digit");
            //    isvalidate = false;
            //}
            //if (txtTranspoter.Text.Trim() == "")
            //{
            //    errorProvider1.SetError(txtTranspoter, "Cannot Be Blank");
            //    isvalidate = false;
            //}
            if (cbVehicleType.SelectedIndex <= 0)
            {
                errorProvider1.SetError(cbVehicleType, "Cannot Be Blank");
                isvalidate = false;
            }
            //if (txtDL.Text.Trim() == "")
            //{
            //    errorProvider1.SetError(txtDL, "Cannot Be Blank");
            //    isvalidate = false;
            //}
            //if (txtLicenseNo.Text.Trim() == "")
            //{
            //    errorProvider1.SetError(txtLicenseNo, "Cannot Be Blank");
            //    isvalidate = false;
            //}
            if (txtIgpNo.Text.Trim() == "")
            {
                errorProvider1.SetError(txtIgpNo, "Cannot Be Blank");
                isvalidate = false;
            }
            //if (cbGate.SelectedIndex < 0)
            //{
            //    errorProvider1.SetError(cbGate, "Cannot Be Blank");
            //    isvalidate = false;
            //}
            //if (txtTrans.Text.Trim() == "")
            //{
            //    errorProvider1.SetError(txtTrans, "Cannot Be Blank");
            //    isvalidate = false;
            //}

            if (txtPartyCode.Text.Trim() == "")
            {
                errorProvider1.SetError(txtPartyCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtPartyName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtPartyCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtSupOneTime.Enabled && txtSupOneTime.Text.Trim() == "")
            {
                errorProvider1.SetError(txtSupOneTime, "Cannot Be Blank");
                isvalidate = false;
            }
            //if (txtTransOneTime.Enabled && txtTransOneTime.Text.Trim() == "")
            //{
            //    errorProvider1.SetError(txtTransOneTime, "Cannot Be Blank");
            //    isvalidate = false;
            //}
            if (txtPressMudRef.Enabled)
            {
                if (txtPressMudRef.Text.Trim() == "")
                {
                    errorProvider1.SetError(txtPressMudRef, "Cannot Be Blank");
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

        private void cbItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtPressMudRef.Enabled = false;
            txtPressMudRef.Text = "";
        //    txtLicenseNo.Text = "";
            cbWtType.SelectedIndex = -1;
            if (cbItem.SelectedIndex >= 0)
            {
                int _itemtype, _itemcateg;
                string Data = cbItem.SelectedValue.ToString();
                string ItemString = objBL.getItemInOutFLG(Data);
                int.TryParse(ItemString, out _itemtype);
                if (GWControl.FACTORY_CODE == 58)
                {
                    ItemString = objBL.getItemCateg(Data);
                    int.TryParse(ItemString, out _itemcateg);
                    if (_itemcateg == 1 || _itemcateg == 2)
                    {
                        txtPressMudRef.Enabled = true;
                    }
                }
                if (_itemtype > 0 && _itemtype <= 2)
                {
                    cbWtType.SelectedIndex = (_itemtype - 1);
                }
               // txtLicenseNo.Text = objBL.getlicense(Data);

                //Check 
                ItemString = objBL.getISIGPFLG(Data);
                if (ItemString.Trim() == "1")
                {
                    txtIgpNo.Enabled = true;
                    txtIgpNo.Text = "";
                }
                else
                {
                    txtIgpNo.Enabled = false;
                    txtIgpNo.Text = "0";
                }
            }
        }

        private void txtPressMudRef_Leave(object sender, EventArgs e)
        {
            if (txtPressMudRef.Text.Trim().Length > 0)
            {
                if (!CheckPressMudRef(txtPressMudRef.Text.Trim(), false))
                {
                    txtPressMudRef.Text = "";
                    txtPressMudRef.Focus();
                }
            }
        }

        private bool CheckPressMudRef(string RefNo, bool issubmit)
        {
            DataRow dr = objBL.getPressMud(RefNo);
            if (dr == null)
            {
                MessageBox.Show("Invalid PressMud Ref.No. Entered!");
                return false;
            }
            string Data = cbItem.SelectedValue.ToString();
            string ItemString = objBL.getItemCateg(Data);
            int _itemcateg, _Tok_Type;
            int.TryParse(ItemString, out _itemcateg);
            int.TryParse(dr["PD_TOK_TYPE"].ToString(), out _Tok_Type);
            if (!(_itemcateg == 1 || _itemcateg == 2))
            {
                MessageBox.Show("Invalid Item Categ");
                return false;
            }
            if ((_itemcateg - 1) != _Tok_Type)
            {
                MessageBox.Show("Token Type Mismatch");
                return false;
            }
            string msg = "Ref.NO {0}  Grw: {1} / {2}  {3} / {4} Vill: {5} !";
            msg = String.Format(msg, RefNo, dr["pd_vill"].ToString(), dr["pd_grow"].ToString(), dr["g_name"].ToString(), dr["g_father"].ToString(), dr["v_name"].ToString());
            Int16 status = Convert.ToInt16(dr["pd_status"].ToString());
            if (status == 1)
            {
                DateTime dtcur = GWControl.GetCrussDate();
                DateTime dtdel = Convert.ToDateTime(dr["PD_DELV_DT"].ToString());
                if (dtdel.Date == dtcur.Date)
                {
                    return true;
                }
                if (dtdel.Date > dtcur.Date)
                {
                    MessageBox.Show("Advance Token Not Allow " + dtdel.ToString("dd/MM/yyyy"));
                    return false;
                }
                if (dtdel.Date < dtcur.Date)
                {
                    if (dr["PD_GE_BYPASS"].ToString() == "1")
                    {
                        return true;
                    }
                    if (GWControl.OTH_PRESSMUD_FREE_DAY > 0)
                    {
                        for (DateTime i = dtdel.Date; i <= dtdel.Date.AddDays(7); i = i.AddDays(1))
                        {
                            if (((int)i.DayOfWeek) + 1 == GWControl.OTH_PRESSMUD_FREE_DAY)
                            {
                                if (i.Date == dtcur.Date)
                                {
                                    return true;
                                }
                                else
                                {
                                    if (i.Date > dtcur.Date)
                                    {
                                        MessageBox.Show("Token Will available at " + i.Date.ToString("dd/MM/yyyy"));
                                        return false;
                                    }
                                }
                            }
                        }
                    }
                    MessageBox.Show("Token Refno." + RefNo + " has been Exipred!");
                    return false;
                }
            }
            if (status == 2)
            {
                msg = msg + "\n" + "Already Gate In !";
                MessageBox.Show(msg);
                return false;
            }
            if (status == 3)
            {
                msg = msg + "\n" + "Already At Loading Point !";
                MessageBox.Show(msg);
                return false;
            }
            if (status == 6)
            {
                msg = msg + "\n" + "Already Canceled !";
                MessageBox.Show(msg);
                return false;
            }
            if (status == 5)
            {
                msg = msg + "\n" + "Already PressMud Lifted !";
                MessageBox.Show(msg);
                return false;
            }
            MessageBox.Show(" Undefine Category Can't Issue Gate Entry Pass/Token !");
            return false;
        }

        private void txtvechiclecode_TextChanged(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                timer1.Stop();                
                string Query = "select top(1) VehicleNumber from ANPR_Passages where deviceid = '" + DeviceID + "' and len(VehicleNumber)>6 order by id desc";
                string VehicleNO = VibrantLib.Classes.oracle.OracleDb.get_StringWL(Query, Constr.constr);
                if (txtTruckNo.Text.Length <= 0)
                {
                    txtTruckNo.Text = VehicleNO;
                }
                lblUHF.Text = "UHF=>" + GWControl.getUHF1();
                //string AnprText = GWControl.ANRTRUCK_NUMBER == null ? "" : GWControl.ANRTRUCK_NUMBER;
                //string[] anprdata = AnprText.Split(new Char[] { '^' });
                //if (anprdata.Length > 0)
                //{
                //    lblAnprTruck.Text = anprdata[0] + "  " + DateTime.Now.ToString("HH:mm:ss");                 

                //    LastAnprTruck = anprdata[0];
                //}

            }
            catch (Exception ex)
            {
            }
            finally
            {
                timer1.Interval = 1000;
                timer1.Start();
            }
        }

        private int UpdateGateIn(string _Trcukno)
        {
            string Query = "Select top(1) OTH_NO from vib_other_cane where OTH_GROSS=0 and OTH_TARE=0 and OTH_CANCEL=0 and OTH_GATEIN=0 and OTH_TRUCK='" + _Trcukno + "'";
            string Countdata = VibrantLib.Classes.oracle.OracleDb.get_String(Query, Constr.constr);
            if (Countdata.Trim().Length > 0)
            {

                Query = "update vib_other_cane set OTH_GATEIN=1,OTH_GATE_DT=getdate() where OTH_GROSS=0 and OTH_TARE=0 and OTH_CANCEL=0 and OTH_GATEIN=0 and oth_no='" + Countdata + "'";
                int a = VibrantLib.Classes.oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
                if (a > 0)
                {
                    return Convert.ToInt32(Countdata);
                }

            }
            return 0;
        }

        private void Oth_GatePass_FormClosing(object sender, FormClosingEventArgs e)
        {
         
        }

        //bool CaptureImage(string fullImgPath, int iUserId)
        //{
        //    string msg = "CaptureImage: enter";
        //    bool status = false;
        //    try
        //    {
        //        if (iUserId != -1)
        //        {
        //            CHCNetSDK.NET_DVR_MANUALSNAP struManualSnap = new CHCNetSDK.NET_DVR_MANUALSNAP();
        //            CHCNetSDK.NET_DVR_PLATE_RESULT struPlateResult = new CHCNetSDK.NET_DVR_PLATE_RESULT();

        //            //struManualSnap.byOSDEnable = 1;
        //            // struManualSnap.byOSDEnable = 0;
        //            // struManualSnap.byLaneNo = 1;

        //            struPlateResult.pBuffer1 = Marshal.AllocHGlobal(2 * 1024 * 1024);
        //            struPlateResult.pBuffer2 = Marshal.AllocHGlobal(2 * 1024 * 1024);

        //            if (CHCNetSDK.NET_DVR_ManualSnap(iUserId, ref struManualSnap, ref struPlateResult))
        //            {
        //                //full image
        //                if (struPlateResult.pBuffer1 != IntPtr.Zero && struPlateResult.dwPicLen != 0)
        //                {
        //                    msg = msg + " -> capture full veh image start";
        //                    FileStream fs = new FileStream(fullImgPath, FileMode.Create);
        //                    int iLen = (int)struPlateResult.dwPicLen;
        //                    byte[] by = new byte[iLen];
        //                    Marshal.Copy(struPlateResult.pBuffer1, by, 0, iLen);
        //                    fs.Write(by, 0, iLen);
        //                    fs.Close();
        //                    status = true;
        //                    msg = msg + " -> OK";
        //                }

        //                //only plate image
        //                msg = msg + " -> capture plate only start";
        //                if (struPlateResult.pBuffer2 != IntPtr.Zero && struPlateResult.dwPicPlateLen != 0)
        //                {
        //                    FileStream fs = new FileStream(fullImgPath.Replace(".jpg", "_small.jpg"), FileMode.Create);
        //                    int iLen = (int)struPlateResult.dwPicPlateLen;
        //                    byte[] by = new byte[iLen];
        //                    Marshal.Copy(struPlateResult.pBuffer2, by, 0, iLen);
        //                    fs.Write(by, 0, iLen);
        //                    fs.Close();
        //                    status = true;

        //                    msg = msg + " -> OK";
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        msg = msg + " | Error: " + ex.Message;
        //        //  Helper.Helper.WriteLog("Anpr failed in CaptureImage(). Error: " + ex.Message, false, 0);
        //    }
        //    finally
        //    {
        //        Helper.WriteLog_app(msg + " -> end");
        //    }
        //    return status;
        //}

        private DateTime _lastExecutionTime = DateTime.MinValue;
        private void button1_Click(object sender, EventArgs e)
        {
            

        }

        private void txtTrans_TextChanged(object sender, EventArgs e)
        {
            //txtTranspoter.Text = "";
            //txtSupOneTime.Text = "";
        }

        private void txtTrans_Leave(object sender, EventArgs e)
        {
            //txtTransOneTime.Text = "";
            //txtTransOneTime.Enabled = true;
            //txtTransOneTime.BackColor = System.Drawing.Color.White;
            //if (txtTrans.Text.Trim().Length > 0)
            //{
            //    txtTranspoter.Text = objBL.getTransName(txtTrans.Text.Trim());
            //    if (txtTranspoter.Text.Trim().Length == 0)
            //    {
            //        txtTrans.Text = "";
            //    }
            //    else
            //    {
            //        if (txtTrans.Text == "T35")
            //        {
            //            txtTransOneTime.Focus();
            //        }
            //        else
            //        {
            //            txtTransOneTime.Enabled = false;
            //            txtTransOneTime.BackColor = System.Drawing.SystemColors.Control;
            //        }
            //    }
            //}
        }

        //private void txtTrans_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.F1)
        //    {
        //        txtTranspoterHelp();
        //    }
        //}
        //private void txtTrans_DoubleClick(object sender, EventArgs e)
        //{
        //    txtTranspoterHelp();
        //}
        //void txtTranspoterHelp()
        //{
        //    DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT VD_CODE,VD_NAME FROM VIB_OTH_VENDOR where VD_TYPE=1 ORDER BY VD_CODE", Constr.constr);
        //    helpdialog hvr = new helpdialog(dtHelp, txtTrans, 1);
        //    hvr.ShowDialog();
        //}

        private void txtPartyCode_TextChanged(object sender, EventArgs e)
        {
            txtPartyName.Text = "";
            txtSupOneTime.Text = "";
        }
        private void txtPartyCode_Leave(object sender, EventArgs e)
        {
            txtSupOneTime.Text = "";
            txtSupOneTime.Enabled = true;
            txtSupOneTime.BackColor = System.Drawing.Color.White;
            int Inout = 1;
            if (cbWtType.SelectedItem.ToString().ToLower() == "outward")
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
                else
                {
                    if (txtPartyCode.Text.Trim() == "V209" || txtPartyCode.Text.Trim() == "C65")
                    {
                        txtSupOneTime.Enabled = true;
                        //txtSupOneTime.Focus();
                    }
                    else
                    {
                        txtSupOneTime.Enabled = false;
                        txtSupOneTime.BackColor = System.Drawing.SystemColors.Control;
                    }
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
            if (cbWtType.SelectedItem.ToString().ToLower() == "outward")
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

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void cbVehicleType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtDriverMobile_KeyDown(object sender, KeyEventArgs e)
        {


            //if (e.Control && e.KeyCode == Keys.C)
            //{
            //    txtDriverMobile.Copy();
            //    e.SuppressKeyPress = true;
            //}
            //else if (e.Control && e.KeyCode == Keys.X)
            //{
            //    txtDriverMobile.Cut();
            //    e.SuppressKeyPress = true;
            //}
            //else if (e.Control && e.KeyCode == Keys.V)
            //{
            //    txtDriverMobile.Paste();
            //    e.SuppressKeyPress = true;
            //}
            //else if (e.Control && e.KeyCode == Keys.A)
            //{
            //    txtDriverMobile.SelectAll();
            //    e.SuppressKeyPress = true;
            //}
        }

        bool Check(string Name)
        {
            //var client = new HttpClient();
            //var request = new HttpRequestMessage(HttpMethod.Get, "https://fiori.indiaglycols.com:90//sap/opu/odata/SAP/ZWB_GATEPASS_SRV/HeaderSet('97551')");
            //request.Headers.Add("Accept", "application/json");
            //request.Headers.Add("x-csrf-token", "fetch");
            //request.Headers.Add("Authorization", "Basic dGVzdDpJZ2xhYmNAMjAyNQ==");
            //request.Headers.Add("Cookie", "SAP_SESSIONID_HTS_500=eLBBvoqIjKKVBc-qBD2-RD6KY0XRvBHwojM1hQJ_674%3d; sap-usercontext=sap-client=500");
            //request.Content = new StreamContent(File.OpenRead("\"<File path>\""));
            //var response = await client.SendAsync(request);
            //response.EnsureSuccessStatusCode();
            //Console.WriteLine(await response.Content.ReadAsStringAsync());
            return false;
        }

        private void txtDriverMobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDriverMobile_TextChanged(object sender, EventArgs e)
        {
            //string text = txtDriverMobile.Text;
            //string digitsOnly = new string(text.Where(char.IsDigit).ToArray());
            //if (text != digitsOnly)
            //{
            //    txtDriverMobile.Text = "";
            //}
        }

        private void txtIgpNo_Leave(object sender, EventArgs e)
        {
            if (txtIgpNo.Text.Trim().Length == 0)
            {
                MessageBox.Show("Please Enter DO Number");
               // txtIgpNo.Focus();
                return;
            }
            if (txtIgpNo.Text.Trim().Length > 0 && txtIgpNo.Enabled)
            {
                if (cbWtType.SelectedIndex < 0)
                {
                    MessageBox.Show("Please Select Item");
                    txtIgpNo.Text = "";
                    txtIgpNo.Focus();
                    return;
                }
                string TranType = cbWtType.SelectedItem.ToString().ToLower().Trim();

                string Data = cbItem.SelectedValue.ToString();
                if (Data.Length <= 0)
                {
                    MessageBox.Show("Please Select Item");
                    txtIgpNo.Text = "";
                    txtIgpNo.Focus();
                    return;
                }
                string DOTruckNO = "";
                decimal calculatedWeight = 0;
                int ItemWTFlag = Convert.ToInt32(objBL.getSugarFlag(Data));
                string SCode_ = objBL.getSCode(Data);
                bool isValid = CheckFromDO(txtIgpNo.Text.Trim(), ItemWTFlag, SCode_, Data, out DOTruckNO,out calculatedWeight);
                if (!isValid)
                {
                    txtIgpNo.Text = "";
                    txtIgpNo.Focus();
                    return;
                }
                else
                {
                    txtChallanwt.Text = calculatedWeight.ToString("0.00");
                }
            }
        }
        internal static string GetSalesOracleConnectionString()
        {
            string connectionString = ConfigurationManager.AppSettings["SalesOracleConnectionString"];
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ConfigurationErrorsException("SalesOracleConnectionString is missing from application configuration.");
            return connectionString;
        }

        bool CheckFromDO(string DONO, int isSugar,string scode,string _ItemCode,out string TrcukNo,out decimal calWeight)
        {
            calWeight = 0;
            TrcukNo = "";
            string COnstr;
            try
            {
                COnstr = GetSalesOracleConnectionString();
            }
            catch (ConfigurationErrorsException ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            using (Oracle.ManagedDataAccess.Client.OracleConnection OraCon =
       new Oracle.ManagedDataAccess.Client.OracleConnection(COnstr))
            {
                try
                {
                    OraCon.Open();
                    string sql = "";
                    if (isSugar == 1)
                    {
                        sql = @"SELECT Do_trkno, Do_calwt FROM sales.view_sugdo where  fact_ID='" + cbCompany.Text + "' and do_item ='" + scode + "'   AND Do_no = " + DONO + " ";
                    }
                    else
                    {
                        sql = @"SELECT Do_trkno FROM sales.view_othdo where fact_ID='" + cbCompany.Text + "' and do_item ='" + scode + "'   AND Do_no = " + DONO + "";
                    }
                    using (Oracle.ManagedDataAccess.Client.OracleCommand cm =
                           new Oracle.ManagedDataAccess.Client.OracleCommand(sql, OraCon))
                    {
                        using (Oracle.ManagedDataAccess.Client.OracleDataReader reader =
                               cm.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string truckNo = reader["Do_trkno"].ToString();
                                decimal calculatedWeight = 0;
                                if (isSugar == 1)
                                {                                   
                                    if (!reader.IsDBNull(reader.GetOrdinal("Do_calwt")))
                                    {
                                        calculatedWeight =
                                            Convert.ToDecimal(reader["Do_calwt"]);
                                    }
                                    calWeight = calculatedWeight;
                                }
                                TrcukNo = truckNo;                              
                                //MessageBox.Show(
                                //  "Truck No: " + truckNo +
                                //  "\r\nCalculated Weight: " + calculatedWeight);
                                string MSG = "";
                                bool TruckValidate = objBL.CheckIGP(DONO, _ItemCode, cbCompany.SelectedValue.ToString(), out MSG);
                                if (TruckValidate)
                                {
                                    MessageBox.Show(MSG);
                                    return false;
                                }
                                return true; 
                            }
                            else
                            {
                                MessageBox.Show("INVALID DO NO");
                            }
                        }
                    }

                   
                }
                catch (Oracle.ManagedDataAccess.Client.OracleException ex)
                {
                    MessageBox.Show(ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }           
            return false;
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


        bool CheckFromSAP_OLD(string SapIgpNo, string Type)
        {
            var url = GWControl.SAP_URL + "('" + SapIgpNo + "')";
            var request = (HttpWebRequest)WebRequest.Create(url);

            request.Method = "GET";
            request.Accept = "application/json";
            request.ContentType = "application/json";

            // Headers
            //request.Headers.Add("x-csrf-token", "fetch");
            request.Headers.Add("Authorization", GWControl.SAP_Authorization);
            // request.Headers.Add("Cookie", "SAP_SESSIONID_HTS_500=b0aLV3aSag0twgjaC2kzONd_iPPWkRHwojQ1hQJ_674%3d; sap-usercontext=sap-client=500");
            try
            {
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        using (var reader = new StreamReader(response.GetResponseStream()))
                        {
                            string result = reader.ReadToEnd();
                            var rootNewtonsoft = JsonConvert.DeserializeObject<Root200>(result);
                            string Text = rootNewtonsoft.d.Text.Trim();
                            if (Text.Trim().ToLower() != Type)
                            {
                                MessageBox.Show("Weightment Type Not Match From SAP");
                                return false;
                            }
                            if (!(rootNewtonsoft.d.Tar_Wt.Trim() == "0" && rootNewtonsoft.d.Loaded_Wt.Trim() == "0"))
                            {
                                MessageBox.Show("Weight Already Found in SAP Loaded_Wt{" + rootNewtonsoft.d.Loaded_Wt.Trim() + "}/ Tar_Wt{" + rootNewtonsoft.d.Tar_Wt.Trim() + "}");
                                return false;
                            }
                            string MSG = "";
                            bool TruckValidate = objBL.CheckIGP(SapIgpNo,"","" ,out MSG);
                            if (TruckValidate)
                            {
                                MessageBox.Show(MSG);
                                return false;
                            }
                            return true;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Server returned non-OK status.");
                        return false;
                    }
                }
            }
            catch (WebException ex)
            {
                // ❗ Check if server returned an error response
                if (ex.Response != null)
                {
                    using (var errorResponse = (HttpWebResponse)ex.Response)
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string errorText = reader.ReadToEnd();
                        int Errocode = (int)errorResponse.StatusCode;
                        if (Errocode == 400)
                        {
                            var rootNewtonsoft = JsonConvert.DeserializeObject<Root>(errorText);
                            MessageBox.Show(rootNewtonsoft.Error.Message.Value.ToString());
                            return false;
                        }
                        else if (Errocode == 500)
                        {
                            var result = JsonConvert.DeserializeObject<Root500>(errorText);
                            MessageBox.Show(result.error.innererror.Error_Resolution.SAP_Note);
                            return false;
                        }
                        else
                        {
                            MessageBox.Show(errorText);
                            return false;
                        }


                    }
                }
                else
                {
                    MessageBox.Show("WebException without server response: " + ex.Message);
                    return false;
                }
            }

        }

        #region Class
        public class Root
        {
            [JsonProperty("error")]

            public SapError Error { get; set; }
        }

        public class SapError
        {
            [JsonProperty("code")]

            public string Code { get; set; }

            [JsonProperty("message")]

            public SapMessage Message { get; set; }

            [JsonProperty("innererror")]

            public InnerError InnerError { get; set; }
        }

        public class SapMessage
        {
            [JsonProperty("lang")]

            public string Lang { get; set; }

            [JsonProperty("value")]

            public string Value { get; set; }
        }

        public class InnerError
        {
            [JsonProperty("transactionid")]

            public string TransactionId { get; set; }

            // timestamp is kept as string in JSON, but helper property will parse it
            [JsonProperty("timestamp")]

            public string TimestampRaw { get; set; }

            // optional parsed DateTime property (not part of JSON; convenience)
            [JsonIgnore]
            public DateTime? Timestamp
            {
                get
                {
                    if (string.IsNullOrEmpty(TimestampRaw)) return null;
                    // Format in the JSON: yyyyMMddHHmmss.fffffff (example: 20251211135718.6668990)
                    // Use ParseExact with FFFFFF.. to handle variable fractional seconds.
                    var formats = new[] { "yyyyMMddHHmmss.FFFFFFF", "yyyyMMddHHmmss" };
                    if (DateTime.TryParseExact(TimestampRaw, formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var dt))
                        return dt;
                    return null;
                }
            }


            public ErrorResolution ErrorResolution { get; set; }
        }

        public class ErrorResolution
        {

            public string SAP_Transaction { get; set; }

            public string SAP_Note { get; set; }
        }



        public class Root500
        {
            public Error500 error { get; set; }
        }

        public class Error500
        {
            public string code { get; set; }
            public Message message { get; set; }
            public InnerError500 innererror { get; set; }
        }

        public class Message500
        {
            public string lang { get; set; }
            public string value { get; set; }
        }

        public class InnerError500
        {
            public string transactionid { get; set; }
            public string timestamp { get; set; }
            public ErrorResolution500 Error_Resolution { get; set; }
        }

        public class ErrorResolution500
        {
            public string SAP_Transaction { get; set; }
            public string SAP_Note { get; set; }
        }


        public class Root200
        {
            public D200 d { get; set; }
        }

        public class D200
        {
            public Metadata200 __metadata { get; set; }
            public string GPNUM { get; set; }
            public string Token { get; set; }
            public string Text { get; set; }
            public string Loaded_Wt { get; set; }
            public string Tar_Wt { get; set; }
        }

        public class Metadata200
        {
            public string id { get; set; }
            public string uri { get; set; }
            public string type { get; set; }
        }






        #endregion

        private void txtChallanwt_TextChanged(object sender, EventArgs e)
        {
            //string text = txtChallanwt.Text;
            //string digitsOnly = new string(text.Where(char.IsDigit).ToArray());
            //if (text != digitsOnly)
            //{
            //    txtChallanwt.Text = "";
            //}
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //string COnstr = "";
            //try
            //{
            //    if (ConfigurationManager.AppSettings["OraCon"].ToString() != null)
            //    {
            //        COnstr = ConfigurationManager.AppSettings["OraCon"].ToString();
            //    }
            //}
            //catch (Exception ex)
            //{
            //}

            //Oracle.ManagedDataAccess.Client.OracleConnection OraCon = new Oracle.ManagedDataAccess.Client.OracleConnection(COnstr);
            //try
            //{
            //    OraCon.Open();
            //    OraCon.Close();
            //    OraCon.Dispose();
            //   MessageBox.Show("OK");
            //}
            //catch (OracleException ex)
            //{
            //    MessageBox.Show(ex.Message);

            //}


        }
    }
}
