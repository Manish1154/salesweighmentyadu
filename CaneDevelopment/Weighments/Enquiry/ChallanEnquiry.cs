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
    public partial class ChallanEnquiry : SForm
    {
        ClActionMenu AMenu = new ClActionMenu();
        IssuedQueryData obj = new IssuedQueryData();
        ParamControl pobj = new ParamControl();
        ToolStripMenuItem menuitem;
        public static int ISModify = 0;
        public static int ISDelete = 0;
        public static int CurVal = 0;
        public static int TotalRecord = 0; string Ch = "";
        string OldTruck = "", OldTraspoter = "", OldLoader = "";
        public ChallanEnquiry(ToolStripMenuItem menuitem)
        {
            InitializeComponent();
            this.menuitem = menuitem;
        }

        private void ChallanEnquiry_Load(object sender, EventArgs e)
        {
            san_form1.start();
            //CheckTrans();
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Search();
        }
        DataSet DtData = null;
        //DateTime date = DateTime.Now;
        //string time = DateTime.Parse(date.ToString()).ToString("hh:mm");
        public void Search()
        {
            try
            {
                if (btnSearch.Text.ToLower() == "search")
                {
                    this.Cursor = Cursors.WaitCursor;
                    DateTime CDT = new DateTime();
                    if (txtChallanDate.Text.Trim().Length > 0)
                    {
                        CDT = DateTime.ParseExact(txtChallanDate.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime CADt = new DateTime();
                    if (txtCntArrDT.Text.Trim().Length > 0)
                    {
                        CADt = DateTime.ParseExact(txtCntArrDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime CDDt = new DateTime();
                    if (txtCntDisDT.Text.Trim().Length > 0)
                    {
                        CDDt = DateTime.ParseExact(txtCntDisDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime Tym = new DateTime();
                    if (txtChallanTime.Text.Trim().Length > 0)
                    {
                        Tym = DateTime.ParseExact(txtChallanTime.Text.Trim(), "HHmm", System.Globalization.CultureInfo.InvariantCulture);

                    }
                    DataSet DS = obj.Challan_Data(txtTruckNo.Text.Trim(), txtChallanNo.Text.Trim(), txtChallanStatus.Text.Trim(), txtCentreCode.Text.Trim(), txtCentreClerkCode.Text.Trim(), Tym, txtCntArrTT.Text.Trim(), txtCntDisTime.Text.Trim(), txtNilTrip.Text.Trim(), txtBalancQty.Text.Trim(), txtTransCode.Text.Trim(), txtLoaderCode.Text.Trim(), CDT, CADt, CDDt);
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
                        //CheckTrans();
                        DisbleControl();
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
                    txtTruckNo.Focus();
                    SImg();
                    //CheckTrans();
                }
            }
            catch (Exception Ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(Ex.Message);
            }
        }
        public void Reset()
        {

            txtTruckNo.Text = "";
            txtChallanNo.Text = "";
            txtChallanStatus.Text = "";
            txtCentreCode.Text = "";
            txtCentreName.Text = "";
            txtCentreClerkCode.Text = "";
            txtCentreClerkName.Text = "";
            txtChallanDate.Text = "";
            txtChallanTime.Text = "";
            txtCntArrDT.Text = "";
            txtCntArrTT.Text = "";
            txtCntDisDT.Text = "";
            txtCntDisTime.Text = "";
            txtNilTrip.Text = "";
            txtBalancQty.Text = "";
            txtTransCode.Text = "";
            txtTransName.Text = "";
            txtLoaderCode.Text = "";
            txtLoaderName.Text = "";
            Ch = "";
            EnableControl();

        }
        void DisbleControl()
        {           
            txtChallanNo.Enabled = false;
            txtChallanStatus.Enabled = false;
            txtCentreCode.Enabled = false;
            txtCentreName.Enabled = false;
            txtCentreClerkCode.Enabled = false;
            txtCentreClerkName.Enabled = false;
            txtChallanDate.Enabled = false;
            txtChallanTime.Enabled = false;
            txtCntArrDT.Enabled = false;
            txtCntArrTT.Enabled = false;
            txtCntDisDT.Enabled = false;
            txtCntDisTime.Enabled = false;
            txtNilTrip.Enabled = false;
            txtBalancQty.Enabled = false;
            txtTransName.Enabled = false;
            txtLoaderName.Enabled = false;
        }
        void EnableControl()
        {
          
            txtChallanNo.Enabled = true;
            txtChallanStatus.Enabled = true;
            txtCentreCode.Enabled = true;
            txtCentreName.Enabled = true;
            txtCentreClerkCode.Enabled = true;
            txtCentreClerkName.Enabled = true;
            txtChallanDate.Enabled = true;
            txtChallanTime.Enabled = true;
            txtCntArrDT.Enabled = true;
            txtCntArrTT.Enabled = true;
            txtCntDisDT.Enabled = true;
            txtCntDisTime.Enabled = true;
            txtNilTrip.Enabled = true;
            txtBalancQty.Enabled = true;
            txtTransName.Enabled = true;
            txtLoaderName.Enabled = true;
        }




        public void DisplayRecord(DataSet Ds)
        {
            lblCurrent.Text = "Current: " + CurVal;
            this.Cursor = Cursors.Default;
            txtTruckNo.Text = Ds.Tables[0].Rows[CurVal - 1]["cch_TRUCK_No"].ToString();
            txtChallanNo.Text = Ds.Tables[0].Rows[CurVal - 1]["CCH_CHALLAN_NO"].ToString();
            Ch = txtChallanNo.Text;
            txtChallanStatus.Text = Ds.Tables[0].Rows[CurVal - 1]["CCH_WEIGHT_FLAG"].ToString();
            txtCentreCode.Text = Ds.Tables[0].Rows[CurVal - 1]["CCH_CENTRE"].ToString();
            txtCentreName.Text = Ds.Tables[0].Rows[CurVal - 1]["C_NAME"].ToString();
            txtCentreClerkCode.Text = Ds.Tables[0].Rows[CurVal - 1]["CCH_CLERK"].ToString();
            txtCentreClerkName.Text = Ds.Tables[0].Rows[CurVal - 1]["cl_name"].ToString();
            string Cdate = Ds.Tables[0].Rows[CurVal - 1]["CCH_DATE"].ToString();
            txtChallanDate.Text = Cdate.ToString();
            string val = Ds.Tables[0].Rows[CurVal - 1]["CCH_SYS_DATE"].ToString();

            txtChallanTime.Text = val;
            string ADt = Ds.Tables[0].Rows[CurVal - 1]["CCH_CNT_ARR_DT"].ToString();
            txtCntArrDT.Text = ADt.ToString();
            txtCntArrTT.Text = Ds.Tables[0].Rows[CurVal - 1]["CCH_CNT_ARR_TM"].ToString();
            string DDt = Ds.Tables[0].Rows[CurVal - 1]["CCH_CNT_DEP_DT"].ToString();
            txtCntDisDT.Text = DDt.ToString();
            txtCntDisTime.Text = Ds.Tables[0].Rows[CurVal - 1]["CCH_CNT_DEP_TM"].ToString();
            txtNilTrip.Text = Ds.Tables[0].Rows[CurVal - 1]["CCH_NILL_TRIP"].ToString();
            txtBalancQty.Text = Ds.Tables[0].Rows[CurVal - 1]["CCH_BALANCE_QTY"].ToString();
            txtTransCode.Text = Ds.Tables[0].Rows[CurVal - 1]["CCH_TRANSPORTER_CODE"].ToString();
            txtTransName.Text = Ds.Tables[0].Rows[CurVal - 1]["TP_NAME"].ToString();
            txtLoaderCode.Text = Ds.Tables[0].Rows[CurVal - 1]["CCH_LOADER_CODE"].ToString();
            txtLoaderName.Text = Ds.Tables[0].Rows[CurVal - 1]["LD_NAME"].ToString();
            OldTruck = txtTruckNo.Text.Trim();
            OldTraspoter = txtTransCode.Text.Trim();
            OldLoader = txtLoaderCode.Text.Trim();


        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (DtData != null && DtData.Tables[0].Rows.Count > 0 && TotalRecord > 0)
            {
                this.Cursor = Cursors.Default;
                Ch = "";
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
                this.Cursor = Cursors.Default;
                Ch = "";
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
        void txtTruckHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select TR_No from vib_trucks", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtTruckNo, 0);
            hvr.ShowDialog();
        }
        private void txtTruckNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtTruckHelp();
            }
        }

        private void txtTruckNo_DoubleClick(object sender, EventArgs e)
        {
            txtTruckHelp();
        }

        private void txtTruckNo_TextChanged(object sender, EventArgs e)
        {
            //CheckTrans();
            txtTransCode.Text = "";
            txtTransCode.Text = obj.TrCode(txtTruckNo.Text.Trim());
        }

        private void txtTransCode_TextChanged(object sender, EventArgs e)
        {
            txtTransName.Text = obj.TransName(txtTransCode.Text.Trim());
        }
        void txtLoaderHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select ld_code,ld_name from VIB_LOADER", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtLoaderCode, 1);
            hvr.ShowDialog();
        }
        private void txtLoaderCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtLoaderHelp();
            }
        }

        private void txtLoaderCode_DoubleClick(object sender, EventArgs e)
        {
            txtLoaderHelp();
        }

        private void txtLoaderCode_TextChanged(object sender, EventArgs e)
        {
            txtLoaderName.Text = obj.Loader(txtLoaderCode.Text.Trim());
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (Ch != "")
                {
                    var confirmResult = MessageBox.Show("Do you want to Upadte data??",
                                             "Confirm Update!!", MessageBoxButtons.YesNo);
                    if (confirmResult == DialogResult.Yes)
                    {
                        string UpdateQuery = "";
                        if (OldTruck.Trim() != txtTruckNo.Text.Trim())
                        {
                            UpdateQuery += " CCH_TRUCK_NO='" + txtTruckNo.Text.Trim() + "',";
                            pobj.InsertVibLog(Ch, " ", "VIB_CNT_CHALLAN_HHT", "CCH_TRUCK_NO", OldTruck.Trim(), txtTruckNo.Text.Trim());
                        }
                        if (OldTraspoter.Trim() != txtTransCode.Text.Trim())
                        {
                            UpdateQuery += " CCH_TRANSPORTER_CODE='" + txtTransCode.Text.Trim() + "',";
                            pobj.InsertVibLog(Ch, " ", "VIB_CNT_CHALLAN_HHT", "CCH_TRANSPORTER_CODE", OldTraspoter.Trim(), txtTransCode.Text.Trim());
                        }
                        if (OldLoader.Trim() != txtLoaderCode.Text.Trim())
                        {
                            UpdateQuery += " CCH_LOADER_CODE='" + txtLoaderCode.Text.Trim() + "',";
                            pobj.InsertVibLog(Ch, " ", "VIB_CNT_CHALLAN_HHT", "CCH_LOADER_CODE", OldLoader.Trim(), txtLoaderCode.Text.Trim());
                        }
                        if (UpdateQuery.Length == 0)
                        {
                            MessageBox.Show("Nothing For Update", "Information");
                            return;
                        }
                        UpdateQuery = UpdateQuery.Substring(0, UpdateQuery.Length - 1);
                        bool upd = obj.Update_Challan( Ch, UpdateQuery);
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
        //void CheckTrans()
        //{
        //    if (txtTruckNo.Text.Trim().Length > 0)
        //    {
        //        txtTransCode.Enabled = false;
        //    }
        //    else
        //    {
        //        txtTransCode.Enabled = true;
        //    }
        //}
    }
}
