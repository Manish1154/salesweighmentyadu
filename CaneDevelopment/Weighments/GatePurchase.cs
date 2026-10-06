using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VibrantLib.Classes;


namespace CaneDevelopment.Weighments
{
    public partial class GatePurchase : SForm
    {
        int TotPurchy = 0;
        decimal TotGross = 0;
        decimal TotTate = 0;
        decimal TotJoona = 0;
        decimal TotNet = 0;
        double TotPurchyAmount = 0;
        VibrantLib.Classes.Weighment.Tare ttare = new VibrantLib.Classes.Weighment.Tare();
        VibrantLib.Classes.Weighment.PurTare Tare = new VibrantLib.Classes.Weighment.PurTare();
        VibrantLib.Classes.Weighment.PurTokenCaneWt token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.Season season = new Season();
        VibrantLib.Classes.Weighment.PurTare tare = new VibrantLib.Classes.Weighment.PurTare();

        public GatePurchase()
        {
            InitializeComponent();
        }
        VibrantLib.Classes.Weighment.CentrePurchase objCentrePurchase = new VibrantLib.Classes.Weighment.CentrePurchase();
        private void CentrePurchase_Load(object sender, EventArgs e)
        {

            san_form1.start();
            //DateTime dt = Constr.getDateTime();
            //String Day = (dt.Day.ToString().Length == 1 ? "0" + dt.Day.ToString() : dt.Day.ToString());
            //String Month = (dt.Month.ToString().Length == 1 ? "0" + dt.Month.ToString() : dt.Month.ToString());
            //String Year = dt.Year.ToString();
            //mtbDate.Text = Day + "/" + Month + "/" + Year;
            txtClerkCode.Text = Constr.currentuser;
            #region Calculate the shift
            txtShift.Text = "";// Constr.GetShift().ToString();
            #endregion
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtFinalWt_Click(object sender, EventArgs e)
        {
            TextBox t = (TextBox)sender;
            t.SelectAll();
        }

        private void mtbDate_Leave(object sender, EventArgs e)
        {
            //DateTime dt = new DateTime();
            //if (mtbDate.Text != "  /  /" && mtbDate.Text != "  -  -")
            //{
            //    if (!DateTime.TryParseExact(mtbDate.Text, "dd/MM/yyyy", null, DateTimeStyles.None, out dt))
            //    {
            //        MessageBox.Show("Please Enter Valid Date");
            //        mtbDate.Focus();
            //    }
            //    else
            //    {
            //        DateTime dtCurrent = Constr.getDateTime();
            //        if (dt.Date > dtCurrent.Date)
            //        {
            //            MessageBox.Show("Date Should be Less than Equal to Today");
            //            mtbDate.Text = "";
            //            mtbDate.Focus();
            //        }
            //    }
            //}
        }

        private void txtClerkCode_TextChanged(object sender, EventArgs e)
        {
            txtClerkName.Text = "";
            if (txtClerkCode.Text.Trim().Length > 0)
            {
                txtClerkName.Text = new VibrantLib.Classes.Clerks().GetUserName(txtClerkCode.Text.Trim());
            }
        }

        // Globel variables

        string grow = "", categ = "";
        VibrantLib.Classes.Weighment.PurGross Gross = new VibrantLib.Classes.Weighment.PurGross();
        VibrantLib.Classes.Weighment.TGT tgt = new VibrantLib.Classes.Weighment.TGT();
        VibrantLib.Classes.Weighment.PurTokenCaneWt tok = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        string MaxWt = "0.00"; string MinWt = "0.00", lBillNo, HologramNo, Trollyno;
        string tokNO = ""; string Tokcrby = ""; string tokshift = ""; string tokkattano = ""; DateTime tokDatetime; string TokCentre = ""; string TokAlt_Cen = ""; string TokCounterNo = ""; string TokImage = ""; string TokCaneQuality = ""; string TokCanePRA = ""; DateTime TokDDate; string BDCD = "";




        private void txtIndentNo_Leave(object sender, EventArgs e)
        {
            long IndentNo;
            AllReset();
            DataTable dt = Tare.GetIndentsInfo(txtIndentNo.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                //IS_NO, , , IS_CATEG, IS_FTN, IS_COL, IS_MODE, IS_CENTRE, IS_STATUS, IS_REVAL, IS_IS_DT, IS_DS_DT, IS_SRNO, IS_TYPE, IS_CAL_NO, IS_LFLAG, IS_OLDNO, IS_IS_NO, is_TfrFlag, IS_OPRLOG, is_cont_cd, is_backup_trf, is_indsr, Is_FactReq_Centre, IS_HHT, IS_MSG_FLAG, is_candate, is_alt_cn, is_tag, IS_TAG_DATE, IS_SheetNo, IS_Print_Flag, IS_Pur_Serial, Is_Backlog, is_variety, IS_HologramEna, IS_CancelDate, IS_CancelBy, IS_Cr_By, IS_up_by, IS_Cr_Date, IS_up_Date, unit, IS_RowNo, isweb
                canecategorycode.Text = dt.Rows[0]["IS_CATEG"].ToString();
               
                #region token to gross diffrence time check
               
                if (true)
                {

                    txtVillCode.Text = dt.Rows[0]["IS_VILL"].ToString();
                    txtGrowerCode.Text = dt.Rows[0]["IS_GROW"].ToString();
                    txtVarietyCode.Text ="0";
                    txtModeOfSupp.Text = dt.Rows[0]["IS_MODE"].ToString();
                    canecategorycode.Text = dt.Rows[0]["IS_CATEG"].ToString();
                    CmbCaneCategory.Text = canecategorycode.Text == "1" ? "Early" : (canecategorycode.Text == "2" ? "General" : "Rejected");                   
                    tokNO = "999";
                    Tokcrby = "999";                    
                    TokCentre = dt.Rows[0]["is_Alt_cn"].ToString();
                    txtCenterCode.Text = TokCentre;
                    TokAlt_Cen = TokCentre;
                    TokCounterNo = "9";                    
                    //DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
                    //if (CDate.TimeOfDay > DateTime.Parse(dt1.Rows[0]["S_CheDateTime"].ToString()).TimeOfDay)
                    //{
                    //    mtbDate.Value = CDate;
                    //}
                    //else
                    //{
                    //    CDate = CDate.AddDays(-1);
                    //    mtbDate.Value = CDate;
                    //}
                    //string tim = CDate.ToString("HH");
                    //string ad = dt1.Rows[0]["S_ShiftStartTime"].ToString().Substring(0, 2);
                    //dt1.Rows[0]["Time"] = ad;
                    //int c = Convert.ToInt32(tim) - Convert.ToInt32(dt1.Rows[0]["Time"].ToString());
                    //int a = Convert.ToInt32(c) / Convert.ToInt32(dt1.Rows[0]["S_ShiftHour"].ToString());
                    //if (c < 0)
                    //{
                    //    txtShift.Text = "C";
                    //}
                    //else if (a < 1)
                    //{
                    //    txtShift.Text = "A";
                    //}
                    //else if (a < 2)
                    //{
                    //    txtShift.Text = "B";
                    //}
                    //else if (a < 3)
                    //{
                    //    txtShift.Text = "C";
                    //}
                    //DateTime cr = mtbDate.Value;
                    //dtpGrossTime.Value = cr.AddMinutes(-40);
                    //dtpTareTime.Value = mtbDate.Value;
                    ////string tokenimagepath=@""+Path.Combine(cmd.downloadserverpath, dt.Rows[0]["T_ImageName"].ToString());
                    ////pictureBox2.Image = Image.FromStream(cmd.CopyServerToLocal(cmd.downloadserverpath, dt.Rows[0]["T_ImageName"].ToString()));
                    ////pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                else
                {
                    MessageBox.Show("Token To Gross Time Diffrence Not Followed");
                }
                #endregion

            }
            else
            {
                //MessageBox.Show("This Token No is Not Valid");
                //txtTokenNo.Text = "";
                //txtTokenNo.Focus();
                //AllReset();
                return;

            }
        }

        private void AllReset()
        {
            //throw new NotImplementedException();
        }
        void Reset()
        {
            txtVillCode.Text = "";
            txtVillName.Text = "";
            txtGrowerCode.Text = "";
            txtGrowerName.Text = "";
            txtSoHo.Text = "";
            txtModeOfSupp.Text = "";
            txtSuppName.Text = "";
            txtGrossWt.Text = "";
            txtTareWt.Text = "";
            txtFinalWt.Text = "";
            txtPurchyAmount.Text = "";
            txtJoonaWt.Text = "";
            txtVarietyCode.Text = "";
            txtVarietyName.Text = "";
            CmbCaneCategory.Text = "";
            txtCenterCode.Text = "";

        }


        private void txtMillPurchyNo_TextChanged(object sender, EventArgs e)
        {
            //Reset();
            //txtIndentNo.Text = "";
        }

        private void txtIndentNo_TextChanged(object sender, EventArgs e)
        {
            Reset();
        }



        private void txtGrowerCode_Leave(object sender, EventArgs e)
        {

            if (txtGrowerCode.Text.Trim().Length > 0)
            {
                if (txtGrowerCode.Text.Trim() == grow)
                {

                }
                else
                {
                    MessageBox.Show("Grower Not Match");
                    txtGrowerCode.Text = "";
                    txtGrowerCode.Focus();
                }
            }
        }

        private void txtGrowerCode_TextChanged(object sender, EventArgs e)
        {
            txtGrowerName.Text = "";
            txtSoHo.Text = "";
            if (txtVillCode.Text.Trim().Length > 0 && txtGrowerCode.Text.Length > 0)
            {

                VibrantLib.Classes.Grower grower = new Grower();
                txtGrowerName.Text = "";//grower.get_Grower_nameVill(txtGrowerCode.Text.Trim(),txtVillCode.Text.Trim());
                txtSoHo.Text = "";// grower.get_Grower_FnameVill(txtGrowerCode.Text.Trim(), txtVillCode.Text.Trim());
            }

        }
        long millPurchy = 0;
        private string TotalRate;
        private string CardNo;
        private string BillNo;
        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                decimal gross, tare;
                decimal.TryParse(txtGrossWt.Text.Trim(), out gross);
                decimal.TryParse(txtTareWt.Text.Trim(), out tare);

                string Rate = "";
                if (txtTareWt.Text.Trim() != "0" && txtTareWt.Text.Trim() != "")
                {
                    if (validate())
                    {
                    newTareSlip:
                        string SMPAmount = "0", AddiAmt = "0", BAmt = "0";
                        if (false)
                        {                            
                        }
                        else
                        {
                            //FImagName = txtIndent.Text + "-" + dtpDate.Value.ToString("yyyyMMdd_HHmmss") + "TF.bmp";
                            //BImagName = txtIndent.Text + "-" + dtpDate.Value.ToString("yyyyMMdd_HHmmss") + "TB.bmp";
                            //string Wt = new DataWork().gettextdata("Select S_SetTareWtDiff from Season");
                            //if (Wt == null || Wt == "")
                            //{
                            //    Wt = "0";
                            //}
                            //string PrToken = new DataWork().gettextdata("Select M_TARE from MILL_PUR where ID=(select MAX(ID) from MILL_PUR where M_CounterNo='" + txtCounterNo.Text + "')");
                            //if (PrToken != null && PrToken != "")
                            //{
                            //    Double diff = (Convert.ToDouble(txtTareWt.Text) - Convert.ToDouble(PrToken)) * 100;
                            //    Double DWT = Convert.ToDouble(Wt);
                            //    if (diff >= DWT || (diff + DWT) <= 0)
                            //    {
                            //    }
                            //    else
                            //    {
                            //        speaker.Speak(@"WAV\VechilWeighted.wav");
                            //        //AllReset();
                            //        //txtGrossSlipNo.Text = "";
                            //        //txtGrossSlipNo.Focus();
                            //        return;
                            //    }
                            //}
                            //string max = tgt.GetTareTGTNumber();
                            //if (max == null || max == "")
                            //{
                            //    Int32 trno = 0;
                            //    txtTareSlipNo.Text = season.GetSeasonTareSlipNo();
                            //    if (txtTareSlipNo.Text == "")
                            //    {
                            //        txtTareSlipNo.Text = "1";
                            //    }
                            //    else
                            //    {
                            //        trno = Convert.ToInt32(txtTareSlipNo.Text);
                            //        trno++;
                            //        txtTareSlipNo.Text = trno.ToString();
                            //    }
                            //}
                            //else
                            //{

                            //    int a = 0;
                            //    a = Convert.ToInt32(max);
                            //    a++;
                            //    txtTareSlipNo.Text = a.ToString();
                            //}
                            if (canecategorycode.Text.Trim() != "0")
                            {
                                DataTable dt3 = null; //season.GetCaneRate();
                                string SMPAmt = "0"; string TotalAmt = "0";
                                if (CmbCaneCategory.Text.ToUpper() == "EARLY")
                                {
                                    if (dt3.Rows[0]["S_GMEarlySMPRate"].ToString() != null && dt3.Rows[0]["S_GMEarlySMPRate"].ToString() != "")
                                    {
                                        SMPAmt = dt3.Rows[0]["S_GMEarlySMPRate"].ToString();
                                    }
                                    if (dt3.Rows[0]["S_GMEarlyTotRate"].ToString() != null && dt3.Rows[0]["S_GMEarlyTotRate"].ToString() != "")
                                    {
                                        TotalAmt = dt3.Rows[0]["S_GMEarlyTotRate"].ToString();
                                    }
                                }
                                else if (CmbCaneCategory.Text.ToUpper() == "GENERAL")
                                {
                                    if (dt3.Rows[0]["S_GMGenSMPRate"].ToString() != null && dt3.Rows[0]["S_GMGenSMPRate"].ToString() != "")
                                    {
                                        SMPAmt = dt3.Rows[0]["S_GMGenSMPRate"].ToString();
                                    }
                                    if (dt3.Rows[0]["S_GMGenTotRate"].ToString() != null && dt3.Rows[0]["S_GMGenTotRate"].ToString() != "")
                                    {
                                        TotalAmt = dt3.Rows[0]["S_GMGenTotRate"].ToString();
                                    }
                                }
                                else if (CmbCaneCategory.Text.ToUpper() == "REJECTED")
                                {
                                    if (dt3.Rows[0]["S_GMRejSMPRate"].ToString() != null && dt3.Rows[0]["S_GMRejSMPRate"].ToString() != "")
                                    {
                                        SMPAmt = dt3.Rows[0]["S_GMRejSMPRate"].ToString();
                                    }
                                    if (dt3.Rows[0]["S_GMRejTotRate"].ToString() != null && dt3.Rows[0]["S_GMRejTotRate"].ToString() != "")
                                    {
                                        TotalAmt = dt3.Rows[0]["S_GMRejTotRate"].ToString();
                                    }
                                }
                                Rate = TotalAmt;
                                TotalRate = TotalAmt;
                                Double PurAmount = 0;
                                PurAmount = Convert.ToDouble(txtFinalWt.Text) * Convert.ToDouble(SMPAmt);
                                SMPAmount = PurAmount.ToString();
                                PurAmount = Convert.ToDouble(txtFinalWt.Text) * Convert.ToDouble(TotalAmt);
                                txtPurchyAmount.Text = PurAmount.ToString();
                                PurAmount = Convert.ToDouble(txtPurchyAmount.Text) - Convert.ToDouble(SMPAmount);
                                AddiAmt = PurAmount.ToString();
                                //PurAmount = Convert.ToDouble(txtFinalWt.Text) * Convert.ToDouble(BDCDRate);
                                //BAmt = PurAmount.ToString();
                                //if (new DataWork().update("update MILL_PUR set M_SMP_AMT='" + SMPAmount + "',M_AMOUNT='" + txtPurchyAmount.Text + "' ,M_ADDI_AMT='" + AddiAmt + "',M_PAYABLE=" + BAmt + "  where M_GrossSlipNo='" + txtGrossSlipNo.Text + "'"))
                                //{

                                //}
                            }

                            if (Convert.ToDecimal(txtTareWt.Text.Trim()) >= Convert.ToDecimal(txtGrossWt.Text.Trim()))
                            {
                                MessageBox.Show("Tare weight is grater the gross weight");
                                return;
                            }
                            //else if (Convert.ToDecimal(MinWt) > Convert.ToDecimal(txtTareWt.Text.Trim()))
                            //{
                            //    speaker.Speak(@"WAV\less weight.wav");
                            //    soundlavel = 0;
                            //    return;
                            //}
                        }
                        //using (OracleTransaction trans = Constr.TransCon.BeginTransaction())
                        //{
                        //    try
                        //    {

                        // get max gross tgt value and insert new in tgt                                              
                        Tare.StartTemp(txtIndentNo.Text, mtbDate.Value, TokAlt_Cen, txtShift.Text, "0", txtVillCode.Text, txtGrowerCode.Text, canecategorycode.Text, txtModeOfSupp.Text, txtGrossWt.Text, txtJoonaWt.Text, txtFinalWt.Text, txtTareWt.Text, BillNo, HologramNo, txtPurchyAmount.Text, txtTareSlipNo.Text.Trim(), SMPAmount, "", "", txtCenterCode.Text, TokCaneQuality, TokCanePRA, Trollyno, tokNO,
                                TokCounterNo, Tokcrby, tokshift, tokkattano, tokDatetime, TokImage, txtShift.Text, txtClerkCode.Text, "0", dtpGrossTime.Value, "", "", txtVarietyCode.Text, CardNo, "0", "0", TokDDate, BDCD, AddiAmt, BAmt);
                        if (Tare.insert())
                        {
                            MessageBox.Show("Added Successfully");
                            Reset();

                        }
                        else
                        {
                            //if (((SqlException)Tare.dataException).Number == 2627)
                            //{
                            //    goto newTareSlip;
                            //}
                        }
                       
                    }
                }
                else
                {
                    //MessageBox.Show("Please Wait");
                }
            }
        }

        private bool validate()
        {
            errorProvider1.Clear();
            bool isvalid = true;
            if (txtCenterCode.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtCenterCode, "Please Enter Value");
            }
            if (txtCenterName.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtCenterCode, "Please Enter valid Value");
            }
            if (mtbDate.Text == "  /  /" || mtbDate.Text == "  -  -")
            {
                isvalid = false;
                errorProvider1.SetError(mtbDate, "Please Enter  Value");
            }
            if (txtShift.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtShift, "Please Enter Value");
            }
            if (txtClerkCode.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtCenterCode, "Centre Clerk Not Found");
            }

            if (txtIndentNo.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtIndentNo, "Please Enter Value");
            }
            if (txtVillCode.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtIndentNo, "Please Enter Valid Value");
            }
            if (txtGrowerCode.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtGrowerCode, "Please Enter Value");
            }
            if (txtGrowerName.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtGrowerCode, "Please Enter Valid Value");
            }
            if (txtGrossWt.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtGrossWt, "Please Enter Value");
            }
            if (txtTareWt.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtTareWt, "Please Enter Value");
            }
            if (txtJoonaWt.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtJoonaWt, "Please Enter Value");
            }
            if (txtFinalWt.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtFinalWt, "Please Enter Value");
            }
            if (txtPurchyAmount.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtPurchyAmount, "Please Enter Value");
            }
            return isvalid;
        }

        private void txtTareWt_Leave(object sender, EventArgs e)
        {
            if (txtTareWt.Text.Length > 0)
            {
                decimal gross, tare;
                decimal.TryParse(txtGrossWt.Text.Trim(), out gross);
                decimal.TryParse(txtTareWt.Text.Trim(), out tare);
                if (tare > 0 && tare >= gross)
                {
                    MessageBox.Show("Tare Value Not Valid");
                    txtTareWt.Text = "";
                    txtTareWt.Focus();
                }
                else
                {
                    string TotalRate = "0";
                    string SMPAmount = "0";
                    decimal joona = 0, NetWt = 0;
                    joona = (Convert.ToDecimal(txtGrossWt.Text.Trim()) - Convert.ToDecimal(txtTareWt.Text.Trim())) / 100;
                    joona = joona * 100;
                    joona = Math.Round(joona);
                    joona = joona / 100;
                    txtJoonaWt.Text = joona.ToString();
                    NetWt = Convert.ToDecimal(txtGrossWt.Text.Trim()) - Convert.ToDecimal(txtTareWt.Text.Trim()) - joona;
                    NetWt = TruncateDecimal(NetWt, 2);
                    txtFinalWt.Text = NetWt.ToString();
                    DataTable dt3 = season.GetCentreRate();
                    string SMPAmt = "0"; string TotalAmt = "0";
                    if (CmbCaneCategory.Text.ToUpper() == "EARLY")
                    {
                        if (dt3.Rows[0]["S_CMEarlySMPRate"].ToString() != null && dt3.Rows[0]["S_CMEarlySMPRate"].ToString() != "")
                        {
                            SMPAmt = dt3.Rows[0]["S_CMEarlySMPRate"].ToString();
                        }
                        if (dt3.Rows[0]["S_CMEarlyTotalRate"].ToString() != null && dt3.Rows[0]["S_CMEarlyTotalRate"].ToString() != "")
                        {
                            TotalAmt = dt3.Rows[0]["S_CMEarlyTotalRate"].ToString();
                        }
                    }
                    else if (CmbCaneCategory.Text.ToUpper() == "GENERAL")
                    {
                        if (dt3.Rows[0]["S_CMGenSMPRate"].ToString() != null && dt3.Rows[0]["S_CMGenSMPRate"].ToString() != "")
                        {
                            SMPAmt = dt3.Rows[0]["S_CMGenSMPRate"].ToString();
                        }
                        if (dt3.Rows[0]["S_CMGenTotRate"].ToString() != null && dt3.Rows[0]["S_CMGenTotRate"].ToString() != "")
                        {
                            TotalAmt = dt3.Rows[0]["S_CMGenTotRate"].ToString();
                        }
                    }
                    else if (CmbCaneCategory.Text.ToUpper() == "REJECTED")
                    {
                        if (dt3.Rows[0]["S_CMRejSMPRate"].ToString() != null && dt3.Rows[0]["S_CMRejSMPRate"].ToString() != "")
                        {
                            SMPAmt = dt3.Rows[0]["S_CMRejSMPRate"].ToString();
                        }
                        if (dt3.Rows[0]["S_CMRejTotRate"].ToString() != null && dt3.Rows[0]["S_CMRejTotRate"].ToString() != "")
                        {
                            TotalAmt = dt3.Rows[0]["S_CMRejTotRate"].ToString();
                        }
                    }
                    TotalRate = TotalAmt;
                    Double PurAmount = 0;
                    PurAmount = Convert.ToDouble(txtFinalWt.Text) * Convert.ToDouble(SMPAmt);
                    SMPAmount = PurAmount.ToString();
                    PurAmount = Convert.ToDouble(txtFinalWt.Text) * Convert.ToDouble(TotalAmt);
                    Decimal t = Convert.ToDecimal(PurAmount);
                    t = TruncateDecimal(t, 2);
                    txtPurchyAmount.Text = t.ToString();
                    PurAmount = Convert.ToDouble(txtPurchyAmount.Text) - Convert.ToDouble(SMPAmount);
                    string AddiAmt = PurAmount.ToString();
                }
            }
        }
        public decimal TruncateDecimal(decimal value, int precision)
        {
            decimal step = (decimal)Math.Pow(10, precision);
            int tmp = (int)Math.Truncate(step * value);
            return tmp / step;
        }

        private void txtGrossWt_Leave(object sender, EventArgs e)
        {
            if (txtTareWt.Text.Length > 0)
            {
                decimal gross;
                decimal.TryParse(txtGrossWt.Text.Trim(), out gross);
                if (gross == 0)
                {
                    MessageBox.Show("Gross Value Not Valid");
                    txtGrossWt.Text = "";
                    txtGrossWt.Focus();
                }
            }
        }

        private void cbCateg_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtGrossWt.Text = "";
            txtTareWt.Text = "";
            txtJoonaWt.Text = "";
            txtFinalWt.Text = "";
            txtPurchyAmount.Text = "";
            lblCaneType.Text = "";
            if (CmbCaneCategory.Text.ToUpper() == "EARLY")
            {
                lblCaneType.Text = "1";
            }
            else if (CmbCaneCategory.Text.ToUpper() == "GENERAL")
            {
                lblCaneType.Text = "2";
            }
            else if (CmbCaneCategory.Text.ToUpper() == "REJECTED")
            {
                lblCaneType.Text = "3";
            }


        }

        private void txtGrossWt_TextChanged(object sender, EventArgs e)
        {
            txtTareWt.Text = "";
            txtJoonaWt.Text = "";
            txtFinalWt.Text = "";
            txtPurchyAmount.Text = "";
        }

        private void txtCenterCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                string gate = objCentrePurchase.get_text_data("Select top 1 S_SGT_Cd from Season");
                helpdialog dialog = new helpdialog("Select c_code,c_name from Centre where c_code =" + gate + "", txtCenterCode, 1);
                dialog.ShowDialog();
            }
        }

        private void txtVarietyCode_TextChanged(object sender, EventArgs e)
        {
            txtVarietyName.Text = "";
            if (txtVarietyCode.Text.Trim().Length > 0)
            {
                txtVarietyName.Text = objCentrePurchase.getVariety(txtVarietyCode.Text.Trim());
            }

        }

        private void btnList_Click(object sender, EventArgs e)
        {/*
          int TotPurchy = 0;
         decimal TotGross= 0;
         decimal TotTate = 0;
         decimal TotJoona = 0;
         decimal TotNet = 0;
         double TotPurchyAmount = 0;
          */
            EntrySummary sm = new EntrySummary();
            sm.ShowDialog();
        }

        private void txtVillCode_TextChanged(object sender, EventArgs e)
        {
            if (txtVillCode.Text.Length > 0)
            {
                VibrantLib.Classes.Village village = new Village();
                txtVillName.Text = village.get_village_Name(txtVillCode.Text.Trim());
            }
        }

        private void txtCenterCode_TextChanged(object sender, EventArgs e)
        {
            if (txtCenterCode.Text.Length > 0)
            {
                VibrantLib.Classes.Center center = new Center();
                txtCenterName.Text = center.get_CentreName(txtCenterCode.Text.Trim());
            }
        }

        private void txtTareWt_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtModeOfSupp_TextChanged(object sender, EventArgs e)
        {
            if (txtModeOfSupp.Text.Length > 0)
            {
                VibrantLib.Classes.ModeOfSupply modeofsupply = new ModeOfSupply();
                txtSuppName.Text = modeofsupply.getModeName(txtModeOfSupp.Text.Trim());
            }
        }

        private void dtpGrossTime_ValueChanged(object sender, EventArgs e)
        {

            //VibrantLib.Classes.Weighment.Gross gross = new VibrantLib.Classes.Weighment.Gross();
            //DateTime lastgrosstime = gross.GetLastGrossDatetime();
            //double totalminute = dtpGrossTime.Value.Subtract(lastgrosstime).TotalMinutes;
            //if (!(totalminute > 2))
            //{
            //    dtpGrossTime.Value.AddMinutes(2);
            //}
            //dtpTareTime.MinDate = dtpGrossTime.Value.AddMinutes(30);
        }

        private void dtpTareTime_ValueChanged(object sender, EventArgs e)
        {
            //DateTime lasttatetime = tare.GetLastTareDateTime();
            //if (!(dtpGrossTime.Value.Subtract(lasttatetime).TotalMinutes > 2))
            //{
            //    dtpTareTime.Value.AddMinutes(2);
            //}
        }


    }
}
