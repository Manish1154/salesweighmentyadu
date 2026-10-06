using sql_san;
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.utility;

namespace CaneDevelopment.Weighments.Enquiry
{
    public partial class TruckdatEnq : SForm
    {

        IssuedQueryData obj = new IssuedQueryData();
        ClActionMenu AMenu = new ClActionMenu();
        ParamControl pobj = new ParamControl();
        public static int CurVal = 0;
        public static int TotalRecord = 0;
        string OldCateg = "", OldMode = "", OldTruck = "", OldTransCode = "", OldLoaderCode = "", OldCntArr = "", OldCntDes = "", OldCntDesTime = "", OldCntArrTime = "", OldCntMillArr = "", OldCntMillArrTime = "", OldGrossDt = "", OldGrossTime = "", OldTareDt = "", OldTareTime = "";
        decimal OldGrossWt = 0, OldTarewt = 0, OldJoonaWt = 0;
        ToolStripMenuItem menuitem;
        public static int ISModify = 0;
        public static int ISDelete = 0;
        string Ch = ""; string Get = ""; DateTime Gdt = DateTime.Now; DateTime Tdt = DateTime.Now;
        DateTime Mdt = DateTime.Now; DateTime Cad = DateTime.Now; DateTime Cdd = DateTime.Now;
        public TruckdatEnq(ToolStripMenuItem menuitem)
        {
            InitializeComponent();
            this.menuitem = menuitem;

        }

        private void TruckdatEnq_Load(object sender, EventArgs e)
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
        void DisableControl()
        {
            txtChallan.Enabled = false;
            txtGatePas.Enabled = false;
            txtCentreCode.Enabled = false;
            txtShift.Enabled = false;
            txtCntBalanc.Enabled = false;
            txtCardNo.Enabled = false;
            txtChlanQty.Enabled = false;
            txtFinalWt.Enabled = false;
        }
        private void EnableControl()
        {
            txtChallan.Enabled = true;
            txtGatePas.Enabled = true;
            txtCentreCode.Enabled = true;
            txtShift.Enabled = true;
            txtCntBalanc.Enabled = true;
            txtCardNo.Enabled = true;
            txtChlanQty.Enabled = true;
            txtFinalWt.Enabled = true;
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            Search();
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
        private void lblPurchyMode_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        DataSet DtData = null;
        public void Search()
        {
            try
            {
                if (btnSearch.Text.ToLower() == "search")
                {

                    this.Cursor = Cursors.WaitCursor;
                    DateTime CADate = new DateTime();
                    if (txtCntArrDT.Text.Trim().Length > 0)
                    {
                        CADate = DateTime.ParseExact(txtCntArrDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime CNDT = new DateTime();
                    if (txtCntDesDT.Text.Trim().Length > 0)
                    {
                        CNDT = DateTime.ParseExact(txtCntDesDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime MLDT = new DateTime();
                    if (txtMillArrdt.Text.Trim().Length > 0)
                    {
                        MLDT = DateTime.ParseExact(txtMillArrdt.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime GDT = new DateTime();
                    if (txtGrossDT.Text.Trim().Length > 0)
                    {
                        GDT = DateTime.ParseExact(txtGrossDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime TDT = new DateTime();
                    if (txtTareDT.Text.Trim().Length > 0)
                    {
                        TDT = DateTime.ParseExact(txtTareDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DataSet DS = obj.TruckEnq(txtChallan.Text.Trim(), txtGatePas.Text.Trim(), txtTruckNo.Text.Trim(), txtCentreCode.Text.Trim(), txtMode.Text.Trim(), txtLoaderCode.Text.Trim(), txtShift.Text.Trim(), txtCntArrTT.Text.Trim(), txtCntDisTime.Text.Trim(), txtMillArrTim.Text.Trim(), txtCntBalanc.Text.Trim(), txtTransCode.Text.Trim(), txtGrossWt.Text.Trim(), txtTareWt.Text.Trim(), txtJoonaWt.Text.Trim(), txtFinalWt.Text.Trim(), txtChlanQty.Text.Trim(), CADate, CNDT, MLDT, GDT, TDT, txtCardNo.Text.Trim(), txtCateg.Text.Trim());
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
            this.Cursor = Cursors.Default;
            lblCurrent.Text = "Current: " + CurVal;
            txtChallan.Text = Ds.Tables[0].Rows[CurVal - 1]["T_CHALLAN"].ToString();
            Ch = txtChallan.Text;
            txtGatePas.Text = Ds.Tables[0].Rows[CurVal - 1]["T_GETPASS"].ToString();
            Get = txtGatePas.Text;

            if (Ds.Tables[0].Rows[CurVal - 1]["T_STR1"].ToString().Trim().Length > 0)
            {
                string WtString = EncryptData.Decrypt(Ds.Tables[0].Rows[CurVal - 1]["T_STR1"].ToString(), "we2020pi", "we2020sk");
                lblEncrptedGross.Text = WtString;
            }
            if (Ds.Tables[0].Rows[CurVal - 1]["T_STR2"].ToString().Trim().Length > 0)
            {
                string WtString = EncryptData.Decrypt(Ds.Tables[0].Rows[CurVal - 1]["T_STR2"].ToString(), "we2020pi", "we2020sk");
                lblEncrptedTare.Text = WtString;
            }
            txtTruckNo.Text = Ds.Tables[0].Rows[CurVal - 1]["T_TRUCK"].ToString();
            txtCentreCode.Text = Ds.Tables[0].Rows[CurVal - 1]["T_CENTRE"].ToString();
            txtCentreName.Text = Ds.Tables[0].Rows[CurVal - 1]["c_name"].ToString();
            txtTransCode.Text = Ds.Tables[0].Rows[CurVal - 1]["T_TP_CD"].ToString();
            txtTransName.Text = Ds.Tables[0].Rows[CurVal - 1]["TP_NAME"].ToString();
            txtMode.Text = Ds.Tables[0].Rows[CurVal - 1]["T_MODE"].ToString();
            txtLoaderCode.Text = Ds.Tables[0].Rows[CurVal - 1]["T_LD_CD"].ToString();
            txtLoaderName.Text = Ds.Tables[0].Rows[CurVal - 1]["LD_NAME"].ToString();
            txtShift.Text = Ds.Tables[0].Rows[CurVal - 1]["T_SHIFT"].ToString();
            string TAD = Ds.Tables[0].Rows[CurVal - 1]["T_A_CNDT"].ToString();
            txtCntArrDT.Text = TAD.ToString();
            txtCntArrTT.Text = Ds.Tables[0].Rows[CurVal - 1]["T_A_CNT"].ToString();
            string TDD = Ds.Tables[0].Rows[CurVal - 1]["T_D_CNDT"].ToString();
            txtCntDesDT.Text = TDD.ToString();
            txtCntDisTime.Text = Ds.Tables[0].Rows[CurVal - 1]["T_D_CNT"].ToString();
            string MD = Ds.Tables[0].Rows[CurVal - 1]["T_A_MILLDT"].ToString();
            txtMillArrdt.Text = MD.ToString();
            txtMillArrTim.Text = Ds.Tables[0].Rows[CurVal - 1]["T_A_MILL"].ToString();
            txtGrossWt.Text = Ds.Tables[0].Rows[CurVal - 1]["T_GROSS"].ToString();
            txtTareWt.Text = Ds.Tables[0].Rows[CurVal - 1]["T_TARE"].ToString();
            txtJoonaWt.Text = Ds.Tables[0].Rows[CurVal - 1]["T_JOONA"].ToString();
            txtCntBalanc.Text = Ds.Tables[0].Rows[CurVal - 1]["t_99BAL"].ToString();
            string GD = Ds.Tables[0].Rows[CurVal - 1]["T_GR_DATE_TIME"].ToString();
            txtGrossDT.Text = GD.ToString();
            string TD = Ds.Tables[0].Rows[CurVal - 1]["T_TR_DATE_TIME"].ToString();
            txtTareDT.Text = TD.ToString();
            txtChlanQty.Text = Ds.Tables[0].Rows[CurVal - 1]["t_ch_qt"].ToString();
            txtGrossTim.Text = Ds.Tables[0].Rows[CurVal - 1]["t_g_wmnt"].ToString();
            txtTareTim.Text = Ds.Tables[0].Rows[CurVal - 1]["t_time"].ToString();
            txtFinalWt.Text = Ds.Tables[0].Rows[CurVal - 1]["Finalwt"].ToString();
            txtCardNo.Text = Ds.Tables[0].Rows[CurVal - 1]["t_card_no"].ToString();
            txtCateg.Text = Ds.Tables[0].Rows[CurVal - 1]["t_categ"].ToString();
            OldMode = txtMode.Text.Trim();
            OldTruck = txtTruckNo.Text.Trim();
            OldTransCode = txtTransCode.Text.Trim();
            OldLoaderCode = txtLoaderCode.Text.Trim();
            OldCntArr = txtCntArrDT.Text.Trim();
            OldCntArrTime = txtCntArrTT.Text.Trim();
            OldCntDes = txtCntDesDT.Text.Trim();
            OldCntDesTime = txtCntDisTime.Text.Trim();
            OldCntMillArr = txtMillArrdt.Text.Trim();
            OldCntMillArrTime = txtMillArrTim.Text.Trim();
            OldGrossDt = txtGrossDT.Text.Trim();
            OldGrossTime = txtGrossTim.Text.Trim();
            OldTareDt = txtTareDT.Text.Trim();
            OldTareTime = txtTareTim.Text.Trim();
            OldCateg = txtCateg.Text.Trim();
            decimal.TryParse(txtGrossWt.Text.Trim(), out OldGrossWt);
            decimal.TryParse(txtTareWt.Text.Trim(), out OldTarewt);
            decimal.TryParse(txtJoonaWt.Text.Trim(), out OldJoonaWt);
        }

        private void Finalwt()
        {
            double GrossWt; double TareWt; double JoonaWt; double FinalWt;
            double.TryParse(txtGrossWt.Text.Trim(), out GrossWt);
            double.TryParse(txtTareWt.Text.Trim(), out TareWt);
            double.TryParse(txtJoonaWt.Text.Trim(), out JoonaWt);
            FinalWt = GrossWt - TareWt - JoonaWt;
            txtFinalWt.Text = FinalWt.ToString("0.00");
        }
        private void txtGrossWt_TextChanged(object sender, EventArgs e)
        {
            Finalwt();
        }

        private void txtTareWt_TextChanged(object sender, EventArgs e)
        {
            Finalwt();
        }

        private void txtJoonaWt_TextChanged(object sender, EventArgs e)
        {
            Finalwt();
        }

        public void Reset()
        {

            txtCateg.Text = "";
            txtCardNo.Text = "";
            txtChallan.Text = "";
            txtCentreCode.Text = "";
            txtCentreName.Text = "";
            txtChlanQty.Text = "";
            txtCntArrDT.Text = "";
            txtCntArrTT.Text = "";
            txtCntBalanc.Text = "";
            txtCntDesDT.Text = "";
            txtCntDisTime.Text = "";
            txtFinalWt.Text = "";
            txtGatePas.Text = "";
            txtGrossDT.Text = "";
            txtGrossTim.Text = "";
            txtGrossWt.Text = "";
            txtJoonaWt.Text = "";
            txtLoaderCode.Text = "";
            txtLoaderName.Text = "";
            txtMillArrdt.Text = "";
            txtMillArrTim.Text = "";
            txtMode.Text = "";
            txtShift.Text = "";
            txtTareDT.Text = "";
            txtTareTim.Text = "";
            txtTareWt.Text = "";
            txtTransCode.Text = "";
            txtTransName.Text = "";
            txtTruckNo.Text = "";
            Ch = ""; Get = "";
            EnableControl();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (DtData != null && DtData.Tables[0].Rows.Count > 0 && TotalRecord > 0)
            {
                this.Cursor = Cursors.Default;
                Ch = ""; Get = "";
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
                Ch = ""; Get = "";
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

        private void label8_Click(object sender, EventArgs e)
        {

        }
        private bool Isvalidate()
        {
            if (OldMode.Trim() != txtMode.Text.Trim())
            {
                String dt = obj.CheckMode(txtMode.Text.Trim());
                if (dt.Trim().Length <= 0)
                {
                    MessageBox.Show("Invalid Mode");
                    txtMode.Text = "";
                    txtMode.Focus();
                    return false;
                }
            }
            if (OldTruck.Trim() != txtTruckNo.Text.Trim())
            {
                String dt = obj.CheckTruck(txtTruckNo.Text.Trim());
                if (dt.Trim().Length <= 0)
                {
                    MessageBox.Show("Invalid TruckNo ");
                    txtTruckNo.Text = "";
                    txtTruckNo.Focus();
                    return false;
                }
            }
            if (OldTransCode.Trim() != txtTransCode.Text.Trim())
            {
                String dt = obj.CheckTransporter(txtTransCode.Text.Trim());
                if (dt.Trim().Length > 0)
                {
                    MessageBox.Show("Invalid Transporter");
                    txtTransCode.Text = "";
                    txtTransCode.Focus();
                    return false;
                }
            }
            if (OldLoaderCode.Trim() != txtLoaderCode.Text.Trim())
            {
                String dt = obj.CheckLoader(txtLoaderCode.Text.Trim());
                if (dt.Trim().Length > 0)
                {
                    MessageBox.Show("Invalid Loade");
                    txtLoaderCode.Text = "";
                    txtLoaderCode.Focus();
                    return false;
                }
            }
            decimal GrossWt = 0;
            decimal.TryParse(txtGrossWt.Text.Trim(), out GrossWt);
            if (OldGrossWt != GrossWt)
            {
                if (GrossWt > 999)
                {
                    MessageBox.Show("Gross Weight Should Be less than 999");
                    txtGrossWt.Text = "";
                    txtGrossWt.Focus();
                    return false;
                }
            }
            decimal TareWt = 0;
            decimal.TryParse(txtTareWt.Text.Trim(), out TareWt);
            if (OldTarewt != TareWt)
            {
                if (TareWt > 999)
                {
                    MessageBox.Show("Tare Weight Should Be less than 999");
                    txtTareWt.Text = "";
                    txtTareWt.Focus();
                    return false;
                }
            }
            decimal JoonaWt = 0;
            decimal.TryParse(txtJoonaWt.Text.Trim(), out JoonaWt);
            if (OldJoonaWt != JoonaWt)
            {
                if (JoonaWt > 999)
                {
                    MessageBox.Show("Invalid Joona Weight");
                    txtJoonaWt.Text = "";
                    txtJoonaWt.Focus();
                    return false;
                }
            }
            if (OldCateg.Trim() != txtCateg.Text.Trim())
            {
                int Category;
                int.TryParse(txtCateg.Text.Trim(), out Category);
                if (Category != 10 || Category != 20 || Category != 30)
                {
                    MessageBox.Show("CategoryCode Should be 10 , 20 or 30 ");
                    txtCateg.Text = "";
                    txtCateg.Focus();
                    return false;
                }
            }
            if (OldCntArr.Trim() != txtCntArrDT.Text.Trim())
            {
                try
                {
                    DateTime dt = DateTime.ParseExact(txtCntArrDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Invalid Format");
                    txtCntArrDT.Text = "";
                    txtCntArrDT.Focus();
                    return false;
                }

            }
            if (OldCntArrTime.Trim() != txtCntArrTT.Text.Trim())
            {
                int CntArrT;
                int.TryParse(txtCntArrTT.Text.Trim(), out CntArrT);
                if (CntArrT > 2359)
                {
                    MessageBox.Show("Time Should be Less Than 2359");
                    txtCntArrTT.Text = "";
                    txtCntArrTT.Focus();
                    return false;
                }
            }
            if (OldCntDes.Trim() != txtCntDesDT.Text.Trim())
            {
                try
                {
                    DateTime dt = DateTime.ParseExact(txtCntDesDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Invalid Format");
                    txtCntDesDT.Text = "";
                    txtCntDesDT.Focus();
                    return false;
                }
            }
            if (OldCntDesTime.Trim() != txtCntDisTime.Text.Trim())
            {
                int CntDisTime;
                int.TryParse(txtCntDisTime.Text.Trim(), out CntDisTime);
                if (CntDisTime > 2359)
                {
                    MessageBox.Show("Time Should be Less Than 2359");
                    txtCntDisTime.Text = "";
                    txtCntDisTime.Focus();
                    return false;
                }
            }
            if (OldCntMillArr.Trim() != txtMillArrdt.Text.Trim())
            {
                try
                {
                    DateTime dt = DateTime.ParseExact(txtMillArrdt.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Invalid Format");
                    txtMillArrdt.Text = "";
                    txtMillArrdt.Focus();
                    return false;
                }
            }
            if (OldCntMillArrTime.Trim() != txtMillArrTim.Text.Trim())
            {
                int CntMillArrTime;
                int.TryParse(txtMillArrTim.Text.Trim(), out CntMillArrTime);
                if (CntMillArrTime > 2359)
                {
                    MessageBox.Show("Time Should be Less Than 2359");
                    txtMillArrTim.Text = "";
                    txtMillArrTim.Focus();
                    return false;
                }
            }
            if (OldGrossDt.Trim() != txtGrossDT.Text.Trim())
            {
                try
                {
                    DateTime dt = DateTime.ParseExact(txtGrossDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Invalid Format");
                    txtGrossDT.Text = "";
                    txtGrossDT.Focus();
                    return false;
                }
            }
            if (OldGrossTime.Trim() != txtGrossTim.Text.Trim())
            {
                int GrossTime;
                int.TryParse(txtGrossTim.Text.Trim(), out GrossTime);
                if (GrossTime > 2359)
                {
                    MessageBox.Show("Time Should be Less Than 2359");
                    txtGrossTim.Text = "";
                    txtGrossTim.Focus();
                    return false;
                }
            }
            if (OldTareDt.Trim() != txtTareDT.Text.Trim())
            {
                try
                {
                    DateTime dt = DateTime.ParseExact(txtTareDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Invalid Format");
                    txtTareDT.Text = "";
                    txtTareDT.Focus();
                    return false;
                }
            }
            if (OldTareTime.Trim() != txtTareTim.Text.Trim())
            {
                int TareTime;
                int.TryParse(txtTareTim.Text.Trim(), out TareTime);
                if (TareTime > 2359)
                {
                    MessageBox.Show("Time Should be Less Than 2359");
                    txtCntDisTime.Text = "";
                    txtCntDisTime.Focus();
                    return false;
                }
            }

            return true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            try
            {
                if (Ch != "" && Get != "")
                {
                    if (!Isvalidate())
                    {
                        return;
                    }

                    var confirmResult = MessageBox.Show("Do you want to Upadte data??",
                                             "Confirm Update!!", MessageBoxButtons.YesNo);
                    if (confirmResult == DialogResult.Yes)
                    {
                        string UpdateQuery = "";
                        if (OldMode.Trim() != txtMode.Text.Trim())
                        {
                            UpdateQuery += " T_MODE = '" + txtMode.Text.Trim() + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_MODE", OldMode.Trim(), txtMode.Text.Trim());
                        }
                        if (OldTruck.Trim() != txtTruckNo.Text.Trim())
                        {
                            UpdateQuery += " T_TRUCK = '" + txtTruckNo.Text.Trim() + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_TRUCK", OldTruck.Trim(), txtTruckNo.Text.Trim());
                        }
                        if (OldTransCode.Trim() != txtTransCode.Text.Trim())
                        {
                            UpdateQuery += " T_TP_CD = '" + txtTransCode.Text.Trim() + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_TP_CD", OldTransCode.Trim(), txtTransCode.Text.Trim());
                        }
                        if (OldLoaderCode.Trim() != txtLoaderCode.Text.Trim())
                        {
                            UpdateQuery += " T_LD_CD = '" + txtLoaderCode.Text.Trim() + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_LD_CD", OldLoaderCode.Trim(), txtLoaderCode.Text.Trim());
                        }
                        decimal _TempDecimal = 0;
                        decimal.TryParse(txtGrossWt.Text.Trim(), out _TempDecimal);
                        if (OldGrossWt != _TempDecimal)
                        {
                            UpdateQuery += " T_GROSS = '" + txtGrossWt.Text.Trim() + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_GROSS", OldGrossWt.ToString(), _TempDecimal.ToString());
                        }
                        decimal.TryParse(txtTareWt.Text.Trim(), out _TempDecimal);
                        if (OldTarewt != _TempDecimal)
                        {
                            UpdateQuery += " T_TARE = '" + txtTareWt.Text.Trim() + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_TARE", OldTarewt.ToString(), _TempDecimal.ToString());
                        }
                        decimal.TryParse(txtJoonaWt.Text.Trim(), out _TempDecimal);
                        if (OldJoonaWt != _TempDecimal)
                        {
                            UpdateQuery += " T_JOONA = '" + _TempDecimal.ToString() + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_JOONA", OldJoonaWt.ToString(), _TempDecimal.ToString());
                        }

                        if (OldCateg.Trim() != txtCateg.Text.Trim())
                        {
                            UpdateQuery += " t_categ = '" + _TempDecimal.ToString() + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "t_categ", OldCateg.ToString(), txtCateg.Text.Trim());
                        }
                        if (OldCntArr.Trim() != txtCntArrDT.Text.Trim())
                        {
                            DateTime dtAt = DateTime.ParseExact(txtCntArrDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                            UpdateQuery += " T_A_CNDT = '" + dtAt.ToString("dd-MMM-yyyy") + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_A_CNTDT", OldCntArr.Trim(), txtCntArrDT.Text.Trim());
                        }
                        if (OldCntArrTime.Trim() != txtCntArrTT.Text.Trim())
                        {
                            UpdateQuery += " T_A_CNT = '" + txtCntArrTT.Text.Trim() + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_A_CNTDT", OldCntArrTime.Trim(), txtCntArrTT.Text.Trim());
                        }
                        if (OldCntDes.Trim() != txtCntDesDT.Text.Trim())
                        {
                            DateTime dtAt = DateTime.ParseExact(txtCntDesDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                            UpdateQuery += " T_D_CNDT = '" + dtAt.ToString("dd-MMM-yyyy") + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_A_CNDT", OldCntDes.Trim(), txtCntDesDT.Text.Trim());
                        }
                        if (OldCntDesTime.Trim() != txtCntDisTime.Text.Trim())
                        {
                            UpdateQuery += " T_D_CNT = '" + txtCntDisTime.Text.Trim() + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_D_CNT", OldCntDesTime.Trim(), txtCntDisTime.Text.Trim());
                        }
                        if (OldCntMillArr.Trim() != txtMillArrdt.Text.Trim())
                        {
                            DateTime dtAt = DateTime.ParseExact(txtMillArrdt.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                            UpdateQuery += " T_A_MILLDT = '" + dtAt.ToString("dd-MMM-yyyy") + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_A_MILLDT", OldCntMillArr.Trim(), txtMillArrdt.Text.Trim());
                        }
                        if (OldCntMillArrTime.Trim() != txtMillArrTim.Text.Trim())
                        {
                            UpdateQuery += " T_A_MILL = '" + txtMillArrTim.Text.Trim() + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_A_MILL", OldCntMillArrTime.Trim(), txtMillArrTim.Text.Trim());
                        }
                        if (OldGrossDt.Trim() != txtGrossDT.Text.Trim())
                        {
                            DateTime dtAt = DateTime.ParseExact(txtGrossDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                            UpdateQuery += " T_G_DATE = '" + dtAt.ToString("dd-MMM-yyyy") + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_G_DATE", OldGrossDt.Trim(), txtGrossDT.Text.Trim());
                        }
                        if (OldGrossTime.Trim() != txtGrossTim.Text.Trim())
                        {
                            UpdateQuery += " T_G_WMNT = '" + txtGrossTim.Text.Trim() + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_G_WMNT", OldGrossTime.Trim(), txtGrossTim.Text.Trim());
                        }
                        if (OldTareDt.Trim() != txtTareDT.Text.Trim())
                        {
                            DateTime dtAt = DateTime.ParseExact(txtTareDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                            UpdateQuery += " T_DATE = '" + dtAt.ToString("dd-MMM-yyyy") + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_DATE", OldTareDt.Trim(), txtTareDT.Text.Trim());
                        }
                        if (OldTareTime.Trim() != txtTareTim.Text.Trim())
                        {
                            UpdateQuery += " T_TIME = '" + txtTareTim.Text.Trim() + "',";
                            pobj.InsertVibLog(Ch.ToString(), Get, "VIB_TRUCKDAT", "T_TIME", OldTareTime.Trim(), txtTareTim.Text.Trim());
                        }
                        if (UpdateQuery.Length <= 0)
                        {
                            MessageBox.Show("Nothig For Update");
                            return;
                        }
                        UpdateQuery = UpdateQuery.Substring(0, UpdateQuery.Length - 1);
                        bool upd = obj.Update_TruckDat(Ch, Get, UpdateQuery);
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
        private void txtLoaderCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtLoderCodeHelp();
            }
        }

        private void txtLoaderCode_DoubleClick(object sender, EventArgs e)
        {
            txtLoderCodeHelp();

        }
        void txtLoderCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table(" select ld_code, ld_name from VIB_LOADER", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtLoaderCode, 0);
            hvr.ShowDialog();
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
        void txtTransporterCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select tp_code,tp_name from VIB_TRANS", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtTransCode, 0);
            hvr.ShowDialog();
        }
        private void txtMode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtModeCodeHelp();
            }
        }

        private void txtMode_DoubleClick(object sender, EventArgs e)
        {
            txtModeCodeHelp();
        }
        void txtModeCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table(" select md_code,md_name from VIB_modeS", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtMode, 0);
            hvr.ShowDialog();
        }
        private void txtTruckNo_TextChanged(object sender, EventArgs e)
        {

            //txtTransCode.Text = "";
            //txtTransName.Text = "";
            //if (txtTruckNo.Text.Trim().Length > 0)
            //{

            //    DataTable dt = obj.Transporter(txtTruckNo.Text.Trim());
            //    if (dt.Rows.Count > 0)
            //    {
            //        txtTransName.Text = dt.Rows[0]["TP_NAME"].ToString();
            //        txtTransCode.Text = dt.Rows[0]["T_TP_CD"].ToString();
            //    }
            //}
        }

        private void txtTransCode_TextChanged(object sender, EventArgs e)
        {

            txtTransName.Text = "";
            if (txtTransCode.Text.Trim().Length > 0)
            {
                txtTransName.Text = obj.TranName(txtTransCode.Text.Trim());
            }
        }

        private void txtLoaderCode_TextChanged(object sender, EventArgs e)
        {
            txtLoaderName.Text = "";
            if (txtLoaderCode.Text.Trim().Length > 0)
            {
                txtLoaderName.Text = obj.LoderName(txtTransCode.Text.Trim());
            }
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
