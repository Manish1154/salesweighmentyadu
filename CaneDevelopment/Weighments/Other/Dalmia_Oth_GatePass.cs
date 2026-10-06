using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.Weighment;

namespace CaneDevelopment.Weighments.Other
{
    public partial class Dalmia_Oth_GatePass : SForm
    {
        OtherWeightment_BL objBL = new OtherWeightment_BL();
        public Dalmia_Oth_GatePass()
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

                DataTable dtItem = objBL.getItemList();
                if (dtItem == null || dtItem.Rows.Count == 0)
                {
                    MessageBox.Show("ITEM DATA NOT FOUND");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
                }
                DataTable dtcmny = objBL.getCompanyList();
                if (dtcmny == null || dtcmny.Rows.Count == 0)
                {
                    MessageBox.Show("Company DATA NOT FOUND");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
                }
                DataTable dtTrcuk = objBL.getTruck();
                cbCompany.DataSource = dtcmny;
                cbCompany.DisplayMember = "c_name";
                cbCompany.ValueMember = "c_code";
                if (GWControl.FACTORY_CODE == 52)
                {
                    if (System.Configuration.ConfigurationManager.AppSettings["OthCompany"] != null)
                    {
                        string _Comp = System.Configuration.ConfigurationManager.AppSettings["OthCompany"].ToString();
                        int _Tcmp;
                        if (int.TryParse(_Comp, out _Tcmp))
                        {
                            cbCompany.SelectedValue = _Tcmp.ToString();
                        }
                        else
                        {
                            MessageBox.Show("OthCompany Key Value Should be Numeric");
                            this.BeginInvoke(new MethodInvoker(Close));
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("OthCompany Key Not Persent in AppConfig");
                        this.BeginInvoke(new MethodInvoker(Close));
                        return;
                    }
                }
                else
                {
                    cbCompany.SelectedIndex = 0;
                }
                cbItem.SelectedIndexChanged -= cbItem_SelectedIndexChanged;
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
                cbCompany.Focus();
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
        private void UpdateLastData()
        {
            lblLastToken.Text = txtToken.Text.Trim();
            lblLastItem.Text = cbItem.SelectedValue.ToString().Trim() + "/" + cbItem.Text.Trim();
            lblLastTruck.Text = txtTruckNo.Text.Trim();
            lblLastWtype.Text = cbWtType.Text.Trim();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (validate())
                {
                    #region Validate
                    string TruckMgs = "";
                    bool TruckValidate = objBL.CheckTruckForGatePass(txtTruckNo.Text.Trim(), out TruckMgs);
                    if (TruckValidate)
                    {

                        MessageBox.Show(TruckMgs);
                        txtTruckNo.Text = "";
                        txtTruckNo.Focus();
                        return;
                    }
                    string PressMudRefNo = "0";
                    if (txtPressMudRef.Enabled)
                    {
                        if (!CheckPressMudRef(txtPressMudRef.Text.Trim(), true))
                        {
                            return;
                        }
                        PressMudRefNo = txtPressMudRef.Text;
                    }
                    #endregion

                    if (MessageBox.Show("Do You Want Process?", "Process Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        DateTime TDate = VibrantLib.Classes.Constr.getDateTime();
                        string TIME = TDate.ToString("HHmm");
                        if (GWControl.OTH_CRUSHING_DATE_IMPLEMENT == 1)
                        {
                            if (!(TDate.TimeOfDay >= GWControl.CheDateTime))
                            {
                                TDate = TDate.AddDays(-1);
                            }
                        }
                        int Inout = 0;
                        if (cbWtType.SelectedItem.ToString().ToLower() == "outward")
                        {
                            Inout = 1;
                        }
                        else
                        {
                            Inout = 2;
                        }
                        string Result = objBL.Proc_Call(cbCompany.SelectedValue.ToString(), cbItem.SelectedValue.ToString(), txtTruckNo.Text, TDate, TIME, 1, Inout.ToString(),"0","0","0","0", GWControl.KANTA_COUNTERNO.ToString(), Constr.currentuser, 0, PressmudRef: PressMudRefNo);
                        if (Result.Length > 0)
                        {
                            int temp;
                            if (!int.TryParse(Result, out temp))
                            {
                                MessageBox.Show("ERROR:" + Result.ToString());
                                return;
                            }
                            txtToken.Text = Result;
                            UpdateLastData();
                            if (GWControl.OTH_TOKEN_PRINT_IMPLEMENT == 0)
                            {
                                MessageBox.Show("This Token Successfully Issued  Token No is " + Result);
                            }

                            if (GWControl.OTH_TOKEN_PRINT_IMPLEMENT == 1)
                            {
                                int PrintCount = 0;
                            RePrint:
                                if (GWControl.OTH_DIRECT_PRINT_ON_TOKEN_IMPLEMENT == 1 || PrintCount > 0)
                                {
                                    string Query = "SELECT * FROM VIEW_OTH_GATEPASS_PRINT where OTH_NO=" + Result;
                                    DataTable PurchyData = VibrantLib.Classes.oracle.OracleDb.get_Table(Query, Constr.constr);
                                    if (PurchyData != null && PurchyData.Rows.Count == 0)
                                    {
                                        MessageBox.Show("Data Not Found");
                                        return;
                                    }
                                    GWControl Ctrl = new GWControl();
                                    Ctrl.GetPurchyData(51, PurchyData);
                                }
                                PrintCount++;
                                if (GWControl.OTH_ASK_FOR_REPRINT_ON_TOKEN == 1)
                                {
                                    DialogResult DRes = MessageBox.Show("Do You Want to Reprint?", "Print Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                                    if (DRes == DialogResult.Yes)
                                    {
                                        goto RePrint;
                                    }
                                }
                            }
                            txtToken.Text = "";
                            //cbWtType.SelectedIndex = 0;
                            //cbCompany.SelectedIndex = 0;
                            //cbItem.SelectedIndex = -1;
                            txtTruckNo.Text = "";
                            txtPressMudRef.Text = "";
                            cbItem.Focus();
                        }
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
            if (txtPressMudRef.Enabled)
            {
                if (txtPressMudRef.Text.Trim() == "")
                {
                    errorProvider1.SetError(txtPressMudRef, "Cannot Be Blank");
                    isvalidate = false;
                }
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
            cbWtType.SelectedIndex = -1;
            if (cbItem.SelectedIndex >= 0)
            {
                int _itemtype, _itemcateg;
                string Data = cbItem.SelectedValue.ToString();
                string ItemString = objBL.
                    getItemInOutFLG(Data);
                int.TryParse(ItemString, out _itemtype);
                if (GWControl.FACTORY_CODE == 58)
                {
                    ItemString = objBL.getItemCateg(Data);
                    int.TryParse(ItemString, out _itemcateg);
                    if (_itemcateg == 1|| _itemcateg == 2)
                    {
                        txtPressMudRef.Enabled = true;
                    }
                }
                if (_itemtype > 0 && _itemtype <= 2)
                {
                    cbWtType.SelectedIndex = (_itemtype - 1);
                }
            }
        }

        private void txtPressMudRef_Leave(object sender, EventArgs e)
        {
            if (txtPressMudRef.Text.Trim().Length > 0)
            {
                if (!CheckPressMudRef(txtPressMudRef.Text.Trim(), false))
                {
                    txtPressMudRef.Text = "";
                    txtPressMudRef.Focus();
                }
            }
        }

        private bool CheckPressMudRef(string RefNo, bool issubmit)
        {
            DataRow dr = objBL.getPressMud(RefNo);
            if (dr == null)
            {
                MessageBox.Show("Invalid PressMud Ref.No. Entered!");
                return false;
            }
            string Data = cbItem.SelectedValue.ToString();
            string ItemString = objBL.getItemCateg(Data);
            int _itemcateg,_Tok_Type;
            int.TryParse(ItemString, out _itemcateg);
            int.TryParse(dr["PD_TOK_TYPE"].ToString(), out _Tok_Type);
            if (!(_itemcateg == 1 || _itemcateg == 2))
            {
                MessageBox.Show("Invalid Item Categ");
                return false;
            }
            if ((_itemcateg - 1) != _Tok_Type)
            {
                MessageBox.Show("Token Type Mismatch");
                return false;
            }
            string msg = "Ref.NO {0}  Grw: {1} / {2}  {3} / {4} Vill: {5} !";
            msg = String.Format(msg, RefNo, dr["pd_vill"].ToString(), dr["pd_grow"].ToString(), dr["g_name"].ToString(), dr["g_father"].ToString(), dr["v_name"].ToString());
            Int16 status = Convert.ToInt16(dr["pd_status"].ToString());
            if (status == 1)
            {
                DateTime dtcur = GWControl.GetCrussDate();
                DateTime dtdel = Convert.ToDateTime(dr["PD_DELV_DT"].ToString());
                if (dtdel.Date == dtcur.Date)
                {
                    return true;
                }
                if (dtdel.Date > dtcur.Date)
                {
                    MessageBox.Show("Advance Token Not Allow " + dtdel.ToString("dd/MM/yyyy"));
                    return false;
                }
                if (dtdel.Date < dtcur.Date)
                {
                    if (dr["PD_GE_BYPASS"].ToString() == "1")
                    {
                        return true;
                    }
                    if (GWControl.OTH_PRESSMUD_FREE_DAY > 0)
                    {
                        for (DateTime i = dtdel.Date; i <= dtdel.Date.AddDays(7); i = i.AddDays(1))
                        {
                            if (((int)i.DayOfWeek) + 1 == GWControl.OTH_PRESSMUD_FREE_DAY)
                            {
                                if (i.Date == dtcur.Date)
                                {
                                    return true;
                                }
                                else
                                {
                                    if (i.Date > dtcur.Date)
                                    {
                                        MessageBox.Show("Token Will available at " + i.Date.ToString("dd/MM/yyyy"));
                                        return false;
                                    }
                                }
                            }
                        }
                    }
                    MessageBox.Show("Token Refno." + RefNo + " has been Exipred!");
                    return false;
                }
            }
            if (status == 2)
            {
                msg = msg + "\n" + "Already Gate In !";
                MessageBox.Show(msg);
                return false;
            }
            if (status == 3)
            {
                msg = msg + "\n" + "Already At Loading Point !";
                MessageBox.Show(msg);
                return false;
            }
            if (status == 6)
            {
                msg = msg + "\n" + "Already Canceled !";
                MessageBox.Show(msg);
                return false;
            }
            if (status == 5)
            {
                msg = msg + "\n" + "Already PressMud Lifted !";
                MessageBox.Show(msg);
                return false;
            }
            MessageBox.Show(" Undefine Category Can't Issue Gate Entry Pass/Token !");
            return false;
        }

    }
}
