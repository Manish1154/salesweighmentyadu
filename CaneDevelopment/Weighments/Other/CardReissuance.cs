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
    public partial class CardReissuance : SForm
    {
        OthPrint Oth = new OthPrint();
        public static Int64 TempPurchy = 0;
        VibrantLib.Server.Command cmd = new VibrantLib.Server.Command();
        PurTokenCaneWt objToken = new PurTokenCaneWt();
        #region Object Creation       
        OtherWeightment_BL objBL = new OtherWeightment_BL();
        #endregion
        #region Main Code
        private void GrossWeighment_Load(object sender, EventArgs e)
        {
            san_form1.start();
            txtTokenNo.Focus();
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
                    SapTextWrite tw = new SapTextWrite();
                    string msg = tw.AppendOtherWeightOnSap(txtTokenNo.Text.Trim());
                    if (msg != "done")
                    {
                        MessageBox.Show(msg);
                    }


                    if (GWControl.FACTORY_CODE == 99)
                    {
                        PrintImg _PRINT = new PrintImg(txtTokenNo.Text.Trim());
                        _PRINT.ShowDialog();

                    }
                    else
                    {
                        string Query = "SELECT * FROM VIEW_OTH_WEIGHT_PRINT where OTH_NO=" + txtTokenNo.Text.Trim();
                        DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                        if (PurchyData != null && PurchyData.Rows.Count == 0)
                        {
                            MessageBox.Show("Data Not Found");
                            return;
                        }
                        GWControl Ctrl = new GWControl();
                        Ctrl.GetPurchyData(52, PurchyData);


                    }
                }
            }
        }

        public CardReissuance()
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
        OtherWmntQuery obj = new OtherWmntQuery();
        private void btn_cardpunch_Click(object sender, EventArgs e)
        {
            if (txtTokenNo.Text == "")
            {
                MessageBox.Show("Please Enter Token No");
                return;
            }
            if (txtTruck.Text == "")
            {
                MessageBox.Show("Please Enter Valid Token No");
                return;
            }
            int cardStatus = 7;
            decimal _gross = Convert.ToDecimal(txtGWeight.Text);
            decimal _Tare = Convert.ToDecimal(txtTWeight.Text);
            if (_gross > 0 && _Tare > 0)
            {
                MessageBox.Show("TRANSACTION ALREADY COMPLETED!!");
                return;
            }
            if (_gross > 0 || _Tare > 0)
            {
                cardStatus = 8;
            }

            bool IsConnected = false;
            string cardnumber = smCard.getCardNumber(out IsConnected);
            if (cardnumber.Length > 1)
            {
                string _CardNo = AssCardNo.GetCardNo(cardnumber);
                if (_CardNo == null || _CardNo == "")
                {
                    MessageBox.Show("INVALID CARD!!!");
                    return;
                }
                else
                {
                    int _CardStatus = objToken.CheckCardStatus(_CardNo);
                    if (_CardStatus != 0)
                    {
                        MessageBox.Show("This Card is Not Free!!!");
                        return;
                    }
                    if (MessageBox.Show("Do You Want To Reissue ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        string OTH_CARD_NO = VibrantLib.Classes.oracle.OracleDb.get_String("Select OTH_CARD_NO from VIB_OTHER_CANE where  OTH_NO=" + txtTokenNo.Text + "", Constr.constr);
                        if (OTH_CARD_NO== _CardNo)
                        {
                            MessageBox.Show("THIS IS SAME CARD!!!");
                            return;
                        }


                        bool IN = obj.Insert_Log(txtTokenNo.Text.Trim(), OTH_CARD_NO, _CardNo, Constr.currentuser, "OTH_CARD_NO");
                        string Query = @"update VIB_OTHER_CANE set OTH_CARD_NO='" + _CardNo + "' where OTH_NO="+txtTokenNo.Text+ ";  update cardnumber set sc_crd_run_status = "+ cardStatus + " where sc_number=" + _CardNo + "";
                        int Counta = VibrantLib.Classes.oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
                        if (Counta > 0)
                        {
                            MessageBox.Show("Done!!!");
                            txtTokenNo.Text = "";
                            return;
                        }                       
                    }

                }
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
