using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.Weighment;

namespace CaneDevelopment.Weighments.Other
{
    public partial class Dist_GatePass : SForm
    {
        DistWeightment_BL objBL = new DistWeightment_BL();
        public Dist_GatePass()
        {
            InitializeComponent();
        }

        private void Oth_GatePass_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();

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
                cbCompany.SelectedIndex = 0;
                cbItem.SelectedIndexChanged -= cbItem_SelectedIndexChanged;
                cbItem.DataSource = dtItem;
                cbItem.DisplayMember = "DIST_IT_DESC";
                cbItem.ValueMember = "DIST_IT_CODE";
                cbWtType.SelectedIndex = -1;
                cbItem.SelectedIndex = -1;
                cbItem.SelectedIndexChanged += cbItem_SelectedIndexChanged;
                if (dtTrcuk != null && dtTrcuk.Rows.Count > 0)
                {
                    AutoCompleteStringCollection coll = new AutoCompleteStringCollection();

                    foreach (DataRow truckCode in dtTrcuk.Rows)
                    {
                        coll.Add(truckCode["DIST_TRUCK"].ToString().Trim());
                    }
                    txtTruckNo.AutoCompleteMode = AutoCompleteMode.Suggest;
                    txtTruckNo.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    txtTruckNo.AutoCompleteCustomSource = coll;
                }
                cbCompany.SelectedIndex = 1;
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
            lblLastItem.Text = cbItem.SelectedValue.ToString().Trim()+"/"+cbItem.Text.Trim();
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
                        string Result = objBL.Proc_Call(cbCompany.SelectedValue.ToString(), cbItem.SelectedValue.ToString(), txtTruckNo.Text, TDate, TIME, 1, Inout.ToString(), GWControl.KANTA_COUNTERNO.ToString(), Constr.currentuser,0);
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
                                    string Query = "SELECT * FROM VIEW_DIST_GATEPASS_PRINT WHERE DIST_TOKEN=" + Result;
                                    DataTable PurchyData = VibrantLib.Classes.oracle.OracleDb.get_Table(Query, Constr.constr);
                                    if (PurchyData != null && PurchyData.Rows.Count == 0)
                                    {
                                        MessageBox.Show("Data Not Found");
                                        return;
                                    }
                                    GWControl Ctrl = new GWControl();
                                    Ctrl.GetPurchyData(54, PurchyData);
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
            cbWtType.SelectedIndex = -1;
            if (cbItem.SelectedIndex >= 0)
            {
                int _itemtype;
                string Data = cbItem.SelectedValue.ToString();
                string ItemString = objBL.getItemInOutFLG(Data);
                int.TryParse(ItemString, out _itemtype);
                if (_itemtype > 0 && _itemtype <= 2)
                {
                    cbWtType.SelectedIndex = (_itemtype - 1);
                }
            }
        }
    }
}
