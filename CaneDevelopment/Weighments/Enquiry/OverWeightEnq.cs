using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.utility;

namespace CaneDevelopment.Weighments
{
    public partial class OverWeightEnq : SForm
    {
        VibrantLib.Classes.ActivitySmall Acti = new ActivitySmall();
        ClActionMenu AMenu = new ClActionMenu();
        IssuedQueryData obj = new IssuedQueryData();
        ParamControl pobj = new ParamControl();
        public static int CurVal = 0;
        public static int TotalRecord = 0;

        ToolStripMenuItem menuitem;
        public static int ISModify = 0;
        public static int ISDelete = 0;
        public static decimal GWeight = 0;
        public static decimal badcane = 0;
        string OverWtNo = ""; string INd = ""; string TN = ""; string dv = "";
        string OLdVariety = "", OLDCateg = "", OldFactoryVehcle = "", OldSubMode = "";
        decimal OldWeight = 0;
        public OverWeightEnq(ToolStripMenuItem menuitem)
        {
            InitializeComponent();
            this.menuitem = menuitem;
        }

        private void GrossEnquiry_Load(object sender, EventArgs e)
        {

            san_form1.start();
            ChekOverWt();
            if (menuitem != null)
            {
                string MenuItem = menuitem.Name;
                AMenu.getUserAction(MenuItem, Constr.currentuser, out ISModify, out ISDelete);
                if (ISModify != 1 && Constr.currentuser.ToLower().Trim() != "su")
                {
                    btnUpdate.Enabled = false;
                }


            }
            if (GWControl.FACTORY_CODE == 50)
            {
                txtSupplyModeCode.Enabled = false;
                txtSupplyModeCode.BackColor = Color.White;
                cbSubMode.Visible = true;
                lblSubMode.Visible = true;
            }
            else
            {
                cbSubMode.Visible = false;
                lblSubMode.Visible = false;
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
                    DateTime GrossDt = new DateTime();
                    if (txtOverWtDate.Text.Trim().Length > 0)
                    {
                        GrossDt = DateTime.ParseExact(txtOverWtDate.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime IndDt = new DateTime();
                    if (txtIndentDate.Text.Trim().Length > 0)
                    {
                        IndDt = DateTime.ParseExact(txtIndentDate.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DataSet DS = obj.OverWT(txtOverWtSlip.Text.Trim(), txtVillageCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtIndentCentre.Text.Trim(), txtIndentNo.Text.Trim(), txtSupplyModeCode.Text.Trim(), txtShift.Text.Trim(), txtOverWtOper.Text.Trim(), txtTokenNo.Text.Trim(), txtVariety.Text.Trim(), txtOverWeight.Text.Trim(), txtCardNo.Text.Trim(), txtMobile.Text.Trim(), GrossDt, IndDt, txtOverWtTime.Text.Trim(),txtGrossCounter.Text.Trim());
                    if (DS != null && DS.Tables[0] != null && DS.Tables[0].Rows.Count > 0)
                    {
                        DtData = DS;
                        int count = DS.Tables[0].Rows.Count;
                        TotalRecord = count;
                        CurVal = 1;
                        DisplayRecord(DS);
                        lblSearch.Text = "Search: " + count;
                        btnSearch.Text = "Refresh";
                        SImg();
                        Category();
                        ChekOverWt();
                        DisableControl();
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
                    ChekOverWt();
                    dv = "";
                }
            }
            catch (Exception Ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(Ex.Message);
            }

        }

        private void DisableControl()
        {
            txtBadCane.Enabled = false;
            txtOverWtSlip.Enabled = false;
            txtOverWtTime.Enabled = false;
            txtGrossCounter.Enabled = false;
            txtTokenNo.Enabled = false;
            txtVillageCode.Enabled = false;
            txtVillageName.Enabled = false;
            txtIndentCentre.Enabled = false;
            txtIndentDate.Enabled = false;
            txtShift.Enabled = false;
            txtGrowerCode.Enabled = false;
            txtGrowerName.Enabled = false;
            txtSupplyModeCode.Enabled = false;
            txtSupplyModeName.Enabled = false;
            txtOverWtOper.Enabled = false;
            txtFatherName.Enabled = false;
            txtIndentNo.Enabled = false;
            txtOverWtDate.Enabled = false;
            txtCardNo.Enabled = false;
            txtMobile.Enabled = false;
            txtVarName.Enabled = false;
            txtVariety.Enabled = false;
            txtOverWeight.Enabled = false;
            txtFactoryVehcle.Enabled = false;

        }
        private void EnableControl()
        {
            txtBadCane.Enabled = true;
            txtOverWtSlip.Enabled = true;
            txtOverWtTime.Enabled = true;
            txtGrossCounter.Enabled = true;
            txtTokenNo.Enabled = true;
            txtVillageCode.Enabled = true;
          
            txtIndentCentre.Enabled = true;
            txtIndentDate.Enabled = true;
            txtShift.Enabled = true;
            txtGrowerCode.Enabled = true;
          
            txtSupplyModeCode.Enabled = true;
        
            txtOverWtOper.Enabled = true;
        
            txtIndentNo.Enabled = true;
            txtOverWtDate.Enabled = true;
            txtCardNo.Enabled = true;
            txtMobile.Enabled = true;
            
        }

        public void DisplayRecord(DataSet Ds)
        {
            lblCurrent.Text = "Current: " + CurVal;
            string d = Ds.Tables[0].Rows[CurVal - 1]["Tk_Date"].ToString();
            txtOverWtDate.Text = d.ToString();
            txtOverWtSlip.Text = Ds.Tables[0].Rows[CurVal - 1]["Ov_OverWt_No"].ToString();
            OverWtNo = txtOverWtSlip.Text;
            //if (Ds.Tables[0].Rows[CurVal - 1]["GR_Str1"].ToString().Trim().Length > 0)
            //{
            //    string WtString = EncryptData.Decrypt(Ds.Tables[0].Rows[CurVal - 1]["GR_Str1"].ToString(), "we2020pi", "we2020sk");
            //    lblEncrpted.Text = WtString;
            //}
            txtVillageCode.Text = Ds.Tables[0].Rows[CurVal - 1]["tk_Vill"].ToString();
            txtVillageName.Text = Ds.Tables[0].Rows[CurVal - 1]["v_name"].ToString();
            txtSupplyModeCode.Text = Ds.Tables[0].Rows[CurVal - 1]["tk_Mode"].ToString();
            txtSupplyModeName.Text = Ds.Tables[0].Rows[CurVal - 1]["md_name"].ToString();
            txtGrowerCode.Text = Ds.Tables[0].Rows[CurVal - 1]["tk_grower"].ToString();
            txtGrowerName.Text = Ds.Tables[0].Rows[CurVal - 1]["g_name"].ToString();
            txtFatherName.Text = Ds.Tables[0].Rows[CurVal - 1]["g_father"].ToString();
            txtVariety.Text = Ds.Tables[0].Rows[CurVal - 1]["tk_var"].ToString();
            txtTokenNo.Text = Ds.Tables[0].Rows[CurVal - 1]["tk_no"].ToString();
            TN = txtTokenNo.Text;
            txtShift.Text = Ds.Tables[0].Rows[CurVal - 1]["tk_shift"].ToString();
            txtOverWtOper.Text = Ds.Tables[0].Rows[CurVal - 1]["tk_opr"].ToString();
            txtOverWtTime.Text = Ds.Tables[0].Rows[CurVal - 1]["tk_Time"].ToString();
            txtGrossCounter.Text = Ds.Tables[0].Rows[CurVal - 1]["Tk_WB_NO"].ToString();
            txtOverWeight.Text = Ds.Tables[0].Rows[CurVal - 1]["Tk_ov_wt"].ToString();
            GWeight = Convert.ToDecimal(txtOverWeight.Text);//GrossWeight
            txtIndentCentre.Text = Ds.Tables[0].Rows[CurVal - 1]["Tk_indcn"].ToString();
            txtIndentNo.Text = Ds.Tables[0].Rows[CurVal - 1]["Tk_indno"].ToString();
            INd = txtIndentNo.Text;
            string Idate = Ds.Tables[0].Rows[CurVal - 1]["Tk_inddt"].ToString();
            txtIndentDate.Text = Idate.ToString();
            txtCardNo.Text = Ds.Tables[0].Rows[CurVal - 1]["Tk_card_no"].ToString();
            txtMobile.Text = Ds.Tables[0].Rows[CurVal - 1]["g_phonNO"].ToString();
            txtCategory.Text = Ds.Tables[0].Rows[CurVal - 1]["Tk_CATEG"].ToString();
            txtVarName.Text = Ds.Tables[0].Rows[CurVal - 1]["vr_name"].ToString();
            txtFactoryVehcle.Text = Ds.Tables[0].Rows[CurVal - 1]["Tk_FACT_VEH_NO"].ToString();
            OLdVariety = txtVariety.Text.Trim(); OLDCateg = txtCategory.Text.Trim(); OldFactoryVehcle = txtFactoryVehcle.Text.Trim();
            OldWeight = GWeight;
            if (GWControl.FACTORY_CODE == 50)
            {
                DataTable dtsub = Acti.GetSubDelMode(txtSupplyModeCode.Text.Trim());
                if (dtsub.Rows.Count > 0)
                {
                    cbSubMode.DataSource = dtsub;
                    cbSubMode.DisplayMember = "MD_NAME";
                    cbSubMode.ValueMember = "MD_CODE";
                    string SubMode = obj.getOverSubModeCode(OverWtNo);
                    cbSubMode.SelectedValue = SubMode;
                    OldSubMode = SubMode;
                }
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (DtData != null && DtData.Tables[0].Rows.Count > 0 && TotalRecord > 0)
            {
                OverWtNo = ""; INd = ""; TN = "";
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
                OverWtNo = ""; INd = "";TN = "";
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

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        void Reset()
        {
            txtBadCane.Text = "";
            txtOverWtSlip.Text = "";
            txtOverWtTime.Text = "";
            txtGrossCounter.Text = "";
            txtTokenNo.Text = "";
            txtVillageCode.Text = "";
            txtVillageName.Text = "";
            txtIndentCentre.Text = "";
            txtIndentDate.Text = "";
            txtShift.Text = "";
            txtGrowerCode.Text = "";
            txtGrowerName.Text = "";
            txtSupplyModeCode.Text = "";
            txtSupplyModeName.Text = "";
            txtOverWtOper.Text = "";
            txtFatherName.Text = "";
            txtVariety.Text = "";
            txtIndentNo.Text = "";
            txtOverWtDate.Text = "";
            txtOverWeight.Text = "";
            txtCardNo.Text = "";
            txtMobile.Text = "";
            txtCategory.Text = "";
            txtVarName.Text = "";
            OverWtNo = ""; INd = ""; TN = "";
            lblEncrpted.Text = "";
            txtFactoryVehcle.Text = "";
            OLdVariety = ""; OLDCateg = ""; OldFactoryVehcle = "";
            OldWeight = 0;
            if (GWControl.FACTORY_CODE == 50)
            {
                cbSubMode.DataSource = null;
            }
            EnableControl();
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

        private void txtVariety_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtUserCodeHelp();
            }
        }

        private void txtVariety_DoubleClick(object sender, EventArgs e)
        {
            txtUserCodeHelp();
        }
        void txtUserCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select  vr_code,vr_name from vib_variety order by vr_code", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtVariety, 1);
            hvr.ShowDialog();
        }

        private void txtVariety_TextChanged(object sender, EventArgs e)
        {
            txtVarName.Text = "";
            txtCategory.Text = "";
            Category();
            if (txtVariety.Text.Trim().Length > 1)
            {

                DataTable Dt = obj.getVarName(txtVariety.Text.Trim());
                if (Dt.Rows.Count > 0)
                {
                    string Varname = Dt.Rows[0]["vr_name"].ToString();
                    string Catg = Dt.Rows[0]["vr_catg"].ToString();
                    Catg = Catg + "0";
                    txtCategory.Text = Catg.ToString();
                    txtVarName.Text = Varname.ToString();
                }
            }
        }
        void Category()
        {
            if (txtVariety.Text.Trim().Length > 0)
            {
                txtCategory.Enabled = false;
            }
            else
            {
                txtCategory.Enabled = true;
            }
        }
        private bool Isvalidate()
        {
            if (OldSubMode.Trim() != cbSubMode.Text.Trim())
            {
               int SubMode;
               int.TryParse(cbSubMode.SelectedValue.ToString(), out SubMode);
                if (SubMode < 0)
                {
                    MessageBox.Show("Select Sub Mode");
                    cbSubMode.DataSource = null;
                    cbSubMode.Focus();
                    return false;
                }
            }
            return true;
        }
            private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (TN != "" && OverWtNo != "" && INd != "")
                {
                    if (!Isvalidate())
                    {
                        return;
                    }
                    var confirmResult = MessageBox.Show("Do you want to Update data??",
                                             "Confirm Update!!", MessageBoxButtons.YesNo);
                    if (confirmResult == DialogResult.Yes)
                    {
                        string UpdateQuery = "";
                        if (GWControl.FACTORY_CODE == 50)
                        {
                            if (OldSubMode.Trim() != cbSubMode.SelectedValue.ToString())
                            {
                                UpdateQuery += " TK_SUBMODE='" + cbSubMode.SelectedValue.ToString() + "',";
                                pobj.InsertVibLog(OverWtNo.ToString(), INd, "VIB_Overweight", "TK_SUBMODE", OldSubMode.Trim(), cbSubMode.SelectedValue.ToString());
                            }
                        }
                        if (UpdateQuery.Length <= 0)
                        {
                            MessageBox.Show("Nothig For Update");
                            return;
                        }
                        UpdateQuery = UpdateQuery.Substring(0, UpdateQuery.Length - 1);
                        bool upd = obj.Update_Overweight(OverWtNo,TN, INd, UpdateQuery);
                        if (upd)
                        {
                            MessageBox.Show("Updated Successfully ", "Information");
                            btnSearch.Text = "Search";
                            lblSearch.Text = "Search: ";
                            lblCurrent.Text = "Current: ";
                            Reset();
                            ChekOverWt();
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
        void  ChekOverWt()
        {
            if (txtOverWeight.Text.Trim() != "0.000" && txtIndentNo.Text.Trim().Length > 0 && txtOverWtSlip.Text.Length > 0)
            {
                lblBadCane.Visible = true;
                txtBadCane.Visible = true;
                lblDedVal.Visible = true;
                lblDedVal.Text = "Deducted Value : ";

            }
            else
            {
                lblBadCane.Visible = false;
                txtBadCane.Visible = false;
                lblDedVal.Visible = false;
            }
        }

        private void txtBadCane_TextChanged(object sender, EventArgs e)
        {


        }

        private void txtBadCane_Leave(object sender, EventArgs e)
        {
            if (txtBadCane.Text.Trim() != "0.000" && txtBadCane.Text.Trim().Length > 0)
            {
                if (txtBadCane.Text.Trim() == "")
                {
                    txtBadCane.Text = "0";
                }
                else
                {
                    badcane = Convert.ToDecimal(txtBadCane.Text.Trim());
                    if (GWeight > badcane)
                    {
                        GWeight = GWeight - badcane;
                        dv = txtBadCane.Text;
                        lblDedVal.Text = lblDedVal.Text + dv;
                        txtOverWeight.Text = GWeight.ToString();
                        badcane = 0;
                        txtBadCane.Text = "0";
                        dv = "";
                    }
                    else
                    {
                        MessageBox.Show("Inavlid Input");
                        txtBadCane.Text = "0";
                    }
                }

            }
        }
    }


}
