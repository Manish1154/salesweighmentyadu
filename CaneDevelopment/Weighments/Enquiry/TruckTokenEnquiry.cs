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
    public partial class TruckTokenEnquiry : SForm
    {
        IssuedQueryData obj = new IssuedQueryData();
        ClActionMenu AMenu = new ClActionMenu();
        ParamControl pobj = new ParamControl();
        public static int CurVal = 0;
        public static int TotalRecord = 0;

        ToolStripMenuItem menuitem;
        public static int ISModify = 0;
        public static int ISDelete = 0;
        string OldTruck = "", OldTranspoter = "", OldCateg = "";


        string TKn = "";
        public TruckTokenEnquiry(ToolStripMenuItem menuitem)
        {
            InitializeComponent();
            this.menuitem = menuitem;
        }

        private void TruckTokenEnquiry_Load(object sender, EventArgs e)
        {
            if (menuitem != null)
            {
                string MenuItem = menuitem.Name;
                AMenu.getUserAction(MenuItem, Constr.currentuser, out ISModify, out ISDelete);
                if (ISModify != 1 && Constr.currentuser.ToLower().Trim() != "su")
                {
                    btnUpdate.Enabled = false;
                }
            }
            san_form1.start();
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
                    DateTime TokenDate = new DateTime();
                    if (txtTokenDate.Text.Trim().Length > 0)
                    {
                        TokenDate = DateTime.ParseExact(txtTokenDate.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime ArrDate = new DateTime();
                    if (txtArrDate.Text.Trim().Length > 0)
                    {
                        ArrDate = DateTime.ParseExact(txtArrDate.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime DepDate = new DateTime();
                    if (txtDepDate.Text.Trim().Length > 0)
                    {
                        DepDate = DateTime.ParseExact(txtDepDate.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DataSet DS = obj.Truck_Data(txtTokenNo.Text.Trim(), txtCentreCode.Text.Trim(), txtTokenTime.Text, txtNill.Text, txtTruckNo.Text, txtChallan.Text, txtCentreBal.Text, txtTransCode.Text, txtCentreClerkCode.Text, txtTokenClerk.Text, txtCateg.Text.Trim(), txtCardNo.Text.Trim(), txtChallanQty.Text.Trim(), TokenDate, ArrDate, DepDate);
                    if (DS != null && DS.Tables[0] != null && DS.Tables[0].Rows.Count > 0)
                    {
                        DtData = DS;
                        int count = DS.Tables[0].Rows.Count;
                        TotalRecord = count;
                        CurVal = 1;
                        DisplayRecord(DS);
                        lblSearch.Text = "Search: " + count;
                        DisableControl();
                        btnSearch.Text = "Refresh";
                        SImg();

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
            string d = Ds.Tables[0].Rows[CurVal - 1]["tt_Date"].ToString();
            txtTokenDate.Text = d.ToString();
            txtTokenNo.Text = Ds.Tables[0].Rows[CurVal - 1]["tt_no"].ToString();
            TKn = txtTokenNo.Text;
            txtTruckNo.Text = Ds.Tables[0].Rows[CurVal - 1]["tt_truck"].ToString();
            txtTokenTime.Text = Ds.Tables[0].Rows[CurVal - 1]["TT_Time"].ToString();
            txtCentreCode.Text = Ds.Tables[0].Rows[CurVal - 1]["tt_cnt"].ToString();
            txtCentreName.Text = Ds.Tables[0].Rows[CurVal - 1]["c_name"].ToString();
            txtChallan.Text = Ds.Tables[0].Rows[CurVal - 1]["TT_CHLN"].ToString();
            txtNill.Text = Ds.Tables[0].Rows[CurVal - 1]["TT_NILL"].ToString();
            string Idate = Ds.Tables[0].Rows[CurVal - 1]["tt_A_CDT"].ToString();
            txtArrDate.Text = Idate.ToString();
            string date = Ds.Tables[0].Rows[CurVal - 1]["TT_D_CDT"].ToString();
            txtDepDate.Text = date.ToString();
            txtArrTime.Text = Ds.Tables[0].Rows[CurVal - 1]["tt_A_CNT"].ToString();
            txtDepTime.Text = Ds.Tables[0].Rows[CurVal - 1]["TT_D_CNT"].ToString();
            txtCentreBal.Text = Ds.Tables[0].Rows[CurVal - 1]["TT_99BAL"].ToString();
            txtTokenClerk.Text = Ds.Tables[0].Rows[CurVal - 1]["TT_Oper"].ToString();
            txtTransCode.Text = Ds.Tables[0].Rows[CurVal - 1]["tt_tp_cd"].ToString();
            txtTransName.Text = Ds.Tables[0].Rows[CurVal - 1]["TP_Name"].ToString();
            txtCentreClerkCode.Text = Ds.Tables[0].Rows[CurVal - 1]["tt_cclerk"].ToString();
            txtCentreClerkName.Text = Ds.Tables[0].Rows[CurVal - 1]["CL_NAME"].ToString();
            txtChallanQty.Text = Ds.Tables[0].Rows[CurVal - 1]["TT_C_Wt"].ToString();
            txtCardNo.Text = Ds.Tables[0].Rows[CurVal - 1]["tt_card_NO"].ToString();
            txtCateg.Text = Ds.Tables[0].Rows[CurVal - 1]["tt_CaTEG"].ToString();

            OldTruck = txtTruckNo.Text.Trim();
            OldTranspoter = txtTransCode.Text.Trim();
            OldCateg = txtCateg.Text.Trim();



        }
        void Reset()
        {
            txtArrDate.Text = "";
            txtArrTime.Text = "";
            txtCentreBal.Text = "";
            txtCentreClerkCode.Text = "";
            txtCentreClerkName.Text = "";
            txtCentreCode.Text = "";
            txtCentreName.Text = "";
            txtChallan.Text = "";
            txtChallanQty.Text = "";
            txtDepDate.Text = "";
            txtDepTime.Text = "";
            txtNill.Text = "";
            txtTokenClerk.Text = "";
            txtTokenDate.Text = "";
            txtTokenNo.Text = "";
            txtTokenTime.Text = "";
            txtTransCode.Text = "";
            txtTransName.Text = "";
            txtTruckNo.Text = "";
            txtCardNo.Text = "";
            txtCateg.Text = "";
            TKn = "";
            OldTruck = ""; OldTranspoter = ""; OldCateg = "";
            EnableControl();
        }

        private void EnableControl()
        {
            txtArrDate.Enabled = true;
            txtArrTime.Enabled = true;
            txtCentreBal.Enabled = true;
            txtCentreClerkCode.Enabled = true;
            txtCentreCode.Enabled = true;
            txtChallan.Enabled = true;
            txtChallanQty.Enabled = true;
            txtDepDate.Enabled = true;
            txtDepTime.Enabled = true;
            txtNill.Enabled = true;
            txtTokenClerk.Enabled = true;
            txtTokenDate.Enabled = true;
            txtTokenNo.Enabled = true;
            txtTokenTime.Enabled = true;
            txtCardNo.Enabled = true;
        }

        private void DisableControl()
        {
            txtArrDate.Enabled = false;
            txtArrTime.Enabled = false;
            txtCentreBal.Enabled = false;
            txtCentreClerkCode.Enabled = false;
            txtCentreCode.Enabled = false;
            txtChallan.Enabled = false;
            txtChallanQty.Enabled = false;
            txtDepDate.Enabled = false;
            txtDepTime.Enabled = false;
            txtNill.Enabled = false;
            txtTokenClerk.Enabled = false;
            txtTokenDate.Enabled = false;
            txtTokenNo.Enabled = false;
            txtTokenTime.Enabled = false;
            txtCardNo.Enabled = false;
        }
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (DtData != null && DtData.Tables[0].Rows.Count > 0 && TotalRecord > 0)
            {
                TKn = "";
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
                TKn = "";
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

        private void gBoxGatePass_Enter(object sender, EventArgs e)
        {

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
            try
            {
                if (TKn != "")
                {
                    var confirmResult = MessageBox.Show("Do you want to Upadte data??",
                                             "Confirm Update!!", MessageBoxButtons.YesNo);
                    if (confirmResult == DialogResult.Yes)
                    {
                        string UpdateQuery = "";
                        if (OldTruck.Trim() != txtTruckNo.Text.Trim())
                        {
                            UpdateQuery += " TT_TRUCK='" + txtTruckNo.Text.Trim() + "',";
                            pobj.InsertVibLog(TKn.ToString(),txtChallan.Text.Trim(), "VIB_T_TOKEN", "TT_TRUCK", OldTruck.Trim(), txtTruckNo.Text.Trim());
                        }
                        if (OldTranspoter.Trim() != txtTransCode.Text.Trim())
                        {
                            UpdateQuery += " TT_TP_CD='" + txtTransCode.Text.Trim() + "',";
                            pobj.InsertVibLog(TKn.ToString(), txtChallan.Text.Trim(), "VIB_T_TOKEN", "TT_TP_CD", OldTranspoter.Trim(), txtTransCode.Text.Trim());
                        }
                        if (OldCateg.Trim() != txtCateg.Text.Trim())
                        {
                            UpdateQuery += " TT_CATEG='" + txtCateg.Text.Trim() + "',";
                            pobj.InsertVibLog(TKn.ToString(), txtChallan.Text.Trim(), "VIB_T_TOKEN", "TT_CATEG", OldCateg.Trim(), txtCateg.Text.Trim());
                        }
                        if (UpdateQuery.Length == 0)
                        {
                            MessageBox.Show("Nothing For Update", "Information");
                            return;
                        }
                        UpdateQuery = UpdateQuery.Substring(0, UpdateQuery.Length - 1);
                        bool upd = obj.Update_CentreToken(TKn, UpdateQuery);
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
        private void txtTruckNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtUserCodeHelp();
            }

        }

        private void txtTruckNo_DoubleClick(object sender, EventArgs e)
        {
            txtUserCodeHelp();
        }
        void txtUserCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select TR_No from vib_trucks", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtTruckNo, 0);
            hvr.ShowDialog();
        }

        private void txtTruckNo_TextChanged(object sender, EventArgs e)
        {
            //txtTransCode.Text = "";
            //txtTransName.Text = "";
            //if (txtTruckNo.Text.Trim().Length > 0)
            //{

            //    DataTable dt = obj.TransName(txtTruckNo.Text.Trim());
            //    if (dt.Rows.Count > 0)
            //    {

            //        txtTransName.Text = dt.Rows[0]["TP_NAME"].ToString();
            //        txtTransCode.Text = dt.Rows[0]["tr_tp_cd"].ToString();
            //    }
            //}

        }

        private void txtTransCode_DoubleClick(object sender, EventArgs e)
        {
            txtTransporterCodeHelp();
        }

        private void txtTransCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtTransporterCodeHelp();
            }
        }

        private void txtTransCode_TextChanged(object sender, EventArgs e)
        {
            txtTransName.Text = VibrantLib.Classes.oracle.OracleDb.get_String("select tp_name from VIB_TRANS where tp_code='" + txtTransCode.Text.Trim() + "'", Constr.constr); ;
        }

        private void txtTransCode_Leave(object sender, EventArgs e)
        {
            //if (txtTransCode.Text.Trim().Length > 0)
            //{
                
            //}
        }

        void txtTransporterCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select tp_code,tp_name from VIB_TRANS", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtTransCode, 1);
            hvr.ShowDialog();
        }

        private void txtTruckNo_Leave(object sender, EventArgs e)
        {
            txtTransCode.Text = "";
            txtTransName.Text = "";
            if (txtTruckNo.Text.Trim().Length > 0)
            {

                DataTable dt = obj.Transporter(txtTruckNo.Text.Trim());
                if (dt.Rows.Count > 0)
                {

                    txtTransName.Text = dt.Rows[0]["TP_NAME"].ToString();
                    txtTransCode.Text = dt.Rows[0]["TP_CODE"].ToString();
                }
            }
        }
    }
}
