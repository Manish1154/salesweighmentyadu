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
    public partial class Transporter : Form
    {
        VibrantLib.Classes.Transporter objTransporter = new VibrantLib.Classes.Transporter();
        public Transporter()
        {
            InitializeComponent();
        }
        public string code { get; set; }
        public Transporter(string id)
        {
            InitializeComponent();
            code = id;
        }

        private void Transporter_Load(object sender, EventArgs e)
        {
            
           try{
               san_form1.start();
            
            userActions1.HideSaveButton(userActions1.WillShowSaveButton(), btnSave);
            cmbTagUntag.SelectedIndex = 0;
            if (code != null)
            {               
                DataRow dr = objTransporter.get_single_record(code);
                txtName.Text = dr["TR_NAME"].ToString().Trim();
                txtDescription.Text = dr["TR_DESCRIPTION"].ToString().Trim();
                txthname.Text = dr["TR_HINDINAME"].ToString().Trim();
                txtFather.Text = dr["TR_FATHER"].ToString().Trim();
                txtPhone.Text = dr["TR_Phone"].ToString().Trim();              
                txtCode.Text = code;
                txtCode.Enabled = false;
            }
           }
           catch (Exception ex) { }
        }
        private bool CheckForm()
        {
            errorProvider1.Clear();
            bool isvalid = true;
            if (txtCode.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtCode, "Please Enter Code");

            }

            if (txtName.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtName, "Please Enter Name");
            }

            return isvalid;

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

           try{
                if (CheckForm())
            {
                
                if (code == null && userActions1.IsSaveAllowed())
                {
                    objTransporter.start(txtCode.Text.Trim(), txtName.Text.Trim(), txthname.Text.Trim(), txtDescription.Text.Trim(), txtFather.Text.Trim(), txtPhone.Text.Trim(), false);
                    if (objTransporter.insert())
                    {
                        MessageBox.Show("Data Inserted Successfully");
                        new sql_san.DoBlank(this);
                        txtCode.Focus();
                    }
                    else 
                    {
                        MessageBox.Show("Data Not Inserted");
                    }
                }
                else if (userActions1.IsUpdateAllowed())
                {
                    objTransporter.start(txtCode.Text.Trim(), txtName.Text.Trim(), txthname.Text.Trim(), txtDescription.Text.Trim(), txtFather.Text.Trim(), txtPhone.Text.Trim(), true);
                    if (objTransporter.update())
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
            catch (Exception ex) {  }
        }
        private void Reset()
        {
            txtCode.Text = "";
            txtName.Text = "";
            txtDescription.Text = "";
            txthname.Text = "";
            txtFather.Text = "";
            txtPhone.Text = "";

        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtCode.Enabled == false && code != null)
                {
                    objTransporter.start(code);
                    if (MessageBox.Show("Do You Want To Delete Data ?", "Delete Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        if (objTransporter.Delete())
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
            }
            catch(Exception ex)
            {
                
            
        }
        }

        private void txtCode_TextChanged(object sender, EventArgs e)
        {
            txtName.Text = "";
            if (txtCode.Text.Trim().Length > 0)
            {
                txtName.Text = objTransporter.GetTransportName(txtCode.Text.Trim());
            }
        }

       

        private void txtCode_Leave(object sender, EventArgs e)
        {
            if (txtName.Text.Trim().Length > 0)
            {
                if (MessageBox.Show("This Id already Exists") == DialogResult.OK)
                {
                    txtCode.Text = "";
                }
                txtCode.Focus();
            }
        }

        private void Transporter_FormClosed(object sender, FormClosedEventArgs e)
        {
        }
    }
}
