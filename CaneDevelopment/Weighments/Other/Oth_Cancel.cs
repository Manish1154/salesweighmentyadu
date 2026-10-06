using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Classes.Weighment;

namespace CaneDevelopment.Weighment.Other
{
    public partial class Oth_Cancel : SForm
    {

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
            txt50kgBag.Text = drdata["OTH_50_BAGS"].ToString().Trim();
            txt100Kgbag.Text = drdata["OTH_100_BAGS"].ToString().Trim();
            txtCanRemark.Text = drdata["oth_cancel_reason"].ToString().Trim();
            int _Bag50, _Bag100;
            int.TryParse(txt50kgBag.Text, out _Bag50);
            int.TryParse(txt100Kgbag.Text, out _Bag100);
            if ((_Bag50 + _Bag100) > 0)
            {
                cbType.SelectedIndex = 0;
                PSugar.Visible = true;
            }
            else
            {
                PSugar.Visible = false;
            }
            txtDriverName.Text = drdata["oth_driver"].ToString().Trim();
            txtManualToken.Text = drdata["oth_ManualToken"].ToString().Trim();
            txtManualToken.Text = drdata["oth_cancel_reason"].ToString().Trim();
            txtGWeight.Text = _GROSS.ToString();
            txtTWeight.Text = _TARE.ToString();
            txtTruck.Text = drdata["oth_Truck"].ToString().Trim();
            if (drdata["OTH_WMNT_TYPE"].ToString() == "1")
            {
                cbWeightmentType.SelectedIndex = 0;
            }
            else
            {
                cbWeightmentType.SelectedIndex = 1;
            }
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
            if (txtCanRemark.Text == "")
            {
                errorProvider1.SetError(txtCanRemark, "Cannot Be Blank");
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
            txtCanRemark.Text = "";
            txt50kgBag.Text = "";
            txt100Kgbag.Text = "";
            cbType.SelectedIndex = -1;
        }



        private void button1_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                if (MessageBox.Show("Do You Want To Proceed ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    Decimal _GROSS, _TARE;
                    Decimal.TryParse(txtGWeight.Text, out _GROSS);
                    Decimal.TryParse(txtTWeight.Text, out _TARE);
                    string Message = "";
                    if (_GROSS > 0 && _TARE > 0)
                    {
                        Message = "Both Transaction alreadey Completed.\n Do You Want To Proceed ?";
                    }
                    else if (_GROSS > 0)
                    {
                        Message = "Gross alreadey Completed.\n Do You Want To Proceed ?";
                    }
                    else if (_TARE > 0)
                    {
                        Message = "Tare alreadey Completed.\n Do You Want To Proceed ?";
                    }
                    if (Message.Length > 0)
                    {
                        if (MessageBox.Show(Message, "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.OK)
                        {
                            return;
                        }
                    }
                    if (objBL.CancelOpration(txtTokenNo.Text.Trim(), txtCanRemark.Text.Trim()))
                    {
                        if (MessageBox.Show("Successfully Cancelled! \n Do You Want To Print ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.OK)
                        {
                            string Query = "SELECT * FROM VIEW_OTH_WEIGHT_CANCEL_PRINT where OTH_NO=" + txtTokenNo.Text.Trim();
                            DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                            if (PurchyData != null && PurchyData.Rows.Count == 0)
                            {
                                MessageBox.Show("Data Not Found");
                                return;
                            }
                            GWControl Ctrl = new GWControl();
                            Ctrl.GetPurchyData(53, PurchyData);
                        }
                        AllReset();
                        txtTokenNo.Text = "";
                        txtTokenNo.Focus();
                    }

                }
            }
        }
        public Oth_Cancel()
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


    }
}
