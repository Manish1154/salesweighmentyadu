using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Weighments
{
    public partial class SetPort : SForm
    {

        public SetPort()
        {
            InitializeComponent();
        }
        VibrantLib.Classes.Season season = new Season();
        VibrantLib.Classes.Katta kanta = new Katta();
        DataTable dt;
        private void SetPort_Load(object sender, EventArgs e)
        {
            san_form1.start();
            LoadData();
            txtUnit.Focus();

        }


        void LoadData()
        {
            dt = season.GetSeasonDetails();
            if (dt.Rows.Count > 0)
            {
                txtUnit.Text = dt.Rows[0]["UNITNAME"].ToString();
                dtpShiftStartTime.Value = Convert.ToDateTime(dt.Rows[0]["S_CHEDATETIME"].ToString());
                dtpSeasonStart.Value = Convert.ToDateTime(dt.Rows[0]["S_SEASONSTARTDATE"].ToString());
                txtFTPIP.Text = dt.Rows[0]["S_IMGPATH"].ToString();
                txtFTPUSER.Text = dt.Rows[0]["S_URLID"].ToString();
                txtFTPPassword.Text = dt.Rows[0]["S_URLPASS"].ToString();
                txtSeason.Text = dt.Rows[0]["S_SEASON"].ToString();
                txtJoona.Text = Convert.ToDecimal(dt.Rows[0]["JOONA_PERCENT"].ToString()).ToString("0.00");
                txtEarlySMP.Text = Convert.ToDecimal(dt.Rows[0]["UP_SMP_EARLY_RATE"].ToString()).ToString("0.00");
                txtEarlyTotal.Text = Convert.ToDecimal(dt.Rows[0]["UP_TOT_EARLY_RATE"].ToString()).ToString("0.00");
                txtGeneralSMP.Text = Convert.ToDecimal(dt.Rows[0]["UP_SMP_GENERAL_RATE"].ToString()).ToString("0.00");
                txtGeneralTotal.Text = Convert.ToDecimal(dt.Rows[0]["UP_TOT_GENERAL_RATE"].ToString()).ToString("0.00");
                txtRejectSMP.Text = Convert.ToDecimal(dt.Rows[0]["UP_SMP_REJECTED_RATE"].ToString()).ToString("0.00");
                txtRejectTotal.Text = Convert.ToDecimal(dt.Rows[0]["UP_TOT_REJECTED_RATE"].ToString()).ToString("0.00");
                if (dt.Rows[0]["PStndValUpdate"].ToString() == "0")
                {
                    cbStdvaluechage.Checked = false;
                }
                else
                {

                    cbStdvaluechage.Checked = true;
                }
                txtLastCart.Text = dt.Rows[0]["CN_LTG_C"].ToString();
                txtLasttrolly.Text = dt.Rows[0]["CN_LTG_T"].ToString();
                txtLastTactorCart.Text = dt.Rows[0]["CN_LTG_TC"].ToString();
                txtLastTruck.Text = dt.Rows[0]["CN_LTG_TRUCK"].ToString();
                txtLastTralla.Text = dt.Rows[0]["CN_LTG_TRALA"].ToString();
            }

            #region Truck
            txtTruckToken.Text = OracleDb.get_String("SELECT CN_TOKEN FROM CONTROL_TRUCK_TOKEN", Constr.constr);
            txtTruckGatePass.Text = OracleDb.get_String("SELECT CN_GTPASS  FROM CONTROL_TRUCK_GATEPASS", Constr.constr);
            txtTrallaToken.Text = OracleDb.get_String("SELECT CN_TRALA_TOKEN FROM CONTROL_TRALA_TOKEN", Constr.constr);
            #endregion

            #region Purchase
            txtCartToken.Text = OracleDb.get_String("SELECT CN_LTK_C_UP FROM CONTROL_TOKEN_CART", Constr.constr);
            txtCartGross.Text = OracleDb.get_String("SELECT CN_LGW_C  FROM CONTROL_GROSS_CART", Constr.constr);
            txtCartMillpur.Text = OracleDb.get_String("SELECT CN_LMP_C_UP  FROM CONTROL_MILL_CART", Constr.constr);
            txtTrollyToken.Text = OracleDb.get_String("SELECT CN_LTK_T_UP FROM CONTROL_TOKEN_TROLLEY", Constr.constr);
            txtTrollyGross.Text = OracleDb.get_String("SELECT CN_LGW_T  FROM CONTROL_GROSS_TROLLEY", Constr.constr);
            txtTrollyMillpur.Text = OracleDb.get_String("SELECT CN_LMP_T_UP  FROM CONTROL_MILL_TROLLEY", Constr.constr);
            txtTCToken.Text = OracleDb.get_String("SELECT CN_LTK_TC_UP FROM CONTROL_TOKEN_TRACTORCART", Constr.constr);
            txtTCGross.Text = OracleDb.get_String("SELECT CN_LGW_TC FROM CONTROL_GROSS_TRACTORCART", Constr.constr);
            txtTCMillpur.Text = OracleDb.get_String("SELECT CN_LMP_TC_UP FROM CONTROL_MILL_TRACTORCART", Constr.constr);
            #endregion
        }
        private void btnSetShift_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do You Want Update ?", "Process Update", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (season.UpDateShiftStartTimeORShiftHour(dtpShiftStartTime.Value, dtpSeasonStart.Value, txtSeason.Text.Trim(), txtJoona.Text.Trim(), cbStdvaluechage.Checked ? "1" : "0"))
                {
                    MessageBox.Show("Updated");
                }
            }
        }
        private void btnSetUnit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do You Want Update ?", "Process Update", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (season.SetUnitName(txtUnit.Text))
                {
                    MessageBox.Show("Updated");
                }
            }
        }
        private void btnFtp_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do You Want Update ?", "Process Update", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (season.SetImagePatch(txtFTPIP.Text.Trim(), txtFTPUSER.Text.Trim(), txtFTPPassword.Text.Trim()))
                {
                    MessageBox.Show("Updated");
                }
            }
        }

        private void btnRate_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do You Want Update ?", "Process Update", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (season.SetRate(txtEarlySMP.Text.Trim(), txtEarlyTotal.Text.Trim(), txtGeneralSMP.Text.Trim(), txtGeneralTotal.Text.Trim(), txtRejectSMP.Text.Trim(), txtRejectTotal.Text.Trim()))
                {
                    MessageBox.Show("Updated");
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //            Dear Cd pandey,

            //As requird please find oracle dump file import  script for oracle 19c

            //Step1 - Put the.dmp  backup dump file in data_pump_dir(Location  C:\pp\oracle\admin\sbi\dpdump\ )

            //Oracle dmp file import script  run on dos command prompt-- -

            //impdp  schemas = sbi directory = DATA_PUMP_DIR  dumpfile = sbidp.dmp logfile = sbidp_imp.log

            //input-- userid
            //input - password


            if (MessageBox.Show("Do You Want Update ?", "Process Update", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                Int64 OldValue = 0;
                Int64 NewValue = 0;
                int UpDateCount = 0;
                #region Truck
                if (cbTruckToken.Checked)
                {
                    //OldValue = Convert.ToInt64(OracleDb.get_String("SELECT CN_TOKEN FROM CONTROL_TRUCK_TOKEN", Constr.constr));
                    //NewValue = Convert.ToInt64(txtTruckToken.Text);
                    //if (NewValue > OldValue)
                    //{
                        OracleDb.ExecuteNonQuery("UPDATE CONTROL_TRUCK_TOKEN SET CN_TOKEN='" + txtTruckToken.Text + "'", Constr.constr);
                        UpDateCount++;
                   // }
                }
                if (cbTruckGatePass.Checked)
                {
                    //OldValue = Convert.ToInt64(OracleDb.get_String("SELECT CN_GTPASS FROM CONTROL_TRUCK_GATEPASS", Constr.constr));
                    //NewValue = Convert.ToInt64(txtTruckGatePass.Text);
                    //if (NewValue > OldValue)
                    //{
                        OracleDb.ExecuteNonQuery("UPDATE CONTROL_TRUCK_GATEPASS SET CN_GTPASS='" + txtTruckGatePass.Text + "'", Constr.constr);
                        UpDateCount++;
                    //}
                }
                if (cbTrallaToken.Checked)
                {
                    //OldValue = Convert.ToInt64(OracleDb.get_String("SELECT CN_TRALA_TOKEN FROM CONTROL_TRALA_TOKEN", Constr.constr));
                    //NewValue = Convert.ToInt64(txtTrallaToken.Text);
                    //if (NewValue > OldValue)
                    //{
                        OracleDb.ExecuteNonQuery("UPDATE CONTROL_TRALA_TOKEN SET CN_TRALA_TOKEN='" + txtTrallaToken.Text + "'", Constr.constr);
                        UpDateCount++;
                    //}
                }
                #endregion

                #region Purchase
                if (cbCartToken.Checked)
                {
                    //OldValue = Convert.ToInt64(OracleDb.get_String("SELECT CN_LTK_C_UP FROM CONTROL_TOKEN_CART", Constr.constr));
                    //NewValue = Convert.ToInt64(txtCartToken.Text);
                    //if (NewValue > OldValue)
                    //{                        
                        OracleDb.ExecuteNonQuery("UPDATE CONTROL_TOKEN_CART SET CN_LTK_C_UP='" + txtCartToken.Text + "'", Constr.constr);
                        UpDateCount++;
                    //}
                }
                if (cbCartGross.Checked)
                {
                    //OldValue = Convert.ToInt64(OracleDb.get_String("SELECT CN_LGW_C  FROM CONTROL_GROSS_CART", Constr.constr));
                    //NewValue = Convert.ToInt64(txtCartGross.Text);
                    //if (NewValue > OldValue)
                    //{
                        OracleDb.ExecuteNonQuery("UPDATE CONTROL_GROSS_CART SET CN_LGW_C='" + txtCartGross.Text + "'", Constr.constr);
                        UpDateCount++;
                    //}
                }
                if (cbCartMillpur.Checked)
                {
                    //OldValue = Convert.ToInt64(OracleDb.get_String("SELECT CN_LMP_C_UP  FROM CONTROL_MILL_CART", Constr.constr));
                    //NewValue = Convert.ToInt64(txtCartMillpur.Text);
                    //if (NewValue > OldValue)
                    //{                        
                        OracleDb.ExecuteNonQuery("UPDATE CONTROL_MILL_CART SET CN_LMP_C_UP='" + txtCartMillpur.Text + "'", Constr.constr);
                        UpDateCount++;
                    //}
                }
                if (cbTrollyToken.Checked)
                {
                    //OldValue = Convert.ToInt64(OracleDb.get_String("SELECT CN_LTK_T_UP FROM CONTROL_TOKEN_TROLLEY", Constr.constr));
                    //NewValue = Convert.ToInt64(txtTrollyToken.Text);
                    //if (NewValue > OldValue)
                    //{                       
                        OracleDb.ExecuteNonQuery("UPDATE CONTROL_TOKEN_TROLLEY SET CN_LTK_T_UP='" + txtTrollyToken.Text + "'", Constr.constr);
                        UpDateCount++;
                    //}
                }
                if (cbTrollyGross.Checked)
                {
                    //OldValue = Convert.ToInt64(OracleDb.get_String("SELECT CN_LGW_T  FROM CONTROL_GROSS_TROLLEY", Constr.constr));
                    //NewValue = Convert.ToInt64(txtTrollyGross.Text);
                    //if (NewValue > OldValue)
                    //{                        
                        OracleDb.ExecuteNonQuery("UPDATE CONTROL_GROSS_TROLLEY SET CN_LGW_T='" + txtTrollyGross.Text + "'", Constr.constr);
                        UpDateCount++;
                    //}
                }
                if (cbTrollyMillpur.Checked)
                {
                    //OldValue = Convert.ToInt64(OracleDb.get_String("SELECT CN_LMP_T_UP  FROM CONTROL_MILL_TROLLEY", Constr.constr));
                    //NewValue = Convert.ToInt64(txtTrollyMillpur.Text);
                    //if (NewValue > OldValue)
                    //{                        
                        OracleDb.ExecuteNonQuery("UPDATE CONTROL_MILL_TROLLEY SET CN_LMP_T_UP='" + txtTrollyMillpur.Text + "'", Constr.constr);
                        UpDateCount++;
                   // }
                }

                if (cbTCToken.Checked)
                {
                    //OldValue = Convert.ToInt64(OracleDb.get_String("SELECT CN_LTK_TC_UP FROM CONTROL_TOKEN_TRACTORCART", Constr.constr));
                    //NewValue = Convert.ToInt64(txtTCToken.Text);
                    //if (NewValue > OldValue)
                    //{                        
                        OracleDb.ExecuteNonQuery("UPDATE CONTROL_TOKEN_TRACTORCART SET CN_LTK_TC_UP='" + txtTCToken.Text + "'", Constr.constr);
                        UpDateCount++;
                    //}
                }
                if (cbTCGross.Checked)
                {
                    //OldValue = Convert.ToInt64(OracleDb.get_String("SELECT CN_LGW_TC FROM CONTROL_GROSS_TRACTORCART", Constr.constr));
                    //NewValue = Convert.ToInt64(txtTCGross.Text);
                    //if (NewValue > OldValue)
                    //{                        
                        OracleDb.ExecuteNonQuery("UPDATE CONTROL_GROSS_TRACTORCART SET CN_LGW_TC='" + txtTCGross.Text + "'", Constr.constr);
                        UpDateCount++;
                    //}
                }
                if (cbTCMillpur.Checked)
                {
                    //OldValue = Convert.ToInt64(OracleDb.get_String("SELECT CN_LMP_TC_UP FROM CONTROL_MILL_TRACTORCART", Constr.constr));
                    //NewValue = Convert.ToInt64(txtTCMillpur.Text);
                    //if (NewValue > OldValue)
                    //{                        
                        OracleDb.ExecuteNonQuery("UPDATE CONTROL_MILL_TRACTORCART SET CN_LMP_TC_UP='" + txtTCMillpur.Text + "'", Constr.constr);
                        UpDateCount++;
                   // }
                }
                //sEQUENCE uPDATE

                if (cbLastCart.Checked)
                {                                          
                    OracleDb.ExecuteNonQuery("UPDATE SEASON SET CN_LTG_C='" + txtLastCart.Text + "'", Constr.constr);
                    UpDateCount++;               
                }
                if (cbLastTrolly.Checked)
                {
                    OracleDb.ExecuteNonQuery("UPDATE SEASON SET CN_LTG_T='" + txtLasttrolly.Text + "'", Constr.constr);
                    UpDateCount++;
                }
                if (cbLastTactorCart.Checked)
                {
                    OracleDb.ExecuteNonQuery("UPDATE SEASON SET CN_LTG_TC='" + txtLastTactorCart.Text + "'", Constr.constr);
                    UpDateCount++;
                }
                if (cbLastTruck.Checked)
                {
                    OracleDb.ExecuteNonQuery("UPDATE SEASON SET CN_LTG_TRUCK='" + txtLastTruck.Text + "'", Constr.constr);
                    UpDateCount++;
                }
                if (cbLastTralla.Checked)
                {
                    OracleDb.ExecuteNonQuery("UPDATE SEASON SET CN_LTG_TRALA='" + txtLastTralla.Text + "'", Constr.constr);
                    UpDateCount++;
                }
                #endregion
                if (UpDateCount > 0)
                {
                    MessageBox.Show("Updated");
                }
                else
                {
                    MessageBox.Show("PLEASE SELECT CHECKBOX WHICH YOU WANT TO UPDATE ");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //while (true)
            //{
            //    DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
            //    dtpSeasonStart.Value = CDate;
            //    //txtShift.Text = GWControl.GetShift(CDate).ToString();
            //    if (CDate.TimeOfDay >= GWControl.CheDateTime)
            //    {
            //        dtpSeasonStart.Value = CDate;
            //    }
            //    else
            //    {
            //        CDate = CDate.AddDays(-1);
            //        dtpSeasonStart.Value = CDate;
            //    }
            //    string TRTIME = dtpSeasonStart.Value.ToString("HHmm");
            //    System.Threading.Thread.Sleep(100 * 2);
            //    string SqlQuery = "insert into TESTDATA (CRUSHDATE,ACTUAL,CTIME)values('" + dtpSeasonStart.Value.ToString("dd-MMM-yyyy") + "',sysdate,'"+ TRTIME + "')";
            //    OracleDb.ExecuteNonQuery(SqlQuery, Constr.constr);
            //    if (CDate > new DateTime(2021, 12, 13, 6, 1, 0))
            //    {
            //        MessageBox.Show("ok");
            //        break;

            //    }
            //}
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            GWControl.SetData(0);
            this.Cursor = Cursors.WaitCursor;
            VibrantLib.Server.Command com = new VibrantLib.Server.Command();
            string OutException = "";
            if (com.CheckFtp(out OutException))
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show("FTP Server Connected");
            }
            else
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show("FAILED TO CONNECT "+ OutException);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void cbTruckToken_CheckedChanged(object sender, EventArgs e)
        {
            txtTruckToken.Enabled = cbTruckToken.Checked ? false : true;
        }

        private void cbTrallaToken_CheckedChanged(object sender, EventArgs e)
        {
            txtTrallaToken.Enabled = cbTrallaToken.Checked ? false : true;
        }

        private void cbTruckGatePass_CheckedChanged(object sender, EventArgs e)
        {
            txtTruckGatePass.Enabled = cbTruckGatePass.Checked ? false : true;
        }

        private void cbCartToken_CheckedChanged(object sender, EventArgs e)
        {
            txtCartToken.Enabled = cbCartToken.Checked ? false : true;
        }

        private void cbTrollyToken_CheckedChanged(object sender, EventArgs e)
        {
            txtTrollyToken.Enabled = cbTrollyToken.Checked ? false : true;
        }

        private void cbTCToken_CheckedChanged(object sender, EventArgs e)
        {
            txtTCToken.Enabled = cbTCToken.Checked ? false : true;
        }

        private void cbCartGross_CheckedChanged(object sender, EventArgs e)
        {
            txtCartGross.Enabled = cbCartGross.Checked ? false : true;
        }

        private void cbTrollyGross_CheckedChanged(object sender, EventArgs e)
        {
            txtTrollyGross.Enabled = cbTrollyGross.Checked ? false : true;
        }

        private void cbTCGross_CheckedChanged(object sender, EventArgs e)
        {
            txtTCGross.Enabled = cbTCGross.Checked ? false : true;
        }

        private void cbCartMillpur_CheckedChanged(object sender, EventArgs e)
        {
            txtCartMillpur.Enabled = cbCartMillpur.Checked ? false : true;
        }

        private void cbTrollyMillpur_CheckedChanged(object sender, EventArgs e)
        {
            txtTrollyMillpur.Enabled = cbTrollyMillpur.Checked ? false : true;
        }

        private void cbTCMillpur_CheckedChanged(object sender, EventArgs e)
        {
            txtTCMillpur.Enabled = cbTCMillpur.Checked ? false : true;
        }

        private void cbLastCart_CheckedChanged(object sender, EventArgs e)
        {
            txtLastCart.Enabled = cbLastCart.Checked ? false : true;
        }

        private void cbLastTrolly_CheckedChanged(object sender, EventArgs e)
        {
            txtLasttrolly.Enabled = cbLastTrolly.Checked ? false : true;
        }

        private void cbLastTactorCart_CheckedChanged(object sender, EventArgs e)
        {
            txtLastTactorCart.Enabled = cbLastTactorCart.Checked ? false : true;
        }

        private void cbLastTruck_CheckedChanged(object sender, EventArgs e)
        {
            txtLastTruck.Enabled = cbLastTruck.Checked ? false : true;
        }

        private void cbLastTralla_CheckedChanged(object sender, EventArgs e)
        {
            txtLastTralla.Enabled = cbLastTralla.Checked ? false : true;
        }
    }
}
