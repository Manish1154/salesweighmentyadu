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

namespace CaneDevelopment.Weighments
{
    public partial class WeightmentParamUser : SForm
    {
        VibrantLib.Classes.ParamControl param = new VibrantLib.Classes.ParamControl();
        public WeightmentParamUser()
        {
            InitializeComponent();
        }
        int para4 = 0;
        Int64 para11 = 0;
        int para54 = 0;
        int para58 = 0;
        int para61 = 0;
        int para63 = 0;
        int para64 = 0;
        int para66 = 0;
        int para67 = 0;
        int para104 = 0;
        int para106 = 0;
        int para107 = 0;
        int para155 = 0;
        int para204 = 0;
        int para207 = 0;
        int para210 = 0;
        int para212 = 0;
        int para213 = 0;
        int para215 = 0;
        int para254 = 0;
        int para256 = 0;
        int para257 = 0;
        int para262 = 0;
        private void WeightmentParamUser_Load(object sender, EventArgs e)
        {
            san_form1.start();
            int Value = 0;
            Int64 LValue = 0;
            string Query = "SELECT CON_ID,CON_VALUE FROM WEIGHT_PARAM ORDER BY  CON_ID";
            DataTable DT = VibrantLib.Classes.oracle.OracleDb.get_Table(Query, Constr.constr);
            if (DT != null && DT.Rows.Count > 0)
            {
                foreach (DataRow item in DT.Rows)
                {
                    int Code = Convert.ToInt32(item["CON_ID"].ToString());
                    if (Code == 11 || Code == 20)
                    {
                        LValue = Convert.ToInt64(item["CON_VALUE"].ToString());
                    }
                    else
                    {
                        Value = Convert.ToInt32(item["CON_VALUE"].ToString());
                    }
                    switch (Code)
                    {
                        case 4: para4 = Value; break;
                        case 11: para11 = LValue; break;
                        case 54: para54 = Value; break;
                        case 58: para58 = Value; break;
                        case 61: para61 = Value; break;
                        case 63: para63 = Value; break;
                        case 64: para64 = Value; break;
                        case 66: para66 = Value; break;
                        case 67: para67 = Value; break;
                        case 104: para104 = Value; break;
                        case 106: para106 = Value; break;
                        case 107: para107 = Value; break;
                        case 155: para155 = Value; break;
                        case 204: para204 = Value; break;
                        case 207: para207 = Value; break;
                        case 210: para210 = Value; break;
                        case 212: para212 = Value; break;
                        case 213: para213 = Value; break;
                        case 215: para215 = Value; break;
                        case 254: para254 = Value; break;
                        case 256: para256 = Value; break;
                        case 257: para257 = Value; break;
                        case 262: para262 = Value; break;
                    }
                }

                txtP4.Text = para4.ToString();
                txtP11.Text = para11.ToString();
                txtP54.Text = para54.ToString();
                txtP58.Text = para58.ToString();
                txtP61.Text = para61.ToString();
                txtP63.Text = para63.ToString();
                txtP64.Text = para64.ToString();
                txtP66.Text = para66.ToString();
                txtP67.Text = para67.ToString();
                txtP104.Text = para104.ToString();
                txtP106.Text = para106.ToString();
                txtP107.Text = para107.ToString();
                txtP155.Text = para155.ToString();
                txtP204.Text = para204.ToString();
                txtP207.Text = para207.ToString();
                txtP210.Text = para210.ToString();
                txtP212.Text = para212.ToString();
                txtP213.Text = para213.ToString();
                txtP215.Text = para215.ToString();
                txtP254.Text = para254.ToString();
                txtP256.Text = para256.ToString();
                txtP257.Text = para257.ToString();
                txtP262.Text = para262.ToString();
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
                Int64 ltemp = 0;
                int.TryParse(txtP4.Text, out temp);
                Update(4, temp, para4);

                Int64.TryParse(txtP11.Text, out ltemp);
                Update(11, ltemp, para11);

                int.TryParse(txtP54.Text, out temp);
                Update(54, temp, para54);

                int.TryParse(txtP58.Text, out temp);
                Update(58, temp, para58);

                int.TryParse(txtP61.Text, out temp);
                Update(61, temp, para61);

                int.TryParse(txtP63.Text, out temp);
                Update(63, temp, para63);

                int.TryParse(txtP64.Text, out temp);
                Update(64, temp, para64);

                int.TryParse(txtP66.Text, out temp);
                Update(66, temp, para66);

                int.TryParse(txtP67.Text, out temp);
                Update(67, temp, para67);

                int.TryParse(txtP104.Text, out temp);
                Update(104, temp, para104);

                int.TryParse(txtP106.Text, out temp);
                Update(106, temp, para106);

                int.TryParse(txtP107.Text, out temp);
                Update(107, temp, para107);

                int.TryParse(txtP155.Text, out temp);
                Update(155, temp, para155);

                int.TryParse(txtP204.Text, out temp);
                Update(204, temp, para204);

                int.TryParse(txtP207.Text, out temp);
                Update(207, temp, para207);

                int.TryParse(txtP210.Text, out temp);
                Update(210, temp, para210);

                int.TryParse(txtP212.Text, out temp);
                Update(212, temp, para212);

                int.TryParse(txtP213.Text, out temp);
                Update(213, temp, para213);

                int.TryParse(txtP215.Text, out temp);
                Update(215, temp, para215);

                int.TryParse(txtP254.Text, out temp);
                Update(254, temp, para254);

                int.TryParse(txtP256.Text, out temp);
                Update(256, temp, para256);

                int.TryParse(txtP257.Text, out temp);
                Update(257, temp, para257);

                int.TryParse(txtP262.Text, out temp);
                Update(262, temp, para262);
                MessageBox.Show("Update Successfully");
            }
        }
        public void Update(int conid, long Value, long oldValue)
        {
            if (Value != oldValue)
            {
                if (!param.InsertLog(conid.ToString(), Value.ToString(), oldValue, Constr.currentuser))
                {
                    MessageBox.Show("Error In Update Log Parameter:" + conid);
                    return;
                }
            }
            if (param.UpdateControl(conid.ToString(), Value.ToString()))
            {
                GWControl.UpdateAbnormalStatus(Value.ToString(), Convert.ToInt32(conid.ToString()));
            }
        }
    }
}
