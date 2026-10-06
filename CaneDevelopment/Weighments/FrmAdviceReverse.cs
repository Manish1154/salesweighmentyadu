
using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CaneDevelopment.Weighments
{
    public partial class FrmAdviceReverse : SForm
    {
        public FrmAdviceReverse()
        {
            InitializeComponent();
        }
        VibrantLib.Classes.Weighment.Payment pay = new VibrantLib.Classes.Weighment.Payment();
        VibrantLib.Classes.Loan loan = new VibrantLib.Classes.Loan();
        VibrantLib.Classes.Activity.LoanRecover loRec = new VibrantLib.Classes.Activity.LoanRecover();
        class bank_wise_filter
        {
            public int bankcode;
            public string bankname;
            public int growercode;
            public int Villcode;
            public int growercount;
            public int purchycount;
            public double pweightsum;
            public double pamountsum;
            public double loansum;
            public string date;
            public int soccode;
            public string socname;
            public string heading;
            public double paidamount;
            public double roundedamount;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmPaymentReports_Load(object sender, EventArgs e)
        {
            san_form1.start();
            cmbAccountHNonH.SelectedIndex = 0;
        }

        class Reverse
        {
            public string MillPurNo;
            public int ID;
        }
 
        private void savebtn1_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt;
                Cursor.Current = Cursors.WaitCursor;
                //StringBuilder strb = new StringBuilder();
                //strb.Append("Select isnull(ld_purno,0) ld_purno,LD_TYPE,LD_AMOUNT,LD_PSHEET,LD_VILL,LD_GROW,ld_loan,LD_ID,P_MPUR_NO,P_SHEET,ID  from Loan_Ded Right join PAYMENT  on P_SHEET=LD_PSHEET and P_MPUR_NO=ld_purno  where  P_Soc_CD between " + txtSocietyFrom.Text.Trim() + " and " + txtSocietyTo.Text.Trim() + " and P_Centre between " + txtCenterFrom.Text.Trim() + " and " + txtCenterTo.Text.Trim() + " and P_VILL_CD between " + txtVillageFrom.Text.Trim() + " and  " + txtVillageTo.Text.Trim() + " and P_GRO_CD  between " + txtGrowerFrom.Text.Trim() + " and " + txtGrowerTo.Text.Trim() + " and P_SHEET between " + txtPayFrom.Text.Trim() + " and " + txtPayTo.Text.Trim() + " and P_BANK_CD between " + txtBankFrom.Text.Trim() + " and " + txtBankTO.Text.Trim() + " and P_DATE_FR = '" + dtoFromDate.Value.Year + "/" + dtoFromDate.Value.ToString("MM") + "/" + dtoFromDate.Value.ToString("dd") + "' and P_DATE_TO='" + dtpTillDate.Value.Year + "/" + dtpTillDate.Value.ToString("MM") + "/" + dtpTillDate.Value.ToString("dd") + "' ");
                //if (cmbAccountHNonH.Text.Trim().ToUpper() == "Account Holder")
                //{
                //    strb.Append(" and  P_BANK_CD!='0'");
                //}
                //else if (cmbAccountHNonH.Text.Trim().ToUpper() == "Non Account Holder")
                //{
                //    strb.Append(" and  P_BANK_CD='0'");
                //}
                //strb.Append(" group by ld_purno,LD_TYPE,LD_AMOUNT,LD_PSHEET,LD_VILL,LD_GROW,ld_loan,LD_ID,P_MPUR_NO,P_SHEET,ID ");
                //strb.Append(" order by ld_purno desc ");

                dt = pay.GetAdviceReverse(txtSocietyFrom.Text.Trim(),txtSocietyTo.Text.Trim(),txtCenterFrom.Text.Trim(),txtCenterTo.Text.Trim(),txtVillageFrom.Text.Trim(),txtVillageTo.Text.Trim(),txtGrowerFrom.Text.Trim(),txtGrowerTo.Text.Trim(),txtPayFrom.Text.Trim(),txtPayTo.Text.Trim(),txtBankFrom.Text.Trim(),txtBankTO.Text.Trim(),dtoFromDate.Value.ToString("MM/dd/yyyy"),dtpTillDate.Value.ToString("MM/dd/yyyy"),cmbAccountHNonH.Text.Trim()); //new DataWork().getdataset(strb.ToString()).Tables[0];
                if(dt.Rows.Count>0)
                {
                    //List<Reverse> RecList = new List<Reverse>();
                    //Reverse rec = new Reverse();
                    for (int a = 0; a < dt.Rows.Count;a++ )
                    {
                        
                        if (dt.Rows[a]["ld_purno"].ToString() == "0")
                        {
                            break;
                        }
                        if (loan.UPDateLoanReverse(dt.Rows[a]["LD_AMOUNT"].ToString(), dt.Rows[a]["ld_loan"].ToString()))
                        {
                            if (loRec.DeleteLoanDedID(dt.Rows[a]["LD_ID"].ToString()))
                            {
                                //if (RecList.Where(gr => gr.MillPurNo == dt.Rows[a]["ld_purno"].ToString()).ToList().Count > 0)
                                //{
                                    
                                //}
                                //else
                                //{
                                //    rec.MillPurNo = dt.Rows[a]["ld_purno"].ToString();
                                //    RecList.Add(rec);
                                //}
                            }
                        }
                    }
                    for (int b = 0; b < dt.Rows.Count; b++)
                    {
                        string Id = dt.Rows[b]["ID"].ToString();
                        if (pay.DeletePaymetID(dt.Rows[b]["P_MPUR_NO"].ToString(),Id))
                        {
                            if (dt.Rows.Count - 1 == b)
                            {
                                MessageBox.Show("Payment Reverse Done");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void txtSocietyFrom_Leave(object sender, EventArgs e)
        {
            int a = 0;
            int.TryParse(txtSocietyFrom.Text.Trim(), out a);
            if (a > 0)
                txtSocietyTo.Text = txtSocietyFrom.Text;

            if (txtSocietyFrom.Text.Trim().Length == 0)
                txtSocietyFrom.Text = "0";
        }

        private void txtSocietyTo_Leave(object sender, EventArgs e)
        {
            if (txtSocietyTo.Text.Trim().Length == 0)
                txtSocietyTo.Text = "99";
        }

        private void txtCenterFrom_Leave(object sender, EventArgs e)
        {
            int a = 0;
            int.TryParse(txtCenterFrom.Text.Trim(), out a);
            if (a > 0)
                txtCenterTo.Text = txtCenterFrom.Text;

            if (txtCenterFrom.Text.Trim().Length == 0)
                txtCenterFrom.Text = "0";
        }

        private void txtCenterTo_Leave(object sender, EventArgs e)
        {
            if (txtCenterTo.Text.Trim().Length == 0)
                txtCenterTo.Text = "9999";
        }

        private void txtVillageFrom_Leave(object sender, EventArgs e)
        {
            int a = 0;
            int.TryParse(txtVillageFrom.Text.Trim(), out a);
            if (a > 0)
                txtVillageTo.Text = txtVillageFrom.Text;

            if (txtVillageFrom.Text.Trim().Length == 0)
                txtVillageFrom.Text = "0";
        }

        private void txtVillageTo_Leave(object sender, EventArgs e)
        {
            if (txtVillageTo.Text.Trim().Length == 0)
                txtVillageTo.Text = "999999";
        }

        private void txtGrowerFrom_Leave(object sender, EventArgs e)
        {
            int a = 0;
            int.TryParse(txtGrowerFrom.Text.Trim(), out a);
            if (a > 0)
                txtGrowerTo.Text = txtGrowerFrom.Text;

            if (txtGrowerFrom.Text.Trim().Length == 0)
                txtGrowerFrom.Text = "0";
        }

        private void txtGrowerTo_Leave(object sender, EventArgs e)
        {
            if (txtGrowerTo.Text.Trim().Length == 0)
                txtGrowerTo.Text = "999999";
        }

        private void txtPayFrom_Leave(object sender, EventArgs e)
        {
            int a = 0;
            int.TryParse(txtPayFrom.Text.Trim(), out a);
            if (a > 0)
                txtPayTo.Text = txtPayFrom.Text;

            if (txtPayFrom.Text.Trim().Length == 0)
                txtPayFrom.Text = "0";
        }

        private void txtPayTo_Leave(object sender, EventArgs e)
        {
            if (txtPayTo.Text.Trim().Length == 0)
                txtPayTo.Text = "999999";
        }

        private void txtBankFrom_Leave(object sender, EventArgs e)
        {
            int a = 0;
            int.TryParse(txtBankFrom.Text.Trim(), out a);
            if (a > 0)
                txtBankTO.Text = txtBankFrom.Text;

            if (txtBankFrom.Text.Trim().Length == 0)
                txtBankFrom.Text = "0";
        }

        private void txtBankTO_Leave(object sender, EventArgs e)
        {
            if (txtBankTO.Text.Trim().Length == 0)
                txtBankTO.Text = "999999";
        }
    }
}
