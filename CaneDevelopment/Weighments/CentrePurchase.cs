using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VibrantLib.Classes;


namespace CaneDevelopment.Weighments
{
    public partial class CentrePurchase : SForm
    {
         int TotPurchy = 0;
         decimal TotGross= 0;
         decimal TotTate = 0;
         decimal TotJoona = 0;
         decimal TotNet = 0;
         double TotPurchyAmount = 0;
        public CentrePurchase()
        {
            InitializeComponent();
        }
        VibrantLib.Classes.Weighment.CentrePurchase objCentrePurchase = new VibrantLib.Classes.Weighment.CentrePurchase();
        VibrantLib.Classes.Season season = new Season();
        VibrantLib.Classes.Center cent = new Center();
        VibrantLib.Classes.Clerks user = new Clerks();
        VibrantLib.Classes.Activity.IssuedInsert Issue = new VibrantLib.Classes.Activity.IssuedInsert();
        VibrantLib.Classes.Weighment.PurTare millpur = new VibrantLib.Classes.Weighment.PurTare();
        VibrantLib.Classes.Grower grower = new Grower();
        VibrantLib.Classes.Varity varity = new Varity();
        private void CentrePurchase_Load(object sender, EventArgs e)
        {
            
            san_form1.start();
            DateTime dt = Constr.getDateTime();
            String Day = (dt.Day.ToString().Length == 1 ? "0" + dt.Day.ToString() : dt.Day.ToString());
            String Month = (dt.Month.ToString().Length == 1 ? "0" + dt.Month.ToString() : dt.Month.ToString());
            String Year = dt.Year.ToString();
            mtbDate.Text = Day + "/" + Month + "/" + Year;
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
        private void txtCenterCode_TextChanged(object sender, EventArgs e)
        {
            txtCenterName.Text = "";
            txtMillPurchyNo.Text = "";
            txtIndentNo.Text = "";
            if (txtCenterCode.Text.Trim().Length > 0)
            {
                txtCenterName.Text = cent.GetOnlyCentreName(txtCenterCode.Text);//objCentrePurchase.getCentreName(txtCenterCode.Text.Trim());
                //DataRow dr = objCentrePurchase.getCentreClerk(txtCenterCode.Text.Trim());
                //if (dr != null)
                //{
                //    txtClerkCode.Text = dr["u_code"].ToString();
                //    txtClerkName.Text = dr["u_name"].ToString();
                //}
            }
        }
        private void mtbDate_Leave(object sender, EventArgs e)
        {
            DateTime dt = new DateTime();
            if (mtbDate.Text != "  /  /" && mtbDate.Text != "  -  -")
            {
                if (!DateTime.TryParseExact(mtbDate.Text, "dd/MM/yyyy", null, DateTimeStyles.None, out dt))
                {
                    MessageBox.Show("Please Enter Valid Date");
                    mtbDate.Focus();
                }
                else
                {
                    DateTime dtCurrent = Constr.getDateTime();
                    if (dt.Date > dtCurrent.Date)
                    {
                        MessageBox.Show("Date Should be Less than Equal to Today");
                        mtbDate.Text = "";
                        mtbDate.Focus();
                    }
                }
            }
        }

        private void txtClerkCode_TextChanged(object sender, EventArgs e)
        {
            txtClerkName.Text = "";
            if (txtClerkCode.Text.Trim().Length > 0)
            {
                txtClerkName.Text = user.GetClerkName(txtClerkCode.Text.Trim()); //objCentrePurchase.getCentreClerkName(txtClerkCode.Text.Trim());
            }
        }
        string grow = "", categ = "";
        private void txtIndentNo_Leave(object sender, EventArgs e)
        {
            long IndentNo;
            if (txtCenterName.Text.Trim().Length > 0)
            {
                if (txtIndentNo.Text.Trim().Length > 0)
                {
                    long.TryParse(txtIndentNo.Text.Trim(), out IndentNo);
                    if (IndentNo > 0)
                    {
                        //bool CheckIndent = objCentrePurchase.checkIndent(txtIndentNo.Text.Trim(), txtCenterCode.Text.Trim());
                        if (!Issue.CheckIndentValid(txtIndentNo.Text.Trim(),txtCenterCode.Text.Trim()))
                        {
                            MessageBox.Show("Invalid Indent no");
                            txtIndentNo.Text = "";
                            txtIndentNo.Focus();
                        }
                        else
                        {
                            DataRow dr = Issue.GetIndentData(txtIndentNo.Text.Trim()); //objCentrePurchase.getIndentData(txtIndentNo.Text.Trim());
                            if (dr != null)
                            {
                                txtVillCode.Text = dr["IS_VILL"].ToString();
                                txtVillName.Text = dr["v_name"].ToString();
                                txtModeOfSupp.Text = dr["IS_MODE"].ToString();
                                txtSuppName.Text = dr["md_name"].ToString();
                                grow = dr["IS_GROW"].ToString();
                                categ = dr["IS_CATEG"].ToString();
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Indent No Greater than Zero");
                        txtIndentNo.Text = "";
                        txtIndentNo.Focus();
                    }
                }
            }
            else
            {
                MessageBox.Show("Invalid Centre Code");
                txtCenterCode.Focus();
            }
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
            cbCateg.SelectedIndex = -1;
            txtVarietyCode.Text = "";
            txtVarietyName.Text = "";

        }


        private void txtMillPurchyNo_TextChanged(object sender, EventArgs e)
        {
            Reset();
            txtIndentNo.Text = "";
        }

        private void txtIndentNo_TextChanged(object sender, EventArgs e)
        {
            Reset();
        }

        private void txtMillPurchyNo_Leave(object sender, EventArgs e)
        {
            long Millno;
            if (txtMillPurchyNo.Text.Trim().Length > 0)
            {
                long.TryParse(txtMillPurchyNo.Text.Trim(), out Millno);
                if (Millno > 0)
                {
                    bool CheckMill = millpur.checkMillPurchy(txtMillPurchyNo.Text.Trim()); //objCentrePurchase.checkMillPurchy(txtMillPurchyNo.Text.Trim());
                    if (CheckMill)
                    {
                        MessageBox.Show("Mill Purchy No already Exists");
                        txtMillPurchyNo.Text = "";
                        txtMillPurchyNo.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Mill Purchy Greater than Zero");
                    txtMillPurchyNo.Text = "";
                    txtMillPurchyNo.Focus();
                }
            }
        }

        private void txtGrowerCode_Leave(object sender, EventArgs e)
        {
            cbCateg.Items.Clear();
            if (txtGrowerCode.Text.Trim().Length > 0)
            {
                if (txtGrowerCode.Text.Trim() == grow)
                {
                    DataRow dr = null; //grower.getGrowerData(txtVillCode.Text.Trim(),txtGrowerCode.Text.Trim()); //objCentrePurchase.getGrowerData(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim());
                    if (dr != null)
                    {
                        txtGrowerName.Text = dr["g_name"].ToString();
                        txtSoHo.Text = dr["g_father"].ToString();
                        string c = "";
                        if (categ.Trim().Length > 0)
                        {
                            c = categ.Substring(0, 1);
                        }
                        if (c == "1")
                        {
                            cbCateg.Items.Add("Early");
                            cbCateg.Items.Add("General");
                            cbCateg.Items.Add("Reject");
                            cbCateg.SelectedIndex = 0;
                        }
                        else if (c == "2")
                        {
                            cbCateg.Items.Add("General");
                            cbCateg.Items.Add("Reject");
                            cbCateg.SelectedIndex = 0;
                        }
                        else if (c == "3")
                        {
                            cbCateg.Items.Add("Reject");
                            cbCateg.SelectedIndex = 0;
                        }
                    }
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
            if (txtVillCode.Text.Trim().Length == 0)
            {
                if (txtGrowerCode.Text != "")
                {
                    txtGrowerCode.Text = "";
                    if (txtIndentNo.Text.Trim().Length == 0)
                    {
                        MessageBox.Show("Please Enter Indent Value");                       
                        txtIndentNo.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Please Enter Valid Indent");
                        txtIndentNo.Focus();
                    }
                }
            }

        }
        long millPurchy = 0;
        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (validate())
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
                    TotGross += Convert.ToDecimal(txtGrossWt.Text.Trim());
                    TotTate += Convert.ToDecimal(txtTareWt.Text.Trim());
                    TotJoona += joona;
                    joona = joona * 100;
                    joona = Math.Round(joona);
                    joona = joona / 100;
                    txtJoonaWt.Text = joona.ToString();
                    NetWt = Convert.ToDecimal(txtGrossWt.Text.Trim()) - Convert.ToDecimal(txtTareWt.Text.Trim()) - joona;
                    NetWt = TruncateDecimal(NetWt, 2);
                    TotNet += NetWt;
                    txtFinalWt.Text = NetWt.ToString();
                    DataTable dt3 = season.GetCentreRate();
                    string SMPAmt = "0"; string TotalAmt = "0";
                    if (cbCateg.Text.ToUpper() == "EARLY")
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
                    else if (cbCateg.Text.ToUpper() == "GENERAL")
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
                    else if (cbCateg.Text.ToUpper() == "REJECTED")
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
                    string AddiAmt = (Convert.ToDouble(txtPurchyAmount.Text) - Convert.ToDouble(SMPAmount)).ToString();                                       
                    DateTime dt = new DateTime();
                    DateTime.TryParseExact(mtbDate.Text, "dd/MM/yyyy", null, DateTimeStyles.None, out dt);
                    string Soc = "";// grower.GetSocietyFromGrower(txtVillCode.Text.Trim(),txtGrowerCode.Text.Trim());
                    objCentrePurchase.start(txtMillPurchyNo.Text.Trim(), txtIndentNo.Text.Trim(), txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim(), gross, tare, joona, NetWt, SMPAmount, PurAmount, AddiAmt, txtCenterCode.Text.Trim(), txtClerkCode.Text.Trim(), txtShift.Text.Trim(), dt, Soc, txtModeOfSupp.Text.Trim(), lblCaneType.Text.Trim(), txtVarietyCode.Text.Trim());
                    if (objCentrePurchase.insert())
                    {
                        objCentrePurchase.UpdateIssued(txtIndentNo.Text.Trim());
                        MessageBox.Show("Data Inserted Successfully");
                        millPurchy = Convert.ToInt64(txtMillPurchyNo.Text.Trim());
                        millPurchy++;                        
                        txtMillPurchyNo.Text = millPurchy.ToString();
                        txtIndentNo.Text = "";
                        txtIndentNo.Focus();
                        TotPurchy++;
                        TotPurchyAmount += PurAmount;
                        
                    }
                    else
                    {
                        MessageBox.Show("Data Not Inserted");
                    }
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
            if (txtMillPurchyNo.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtMillPurchyNo, "Please Enter Value");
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
                    if (cbCateg.Text.ToUpper() == "EARLY")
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
                    else if (cbCateg.Text.ToUpper() == "GENERAL")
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
                    else if (cbCateg.Text.ToUpper() == "REJECTED")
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
            if (cbCateg.Text.ToUpper() == "EARLY")
            {
                lblCaneType.Text = "1";  
            }
            else if (cbCateg.Text.ToUpper() == "GENERAL")
            {
                lblCaneType.Text = "2"; 
            }
            else if (cbCateg.Text.ToUpper() == "REJECTED")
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
            if(e.KeyCode==Keys.F1)
            {
                string gate = season.getSeasonGateCode();
                helpdialog dialog = new helpdialog(cent.getCentreCodeName(gate), txtCenterCode, 1);
                dialog.ShowDialog();
            }
        }

        private void txtVarietyCode_TextChanged(object sender, EventArgs e)
        {
            txtVarietyName.Text = "";
            if (txtVarietyCode.Text.Trim().Length > 0)
            {
                txtVarietyName.Text = varity.get_Variety_name(lblCaneType.Text.Trim());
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

        

        
       
    }
}
