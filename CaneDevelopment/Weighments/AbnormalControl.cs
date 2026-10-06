using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class AbnormalControl : SForm
    {
        VibrantLib.Classes.ParamControl param = new VibrantLib.Classes.ParamControl();
        public AbnormalControl()
        {
            InitializeComponent();
        }
        /*
52-Min. Time Gap b/w Token To Gross
53-Max. Time Gap b/w Token To Gross
60-Consecutive Gross Wt Diff. (+/-)
102-Min. Time Gap b/w Gross To Tare
103-Max. Time Gap b/w Gross To Tare
154-Min. Time Gap b/w Previous Tare & Next Token
202-Min. Time Gap b/w Token To Gross
203-Max. Time Gap b/w Token To Gross
209-Consecutive Gross Wt Difference. (+/-)
252-Min. Time Gap b/w Gross To Tare
253-Max. Time Gap b/w Gross To Tare
261-Standard Tare Wt Difference (+/-)
             */
        int para52 = 0;
        int para53 = 0;
        int para60 = 0;
        int para102 = 0;
        int para103 = 0;
        int para154 = 0;
        int para202 = 0;
        int para203 = 0;
        int para209 = 0;
        int para252 = 0;
        int para253 = 0;
        int para261 = 0;


        string S_para52 = "";
        string S_para53 = "";
        string S_para60 = "";
        string S_para102 = "";
        string S_para103 = "";
        string S_para154 = "";
        string S_para202 = "";
        string S_para203 = "";
        string S_para209 = "";
        string S_para252 = "";
        string S_para253 = "";
        string S_para261 = "";



        private void WeightmentParamUser_Load(object sender, EventArgs e)
        {
            GWControl.SetData(0);
            san_form1.start();
            LoadParameter();
            checkBoxMark();
        }

        private void checkBoxMark()
        {
            if (GWControl.TOKEN_TO_GROSS_TIME_CHECK_IMPLEMENT > 0)
            {
                cb52.Checked = true;
                cb53.Checked = true;
            }
            else
            {
                cb52.Checked = false;
                cb53.Checked = false;
            }
            if (GWControl.PURCHASE_GROSS_CONSECUTIVE_WEIGHT_CHECK_IMPLEMENT > 0)
            {
                cb60.Checked = true;
            }
            else
            {
                cb60.Checked = false;
            }

            if (GWControl.GROSS_TO_TARE_TIME_CHECK_IMPLEMENT > 0)
            {
                cb102.Checked = true;
                cb103.Checked = true;
            }
            else
            {
                cb102.Checked = false;
                cb103.Checked = false;
            }

            if (GWControl.CENTRE_TOKEN_TO_GROSS_TIME_CHECK_IMPLEMENT > 0)
            {
                cb202.Checked = true;
                cb203.Checked = true;
            }
            else
            {
                cb202.Checked = false;
                cb203.Checked = false;
            }

            if (GWControl.CENTRE_GROSS_CONSECUTIVE_WEIGHT_CHECK_IMPLEMENT > 0)
            {
                cb209.Checked = true;
            }
            else
            {
                cb209.Checked = false;
            }

            if (GWControl.CENTRE_GROSS_TO_TARE_TIME_CHECK_IMPLEMENT > 0)
            {
                cb252.Checked = true;
                cb253.Checked = true;
            }
            else
            {
                cb252.Checked = false;
                cb253.Checked = false;
            }

            if (GWControl.CENTRE_STANDARD_TARE_WEIGHT_IMPLEMENT > 0)
            {
                cb261.Checked = true;
            }
            else
            {
                cb261.Checked = false;
            }
            cb154.Checked = true;
        }

        void LoadParameter()
        {
            int Value = 0;
            string StndVal = "";
            string Query = "SELECT CON_ID,CON_VALUE,con_standard FROM WEIGHT_PARAM WHERE CON_ID IN (52,53,60,102,103,154,202,203,209,252,253,261) ORDER BY  CON_ID";
            DataTable DT = VibrantLib.Classes.oracle.OracleDb.get_Table(Query, Constr.constr);
            if (DT != null && DT.Rows.Count > 0)
            {
                foreach (DataRow item in DT.Rows)
                {
                    int Code = Convert.ToInt32(item["CON_ID"].ToString());

                    Value = Convert.ToInt32(item["CON_VALUE"].ToString());
                    StndVal = item["con_standard"].ToString();
                    switch (Code)
                    {
                        case 52: para52 = Value; S_para52 = StndVal; break;
                        case 53: para53 = Value; S_para53 = StndVal; break;
                        case 60: para60 = Value; S_para60 = StndVal; break;
                        case 102: para102 = Value; S_para102 = StndVal; break;
                        case 103: para103 = Value; S_para103 = StndVal; break;
                        case 154: para154 = Value; S_para154 = StndVal; break;
                        case 202: para202 = Value; S_para202 = StndVal; break;
                        case 203: para203 = Value; S_para203 = StndVal; break;
                        case 209: para209 = Value; S_para209 = StndVal; break;
                        case 252: para252 = Value; S_para252 = StndVal; break;
                        case 253: para253 = Value; S_para253 = StndVal; break;
                        case 261: para261 = Value; S_para261 = StndVal; break;
                    }
                }
                txtSP52.Text = S_para52.ToString();
                txtSP53.Text = S_para53.ToString();
                txtSP60.Text = S_para60.ToString();
                txtSP102.Text = S_para102.ToString();
                txtSP103.Text = S_para103.ToString();
                txtSP154.Text = S_para154.ToString();
                txtSP202.Text = S_para202.ToString();
                txtSP203.Text = S_para203.ToString();
                txtSP209.Text = S_para209.ToString();
                txtSP252.Text = S_para252.ToString();
                txtSP253.Text = S_para253.ToString();
                txtSP261.Text = S_para261.ToString();
                //
                txtP52.Text = para52.ToString();
                txtP53.Text = para53.ToString();
                txtP60.Text = para60.ToString();
                txtP102.Text = para102.ToString();
                txtP103.Text = para103.ToString();
                txtP154.Text = para154.ToString();
                txtP202.Text = para202.ToString();
                txtP203.Text = para203.ToString();
                txtP209.Text = para209.ToString();
                txtP252.Text = para252.ToString();
                txtP253.Text = para253.ToString();
                txtP261.Text = para261.ToString();


            }
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Do You Want Update ?", "Update Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                int temp = 0;
                int.TryParse(txtP52.Text, out temp);
                Update(52, temp, para52);

                int.TryParse(txtP53.Text, out temp);
                Update(53, temp, para53);

                int.TryParse(txtP60.Text, out temp);
                Update(60, temp, para60);

                int.TryParse(txtP102.Text, out temp);
                Update(102, temp, para102);

                int.TryParse(txtP103.Text, out temp);
                Update(103, temp, para103);

                int.TryParse(txtP154.Text, out temp);
                Update(154, temp, para154);

                int.TryParse(txtP202.Text, out temp);
                Update(202, temp, para202);

                int.TryParse(txtP203.Text, out temp);
                Update(203, temp, para203);

                int.TryParse(txtP209.Text, out temp);
                Update(209, temp, para209);

                int.TryParse(txtP252.Text, out temp);
                Update(252, temp, para252);

                int.TryParse(txtP253.Text, out temp);
                Update(253, temp, para253);

                int.TryParse(txtP261.Text, out temp);
                Update(261, temp, para261);
                LoadParameter();
                MessageBox.Show("Update Successfully");
            }
        }
        public void Update(int conid, long Value, long oldValue)
        {
            if (Value != oldValue)
            {
                Int64 MinValue = 0, MaxValue = 0;
                if (!GWControl.CheckValidate(conid, Value, out MinValue, out MaxValue))
                {
                    MessageBox.Show("PARAMETER ID=>" + conid + " VALUE IS=>" + Value + " IT SHOULD BE BETWEEN " + MinValue + " TO " + MaxValue);
                    return;
                }
                if (!param.InsertLog(conid.ToString(), Value.ToString(), oldValue, Constr.currentuser))
                {
                    MessageBox.Show("Error In Update Log Parameter:" + conid);
                    return;
                }
                param.UpdateControl(conid.ToString(), Value.ToString());
            }
        }

    }
}
