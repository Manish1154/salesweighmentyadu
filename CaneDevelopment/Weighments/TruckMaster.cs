using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib;

namespace CaneDevelopment.Master
{
    public partial class TruckMaster : Form
    {
        VibrantLib.Classes.Truck objTruck = new VibrantLib.Classes.Truck();
        public TruckMaster()
        {
            InitializeComponent();
        }
        public string TruckNo { get; set; }
        public TruckMaster(string id)
        {
            InitializeComponent();
            TruckNo = id;
        }
        private bool CheckForm()
        {
            errorProvider1.Clear();
            bool isvalid = true;
            if (txtTruckNo.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtTruckNo, "Please Enter Truck Number");
            }

            if (txtTransCode.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtTransCode, "Please Enter Transporter Code");
            }
            if (txtTransName.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtTransCode, "Please Enter Valid Transporter Code");
            }
            if (txtMinweight.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtMinweight, "Please Enter Value");
            }
            if (txtMaxWeight.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtMaxWeight, "Please Enter Value");
            }
            if (txtMinTare.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtMinTare, "Please Enter Value");
            }
            return isvalid;

        }
        private void TruckMaster_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();
                
                userActions1.HideSaveButton(userActions1.WillShowSaveButton(), button1);
                if (TruckNo != null)
                {
                    //tr_no,tr_lock,tr_minwt,tr_number
                    DataRow dr = objTruck.get_single_record(TruckNo);
                    txtToken.Text = dr["tr_TokenCode"].ToString().Trim();
                    txtTruckNo.Text = dr["tr_no"].ToString().Trim();
                    txtTransCode.Text = dr["tr_number"].ToString().Trim();
                    txtMaxWeight.Text = dr["tr_maxgross"].ToString().Trim();
                    txtMinTare.Text = dr["tr_mintr"].ToString().Trim();
                    string data = dr["tr_lock"].ToString().Trim();
                    if (data == "True")
                        chkIslock.Checked = true;
                    else
                        chkIslock.Checked = false;
                    txtMinweight.Text = dr["tr_minwt"].ToString().Trim();
                    txtTruckNo.Enabled = false;
                }
            }
            catch (Exception ex) { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (CheckForm())
                {
                    int islock = 0;
                    if (chkIslock.Checked == true)
                        islock = 1;
                    objTruck.start(txtTruckNo.Text.Trim(), islock.ToString(), txtMinweight.Text.Trim(), txtMaxWeight.Text.Trim(), txtMinTare.Text.Trim(), txtTransCode.Text.Trim(), txtToken.Text);
                    if (TruckNo == null && userActions1.IsSaveAllowed())
                    {
                        if (objTruck.insert())
                        {
                            MessageBox.Show("Data Inserted Successfully");
                            new sql_san.DoBlank(this);
                            txtTruckNo.Focus();
                        }
                        else
                        {
                            MessageBox.Show("Data Not Inserted");
                        }
                    }
                    else if (userActions1.IsUpdateAllowed())
                    {
                        string checkSatus = objTruck.CheckTruckNoInTokenOrGross(txtTruckNo.Text.Trim());
                        if (checkSatus != "")
                        {
                            MessageBox.Show(checkSatus);
                            return;
                        }
                        if (objTruck.update())
                        {
                            MessageBox.Show("Data Updated Successfully");
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Data Not Updated");
                        }
                    }
                }
            }
            catch (Exception ex) { }
        }
        private void Reset()
        {
            txtTruckNo.Text = "";
            txtTransCode.Text = "";
            txtTransName.Text = "";
            chkIslock.Checked = false;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                objTruck.start(TruckNo);
                if (MessageBox.Show("Do You Want To Delete Data ?", "Delete Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    string checkSatus = objTruck.CheckTruckNoInTokenOrGross(txtTruckNo.Text.Trim());
                    if (checkSatus != "")
                    {
                        MessageBox.Show(checkSatus);
                        return;
                    }
                    if (objTruck.Delete())
                    {
                        MessageBox.Show("Data Deleted");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Data Not Deleted");
                    }
                }
            }
            catch (Exception ex)
            {
                

            }
        }

        private void txtTransCode_TextChanged(object sender, EventArgs e)
        {
            txtTransName.Text = "";
            if (txtTransCode.Text.Trim().Length > 0)
            {
                txtTransName.Text = objTruck.getTransportName(txtTransCode.Text.Trim());
            }
        }

        private void txtTruckNo_Leave(object sender, EventArgs e)
        {

            try
            {
                if (txtTruckNo.Text.Trim().Length > 0)
                {
                    string str;
                    str = objTruck.GetTruckNo(txtTruckNo.Text);
                    if (txtTruckNo.Text == str)
                    {
                        if (MessageBox.Show("This Truck No. Already Exists") == DialogResult.OK)
                        {
                            txtTruckNo.Text = "";
                        }
                        txtTruckNo.Focus();
                    }

                }
            }
            catch (Exception ex) { }
        }

        private void TruckMaster_FormClosed(object sender, FormClosedEventArgs e)
        {

        }
    }
}
