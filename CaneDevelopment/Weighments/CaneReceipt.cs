using sql_san;
using System;
using System.Windows.Forms;
using VibrantLib;
using VibrantLib.Classes;

namespace CaneDevelopment.Activities
{
    public partial class CaneReceipt : SForm
    {
        ReceiptStationary objrs = new ReceiptStationary();
        public CaneReceipt()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            txtCeterCode.Text = "";
            txtEarlyPurchyFrom.Text = "";
            txtEarlyPurchyTill.Text = "";
            txtGenralPurchyFrom.Text = "";
            txtGenralPurchyTill.Text = "";
            txtRejectedPurchyFrom.Text = "";
            txtRejectedPurchyTill.Text = "";
            txtCeterCode.Focus();
        }
        private bool CheckForm()
        {
            errorProvider1.Clear();
            bool isvalid = true;
            if (txtCeterCode.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtCeterCode, "Please Enter Center Code");

            }

            if (txtCenterName.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtCeterCode, "Please Enter Valid Center Code");
            }
            return isvalid;
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtCeterCode_TextChanged(object sender, EventArgs e)
        {
            txtCenterName.Text = "";
            txtEarlyPurchyFrom.Text = "";
            txtEarlyPurchyTill.Text = "";
            txtGenralPurchyFrom.Text = "";
            txtGenralPurchyTill.Text = "";
            txtRejectedPurchyFrom.Text = "";
            txtRejectedPurchyTill.Text = "";
            if (txtCeterCode.Text.Trim().Length > 0)
            {
                txtCenterName.Text = objrs.getCenterName(txtCeterCode.Text.Trim());
            }
        }
        private void CaneReceipt_Load(object sender, EventArgs e)
        {
            san_form1.start();
            
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try{
                if (CheckForm())
            {
                Cursor.Current = Cursors.WaitCursor;
                int ef, et;
                int.TryParse(txtEarlyPurchyFrom.Text.Trim(), out ef);
                int.TryParse(txtEarlyPurchyTill.Text.Trim(), out et);
                int gf, gt;
                int.TryParse(txtGenralPurchyFrom.Text.Trim(), out gf);
                int.TryParse(txtGenralPurchyTill.Text.Trim(), out gt);
                int rf, rt;
                int.TryParse(txtRejectedPurchyFrom.Text.Trim(), out rf);
                int.TryParse(txtRejectedPurchyTill.Text.Trim(), out rt);
                string Count;
                string BorderCode = "0";
                if(chkBorderCode.Checked)
                {
                    BorderCode = "1";
                }
                objrs.saveReceipt(txtCeterCode.Text.Trim(), ef.ToString(), et.ToString(), gf.ToString(), gt.ToString(), rf.ToString(), rt.ToString(),BorderCode, out Count);
                Cursor.Current = Cursors.Default;
                MessageBox.Show( "No of records="+Count);
                new sql_san.DoBlank(this);
                txtCeterCode.Focus();
            }
            }
            catch (Exception ex) { }

        }
    
        private void txtEarlyPurchyFrom_Leave(object sender, EventArgs e)
        {
            txtEarlyPurchyTill.Text = "";
            int ef;
            int.TryParse(txtEarlyPurchyFrom.Text.Trim(), out ef);
           try{
               if (ef < 1)
            {
                txtEarlyPurchyFrom.Text = "";
                txtEarlyPurchyTill.Text = "";
            }
            else
            {
                int gf, gt;
                int.TryParse(txtGenralPurchyFrom.Text.Trim(), out gf);
                int.TryParse(txtGenralPurchyTill.Text.Trim(), out gt);
                int rf, rt;
                int.TryParse(txtRejectedPurchyFrom.Text.Trim(), out rf);
                int.TryParse(txtRejectedPurchyTill.Text.Trim(), out rt);
                if (checkInRange(gf, gt, ef))
                {
                    MessageBox.Show("Please Enter Valid Value");
                    txtEarlyPurchyFrom.Text = "";
                    txtEarlyPurchyFrom.Focus();
                }
                else if (checkInRange(rf, rt, ef))
                {
                    MessageBox.Show("Please Enter Valid Value");
                    txtEarlyPurchyFrom.Text = "";
                    txtEarlyPurchyFrom.Focus();
                }
            }
           }
           catch (Exception ex) { }

        }
        private void txtEarlyPurchyTill_Leave(object sender, EventArgs e)
        {
            int fv, tv;
            int.TryParse(txtEarlyPurchyFrom.Text, out fv);
            int.TryParse(txtEarlyPurchyTill.Text, out tv);
           try{
               if (tv < 1)
            {
                txtEarlyPurchyFrom.Text = "";
                txtEarlyPurchyTill.Text="";
                
            }
            else if (tv < fv)
            {
                MessageBox.Show("Please Enter Early Purchy Till Value Should be Greater Than or equal to Early Purchy From Value");
                txtEarlyPurchyTill.Text = "";
                txtEarlyPurchyTill.Focus();
            }
            else
            {               
                int et;
                int.TryParse(txtEarlyPurchyTill.Text.Trim(), out et);
                int gf, gt;
                int.TryParse(txtGenralPurchyFrom.Text.Trim(), out gf);
                int.TryParse(txtGenralPurchyTill.Text.Trim(), out gt);
                int rf, rt;
                int.TryParse(txtRejectedPurchyFrom.Text.Trim(), out rf);
                int.TryParse(txtRejectedPurchyTill.Text.Trim(), out rt);
                if (checkInRange(gf, gt, et))
                {
                    MessageBox.Show("Please Enter Valid Value");
                    txtEarlyPurchyTill.Text = "";
                    txtEarlyPurchyTill.Focus();
                }
                else if (checkInRange(rf, rt, et))
                {
                    MessageBox.Show("Please Enter Valid Value");
                    txtEarlyPurchyTill.Text = "";
                    txtEarlyPurchyTill.Focus();
                }
                else if (CheckRangeInDB(fv,tv))
                {
                    MessageBox.Show("This Range Value already exist in db");
                    txtEarlyPurchyTill.Text = "";
                    txtEarlyPurchyTill.Focus();
                }
            }

           }
           catch (Exception ex) { }

        }

        private bool CheckRangeInDB(int fv, int tv)
        {
            bool isCheck = false;
          int count= Convert.ToInt32(objrs.CheckPurchyNo(fv.ToString(),tv.ToString()));
          if (count > 0)
          {
              isCheck = true;
          }
          return isCheck;
        }              
        private bool checkInRange(int fv,int tv,int data)
        {
            bool isCheck = false;                                 
            if (data >= fv && data <= tv)
            {
                isCheck = true;
            }
            return isCheck;
        }
        private void txtGenralPurchyFrom_Leave(object sender, EventArgs e)
        {
            txtGenralPurchyTill.Text = "";
            int gf;
         try{
               int.TryParse(txtGenralPurchyFrom.Text.Trim(), out gf);
            if (gf < 1)
            {
                txtGenralPurchyTill.Text = "";
                txtGenralPurchyFrom.Text = "";
            }
            else
            {
                int ef, et;
                int.TryParse(txtEarlyPurchyFrom.Text.Trim(), out ef);
                int.TryParse(txtEarlyPurchyTill.Text.Trim(), out et);
                int rf, rt;
                int.TryParse(txtRejectedPurchyFrom.Text.Trim(), out rf);
                int.TryParse(txtRejectedPurchyTill.Text.Trim(), out rt);
                if (checkInRange(ef, et, gf))
                {
                    MessageBox.Show("Please Enter Valid Value");
                    txtGenralPurchyFrom.Text = "";
                    txtGenralPurchyFrom.Focus();
                }
                else if (checkInRange(rf, rt, gf))
                {
                    MessageBox.Show("Please Enter Valid Value");
                    txtGenralPurchyFrom.Text = "";
                    txtGenralPurchyFrom.Focus();
                }
            }
           }
           catch (Exception ex) {  }

        }
        private void txtGenralPurchyTill_Leave(object sender, EventArgs e)
        {
            int fv, tv;
            int.TryParse(txtGenralPurchyFrom.Text, out fv);
            int.TryParse(txtGenralPurchyTill.Text, out tv);
           try{
               if (tv < 1)
            {
                txtGenralPurchyFrom.Text = "";
                txtGenralPurchyTill.Text = "";

            }
            else if (tv < fv)
            {
                MessageBox.Show("Please Enter Valid Value");
                txtGenralPurchyTill.Text = "";
                txtGenralPurchyTill.Focus();
            }
            else
            {
                int gt;
                int.TryParse(txtGenralPurchyTill.Text.Trim(), out gt);

                int ef, et;
                int.TryParse(txtEarlyPurchyFrom.Text.Trim(), out ef);
                int.TryParse(txtEarlyPurchyTill.Text.Trim(), out et);
                int rf, rt;
                int.TryParse(txtRejectedPurchyFrom.Text.Trim(), out rf);
                int.TryParse(txtRejectedPurchyTill.Text.Trim(), out rt);
                if (checkInRange(ef, et, gt))
                {
                    MessageBox.Show("Please Enter Valid Value");
                    txtGenralPurchyTill.Text = "";
                    txtGenralPurchyTill.Focus();
                }
                else if (checkInRange(rf, rt, gt))
                {
                    MessageBox.Show("Please Enter Valid Value");
                    txtGenralPurchyTill.Text = "";
                    txtGenralPurchyTill.Focus();
                }
                else if (CheckRangeInDB(fv, tv))
                {
                    MessageBox.Show("This Range Value already exist in db");
                    txtGenralPurchyTill.Text = "";
                    txtGenralPurchyTill.Focus();
                }
            }
           }
           catch (Exception ex) { }

        }
        private void txtRejectedPurchyFrom_Leave(object sender, EventArgs e)
        {
            txtRejectedPurchyTill.Text = "";
            int rf;
            int.TryParse(txtRejectedPurchyFrom.Text.Trim(), out rf);
           try{
               if (rf < 1)
            {
                txtRejectedPurchyTill.Text = "";
                txtRejectedPurchyFrom.Text = "";
            }
            else
            {
                int ef, et;
                int.TryParse(txtEarlyPurchyFrom.Text.Trim(), out ef);
                int.TryParse(txtEarlyPurchyTill.Text.Trim(), out et);
                int gf, gt;
                int.TryParse(txtGenralPurchyFrom.Text.Trim(), out gf);
                int.TryParse(txtGenralPurchyTill.Text.Trim(), out gt);
                if (checkInRange(ef, et, rf))
                {
                    MessageBox.Show("Please Enter Valid Value");
                    txtRejectedPurchyFrom.Text = "";
                    txtRejectedPurchyFrom.Focus();
                }
                else if (checkInRange(gf, gt, rf))
                {
                    MessageBox.Show("Please Enter Valid Value");
                    txtRejectedPurchyFrom.Text = "";
                    txtRejectedPurchyFrom.Focus();
                }
            }
           }
           catch (Exception ex) {}

        }
        private void txtRejectedPurchyTill_Leave(object sender, EventArgs e)
        {
            int fv, tv;
            int.TryParse(txtRejectedPurchyFrom.Text, out fv);
            int.TryParse(txtRejectedPurchyTill.Text, out tv);
          try{
              if (tv < 1)
            {
                txtRejectedPurchyFrom.Text = "";
                txtRejectedPurchyTill.Text = "";

            }
            else if (tv < fv)
            {
                MessageBox.Show("Please Enter Valid Value");
                txtRejectedPurchyTill.Text = "";
                txtRejectedPurchyTill.Focus();
            }
            else
            {
                int rt;
                int.TryParse(txtRejectedPurchyTill.Text.Trim(), out rt);

                int ef, et;
                int.TryParse(txtEarlyPurchyFrom.Text.Trim(), out ef);
                int.TryParse(txtEarlyPurchyTill.Text.Trim(), out et);
                int gf, gt;
                int.TryParse(txtGenralPurchyFrom.Text.Trim(), out gf);
                int.TryParse(txtGenralPurchyTill.Text.Trim(), out gt);
                if (checkInRange(ef, et, rt))
                {
                    MessageBox.Show("Please Enter Valid Value");
                    txtRejectedPurchyTill.Text = "";
                    txtRejectedPurchyTill.Focus();
                }
                else if (checkInRange(gf, gt, rt))
                {
                    MessageBox.Show("Please Enter Valid Value");
                    txtRejectedPurchyTill.Text = "";
                    txtRejectedPurchyTill.Focus();
                }
                else if (CheckRangeInDB(fv, tv))
                {
                    MessageBox.Show("This Range Value already exist in db");
                    txtGenralPurchyTill.Text = "";
                    txtGenralPurchyTill.Focus();
                }
            }
          }
          catch (Exception ex) {  }

        }
        private void txtEarlyPurchyTill_TextChanged(object sender, EventArgs e)
        {
            if (txtEarlyPurchyFrom.Text.Length < 1)
            {             
                txtEarlyPurchyFrom.Focus();
            }
        }
        private void txtGenralPurchyTill_TextChanged(object sender, EventArgs e)
        {
            if (txtGenralPurchyFrom.Text.Length < 1)
            {
               
                txtGenralPurchyFrom.Focus();
            }
        }
        private void txtRejectedPurchyTill_TextChanged(object sender, EventArgs e)
        {
            if (txtRejectedPurchyFrom.Text.Length < 1)
            {
               
                txtRejectedPurchyFrom.Focus();
            }
        }

        private void CaneReceipt_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }
    }
}
