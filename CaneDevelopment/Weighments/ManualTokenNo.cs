using sql_san;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class ManualTokenNo : SForm
    {
        VibrantLib.Classes.ManualToken ObjManual = new VibrantLib.Classes.ManualToken();
        public ManualTokenNo()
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


        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        public bool ValidatePurchase()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtMode.Text == "")
            {
                errorProvider1.SetError(txtMode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtCateg.Text == "")
            {
                errorProvider1.SetError(txtCateg, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtPurFrom.Text == "")
            {
                errorProvider1.SetError(txtPurFrom, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtPurTo.Text == "")
            {
                errorProvider1.SetError(txtPurTo, "Cannot Be Blank");
                isvalidate = false;
            }
            return isvalidate;
        }

        public bool ValidateCentre()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtCntCode.Text == "")
            {
                errorProvider1.SetError(txtCntCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtCntName.Text == "")
            {
                errorProvider1.SetError(txtCntCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtCtnFrom.Text == "")
            {
                errorProvider1.SetError(txtCtnFrom, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtCntTo.Text == "")
            {
                errorProvider1.SetError(txtCntTo, "Cannot Be Blank");
                isvalidate = false;
            }
            return isvalidate;
        }

        void txtAppByHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select c_code,c_name from vib_centre order by c_code", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtCntCode, 1);
            hvr.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidatePurchase())
            {
                this.Cursor = Cursors.WaitCursor;
                int _Start, _End;
                int.TryParse(txtPurFrom.Text, out _Start);
                int.TryParse(txtPurTo.Text, out _End);
                if (!(_End > _Start))
                {
                    this.Cursor = Cursors.Default;
                    MessageBox.Show("Invalid Range");
                    return;
                }
                if (MessageBox.Show("Do You Want To Proceed ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    int ICount = 0;
                    while (_End >= _Start)
                    {
                        int Count = ObjManual.getCountPurchase(_Start.ToString());
                        if (Count == 0)
                        {
                            if (ObjManual.PurchaseInsert(_Start.ToString(), txtMode.Text, txtCateg.Text))
                            {
                                ICount++;
                            }
                        }
                        _Start++;
                    }
                    this.Cursor = Cursors.Default;
                    MessageBox.Show(ICount + " Record Inserted");
                }
            }
            else
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void txtCntCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtAppByHelp();
            }
        }

        private void txtCntCode_DoubleClick(object sender, EventArgs e)
        {
            txtAppByHelp();
        }

        private void txtCntCode_Leave(object sender, EventArgs e)
        {
            if (txtCntName.Text.Trim() == "" && txtCntCode.Text.Trim() != "")
            {
                MessageBox.Show("Centre Not Valid");
                txtCntCode.Text = "";
                txtCntCode.Focus();
            }

        }

        private void txtCntCode_TextChanged(object sender, EventArgs e)
        {
            txtCntName.Text = "";
            if (txtCntCode.Text.Length > 0)
            {
                txtCntName.Text = ObjManual.GetCentreName(txtCntCode.Text);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (ValidateCentre())
            {
                this.Cursor = Cursors.WaitCursor;
                int _Start, _End;
                int.TryParse(txtCtnFrom.Text, out _Start);
                int.TryParse(txtCntTo.Text, out _End);
                if (!(_End > _Start))
                {
                    this.Cursor = Cursors.Default;
                    MessageBox.Show("Invalid Range");
                    return;
                }
                if (MessageBox.Show("Do You Want To Proceed ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    int ICount = 0;
                    while (_End >= _Start)
                    {
                        int Count = ObjManual.getCountReceipt(_Start.ToString());
                        if (Count == 0)
                        {
                            if (ObjManual.ReceiptInsert(_Start.ToString(), txtCntCode.Text))
                            {
                                ICount++;
                            }
                        }
                        _Start++;
                    }
                    this.Cursor = Cursors.Default;
                    MessageBox.Show(ICount + " Record Inserted");
                }
                else
                {
                    this.Cursor = Cursors.Default;
                }
            }
        }
    }
}
