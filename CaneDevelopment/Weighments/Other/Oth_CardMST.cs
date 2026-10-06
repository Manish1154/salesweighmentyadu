using sql_san;
using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.Weighment;
using NFCcardreader;
using VibrantLib.Speech;

namespace CaneDevelopment.Weighments.Other
{
    public partial class Oth_CardMST : SForm
    {

        OtherWeightment_BL objBL = new OtherWeightment_BL();
        UpdateLog ulog = new UpdateLog();
        SmartCard smCard = new SmartCard();
        PurTokenCaneWt objToken = new PurTokenCaneWt();
        Speaker speaker = new Speaker();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        string CardNo = "";
        public Oth_CardMST()
        {
            InitializeComponent();
        }

        private void Oth_GatePass_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();
                txtPressMudRef.Enabled = false;
                if (GWControl.KANTA_COUNTERNO <= 0)
                {
                    MessageBox.Show("COUNTER NO NOT SET");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
                }
                txtDriverName.ShortcutsEnabled = true;
                txtDriverMobile.ShortcutsEnabled = true;
                txtDL.ShortcutsEnabled = true;
                DataTable dtItem = objBL.getItemList();
                if (dtItem == null || dtItem.Rows.Count == 0)
                {
                    MessageBox.Show("ITEM DATA NOT FOUND");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
                }
                ModeMasterCla Mod = new ModeMasterCla();
                DataSet dtmode = Mod.GetvehicleDetails();
                if (dtmode == null || dtmode.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Vehicle Type Not Found");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
                }
                if (dtmode != null && dtmode.Tables[0].Rows.Count > 0)
                {
                    cbVehicleType.DataSource = dtmode.Tables[0];
                    cbVehicleType.DisplayMember = "VT_NAME";
                    cbVehicleType.ValueMember = "VT_CODE";
                }
                cbGate.SelectedIndex = 0;
                DataTable dtTrcuk = objBL.getTruck();
                cbItem.SelectedIndexChanged -= cbItem_SelectedIndexChanged;
                cbItem.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cbItem.AutoCompleteSource = AutoCompleteSource.ListItems;
                cbItem.DataSource = dtItem;
                cbItem.DisplayMember = "IT_DESC";
                cbItem.ValueMember = "IT_CODE";
                if (GWControl.FACTORY_CODE == 51)
                {
                    cbItem.DropDownStyle = ComboBoxStyle.DropDown;
                    cbItem.AutoCompleteMode = AutoCompleteMode.Suggest;
                    cbItem.AutoCompleteSource = AutoCompleteSource.ListItems;
                }
                cbWtType.SelectedIndex = -1;
                cbItem.SelectedIndex = -1;
                cbItem.SelectedIndexChanged += cbItem_SelectedIndexChanged;
                comboBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox1.AutoCompleteSource = AutoCompleteSource.ListItems;
                comboBox1.DataSource = dtItem;
                comboBox1.DisplayMember = "IT_DESC";
                comboBox1.ValueMember = "IT_CODE";
                if (GWControl.FACTORY_CODE == 51)
                {
                    comboBox1.DropDownStyle = ComboBoxStyle.DropDown;
                    comboBox1.AutoCompleteMode = AutoCompleteMode.Suggest;
                    comboBox1.AutoCompleteSource = AutoCompleteSource.ListItems;
                }
                if (dtTrcuk != null && dtTrcuk.Rows.Count > 0)
                {
                    AutoCompleteStringCollection coll = new AutoCompleteStringCollection();

                    foreach (DataRow truckCode in dtTrcuk.Rows)
                    {
                        coll.Add(truckCode["OTH_TRUCK"].ToString().Trim());
                    }
                    txtTruckNo.AutoCompleteMode = AutoCompleteMode.Suggest;
                    txtTruckNo.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    txtTruckNo.AutoCompleteCustomSource = coll;
                }

                DataTable dtDriver = objBL.getDriver();
                if (dtDriver != null && dtDriver.Rows.Count > 0)
                {
                    AutoCompleteStringCollection coll = new AutoCompleteStringCollection();

                    foreach (DataRow drDriver in dtDriver.Rows)
                    {
                        coll.Add(drDriver["OTH_DRIVER"].ToString().Trim());
                    }
                    txtDriverName.AutoCompleteMode = AutoCompleteMode.Suggest;
                    txtDriverName.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    txtDriverName.AutoCompleteCustomSource = coll;
                }
                dtDriver = objBL.getDriverMobile();
                if (dtDriver != null && dtDriver.Rows.Count > 0)
                {
                    AutoCompleteStringCollection coll = new AutoCompleteStringCollection();
                    foreach (DataRow drDriver in dtDriver.Rows)
                    {
                        coll.Add(drDriver["OTH_DRIVERMOB"].ToString().Trim());
                    }
                    txtDriverMobile.AutoCompleteMode = AutoCompleteMode.Suggest;
                    txtDriverMobile.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    txtDriverMobile.AutoCompleteCustomSource = coll;
                }
                dtDriver = objBL.getOTH_TRANSPORTER();
                if (dtDriver != null && dtDriver.Rows.Count > 0)
                {
                    AutoCompleteStringCollection coll = new AutoCompleteStringCollection();
                    foreach (DataRow drDriver in dtDriver.Rows)
                    {
                        coll.Add(drDriver["OTH_TRANSPORTER"].ToString().Trim());
                    }
                    txtTranspoter.AutoCompleteMode = AutoCompleteMode.Suggest;
                    txtTranspoter.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    txtTranspoter.AutoCompleteCustomSource = coll;
                }
                int _Gate1 = 0;
                string Gate = "";
                try
                {
                    Gate = ConfigurationManager.AppSettings["Gate"].ToString();
                    int.TryParse(Gate, out _Gate1);
                }
                catch (Exception ex11)
                {

                }
                if (_Gate1 > 2) _Gate1 = 2;
                if (_Gate1 < 1) _Gate1 = 1;
                cbGate.SelectedIndex = (_Gate1 - 1);
                if (Gate.Length > 0) cbGate.Enabled = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }



        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (validate())
                {

                    if (MessageBox.Show("Do You Want Save?", "Process Save", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        DataTable OldData = null;
                      
                        int isactive = cbActive.Checked ? 1 : 0;
                        string Challanwt = txtChallanwt.Text.Trim().Length == 0 ? "0" : txtChallanwt.Text.Trim();
                        string Query1 = "select count(*) from CARD_MST where CM_CARD_NO=" + lblCardNo.Text;
                        int FoundRec = Convert.ToInt16(VibrantLib.Classes.oracle.OracleDb.get_String(Query1, Constr.constr));
                        if (FoundRec == 0)
                        {
                            Query1 = @"INSERT INTO CARD_MST( CM_REFITEM,CM_SDES,                   CM_CARD_NO,                    CM_ITEM,            CM_TRANS,                 CM_OT_TRANS,               CM_DRIVER,                    CM_DRIVERMOB,           CM_driverdl,                   CM_TRUCK,           CM_VEHICLE,             CM_SUPPLIER,           CM_OT_CUSTOMER,           CM_GateRemark,            CM_CHALLANWT,               CM_CR_OPER,CM_CRDATE,ISACTIVE)
                                                     VALUES('"+ comboBox1.SelectedValue + "','" + txtAddress.Text+ "','" + lblCardNo.Text.Trim() + "', '" + cbItem.SelectedValue + "', '" + txtTrans.Text + "', '" + txtTransOneTime.Text + "', '" + txtDriverName.Text + "', '" + txtDriverMobile.Text + "',  '" + txtDL.Text + "', '" + txtTruckNo.Text + "', '" + cbVehicleType.Text + "', '" + txtPartyCode.Text + "', '" + txtSupOneTime.Text + "', '" + txtNarration.Text + "', '" + txtChallanwt.Text + "', '" + Constr.currentuser + "', getdate(), " + isactive + ")";
                        }
                        else
                        {
                            Query1 = "select * from CARD_MST where CM_CARD_NO=" + lblCardNo.Text;
                            OldData = VibrantLib.Classes.oracle.OracleDb.get_Dataset(Query1, Constr.constr).Tables[0];
                            Query1 = @"UPDATE CARD_MST SET
        CM_ITEM = '" + cbItem.SelectedValue + @"',
        CM_TRANS = '" + txtTrans.Text + @"',
        CM_OT_TRANS = '" + txtTransOneTime.Text + @"',
        CM_DRIVER = '" + txtDriverName.Text + @"',
        CM_DRIVERMOB = '" + txtDriverMobile.Text + @"',
        CM_DRIVERDL = '" + txtDL.Text + @"',
        CM_TRUCK = '" + txtTruckNo.Text + @"',
        CM_VEHICLE = '" + cbVehicleType.Text + @"',
        CM_SUPPLIER = '" + txtPartyCode.Text + @"',
        CM_OT_CUSTOMER = '" + txtSupOneTime.Text + @"',
        CM_GateRemark = '" + txtNarration.Text + @"',
        CM_CHALLANWT = '" + txtChallanwt.Text + @"',  
       CM_SDES= '" + txtAddress.Text + @"',
 CM_REFITEM = '" + comboBox1.SelectedValue + @"',
        ISACTIVE = " + isactive + @"
        WHERE CM_CARD_NO = '" + lblCardNo.Text.Trim() + @"'";
                        }
                        int a = VibrantLib.Classes.oracle.OracleDb.ExecuteNonQuery(Query1, Constr.constr);
                        if (a > 0)
                        {
                            if (OldData != null)
                            {
                                Query1 = "select * from CARD_MST where CM_CARD_NO=" + lblCardNo.Text;
                                DataTable NewData = VibrantLib.Classes.oracle.OracleDb.get_Dataset(Query1, Constr.constr).Tables[0];
                                if (NewData != null)
                                {
                                    ulog.UpdateLogData("0", OldData, NewData, "CARD_MST", "Update", Constr.currentuser, "CM_CARD_NO");
                                }
                            }

                            MessageBox.Show("Done!!!");
                        }
                        cbWtType.SelectedIndex = 0;
                        cbItem.SelectedIndex = -1;
                        txtTruckNo.Text = "";
                        txtPressMudRef.Text = "";
                        txtDriverMobile.Text = "";
                        txtDriverName.Text = "";
                        cbVehicleType.SelectedIndex = 0;
                        txtTranspoter.Text = "";
                        txtPressMudRef.Text = "";
                        cbVehicleType.SelectedIndex = 0;
                        txtDL.Text = "";
                        txtLicenseNo.Text = "";
                        txtTrans.Text = "";
                        txtPartyCode.Text = "";
                        txtPartyName.Text = "";
                        txtNarration.Text = "";
                        txtAddress.Text = "";
                        txtSupOneTime.Text = "";
                        txtTransOneTime.Text = "";
                        lblCardNo.Text = "";
                        txtChallanwt.Text = "";
                        cbActive.Checked = false;
                        comboBox1.SelectedIndex = -1;
                        cbItem.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (cbItem.SelectedIndex < 0)
            {
                errorProvider1.SetError(cbItem, "Cannot Be Blank");
                isvalidate = false;
            }
            if (comboBox1.SelectedIndex < 0)
            {
                errorProvider1.SetError(comboBox1, "Cannot Be Blank");
                isvalidate = false;
            }
            if (cbWtType.SelectedIndex < 0)
            {
                errorProvider1.SetError(cbWtType, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTruckNo.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTruckNo, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtDriverName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtDriverName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtDriverMobile.Text.Trim() == "")
            {
                errorProvider1.SetError(txtDriverMobile, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtDriverMobile.Text.Length != 10)
            {
                errorProvider1.SetError(txtDriverMobile, "Mobile Should be 10 digit");
                isvalidate = false;
            }
            if (txtTranspoter.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTranspoter, "Cannot Be Blank");
                isvalidate = false;
            }
            if (cbVehicleType.SelectedIndex <= 0)
            {
                errorProvider1.SetError(cbVehicleType, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtDL.Text.Trim() == "")
            {
                errorProvider1.SetError(txtDL, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtLicenseNo.Text.Trim() == "")
            {
                errorProvider1.SetError(txtLicenseNo, "Cannot Be Blank");
                isvalidate = false;
            }

            if (cbGate.SelectedIndex < 0)
            {
                errorProvider1.SetError(cbGate, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTrans.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTrans, "Cannot Be Blank");
                isvalidate = false;
            }

            if (txtPartyCode.Text.Trim() == "")
            {
                errorProvider1.SetError(txtPartyCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtPartyName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtPartyCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtSupOneTime.Enabled && txtSupOneTime.Text.Trim() == "")
            {
                errorProvider1.SetError(txtSupOneTime, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTransOneTime.Enabled && txtTransOneTime.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTransOneTime, "Cannot Be Blank");
                isvalidate = false;
            }
            if (lblCardNo.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(lblCardNo, "Card No Not Found");
                isvalidate = false;
            }
            return isvalidate;
        }

        private void txtTruckNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
            //// only allow A TO Z
            //if (!char.IsLetter(e.KeyChar))
            //{
            //    e.Handled = true;
            //}
        }

        private void cbItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtPressMudRef.Enabled = false;
            txtPressMudRef.Text = "";
            txtLicenseNo.Text = "";
            cbWtType.SelectedIndex = -1;
            if (cbItem.SelectedIndex >= 0)
            {
                int _itemtype, _itemcateg;
                string Data = cbItem.SelectedValue.ToString();
                string ItemString = objBL.getItemInOutFLG(Data);
                int.TryParse(ItemString, out _itemtype);
                if (GWControl.FACTORY_CODE == 58)
                {
                    ItemString = objBL.getItemCateg(Data);
                    int.TryParse(ItemString, out _itemcateg);
                    if (_itemcateg == 1 || _itemcateg == 2)
                    {
                        txtPressMudRef.Enabled = true;
                    }
                }
                if (_itemtype > 0 && _itemtype <= 2)
                {
                    cbWtType.SelectedIndex = (_itemtype - 1);
                }
                txtLicenseNo.Text = objBL.getlicense(Data);

                //Check 

            }
        }

        private void Oth_GatePass_FormClosing(object sender, FormClosingEventArgs e)
        {
            //if (iListenHandle >= 0)

            //{

            //    CHCNetSDK.NET_DVR_StopListen_V30(iListenHandle);

            //}
            //注销登录

            //for (int i = 0; i < iDeviceNumber; i++)

            //{

            //    m_lUserID = Int32.Parse(IDS[i]);

            //    CHCNetSDK.NET_DVR_Logout(m_lUserID);

            //}
            //释放SDK资源，在程序结束之前调用

            //CHCNetSDK.NET_DVR_Cleanup();
        }

        private void txtTrans_TextChanged(object sender, EventArgs e)
        {
            txtTranspoter.Text = "";
            txtSupOneTime.Text = "";
        }

        private void txtTrans_Leave(object sender, EventArgs e)
        {
            txtTransOneTime.Text = "";
            txtTransOneTime.Enabled = true;
            txtTransOneTime.BackColor = System.Drawing.Color.White;
            if (txtTrans.Text.Trim().Length > 0)
            {
                txtTranspoter.Text = objBL.getTransName(txtTrans.Text.Trim());
                if (txtTranspoter.Text.Trim().Length == 0)
                {
                    txtTrans.Text = "";
                }
                else
                {
                    if (txtTrans.Text == "T35")
                    {
                        txtTransOneTime.Focus();
                    }
                    else
                    {
                        txtTransOneTime.Enabled = false;
                        txtTransOneTime.BackColor = System.Drawing.SystemColors.Control;
                    }
                }
            }
        }

        private void txtTrans_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtTranspoterHelp();
            }
        }
        private void txtTrans_DoubleClick(object sender, EventArgs e)
        {
            txtTranspoterHelp();
        }
        void txtTranspoterHelp()
        {
            DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT VD_CODE,VD_NAME FROM VIB_OTH_VENDOR where VD_TYPE=1 ORDER BY VD_CODE", Constr.constr);
            helpdialog hvr = new helpdialog(dtHelp, txtTrans, 1);
            hvr.ShowDialog();
        }

        private void txtPartyCode_TextChanged(object sender, EventArgs e)
        {
            txtPartyName.Text = "";
            txtSupOneTime.Text = "";
        }
        private void txtPartyCode_Leave(object sender, EventArgs e)
        {
            txtSupOneTime.Text = "";
            txtSupOneTime.Enabled = true;
            txtSupOneTime.BackColor = System.Drawing.Color.White;
            int Inout = 1;
            if (cbWtType.SelectedItem.ToString().ToLower() == "outward")
            {
                Inout = 1;
            }
            else
            {
                Inout = 2;
            }
            if (txtPartyCode.Text.Trim().Length > 0)
            {
                txtPartyName.Text = objBL.getPartyName(txtPartyCode.Text.Trim(), Inout.ToString());
                // txtAddress.Text = objBL.getPartyAddress(txtPartyCode.Text.Trim(), Inout.ToString());
                if (txtPartyName.Text.Trim().Length == 0)
                {
                    txtPartyCode.Text = "";
                }
                else
                {
                    if (txtPartyCode.Text.Trim() == "V209" || txtPartyCode.Text.Trim() == "C65")
                    {
                        txtSupOneTime.Enabled = true;
                        //txtSupOneTime.Focus();
                    }
                    else
                    {
                        txtSupOneTime.Enabled = false;
                        txtSupOneTime.BackColor = System.Drawing.SystemColors.Control;
                    }
                }

            }
        }

        private void txtPartyCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtPartyHelp();
            }
        }

        void txtPartyHelp()
        {
            int Inout = 1;
            if (cbWtType.SelectedItem.ToString().ToLower() == "outward")
            {
                Inout = 1;
            }
            else
            {
                Inout = 2;
            }
            if (Inout == 1)
            {
                DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT VD_CODE,VD_NAME FROM VIB_OTH_VENDOR WHERE VD_TYPE=3 ORDER BY VD_CODE", Constr.constr);
                helpdialog hvr = new helpdialog(dtHelp, txtPartyCode, 1);
                hvr.ShowDialog();
            }
            else
            {
                DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT VD_CODE,VD_NAME FROM VIB_OTH_VENDOR WHERE VD_TYPE=2 ORDER BY VD_CODE", Constr.constr);
                helpdialog hvr = new helpdialog(dtHelp, txtPartyCode, 1);
                hvr.ShowDialog();
                //return oracle.OracleDb.get_String("select vd_name from VIB_OTH_VENDOR where vd_code='" + partyCode + "' and VD_TYPE=2", Constr.constr);
            }




        }

        private void txtPartyCode_DoubleClick(object sender, EventArgs e)
        {
            txtPartyHelp();
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void cbVehicleType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtDriverMobile_KeyDown(object sender, KeyEventArgs e)
        {



            if (e.Control && e.KeyCode == Keys.C)
            {
                txtDriverMobile.Copy();
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.X)
            {
                txtDriverMobile.Cut();
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.V)
            {
                txtDriverMobile.Paste();
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.A)
            {
                txtDriverMobile.SelectAll();
                e.SuppressKeyPress = true;
            }
        }

        private void txtDriverMobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDriverMobile_TextChanged(object sender, EventArgs e)
        {
            string text = txtDriverMobile.Text;
            string digitsOnly = new string(text.Where(char.IsDigit).ToArray());
            if (text != digitsOnly)
            {
                txtDriverMobile.Text = "";
            }
        }

        private void txtChallanwt_TextChanged(object sender, EventArgs e)
        {
            string text = txtChallanwt.Text;
            string digitsOnly = new string(text.Where(char.IsDigit).ToArray());
            if (text != digitsOnly)
            {
                txtChallanwt.Text = "";
            }
        }

        private void btn_cardpunch_Click(object sender, EventArgs e)
        {
            string Cno = "0";
            try
            {
                cbWtType.SelectedIndex = 0;
                cbItem.SelectedIndex = -1;
                txtTruckNo.Text = "";
                txtPressMudRef.Text = "";
                txtDriverMobile.Text = "";
                txtDriverName.Text = "";
                cbVehicleType.SelectedIndex = 0;
                txtTranspoter.Text = "";
                txtPressMudRef.Text = "";
                cbVehicleType.SelectedIndex = 0;
                txtDL.Text = "";
                txtLicenseNo.Text = "";
                txtTrans.Text = "";
                txtPartyCode.Text = "";
                txtPartyName.Text = "";
                txtNarration.Text = "";
                txtAddress.Text = "";
                txtSupOneTime.Text = "";
                txtTransOneTime.Text = "";
                lblCardNo.Text = "";
                txtChallanwt.Text = "";
                comboBox1.SelectedIndex = -1;
                cbActive.Checked = false;
                cbItem.Focus();
                bool IsConnected = false;
                string cardnumber = smCard.getCardNumber(out IsConnected);
                if (cardnumber.Length < 1)
                {
                    if (IsConnected)
                    {
                        speaker.Speak(@"WAV\PUT TOKEN CARD FOR NEXT WEIGHMENT.wav");
                        MessageBox.Show("Put the Card on Cardreader");
                    }
                    CardNo = "";
                    return;
                }
                CardNo = cardnumber;
                int _mg;
                string mg = AssCardNo.GetCardMode(CardNo);
                Cno = AssCardNo.GetCardNo(CardNo);
                if (mg == null || mg == "")
                {
                    MessageBox.Show("This Card Not Valid");
                    CardNo = "";
                    return;
                }
                int.TryParse(mg, out _mg);
                lblCardNo.Text = Cno;
                string Query1 = "select * from CARD_MST where CM_CARD_NO=" + lblCardNo.Text;
                DataRow dr =VibrantLib.Classes.oracle.OracleDb.get_DataRow(Query1, Constr.constr);
                if (dr != null)
                {                   
                    cbItem.SelectedValue = dr["CM_ITEM"].ToString();
                    txtTrans.Text = dr["CM_TRANS"].ToString();
                    txtTrans_Leave(null, null);
                    txtTransOneTime.Text = dr["CM_OT_TRANS"].ToString();
                    txtDriverName.Text = dr["CM_DRIVER"].ToString();
                    txtDriverMobile.Text = dr["CM_DRIVERMOB"].ToString().Trim();
                    txtDL.Text = dr["CM_DRIVERDL"].ToString();
                    txtTruckNo.Text = dr["CM_TRUCK"].ToString();
                    txtPartyCode.Text = dr["CM_SUPPLIER"].ToString();
                    txtPartyCode_Leave(null, null);
                    txtSupOneTime.Text = dr["CM_OT_CUSTOMER"].ToString();
                    txtNarration.Text = dr["CM_GateRemark"].ToString();
                    txtChallanwt.Text = dr["CM_CHALLANWT"].ToString();
                    cbVehicleType.Text = dr["CM_VEHICLE"].ToString();
                    txtTransOneTime.Text= dr["CM_OT_TRANS"].ToString();
                    txtSupOneTime.Text = dr["CM_OT_CUSTOMER"].ToString();
                    txtAddress.Text= dr["CM_SDES"].ToString();
                    cbActive.Checked = dr["ISACTIVE"].ToString().ToUpper()=="TRUE";
                    comboBox1.SelectedValue = dr["CM_REFITEM"].ToString();

                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
