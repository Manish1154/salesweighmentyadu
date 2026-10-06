using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class GiraGanna : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        VibrantLib.Classes.Allow_Abnormal param = new VibrantLib.Classes.Allow_Abnormal();
        Alignment alig = new Alignment();
        public GiraGanna()
        {
            InitializeComponent();
        }
        private void PresssMudBookingReport_Load(object sender, EventArgs e)
        {
            san_form1.start();
            DateTime dtCur = Constr.getDateTime();


            //cbWtType.SelectedIndex = 0;
        }
        private void BindData()
        {
            DataRow dr = ERS.GiraGannadetailRecipt(txtchallan.Text);
            if (dr != null)
            {
                decimal TTare;
                decimal.TryParse(dr["T_TARE"].ToString(), out TTare);
                if (TTare > 0)
                {
                    MessageBox.Show("Tare already done");
                    return;
                }
                String S = ERS.GiraGannaLogchecking(txtchallan.Text);
                int LogCount;
                int.TryParse(S, out LogCount);
                if (LogCount > 0)
                {
                    MessageBox.Show("Log already exits");
                    return;
                }
                txtcentre.Text = dr["T_CENTRE"].ToString() + "/" + dr["C_NAME"].ToString();
                txttruck.Text = dr["T_TRUCK"].ToString();
                txtgrossweight.Text = dr["T_GROSS"].ToString();
            }
            else
            {
                MessageBox.Show("Data Not Found");
            }
        }
        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtchallan.Text == "")
            {
                errorProvider1.SetError(txtchallan, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtcentre.Text == "")
            {
                errorProvider1.SetError(txtcentre, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txttruck.Text == "")
            {
                errorProvider1.SetError(txttruck, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtgrossweight.Text == "")
            {
                errorProvider1.SetError(txtgrossweight, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtaddweight.Text == "")
            {
                errorProvider1.SetError(txtaddweight, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtapplicationno.Text == "")
            {
                errorProvider1.SetError(txtapplicationno, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtapprovedbyCode.Text == "")
            {
                errorProvider1.SetError(txtapprovedbyCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtapprovedbyName.Text == "")
            {
                errorProvider1.SetError(txtapprovedbyName, "Cannot Be Blank");
                isvalidate = false;
            }
            return isvalidate;
        }
        private void btnProcess_Click(object sender, EventArgs e)
        {
            try
            {
                if (validate())
                {
                    if (MessageBox.Show("Do You Want To Proceed ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        double Gweight; double addweight; double TotalWt;
                        double.TryParse(txtgrossweight.Text.Trim(), out Gweight);
                        double.TryParse(txtaddweight.Text.Trim(), out addweight);
                        TotalWt = Gweight + addweight;
                        if (addweight <= 0)
                        {
                            MessageBox.Show("Add Weight Should be Greater Than Zero");
                            return;
                        }
                        String S = ERS.GiraGannaLogchecking(txtchallan.Text);
                        int LogCount;
                        int.TryParse(S, out LogCount);
                        if (LogCount > 0)
                        {
                            MessageBox.Show("Log already exits");
                            return;
                        }
                        int i = ERS.InsertgrossintoGiraGanna(txtchallan.Text, txtapplicationno.Text, Gweight.ToString(), addweight.ToString(), TotalWt.ToString(), txtapprovedbyCode.Text);
                        if (i > 0)
                        {
                            int s = ERS.updategrossGiraGannaRecipt(txtchallan.Text, TotalWt.ToString());
                            if (s > 0)
                            {
                                MessageBox.Show("Updated");
                                Reset();
                                txtchallan.Text = "";
                                txtchallan.Focus();
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Reset()
        {
            txtcentre.Text = "";
            txttruck.Text = "";
            txtgrossweight.Text = "";
            txtaddweight.Text = "";
            txtapplicationno.Text = "";
            txtapprovedbyCode.Text = "";
            txtapprovedbyName.Text = "";
            txtfinalWt.Text = "";
        }
        private void txtchallan_TextChanged(object sender, EventArgs e)
        {
            Reset();
        }

        private void txtchallan_Leave(object sender, EventArgs e)
        {
            int challan;
            Int32.TryParse(txtchallan.Text.Trim(), out challan);
            if (challan > 0)
            {
                BindData();
            }
        }

        private void txtapprovedbyCode_TextChanged(object sender, EventArgs e)
        {
            txtapprovedbyName.Text = "";
            if (txtapprovedbyCode.Text.Length > 0)
            {
                txtapprovedbyName.Text = param.GetAppName(txtapprovedbyCode.Text);
            }
        }

        private void txtapprovedbyCode_DoubleClick(object sender, EventArgs e)
        {
            txtAppByHelp();
        }

        private void txtapprovedbyCode_Leave(object sender, EventArgs e)
        {
            if (txtapprovedbyName.Text.Trim() == "" && txtapprovedbyCode.Text.Trim() != "")
            {
                MessageBox.Show("Emp Not Valid");
                txtapprovedbyCode.Text = "";
                txtapprovedbyCode.Focus();
            }
        }

        private void txtapprovedbyCode_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.F1)
            {
                txtAppByHelp();
            }
        }

        void txtAppByHelp()
        {
            string Query = "select SAP_EMP_CD, SAP_EMP_NM from VIB_EMP_MAST order by SAP_EMP_CD";
            if (GWControl.FACTORY_CODE == 60)
            {
                Query = "select SAP_EMP_CD, SAP_EMP_NM from VIB_EMP_MAST WHERE SAP_DPT = 'C' order by SAP_EMP_CD";
            }
            DataTable dthelp = VibrantLib.Classes.oracle.OracleDb.get_Table(Query, Constr.constr);
            helpdialog hvr = new helpdialog(dthelp, txtapprovedbyCode, 1);
            hvr.ShowDialog();
        }

        private void txtaddweight_TextChanged(object sender, EventArgs e)
        {
            double Gweight; double addweight; double TotalWt;
            double.TryParse(txtgrossweight.Text.Trim(), out Gweight);
            double.TryParse(txtaddweight.Text.Trim(), out addweight);
            TotalWt = Gweight + addweight;
            txtfinalWt.Text = TotalWt.ToString();
        }
    }
}
