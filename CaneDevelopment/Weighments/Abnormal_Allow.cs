using sql_san;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class Abnormal_Allow : SForm
    {
        VibrantLib.Classes.Allow_Abnormal param = new VibrantLib.Classes.Allow_Abnormal();
        VibrantLib.Classes.ParamControl paramControl = new VibrantLib.Classes.ParamControl();
        ClAbnormalRights abRights = new ClAbnormalRights();
        ClAbnormalAppRights appRights = new ClAbnormalAppRights();
        ClActionMenu AMenu = new ClActionMenu();
        ToolStripMenuItem menuitem;
        string UserRoll = "";
        public Abnormal_Allow()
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
        string _Type = "";
        string CaneIncharge = "";
        string CaneGm = "";

        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();
                //userActions1.HideSaveButton(userActions1.WillShowSaveButton(), btnSave);
                UserRoll = param.GetUserRoll(Constr.currentuser);
                if (UserRoll=="1")
                {
                    tabPage2.Hide();
                }
                int ISModify, ISDelete;
                if (menuitem != null)
                {
                    string MenuItem = menuitem.Name;
                    AMenu.getUserAction(MenuItem, Constr.currentuser, out ISModify, out ISDelete);
                    if (ISModify != 1 && Constr.currentuser.ToLower().Trim() != "su")
                    {
                        //btnUpdate.Enabled = false;
                    }
                }
                LoadGrid(true);
                timer1.Interval = 1000 * 60 * 2;
                timer1.Enabled = true;
                if (GWControl.APP_BY_2_IMPLEMENT == 1)
                {
                    lblAppby2.Visible = true;
                    txtAppby2.Visible = true;
                    txtAppby2Name.Visible = true;
                }
                else
                {
                    lblAppby2.Visible = false;
                    txtAppby2.Visible = false;
                    txtAppby2Name.Visible = false;
                }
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
            //if (txtAppBy.Text == "")
            //{
            //    errorProvider1.SetError(txtAppBy, "Cannot Be Blank");
            //    isvalidate = false;
            //}
            //if (txtAppName.Text == "")
            //{
            //    errorProvider1.SetError(txtAppName, "Cannot Be Blank");
            //    isvalidate = false;
            //}
            return isvalidate;
        }


        public bool validateAllowPara()
        {
            errorProvider1.Clear();
            bool isvalidate = true;

            if (txtAppbyCode.Text == "")
            {
                errorProvider1.SetError(txtAppbyCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtAppbyName.Text == "")
            {
                errorProvider1.SetError(txtAppbyCode, "Cannot Be Blank");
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
                        if (GWControl.ABNORMAL_RIGHTS_IMPLEMENT == 1)
                        {
                            //if (!abRights.CheckUserAbnormal(Constr.currentuser, Reason))
                            //{
                            //    MessageBox.Show("You have no permission");
                            //    return;
                            //}
                        }
                        if (GWControl.ABNORMAL_APP_BY_RIGHTS_IMPLEMENT == 1)
                        {
                            //if (!appRights.CheckUserAbnormal(txtAppBy.Text, Reason))
                            //{
                            //    MessageBox.Show(txtAppName.Text + "\n Not authorised to approved this transaction");
                            //    return;
                            //}
                        }
                        if (UserRoll == "3")
                        {
                            if (GWControl.ABNORMAL_CANEINCHARGE_RIGHTS_IMPLEMENT == 1 && CaneIncharge == "0")
                            {
                                MessageBox.Show("First Approve from CaneInCharge");
                                return;
                            }
                            if (GWControl.ABNORMAL_CANEGM_RIGHTS_IMPLEMENT == 1 && CaneGm=="0")
                            {
                                MessageBox.Show("First Approve from CaneGM");
                                return;
                            }
                        }
                        if (UserRoll == "2" && GWControl.ABNORMAL_CANEINCHARGE_RIGHTS_IMPLEMENT == 1 && CaneIncharge == "0")
                        {
                            MessageBox.Show("First Approve from CaneInCharge");
                            return;
                        }
                        if (_Type == "1" && GWControl.PURCHASE_TOKEN_TO_GROSS_SEQUANCE_IMPLEMENT > 1 && Reason == "51")
                        {
                            string mgroup = VibrantLib.Classes.oracle.OracleDb.get_String("Select md_group from VIB_MODES where md_code=(select tk_mode from vib_token where tk_no='" + txtDocNo.Text + "')", Constr.constr);
                            int MG;
                            int.TryParse(mgroup, out MG);
                            if (MG > 0)
                            {
                                string JUMPF = "", JUMPB = "", last = ""; int DiffFind = 0;
                                new VibrantLib.Classes.Weighment.PurGross().CountTokenSer(txtDocNo.Text.Trim(), MG.ToString(), out JUMPF, out JUMPB, out last, out DiffFind);
                                if (DiffFind > 0)
                                {
                                    if (!(MessageBox.Show("Are You sure You want to allowed Advance Token ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK))
                                    {
                                        Reset();
                                        LoadGrid(true);
                                        return;
                                    }
                                }
                            }
                        }

                        if (_Type == "2" && GWControl.CENTRE_TOKEN_TO_GROSS_SEQUANCE_IMPLEMENT > 1 && Reason == "52")
                        {
                            string mgroup = VibrantLib.Classes.oracle.OracleDb.get_String("Select CMD_MODECATEG from CENTRE_MODES_MAP where CMD_MODECODE=(select tt_mode  from Vib_T_Token where tt_no='" + txtDocNo.Text + "')", Constr.constr);
                            int MG;
                            int.TryParse(mgroup, out MG);
                            if (MG > 0)
                            {
                                string JUMPF = "", JUMPB = "", last = ""; int DiffFind = 0;
                                new VibrantLib.Classes.Weighment.Gross().CountTokenSer(txtDocNo.Text.Trim(), MG.ToString(), out JUMPF, out JUMPB, out last, out DiffFind);
                                if (DiffFind > 0)
                                {
                                    if (!(MessageBox.Show("Are You sure You want to allowed Advance Token ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK))
                                    {
                                        Reset();
                                        LoadGrid(true);
                                        return;
                                    }
                                }
                            }
                        }
                        if (param.UpdateAbnormal(_Type, txtDocNo.Text, txtAppBy.Text, Reason, txtCounterNo.Text, txtRemark.Text, txtAppby2.Text,UserRoll))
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
                DataTable Dt = param.Getdata(ISLog,UserRoll).Tables[0];
                if (Dt.Rows.Count > 0)
                {
                    //foreach (DataRow dr in Dt.Rows)
                    //{
                    //    string Query = "";
                    //    if (dr["Type"].ToString().ToLower() == "p")
                    //    {
                    //        if (dr["AW_STATUS"].ToString() == "2")
                    //        {
                    //            Query = "select TK_NO tok,TK_TROLLEY TNO from VIB_TOKEN where TK_INDNO='" + dr["AW_DOC_NO"].ToString() + "'";
                    //        }
                    //        else if (dr["AW_STATUS"].ToString() == "3")
                    //        {
                    //            Query = "select GR_TOKEN tok,GR_TROLLEY TNO from VIB_GROSS where GR_INDNO='" + dr["AW_DOC_NO"].ToString() + "'";
                    //        }
                    //    }
                    //    else
                    //    {
                    //        if (dr["AW_STATUS"].ToString() == "2")
                    //        {
                    //            Query = "select TT_NO tok,TT_TRUCK TNO from VIB_T_TOKEN where TT_CHLN='" + dr["AW_DOC_NO"].ToString() + "'";
                    //        }
                    //        else if (dr["AW_STATUS"].ToString() == "3")
                    //        {
                    //            Query = "select T_TOKEN  tok, T_TRUCK TNO from VIB_TRUCKDAT where T_CHALLAN='" + dr["AW_DOC_NO"].ToString() + "'";
                    //        }
                    //        //int _CentreCode;
                    //        //int.TryParse(dr["aw_loc_cd"].ToString(), out _CentreCode);
                    //        //if (_CentreCode > 0)
                    //        //{
                    //        //    string Centre = VibrantLib.Classes.oracle.OracleDb.get_String("Select C_name from vib_centre where c_code='" + _CentreCode + "'", Constr.constr);
                    //        //    if (Centre.Length > 0) dr["aw_loc_cd"] = _CentreCode.ToString() + "/" + Centre;
                    //        //}

                    //    }
                    //    if (Query.Length > 0)
                    //    {
                    //        DataRow drData = VibrantLib.Classes.oracle.OracleDb.get_DataRow(Query, Constr.constr);
                    //        if (drData != null)
                    //        {
                    //            dr["tokenno"] = drData["tok"].ToString();
                    //            dr["AW_TRUCKNO"] = drData["TNO"].ToString();
                    //        }

                    //    }
                    //}

                    Dt.AcceptChanges();
                    gv_dispaly.DataSource = Dt;
                    gv_dispaly.Columns["AW_WB_NO"].HeaderText = "Counter";
                    gv_dispaly.Columns["AW_WB_NO"].Width = 60;
                    gv_dispaly.Columns["Type"].Visible = false;
                    gv_dispaly.Columns["TypeDesc"].HeaderText = "Type";
                    gv_dispaly.Columns["TypeDesc"].Width = 50;
                    gv_dispaly.Columns["AW_DOC_NO"].HeaderText = "Document No";
                    gv_dispaly.Columns["tokenno"].HeaderText = "Token No";
                    gv_dispaly.Columns["tokenno"].Width = 70;
                    gv_dispaly.Columns["tokenno"].Visible = false;
                    gv_dispaly.Columns["CDate"].HeaderText = "Date";
                    gv_dispaly.Columns["CDate"].Width = 100;
                    gv_dispaly.Columns["AW_DATE_TIME1"].HeaderText = "Act. DateTime";
                    gv_dispaly.Columns["AW_DATE_TIME1"].Width = 120;
                    gv_dispaly.Columns["AW_REASON"].Visible = false;
                    gv_dispaly.Columns["Reason"].HeaderText = "Reason";
                    gv_dispaly.Columns["Reason"].Width = 350;
                    gv_dispaly.Columns["AW_FST_REMARKS"].HeaderText = "Detail Reason";
                    gv_dispaly.Columns["AW_FST_REMARKS"].Width = 350;
                    gv_dispaly.Columns["MODES"].HeaderText = "Mode";
                    gv_dispaly.Columns["MODES"].Width = 50;
                    gv_dispaly.Columns["AW_TRUCKNO"].HeaderText = "Truck/Trolly";
                    //aw_ref_loc_cd
                    gv_dispaly.Columns["AW_REF_LOC_CD"].HeaderText = "Ref Centre";
                    gv_dispaly.Columns["AW_REF_LOC_CD"].Width = 60;
                    gv_dispaly.Columns["AW_REF_DOC_NO"].HeaderText = "Ref Document";
                    gv_dispaly.Columns["AW_REASON"].HeaderText = "Reason";
                    gv_dispaly.Columns["AW_REASON"].Visible = false;
                    gv_dispaly.Columns["aw_loc_cd"].HeaderText = "Centre";
                    gv_dispaly.Columns["aw_loc_cd"].Width = 60;
                    gv_dispaly.Columns["AW_STATUS"].HeaderText = "STATUS";
                    gv_dispaly.Columns["AW_STATUS"].Visible = false;
                    gv_dispaly.Columns["ACTION"].HeaderText = "ACTION";
                    gv_dispaly.Columns["ACTION"].Width = 65;
                    gv_dispaly.Columns["AW_UP_DATE"].HeaderText = "UPDateTime";
                    gv_dispaly.Columns["AW_UP_DATE"].Width = 120;
                    gv_dispaly.Columns["AW_CANEGM_FLAG"].HeaderText = "CANEGMACTION";
                    gv_dispaly.Columns["AW_CANEGM_FLAG"].Width = 65;
                    gv_dispaly.Columns["AW_CANEGM_DATETIME"].HeaderText = "UPDateTime";
                    gv_dispaly.Columns["AW_CANEGM_DATETIME"].Width = 120;
                    gv_dispaly.Columns["AW_InCharge_FLAG"].HeaderText = "InCharageACTION";
                    gv_dispaly.Columns["AW_InCharge_FLAG"].Width = 65;
                    gv_dispaly.Columns["AW_InCharge_DATETIME"].HeaderText = "UPDateTime";
                    gv_dispaly.Columns["AW_InCharge_DATETIME"].Width = 120;
                    gv_dispaly.Columns["AW_DATE_TIME"].Visible = false;
                    //gv_dispaly.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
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
            txtAppby2.Text = "";
            txtAppby2Name.Text = "";
        }
        private void gv_dispaly_DoubleClick_1(object sender, EventArgs e)
        {
            try
            {
                if (gv_dispaly.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = this.gv_dispaly.SelectedRows[0];
                    Reason = row.Cells["AW_REASON"].Value.ToString();
                    CaneIncharge = row.Cells["AW_InCharge_FLAG"].Value.ToString();
                    CaneGm = row.Cells["AW_CANEGM_FLAG"].Value.ToString();
                    if (GWControl.ABNORMAL_RIGHTS_IMPLEMENT == 1)
                    {
                        //if (!abRights.CheckUserAbnormal(Constr.currentuser, Reason))
                        //{
                        //    MessageBox.Show("You have no permission");
                        //    return;
                        //}
                    }
                    if (UserRoll == "3")
                    {                      
                        if (GWControl.ABNORMAL_CANEINCHARGE_RIGHTS_IMPLEMENT == 1 && CaneIncharge=="0")
                        {
                            MessageBox.Show("First Approve from CaneInCharge");
                            return;
                        }
                        if (GWControl.ABNORMAL_CANEGM_RIGHTS_IMPLEMENT == 1 && CaneGm=="0")
                        {
                            MessageBox.Show("First Approve from CaneGM");
                            return;
                        }
                    }
                    if (UserRoll == "2" && GWControl.ABNORMAL_CANEINCHARGE_RIGHTS_IMPLEMENT == 1 && CaneIncharge=="0")
                    {
                        MessageBox.Show("First Approve from CaneInCharge");
                        return;
                    }                    

                    if (row.Cells["ACTION"].Value.ToString() == "ALLOWED")
                    {
                        MessageBox.Show("ACTION ALREADY TAKEN");
                        Reset();
                        return;
                    }
                    string TCateg = "";
                    if (Reason == "14" || Reason == "15")
                    {

                        TCateg = VibrantLib.Classes.oracle.OracleDb.get_String("select TK_CATEG from vib_token WHERE TK_NO ='" + row.Cells["AW_DOC_NO"].Value.ToString() + "'", Constr.constr);

                    }
                    if (GWControl.PURCHASE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT == 2 && (Reason == "14" || Reason == "15") && TCateg != "0")
                    {
                        MessageBox.Show("PURCHASE GROSS HADA WEIGHT ABNORNAL ALLOW NOT POSSIBLE ");
                        Reset();
                        return;
                    }
                    txtDocNo.Text = row.Cells["AW_DOC_NO"].Value.ToString();
                    txtDetails.Text = row.Cells["AW_FST_REMARKS"].Value.ToString();
                    txtReason.Text = row.Cells["Reason"].Value.ToString();
                    txtDateTime.Text = row.Cells["AW_DATE_TIME1"].Value.ToString();
                    txtCounterNo.Text = row.Cells["AW_WB_NO"].Value.ToString();
                    txtRefNo.Text = row.Cells["AW_REF_DOC_NO"].Value.ToString();
                    txtCentre.Text = row.Cells["aw_loc_cd"].Value.ToString();
                    _Type = row.Cells["Type"].Value.ToString();
                    if (_Type == "P")
                    {
                        _Type = "1";
                    }
                    else
                    {
                        _Type = "2";
                    }
                    int _CentreCode;
                    int.TryParse(txtCentre.Text, out _CentreCode);
                    if (_CentreCode > 0)
                    {
                        string Centre = VibrantLib.Classes.oracle.OracleDb.get_String("Select C_name from vib_centre where c_code='" + _CentreCode + "'", Constr.constr);
                        if (Centre.Length > 0) txtCentre.Text = _CentreCode.ToString() + "/" + Centre;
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
                txtAppName.Text = param.GetAppName(txtAppBy.Text);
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
            string Query = "select SAP_EMP_CD, SAP_EMP_NM from VIB_EMP_MAST order by SAP_EMP_CD";
            if (GWControl.FACTORY_CODE == 60)
            {
                Query = "select SAP_EMP_CD, SAP_EMP_NM from VIB_EMP_MAST WHERE SAP_DPT = 'C' order by SAP_EMP_CD";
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
                else
                {
                    if (GWControl.FACTORY_CODE == 59)
                    {
                        string _res = this.gv_dispaly.Rows[e.RowIndex].Cells["REASON"].Value.ToString();
                        if (_res.Contains("2-CENTRE TRUCK TARE WEIGHT DIFFERENCE"))
                        {
                            gv_dispaly.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
                        }
                    }
                }
            }
            if (GWControl.FACTORY_CODE == 58)
            {
                if (this.gv_dispaly.Columns[e.ColumnIndex].Name == "AW_REF_DOC_NO")
                {
                    string _res = this.gv_dispaly.Rows[e.RowIndex].Cells["REASON"].Value.ToString();
                    string _RefNO = this.gv_dispaly.Rows[e.RowIndex].Cells["AW_REF_DOC_NO"].Value.ToString();
                    if (_res.Contains("1-CONSECUTIVE GROSS WEIGHT DIFFRENCE-RECEIPT"))
                    {
                        if (_RefNO.Length > 0 && _RefNO != "0")
                        {
                            string _Res = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT t_truck + ' / ' + CONVERT(VARCHAR, t_gross * 100) + ' KG.' FROM vib_truckdat where t_token='" + _RefNO + "'", Constr.constr);
                            if (_Res.Trim().Length > 0)
                            {
                                var cell = gv_dispaly.Rows[e.RowIndex].Cells[e.ColumnIndex];
                                cell.ToolTipText = _Res;
                                //ToolTip tt = new ToolTip();
                                //tt.InitialDelay = 3000;
                                //gv_dispaly.ShowCellToolTips = false;
                                //tt.SetToolTip(gv_dispaly, cell.Value.ToString());                              
                            }
                        }
                    }
                }
            }
        }
        int para4 = 0;
        Int64 para11 = 0;
        Int64 para20 = 0;
        Int64 para33 = 0;
        int para66 = 0;
        int para67 = 0;
        int para74 = 0;
        int para113 = 0;
        int para159 = 0;
        int para221 = 0;
        int para215 = 0;
        int para265 = 0;
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0)
            {
                LoadGrid(true);
            }
            if (tabControl1.SelectedIndex == 1)
            {
                LoadParameter(true);
                txtP66.Focus();
            }
        }
        void LoadParameter(bool Log)
        {
            int Value = 0;
            Int64 LValue = 0;
            string Query = "SELECT CON_ID,CON_VALUE FROM WEIGHT_PARAM ORDER BY CON_ID";         
            DataTable DT;
            if (Log)
            {
                DT = VibrantLib.Classes.oracle.OracleDb.get_Table(Query, Constr.constr);
            }
            else
            {
                DT = VibrantLib.Classes.oracle.OracleDb.get_TableWL(Query, Constr.constr);
            }
            if (DT != null && DT.Rows.Count > 0)
            {
                foreach (DataRow item in DT.Rows)
                {
                    int Code = Convert.ToInt32(item["CON_ID"].ToString());
                    if (Code == 11 || Code == 20 || Code == 33)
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
                        case 20: para20 = LValue; break;
                        case 33: para33 = LValue; break;
                        case 66: para66 = Value; break;
                        case 67: para67 = Value; break;
                        case 74: para74 = Value; break;
                        case 113: para113 = Value; break;
                        case 159: para159 = Value; break;
                        case 221: para221 = Value; break;
                        case 215: para215 = Value; break;
                        case 265: para265 = Value; break;
                    }
                }
                txtP4.Text = para4.ToString();
                //txtP11.Text = para11.ToString();
                //txtP20.Text = para20.ToString();
                //txtP33.Text = para33.ToString();

                txtP66.Text = para66.ToString();
                txtP67.Text = para67.ToString();
                txtP74.Text = para74.ToString();
                txtP215.Text = para215.ToString();
                txtP221.Text = para221.ToString();
                DataRow drData = VibrantLib.Classes.oracle.OracleDb.get_DataRow("SELECT CN_LTG_C,CN_LTG_T,CN_LTG_TC,CN_LTG_TRUCK,CN_LTG_TRALA FROM SEASON", Constr.constr);
                if (drData != null)
                {
                    LblLast66.Text = drData["CN_LTG_C"].ToString();
                    LblLast67.Text = drData["CN_LTG_T"].ToString();
                    LblLast215.Text = drData["CN_LTG_TRUCK"].ToString();
                    LblLast74.Text = drData["CN_LTG_TC"].ToString();
                    LblLast221.Text = drData["CN_LTG_TRALA"].ToString();
                }
                if (para66 == 0)
                {
                    txtP66.Visible = false;
                    lbl66.Visible = false;
                    LblLast66.Visible = false;
                }
                else
                {
                    txtP66.Visible = true;
                    lbl66.Visible = true;
                    LblLast66.Visible = true;
                }
                if (para67 == 0)
                {
                    txtP67.Visible = false;
                    lbl67.Visible = false;
                    LblLast67.Visible = false;
                }
                else
                {
                    txtP67.Visible = true;
                    lbl67.Visible = true;
                    LblLast67.Visible = true;
                }
                if (para74 == 0)
                {
                    txtP74.Visible = false;
                    lbl74.Visible = false;
                    LblLast74.Visible = false;
                }
                else
                {
                    txtP74.Visible = true;
                    lbl74.Visible = true;
                    LblLast74.Visible = true;
                }
                if (para215 == 0)
                {
                    txtP215.Visible = false;
                    lbl215.Visible = false;
                    LblLast215.Visible = false;
                }
                else
                {
                    txtP215.Visible = true;
                    lbl215.Visible = true;
                    LblLast215.Visible = true;
                }
                if (para221 == 0)
                {
                    txtP221.Visible = false;
                    lbl221.Visible = false;
                    LblLast221.Visible = false;
                }
                else
                {
                    txtP221.Visible = true;
                    lbl221.Visible = true;
                    LblLast221.Visible = true;
                }
                txtP113.Text = para113.ToString();
                txtP159.Text = para159.ToString();
                txtP265.Text = para265.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (validateAllowPara())
            {
                if (MessageBox.Show("Do You Want Update ?", "Update Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    int temp = 0;
                    Int64 ltemp = 0;

                    int.TryParse(txtP4.Text, out temp);
                    Update(4, temp, para4);

                    //Int64.TryParse(txtP11.Text, out ltemp);
                    //Update(11, ltemp, para11);

                    //Int64.TryParse(txtP20.Text, out ltemp);
                    //Update(20, ltemp, para20);

                    //Int64.TryParse(txtP33.Text, out ltemp);
                    //Update(33, ltemp, para33);

                    int.TryParse(txtP66.Text, out temp);
                    Update(66, temp, para66);

                    int.TryParse(txtP67.Text, out temp);
                    Update(67, temp, para67);

                    int.TryParse(txtP74.Text, out temp);
                    Update(74, temp, para74);

                    int.TryParse(txtP113.Text, out temp);
                    Update(113, temp, para113);

                    int.TryParse(txtP159.Text, out temp);
                    Update(159, temp, para159);

                    int.TryParse(txtP221.Text, out temp);
                    Update(221, temp, para221);

                    int.TryParse(txtP215.Text, out temp);
                    Update(215, temp, para215);

                    int.TryParse(txtP265.Text, out temp);
                    Update(265, temp, para265);
                    LoadParameter(true);
                    MessageBox.Show("Update Successfully");
                }
            }
        }

        public void Update(int conid, long Value, long oldValue)
        {
            if (Value != oldValue)
            {
                string RemarkData = "";
                if (txtRemarkAllow.Text == "")
                {
                    RemarkData = " ";
                }
                else
                {
                    RemarkData = txtRemarkAllow.Text;
                }
                Int64 MinValue = 0, MaxValue = 0;
                if (!GWControl.CheckValidate(conid, Value, out MinValue, out MaxValue))
                {
                    MessageBox.Show("PARAMETER ID=>" + conid + " VALUE IS=>" + Value + " IT SHOULD BE BETWEEN " + MinValue + " TO " + MaxValue);
                    return;
                }
                if (!paramControl.InsertLog(conid.ToString(), Value.ToString(), oldValue, Constr.currentuser, txtAppbyCode.Text, RemarkData))
                {
                    MessageBox.Show("Error In Update Log Parameter:" + conid);
                    return;
                }
                paramControl.UpdateControl(conid.ToString(), Value.ToString());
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

        private void txtP20_Leave(object sender, EventArgs e)
        {
            #region old
            //if (cbShiftFree.Checked && txtP20.Text.Length > 0)
            //{
            //    DataRow dr = VibrantLib.Classes.oracle.OracleDb.get_DataRow("select is_no,is_status,is_vill,is_grow,IS_SHIFT_FREE  from Vib_issued where is_no=" + txtP20.Text + "", Constr.constr);
            //    if (dr == null)
            //    {
            //        MessageBox.Show("Invalid Purchy");
            //        txtP20.Focus();
            //        return;
            //    }
            //    else if (dr["is_status"].ToString() != "0")
            //    {
            //        MessageBox.Show("Purchy Alreadey Weighted");
            //        txtP20.Focus();
            //        return;
            //    }
            //    else if (dr["IS_SHIFT_FREE"].ToString() == "1")
            //    {
            //        MessageBox.Show("Purchy Alreadey Mark As SHIFT FREE");
            //        txtP20.Focus();
            //        return;
            //    }
            //    if (MessageBox.Show("Purchy Code " + dr["is_vill"].ToString() + "/" + dr["is_grow"].ToString(), "Do You Want Update ?", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            //    {
            //        if (!paramControl.InsertLog("20", "1", 0, Constr.currentuser))
            //        {
            //            MessageBox.Show("Error In Update Log Parameter:20");
            //            return;
            //        }
            //        int RCount = VibrantLib.Classes.oracle.OracleDb.ExecuteNonQuery("update Vib_issued set IS_SHIFT_FREE=1  where is_no=" + txtP20.Text + "", Constr.constr);
            //        if (RCount > 0)
            //        {
            //            MessageBox.Show("Updated!");
            //            txtP20.Text = "";
            //            txtP20.Focus();
            //        }
            //    }
            //}
            #endregion
        }
        bool IsValidIndents(TextBox txt, out DataRow OutData)
        {
            DataRow dr = VibrantLib.Classes.oracle.OracleDb.get_DataRow("select is_no,is_status,is_vill,is_grow,IS_SHIFT_FREE,is_categ,is_ds_dt,is_mode,is_centre ,v_name,g_name,g_father,C_NAME from Vib_issued join vib_village on v_code=is_vill join vib_grower on g_vill=is_vill and g_code=is_grow LEFT OUTER JOIN VIB_CENTRE ON C_CODE=is_centre where is_no=" + txt.Text + "", Constr.constr);
            if (dr == null)
            {
                MessageBox.Show("Invalid Purchy");
                OutData = null;
                return false;
            }
            else if (dr["is_status"].ToString() != "0")
            {
                MessageBox.Show("Purchy Alreadey Weighted");
                OutData = null;
                return false;
            }
            //MessageBox.Show("Purchy Code " + dr["is_vill"].ToString() + "/" + dr["is_grow"].ToString());
            OutData = dr;
            return true;
        }
        bool IsValidChallan(TextBox txt, out DataRow OutData)
        {
            DataRow dr = VibrantLib.Classes.oracle.OracleDb.get_DataRow("select CCH_CHALLAN_NO,cch_truck_no,cch_date,cch_weight_flag,c_code,c_name,TR_MODE,CCH_CANE_TYPE,GETDATE() CruDate from VIB_CNT_CHALLAN_HHT left outer join VIB_Centre on c_code = CCH_CENTRE left outer join VIB_TRUCKS on CCH_TRUCK_NO = TR_NO WHERE CCH_CHALLAN_NO =" + txt.Text + "", Constr.constr);
            if (dr == null)
            {
                MessageBox.Show("Invalid Challan");
                OutData = null;
                return false;
            }
            else if (dr["cch_weight_flag"].ToString() != "0")
            {
                MessageBox.Show("Challan Alreadey Weighted");
                OutData = null;
                return false;
            }
            OutData = dr;
            return true;
        }
        bool IsValidPToken(TextBox txt, out DataRow OutData)
        {
            DataRow dr = VibrantLib.Classes.oracle.OracleDb.get_DataRow(@"select tk_no,tk_vill,tk_grower,v_name,g_name,g_father,TK_CN_CD,TK_DATE,TK_MODE,TK_CATEG from vib_token  
            join vib_village on v_code = tk_vill
            join vib_grower on g_vill = tk_vill and g_code = tk_grower where tk_no = " + txt.Text + "", Constr.constr);
            if (dr == null)
            {
                MessageBox.Show("Invalid Token");
                OutData = null;
                return false;
            }
            OutData = dr;
            return true;
        }

        bool IsValidCToken(TextBox txt, out DataRow OutData)
        {
            DataRow dr = VibrantLib.Classes.oracle.OracleDb.get_DataRow(@"select TT_CHLN,TT_TRUCK,TT_date,c_code,c_name,TR_MODE,TT_CATEG,GETDATE() CruDate from vib_t_token  
             left outer join VIB_Centre on c_code = TT_CNT 
             left outer join VIB_TRUCKS on TR_NO = TT_TRUCK
             WHERE TT_NO = " + txt.Text + "", Constr.constr);
            if (dr == null)
            {
                MessageBox.Show("Invalid Token");
                OutData = null;
                return false;
            }
            OutData = dr;
            return true;
        }
        private void txtAppbyCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtAppbyCodeHelp();
            }
        }

        private void txtAppbyCode_DoubleClick(object sender, EventArgs e)
        {
            txtAppbyCodeHelp();
        }
        void txtAppbyCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select SAP_EMP_CD,SAP_EMP_NM from VIB_EMP_MAST order by SAP_EMP_CD", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtAppbyCode, 1);
            hvr.ShowDialog();
        }

        private void txtAppbyCode_Leave(object sender, EventArgs e)
        {
            if (txtAppbyName.Text.Trim() == "" && txtAppbyCode.Text.Trim() != "")
            {
                MessageBox.Show("Emp Not Valid");
                txtAppbyCode.Text = "";
                txtAppbyCode.Focus();
            }
        }

        private void txtAppbyCode_TextChanged(object sender, EventArgs e)
        {
            txtAppbyName.Text = "";
            if (txtAppbyCode.Text.Length > 0)
            {
                txtAppbyName.Text = param.GetAppName(txtAppbyCode.Text);
            }
        }
        private void txtP33_Leave(object sender, EventArgs e)
        {

        }
        private void txtP11_Leave(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtChallanAllow_Leave(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (txtP20.Text.Length > 0)
            {
                DataRow dr;
                if (!IsValidIndents(txtP20, out dr))
                {
                    txtP20.Focus();
                    return;
                }
                bool isFound = GWControl.getTRANS_BYPASS(1, txtP20.Text);
                if (isFound)
                {
                    MessageBox.Show("THIS INDENT NO ALREADY BYPASS");
                    txtP20.Focus();
                    return;
                }
                if (!validateAllowPara())
                {
                    txtAppbyCode.Focus();
                    return;
                }
                //message show 4683/1 Mahendra s/o Pratap Singh Village-Nagal Jat                
                if (dr != null)
                {
                    if (MessageBox.Show(dr["is_vill"].ToString() + "/" + dr["is_grow"].ToString() + " " + dr["g_name"].ToString() + " s/o " + dr["g_father"].ToString() + " Village-" + dr["v_name"].ToString(), "Do you want to bypass!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        DateTime dtDsdt = Convert.ToDateTime(dr["is_ds_dt"].ToString());
                        bool isInsert = GWControl.InsertTRANS_BYPASS(1, dr["is_centre"].ToString(), txtP20.Text, dtDsdt, dr["is_vill"].ToString(), dr["is_grow"].ToString(), dr["is_mode"].ToString(), dr["is_categ"].ToString(), "0", "1", "TOKEN SHIFT BY PASS", txtAppbyCode.Text, txtRemarkAllow.Text);
                        if (isInsert)
                        {
                            MessageBox.Show("Successfully Bypassed.");
                            txtP20.Text = "";
                            txtP20.Focus();
                        }
                    }
                    else
                    {
                        txtP20.Focus();
                    }
                }
            }
            else
            {
                txtP20.Focus();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (txtP33.Text.Length > 0)
            {
                DataRow dr;
                if (!IsValidIndents(txtP33, out dr))
                {

                    txtP33.Focus();
                    return;
                }
                bool isFound = GWControl.getTRANS_BYPASS(2, txtP33.Text);
                if (isFound)
                {
                    MessageBox.Show("THIS INDENT NO ALREADY ALLOW");

                    txtP33.Focus();
                    return;
                }
                string Query = "select count(*) from VIB_CENTRE where c_wmnt_gate=1 and c_code='" + dr["is_centre"].ToString() + "'";
                int CTCount = 0;
                int.TryParse(VibrantLib.Classes.oracle.OracleDb.get_String(Query, Constr.constr), out CTCount);
                if (CTCount > 0)
                {
                    MessageBox.Show("THIS CENTRE[" + dr["is_centre"].ToString() + "-" + dr["c_name"].ToString() + "] ALREADY ALLOW ON GATE ");
                    txtP33.Focus();
                    return;
                }
                if (!validateAllowPara())
                {
                    txtAppbyCode.Focus();
                    return;
                }
                //message show 4683/1 Mahendra s/o Pratap Singh Village-Nagal Jat                
                if (dr != null)
                {
                    if (MessageBox.Show(dr["is_vill"].ToString() + "/" + dr["is_grow"].ToString() + " " + dr["g_name"].ToString() + " s/o " + dr["g_father"].ToString() + " Village-" + dr["v_name"].ToString() + " Centre: " + dr["is_centre"].ToString() + "/" + dr["c_name"].ToString() + " ", "Do you want to Allow?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        DateTime dtDsdt = Convert.ToDateTime(dr["is_ds_dt"].ToString());
                        bool isInsert = GWControl.InsertTRANS_BYPASS(1, dr["is_centre"].ToString(), txtP33.Text, dtDsdt, dr["is_vill"].ToString(), dr["is_grow"].ToString(), dr["is_mode"].ToString(), dr["is_categ"].ToString(), "0", "2", "GATE WEIGHTMENT ALLOW", txtAppbyCode.Text, txtRemark.Text);
                        if (isInsert)
                        {
                            MessageBox.Show("Successfully Allow.");
                            txtP33.Text = "";
                            txtP33.Focus();
                        }
                    }
                    else
                    {
                        txtP33.Focus();
                    }
                }
            }
            else
            {
                txtP33.Focus();
            }
        }
        private void button6_Click(object sender, EventArgs e)
        {
            if (txtP11.Text.Length > 0)
            {
                DataRow dr;
                if (!IsValidIndents(txtP11, out dr))
                {
                    txtP11.Focus();
                    return;
                }
                bool isFound = GWControl.getTRANS_BYPASS(3, txtP11.Text);
                if (isFound)
                {
                    MessageBox.Show("THIS INDENT NO ALREADY ALLOW");
                    txtP11.Focus();
                    return;
                }
                string GBadCaneSupp = VibrantLib.Classes.oracle.OracleDb.get_String("Select ISNULL(g_bad,0) from vib_Grower where g_vill='" + dr["is_vill"].ToString() + "' and g_code='" + dr["is_grow"].ToString() + "'", Constr.constr);
                if (GBadCaneSupp == "")
                {
                    GBadCaneSupp = "0";
                }
                if (!(Convert.ToInt32(GBadCaneSupp) >= GWControl.BAD_CANE_MAXIMUM_LIMIT))
                {
                    MessageBox.Show("Bad Cane Limit Not Over");
                    txtP11.Focus();
                    return;
                }
                if (!validateAllowPara())
                {
                    txtAppbyCode.Focus();
                    return;
                }
                //message show 4683/1 Mahendra s/o Pratap Singh Village-Nagal Jat                
                if (dr != null)
                {
                    if (MessageBox.Show(dr["is_vill"].ToString() + "/" + dr["is_grow"].ToString() + " " + dr["g_name"].ToString() + " s/o " + dr["g_father"].ToString() + " Village-" + dr["v_name"].ToString(), "Do you want to Allow!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        DateTime dtDsdt = Convert.ToDateTime(dr["is_ds_dt"].ToString());
                        bool isInsert = GWControl.InsertTRANS_BYPASS(1, dr["is_centre"].ToString(), txtP11.Text, dtDsdt, dr["is_vill"].ToString(), dr["is_grow"].ToString(), dr["is_mode"].ToString(), dr["is_categ"].ToString(), "0", "3", "BAD CANE ALLOW", txtAppbyCode.Text, txtRemark.Text);
                        if (isInsert)
                        {
                            MessageBox.Show("Successfully Allow.");
                            txtP11.Text = "";
                            txtP11.Focus();
                        }
                    }
                    else
                    {
                        txtP11.Focus();
                    }
                }
            }
            else
            {
                txtP11.Focus();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (txtChallanAllow.Text.Length > 0)
            {
                DataRow dr;
                if (!IsValidChallan(txtChallanAllow, out dr))
                {
                    txtChallanAllow.Focus();
                    return;
                }
                bool isFound = GWControl.getTRANS_BYPASS(4, txtChallanAllow.Text);
                if (isFound)
                {
                    MessageBox.Show("THIS CHALLAN ALREADY ALLOW");
                    txtChallanAllow.Focus();
                    return;
                }
                DateTime dtDsdt = Convert.ToDateTime(dr["cch_date"].ToString());
                TimeSpan day = Convert.ToDateTime(dr["CruDate"].ToString()) - Convert.ToDateTime(dr["cch_date"].ToString());
                string S_SetTokValidDay = (GWControl.CENTRE_TOKEN_CHALLAN_VALID_DAYS * 24).ToString();
                if (day.TotalHours <= Convert.ToInt32(S_SetTokValidDay))
                {
                    MessageBox.Show("Challan Not Expire!");
                    txtChallanAllow.Focus();
                    return;
                }
                if (!validateAllowPara())
                {
                    txtAppbyCode.Focus();
                    return;
                }
                //message show 4683/1 Mahendra s/o Pratap Singh Village-Nagal Jat                
                if (dr != null)
                {
                    DateTime Dtchallan = Convert.ToDateTime(dr["cch_date"].ToString());
                    if (MessageBox.Show("Cnt:" + dr["c_code"].ToString() + " " + dr["C_name"].ToString() + " Veh:" + dr["cch_truck_no"].ToString() + " DispDt:" + Dtchallan.ToString("dd/MMM/yyyy"), "Do you want to Allow!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        bool isInsert = GWControl.InsertTRANS_BYPASS(2, dr["c_code"].ToString(), txtChallanAllow.Text, Dtchallan, "0", "0", dr["TR_MODE"].ToString(), dr["CCH_CANE_TYPE"].ToString(), dr["cch_truck_no"].ToString(), "4", "EXPIRE CHALLAN ALLOW", txtAppbyCode.Text, txtRemarkAllow.Text);
                        if (isInsert)
                        {
                            MessageBox.Show("Successfully Allow.");
                            txtChallanAllow.Text = "";
                            txtChallanAllow.Focus();
                        }
                    }
                    else
                    {
                        txtChallanAllow.Focus();
                    }
                }
            }
            else
            {
                txtChallanAllow.Focus();
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (txtPurchaseSeqToken.Text.Length > 0)
            {
                DataRow dr;
                if (!IsValidPToken(txtPurchaseSeqToken, out dr))
                {
                    txtPurchaseSeqToken.Focus();
                    return;
                }
                bool isFound = GWControl.getTRANS_BYPASS(5, txtPurchaseSeqToken.Text);
                if (isFound)
                {
                    MessageBox.Show("THIS TOKEN NO ALREADY ALLOW");
                    txtPurchaseSeqToken.Focus();
                    return;
                }
                if (!validateAllowPara())
                {
                    txtAppbyCode.Focus();
                    return;
                }
                if (dr != null)
                {
                    if (MessageBox.Show(dr["tk_vill"].ToString() + "/" + dr["tk_grower"].ToString() + " " + dr["g_name"].ToString() + " s/o " + dr["g_father"].ToString() + " Village-" + dr["v_name"].ToString(), "Do you want to Allow!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        DateTime dtDsdt = Convert.ToDateTime(dr["TK_DATE"].ToString());
                        bool isInsert = GWControl.InsertTRANS_BYPASS(1, dr["TK_CN_CD"].ToString(), txtPurchaseSeqToken.Text, dtDsdt, dr["tk_vill"].ToString(), dr["tk_grower"].ToString(), dr["TK_MODE"].ToString(), dr["TK_CATEG"].ToString(), "0", "5", "PURCHASE TOKEN SEQUENCE ALLOW", txtAppbyCode.Text, txtRemark.Text);
                        if (isInsert)
                        {
                            MessageBox.Show("Successfully Allow.");
                            txtPurchaseSeqToken.Text = "";
                            txtPurchaseSeqToken.Focus();
                        }
                    }
                    else
                    {
                        txtPurchaseSeqToken.Focus();
                    }
                }
            }
            else
            {
                txtPurchaseSeqToken.Focus();
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {

            if (txtReceiptSecToken.Text.Length > 0)
            {
                DataRow dr;
                if (!IsValidCToken(txtReceiptSecToken, out dr))
                {
                    txtReceiptSecToken.Focus();
                    return;
                }
                bool isFound = GWControl.getTRANS_BYPASS(6, txtReceiptSecToken.Text);
                if (isFound)
                {
                    MessageBox.Show("THIS TOKEN NO ALREADY ALLOW");
                    txtReceiptSecToken.Focus();
                    return;
                }
                if (!validateAllowPara())
                {
                    txtAppbyCode.Focus();
                    return;
                }
                if (dr != null)
                {
                    if (MessageBox.Show("Cnt:" + dr["c_code"].ToString() + " " + dr["C_name"].ToString() + " Veh:" + dr["TT_TRUCK"].ToString(), "Do you want to Allow!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        DateTime dtDsdt = Convert.ToDateTime(dr["TT_date"].ToString());
                        bool isInsert = GWControl.InsertTRANS_BYPASS(2, dr["c_code"].ToString(), txtReceiptSecToken.Text, dtDsdt, "0", "0", dr["TR_MODE"].ToString(), dr["TT_CATEG"].ToString(), "0", "6", "RECEIPT TOKEN SEQUENCE ALLOW", txtAppbyCode.Text, txtRemark.Text);
                        if (isInsert)
                        {
                            MessageBox.Show("Successfully Allow.");
                            txtReceiptSecToken.Text = "";
                            txtReceiptSecToken.Focus();
                        }
                    }
                    else
                    {
                        txtReceiptSecToken.Focus();
                    }
                }
            }
            else
            {
                txtReceiptSecToken.Focus();
            }
        }

        private void txtAppby2_TextChanged(object sender, EventArgs e)
        {
            txtAppby2Name.Text = "";
            if (txtAppby2.Text.Length > 0)
            {
                txtAppby2Name.Text = param.GetAppName(txtAppby2.Text);
            }
        }

        private void txtAppby2_Leave(object sender, EventArgs e)
        {
            if (txtAppby2Name.Text.Trim() == "" && txtAppby2.Text.Trim() != "")
            {
                MessageBox.Show("Emp Not Valid");
                txtAppby2.Text = "";
                txtAppby2.Focus();
            }
        }

        private void txtAppby2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtAppBy2Help();
            }
        }

        private void txtAppby2_DoubleClick(object sender, EventArgs e)
        {
            txtAppBy2Help();
        }
        void txtAppBy2Help()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select SAP_EMP_CD,SAP_EMP_NM from VIB_EMP_MAST order by SAP_EMP_CD", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtAppby2, 1);
            hvr.ShowDialog();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (txtIndentAllow.Text.Length > 0)
            {
                DataRow dr;
                if (!IsValidIndents(txtIndentAllow, out dr))
                {
                    txtIndentAllow.Focus();
                    return;
                }
                bool isFound = GWControl.getTRANS_BYPASS(7, txtIndentAllow.Text);
                if (isFound)
                {
                    MessageBox.Show("THIS INDENT NO ALREADY ALLOW");
                    txtIndentAllow.Focus();
                    return;
                }
                if (!validateAllowPara())
                {
                    txtAppbyCode.Focus();
                    return;
                }
                //message show 4683/1 Mahendra s/o Pratap Singh Village-Nagal Jat                
                if (dr != null)
                {
                    DateTime dtDsdt = Convert.ToDateTime(dr["is_ds_dt"].ToString());
                    if (MessageBox.Show(dr["is_vill"].ToString() + "/" + dr["is_grow"].ToString() + " " + dr["g_name"].ToString() + " s/o " + dr["g_father"].ToString() + " Village-" + dr["v_name"].ToString() + " Centre: " + dr["is_centre"].ToString() + "/" + dr["c_name"].ToString() + " Date:"+ dtDsdt.ToString("dd/MM/yyyy"), "Do you want to Allow?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        
                        bool isInsert = GWControl.InsertTRANS_BYPASS(1, dr["is_centre"].ToString(), txtIndentAllow.Text, dtDsdt, dr["is_vill"].ToString(), dr["is_grow"].ToString(), dr["is_mode"].ToString(), dr["is_categ"].ToString(), "0", "7", "INDENT EXPIRE ALLOW", txtAppbyCode.Text, txtRemark.Text);
                        if (isInsert)
                        {
                            MessageBox.Show("Successfully Allow.");
                            txtIndentAllow.Text = "";
                            txtIndentAllow.Focus();
                        }
                    }
                    else
                    {
                        txtIndentAllow.Focus();
                    }
                }
            }
            else
            {
                txtIndentAllow.Focus();
            }
        }
    }
}
