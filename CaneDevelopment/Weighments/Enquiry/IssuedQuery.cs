using sql_san;
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class IssuedQuery : SForm
    {
        IssuedQueryData iq = new IssuedQueryData();
        ClActionMenu AMenu = new ClActionMenu();
        public static int CurVal = 0;
        public static int TotalRecord = 0;
        public static int ISModify = 0;
        public static int ISDelete = 0;
        string OldVillage = "";
        string OldGrower = "";
        string OldMode = "";
        string OlsDispatchDate = "";
        public IssuedQuery()
        {
            InitializeComponent();
        }

        private void IssuedQuery_Load(object sender, EventArgs e)
        {
            san_form1.start();
            string MenuItem = "issuedToolStripMenuItem";
            AMenu.getUserAction(MenuItem, Constr.currentuser, out ISModify, out ISDelete);
            if (ISModify != 1 && Constr.currentuser.ToLower().Trim() != "su")
            {
                btnupdate.Enabled = false;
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
        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

            Search();
        }

        private void txtVillageCode_TextChanged(object sender, EventArgs e)
        {           
            if (txtVillageCode.Text=="")
            {
                txtVillageName.Text = "";
                txtGrowerCode.Text = "";
                txtGrowerName.Text = "";
                txtFather.Text = "";
                txtMobile.Text = "";
                txtVillageCode.Focus();
            }
        }

        private void txtGrowerCode_TextChanged(object sender, EventArgs e)
        {
            if (txtGrowerCode.Text=="")
            {
                txtGrowerName.Text = "";
                txtFather.Text = "";
                txtMobile.Text = "";
            }
        }
        DataSet DtData = null;
        public void Search()
        {
            try
            {
                if (btnSearch.Text.ToLower() == "search")
                {
                    this.Cursor = Cursors.WaitCursor;
                    DateTime dtDs = new DateTime();
                    if (txtDispatchDate.Text.Trim().Length > 0)
                    {
                        dtDs = DateTime.ParseExact(txtDispatchDate.Text,"dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime DtID = new DateTime();
                    if (txtIssueDate.Text.Trim().Length > 0)
                    {
                        DtID = DateTime.ParseExact(txtIssueDate.Text, "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DataSet Ds = iq.Getdata(txtPurchyNo.Text.Trim(), txtVillageCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtCentreCode.Text.Trim(), txtCalendar.Text.Trim(), txtPurchyModeCode.Text.Trim(), txtCategory.Text.Trim(), txtFTN.Text.Trim(), txtCOL.Text.Trim(), txtPurchyStatus.Text.Trim(), txtPurchyType.Text.Trim(), txtSrNo.Text.Trim(), txtMobile.Text.Trim(), dtDs, DtID);
                    if (Ds != null && Ds.Tables[0] != null && Ds.Tables[0].Rows.Count > 0)
                    {
                        DtData = Ds;
                        int count = Ds.Tables[0].Rows.Count;
                        TotalRecord = count;
                        CurVal = 1;
                        DisplayRecord(Ds);
                        lblSearch.Text = "Search: " + count;
                        btnSearch.Text = "Refresh";
                        SImg();
                    }
                    else
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("No Data Found");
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
                    btnupdate.Enabled = true;
                    Reset();
                    SImg();

                }
            }

            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message);
            }

        }


        void DisplayRecord(DataSet Ds)
        {
            lblCurrent.Text = "Current: " + CurVal;
            txtPurchyNo.Text = Ds.Tables[0].Rows[CurVal - 1]["is_no"].ToString();
            txtCentreCode.Text = Ds.Tables[0].Rows[CurVal - 1]["is_centre"].ToString();
            txtCOL.Text = Ds.Tables[0].Rows[CurVal - 1]["is_col"].ToString();
            txtVillageCode.Text = Ds.Tables[0].Rows[CurVal - 1]["is_vill"].ToString();
            OldVillage = Ds.Tables[0].Rows[CurVal - 1]["is_vill"].ToString();
            txtVillageName.Text = Ds.Tables[0].Rows[CurVal - 1]["v_name"].ToString();
            txtCalendar.Text = Ds.Tables[0].Rows[CurVal - 1]["is_cal_no"].ToString();
            txtCentreCode.Text = Ds.Tables[0].Rows[CurVal - 1]["is_centre"].ToString();
            txtCentreName.Text = Ds.Tables[0].Rows[CurVal - 1]["c_name"].ToString();
            txtFTN.Text = Ds.Tables[0].Rows[CurVal - 1]["is_ftn"].ToString();
            txtGrowerCode.Text = Ds.Tables[0].Rows[CurVal - 1]["is_grow"].ToString();
            OldGrower = Ds.Tables[0].Rows[CurVal - 1]["is_grow"].ToString();
            txtGrowerName.Text = Ds.Tables[0].Rows[CurVal - 1]["g_name"].ToString();
            string d = Ds.Tables[0].Rows[CurVal - 1]["is_is_dt"].ToString();
            txtIssueDate.Text = d.ToString();
            string d2 = Ds.Tables[0].Rows[CurVal - 1]["is_ds_dt"].ToString();
            txtDispatchDate.Text = d2;
            OlsDispatchDate = Ds.Tables[0].Rows[CurVal - 1]["is_ds_dt"].ToString();
            txtPurchyModeCode.Text = Ds.Tables[0].Rows[CurVal - 1]["is_mode"].ToString();
            OldMode = Ds.Tables[0].Rows[CurVal - 1]["is_mode"].ToString();
            txtPurchyStatus.Text = Ds.Tables[0].Rows[CurVal - 1]["is_status"].ToString();
            txtCategory.Text = Ds.Tables[0].Rows[CurVal - 1]["is_categ"].ToString();
            txtPurchyType.Text = Ds.Tables[0].Rows[CurVal - 1]["is_type"].ToString();
            txtSrNo.Text = Ds.Tables[0].Rows[CurVal - 1]["is_SRNO"].ToString();
            txtPurchyModeName.Text = Ds.Tables[0].Rows[CurVal - 1]["md_name"].ToString();
            txtMobile.Text = Ds.Tables[0].Rows[CurVal - 1]["g_phone"].ToString();
            txtFather.Text = Ds.Tables[0].Rows[CurVal - 1]["g_father"].ToString();
            if (OldVillage!="0" || OldGrower!="0")
            {
                txtVillageCode.Enabled = false;
                txtGrowerCode.Enabled = false;
                txtVillageCode.BackColor = System.Drawing.Color.White;
                txtGrowerCode.BackColor = System.Drawing.Color.White;
                //btnupdate.Enabled = false;
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (DtData != null && DtData.Tables[0].Rows.Count > 0 && TotalRecord > 0)
            {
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
            txtPurchyNo.Text = "";
            txtCentreCode.Text = "";
            txtCOL.Text = "";
            txtVillageCode.Text = "";
            txtVillageName.Text = "";
            txtCalendar.Text = "";
            txtCentreCode.Text = "";
            txtCentreName.Text = "";
            txtFTN.Text = "";
            txtGrowerCode.Text = "";
            txtGrowerName.Text = "";
            txtIssueDate.Text = "";
            txtDispatchDate.Text = "";
            txtPurchyModeCode.Text = "";
            txtPurchyStatus.Text = "";
            txtCategory.Text = "";
            txtPurchyType.Text = "";
            txtSrNo.Text = "";
            txtPurchyModeName.Text = "";
            txtFather.Text = "";
            txtMobile.Text = "";
        }

        private void txtVillageCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtVillHelp();
            }
        }

        private void txtVillageCode_DoubleClick(object sender, EventArgs e)
        {
            txtVillHelp();
        }

        private void txtVillHelp()
        {
            DataTable dtVill = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT V_CODE,V_NAME FROM VIB_VILLAGE ORDER BY V_CODE", Constr.constr);
            helpdialog hvr = new helpdialog(dtVill, txtVillageCode, 1);
            hvr.ShowDialog();
        }
        private void txtGrowerHelp()
        {
            if (txtVillageCode.Text.Length > 0)
            {
                DataTable dtGrow = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT G_CODE,G_NAME,G_FATHER FROM VIB_GROWER WHERE G_VILL='" + txtVillageCode.Text + "' ORDER BY G_CODE", Constr.constr);
                helpdialog hvr = new helpdialog(dtGrow, txtGrowerCode, 1);
                hvr.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please Enter Village Code");
                txtVillageCode.Focus();
            }
        }

        private void txtGrowerCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtGrowerHelp();
            }
        }

        private void txtGrowerCode_DoubleClick(object sender, EventArgs e)
        {
            txtGrowerHelp();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (txtPurchyNo.Text.Length > 0)
            {
                string Status = iq.GetStatus(txtPurchyNo.Text.Trim());
                if (Status!="0")
                {
                    MessageBox.Show("Purchy Status should be 0");
                    return;
                }
                if (OldVillage != txtVillageCode.Text.Trim())
                {
                    if (OldVillage != "0")
                    {
                        MessageBox.Show("Only Free Purchy Village Should be Change");
                        return;
                    }

                    string FLAG = "Village";
                    bool ins = iq.InsertVibLog(txtPurchyNo.Text, "0", "Vib_Issued", FLAG, OldVillage.Trim(), txtVillageCode.Text.Trim());
                }
                if (OldGrower != txtGrowerCode.Text.Trim())
                {
                    if (OldGrower != "0")
                    {
                        MessageBox.Show("Only Free Purchy Grower Should be Change");
                        return;
                    }
                    string FLAG = "Grower";
                    bool ins = iq.InsertVibLog(txtPurchyNo.Text, "0", "Vib_Issued", FLAG, OldGrower.Trim(), txtGrowerCode.Text.Trim());
                }
                if (OldMode != txtPurchyModeCode.Text.Trim())
                {
                    string FLAG = "Mode";
                    bool ins = iq.InsertVibLog(txtPurchyNo.Text, "0", "Vib_Issued", FLAG, OldMode.Trim(), txtPurchyModeCode.Text.Trim());
                }
                if (OlsDispatchDate != txtDispatchDate.Text.Trim())
                {
                    string FLAG = "DispatchDate";
                    bool ins = iq.InsertVibLog(txtPurchyNo.Text, "0", "Vib_Issued", FLAG, OlsDispatchDate.Trim(), txtDispatchDate.Text.Trim());
                }
                bool data = iq.UpdateIssued(txtVillageCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtPurchyNo.Text.Trim(), Convert.ToDateTime(txtDispatchDate.Text.Trim()).ToString("dd-MMM-yyyy"), txtPurchyModeCode.Text.Trim());                               
                if (data == true)
                {                   
                    MessageBox.Show("Updated Successfully");
                    Reset();
                }
            }
        }

        private void txtGrowerCode_Leave(object sender, EventArgs e)
        {
            if (txtGrowerCode.Text.Length > 0)
            {
                DataTable dt = iq.GetGrowerName(txtVillageCode.Text.Trim(), txtGrowerCode.Text.Trim());
                if (dt.Rows.Count != null && dt.Rows.Count > 0)
                {
                    txtGrowerName.Text = dt.Rows[0]["G_Name"].ToString();
                    txtFather.Text = dt.Rows[0]["G_Father"].ToString();
                    txtMobile.Text = dt.Rows[0]["G_Phone"].ToString();
                }
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Grower Not Found");
                    txtGrowerCode.Focus();
                    return;
                }
            }
        }

        private void txtVillageCode_Leave(object sender, EventArgs e)
        {
            if (txtVillageCode.Text.Length > 0)
            {
                txtVillageName.Text = iq.GetVillageName(txtVillageCode.Text.Trim());
                if (txtVillageName.Text == "")
                {
                    MessageBox.Show("Village Not found");
                    txtVillageCode.Focus();
                    return;
                }
            }
        }

        private void txtPurchyModeCode_TextChanged(object sender, EventArgs e)
        {
            if (txtPurchyModeCode.Text.Length>0)
            {
                txtPurchyModeName.Text = iq.getModeName(txtPurchyModeCode.Text.Trim());
                if (txtPurchyModeName.Text=="")
                {
                    MessageBox.Show("Mode not avilable in table");
                    return;
                }
            }
            if (txtPurchyModeCode.Text=="")
            {
                txtPurchyModeName.Text = "";
            }
        }
    }
}
