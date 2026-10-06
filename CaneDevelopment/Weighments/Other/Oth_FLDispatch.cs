using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Classes.Weighment;

namespace CaneDevelopment.Weighment.Other
{
    public partial class Oth_FLDispatch : SForm
    {

        #region Object Creation       
        OtherWeightment_BL objBL = new OtherWeightment_BL();
        #endregion

        #region Main Code
        private void GrossWeighment_Load(object sender, EventArgs e)
        {
            san_form1.start();
            txtTokenNo.Focus();
        }
        DataRow drdata = null;
        private void txtTokenNo_Leave(object sender, EventArgs e)
        {
            if (txtTokenNo.Text.Trim() == "")
            {
                AllReset();
                return;
            }
            drdata = null;
            drdata = objBL.getDataForWeight(txtTokenNo.Text.Trim());
            if (drdata == null)
            {
                MessageBox.Show("THIS TOKEN NOT FOUND");
                txtTokenNo.Text = "";
                txtTokenNo.Focus();
                AllReset();
                return;
            }
            AllReset();
            decimal _GROSS, _TARE;
            decimal.TryParse(drdata["OTH_GROSS"].ToString(), out _GROSS);
            decimal.TryParse(drdata["OTH_TARE"].ToString(), out _TARE);
            txtItemCode.Text = drdata["IT_CODE"].ToString().Trim();
            txtItemName.Text = drdata["IT_DESC"].ToString().Trim();
            txtTrans.Text = drdata["oth_trans"].ToString().Trim();
            txtTranspoter.Text = drdata["OTH_TRANSPORTER"].ToString().Trim();
            txtDriverName.Text = drdata["oth_driver"].ToString().Trim();
            txtDriverMobile.Text = drdata["OTH_DRIVERMOB"].ToString().Trim();
            txtGWeight.Text = _GROSS.ToString("0");
            txtTWeight.Text = _TARE.ToString("0");
            txtTruck.Text = drdata["oth_Truck"].ToString().Trim();
           // txtAddress.Text = drdata["OTH_ADD"].ToString().Trim();
            if (_GROSS > 0 && _TARE > 0)
            {
                MessageBox.Show("THIS TOKEN TRANSACTION ALREADY COMPLETED");
                txtTokenNo.Text = "";
                txtTokenNo.Focus();
                AllReset();
                return;
            }
            if (!objBL.CheckDipItem(drdata["IT_CODE"].ToString().Trim(),"5"))
            {
                MessageBox.Show("Invalid Item For FL Dispatch!");
                txtTokenNo.Text = "";
                txtTokenNo.Focus();
                AllReset();
                return;

            }
            if (drdata["OTH_WMNT_TYPE"].ToString() == "1")
            {
                cbWeightmentType.SelectedIndex = 0;
            }
            else
            {
                cbWeightmentType.SelectedIndex = 1;
            }
            int Inout = 1;
            if (drdata["OTH_WMNT_TYPE"].ToString().ToLower() == "1")
            {
                Inout = 1;
            }
            else
            {
                Inout = 2;
            }           
            //txtPartyCode.Text = drdata["OTH_SUPPLIER"].ToString().Trim();
            //txtPartyName.Text = objBL.getPartyName(txtPartyCode.Text.Trim(), Inout.ToString());
            int ISCANCEL;
            int.TryParse(drdata["OTH_CANCEL"].ToString(), out ISCANCEL);
            if (ISCANCEL > 0)
            {
                MessageBox.Show("THIS TOKEN ALREADEY CANCELED");
                txtTokenNo.Text = "";
                txtTokenNo.Focus();
                AllReset();
                return;
            }
        }

        private void txtTokenNo_TextChanged(object sender, EventArgs e)
        {
            AllReset();
        }

        #endregion

        #region SimpleEvent
        private bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtItemCode.Text == "")
            {
                errorProvider1.SetError(txtItemCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtItemName.Text == "")
            {
                errorProvider1.SetError(txtItemCode, "Enter Valid Center");
                isvalidate = false;
            }
            if (txtTokenNo.Text == "")
            {
                errorProvider1.SetError(txtTokenNo, "Cannot Be Blank");
                isvalidate = false;
            }            
            if (cbWeightmentType.Text == "")
            {
                errorProvider1.SetError(cbWeightmentType, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTrans.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTrans, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtTranspoter.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTrans, "Cannot Be Blank");
                isvalidate = false;
            }

            if (txtPartyCode.Text.Trim() == "")
            {
                errorProvider1.SetError(txtPartyCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtPartyName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtPartyCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtDriverName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtDriverName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtAddress.Text.Trim() == "")
            {
                errorProvider1.SetError(txtAddress, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtDriverMobile.Text.Trim().Length != 10)
            {
                errorProvider1.SetError(txtDriverMobile, "Mobile Should be 10 Digit");
                isvalidate = false;
            }          
            return isvalidate;
        }

        public void AllReset()
        {            
            txtDriverName.Text = "";
            txtDriverMobile.Text = "";
            txtItemCode.Text = "";
            txtItemName.Text = "";
            txtGWeight.Text = "";
            txtTranspoter.Text = "";
            txtTrans.Text = "";           
            txtTWeight.Text = "";
            txtTruck.Text = "";
            txtPartyCode.Text = "";
            txtPartyName.Text = "";
            txtAddress.Text = "";
            cbWeightmentType.SelectedIndex = -1;          
        }



        private void button1_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                if (MessageBox.Show("Do You Want To Proceed ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    Decimal _GROSS, _TARE;
                    Decimal.TryParse(txtGWeight.Text, out _GROSS);
                    Decimal.TryParse(txtTWeight.Text, out _TARE);                           
                    if(!objBL.CheckDipItem(txtItemCode.Text,"5"))
                    {
                        MessageBox.Show("Invalid Item For FL Dispatch!");
                        return;

                    }
                    if (_GROSS > 0 && _TARE > 0)
                    {
                        MessageBox.Show(" Transaction already Completed");
                        return;                      
                    }
                    UpdateLog ulog = new UpdateLog();
                    string Query1 = "select * from VIB_OTHER_CANE where OTH_NO=" + txtTokenNo.Text;
                    DataTable OldData = VibrantLib.Classes.oracle.OracleDb.get_Dataset(Query1, Constr.constr).Tables[0];
                    if (objBL.UpdateDispatch(txtTokenNo.Text.Trim(), txtAddress.Text.Trim(), txtPartyCode.Text, txtPartyName.Text, txtDriverName.Text.Trim(), txtDriverMobile.Text.Trim(), txtTrans.Text, txtTranspoter.Text))
                    {
                        Query1 = "select * from VIB_OTHER_CANE where OTH_NO=" + txtTokenNo.Text;
                        DataTable NewData = VibrantLib.Classes.oracle.OracleDb.get_Dataset(Query1, Constr.constr).Tables[0];
                        if (NewData != null)
                        {
                            ulog.UpdateLogData("0", OldData, NewData, "VIB_OTHER_CANE", "FLUpdate", Constr.currentuser, "OTH_NO");
                        }                    
                        MessageBox.Show("Successfully Updated");
                        AllReset();
                        txtTokenNo.Text = "";
                        txtTokenNo.Focus();
                    }

                }
            }
        }
        public Oth_FLDispatch(ToolStripMenuItem menuitem)
        {
            InitializeComponent();
        }
        #endregion

        #region  NotUsed
        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        private void txtTrans_TextChanged(object sender, EventArgs e)
        {
            txtTranspoter.Text = "";
        }

        private void txtPartyCode_TextChanged(object sender, EventArgs e)
        {
            txtPartyName.Text = "";
        }

        private void txtTrans_Leave(object sender, EventArgs e)
        {
            
            if (txtTrans.Text.Trim().Length > 0)
            {
                txtTranspoter.Text = objBL.getTransName(txtTrans.Text.Trim());
                if (txtTranspoter.Text.Trim().Length == 0)
                {
                    txtTrans.Text = "";
                }                
            }
        }

        private void txtPartyCode_Leave(object sender, EventArgs e)
        {           
            int Inout = 1;
            if (cbWeightmentType.SelectedItem.ToString().ToLower() == "outward")
            {
                Inout = 1;
            }
            else
            {
                Inout = 2;
            }
            if (txtPartyCode.Text.Trim().Length > 0)
            {
                txtPartyName.Text = objBL.getPartyName(txtPartyCode.Text.Trim(), Inout.ToString());
                // txtAddress.Text = objBL.getPartyAddress(txtPartyCode.Text.Trim(), Inout.ToString());
                if (txtPartyName.Text.Trim().Length == 0)
                {
                    txtPartyCode.Text = "";
                }              
            }
        }
        void txtTranspoterHelp()
        {
            DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT VD_CODE,VD_NAME FROM VIB_OTH_VENDOR where VD_TYPE=1 ORDER BY VD_CODE", Constr.constr);
            helpdialog hvr = new helpdialog(dtHelp, txtTrans, 1);
            hvr.ShowDialog();
        }

        private void txtTrans_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtTranspoterHelp();
            }
        }

        private void txtPartyCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtPartyHelp();
            }
        }

        private void txtTrans_DoubleClick(object sender, EventArgs e)
        {
            txtTranspoterHelp();
        }

        private void txtPartyCode_DoubleClick(object sender, EventArgs e)
        {
            txtPartyHelp();
        }
        void txtPartyHelp()
        {
            int Inout = 1;
            if (cbWeightmentType.SelectedItem.ToString().ToLower() == "outward")
            {
                Inout = 1;
            }
            else
            {
                Inout = 2;
            }
            if (Inout == 1)
            {
                DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT VD_CODE,VD_NAME FROM VIB_OTH_VENDOR WHERE VD_TYPE=3 ORDER BY VD_CODE", Constr.constr);
                helpdialog hvr = new helpdialog(dtHelp, txtPartyCode, 1);
                hvr.ShowDialog();
            }
            else
            {
                DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT VD_CODE,VD_NAME FROM VIB_OTH_VENDOR WHERE VD_TYPE=2 ORDER BY VD_CODE", Constr.constr);
                helpdialog hvr = new helpdialog(dtHelp, txtPartyCode, 1);
                hvr.ShowDialog();
                //return oracle.OracleDb.get_String("select vd_name from VIB_OTH_VENDOR where vd_code='" + partyCode + "' and VD_TYPE=2", Constr.constr);
            }
        }

        private void txtTokenNo_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.F1)
            {
                txtHelp();
            }
        }
        private void txtHelp()
        {
            DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table("Select OTH_NO,OTH_TRUCK,(cast(OTH_NO as varchar)+'_'+OTH_TRUCK)TranData,format(OTH_TOKENDATETIME,'dd/MM/yyyy')TokenDate,OTH_gross Gross,oth_tare Tare from VIB_OTHER_CANE where (oth_gross = 0 or oth_tare = 0) and (oth_gross>0 or oth_tare>0) and oth_cancel = 0 and OTH_ITEM in(Select IT_CODE from vib_other_item where IT_ISDISP=5) order by OTH_NO desc", Constr.constr);
            helpdialog hvr = new helpdialog(dtHelp, txtTokenNo, 2);
            hvr.ShowDialog();
        }

        private void txtTokenNo_DoubleClick(object sender, EventArgs e)
        {
            txtHelp();
        }
    }
}
