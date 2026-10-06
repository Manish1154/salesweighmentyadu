using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Weighments
{
    public partial class PressmudSpecial : SForm
    {
        VibrantLib.Classes.Village vill = new VibrantLib.Classes.Village();
        VibrantLib.Classes.Pressmud_Data objPressmud = new VibrantLib.Classes.Pressmud_Data();
        string controlid = null;
        public PressmudSpecial()
        {
            InitializeComponent();
        }

        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            san_form1.start();
            DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
            dateTimePicker1.Value = VibrantLib.Classes.Constr.getDateTime();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            txtVill.Text = "";
            txtVill.Focus();
        }


        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtVill.Text == "")
            {
                errorProvider1.SetError(txtVill, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtVillName.Text == "")
            {
                errorProvider1.SetError(txtVill, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtGroCode.Text == "")
            {
                errorProvider1.SetError(txtGroCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtGroName.Text == "")
            {
                errorProvider1.SetError(txtGroCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtBookQty.Text == "")
            {
                errorProvider1.SetError(txtBookQty, "Cannot Be Blank");
                isvalidate = false;
            }

            return isvalidate;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                try
                {
                    if (MessageBox.Show("Do You Want Save ?", "Save Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (objPressmud.InsertSpecial(GWControl.SEASON, txtVill.Text, txtGroCode.Text, txtBookQty.Text, Constr.currentuser, txtAppByCode.Text, "1"))
                        {
                            LoadGrid();
                            MessageBox.Show("Data Saved!");
                            txtVill.Text = "";
                            txtVill.Focus();
                        }
                        else
                        {
                            MessageBox.Show("SOMETHING WENT WRONG");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }
        private void Reset()
        {
            txtIfsc.Text = "";
            txtGroFather.Text = "";
            txtBankName.Text = "";
            txtGroName.Text = "";
            txtBankCode.Text = "";
            txtAdharno.Text = "";
            txtCla.Text = "";
            txtSuplly.Text = "";
            txtBookQty.Text = "";
            txtBQuota.Text = "";
            txtBankAccount.Text = "";
            txtSoc.Text = "";
            txtGrowerMobile.Text = "";
            txtSurveyArea.Text = "";
            txtAppByCode.Text = "";
        }

        void LoadGrid()
        {
            try
            {
                gv_dispaly.DataSource = objPressmud.getGridDataSPL(txtVill.Text, txtGroCode.Text, GWControl.SEASON);
                gv_dispaly.Columns["DateTime"].Width = 120;              
                gv_dispaly.Columns["QTY"].Width = 50;
                gv_dispaly.Columns["STATUS"].Width = 50;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtVill_TextChanged(object sender, EventArgs e)
        {
            txtVillName.Text = "";
            txtGroCode.Text = "";
            Reset();
            gv_dispaly.DataSource = null;
        }

        private void txtGroCode_TextChanged(object sender, EventArgs e)
        {
            Reset();
            gv_dispaly.DataSource = null;
        }

        private void txtGroCode_Enter(object sender, EventArgs e)
        {
            if (txtVillName.Text.Trim().Length <= 0)
            {
                txtVill.Focus();
            }
        }

        private void txtVill_Leave(object sender, EventArgs e)
        {
            if (txtVill.Text.Trim().Length > 0)
            {
                txtVillName.Text = vill.get_village_Name(txtVill.Text.Trim());
                if (txtVillName.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Invalid Village Code");
                    txtVill.Text = "";
                    txtVill.Focus();
                }
            }
        }

        private void txtGroCode_Leave(object sender, EventArgs e)
        {
            if (txtGroCode.Text.Trim().Length > 0 && txtVillName.Text.Trim().Length > 0)
            {
                DataRow drData = objPressmud.getGrowerData(txtVill.Text.Trim(), txtGroCode.Text.Trim());
                if (drData != null)
                {

                    txtGroName.Text = drData["g_name"].ToString();
                    txtGroFather.Text = drData["g_father"].ToString();
                    txtGrowerMobile.Text = drData["g_phonno"].ToString();
                    txtBankCode.Text = drData["g_bankcd"].ToString();
                    txtBankName.Text = drData["bnk_name"].ToString();
                    txtIfsc.Text = drData["bnk_ifsc"].ToString();
                    txtCla.Text = Convert.ToDecimal(drData["g_tarea"].ToString()).ToString("0.000");
                    txtBankAccount.Text = drData["g_bankac"].ToString();
                    txtAdharno.Text = drData["g_adhar"].ToString();
                    txtSoc.Text = drData["so_name"].ToString();
                    txtBQuota.Text = drData["g_bquota"].ToString();
                    txtSuplly.Text = objPressmud.getPurchaseData(txtVill.Text.Trim(), txtGroCode.Text.Trim());
                    txtSurveyArea.Text = Convert.ToDecimal(objPressmud.getSurveyArea(txtVill.Text.Trim(), txtGroCode.Text.Trim())).ToString("0.000");
                    if (txtBankAccount.Text.Trim().Length < 3)
                    {
                        MessageBox.Show("Non Account Holder Not Allow For PressMud!");
                        txtVill.Text = "";
                        txtVill.Focus();
                        return;
                    }
                    LoadGrid();
                }
                else
                {
                    MessageBox.Show("Invalid Grower");
                    txtGroCode.Text = "";
                    txtGroCode.Focus();
                }
            }
        }
        private void txtVill_DoubleClick(object sender, EventArgs e)
        {
            txtVillageHelp();
        }

        private void txtVill_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtVillageHelp();
            }
        }

        void txtVillageHelp()
        {
            DataTable dtVill = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT V_CODE,V_NAME FROM VILLAGE ORDER BY V_CODE", Constr.constr);
            helpdialog hvr = new helpdialog(dtVill, txtVill, 1);
            hvr.ShowDialog();
        }
        void txtGrowerHelp()
        {
            if (txtVillName.Text.Trim().Length > 0)
            {
                DataTable dtGrow = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT G_CODE,G_NAME,G_FATHER FROM GROWER WHERE G_VILL='" + txtVill.Text + "'  ORDER BY G_CODE", Constr.constr);
                helpdialog hvr = new helpdialog(dtGrow, txtGroCode, 1);
                hvr.ShowDialog();
            }
        }

        private void txtGroCode_DoubleClick(object sender, EventArgs e)
        {
            txtGrowerHelp();
        }

        private void txtGroCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtGrowerHelp();
            }
        }


        private void txtAppByCode_TextChanged(object sender, EventArgs e)
        {
            txtAppByName.Text = "";
        }

        private void txtAppByCode_Leave(object sender, EventArgs e)
        {
            if (txtAppByCode.Text.Trim().Length > 0)
            {
                txtAppByName.Text = objPressmud.getAppByName(txtAppByCode.Text);
            }
        }

        private void txtAppByCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtAppByCodeHelp();
            }
        }

        private void txtAppByCode_DoubleClick(object sender, EventArgs e)
        {
            txtAppByCodeHelp();
        }

        void txtAppByCodeHelp()
        {
            DataTable dtVill = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT SAP_EMP_CD,SAP_EMP_NM FROM VIB_EMP_MAST  ORDER BY SAP_EMP_CD", Constr.constr);
            helpdialog hvr = new helpdialog(dtVill, txtAppByCode, 1);
            hvr.ShowDialog();
        }

    }
}
