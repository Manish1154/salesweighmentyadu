using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments.Other
{
    public partial class OtherTokenEnquiry : SForm
    {
        ClActionMenu AMenu = new ClActionMenu();
        OtherWmntQuery obj = new OtherWmntQuery();
        ToolStripMenuItem menuitem;
        VibrantLib.Server.Command cmd = new VibrantLib.Server.Command();
        public static int CurVal = 0;
        public static int TotalRecord = 0;
        public static int Kg50 = 0;
        public static int Kg100 = 0;
        public string Gross = "";
        public string Tare = "";
        public string ADD = "";
        string FLAG = "";
        string Truck = "";
        string Item = "";
        string party = "";
        string WType = "";
        string Naration = "";
        string Driver = "";
        string PCode = "";

        public OtherTokenEnquiry(ToolStripMenuItem menuitem)
        {
            InitializeComponent();
            this.menuitem = menuitem;
        }

        private void OtherTokenEnquiry_Load(object sender, EventArgs e)
        {
            san_form1.start();
            txtTokenNo.Focus();
            Reset();
            ChekEmpty();
            CheckParty();
            int ISModify, ISDelete;
            if (menuitem != null)
            {
                string MenuItem = menuitem.Name;
                AMenu.getUserAction(MenuItem, Constr.currentuser, out ISModify, out ISDelete);
                if (ISModify != 1 && Constr.currentuser.ToLower().Trim() != "su")
                {
                    btnUpdate.Enabled = false;
                }
            }

            txtGrossWt.TextAlign = HorizontalAlignment.Right;
            txtTareWt.TextAlign = HorizontalAlignment.Right;

        }
        DataSet DtData = null;
        private void btnSearch_Click(object sender, EventArgs e)
        {
            Search();
            ChekEmpty();

        }
        public void Search()
        {
            try
            {
                if (btnSearch.Text.ToLower() == "search")
                {
                    DateTime TkDT = new DateTime();
                    if (txtTokenDT.Text.Trim().Length > 0)
                    {
                        TkDT = DateTime.ParseExact(txtTokenDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime GDT = new DateTime();
                    if (txtGrossDT.Text.Trim().Length > 0)
                    {
                        GDT = DateTime.ParseExact(txtGrossDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }
                    DateTime TRDT = new DateTime();
                    if (txtTareDT.Text.Trim().Length > 0)
                    {
                        TRDT = DateTime.ParseExact(txtTareDT.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    }

                    DataSet DS = obj.TokenData(txtTokenNo.Text.Trim(), txtTruck.Text.Trim(), txtGrossWt.Text, txtTareWt.Text, txtFinalWt.Text, txtItemCode.Text.Trim(), txtPartyName.Text.Trim(), txtPartyCode.Text, TkDT, GDT, TRDT);
                    if (DS != null && DS.Tables[0] != null && DS.Tables[0].Rows.Count > 0)
                    {
                        DtData = DS;
                        int count = DS.Tables[0].Rows.Count;
                        TotalRecord = count;
                        CurVal = 1;
                        DisplayRecord(DS);
                        lblSearch.Text = "Search: " + count;
                        btnSearch.Text = "Refresh";
                    }
                    else
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("Data Not Found");
                        Reset();
                    }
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
                    txtTokenNo.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void DisplayRecord(DataSet Ds)
        {
            lblCurrent.Text = "Current: " + CurVal;
            this.Cursor = Cursors.Default;
            txtTruck.Text = Ds.Tables[0].Rows[CurVal - 1]["Oth_truck"].ToString();
            Truck = Ds.Tables[0].Rows[CurVal - 1]["Oth_truck"].ToString();
            txtTokenNo.Text = Ds.Tables[0].Rows[CurVal - 1]["Oth_No"].ToString();
            string Tdate = Ds.Tables[0].Rows[CurVal - 1]["oth_Token_Date"].ToString();
            txtTokenDT.Text = Tdate.ToString();
            txtTokenTime.Text = Ds.Tables[0].Rows[CurVal - 1]["Oth_Token_Time"].ToString();
            txtGrossWt.Text = Ds.Tables[0].Rows[CurVal - 1]["Oth_Gross"].ToString();
            Gross = Ds.Tables[0].Rows[CurVal - 1]["Oth_Gross"].ToString();
            txtGrossTime.Text = Ds.Tables[0].Rows[CurVal - 1]["Oth_Gross_Time"].ToString();
            string GDtate = Ds.Tables[0].Rows[CurVal - 1]["Oth_Gross_date"].ToString();
            txtGrossDT.Text = GDtate.ToString();
            txtTareWt.Text = Ds.Tables[0].Rows[CurVal - 1]["Oth_tare"].ToString();
            Tare = Ds.Tables[0].Rows[CurVal - 1]["Oth_tare"].ToString();
            txtTareTime.Text = Ds.Tables[0].Rows[CurVal - 1]["oth_tare_Time"].ToString();
            string TareDt = Ds.Tables[0].Rows[CurVal - 1]["oth_Tare_date"].ToString();
            txtTareDT.Text = TareDt.ToString();
            //txtPartyName.Text = Ds.Tables[0].Rows[CurVal - 1]["oth_party_name"].ToString();
            //party= Ds.Tables[0].Rows[CurVal - 1]["oth_party_name"].ToString();
            //txtPartyCode.Text= Ds.Tables[0].Rows[CurVal - 1]["oth_supplier"].ToString();
            txtItemCode.Text = Ds.Tables[0].Rows[CurVal - 1]["oth_item"].ToString();
            Item = Ds.Tables[0].Rows[CurVal - 1]["oth_item"].ToString();
            txtNarration.Text = Ds.Tables[0].Rows[CurVal - 1]["oth_narration"].ToString().Trim(); ;
            Naration = Ds.Tables[0].Rows[CurVal - 1]["oth_narration"].ToString();
            txtDriverName.Text = Ds.Tables[0].Rows[CurVal - 1]["Oth_Driver"].ToString().Trim(); ;
            Driver = Ds.Tables[0].Rows[CurVal - 1]["Oth_Driver"].ToString();
            txtAddress.Text = Ds.Tables[0].Rows[CurVal - 1]["oth_Add"].ToString().Trim();
            ADD = Ds.Tables[0].Rows[CurVal - 1]["oth_Add"].ToString().Trim();
            //Kg50 = Convert.ToInt32(Ds.Tables[0].Rows[CurVal - 1]["oth_50_bags"].ToString());
            //Kg100 = Convert.ToInt32(Ds.Tables[0].Rows[CurVal - 1]["oth_100_bags"].ToString());
            txtFinalWt.Text = Ds.Tables[0].Rows[CurVal - 1]["netWt"].ToString();
            //CHEKBAG(Kg50, Kg100);
            string val = Ds.Tables[0].Rows[CurVal - 1]["Oth_wmnt_Type"].ToString();
            WType = Ds.Tables[0].Rows[CurVal - 1]["Oth_wmnt_Type"].ToString();
            CheckParty();
            if (GWControl.OTH_PARTY_MASTER_IMPLEMENT == 1)
            {
                txtPartyCode.Text = Ds.Tables[0].Rows[CurVal - 1]["oth_supplier"].ToString().Trim();
                txtPartyName.Text = Ds.Tables[0].Rows[CurVal - 1]["oth_party_name"].ToString();
                party = Ds.Tables[0].Rows[CurVal - 1]["oth_party_name"].ToString();
                PCode = Ds.Tables[0].Rows[CurVal - 1]["oth_supplier"].ToString();
                txtPartyCode.ReadOnly = false;
                txtPartyName.ReadOnly = true;
            }
            else
            {
                txtPartyName.Text = Ds.Tables[0].Rows[CurVal - 1]["oth_party_name"].ToString();
                party = Ds.Tables[0].Rows[CurVal - 1]["oth_party_name"].ToString();
            }
            if (val == "1")
            {
                cbWmntType.SelectedIndex = 0;
            }
            else if (val == "2")
            {
                cbWmntType.SelectedIndex = 1;
            }
            pictureBToken.Image = null;
            pictureFToken.Image = null;
            pictureBGross.Image = null;
            pictureFGross.Image = null;
            pictureFTare.Image = null;
            pictureBTare.Image = null;
            if (cbWithImage.Checked)
            {
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if (Ds.Tables[0].Rows[CurVal - 1]["OTH_TR_BIMG"].ToString().Trim().Length > 5)
                    {
                        pictureFTare.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, Ds.Tables[0].Rows[CurVal - 1]["OTH_TR_BIMG"].ToString()));
                        pictureFTare.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    if (Ds.Tables[0].Rows[CurVal - 1]["OTH_TR_FIMG"].ToString().Trim().Length > 5)
                    {
                        pictureBTare.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, Ds.Tables[0].Rows[CurVal - 1]["OTH_TR_FIMG"].ToString()));
                        pictureBTare.SizeMode = PictureBoxSizeMode.StretchImage;
                    }

                    if (Ds.Tables[0].Rows[CurVal - 1]["OTH_GR_BIMG"].ToString().Trim().Length > 5)
                    {
                        pictureFGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, Ds.Tables[0].Rows[CurVal - 1]["OTH_GR_BIMG"].ToString()));
                        pictureFGross.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    if (Ds.Tables[0].Rows[CurVal - 1]["OTH_GR_FIMG"].ToString().Trim().Length > 5)
                    {
                        pictureBGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, Ds.Tables[0].Rows[CurVal - 1]["OTH_GR_FIMG"].ToString()));
                        pictureBGross.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    if (Ds.Tables[0].Rows[CurVal - 1]["OTH_TOK_BIMG"].ToString().Trim().Length > 5)
                    {
                        pictureFToken.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, Ds.Tables[0].Rows[CurVal - 1]["OTH_TOK_BIMG"].ToString()));
                        pictureFToken.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    if (Ds.Tables[0].Rows[CurVal - 1]["OTH_TOK_FIMG"].ToString().Trim().Length > 5)
                    {
                        pictureBToken.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, Ds.Tables[0].Rows[CurVal - 1]["OTH_TOK_FIMG"].ToString()));
                        pictureBToken.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                }
                catch (Exception ex)
                {
                }
                finally
                {
                    this.Cursor = Cursors.Default;
                }
            }
        }
        public void CHEKBAG(int Kg5, int Kg10)
        {
            txt50kgBag.Text = "";
            txt100Kgbag.Text = "";
            if (Kg5 > 0 || Kg10 > 0)
            {
                txt50kgBag.Text = Kg5.ToString();
                txt100Kgbag.Text = Kg10.ToString();
                cbItemType.SelectedIndex = 0;
                txt50kgBag.Visible = true;
                txt100Kgbag.Visible = true;
                cbItemType.Visible = true;
                lblType.Visible = true;
                lbl50.Visible = true;
                lbl100.Visible = true;
            }
            else
            {
                txt50kgBag.Visible = false;
                txt100Kgbag.Visible = false;
                cbItemType.Visible = false;
                lblType.Visible = false;
                lbl50.Visible = false;
                lbl100.Visible = false;
            }

        }
        public void Reset()
        {
            txt100Kgbag.Text = "";
            txt50kgBag.Text = "";
            txtAddress.Text = "";
            txtDriverName.Text = "";
            txtFinalWt.Text = "";
            txtGrossDT.Text = "";
            txtGrossTime.Text = "";
            txtGrossWt.Text = "";
            txtItemCode.Text = "";
            txtItemName.Text = "";
            txtNarration.Text = "";
            txtPartyCode.Text = "";
            txtPartyName.Text = "";
            txtTareDT.Text = "";
            txtTareTime.Text = "";
            txtTareWt.Text = "";
            txtTokenDT.Text = "";
            txtTokenNo.Text = "";
            txtTokenTime.Text = "";
            txtTruck.Text = "";
            cbWmntType.SelectedIndex = -1;
            cbItemType.SelectedIndex = -1;
            pictureBGross.Image = null;
            pictureFGross.Image = null;
            pictureFTare.Image = null;
            pictureBTare.Image = null;
            pictureFToken.Image = null;
            pictureBToken.Image = null;
            errorProvider1.Clear();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (DtData != null && DtData.Tables[0].Rows.Count > 0 && TotalRecord > 0)
            {
                this.Cursor = Cursors.Default;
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

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtItemCode_Validated(object sender, EventArgs e)
        {

        }

        private void txtItemCode_Leave(object sender, EventArgs e)
        {

        }

        void txtItemHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT IT_CODE,IT_DESC FROM VIB_OTHER_ITEM ORDER BY IT_CODE", Constr.constr);
            helpdialog hd = new helpdialog(dt, txtItemCode, 0);
            hd.ShowDialog();
        }
        private void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            txtItemName.Text = "";
            if (txtItemCode.Text.Length > 0)
            {
                txtItemName.Text = obj.Itemname(txtItemCode.Text.Trim());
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
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                bool updt = false;
                if (CheckValid())
                {
                    var confirmResult = MessageBox.Show("Do you want to Update data ?", "Confirm Update!!", MessageBoxButtons.YesNo);
                    if (confirmResult == DialogResult.Yes)
                    {
                        UpdateLog ulog = new UpdateLog();
                        string Query1 = "select * from VIB_OTHER_CANE where OTH_NO=" + txtTokenNo.Text;
                        DataTable OldData = VibrantLib.Classes.oracle.OracleDb.get_Dataset(Query1, Constr.constr).Tables[0];
                        string _tempTm = ("0000" + txtGrossTime.Text).Substring(("0000" + txtGrossTime.Text).Length - 4);
                        string GrossDtTM = txtGrossDT.Text.Trim() + " " + _tempTm;
                        DateTime dtGross = DateTime.ParseExact(GrossDtTM, "dd-MM-yyyy HHmm", CultureInfo.InvariantCulture);
                        _tempTm = ("0000" + txtTareTime.Text).Substring(("0000" + txtTareTime.Text).Length - 4);
                        string TareDtTM = txtTareDT.Text.Trim() + " " + _tempTm;
                        DateTime dtTare = DateTime.ParseExact(TareDtTM, "dd-MM-yyyy HHmm", CultureInfo.InvariantCulture);
                        _tempTm = ("0000" + txtTokenTime.Text).Substring(("0000" + txtTokenTime.Text).Length - 4);
                        string TokenDtTM = txtTokenDT.Text.Trim() + " " + _tempTm;
                        DateTime dtTOken = DateTime.ParseExact(TokenDtTM, "dd-MM-yyyy HHmm", CultureInfo.InvariantCulture);
                        updt = obj.Update_Data(txtTokenNo.Text, txtTruck.Text, txtGrossWt.Text, txtTareWt.Text, txtAddress.Text.Trim().ToUpper(), txtItemCode.Text, txtNarration.Text, txtPartyName.Text.Trim().ToUpper(), (cbWmntType.SelectedIndex + 1).ToString(), txtDriverName.Text, dtTare, txtTareTime.Text, dtGross, dtTOken, txtPartyCode.Text);
                        if (updt)
                        {
                            if (Gross != txtGrossWt.Text)
                            {
                                FLAG = "GROS WEIGHT";
                                bool ins = obj.Insert_Log(txtTokenNo.Text.Trim(), Gross, txtGrossWt.Text.Trim(), Constr.currentuser, FLAG);
                            }
                            if (Tare != txtTareWt.Text)
                            {
                                FLAG = "TARE WEIGHT";
                                bool ins = obj.Insert_Log(txtTokenNo.Text.Trim(), Tare, txtTareWt.Text.Trim(), Constr.currentuser, FLAG);
                            }
                            if (ADD.Trim() != txtAddress.Text.Trim())
                            {
                                FLAG = "ADDRESS";
                                bool ins = obj.Insert_Log(txtTokenNo.Text.Trim(), ADD, txtAddress.Text.Trim(), Constr.currentuser, FLAG);
                            }
                            if (Truck.Trim().ToLower() != txtTruck.Text.Trim().ToLower())
                            {
                                FLAG = "TRUCK";
                                bool INS = obj.Insert_Log(txtTokenNo.Text.Trim(), Truck, txtTruck.Text.Trim(), Constr.currentuser, FLAG);
                            }
                            if (Item != txtItemCode.Text)
                            {
                                FLAG = "ITEM";
                                bool ins = obj.Insert_Log(txtTokenNo.Text.Trim(), Item, txtItemCode.Text.Trim(), Constr.currentuser, FLAG);
                            }
                            if (Naration.Trim().ToLower() != txtNarration.Text.Trim().ToLower())
                            {
                                FLAG = "NARRATION";
                                bool IN = obj.Insert_Log(txtTokenNo.Text.Trim(), Naration, txtNarration.Text.Trim(), Constr.currentuser, FLAG);
                            }
                            if (GWControl.OTH_PARTY_MASTER_IMPLEMENT == 1)
                            {
                                if (PCode != txtPartyCode.Text)
                                {
                                    FLAG = "PARTY CODE";
                                    bool IN = obj.Insert_Log(txtTokenNo.Text.Trim(), PCode, txtPartyCode.Text.Trim(), Constr.currentuser, FLAG);
                                }
                                if (party.Trim().ToLower() != txtPartyName.Text.Trim().ToLower())
                                {
                                    FLAG = "PARTY NAME";
                                    bool IN = obj.Insert_Log(txtTokenNo.Text.Trim(), party, txtPartyName.Text.Trim(), Constr.currentuser, FLAG);
                                }
                            }
                            else
                            {
                                if (party.Trim().ToLower() != txtPartyName.Text.Trim().ToLower())
                                {
                                    FLAG = "PARTY NAME";
                                    bool IN = obj.Insert_Log(txtTokenNo.Text.Trim(), party, txtPartyName.Text.Trim(), Constr.currentuser, FLAG);
                                }
                            }

                            if (Driver.Trim().ToLower() != txtDriverName.Text.Trim().ToLower())
                            {
                                FLAG = "DRIVER";
                                bool IN = obj.Insert_Log(txtTokenNo.Text.Trim(), Driver, txtDriverName.Text.Trim(), Constr.currentuser, FLAG);
                            }
                            if (WType != (cbWmntType.SelectedIndex + 1).ToString())
                            {
                                FLAG = "WMNT TYPE";
                                bool IN = obj.Insert_Log(txtTokenNo.Text.Trim(), WType, (cbWmntType.SelectedIndex + 1).ToString(), Constr.currentuser, FLAG);
                            }
                            Query1 = "select * from VIB_OTHER_CANE where OTH_NO=" + txtTokenNo.Text;
                            DataTable NewData = VibrantLib.Classes.oracle.OracleDb.get_Dataset(Query1, Constr.constr).Tables[0];
                            if (NewData != null)
                            {
                                ulog.UpdateLogData("0", OldData, NewData, "VIB_OTHER_CANE", "ENQUIRY", Constr.currentuser, "OTH_NO");
                            }
                            MessageBox.Show("Updated Successfully", "Message");
                            btnSearch.Text = "Search";
                            lblSearch.Text = "Search: ";
                            lblCurrent.Text = "Current: ";
                            Reset();
                            ChekEmpty();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public bool CheckValid()
        {
            errorProvider1.Clear();
            bool Val = true;
            if (txtTokenNo.Text.Trim() == string.Empty)
            {
                errorProvider1.SetError(txtTokenNo, "Enter Token");
                Val = false;
            }
            if (GWControl.OTH_PARTY_MASTER_IMPLEMENT == 1)
            {
                if (txtPartyCode.Text == string.Empty)
                {
                    errorProvider1.SetError(txtPartyCode, "Enter Party Code");
                    Val = false;
                }
                if (txtPartyName.Text == string.Empty)
                {
                    errorProvider1.SetError(txtPartyName, "Enter Party Name");
                    Val = false;
                }
            }
            else if (GWControl.OTH_PARTY_MASTER_IMPLEMENT == 0)
            {
                if (txtPartyName.Text == string.Empty)
                {
                    errorProvider1.SetError(txtPartyName, "Enter Party Name");
                    Val = false;
                }
            }
            if (txtAddress.Text.Trim() == string.Empty)
            {
                errorProvider1.SetError(txtAddress, "Enter Address");
                Val = false;
            }
            if (txtTruck.Text.Trim() == string.Empty)
            {
                errorProvider1.SetError(txtTruck, "Enter Truck No");
                Val = false;
            }
            if (txtItemCode.Text.Trim() == string.Empty)
            {
                errorProvider1.SetError(txtItemCode, "Enter Item Code");
                Val = false;
            }
            if (txtNarration.Text.Trim() == string.Empty)
            {
                errorProvider1.SetError(txtNarration, "Enter Narration");
                Val = false;
            }
            if (txtDriverName.Text.Trim() == string.Empty)
            {
                errorProvider1.SetError(txtDriverName, "Enter Driver");
                Val = false;
            }
            if (txtGrossWt.Text.Trim() == string.Empty)
            {
                errorProvider1.SetError(txtGrossWt, "Enter Gross Weight");
                Val = false;
            }
            if (txtTareWt.Text.Trim() == string.Empty)
            {
                errorProvider1.SetError(txtTareWt, "Enter Tare Weight");
                Val = false;
            }
            if (txtTareTime.Text.Trim() == string.Empty)
            {
                errorProvider1.SetError(txtTareTime, "*");
                Val = false;
            }
            return Val;
        }
        public void ChekEmpty()
        {
            if (txtTokenNo.Text == "")
            {
                btnNext.Enabled = false;
                btnPrevious.Enabled = false;
            }
            else if (txtTokenNo.Text.Length > 0)
            {
                btnNext.Enabled = true;
                btnPrevious.Enabled = true;
            }
        }

        private void txtItemCode_DoubleClick(object sender, EventArgs e)
        {
            txtItemHelp();
        }

        private void txtItemCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtItemHelp();
            }
        }

        public void CheckParty()
        {
            if (GWControl.OTH_PARTY_MASTER_IMPLEMENT == 1)
            {
                txtPartyCode.Visible = true;
                txtPartyName.Width = 249;
                txtPartyName.Visible = true;
                txtPartyName.Location = new Point(216, 187);
                txtPartyName.Width = 187;
                txtPartyCode.TabStop = true;
                txtPartyName.TabStop = false;
                txtPartyName.ReadOnly = true;
            }
            else
            {
                txtPartyCode.Visible = false;
                txtPartyName.Visible = true;
                txtPartyName.Location = new Point(109, 187);
                txtPartyName.BackColor = System.Drawing.Color.PapayaWhip;
                txtPartyName.Width = 294;
                txtPartyCode.TabStop = false;
                txtPartyName.TabStop = true;
                txtPartyName.ReadOnly = false;
            }
        }
        void txtPartyHelp()
        {
            DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT VD_CODE,VD_NAME FROM VIB_OTH_VENDOR ORDER BY VD_CODE", Constr.constr);
            helpdialog hvr = new helpdialog(dtHelp, txtPartyCode, 0);
            hvr.ShowDialog();
        }

        private void txtPartyCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtPartyHelp();
            }
        }

        private void txtPartyCode_DoubleClick(object sender, EventArgs e)
        {
            txtPartyHelp();
        }

        private void txtPartyCode_Leave(object sender, EventArgs e)
        {
            txtPartyName.Text = "";
            // txtAddress.Text = "";
            if (txtPartyCode.Text.Length > 0)
            {
                txtPartyName.Text = obj.FindPartyName(txtPartyCode.Text);
                //txtAddress.Text = obj.FindPAddress(txtPartyCode.Text);
            }
        }

        private void pictureFTare_DoubleClick(object sender, EventArgs e)
        {
            PictureBox p = (PictureBox)sender;
            if (p.Image != null)
            {
                ShowImage(p);
            }
        }
        void ShowImage(PictureBox pbP)
        {
            using (Form form = new Form())
            {
                form.StartPosition = FormStartPosition.CenterScreen;
                form.Size = pbP.Image.Size;
                PictureBox pb = new PictureBox();
                pb.Dock = DockStyle.Fill;
                pb.Image = pbP.Image;
                pb.SizeMode = PictureBoxSizeMode.StretchImage;
                form.Controls.Add(pb);
                form.ShowDialog();
            }
        }

        private void txtTareWt_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox textBox1 = (TextBox)sender;
            // Allow control keys (backspace, delete, etc.)
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Allow digits
            if (char.IsDigit(e.KeyChar))
            {
                return;
            }

            // Allow only one decimal point
            if (e.KeyChar == '.' && !textBox1.Text.Contains("."))
            {
                return;
            }

            // Disallow other characters
            e.Handled = true;

        }
    }
}
