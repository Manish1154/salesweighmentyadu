using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class ParameterSetting : SForm
    {
        VibrantLib.Classes.ParamControl param = new VibrantLib.Classes.ParamControl();
        string controlid = null;
        Int64 oldValue;
        string  STDoldValue="";        
        public ParameterSetting()
        {
            InitializeComponent();
        }

        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            txtconid.TextAlign = HorizontalAlignment.Left;
            txtconvalue.TextAlign = HorizontalAlignment.Left;
            cbParameterType.SelectedIndex = 0;
            try
            {
                san_form1.start();
                //Logs.Log_FormOpen(this.Name);
                userActions1.HideSaveButton(userActions1.WillShowSaveButton(), btnSave);
                LoadGrid("ALL");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            Reset();
            txtconid.Enabled = true;
            controlid = null;
            STDoldValue = "";
            txtconid.Focus();
            txtStandard.Enabled = true;
            txtDescription.Enabled = true;
            cbIsActive.Enabled = true;
        }

        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtconid.Text == "")
            {
                errorProvider1.SetError(txtconid, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtconvalue.Text == "")
            {
                errorProvider1.SetError(txtconvalue, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtDescription.Text == "")
            {
                errorProvider1.SetError(txtDescription, "Cannot Be Blank");
                isvalidate = false;
            }
            return isvalidate;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int isactive = cbIsActive.Checked ? 1 : 0;
                int Pindex = cbParameterType.SelectedIndex;
                if (validate())
                {
                    Int64 MinValue = 0, MaxValue = 0;
                    if (!GWControl.CheckValidate(Convert.ToInt32(txtconid.Text.Trim()), Convert.ToInt64(txtconvalue.Text.Trim()), out MinValue, out MaxValue))
                    {
                        MessageBox.Show("PARAMETER ID=>" + Convert.ToInt32(txtconid.Text.Trim()) + " VALUE IS=>" + Convert.ToInt64(txtconvalue.Text.Trim()) + " IT SHOULD BE BETWEEN " + MinValue + " TO " + MaxValue);
                        return;
                    }
                    if (controlid == null)
                    {
                        if (param.InsertControl(txtconid.Text.Trim(), txtconvalue.Text.Trim(), txtDescription.Text.Trim(), isactive,txtStandard.Text))
                        {
                            MessageBox.Show("Added Successfully");
                            Reset();
                            LoadGrid(cbParameterType.Text.ToUpper());                            
                            txtconid.Focus();
                        }
                    }
                    else
                    {
                        Int64 CurVal;
                        Int64.TryParse(txtconvalue.Text.Trim(), out CurVal);                        
                        if (!param.InsertLog(txtconid.Text.Trim(), txtconvalue.Text.Trim(), oldValue, Constr.currentuser, P_Stnd_old: STDoldValue, P_Stnd_New:txtStandard.Text))
                        {
                            MessageBox.Show("Error In Update Log");
                            txtconid.Enabled = true;
                            Reset();
                            txtconid.Focus();
                            return;
                        }
                        if (param.UpdateControl(txtconid.Text.Trim(), txtconvalue.Text.Trim(), txtDescription.Text.Trim(),isactive, txtStandard.Text))
                        {
                            //GWControl.UpdateAbnormalStatus(txtconvalue.Text.Trim(), Convert.ToInt32(txtconid.Text.Trim()));
                            MessageBox.Show("Update Successfully");
                            txtconid.Enabled = true;
                            Reset();
                            txtconid.Focus();
                            LoadGrid(cbParameterType.Text.ToUpper());                            
                        }                       
                    }
                    GWControl.SetData(0);
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        void LoadGrid(string Type)
        {
            try
            {
                int isAll = cbAll.Checked ? 1 : 0;
                gv_dispaly.DataSource = param.Getdata(Type, isAll, txtSearchDesc.Text.Trim()).Tables[0];
                gv_dispaly.Columns["con_id"].HeaderText = "Control ID";
                gv_dispaly.Columns["con_value"].HeaderText = "Control Value";
                gv_dispaly.Columns["con_Standard"].HeaderText = "Standard Value";
                gv_dispaly.Columns["con_desc"].HeaderText = "Description";
                gv_dispaly.Columns["con_desc"].Width = 530;
                gv_dispaly.Columns["CON_ISACTIVE"].HeaderText = "ISACTIVE";
                gv_dispaly.Columns["CON_ISACTIVE"].Width = 530;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void Reset()
        {
            txtconid.Text = "";
            txtconvalue.Text = "";
            txtDescription.Text = "";
            txtStandard.Text = "";
            //cbIsActive.Checked = false;
        }
        private void LoadData(string controlid)
        {
            try
            {
                DataRow dr = param.getDataRow(controlid);
                if (dr != null)
                {                    
                    txtconid.Text = dr["con_id"].ToString();
                    txtconvalue.Text = dr["con_value"].ToString();
                    txtDescription.Text = dr["con_desc"].ToString();
                    txtStandard.Text = dr["con_Standard"].ToString();
                    STDoldValue = dr["con_Standard"].ToString();
                    Int64.TryParse(dr["con_value"].ToString(), out oldValue);
                    int flg;
                    int.TryParse(dr["con_isactive"].ToString(), out flg);
                    if (flg == 1)
                    {
                        cbIsActive.Checked = true;
                    }
                    else
                    {
                        cbIsActive.Checked = false;
                    }
                    txtconid.Enabled = false;
                    if (param.getStdValueChange()==1)
                    {
                        txtStandard.Enabled = true;
                        txtDescription.Enabled = true;
                        cbIsActive.Enabled = true;
                    }
                    else
                    {
                        txtStandard.Enabled = false;
                        txtDescription.Enabled = false;
                        cbIsActive.Enabled = false;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void gv_dispaly_DoubleClick_1(object sender, EventArgs e)
        {
            try
            {
                if (gv_dispaly.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = this.gv_dispaly.SelectedRows[0];
                    controlid = row.Cells["con_id"].Value.ToString();
                    LoadData(controlid);
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void txtconid_Leave(object sender, EventArgs e)
        {
            if (txtconid.Text.Trim().Length > 0)
            {
                string str;
                str = param.Getconrolid(txtconid.Text);
                if (txtconid.Text == str)
                {
                    if (MessageBox.Show("This Control ID Is Already Exists") == DialogResult.OK)
                    {
                        txtconid.Text = "";
                    }
                    txtconid.Focus();
                }
                controlid = null;
                STDoldValue = "";
            }
        }

        private void gv_dispaly_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            e.Cancel = true;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGrid(cbParameterType.Text.ToUpper());
        }

        private void cbAll_CheckedChanged(object sender, EventArgs e)
        {
            LoadGrid(cbParameterType.Text.ToUpper());
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadGrid(cbParameterType.Text.ToUpper());
        }
    }
}
