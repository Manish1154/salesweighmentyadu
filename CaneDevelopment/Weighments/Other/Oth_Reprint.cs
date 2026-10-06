using CaneDevelopment.Weighments;
using NFCcardreader;
using sql_san;
using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Classes.Weighment;
using VibrantLib.Speech;

namespace CaneDevelopment.Weighment.Other
{
    public partial class Oth_Reprint : SForm
    {
        OthPrint Oth = new OthPrint();
        public static Int64 TempPurchy = 0;
        VibrantLib.Server.Command cmd = new VibrantLib.Server.Command();
        #region Object Creation       
        OtherWeightment_BL objBL = new OtherWeightment_BL();
        #endregion
        #region Main Code
        private void GrossWeighment_Load(object sender, EventArgs e)
        {
            san_form1.start();
            txtTokenNo.Focus();
            btnPrint.Visible = false;
            btnExit.Visible = false;
        }
        DataRow drdata = null;
        private void txtTokenNo_Leave(object sender, EventArgs e)
        {
            if (txtTokenNo.Text.Trim() == "")
            {
                AllReset();
                return;
            }
            drdata = null;
            drdata = objBL.getDataForWeight(txtTokenNo.Text.Trim());
            if (drdata == null)
            {
                MessageBox.Show("THIS TOKEN NOT FOUND");
                txtTokenNo.Text = "";
                txtTokenNo.Focus();
                AllReset();
                return;
            }
            AllReset();
            decimal _GROSS, _TARE;
            decimal.TryParse(drdata["OTH_GROSS"].ToString(), out _GROSS);
            decimal.TryParse(drdata["OTH_TARE"].ToString(), out _TARE);
            txtItemCode.Text = drdata["IT_CODE"].ToString().Trim();
            txtItemName.Text = drdata["IT_DESC"].ToString().Trim();
            txtNarration.Text = drdata["OTH_NARRATION"].ToString().Trim();
            txtPartyName.Text = drdata["oth_party_name"].ToString().Trim();
            txt50kgBag.Text = drdata["OTH_50_BAGS"].ToString().Trim();
            txt100Kgbag.Text = drdata["OTH_100_BAGS"].ToString().Trim();
            txtDriverName.Text = drdata["oth_driver"].ToString().Trim();
            txtManualToken.Text = drdata["oth_ManualToken"].ToString().Trim();
            txtGWeight.Text = _GROSS.ToString();
            txtTWeight.Text = _TARE.ToString();
            txtTruck.Text = drdata["oth_Truck"].ToString().Trim();

            int Inout = 1;
            if (drdata["OTH_WMNT_TYPE"].ToString().ToLower() == "1")
            {
                Inout = 1;
            }
            else
            {
                Inout = 2;
            }


            if (GWControl.OTH_PARTY_MASTER_IMPLEMENT == 1)
            {
                txtPartyCode.Text = drdata["OTH_SUPPLIER"].ToString().Trim();
                txtPartyName.Text = objBL.getPartyName(txtPartyCode.Text.Trim(), Inout.ToString()).Trim();
                txtPartyCode.ReadOnly = false;
                txtPartyName.ReadOnly = true;
                txtAddress.Text = objBL.getPartyAddress(txtPartyCode.Text.Trim(), Inout.ToString());
            }
            else
            {
                txtPartyName.Text = drdata["OTH_PARTY_NAME"].ToString().Trim();
                txtAddress.Text = drdata["OTH_ADD"].ToString().Trim();
                txtPartyCode.ReadOnly = true;
                txtPartyName.ReadOnly = false;
            }
            if (drdata["OTH_WMNT_TYPE"].ToString() == "1")
            {
                cbWeightmentType.SelectedIndex = 0;
            }
            else
            {
                cbWeightmentType.SelectedIndex = 1;
            }
            int ISCANCEL;
            int.TryParse(drdata["OTH_CANCEL"].ToString(), out ISCANCEL);
            if (ISCANCEL > 0)
            {
                MessageBox.Show("THIS TOKEN ALREADEY CANCELED");
                txtTokenNo.Text = "";
                txtTokenNo.Focus();
                AllReset();
                return;
            }
        }

        private void txtTokenNo_TextChanged(object sender, EventArgs e)
        {
            AllReset();
        }

        #endregion
        #region SimpleEvent
        private bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtItemCode.Text == "")
            {
                errorProvider1.SetError(txtItemCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtItemName.Text == "")
            {
                errorProvider1.SetError(txtItemCode, "Enter Valid Center");
                isvalidate = false;
            }
            if (txtTokenNo.Text == "")
            {
                errorProvider1.SetError(txtTokenNo, "Cannot Be Blank");
                isvalidate = false;
            }
            if (cbWeightmentType.Text == "")
            {
                errorProvider1.SetError(cbWeightmentType, "Cannot Be Blank");
                isvalidate = false;
            }
            return isvalidate;
        }

        public void AllReset()
        {
            txtManualToken.Text = "";
            txtDriverName.Text = "";
            txtAddress.Text = "";
            txtItemCode.Text = "";
            txtItemName.Text = "";
            txtGWeight.Text = "";
            txtPartyName.Text = "";
            txtPartyCode.Text = "";
            txtNarration.Text = "";
            cbType.SelectedIndex = -1;
            txtTWeight.Text = "";
            txtTruck.Text = "";
            cbWeightmentType.SelectedIndex = -1;
        }



        private void button1_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                if (MessageBox.Show("Do You Want To Reprint ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    //SapTextWrite tw = new SapTextWrite();
                    //string msg = tw.AppendOtherWeightOnSap(txtTokenNo.Text.Trim());
                    //if (msg != "done")
                    //{
                    //    MessageBox.Show(msg);
                    //}
                    PrintImg _PRINT = new PrintImg(txtTokenNo.Text.Trim());
                    _PRINT.ShowDialog();

                    //if (GWControl.FACTORY_CODE == 99)
                    //{
                    //    PrintImg _PRINT = new PrintImg(txtTokenNo.Text.Trim());
                    //    _PRINT.ShowDialog();

                    //}
                    //else
                    //{
                    //    string Query = "SELECT * FROM VIEW_OTH_WEIGHT_PRINT where OTH_NO=" + txtTokenNo.Text.Trim();
                    //    DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                    //    if (PurchyData != null && PurchyData.Rows.Count == 0)
                    //    {
                    //        MessageBox.Show("Data Not Found");
                    //        return;
                    //    }
                    //    GWControl Ctrl = new GWControl();
                    //    Ctrl.GetPurchyData(52, PurchyData);


                    //}
                }
            }
        }

        public Oth_Reprint()
        {
            InitializeComponent();
        }
        #endregion
        #region  NotUsed
        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        private void savebtn1_Click(object sender, EventArgs e)
        {
            if (txtothNo.Text.Length > 0)
            {
                if (MessageBox.Show("Do You Want To Reprint ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    PrintImgGatePass _PRINT = new PrintImgGatePass(txtothNo.Text);
                    _PRINT.ShowDialog();
                }
            }
        }
        public void LoadData(string result)
        {
            if (result == "")
            {
                result = txtothNo.Text;
            }
            DataTable Set = Oth.OthPrinting(result);
            if (Set != null && Set.Rows.Count > 0)
            {
                lblprintdate.Text = DateTime.Now.ToString("dd-MM-yyyy");
                lbltime.Text = DateTime.Now.ToString("HH:mm tt");
                lblgetpass.Text = Set.Rows[0]["IT_DESC"].ToString();
                lblcontrolno.Text = Set.Rows[0]["Oth_No"].ToString();
                lbltokdate.Text = Convert.ToDateTime(Set.Rows[0]["OTH_TOKEN_DATE"]).ToString("dd-MMM-yyyy");
                lblvechicleno.Text = Set.Rows[0]["OTH_TRUCK"].ToString();
                lblcustomer.Text = Set.Rows[0]["OTH_SUPPLIER"].ToString();
                lblcustomername.Text = Set.Rows[0]["VD_NAME"].ToString();
                lblitem.Text = Set.Rows[0]["IT_DESC"].ToString();
                lblgrosswt.Text = Set.Rows[0]["OTH_GROSS"].ToString();
                lblgrossdate.Text = Convert.ToDateTime(Set.Rows[0]["OTH_GROSS_DATE"]).ToString("dd-MMM-yyyy");
                string GrossTime = DateTime.ParseExact(Set.Rows[0]["OTH_GROSS_TIME"].ToString(), "HHmm", System.Globalization.CultureInfo.InvariantCulture).ToString("hh:mm tt");
                lblgrosstime.Text = GrossTime;
                lbltarewt.Text = Set.Rows[0]["OTH_TARE"].ToString();
                lbltaredate.Text = Convert.ToDateTime(Set.Rows[0]["OTH_TARE_DATE"]).ToString("dd-MMM-yyyy");
                string TareTime = DateTime.ParseExact(Set.Rows[0]["OTH_TARE_TIME"].ToString(), "HHmm", System.Globalization.CultureInfo.InvariantCulture).ToString("hh:mm tt");
                lbltaretime.Text = TareTime;
                lblnetwt.Text = Set.Rows[0]["NETWT"].ToString();
                lblopr.Text = Set.Rows[0]["OTH_TARE_OPER"].ToString();
                lblsignoperator.Text = Set.Rows[0]["OTH_TARE_OPER"].ToString();
                string TokenFIMGName = Set.Rows[0]["OTH_TOK_FIMG"].ToString();
                string TokenBIMGName = Set.Rows[0]["OTH_TOK_BIMG"].ToString();
                string GrossFIMGName = Set.Rows[0]["OTH_GR_FIMG"].ToString();
                string GrossBIMGName = Set.Rows[0]["OTH_GR_BIMG"].ToString();
                string TareFIMGName = Set.Rows[0]["OTH_TR_FIMG"].ToString();
                string TareBIMGName = Set.Rows[0]["OTH_TR_BIMG"].ToString();
                if (TokenFIMGName.Length > 5)
                {
                    try
                    {
                        PTOKFI.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, TokenFIMGName));
                        PTOKFI.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                if (TokenBIMGName.Length > 5)
                {
                    try
                    {
                        PTOKBI.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, TokenBIMGName));
                        PTOKBI.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                if (GrossFIMGName.Length > 5)
                {
                    try
                    {
                        PGRFI.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, GrossFIMGName));
                        PGRFI.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                if (GrossBIMGName.Length > 5)
                {
                    try
                    {
                        PGRBI.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, GrossBIMGName));
                        PGRBI.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                if (TareFIMGName.Length > 5)
                {
                    try
                    {
                        PTRFI.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, TareFIMGName));
                        PTRFI.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                if (TareBIMGName.Length > 5)
                {
                    try
                    {
                        PTRBI.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, TareBIMGName));
                        PTRBI.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Bitmap bmp = new Bitmap(gboxPrint.Width, gboxPrint.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            gboxPrint.DrawToBitmap(bmp, new System.Drawing.Rectangle(0, 0, gboxPrint.Width, gboxPrint.Height));
            e.Graphics.DrawImage((System.Drawing.Image)bmp, 0, 0);
        }

        public void btnPrint_Click(object sender, EventArgs e)
        {
            gboxPrint.Visible = true;
            PrintDocument Pd = new PrintDocument();
            PrintPreviewDialog ppd = new PrintPreviewDialog();
            Pd.PrintPage += this.printDocument1_PrintPage;
            ppd.Document = Pd;
            Pd.PrinterSettings.Copies = 1;
            Pd.Print();
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            gboxPrint.Visible = false;
            btnExit.Visible = false;
            btnPrint.Visible = false;
        }

       

        private void txtTokenNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtHelp();
            }
        }
        private void txtHelp()
        {
            DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table("Select OTH_NO,OTH_TRUCK,format(OTH_TOKENDATETIME,'dd/MM/yyyy')TokenDate,CAST(OTH_GROSS*100 AS numeric(18, 0))GROSS,CAST(OTH_TARE*100 AS numeric(18, 0))TARE,CAST((CASE WHEN (oth_tare > 0 AND oth_gross > 0) THEN (oth_gross - oth_tare) ELSE 0 END) * 100 AS numeric(18, 0))NET from VIB_OTHER_CANE where OTH_TOKENDATETIME>= DATEADD(day, -7, GETDATE()) order by OTH_NO desc", Constr.constr);
            helpdialog hvr = new helpdialog(dtHelp, txtTokenNo, 1);
            hvr.ShowDialog();
        }

        private void txtTokenNo_DoubleClick(object sender, EventArgs e)
        {
            txtHelp();
        }
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        SmartCard smCard = new SmartCard();
        private void btn_cardpunch_Click(object sender, EventArgs e)
        {

            AllReset();
            bool IsConnected = false;
            string cardnumber = smCard.getCardNumber(out IsConnected);
            if (cardnumber.Length > 1)
            {
                string _CardNo = AssCardNo.GetCardNo(cardnumber);
                if (_CardNo == null || _CardNo == "")
                {
                    MessageBox.Show("INVALID CARD");
                }
                else
                {
                    string Tok = VibrantLib.Classes.oracle.OracleDb.get_String("Select OTH_NO from VIB_OTHER_CANE where  OTH_CARD_NO='" + _CardNo + "' order by OTH_NO desc", Constr.constr);
                    if (Tok.Length <= 0)
                    {
                        MessageBox.Show("Transaction Data Not Found!");
                        return;
                    }
                    txtTokenNo.Text = Tok;
                    txtTokenNo_Leave(null, null);


                }
            }
        }

        private void txtothNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void savebtn2_Click(object sender, EventArgs e)
        {
            if (txtExitGatePass.Text.Length > 0)
            {
                if (MessageBox.Show("Do You Want To Reprint ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    PrintImgExit _PRINT = new PrintImgExit(txtExitGatePass.Text);
                    _PRINT.ShowDialog();
                }
            }
        }
    }
}
