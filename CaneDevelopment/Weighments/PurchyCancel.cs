using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib;
using VibrantLib.Classes;

namespace CaneDevelopment.Activities
{
    public partial class PurchyCancel : SForm
    {
        VibrantLib.Classes.Activity.CancelPurchy objCancelPurchy = new VibrantLib.Classes.Activity.CancelPurchy();
        public PurchyCancel()
        {
            InitializeComponent();
        }

        private void PurchyCancel_Load(object sender, EventArgs e)
        {
            san_form1.start();
            
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPurchyNo_Leave(object sender, EventArgs e)
        {
           try{ Reset();
            if (txtPurchyNo.Text.Trim().Length > 0)
            {
                DataRow dr = objCancelPurchy.getPurchyData(txtPurchyNo.Text.Trim());
                if (dr != null)
                {                    
                    txtSocietyCode.Text = dr["SO_CODE"].ToString();
                    txtSocietyName.Text = dr["SO_NAME"].ToString();
                    txtVillageCode.Text = dr["v_code"].ToString();
                    txtVillageName.Text = dr["v_name"].ToString();
                    txtGrowerCode.Text = dr["g_code"].ToString();
                    txtGrowerName.Text = dr["g_name"].ToString();
                    txtFatherName.Text = dr["g_father"].ToString();
                    txtModeCode.Text = dr["md_code"].ToString();
                    txtModeName.Text = dr["md_name"].ToString();
                    txtFtn.Text = dr["IS_FTN"].ToString();
                    txtCol.Text = dr["IS_COL"].ToString();
                    mtbBringingDate.Text = dr["BringingDt"].ToString();
                    DateTime dt = Constr.getDateTime();
                    String Day = (dt.Day.ToString().Length == 1 ? "0" + dt.Day.ToString() : dt.Day.ToString());
                    String Month = (dt.Month.ToString().Length == 1 ? "0" + dt.Month.ToString() : dt.Month.ToString());
                    String Year = dt.Year.ToString();
                    mtbCancelDate.Text = Day + "/" + Month + "/" + Year;
                    rblCancel.Checked = true;
                }
                else
                {
                    MessageBox.Show("Data Not Found");
                    txtPurchyNo.Text = "";
                    txtPurchyNo.Focus();
                }
            }
           }
           catch (Exception ex) {  }

        }

        private void Reset()
        {
            txtSocietyCode.Text = "";
            txtSocietyName.Text = "";
            txtVillageCode.Text = "";
            txtVillageName.Text = "";
            txtGrowerCode.Text = "";
            txtGrowerName.Text = "";
            txtFatherName.Text = "";
            txtModeCode.Text = "";
            txtModeName.Text = "";
            txtFtn.Text = "";
            txtCol.Text = "";
            mtbBringingDate.Text = "";
            mtbCancelDate.Text = "";
            rblCancel.Checked = false;
            rblJamaJari.Checked = false;


        }

        private void txtPurchyNo_TextChanged(object sender, EventArgs e)
        {
            Reset();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            
         try{
             if (txtPurchyNo.Text.Trim().Length > 0 && txtVillageCode.Text.Trim().Length > 0)
            {
                DataRow dr = objCancelPurchy.getPurchyData(txtPurchyNo.Text.Trim());
                if (dr != null)
                {
                    if (MessageBox.Show("Do You Want To Proceed ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        String Data="";
                        if (rblCancel.Checked)
                        {
                            Data = objCancelPurchy.CencelPurchy(txtPurchyNo.Text.Trim());
                        }
                        else
                        {
                           // Data = objCancelPurchy.JamaJari(txtPurchyNo.Text.Trim());
                        }
                        if (Data == "1")
                        {
                            MessageBox.Show("Done");
                            txtPurchyNo.Text = "";
                            txtPurchyNo.Focus();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Purchy Not Found");
                    txtPurchyNo.Text = "";
                    txtPurchyNo.Focus();
                }
            }
            else
            {
                if (txtPurchyNo.Text.Trim().Length == 0)
                {
                    MessageBox.Show("Please Enter Purchy No.");
                }
                else
                {
                    MessageBox.Show("Please Enter Valid Purchy No.");
                }
                txtPurchyNo.Text = "";
                txtPurchyNo.Focus();
            }
         }
         catch (Exception ex) {  }

        }

        private void PurchyCancel_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

       
    }
}
