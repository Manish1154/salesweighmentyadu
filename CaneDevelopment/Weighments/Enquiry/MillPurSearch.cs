using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using sql_san;
using VibrantLib.Classes;
using VibrantLib.utility;

namespace CaneDevelopment.Weighments.Enquiry
{
    public partial class MillPurSearch : SForm
    {
        ClActionMenu AMenu = new ClActionMenu();
        IssuedQueryData obj = new IssuedQueryData();
        ParamControl pobj = new ParamControl();
        ToolStripMenuItem menuitem;
        public static int ISModify = 0;
        public static int ISDelete = 0;
        public static int CurVal = 0;
        public static int TotalRecord = 0; string Pno = ""; string Ind = "";
        string OldCateg = "", oldVarietyCode = "", OldMode = "", OldFactvehicle = "", OldChallan = "", OldTruck = "";
        decimal OldGrossWt = 0, OldTarewt = 0, OldJoonaWt = 0, OldPurchyAmt = 0, OldSMPAmt = 0;
        public MillPurSearch(ToolStripMenuItem menuitem)
        {
            InitializeComponent();
            this.menuitem = menuitem;
        }

        private void MillPurSearch_Load(object sender, EventArgs e)
        {
            san_form1.start();
            if (menuitem != null)
            {
                string MenuItem = menuitem.Name;
                AMenu.getUserAction(MenuItem, Constr.currentuser, out ISModify, out ISDelete);
                if (ISModify != 1 && Constr.currentuser.ToLower().Trim() != "su")
                {
                    btnUpdate.Enabled = false;
                }
            }
        }
        public void SImg()
        {
            if (btnSearch.Text.ToLower() == "refresh")
            {
                btnSearch.Image = global::CaneDevelopment.Properties.Resources.refresh;
                btnSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            }
            else
            {
                btnSearch.Image = global::CaneDevelopment.Properties.Resources.search;
                btnSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            Search();
        }
        DataSet DtData = null;

        public void Search()
        {
            try
            {
                if (btnSearch.Text.ToLower() == "search")
                {
                    this.Cursor = Cursors.WaitCursor;
                    DateTime PDate = new DateTime();
                    if (txtPurchaseDate.Text.Trim().Length > 0)
                    {
                        PDate = DateTime.ParseExact(txtPurchaseDate.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime IndDT = new DateTime();
                    if (txtIndentDate.Text.Trim().Length > 0)
                    {
                        IndDT = DateTime.ParseExact(txtIndentDate.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime PDt = new DateTime();
                    if (txtPayDate.Text.Trim().Length > 0)
                    {
                        PDt = DateTime.ParseExact(txtPayDate.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime ADt = new DateTime();
                    if (txtAdvDate.Text.Trim().Length > 0)
                    {
                        ADt = DateTime.ParseExact(txtAdvDate.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DataSet DS = obj.MillPur(txtPurchyNo.Text.Trim(), txtShift.Text.Trim(), txtSocietyCode.Text.Trim(), txtPurchaseCntCode.Text.Trim(), txtVillageCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtVarCode.Text.Trim(), txtModeCode.Text.Trim(), txtIndCenCode.Text.Trim(), txtIndentNo.Text.Trim(), txtFacVehicle.Text.Trim(), txtGrossWt.Text.Trim(), txtTareWt.Text.Trim(), txtJoona.Text.Trim(), txtPurchyAmt.Text.Trim(), txtSmpAmt.Text.Trim(), txtNetWt.Text.Trim(), txtTareOpr.Text.Trim(), txtPayVou.Text.Trim(), txtPaidAmt.Text.Trim(), txtAdvAmt.Text.Trim(), txtAdvVou.Text.Trim(), txtCentreClerkCode.Text.Trim(), txtPremium.Text.Trim(), txtGrossClerkCode.Text.Trim(), txtChallan.Text.Trim(), txtTruck.Text.Trim(), txtCardNo.Text.Trim(), txtCateg.Text.Trim(), txtMobile.Text.Trim(), PDate, IndDT, PDt, ADt,txtCounter.Text.Trim());
                    if (DS != null && DS.Tables[0] != null && DS.Tables[0].Rows.Count > 0)
                    {
                        DtData = DS;
                        int count = DS.Tables[0].Rows.Count;
                        TotalRecord = count;
                        CurVal = 1;
                        DisplayRecord(DS);
                        lblSearch.Text = "Search: " + count;
                        btnSearch.Text = "Refresh";
                        DisableControl();
                        SImg();
                        Category();
                    }
                    else
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("Data Not Found");
                    }
                    this.Cursor = Cursors.Default;
                }

                else
                {
                    DtData = null;
                    TotalRecord = 0;
                    CurVal = 0;
                    btnSearch.Text = "Search";
                    lblSearch.Text = "Search: ";
                    lblCurrent.Text = "Current: ";
                    Reset();
                    SImg();
                    Category();
                }
            }
            catch (Exception Ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(Ex.Message);
            }
        }
        public void DisplayRecord(DataSet Ds)
        {
            lblCurrent.Text = "Current: " + CurVal;
            txtPurchyNo.Text = Ds.Tables[0].Rows[CurVal - 1]["m_number"].ToString();
            Pno = txtPurchyNo.Text;
            lblEncrptedGross.Text = "";
            lblEncrptedTare.Text = "";
            if (Ds.Tables[0].Rows[CurVal - 1]["M_str1"].ToString().Trim().Length > 0)
            {
                try
                {
                    string WtString = EncryptData.Decrypt(Ds.Tables[0].Rows[CurVal - 1]["M_str1"].ToString(), "we2020pi", "we2020sk");
                    lblEncrptedGross.Text = WtString;
                }
                catch (Exception EX)
                {

                }
                
            }
            if (Ds.Tables[0].Rows[CurVal - 1]["M_str2"].ToString().Trim().Length > 0)
            {
                try
                {
                    string WtString = EncryptData.Decrypt(Ds.Tables[0].Rows[CurVal - 1]["M_str2"].ToString(), "we2020pi", "we2020sk");
                    lblEncrptedTare.Text = WtString;
                }
                catch (Exception EX)
                {

                }
            }
            //txtPaidAmt.Text = Ds.Tables[0].Rows[CurVal - 1]["p_pay_amt"].ToString();
            string PurDate = Ds.Tables[0].Rows[CurVal - 1]["m_date"].ToString();
            txtPurchaseDate.Text = PurDate.ToString();
            txtShift.Text = Ds.Tables[0].Rows[CurVal - 1]["m_shift"].ToString();
            txtSocietyCode.Text = Ds.Tables[0].Rows[CurVal - 1]["m_soc"].ToString();
            txtSocietyName.Text = Ds.Tables[0].Rows[CurVal - 1]["So_name"].ToString();
            txtPurchaseCntCode.Text = Ds.Tables[0].Rows[CurVal - 1]["M_CENTRE"].ToString();
            txtPurchaseCntName.Text = Ds.Tables[0].Rows[CurVal - 1]["nam1"].ToString();
            txtVillageCode.Text = Ds.Tables[0].Rows[CurVal - 1]["m_vill"].ToString();
            txtVillageName.Text = Ds.Tables[0].Rows[CurVal - 1]["v_name"].ToString();
            txtGrowerCode.Text = Ds.Tables[0].Rows[CurVal - 1]["m_grow"].ToString();
            txtGrowerName.Text = Ds.Tables[0].Rows[CurVal - 1]["g_name"].ToString();
            txtModeCode.Text = Ds.Tables[0].Rows[CurVal - 1]["m_mode"].ToString();
            txtModeName.Text = Ds.Tables[0].Rows[CurVal - 1]["md_name"].ToString();
            txtIndCenCode.Text = Ds.Tables[0].Rows[CurVal - 1]["m_ind_cn"].ToString();
            txtIndCenName.Text = Ds.Tables[0].Rows[CurVal - 1]["nam2"].ToString();
            txtIndentNo.Text = Ds.Tables[0].Rows[CurVal - 1]["m_ind_no"].ToString();
            Ind = txtIndentNo.Text;
            string IndDT = Ds.Tables[0].Rows[CurVal - 1]["m_ind_dt"].ToString();
            txtIndentDate.Text = IndDT.ToString();
            txtCounter.Text = Ds.Tables[0].Rows[CurVal - 1]["M_TR_WB_NO"].ToString();
            txtFacVehicle.Text = Ds.Tables[0].Rows[CurVal - 1]["M_FACT_VEH_NO"].ToString();
            txtGrossWt.Text = Ds.Tables[0].Rows[CurVal - 1]["m_gross"].ToString();
            txtTareWt.Text = Ds.Tables[0].Rows[CurVal - 1]["m_tare"].ToString();
            txtJoona.Text = Ds.Tables[0].Rows[CurVal - 1]["m_joona"].ToString();
            txtPurchyAmt.Text = Ds.Tables[0].Rows[CurVal - 1]["m_amount"].ToString();
            txtSmpAmt.Text = Ds.Tables[0].Rows[CurVal - 1]["m_smp_amt"].ToString();
            txtNetWt.Text = Ds.Tables[0].Rows[CurVal - 1]["netWt"].ToString();
            txtTareOpr.Text = Ds.Tables[0].Rows[CurVal - 1]["m_tare_opr"].ToString();
            string PaDT = Ds.Tables[0].Rows[CurVal - 1]["m_paydt"].ToString();
            txtPayDate.Text = PaDT.ToString();
            txtPayVou.Text = Ds.Tables[0].Rows[CurVal - 1]["m_pay_vr"].ToString();
            string AdDT = Ds.Tables[0].Rows[CurVal - 1]["m_adv_dt"].ToString();
            txtAdvDate.Text = AdDT.ToString();
            txtAdvAmt.Text = Ds.Tables[0].Rows[CurVal - 1]["m_adv_amt"].ToString();
            txtAdvVou.Text = Ds.Tables[0].Rows[CurVal - 1]["M_SCROLL"].ToString();
            txtCentreClerkCode.Text = Ds.Tables[0].Rows[CurVal - 1]["m_cntclrk"].ToString();
            txtCentreClerkName.Text = Ds.Tables[0].Rows[CurVal - 1]["cl_name"].ToString();
            txtPremium.Text = Ds.Tables[0].Rows[CurVal - 1]["m_premium"].ToString();
            txtGrossClerkCode.Text = Ds.Tables[0].Rows[CurVal - 1]["M_GROS_OPR"].ToString();
            txtGrossClerkName.Text = Ds.Tables[0].Rows[CurVal - 1]["user_name"].ToString();
            txtMName.Text = Ds.Tables[0].Rows[CurVal - 1]["m_name"].ToString();
            txtTareTime.Text = Ds.Tables[0].Rows[CurVal - 1]["TRTM"].ToString();
            txtChallan.Text = Ds.Tables[0].Rows[CurVal - 1]["m_challan"].ToString();
            txtTruck.Text = Ds.Tables[0].Rows[CurVal - 1]["m_truck"].ToString();
            txtCardNo.Text = Ds.Tables[0].Rows[CurVal - 1]["m_card_no"].ToString();
            txtFather.Text = Ds.Tables[0].Rows[CurVal - 1]["G_FATHER"].ToString();
            txtMobile.Text = Ds.Tables[0].Rows[CurVal - 1]["g_phone"].ToString();
            txtCateg.Text = Ds.Tables[0].Rows[CurVal - 1]["m_categ"].ToString();
            txtVarName.Text = Ds.Tables[0].Rows[CurVal - 1]["vr_name"].ToString();
            txtVarCode.Text = Ds.Tables[0].Rows[CurVal - 1]["m_var"].ToString();
            OldCateg = txtCateg.Text.Trim();
            oldVarietyCode = txtVarCode.Text.Trim();
            OldMode = txtModeCode.Text.Trim();
            OldFactvehicle = txtFacVehicle.Text.Trim();
            OldChallan = txtChallan.Text.Trim();
            OldTruck = txtTruck.Text.Trim();
            decimal.TryParse(txtGrossWt.Text.Trim(), out OldGrossWt);
            decimal.TryParse(txtTareWt.Text.Trim(), out OldTarewt);
            decimal.TryParse(txtJoona.Text.Trim(), out OldJoonaWt);
            decimal.TryParse(txtPurchyAmt.Text.Trim(), out OldPurchyAmt);
            decimal.TryParse(txtSmpAmt.Text.Trim(), out OldSMPAmt);
        }
        public void Reset()
        {
            txtCateg.Text = "";
            txtVarCode.Text = "";
            txtVarName.Text = "";
            txtMobile.Text = "";
            txtFather.Text = "";
            txtCardNo.Text = "";
            txtPurchyNo.Text = "";
            txtPurchaseDate.Text = "";
            txtShift.Text = "";
            txtSocietyCode.Text = "";
            txtSocietyName.Text = "";
            txtPurchaseCntCode.Text = "";
            txtPurchaseCntName.Text = "";
            txtVillageCode.Text = "";
            txtVillageName.Text = "";
            txtGrowerCode.Text = "";
            txtGrowerName.Text = "";
            txtModeCode.Text = "";
            txtModeName.Text = "";
            txtIndCenCode.Text = "";
            txtIndCenName.Text = "";
            txtIndentNo.Text = "";
            txtIndentDate.Text = "";
            txtCounter.Text = "";
            txtFacVehicle.Text = "";
            txtGrossWt.Text = "";
            txtTareWt.Text = "";
            txtJoona.Text = "";
            txtPurchyAmt.Text = "";
            txtSmpAmt.Text = "";
            txtNetWt.Text = "";
            txtTareOpr.Text = "";
            txtPayDate.Text = "";
            txtPayVou.Text = "";
            txtPaidAmt.Text = "";
            txtAdvDate.Text = "";
            txtAdvAmt.Text = "";
            txtAdvVou.Text = "";
            txtCentreClerkCode.Text = "";
            txtCentreClerkName.Text = "";
            txtPremium.Text = "";
            txtGrossClerkCode.Text = "";
            txtGrossClerkName.Text = "";
            txtMName.Text = "";
            txtTareTime.Text = "";
            txtChallan.Text = "";
            txtTruck.Text = "";
            lblEncrptedGross.Text = "";
            lblEncrptedTare.Text = "";
            Pno = ""; Ind = "";
            OldCateg = oldVarietyCode = OldMode = OldFactvehicle = OldChallan = OldTruck = "";
            OldGrossWt = OldTarewt = OldJoonaWt = OldPurchyAmt = OldSMPAmt = 0;
            EnableControl();
        }

        void DisableControl()
        {
            txtVarName.Enabled = false;
            txtMobile.Enabled = false;
            txtFather.Enabled = false;
            txtCardNo.Enabled = false;
            txtPurchyNo.Enabled = false;
            txtPurchaseDate.Enabled = false;
            txtShift.Enabled = false;
            txtSocietyCode.Enabled = false;
            txtSocietyName.Enabled = false;
            txtPurchaseCntCode.Enabled = false;
            txtPurchaseCntName.Enabled = false;
            txtVillageCode.Enabled = false;
            txtVillageName.Enabled = false;
            txtGrowerCode.Enabled = false;
            txtGrowerName.Enabled = false;
            txtModeName.Enabled = false;
            txtIndCenCode.Enabled = false;
            txtIndCenName.Enabled = false;
            txtIndentNo.Enabled = false;
            txtIndentDate.Enabled = false;
            txtCounter.Enabled = false;
            txtNetWt.Enabled = false;
            txtTareOpr.Enabled = false;
            txtPayDate.Enabled = false;
            txtPayVou.Enabled = false;
            txtPaidAmt.Enabled = false;
            txtAdvDate.Enabled = false;
            txtAdvAmt.Enabled = false;
            txtAdvVou.Enabled = false;
            txtCentreClerkCode.Enabled = false;
            txtCentreClerkName.Enabled = false;
            txtPremium.Enabled = false;
            txtGrossClerkCode.Enabled = false;
            txtGrossClerkName.Enabled = false;
            txtMName.Enabled = false;
            txtTareTime.Enabled = false;
        }

        void EnableControl()
        {
            txtVarName.Enabled = true;
            txtMobile.Enabled = true;
            txtFather.Enabled = true;
            txtCardNo.Enabled = true;
            txtPurchyNo.Enabled = true;
            txtPurchaseDate.Enabled = true;
            txtShift.Enabled = true;
            txtSocietyCode.Enabled = true;
            txtSocietyName.Enabled = true;
            txtPurchaseCntCode.Enabled = true;
            txtPurchaseCntName.Enabled = true;
            txtVillageCode.Enabled = true;
            txtVillageName.Enabled = true;
            txtGrowerCode.Enabled = true;
            txtGrowerName.Enabled = true;
            txtModeName.Enabled = true;
            txtIndCenCode.Enabled = true;
            txtIndCenName.Enabled = true;
            txtIndentNo.Enabled = true;
            txtIndentDate.Enabled = true;
            txtCounter.Enabled = true;
            txtNetWt.Enabled = true;
            txtTareOpr.Enabled = true;
            txtPayDate.Enabled = true;
            txtPayVou.Enabled = true;
            txtPaidAmt.Enabled = true;
            txtAdvDate.Enabled = true;
            txtAdvAmt.Enabled = true;
            txtAdvVou.Enabled = true;
            txtCentreClerkCode.Enabled = true;
            txtCentreClerkName.Enabled = true;
            txtPremium.Enabled = true;
            txtGrossClerkCode.Enabled = true;
            txtGrossClerkName.Enabled = true;
            txtMName.Enabled = true;
            txtTareTime.Enabled = false;
        }



        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (DtData != null && DtData.Tables[0].Rows.Count > 0 && TotalRecord > 0)
            {
                this.Cursor = Cursors.Default;
                Pno = ""; Ind = "";

                CurVal--;
                if (CurVal > 0)
                {
                    DisplayRecord(DtData);
                }
                else
                {
                    CurVal = 1;

                }
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (DtData != null && DtData.Tables[0].Rows.Count > 0 && TotalRecord > 0)
            {
                this.Cursor = Cursors.Default;
                Pno = ""; Ind = "";
                CurVal++;
                if (CurVal <= TotalRecord)
                {
                    DisplayRecord(DtData);
                }
                else
                {
                    CurVal = TotalRecord;
                }
            }
        }

        private void gboxToken_Enter(object sender, EventArgs e)
        {

        }

        private void txtTareOpr_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (Pno != "" && Ind != "")
                {
                    var confirmResult = MessageBox.Show("Do you want to Upadte data??",
                                             "Confirm Update!!", MessageBoxButtons.YesNo);
                    if (confirmResult == DialogResult.Yes)
                    {                    
                        string UpdateQuery = "";
                        if (OldCateg.Trim() != txtCateg.Text.Trim())
                        {
                            UpdateQuery += " M_CATEG = '" + txtCateg.Text.Trim() + "',";
                            pobj.InsertVibLog(Pno.ToString(), Ind, "VIB_MILL_PUR", "M_CATEG", OldCateg.Trim(), txtCateg.Text.Trim());
                        }
                        if (oldVarietyCode.Trim() != txtVarCode.Text.Trim())
                        {
                            UpdateQuery += " M_VAR = '" + txtVarCode.Text.Trim() + "',";
                            pobj.InsertVibLog(Pno.ToString(), Ind, "VIB_MILL_PUR", "M_VAR", oldVarietyCode.Trim(), txtVarCode.Text.Trim());
                        }
                        if (OldMode.Trim() != txtModeCode.Text.Trim())
                        {
                            UpdateQuery += " M_MODE = '" + txtModeCode.Text.Trim() + "',";
                            pobj.InsertVibLog(Pno.ToString(), Ind, "VIB_MILL_PUR", "M_MODE", OldMode.Trim(), txtModeCode.Text.Trim());
                        }
                        if (OldFactvehicle.Trim() != txtFacVehicle.Text.Trim())
                        {
                            UpdateQuery += " M_FACT_VEH_NO = '" + txtFacVehicle.Text.Trim() + "',";
                            pobj.InsertVibLog(Pno.ToString(), Ind, "VIB_MILL_PUR", "M_FACT_VEH_NO", OldFactvehicle.Trim(), txtFacVehicle.Text.Trim());
                        }
                        if (OldChallan.Trim() != txtChallan.Text.Trim())
                        {
                            UpdateQuery += " M_CHALLAN = '" + txtChallan.Text.Trim() + "',";
                            pobj.InsertVibLog(Pno.ToString(), Ind, "VIB_MILL_PUR", "M_CHALLAN", OldChallan.Trim(), txtChallan.Text.Trim());
                        }
                        if (OldTruck.Trim() != txtTruck.Text.Trim())
                        {
                            UpdateQuery += " M_TRUCK = '" + txtTruck.Text.Trim() + "',";
                            pobj.InsertVibLog(Pno.ToString(), Ind, "VIB_MILL_PUR", "M_TRUCK", OldTruck.Trim(), txtTruck.Text.Trim());
                        }                       
                        decimal _TempDecimal = 0;
                        decimal.TryParse(txtGrossWt.Text.Trim(), out _TempDecimal);
                        if (OldGrossWt != _TempDecimal)
                        {
                            UpdateQuery += " M_GROSS = '" + _TempDecimal.ToString() + "',";
                            pobj.InsertVibLog(Pno.ToString(), Ind, "VIB_MILL_PUR", "M_GROSS", OldGrossWt.ToString(), _TempDecimal.ToString());
                        }
                        decimal.TryParse(txtTareWt.Text.Trim(), out _TempDecimal);
                        if (OldTarewt != _TempDecimal)
                        {
                            UpdateQuery += " M_TARE = '" + _TempDecimal.ToString() + "',";
                            pobj.InsertVibLog(Pno.ToString(), Ind, "VIB_MILL_PUR", "M_TARE", OldTarewt.ToString(), _TempDecimal.ToString());
                        }
                        decimal.TryParse(txtJoona.Text.Trim(), out _TempDecimal);
                        if (OldJoonaWt != _TempDecimal)
                        {
                            UpdateQuery += " M_JOONA = '" + _TempDecimal.ToString() + "',";
                            pobj.InsertVibLog(Pno.ToString(), Ind, "VIB_MILL_PUR", "M_JOONA", OldJoonaWt.ToString(), _TempDecimal.ToString());
                        }
                        decimal.TryParse(txtPurchyAmt.Text.Trim(), out _TempDecimal);
                        if (OldPurchyAmt != _TempDecimal)
                        {
                            UpdateQuery += " M_AMOUNT = '" + _TempDecimal.ToString() + "',";
                            pobj.InsertVibLog(Pno.ToString(), Ind, "VIB_MILL_PUR", "M_AMOUNT", OldPurchyAmt.ToString(), _TempDecimal.ToString());
                        }
                        decimal.TryParse(txtSmpAmt.Text.Trim(), out _TempDecimal);
                        if (OldSMPAmt != _TempDecimal)
                        {
                            UpdateQuery += " M_SMP_AMT = '" + _TempDecimal.ToString() + "',";
                            pobj.InsertVibLog(Pno.ToString(), Ind, "VIB_MILL_PUR", "M_SMP_AMT", OldSMPAmt.ToString(), _TempDecimal.ToString());
                        }
                        if (UpdateQuery.Length <= 0)
                        {
                            MessageBox.Show("Nothig For Update");
                            return;
                        }
                        UpdateQuery = UpdateQuery.Substring(0, UpdateQuery.Length - 1);
                        bool upd = obj.Update_MillPurchy(Pno, Ind, UpdateQuery);
                        if (upd)
                        {
                            MessageBox.Show("Updated Successfully ", "Message");
                            btnSearch.Text = "Search";
                            lblSearch.Text = "Search: ";
                            lblCurrent.Text = "Current: ";
                            Reset();
                            SImg();
                        }
                    }

                }
                else
                {
                    MessageBox.Show("Data Not Found", "Message");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        void txtUserCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select  vr_code,vr_name from vib_variety order by vr_code", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtVarCode, 1);
            hvr.ShowDialog();
        }

        private void txtVarCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtUserCodeHelp();
            }
        }

        private void txtVarCode_DoubleClick(object sender, EventArgs e)
        {
            txtUserCodeHelp();
        }
        void txtModeCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select md_code,md_name from VIB_modeS order by md_code", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtModeCode, 1);
            hvr.ShowDialog();
        }
        private void txtModeCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtModeCodeHelp();
            }

        }

        private void txtModeCode_DoubleClick(object sender, EventArgs e)
        {
            txtModeCodeHelp();
        }

        private void txtVarCode_TextChanged(object sender, EventArgs e)
        {
            txtVarName.Text = "";
            txtCateg.Text = "";
            Category();
            if (txtVarCode.Text.Trim().Length > 1)
            {

                DataTable Dt = obj.getVarName(txtVarCode.Text.Trim());
                if (Dt.Rows.Count > 0)
                {
                    string Varname = Dt.Rows[0]["vr_name"].ToString();
                    string Catg = Dt.Rows[0]["vr_catg"].ToString();
                    Catg = Catg + "0";
                    txtCateg.Text = Catg.ToString();
                    txtVarName.Text = Varname.ToString();
                }
            }
        }
        void Category()
        {
            if (txtVarCode.Text.Trim().Length > 0)
            {
                txtCateg.Enabled = false;
            }
            else
            {
                txtCateg.Enabled = true;
            }
        }
        void txtTruckHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select TR_No from vib_trucks", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtTruck, 0);
            hvr.ShowDialog();
        }
        private void txtTruck_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtTruckHelp();
            }
        }

        private void txtTruck_DoubleClick(object sender, EventArgs e)
        {
            txtTruckHelp();
        }

        private void txtModeCode_TextChanged(object sender, EventArgs e)
        {
            txtModeName.Text = "";
            if (txtModeCode.Text.Trim().Length > 0)
            {
                txtModeName.Text = obj.getModeName(txtModeCode.Text.Trim());
            }
        }
    }
}
