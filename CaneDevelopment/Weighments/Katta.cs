using sql_san;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Master
{
    public partial class Katta : SForm
    {
        #region object
        // work of kanta
        VibrantLib.Classes.Katta objKatta = new VibrantLib.Classes.Katta();
        // for works of supply mode
        VibrantLib.Classes.ModeOfSupply supplymode = new VibrantLib.Classes.ModeOfSupply();
        //List<supMode> ChkModeList = new List<supMode>();
        ParamControl pobj = new ParamControl();
        List<WTranType> ChkWTranType = new List<WTranType>();
        static string OLDVareitySlip = "";
        #region classes
        public class supMode
        {
            public int code;
            public string name;
        }

        public class WTranType
        {
            public int code;
            public string name;
        }

        #endregion
        #endregion

        #region

        string KattaNumber = null;
        public string OldIP1 = "";
        public string OldIP2 = "";
        public string Oldmachineid = "";
        public string Oldmachineip = "";
        public string OldUser_I = "";
        public string OldUser_II = "";
        public string OldPass_I ="";
        public string OldPass_II = "";
        public string OldCameraMode = "";
        public int OldPToken;
        public int OldPGross;
        public int OldPTare;
        public int OldPExitCounter;
        public int OldCToken;
        public int OldCGross;
        public int OldCTare;
        public int OldCExitCounter;
        public string OldWeightPortName = "";
        public string OldButtonPortName = "";
        public string OldLptPurchase="";
        public string OldLptCentre="";
        public int OldBAUDRATE;
        public int OldDIGITIZERTYPE;
        public int OldToeknweb;
        public int OldK_SEQ_FREE;
        public int Oldk_voice;
        public int OLdTrafficLight;

        #endregion
        public Katta()
        {
            InitializeComponent();
        }

        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtKattaNumber.Text == "")
            {
                errorProvider1.SetError(txtKattaNumber, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txt_IP_I.Text == "")
            {
                errorProvider1.SetError(txt_IP_I, "Cannot Be Blank");
                isvalidate = false;
            }

            if (txt_User_I.Text == "")
            {
                errorProvider1.SetError(txt_User_I, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txt_Pass_I.Text == "")
            {
                errorProvider1.SetError(txt_Pass_I, "Cannot Be Blank");
                isvalidate = false;
            }

            if (txt_IP_II.Text == "")
            {
                errorProvider1.SetError(txt_IP_II, "Cannot Be Blank");
                isvalidate = false;
            }

            if (txt_User_II.Text == "")
            {
                errorProvider1.SetError(txt_User_II, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txt_Pass_II.Text == "")
            {
                errorProvider1.SetError(txt_Pass_II, "Cannot Be Blank");
                isvalidate = false;
            }
            if (ddlcameramode.SelectedIndex < 0)
            {
                errorProvider1.SetError(ddlcameramode, "Please Select CameraMode");
                isvalidate = false;
            }
            if (txtmachineid.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(txtmachineid, "Cannot Be Blank");
                isvalidate = false;
            }
            //
            return isvalidate;
        }

        private void Katta_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();

                userActions1.HideSaveButton(userActions1.WillShowSaveButton(), btnSave);
                LoadGrid();
                txtBAUDRATE.TextAlign = HorizontalAlignment.Left;
                txtDIGITIZERTYPE.TextAlign = HorizontalAlignment.Left;
                // Load weight mode in checked listbox
                // DataTable modelist = supplymode.ModeList();
                //set checklist box data
                //  setcheckedlistdata(modelist);
                //setcheckedlistdata();
                if (GWControl.FACTORY_CODE == 50)
                {
                    label20.Visible = true;
                    txtVarietySlip.Visible = true;
                    cbLastVarietySlip.Visible = true;                    
                }
                else
                {
                    label20.Visible = false;
                    txtVarietySlip.Visible = false;
                    cbLastVarietySlip.Visible = false;
                }
            }
            catch (Exception ex) { }
        }

        //private void setcheckedlistdata()
        //{
        //    try
        //    {
        //        chklistAllowList.Items.Add("1(PToken)");                               
        //        chklistAllowList.Items.Add("2(PGross)");
        //        chklistAllowList.Items.Add("3(PTare)");
        //        chklistAllowList.Items.Add("4(CToken)");
        //        chklistAllowList.Items.Add("5(CGross)");
        //        chklistAllowList.Items.Add("6(CTare)");
        //        chklistAllowList.Items.Add("7(PExitCounter)");
        //        chklistAllowList.Items.Add("8(PExitCounter)");
        //        ChkWTranType.Add(new WTranType { code = 1, name = "PToken" });
        //        ChkWTranType.Add(new WTranType { code = 2, name = "PGross" });
        //        ChkWTranType.Add(new WTranType { code = 3, name = "PTare" });
        //        ChkWTranType.Add(new WTranType { code = 4, name = "CToken" });
        //        ChkWTranType.Add(new WTranType { code = 5, name = "CGross" });
        //        ChkWTranType.Add(new WTranType { code = 6, name = "CTare" });
        //        ChkWTranType.Add(new WTranType { code = 7, name = "PExitCounter" });
        //        ChkWTranType.Add(new WTranType { code = 8, name = "PExitCounter" });               
        //    }
        //    catch (Exception ex) { }
        //}

        private void setcheckedlistdata(DataTable modelist)
        {
            try
            {
                //foreach (DataRow mode in modelist.Rows)
                //{
                //    chklistAllowList.Items.Add(mode["md_name"].ToString() + " (" + mode["md_qty"].ToString() + ")");
                //    /// creating supmode for add to chkmodelist
                //    /// create date 2016-9-3
                //    /// 
                supMode supmode = new supMode();
                //    supmode.code = int.Parse(mode["md_code"].ToString());
                //    supmode.name = mode["md_name"].ToString() + " (" + mode["md_qty"].ToString() + ")";

                //    /// add supmode to chkmodelist
                //    /// create date 2016-9-3
                //    /// 
                //ChkModeList.Add(supmode);
                //}
            }
            catch (Exception ex) { }
        }
        //private bool IsAnyModeSelected()
        //{
        //    bool flag = false;
        //    if (chklistAllowList.CheckedItems.Count > 0)
        //    {
        //        flag = true;
        //    }
        //    return flag;
        //}


        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (validate())
                {
                    int PToken = 0;
                    int PGross = 0;
                    int PTare = 0;
                    int PExitCounter = 0;
                    int CToken = 0;
                    int CGross = 0;
                    int CTare = 0;
                    int CExitCounter = 0;
                    int K_AI = 0;
                    if (chkAI.Checked) { K_AI = 1; }
                    int K_TOKWB = 0, K_SEQ_FREE = 0, k_voice = 0,k_trafficlight=0;
                    if (cbPToken.Checked) { PToken = 1; }
                    if (cbPGross.Checked) { PGross = 1; }
                    if (cbPTare.Checked) { PTare = 1; }
                    if (cbPExitCounter.Checked) { PExitCounter = 1; }
                    if (cbCToken.Checked) { CToken = 1; }
                    if (cbCGross.Checked) { CGross = 1; }
                    if (cbCTare.Checked) { CTare = 1; }
                    if (cbCExitCounter.Checked) { CExitCounter = 1; }
                    if (CbToeknweb.Checked) { K_TOKWB = 1; }
                    if (CbSeqFree.Checked) { K_SEQ_FREE = 1; }
                    if (CbVoice.Checked) { k_voice = 1; }
                    if (chktrafficlight.Checked) { k_trafficlight = 1; }
                    string K_WeightPortName = " ", K_ButtonPortName = " ", K_LptPurchase = " ", K_LptCentre = " ",K_TrafficLightPort=" ";
                    if (cmbWeightPortName.SelectedIndex >= 0)
                    {
                        K_WeightPortName = cmbWeightPortName.Text.Trim();
                    }
                    if (cmbButtonPortName.SelectedIndex >= 0)
                    {
                        K_ButtonPortName = cmbButtonPortName.Text.Trim();
                    }
                    if (cmbLptPurchase.SelectedIndex >= 0)
                    {
                        K_LptPurchase = cmbLptPurchase.Text.Trim();
                    }
                    if (cmbLptCentre.SelectedIndex >= 0)
                    {
                        K_LptCentre = cmbLptCentre.Text.Trim();
                    }
                    if (cmbTrafficLight.SelectedIndex >= 0)
                    {
                        K_TrafficLightPort = cmbTrafficLight.Text.Trim();
                    }
                    int _DIGITIZERTYPE, _BAUDRATE;
                    int.TryParse(txtDIGITIZERTYPE.Text, out _DIGITIZERTYPE);
                    int.TryParse(txtBAUDRATE.Text, out _BAUDRATE);
                    int num = 0;
                    int.TryParse(objKatta.getid(), out num);
                    int _num = num + 1;
                    if (KattaNumber == null && userActions1.IsSaveAllowed())
                    {
                        if (objKatta.Insertkanta(_num.ToString(), txtKattaNumber.Text.Trim(), txtmachineip.Text.Trim(), txtmachineid.Text.Trim(), txt_IP_I.Text.Trim(), txt_User_I.Text.Trim(), txt_Pass_I.Text.Trim(), txt_IP_II.Text.Trim(), txt_User_II.Text.Trim(), txt_Pass_II.Text.Trim(), ddlcameramode.SelectedIndex.ToString(), PToken, PGross, PTare, PExitCounter, CToken, CGross, CTare, CExitCounter, K_WeightPortName, K_ButtonPortName, K_LptPurchase, K_LptCentre, _BAUDRATE.ToString(), _DIGITIZERTYPE.ToString(), K_TOKWB, K_SEQ_FREE, k_voice, k_trafficlight, K_TrafficLightPort, K_AI, txtAIAPIUrl.Text.Trim()))
                        {
                            MessageBox.Show("Added Successfully");
                            Reset();
                            LoadGrid();
                            txtKattaNumber.Focus();
                        }
                    }
                    else if (userActions1.IsUpdateAllowed())
                    {
                        if (objKatta.Updatekanta(KattaNumber, txtKattaNumber.Text.Trim(), txtmachineip.Text.Trim(), txtmachineid.Text.Trim(), txt_IP_I.Text.Trim(), txt_User_I.Text.Trim(), txt_Pass_I.Text.Trim(), txt_IP_II.Text.Trim(), txt_User_II.Text.Trim(), txt_Pass_II.Text.Trim(), ddlcameramode.SelectedIndex.ToString(), PToken, PGross, PTare, PExitCounter, CToken, CGross, CTare, CExitCounter, K_WeightPortName, K_ButtonPortName, K_LptPurchase, K_LptCentre, _BAUDRATE.ToString(), _DIGITIZERTYPE.ToString(), K_TOKWB, K_SEQ_FREE, k_voice, k_trafficlight, K_TrafficLightPort, K_AI, txtAIAPIUrl.Text.Trim()))
                        {
                            //new objKatta.UpdateLogData(Session["Factory"].ToString(), dtOld, dtNew, "Centre", "update", Session["WID"].ToString(), "c_code");
                            if (OLDVareitySlip != txtVarietySlip.Text.Trim())
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_LAST_VARITY_SLIP", OLDVareitySlip.Trim(), txtVarietySlip.Text.Trim());
                                objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldIP1 != txt_IP_I.Text.Trim())
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_IPFirst", OldIP1.Trim(), txt_IP_I.Text.Trim());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldIP2 != txt_IP_II.Text.Trim())
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_IPSecond", OldIP2.Trim(), txt_IP_II.Text.Trim());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (Oldmachineid != txtmachineid.Text.Trim())
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_COMPUTERID", Oldmachineid.Trim(), txtmachineid.Text.Trim());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (Oldmachineip != txtmachineip.Text.Trim())
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_IP", Oldmachineip.Trim(), txtmachineip.Text.Trim());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldUser_I != txt_User_I.Text.Trim())
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_CAMERAI_USER", OldUser_I.Trim(), txt_User_I.Text.Trim());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldPass_I != txt_Pass_I.Text.Trim())
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_CameraI_Pass", OldPass_I.Trim(), txt_Pass_I.Text.Trim());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldUser_II != txt_User_II.Text.Trim())
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_CameraII_User", OldUser_II.Trim(), txt_User_II.Text.Trim());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldPass_II != txt_Pass_II.Text.Trim())
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_CameraII_Pass", OldPass_II.Trim(), txt_Pass_II.Text.Trim());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldCameraMode != ddlcameramode.SelectedIndex.ToString())
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_CAMERA_MODE", OldCameraMode.Trim(), ddlcameramode.SelectedIndex.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldPToken != PToken)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_PToken", OldPToken.ToString(), PToken.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldPGross != PGross)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_PGross", OldPGross.ToString(), PGross.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldPTare != PTare)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_PTare", OldPTare.ToString(), PTare.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldPExitCounter != PExitCounter)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_PExitCounter", OldPExitCounter.ToString(), PExitCounter.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldCToken != CToken)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_CToken", OldCToken.ToString(), CToken.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldCGross != CGross)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_CGross", OldCGross.ToString(), CGross.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldCTare != CTare)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_CTare", OldCTare.ToString(), CTare.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldCExitCounter != CExitCounter)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_CExitCounter", OldCExitCounter.ToString(), CExitCounter.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldWeightPortName != K_WeightPortName)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_WeightPortName", OldWeightPortName.ToString(), K_WeightPortName.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldButtonPortName != K_ButtonPortName)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_ButtonPortName", OldButtonPortName.ToString(), K_ButtonPortName.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldLptPurchase != K_LptPurchase)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_LptPurchase", OldLptPurchase.ToString(), K_LptPurchase.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldLptCentre != K_LptCentre)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_LptCentre", OldLptCentre.ToString(), K_LptCentre.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldBAUDRATE != _BAUDRATE)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_BAUDRATE", OldBAUDRATE.ToString(), _BAUDRATE.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldDIGITIZERTYPE != _DIGITIZERTYPE)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_DIGITIZERTYPE", OldDIGITIZERTYPE.ToString(), _DIGITIZERTYPE.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldToeknweb != K_TOKWB)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_TOKWB", OldToeknweb.ToString(), K_TOKWB.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OldK_SEQ_FREE != K_SEQ_FREE)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_SEQ_FREE", OldK_SEQ_FREE.ToString(), K_SEQ_FREE.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (Oldk_voice != k_voice)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "k_voice", Oldk_voice.ToString(), k_voice.ToString());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            if (OLdTrafficLight != k_trafficlight)
                            {
                                pobj.InsertVibLog(KattaNumber, "0", "KANTA", "K_CAMERA_MODE", OLdTrafficLight.ToString(), k_trafficlight.ToString().Trim());
                                //objKatta.UpdatekantaLastVARITY_SLIP(KattaNumber, txtVarietySlip.Text.Trim());
                            }
                            MessageBox.Show("Update Successfully");
                            txtKattaNumber.Enabled = false;
                            Reset();
                            txtKattaNumber.Focus();
                            LoadGrid();
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        //private string checkeditemscode()
        //{
        //    string modes = "";
        //    foreach (object item in chklistAllowList.CheckedItems)
        //    {
        //        int code = ChkModeList.Where(w => w.name == item.ToString()).Select(s => s.code).First();
        //        if (modes == "")
        //        {
        //            modes = "" + code;
        //        }
        //        else
        //        {
        //            modes += "," + code;
        //        }
        //    }
        //    return modes;
        //}


        void LoadGrid()
        {
            try
            {
                gv_dispaly.DataSource = objKatta.GetData().Tables[0];
                gv_dispaly.Columns["K_id"].HeaderText = "ID";
                gv_dispaly.Columns["K_id"].Width = 30;
                gv_dispaly.Columns["K_KANTA_Name"].HeaderText = "Katta No";
                gv_dispaly.Columns["K_COMPUTERID"].HeaderText = "COMPUTER NAME";
                gv_dispaly.Columns["K_COMPUTERID"].Width = 150;
                gv_dispaly.Columns["K_CameraI_IP"].HeaderText = "CameraI IP";
                gv_dispaly.Columns["K_CameraI_User"].HeaderText = "CameraI User";
                gv_dispaly.Columns["K_CameraII_IP"].HeaderText = "CameraII IP";
                gv_dispaly.Columns["K_CameraII_User"].HeaderText = "CameraII User";
                gv_dispaly.Columns["K_IP"].HeaderText = "Machine IP";
                gv_dispaly.Columns["K_WEIGHTPORTNAME"].HeaderText = "WEIGHT PORTNAME";
                gv_dispaly.Columns["K_BUTTONPORTNAME"].HeaderText = "BUTTON PORTNAME";
                gv_dispaly.Columns["K_LPTPURCHASE"].HeaderText = "LPT PURCHASE";
                gv_dispaly.Columns["K_LPTCENTRE"].HeaderText = "LPT CENTRE";
                gv_dispaly.Columns["K_PTOKEN"].HeaderText = "PTOKEN";
                gv_dispaly.Columns["K_PGROSS"].HeaderText = "PGROSS";
                gv_dispaly.Columns["K_PTARE"].HeaderText = "PTARE";
                gv_dispaly.Columns["K_PEXITCOUNTER"].HeaderText = "PEXITCOUNTER";
                gv_dispaly.Columns["K_CTOKEN"].HeaderText = "CTOKEN";
                gv_dispaly.Columns["K_CGROSS"].HeaderText = "CGROSS";
                gv_dispaly.Columns["K_CTARE"].HeaderText = "CTARE";
                gv_dispaly.Columns["K_CEXITCOUNTER"].HeaderText = "CEXITCOUNTER";
                gv_dispaly.Columns["K_BAUDRATE"].HeaderText = "BAUDRATE";
                gv_dispaly.Columns["K_DIGITIZERTYPE"].HeaderText = "DIGITIZER TYPE";
                gv_dispaly.Columns["K_TOKWB"].HeaderText = "Token Webridge";
                gv_dispaly.Columns["K_SEQ_FREE"].HeaderText = "Sequance Free";
                gv_dispaly.Columns["K_VOICE"].HeaderText = "VOICE";
                gv_dispaly.Columns["K_CAMERA_MODE"].HeaderText = "CAMERA MODE";
                gv_dispaly.Columns["K_TRAFFIC_lIGHT"].HeaderText = "TRAFFIC LIGHT";
                gv_dispaly.Columns["K_TRAFFICLIGHTPORT"].HeaderText = "TRAFFIC LIGHT PORT"; 
                gv_dispaly.Columns["K_AI"].HeaderText = "AI";
                gv_dispaly.Columns["K_AI_API_URL"].HeaderText = "AI API URL";

            }
            catch (Exception ex) { }
        }
        private void Reset()
        {
            ddlcameramode.SelectedIndex = 0;
            txtKattaNumber.Text = "";
            txt_IP_I.Text = "";
            txt_User_I.Text = "";
            txt_Pass_I.Text = "";
            txt_IP_II.Text = "";
            txt_User_II.Text = "";
            txt_Pass_II.Text = "";
            txtmachineid.Text = "";
            txtmachineip.Text = "";
            ddlcameramode.Text = "";
            cbPToken.Checked = false;
            cbPGross.Checked = false;
            cbPTare.Checked = false;
            cbPExitCounter.Checked = false;
            cbCToken.Checked = false;
            cbCGross.Checked = false;
            cbCTare.Checked = false;
            cbCExitCounter.Checked = false;
            CbToeknweb.Checked = false;
            CbSeqFree.Checked = false;
            CbVoice.Checked = false;
            chktrafficlight.Checked = false;
            chkAI.Checked = false;
            txtAIAPIUrl.Text = "";

            cmbWeightPortName.SelectedIndex = -1;
            cmbButtonPortName.SelectedIndex = -1;
            cmbLptPurchase.SelectedIndex = -1;
            cmbLptCentre.SelectedIndex = -1;
            cmbTrafficLight.SelectedIndex = -1;
            txtDIGITIZERTYPE.Text = "";
            txtBAUDRATE.Text = "";
            if (GWControl.FACTORY_CODE == 50)
            {
                txtVarietySlip.Text = "";
                cbLastVarietySlip.Checked = false;
            }
        }

        private void gv_dispaly_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (!deletedata())
            {
                e.Cancel = true;
            }
        }
        private bool deletedata()
        {
            try
            {
                if (gv_dispaly.RowCount > 0)
                {
                    DataGridViewRow row = gv_dispaly.CurrentRow;
                    if (row.Cells[0] != null)
                    {
                        string code = row.Cells[0].Value.ToString();
                        if (MessageBox.Show("Do You Want To Delete Data ?", "Delete Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            if (objKatta.DeleteData(code))
                            {
                                button3_Click(button3, new EventArgs());
                                MessageBox.Show("Data Deleted");
                            }
                            else
                            {
                                MessageBox.Show("Data Not Deleted");
                                return false;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Canceled");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {


            }
            return true;
        }

        private void gv_dispaly_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (gv_dispaly.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = this.gv_dispaly.SelectedRows[0];
                    KattaNumber = row.Cells["K_ID"].Value.ToString();
                    LoadData(KattaNumber);
                }
            }
            catch (Exception ex) { }
        }

        private void LoadData(string KattaNumber)
        {
            try
            {
                DataRow dr = objKatta.getDataRow(KattaNumber);
                if (dr != null)
                {
                    txtKattaNumber.Text = dr["K_KANTA_Name"].ToString();
                    txt_IP_I.Text = dr["K_CameraI_IP"].ToString();
                    OldIP1 = dr["K_CameraI_IP"].ToString();
                    txt_User_I.Text = dr["K_CameraI_User"].ToString();
                    OldUser_I =  dr["K_CameraI_User"].ToString(); 
                    txt_Pass_I.Text = dr["K_CameraI_Pass"].ToString();
                    OldPass_I = dr["K_CameraI_Pass"].ToString();
                    txt_IP_II.Text = dr["K_CameraII_IP"].ToString();
                    OldIP2 = dr["K_CameraII_IP"].ToString();
                    txt_User_II.Text = dr["K_CameraII_User"].ToString();
                    OldUser_II = dr["K_CameraII_User"].ToString();
                    txt_Pass_II.Text = dr["K_CameraII_Pass"].ToString();
                    OldPass_II= dr["K_CameraII_Pass"].ToString();
                    ddlcameramode.SelectedIndex = Convert.ToInt32(dr["K_CAMERA_MODE"].ToString());
                    OldCameraMode = dr["K_CAMERA_MODE"].ToString();
                    txtmachineid.Text = dr["K_COMPUTERID"].ToString();
                    Oldmachineid = dr["K_COMPUTERID"].ToString();
                    txtmachineip.Text = dr["K_IP"].ToString();
                    Oldmachineip = dr["K_IP"].ToString();
                    txtDIGITIZERTYPE.Text = dr["K_DIGITIZERTYPE"].ToString();
                    int.TryParse(dr["K_DIGITIZERTYPE"].ToString(),out OldDIGITIZERTYPE);
                    txtBAUDRATE.Text = dr["K_BAUDRATE"].ToString();
                    int.TryParse(dr["K_BAUDRATE"].ToString(),out OldBAUDRATE);
                    cbPToken.Checked = false;
                    cbPGross.Checked = false;
                    cbPTare.Checked = false;
                    cbPExitCounter.Checked = false;
                    cbCToken.Checked = false;
                    cbCGross.Checked = false;
                    cbCTare.Checked = false;
                    cbCExitCounter.Checked = false;
                    CbToeknweb.Checked = false;
                    CbSeqFree.Checked = false;
                    CbVoice.Checked = false;
                    if (dr["K_PToken"].ToString() == "1") { cbPToken.Checked = true; }
                    int.TryParse(dr["K_PToken"].ToString(),out OldPToken);
                    if (dr["K_PGross"].ToString() == "1") { cbPGross.Checked = true; }
                    int.TryParse(dr["K_PGross"].ToString(),out OldPGross);
                    if (dr["K_PTare"].ToString() == "1") { cbPTare.Checked = true; }
                    int.TryParse(dr["K_PTare"].ToString(),out OldPTare);
                    if (dr["K_PExitCounter"].ToString() == "1") { cbPExitCounter.Checked = true; }
                    int.TryParse(dr["K_PExitCounter"].ToString(),out OldPExitCounter);
                    if (dr["K_CToken"].ToString() == "1") { cbCToken.Checked = true; }
                    int.TryParse(dr["K_CToken"].ToString(), out OldCToken);
                    if (dr["K_CGross"].ToString() == "1") { cbCGross.Checked = true; }
                    int.TryParse(dr["K_CGross"].ToString(), out OldCGross);
                    if (dr["K_CTare"].ToString() == "1") { cbCTare.Checked = true; }
                    int.TryParse(dr["K_CTare"].ToString(), out OldCTare);
                    if (dr["K_CExitCounter"].ToString() == "1") { cbCExitCounter.Checked = true; }
                    int.TryParse(dr["K_CExitCounter"].ToString(), out OldCExitCounter);
                    if (dr["K_TOKWB"].ToString() == "1") { CbToeknweb.Checked = true; }
                    int.TryParse(dr["K_TOKWB"].ToString(), out OldToeknweb);
                    if (dr["K_SEQ_FREE"].ToString() == "1") { CbSeqFree.Checked = true; }
                    int.TryParse(dr["K_SEQ_FREE"].ToString(), out OldK_SEQ_FREE);
                    if (dr["k_voice"].ToString() == "1") { CbVoice.Checked = true; }
                    int.TryParse(dr["k_voice"].ToString(),out Oldk_voice);
                    if (dr["K_TRAFFIC_lIGHT"].ToString() == "1") { chktrafficlight.Checked = true; }
                    int.TryParse(dr["K_TRAFFIC_lIGHT"].ToString(),out OLdTrafficLight);
                    chkAI.Checked = dr["K_AI"].ToString() == "1";
                    txtAIAPIUrl.Text = dr["K_AI_API_URL"].ToString();
                    if (dr["K_WeightPortName"].ToString().Trim().Length > 0) { cmbWeightPortName.Text = dr["K_WeightPortName"].ToString(); } else { cmbWeightPortName.SelectedIndex = -1; }
                    OldWeightPortName = dr["K_WeightPortName"].ToString();
                    if (dr["K_ButtonPortName"].ToString().Trim().Length > 0) { cmbButtonPortName.Text = dr["K_ButtonPortName"].ToString(); } else { cmbButtonPortName.SelectedIndex = -1; }
                    OldButtonPortName = dr["K_ButtonPortName"].ToString();
                    if (dr["K_LptPurchase"].ToString().Trim().Length > 0) { cmbLptPurchase.Text = dr["K_LptPurchase"].ToString(); } else { cmbLptPurchase.SelectedIndex = -1; }
                    OldLptPurchase = dr["K_LptPurchase"].ToString();
                    if (dr["K_LptCentre"].ToString().Trim().Length > 0) { cmbLptCentre.Text = dr["K_LptCentre"].ToString(); } else { cmbLptCentre.SelectedIndex = -1; }
                    OldLptCentre= dr["K_LptCentre"].ToString();
                    if (dr["K_TRAFFICLIGHTPORT"].ToString().Trim().Length > 0) { cmbTrafficLight.Text = dr["K_TRAFFICLIGHTPORT"].ToString(); } else { cmbTrafficLight.SelectedIndex = -1; }
                    //OldLptCentre = dr["K_LptCentre"].ToString();
                    txtKattaNumber.Enabled = false;
                    if (GWControl.FACTORY_CODE == 50)
                    {
                        txtVarietySlip.Text = objKatta.getLastSlip(dr["K_ID"].ToString());
                        OLDVareitySlip = txtVarietySlip.Text.Trim();
                    }
                }
            }
            catch (Exception ex) { }
        }

        //private void setcheckedlistdataFromCode(string modecodes)
        //{
        //    string[] arrayModeCodes = modecodes.Split(',');
        //    for (int i = 0; i < chklistAllowList.Items.Count; i++)
        //    {
        //        chklistAllowList.SetItemChecked(i, false);
        //    }
        //    foreach (string ModeCode in arrayModeCodes)
        //    {
        //        string name = ChkModeList.Where(w => w.code == int.Parse(ModeCode)).Select(s => s.name).First();
        //        chklistAllowList.SetItemChecked(chklistAllowList.Items.IndexOf(name), true);
        //    }
        //}

        private void button3_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            Reset();
            txtKattaNumber.Enabled = true;
            KattaNumber = null;
            /// clear checked items from checked list box 
            /// created => 2016-9-3
            /// 
           // ClearChkListbox();
            txtKattaNumber.Focus();
        }

        /// <summary>
        /// for clear checked of chklistweightmode
        /// created => 2016-9-3
        /// </summary>
        //private void ClearChkListbox()
        //{
        //    foreach (int index in chklistAllowList.CheckedIndices)
        //    {
        //        chklistAllowList.SetItemChecked(index, false);
        //    }
        //}

        private void txtKattaNumber_Leave(object sender, EventArgs e)
        {
            if (txtKattaNumber.Text.Trim().Length > 0)
            {
                string str;
                str = objKatta.GetKattaNo(txtKattaNumber.Text);
                if (txtKattaNumber.Text == str)
                {
                    if(MessageBox.Show("This Katta No. Already Exists") == DialogResult.OK)
                    {
                        txtKattaNumber.Text = "";
                    }
                    txtKattaNumber.Focus();
                }
            }
        }

        private void Katta_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
