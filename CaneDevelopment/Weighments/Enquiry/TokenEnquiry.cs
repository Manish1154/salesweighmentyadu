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

namespace CaneDevelopment.Weighments.Enquiry
{
    public partial class TokenEnquiry : SForm
    {
        VibrantLib.Classes.ActivitySmall Acti = new ActivitySmall();
        IssuedQueryData obj = new IssuedQueryData();
        ClActionMenu AMenu = new ClActionMenu();
        ParamControl pobj = new ParamControl();
        public static int CurVal = 0;
        public static int TotalRecord = 0;

        ToolStripMenuItem menuitem;
        public static int ISModify = 0;
        public static int ISDelete = 0;
        string OldCateg = "", OldVar = "", OldMode = "", OldSubMode = "";
        string TN = ""; string INd = "";
        public TokenEnquiry(ToolStripMenuItem menuitem)
        {
            InitializeComponent();
            this.menuitem = menuitem; //New
        }

        private void TokenEnquiry_Load(object sender, EventArgs e)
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
            if (GWControl.FACTORY_CODE == 50 || GWControl.FACTORY_CODE == 51 || GWControl.FACTORY_CODE == 52)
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
                    DateTime TokenDT = new DateTime();
                    if (txtTokenDate.Text.Trim().Length > 0)
                    {
                        TokenDT = DateTime.ParseExact(txtTokenDate.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime IndDt = new DateTime();
                    if (txtIndentDate.Text.Trim().Length > 0)
                    {
                        IndDt = DateTime.ParseExact(txtIndentDate.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }


                    DataSet DS = obj.Token_Data(txtTokenNo.Text.Trim(), txtVillageCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtIndentCentre.Text.Trim(), txtIndentNo.Text.Trim(), txtSupplyModeCode.Text.Trim(), txtShift.Text, txtTokenOper.Text, txtVariety.Text.Trim(), TokenDT, IndDt, txtTokenTime.Text.Trim(), txtCateg.Text.Trim(), txtCardNo.Text.Trim(), txtMobile.Text.Trim(),txtCounter.Text.Trim());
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
                        DisableControl();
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

        private void DisableControl()
        {
            txtTokenDate.Enabled = false;
            txtTokenTime.Enabled = false;
            txtTokenNo.Enabled = false;
            txtVillageCode.Enabled = false;
            txtIndentCentre.Enabled = false;
            txtCounter.Enabled = false;
            txtIndentDate.Enabled = false;
            txtShift.Enabled = false;
            txtGrowerCode.Enabled = false;
            txtTokenOper.Enabled = false;
            txtIndentNo.Enabled = false;
            txtCardNo.Enabled = false;
            txtMobile.Enabled = false;
        }
        private void EnableControl()
        {
            txtTokenDate.Enabled = true;
            txtTokenTime.Enabled = true;
            txtTokenNo.Enabled = true;
            txtVillageCode.Enabled = true;
            txtIndentCentre.Enabled = true;
            txtCounter.Enabled = true;
            txtIndentDate.Enabled = true;
            txtShift.Enabled = true;
            txtGrowerCode.Enabled = true;
            txtTokenOper.Enabled = true;
            txtIndentNo.Enabled = true;
            txtCardNo.Enabled = true;
            txtMobile.Enabled = true;
        }
        void DisplayRecord(DataSet Ds)
        {
            lblCurrent.Text = "Current: " + CurVal;
            txtTokenNo.Text = Ds.Tables[0].Rows[CurVal - 1]["tk_no"].ToString();
            TN = txtTokenNo.Text;
            txtTokenTime.Text = Ds.Tables[0].Rows[CurVal - 1]["Tk_Time"].ToString();
            txtVillageCode.Text = Ds.Tables[0].Rows[CurVal - 1]["Tk_Vill"].ToString();
            txtVillageName.Text = Ds.Tables[0].Rows[CurVal - 1]["v_name"].ToString();
            txtSupplyModeCode.Text = Ds.Tables[0].Rows[CurVal - 1]["Tk_Mode"].ToString();
            txtSupplyModeName.Text = Ds.Tables[0].Rows[CurVal - 1]["md_name"].ToString();
            txtGrowerCode.Text = Ds.Tables[0].Rows[CurVal - 1]["tk_Grower"].ToString();
            txtGrowerName.Text = Ds.Tables[0].Rows[CurVal - 1]["g_name"].ToString();
            txtFatherName.Text = Ds.Tables[0].Rows[CurVal - 1]["g_father"].ToString();
            txtTokenDate.Text = Ds.Tables[0].Rows[CurVal - 1]["Tk_Date"].ToString();
            txtIndentNo.Text = Ds.Tables[0].Rows[CurVal - 1]["Tk_INDNO"].ToString();
            INd = txtIndentNo.Text;
            txtIndentCentre.Text = Ds.Tables[0].Rows[CurVal - 1]["Tk_INDCN"].ToString();
            txtCounter.Text = Ds.Tables[0].Rows[CurVal - 1]["TK_WB_NO"].ToString();
            txtIndentDate.Text = Ds.Tables[0].Rows[CurVal - 1]["Tk_InDDT"].ToString();
            txtTokenOper.Text = Ds.Tables[0].Rows[CurVal - 1]["TK_OPR"].ToString();
            txtShift.Text = Ds.Tables[0].Rows[CurVal - 1]["TK_SHIFT"].ToString();
            txtVariety.Text = Ds.Tables[0].Rows[CurVal - 1]["Tk_Var"].ToString();
            txtCardNo.Text = Ds.Tables[0].Rows[CurVal - 1]["tk_card_no"].ToString();
            txtCateg.Text = Ds.Tables[0].Rows[CurVal - 1]["tk_categ"].ToString();
            txtMobile.Text = Ds.Tables[0].Rows[CurVal - 1]["g_phonno"].ToString();
            txtVarName.Text = Ds.Tables[0].Rows[CurVal - 1]["vr_name"].ToString();
            if (GWControl.FACTORY_CODE == 50 || GWControl.FACTORY_CODE == 51 || GWControl.FACTORY_CODE == 52)
            {
                DataTable dtsub = Acti.GetSubDelMode(txtSupplyModeCode.Text.Trim());
                if (dtsub.Rows.Count > 0)
                {
                    cbSubMode.DataSource = dtsub;
                    cbSubMode.DisplayMember = "MD_NAME";
                    cbSubMode.ValueMember = "MD_CODE";
                    string SubMode = obj.getSubModeCode(TN);
                    cbSubMode.SelectedValue = SubMode;
                    OldSubMode = SubMode;
                }
            }
            OldCateg = txtCateg.Text;
            OldVar = txtVariety.Text;
            OldMode = txtSupplyModeCode.Text;
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (DtData != null && DtData.Tables[0].Rows.Count > 0 && TotalRecord > 0)
            {
                TN = ""; INd = "";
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

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (DtData != null && DtData.Tables[0].Rows.Count > 0 && TotalRecord > 0)
            {
                TN = ""; INd = "";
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
        void Reset()
        {
            txtTokenDate.Text = "";
            txtTokenTime.Text = "";
            txtTokenNo.Text = "";
            txtVillageCode.Text = "";
            txtVillageName.Text = "";
            txtIndentCentre.Text = "";
            txtCounter.Text = "";
            txtIndentDate.Text = "";
            txtShift.Text = "";
            txtGrowerCode.Text = "";
            txtGrowerName.Text = "";
            txtSupplyModeCode.Text = "";
            txtSupplyModeName.Text = "";
            txtTokenOper.Text = "";
            txtFatherName.Text = "";
            txtVariety.Text = "";
            txtIndentNo.Text = "";
            txtCardNo.Text = "";
            txtCateg.Text = "";
            txtMobile.Text = "";
            txtVarName.Text = "";
            TN = ""; INd = "";
            if (GWControl.FACTORY_CODE == 50 || GWControl.FACTORY_CODE == 51 || GWControl.FACTORY_CODE == 52)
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

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (TN != "" && INd != "")
            {
                var confirmResult = MessageBox.Show("Do you want to Upadte data??",
                                         "Confirm Update!!", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    string UpdateQuery = "";
                    if (OldCateg.Trim() != txtCateg.Text.Trim())
                    {
                        UpdateQuery += " TK_Categ='" + txtCateg.Text.Trim() + "', ";
                        pobj.InsertVibLog(TN.ToString(), INd, "VIB_TOKEN", "TK_CATEG", OldCateg.Trim(), txtCateg.Text.Trim());
                    }
                    if (OldVar.Trim() != txtVariety.Text.Trim())
                    {
                        UpdateQuery += " Tk_var='" + txtVariety.Text.Trim() + "',";
                        pobj.InsertVibLog(TN.ToString(), INd, "VIB_TOKEN", "TK_VAR", OldVar.Trim(), txtVariety.Text.Trim());
                    }
                    if (OldMode.Trim() != txtSupplyModeCode.Text.Trim())
                    {
                        UpdateQuery += " tk_mode='" + txtSupplyModeCode.Text.Trim() + "',";
                        pobj.InsertVibLog(TN.ToString(), INd, "VIB_TOKEN", "TK_MODE", OldMode.Trim(), txtSupplyModeCode.Text.Trim());
                    }
                    if (GWControl.FACTORY_CODE == 50 || GWControl.FACTORY_CODE == 51 || GWControl.FACTORY_CODE == 52)
                    {
                        if (OldSubMode.Trim() != cbSubMode.SelectedValue.ToString())
                        {
                            UpdateQuery += " TK_SUBMODE='" + cbSubMode.SelectedValue.ToString() + "',";
                            pobj.InsertVibLog(TN.ToString(), INd, "VIB_TOKEN", "TK_SUBMODE", OldSubMode.Trim(), cbSubMode.SelectedValue.ToString());
                        }
                    }
                    if (UpdateQuery.Length == 0)
                    {
                        MessageBox.Show("Nothing For Update", "Information");
                        return;
                    }
                    UpdateQuery = UpdateQuery.Substring(0, UpdateQuery.Length - 1);
                    bool upd = obj.Update_PurchaseToken(TN, INd, UpdateQuery);
                    if (upd)
                    {
                        MessageBox.Show("Updated Successfully ", "Information");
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

        private void txtVariety_TextChanged(object sender, EventArgs e)
        {
            txtVarName.Text = "";
            txtCateg.Text = "";
            Category();
            if (txtVariety.Text.Trim().Length > 1)
            {

                DataTable Dt = obj.getVarName(txtVariety.Text.Trim());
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

        private void txtSupplyModeCode_TextChanged(object sender, EventArgs e)
        {
            txtSupplyModeName.Text = "";
            if (txtSupplyModeCode.Text.Trim().Length > 0)
            {
                txtSupplyModeName.Text = obj.getModeName(txtSupplyModeCode.Text.Trim());
            }
        }

        private void txtVariety_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtUserCodeHelp();
            }
        }
        void txtUserCodeHelp()
        {
            if (txtCateg.Text.Length > 0)
            {
                string Cate = txtCateg.Text.Substring(0, 1);
                string Query = "select cast(vr_code as VARCHAR(10))vr_code,cast(vr_name as VARCHAR(100))vr_name from vib_Variety where vr_catg = '" + Cate + "' order by cast(vr_code as int)";
                if (Cate == "0")
                {
                    Query = "select cast(vr_code as VARCHAR(10))vr_code,cast(vr_name as VARCHAR(100))vr_name from vib_Variety order by cast(vr_code as int)";
                }
                DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table(Query, Constr.constr);
                helpdialog hvr = new helpdialog(dt, txtVariety, 1);
                hvr.ShowDialog();
            }
        }

        private void txtVillageCode_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.F1)
            //{
            //    txtVillageHelp();
            //}
        }
        //void txtVillageHelp()
        //{
        //    DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select  v_code,v_name from vib_village order by v_code", Constr.constr);
        //    helpdialog hvr = new helpdialog(dt, txtVillageCode, 1);
        //    hvr.ShowDialog();
        //}

        private void txtVariety_DoubleClick(object sender, EventArgs e)
        {
            txtUserCodeHelp();
        }

        private void txtSupplyModeCode_DoubleClick(object sender, EventArgs e)
        {
            txtModeCodeHelp();
        }

        private void txtSupplyModeCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtModeCodeHelp();
            }
        }
        void txtModeCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select Md_code,Md_name from vib_modes order by Md_code", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtSupplyModeCode, 0);
            hvr.ShowDialog();
        }
        void Category()
        {
            if (txtVariety.Text.Trim().Length > 0)
            {
                txtCateg.Enabled = false;
            }
            else
            {
                txtCateg.Enabled = true;
            }
        }

    }
}
