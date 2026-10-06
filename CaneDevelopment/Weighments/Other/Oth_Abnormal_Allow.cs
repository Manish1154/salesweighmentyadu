using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.Weighment;

namespace CaneDevelopment.Weighments.Other
{
    public partial class Oth_Abnormal_Allow : SForm
    {
        VibrantLib.Classes.Allow_Abnormal param11 = new VibrantLib.Classes.Allow_Abnormal();
        OtherWeightment_BL param = new OtherWeightment_BL();
        ClAbnormalRights_Oth abRights = new ClAbnormalRights_Oth();
        public Oth_Abnormal_Allow()
        {
            InitializeComponent();
            tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl1.DrawItem += new DrawItemEventHandler(tabControl1_DrawItem);
        }
        private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index == tabControl1.SelectedIndex)
            {
                e.Graphics.DrawString(tabControl1.TabPages[e.Index].Text,
                    new Font(tabControl1.Font, FontStyle.Bold),
                    Brushes.DarkGreen,
                    new PointF(e.Bounds.X + 3, e.Bounds.Y + 3));
            }
            else
            {
                e.Graphics.DrawString(tabControl1.TabPages[e.Index].Text,
                    tabControl1.Font,
                    Brushes.DarkViolet,
                    new PointF(e.Bounds.X + 3, e.Bounds.Y + 3));
            }
        }
        string Reason = "";
        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();
                txtSugarDiff.Visible = false;
                lblSugarWeightLabel.Visible = false;
                //userActions1.HideSaveButton(userActions1.WillShowSaveButton(), btnSave);
                LoadGrid(true);
                timer1.Interval = 1000 * 60 * 2;
                timer1.Enabled = true;
                tabControl1.TabPages.RemoveAt(1);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            Reset();
            LoadGrid(true);
        }

        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtDocNo.Text == "")
            {
                errorProvider1.SetError(txtDocNo, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtDetails.Text == "")
            {
                errorProvider1.SetError(txtDetails, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtAppBy.Text == "")
            {
                errorProvider1.SetError(txtAppBy, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtAppName.Text == "")
            {
                errorProvider1.SetError(txtAppName, "Cannot Be Blank");
                isvalidate = false;
            }
            return isvalidate;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                txtRemark.Text = txtRemark.Text.Replace('\'', ' ').Trim();
                if (validate())
                {
                    if (MessageBox.Show("Do You Want To Proceed ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        if (GWControl.OTH_ABNORMAL_RIGHTS_IMPLEMENT == 1)
                        {
                            if (!abRights.CheckUserAbnormal(Constr.currentuser, Reason))
                            {
                                MessageBox.Show("You have no permission");
                                return;
                            }
                        }


                        if (param.UpdateAbnormal(txtDocNo.Text, txtAppBy.Text, Reason, txtCounterNo.Text, txtRemark.Text,txtSugarDiff.Text))
                        {
                            MessageBox.Show("Update Successfully");
                            Reset();
                            LoadGrid(true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        void LoadGrid(bool ISLog)
        {
            try
            {
                DataTable Dt = param.Getdata(ISLog).Tables[0];
                if (Dt.Rows.Count > 0)
                {
                    Dt.AcceptChanges();
                    gv_dispaly.DataSource = Dt;
                    gv_dispaly.Columns["AW_WB_NO"].HeaderText = "Counter";
                    gv_dispaly.Columns["AW_WB_NO"].Width = 60;
                    gv_dispaly.Columns["AW_DOC_NO"].HeaderText = "Document No";
                    gv_dispaly.Columns["CDate"].HeaderText = "Date";
                    gv_dispaly.Columns["CDate"].Width = 100;
                    gv_dispaly.Columns["AW_DATE_TIME1"].HeaderText = "Act. DateTime";
                    gv_dispaly.Columns["AW_DATE_TIME1"].Width = 120;
                    gv_dispaly.Columns["AW_REASON"].Visible = false;
                    gv_dispaly.Columns["Reason"].HeaderText = "Reason";
                    gv_dispaly.Columns["Reason"].Width = 350;
                    gv_dispaly.Columns["AW_FST_REMARKS"].HeaderText = "Detail Reason";
                    gv_dispaly.Columns["AW_FST_REMARKS"].Width = 350;
                    gv_dispaly.Columns["AW_REF_DOC_NO"].HeaderText = "Ref Document";
                    gv_dispaly.Columns["AW_TRUCKNO"].HeaderText = "Truck";
                    gv_dispaly.Columns["AW_REASON"].HeaderText = "Reason";
                    gv_dispaly.Columns["AW_REASON"].Visible = false;
                    gv_dispaly.Columns["AW_STATUS"].HeaderText = "STATUS";
                    gv_dispaly.Columns["AW_STATUS"].Visible = false;
                    gv_dispaly.Columns["ACTION"].HeaderText = "ACTION";
                    gv_dispaly.Columns["ACTION"].Width = 65;
                    gv_dispaly.Columns["AW_UP_DATE"].HeaderText = "UPDateTime";
                    gv_dispaly.Columns["AW_UP_DATE"].Width = 120;
                    gv_dispaly.Columns["AW_DATE_TIME"].Visible = false;
                    gv_dispaly.Columns["SUGAR_DIFF"].Visible = false;                    
                }
                else
                {
                    gv_dispaly.DataSource = null;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void Reset()
        {
            txtDocNo.Text = "";
            txtDetails.Text = "";
            txtReason.Text = "";
            txtDateTime.Text = "";
            txtCounterNo.Text = "";
            txtRefNo.Text = "";
            txtCentre.Text = "";
            txtAppBy.Text = "";
            txtAppName.Text = "";
            txtRemark.Text = "";
            txtSugarDiff.Text = "";
        }
        private void gv_dispaly_DoubleClick_1(object sender, EventArgs e)
        {
            try
            {
                //select SAP_EMP_CD,SAP_EMP_NM from VIB_EMP_MAST where SAP_DPT in(select It_dpt from VIB_OTHER_ITEM where it_code=56)
                if (gv_dispaly.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = this.gv_dispaly.SelectedRows[0];
                    Reason = row.Cells["AW_REASON"].Value.ToString();
                    if (GWControl.OTH_ABNORMAL_RIGHTS_IMPLEMENT == 1)
                    {
                        if (!abRights.CheckUserAbnormal(Constr.currentuser, Reason))
                        {
                            MessageBox.Show("You have no permission");
                            return;
                        }
                    }
                    if (row.Cells["ACTION"].Value.ToString() == "ALLOWED")
                    {
                        MessageBox.Show("ACTION ALREADY TAKEN");
                        Reset();
                        return;
                    }
                    txtDocNo.Text = row.Cells["AW_DOC_NO"].Value.ToString();
                    txtDetails.Text = row.Cells["AW_FST_REMARKS"].Value.ToString();
                    txtReason.Text = row.Cells["Reason"].Value.ToString();
                    txtDateTime.Text = row.Cells["AW_DATE_TIME1"].Value.ToString();
                    txtCounterNo.Text = row.Cells["AW_WB_NO"].Value.ToString();
                    txtRefNo.Text = row.Cells["AW_REF_DOC_NO"].Value.ToString();
                    txtCentre.Text = row.Cells["AW_TRUCKNO"].Value.ToString();
                    if (Reason == "2" && GWControl.OTH_SUGAR_WEIGHT_ABNORMAL_IMPLEMENT == 2)
                    {
                        txtSugarDiff.Visible = true;
                        lblSugarWeightLabel.Visible = true;
                        txtSugarDiff.Text = row.Cells["SUGAR_DIFF"].Value.ToString();
                    }
                    else
                    {
                        txtSugarDiff.Visible = false;
                        lblSugarWeightLabel.Visible = false;
                    }
                    
                    txtRemark.Focus();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void gv_dispaly_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            e.Cancel = true;
        }

        private void txtAppBy_TextChanged(object sender, EventArgs e)
        {
            txtAppName.Text = "";
            if (txtAppBy.Text.Length > 0)
            {
                txtAppName.Text = param.GetAppName(txtAppBy.Text,txtDocNo.Text);
            }
        }

        private void txtAppBy_Leave(object sender, EventArgs e)
        {
            if (txtAppName.Text.Trim() == "" && txtAppBy.Text.Trim() != "")
            {
                MessageBox.Show("Emp Not Valid");
                txtAppBy.Text = "";
                txtAppBy.Focus();
            }

        }

        private void txtAppBy_DoubleClick(object sender, EventArgs e)
        {
            txtAppByHelp();
        }

        private void txtAppBy_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtAppByHelp();
            }
        }

        void txtAppByHelp()
        {
            string Query = "";
            if (GWControl.FACTORY_CODE == 60 || GWControl.FACTORY_CODE == 52)
            {
                if (txtDocNo.Text.Trim().Length == 0)
                {
                    return;
                }
                string ItemCode = VibrantLib.Classes.oracle.OracleDb.get_String("select oth_item from VIB_OTHER_CANE where  oth_no='" + txtDocNo.Text.Trim() + "' ", Constr.constr);
                Query = "select SAP_EMP_CD,SAP_EMP_NM from VIB_EMP_MAST where SAP_DPT in(select It_dpt from VIB_OTHER_ITEM where it_code='" + ItemCode + "')";
            }
            else
            {
                Query = "select SAP_EMP_CD,SAP_EMP_NM from VIB_EMP_MAST order by SAP_EMP_CD";
            }
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table(Query, Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtAppBy, 1);
            hvr.ShowDialog();
        }

        private void txtRemark_Leave(object sender, EventArgs e)
        {
            txtRemark.Text = txtRemark.Text.Replace('\'', ' ').Trim();
        }

        private void gv_dispaly_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //if (e.Value["ACTION"].Value.ToString() == "ALLOWED")
            if (this.gv_dispaly.Columns[e.ColumnIndex].Name == "ACTION")
            {
                if (e.Value.ToString() == "ALLOWED")
                {
                    gv_dispaly.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                }
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0)
            {
                LoadGrid(true);
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                timer1.Stop();
                if (tabControl1.SelectedIndex == 0)
                {
                    LoadGrid(false);
                }

            }
            catch (Exception ex)
            {
            }
            finally
            {

                timer1.Start();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                txtRemark.Text = txtRemark.Text.Replace('\'', ' ').Trim();
                if (validate())
                {
                    string _Dis = param.GetDISAPPROVE(Reason);
                    if (_Dis != "1")
                    {
                        MessageBox.Show("DISAPPROVE NOT ALLOW");
                        return;
                    }
                    if (MessageBox.Show("Do You Want To Disapprove ?", "Disapprove Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        if (param.DisapproveAbnormal(txtDocNo.Text, txtAppBy.Text, Reason, txtCounterNo.Text, txtRemark.Text))
                        {
                            MessageBox.Show("Disapprove Successfully");
                            Reset();
                            LoadGrid(true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
    }
}
