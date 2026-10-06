using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Weighments
{
    public partial class Pressmud : SForm
    {
        VibrantLib.Classes.Village vill = new VibrantLib.Classes.Village();
        VibrantLib.Classes.Pressmud_Data objPressmud = new VibrantLib.Classes.Pressmud_Data();
        string controlid = null;
        DateTime startDate = new DateTime();
        DateTime EndDate = new DateTime();
        int Spl = 0;
        public Pressmud()
        {
            InitializeComponent();
        }

        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            GWControl.SetData(0);
            san_form1.start();
            txtMobile.TextAlign = HorizontalAlignment.Left;
            DataRow dr = objPressmud.getSeasonDT();
            if (dr != null)
            {
                startDate = Convert.ToDateTime(dr["PRESSMUD_BK_START_DT"].ToString());
                EndDate = Convert.ToDateTime(dr["PRESSMUD_BK_END_DT"].ToString());
                dtpDelvDate.MinDate = startDate;
                dtpDelvDate.MaxDate = EndDate;
                DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
                dateTimePicker1.Value = VibrantLib.Classes.Constr.getDateTime();
                SetSenvenDays(dateTimePicker1.Value);
                SetUserStatus();
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            txtVill.Text = "";
            txtVill.Focus();
        }

        void SetUserStatus()
        {
            lblStatus.Text = objPressmud.getOnDateTodate(Constr.currentuser, GWControl.SEASON);
        }

        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtVill.Text == "")
            {
                errorProvider1.SetError(txtVill, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtVillName.Text == "")
            {
                errorProvider1.SetError(txtVill, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtGroCode.Text == "")
            {
                errorProvider1.SetError(txtGroCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtGroName.Text == "")
            {
                errorProvider1.SetError(txtGroCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtBookQty.Text == "")
            {
                errorProvider1.SetError(txtBookQty, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtMobile.Text.Trim().Length != 10)
            {
                errorProvider1.SetError(txtMobile, "Mobile Should be 10 Digit");
                isvalidate = false;
            }
            return isvalidate;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (validate())
                {
                    try
                    {
                        if (MessageBox.Show("Do You Want Process ?", "Process Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            SetQty();
                            DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
                            dateTimePicker1.Value = CDate;
                            int Time = Convert.ToInt32(CDate.ToString("HHmm"));
                            int MaxToken = objPressmud.getmaxToken();
                            string PD_SEASON = GWControl.SEASON;
                            string PD_TOKEN = MaxToken.ToString();
                            string PD_VILL = txtVill.Text;
                            string PD_GROW = txtGroCode.Text;
                            string PD_DELV_DT = dtpDelvDate.Value.ToString("dd-MMM-yy");
                            string PD_BQ = txtBQuota.Text;
                            string PD_PM_QTY = txtBookQty.Text;
                            string PD_TOKEN_TYPE = "1";
                            string PD_BANKCD = txtBankCode.Text;
                            string PD_BANKAC = txtBankAccount.Text;
                            string PD_MOBILENO = txtMobile.Text;
                            string PD_OPER = Constr.currentuser;
                            string PD_STATUS = "1";
                            string PD_STATUS_DESC = "IN QUEUE";
                            if (txtBankAccount.Text.Trim().Length < 3)
                            {
                                MessageBox.Show("Non Account Holder Not Allow For PressMud!");
                                return;
                            }
                            Spl = objPressmud.getSplQty(GWControl.SEASON, txtVill.Text, txtGroCode.Text);
                            decimal sup, caneArea, BQuota;
                            decimal.TryParse(txtSuplly.Text, out sup);
                            decimal.TryParse(txtSurveyArea.Text, out caneArea);
                            decimal.TryParse(txtBQuota.Text, out BQuota);
                            if (sup == 0 && caneArea == 0 && Spl == 0)
                            {
                                MessageBox.Show("GROWER NOT ENTITLE FOR PRESS MUD DUE TO SUPPLY  & CANE AREA ZERO");
                                return;
                            }
                            if (BQuota < GWControl.MIN_BASIC_QUOTA_ENTITLE && Spl == 0)
                            {
                                MessageBox.Show("GROWER NOT ENTILE FOR PRESS MUD DUE TO LESS BASIC QUOTA!:" + GWControl.MIN_BASIC_QUOTA_ENTITLE);
                                return;
                            }
                            int BookQty, LeftQty;
                            int.TryParse(txtBookQty.Text, out BookQty);
                            int.TryParse(txtLeftQty.Text, out LeftQty);
                            if (BookQty <= 0)
                            {
                                MessageBox.Show("BOOKING QTY SHOULD BE GREATER THAN ZERO");
                                return;
                            }
                            if (BookQty > LeftQty)
                            {
                                int FoundBooking = objPressmud.getBookingBySeason_Vill_Grow(PD_SEASON, txtVill.Text, txtGroCode.Text);
                                if (FoundBooking > 0)
                                {
                                    if (LeftQty >= GWControl.PRESSMUD_LEFT_QUANTITY)
                                    {
                                        if (BookQty != GWControl.MINIMUM_BOOKED_QTY)
                                        {
                                            MessageBox.Show("BOOKING QTY SHOULD BE LESS THAN LEFT QTY");
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        //MessageBox.Show("BOOKING QTY SHOULD BE LESS THAN LEFT QTY");
                                        MessageBox.Show("LEFT QUANTITY IS SHORT ");
                                        return;
                                    }
                                }
                                else if (BookQty != GWControl.MINIMUM_BOOKED_QTY)
                                {
                                    MessageBox.Show("BOOKING QTY SHOULD BE LESS THAN LEFT QTY");
                                    return;
                                }
                            }
                            if (BookQty > GWControl.MAXIMUM_BOOKED_QTY)
                            {
                                MessageBox.Show("MAXIMUM BOOKING QTY:" + GWControl.MAXIMUM_BOOKED_QTY);
                                return;
                            }
                            if (BookQty < GWControl.MINIMUM_BOOKED_QTY)
                            {
                                MessageBox.Show("MINIMUM BOOKING QTY:" + GWControl.MINIMUM_BOOKED_QTY);
                                return;
                            }
                            if (CmbTokenType.SelectedIndex == 1)
                            {
                                int FoundFOCBooking = objPressmud.getFocBookingBySeason_Vill_Grow(PD_SEASON, txtVill.Text, txtGroCode.Text);
                                if ((FoundFOCBooking + 1) > GWControl.PRESSMUD_MAX_FOC_TOKEN_PER_GROWER)
                                {
                                    MessageBox.Show("FOC TOKEN LIMIT OVER ! ALREADY AVAIL '"+FoundFOCBooking+"' TOKEN");
                                    return;
                                }
                            }
                            int ABookQty = objPressmud.getBookingQtyByDate(dtpDelvDate.Value.ToString("dd-MMM-yyyy"));
                            if ((ABookQty + BookQty) > GWControl.TOTAL_BOOKING_LIMIT_IN_QTLS_FOR_A_DATE)
                            {
                                MessageBox.Show("Day Remain Limit:" + (GWControl.TOTAL_BOOKING_LIMIT_IN_QTLS_FOR_A_DATE - ABookQty));
                                return;
                            }
                            ABookQty = objPressmud.getBookingQtyBySeason(PD_SEASON);
                            if ((ABookQty + BookQty) > GWControl.TOTAL_BOOKING_LIMIT_FOR_A_SEASON)
                            {
                                MessageBox.Show("Season Remain Limit:" + (GWControl.TOTAL_BOOKING_LIMIT_FOR_A_SEASON - ABookQty));
                                return;
                            }
                            if (dateTimePicker1.Value.Date > dtpDelvDate.Value.Date)
                            {
                                MessageBox.Show("BACK DATE TOKEN NOT ALLOW ");
                                return;
                            }
                            if (getDayOff(dtpDelvDate.Value))
                            {
                                MessageBox.Show("TOKEN NOT ALLOW DUE TO DAY OFF");
                                return;
                            }
                            TimeSpan DiffStp = dtpDelvDate.Value.Date - dateTimePicker1.Value.Date;
                            if (DiffStp.Days > GWControl.ADVANCE_DAYS_FOR_BOOKING)
                            {
                                MessageBox.Show("ADVANCE DAY EXCEEDED");
                                return;
                            }
                            if(Time<GWControl.BOOKING_TIME_START)
                            {
                                MessageBox.Show("BOOKING TIME NOT START YET");
                                return;
                            }
                            if (Time > GWControl.BOOKING_TIME_END)
                            {
                                MessageBox.Show("BOOKING TIME OVER");
                                return;
                            }

                            bool ISinsert = objPressmud.InsertToken(PD_SEASON, PD_TOKEN, PD_VILL, PD_GROW, PD_DELV_DT, PD_BQ, PD_PM_QTY, PD_TOKEN_TYPE, PD_BANKCD, PD_BANKAC, PD_MOBILENO, PD_OPER, PD_STATUS, PD_STATUS_DESC,CmbTokenType.SelectedIndex);
                            if (ISinsert)
                            {
                                SetSenvenDays(dtpDelvDate.Value.Date);
                                LoadGrid();
                                SetUserStatus();
                                MessageBox.Show("TOKEN SUCCESSFULLY ISSUED  TOKEN NO IS: " + MaxToken);
                                //RePrint:
                                string Query = "SELECT * FROM VIEW_PRESSMUD_PRINT where PD_TOKEN=" + PD_TOKEN;
                                DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                                if (PurchyData != null && PurchyData.Rows.Count == 0)
                                {
                                    MessageBox.Show("Data Not Found");
                                    return;
                                }
                                GWControl Ctrl = new GWControl();
                                Ctrl.GetPurchyData(50, PurchyData);
                                //DialogResult DRes = MessageBox.Show("Do You Want to Reprint?", "Print Confirmation", MessageBoxButtons.YesNo);
                                //if (DRes == DialogResult.Yes)
                                //{
                                //    goto RePrint;
                                //}
                                txtVill.Text = "";
                                txtVill.Focus();
                            }
                            else
                            {
                                MessageBox.Show("SOMETHING WENT WRONG");
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }

                }

            }
            catch (Exception ex) { }
        }


        bool getDayOff(DateTime dt)
        {
            int day = (int)dt.DayOfWeek;
            if ((day + 1) == GWControl.DAY_OFF_1_TO_7_SUNDAY_TO_SATURDAY)
            {
                return true;
            }
            return false;
        }


        void LoadGrid()
        {
            try
            {
                gv_dispaly.DataSource = objPressmud.getGridData(txtVill.Text, txtGroCode.Text, GWControl.SEASON);
                gv_dispaly.Columns["Booking DateTm"].Width = 120;
                gv_dispaly.Columns["Token No."].Width = 100;
                gv_dispaly.Columns["QTY"].Width = 50;
                gv_dispaly.Columns["STATUS"].Width = 50;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void Reset()
        {
            txtIfsc.Text = "";
            txtGroFather.Text = "";
            txtBankName.Text = "";
            txtGroName.Text = "";
            txtBankCode.Text = "";
            txtQueQty.Text = "";
            txtAvailQty.Text = "";
            txtMaxQty.Text = "";
            txtAdharno.Text = "";
            txtCla.Text = "";
            txtSuplly.Text = "";
            txtBookQty.Text = "";
            txtLeftQty.Text = "";
            txtMobile.Text = "";
            txtBQuota.Text = "";
            txtBankAccount.Text = "";
            txtSoc.Text = "";
            txtGrowerMobile.Text = "";
            txtSurveyArea.Text = "";
            CmbTokenType.SelectedIndex = 0;
        }
        private void LoadData(string controlid)
        {
            try
            {
                DataRow dr = null; //aparam.getDataRow(controlid);
                if (dr != null)
                {
                    txtVill.Text = dr["USER_LOGIN"].ToString();
                    txtVill.Enabled = false;
                    txtVillName.Text = dr["USER_NAME"].ToString().Trim();
                    //txtPassword.Text = dr["passwd3"].ToString();
                    //dtpValidDay.Value = Convert.ToDateTime(dr["VALIDITY_DATE"].ToString());      
                    //txtRemark.Text= dr["uremark"].ToString();
                    //if (dr["isactive"].ToString() == "1")
                    //{
                    //    CbIsActive.Checked = true;
                    //}
                    //else
                    //{
                    //    CbIsActive.Checked = false;
                    //}
                }
            }
            catch (Exception ex) { }
        }
        private void gv_dispaly_DoubleClick_1(object sender, EventArgs e)
        {
            try
            {
                if (gv_dispaly.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = this.gv_dispaly.SelectedRows[0];
                    controlid = row.Cells["usercode"].Value.ToString();
                    LoadData(controlid);
                }
            }
            catch (Exception ex) { }
        }


        private void gv_dispaly_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            e.Cancel = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtVill_TextChanged(object sender, EventArgs e)
        {
            txtVillName.Text = "";
            txtGroCode.Text = "";
            Reset();
            gv_dispaly.DataSource = null;
        }

        private void txtGroCode_TextChanged(object sender, EventArgs e)
        {
            Reset();
            gv_dispaly.DataSource = null;
        }

        private void txtGroCode_Enter(object sender, EventArgs e)
        {
            if (txtVillName.Text.Trim().Length <= 0)
            {
                txtVill.Focus();
            }
        }

        private void txtVill_Leave(object sender, EventArgs e)
        {
            if (txtVill.Text.Trim().Length > 0)
            {
                txtVillName.Text = vill.get_village_Name(txtVill.Text.Trim());
                if (txtVillName.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Invalid Village Code");
                    txtVill.Text = "";
                    txtVill.Focus();
                }
            }
        }

        private void txtGroCode_Leave(object sender, EventArgs e)
        {
            if (txtGroCode.Text.Trim().Length > 0 && txtVillName.Text.Trim().Length > 0)
            {
                DataRow drData = objPressmud.getGrowerData(txtVill.Text.Trim(), txtGroCode.Text.Trim());
                if (drData != null)
                {

                    txtGroName.Text = drData["g_name"].ToString();
                    txtGroFather.Text = drData["g_father"].ToString();
                    txtGrowerMobile.Text = drData["g_phonno"].ToString();
                    txtBankCode.Text = drData["g_bankcd"].ToString();
                    txtBankName.Text = drData["bnk_name"].ToString();
                    txtIfsc.Text = drData["bnk_ifsc"].ToString();
                    txtCla.Text = Convert.ToDecimal(drData["g_tarea"].ToString()).ToString("0.000");
                    txtBankAccount.Text = drData["g_bankac"].ToString();
                    txtAdharno.Text = drData["g_adhar"].ToString();
                    txtSoc.Text = drData["so_name"].ToString();
                    txtBQuota.Text = drData["g_bquota"].ToString();
                    txtSuplly.Text = objPressmud.getPurchaseData(txtVill.Text.Trim(), txtGroCode.Text.Trim());
                    txtSurveyArea.Text = Convert.ToDecimal(objPressmud.getSurveyArea(txtVill.Text.Trim(), txtGroCode.Text.Trim())).ToString("0.000");
                    if (GWControl.PRESSMUD_FOC_Allow == 1)
                    {
                        CmbTokenType.Enabled = true;
                    }
                    else
                    {
                        CmbTokenType.Enabled = false;
                    }
                    if (txtBankAccount.Text.Trim().Length < 3)
                    {
                        MessageBox.Show("Non Account Holder Not Allow For PressMud!");
                        txtVill.Text = "";
                        txtVill.Focus();
                        return;
                    }
                    decimal sup, caneArea, BQuota;
                    decimal.TryParse(txtSuplly.Text, out sup);
                    decimal.TryParse(txtSurveyArea.Text, out caneArea);
                    decimal.TryParse(txtBQuota.Text, out BQuota);

                    Spl = objPressmud.getSplQty(GWControl.SEASON, txtVill.Text, txtGroCode.Text);

                    if (sup == 0 && caneArea == 0 && Spl == 0)
                    {
                        MessageBox.Show("GROWER NOT ENTITLE FOR PRESS MUD DUE TO SUPPLY  & CANE AREA ZERO");
                        txtVill.Text = "";
                        txtVill.Focus();
                        return;
                    }
                    if (BQuota < GWControl.MIN_BASIC_QUOTA_ENTITLE && Spl == 0)
                    {
                        MessageBox.Show("GROWER NOT ENTILE FOR PRESS MUD DUE TO LESS BASIC QUOTA!:" + GWControl.MIN_BASIC_QUOTA_ENTITLE);
                        txtVill.Text = "";
                        txtVill.Focus();
                        return;
                    }
                    SetQty();
                    LoadGrid();
                    SetUserStatus();

                }
                else
                {
                    MessageBox.Show("Invalid Grower");
                    txtGroCode.Text = "";
                    txtGroCode.Focus();
                }

            }
        }

        void SetQty()
        {
            int AvilQty, QueQty;
            decimal BQuota;
            decimal.TryParse(txtBQuota.Text, out BQuota);
            int FQty = (int)((BQuota * GWControl.MAX_QTY_OF_BASIC_QUOTA_PERCENT) / 100);
            FQty = FQty + Spl;
            txtMaxQty.Text = FQty.ToString();
            txtAvailQty.Text = objPressmud.getAvailQty(txtVill.Text, txtGroCode.Text, GWControl.SEASON);//getAvailQty
            string Qqty = objPressmud.getQueQty(txtVill.Text, txtGroCode.Text, GWControl.SEASON);
            int.TryParse(Qqty, out QueQty);
            string QCount = objPressmud.getQueCount(txtVill.Text, txtGroCode.Text, GWControl.SEASON);
            txtQueQty.Text = QueQty.ToString() + "/" + QCount;
            int.TryParse(txtAvailQty.Text, out AvilQty);
            int LeftQty = FQty - AvilQty - QueQty;
            if (LeftQty <= 0) { LeftQty = 0; }
            txtLeftQty.Text = LeftQty.ToString();
        }
        void SetSenvenDays(DateTime dt)
        {
            try
            {
                DateTime dtTo = dt.AddDays(7);
                DataTable dtData = objPressmud.getSevenDaySummary(dt.ToString("dd-MMM-yyyy"), dtTo.ToString("dd-MMM-yyyy"), GWControl.SEASON);
                int Counter = 1;
                for (DateTime i = dt.Date; i.Date <= dtTo.Date; i = i.AddDays(1))
                {
                    int _temp = 0;
                    DataRow[] drList = dtData.Select("DT=" + i.Date.ToString("yyyyMMdd"));
                    if (drList != null && drList.Length > 0)
                    {
                        string Qty = drList[0][1].ToString();
                        int.TryParse(Qty, out _temp);
                    }
                    string Remain = (GWControl.TOTAL_BOOKING_LIMIT_IN_QTLS_FOR_A_DATE - _temp).ToString();
                    string DateDis = i.ToString("dd/MM/yyyy");
                    if (Counter == 1)
                    {
                        lbldt1.Text = DateDis;
                        if (i.Date > EndDate.Date || getDayOff(i))
                        {
                            lbldtValue1.Text = "N/A";
                        }
                        else
                        {
                            lbldtValue1.Text = Remain;
                        }
                    }
                    else if (Counter == 2)
                    {
                        lbldt2.Text = DateDis;

                        if (i.Date > EndDate.Date || getDayOff(i))
                        {
                            lbldtValue2.Text = "N/A";
                        }
                        else
                        {
                            lbldtValue2.Text = Remain;
                        }
                    }
                    else if (Counter == 3)
                    {
                        lbldt3.Text = DateDis;

                        if (i.Date > EndDate.Date || getDayOff(i))
                        {
                            lbldtValue3.Text = "N/A";
                        }
                        else
                        {
                            lbldtValue3.Text = Remain;
                        }
                    }
                    else if (Counter == 4)
                    {
                        lbldt4.Text = DateDis;
                        lbldtValue4.Text = Remain;
                        if (i.Date > EndDate.Date || getDayOff(i))
                        {
                            lbldtValue4.Text = "N/A";
                        }
                        else
                        {
                            lbldtValue4.Text = Remain;
                        }
                    }
                    else if (Counter == 5)
                    {
                        lbldt5.Text = DateDis;
                        if (i.Date > EndDate.Date || getDayOff(i))
                        {
                            lbldtValue5.Text = "N/A";
                        }
                        else
                        {
                            lbldtValue5.Text = Remain;
                        }
                    }
                    else if (Counter == 6)
                    {
                        lbldt6.Text = DateDis;
                        if (i.Date > EndDate.Date || getDayOff(i))
                        {
                            lbldtValue6.Text = "N/A";
                        }
                        else
                        {
                            lbldtValue6.Text = Remain;
                        }
                    }
                    else if (Counter == 7)
                    {
                        lbldt7.Text = DateDis;
                        if (i.Date > EndDate.Date || getDayOff(i))
                        {
                            lbldtValue7.Text = "N/A";
                        }
                        else
                        {
                            lbldtValue7.Text = Remain;
                        }
                    }
                    Counter++;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtVill_DoubleClick(object sender, EventArgs e)
        {
            txtVillageHelp();
        }

        private void txtVill_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtVillageHelp();
            }
        }

        void txtVillageHelp()
        {
            DataTable dtVill = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT V_CODE,V_NAME FROM VILLAGE ORDER BY V_CODE", Constr.constr);
            helpdialog hvr = new helpdialog(dtVill, txtVill, 1);
            hvr.ShowDialog();
        }
        void txtGrowerHelp()
        {
            if (txtVillName.Text.Trim().Length > 0)
            {
                DataTable dtGrow = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT G_CODE,G_NAME,G_FATHER FROM GROWER WHERE G_VILL='" + txtVill.Text + "'  ORDER BY G_CODE", Constr.constr);
                helpdialog hvr = new helpdialog(dtGrow, txtGroCode, 1);
                hvr.ShowDialog();
            }
        }

        private void txtGroCode_DoubleClick(object sender, EventArgs e)
        {
            txtGrowerHelp();
        }

        private void txtGroCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtGrowerHelp();
            }
        }

        private void txtBookQty_Leave(object sender, EventArgs e)
        {
            if (txtBookQty.Text.Trim().Length > 0)
            {
                int BookQty, LeftQty;
                int.TryParse(txtBookQty.Text, out BookQty);
                int.TryParse(txtLeftQty.Text, out LeftQty);
                //if (BookQty > LeftQty)
                //{
                //    MessageBox.Show("BOOKING QTY SHOULD BE LESS THAN LEFT QTY");
                //    txtBookQty.Text = "";
                //    txtBookQty.Focus();
                //    return;
                //}
                if (BookQty > GWControl.MAXIMUM_BOOKED_QTY)
                {
                    MessageBox.Show("MAXIMUM BOOKING QTY:" + GWControl.MAXIMUM_BOOKED_QTY);
                    txtBookQty.Text = "";
                    txtBookQty.Focus();
                    return;
                }
                if (BookQty <= 0)
                {
                    MessageBox.Show("BOOKING QTY SHOULD BE GREATER THAN ZERO");
                    txtBookQty.Text = "";
                    txtBookQty.Focus();
                    return;
                }
                if (BookQty < GWControl.MINIMUM_BOOKED_QTY)
                {
                    MessageBox.Show("MINIMUM BOOKING QTY:" + GWControl.MINIMUM_BOOKED_QTY);
                    txtBookQty.Text = "";
                    txtBookQty.Focus();
                    return;
                }
            }
        }

        private void dtpDelvDate_ValueChanged(object sender, EventArgs e)
        {
            SetSenvenDays(dtpDelvDate.Value.Date);
        }
    }
}
