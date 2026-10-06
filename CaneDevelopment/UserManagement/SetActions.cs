using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using sql_san;

namespace CaneDevelopment.UserManagement
{
    public partial class SetActions : Form
    {
        #region constractor
        public SetActions(string form, string formtext, string control,string controltext)
        {
            InitializeComponent();

            this.formname = form;
            this.control = control;
            this.formtext = formtext;
            this.IsButton = false;
            this.Controltext = controltext;
        }
        public SetActions(string form, string formtext, string control,string controltext, bool IsButton)
        {
            InitializeComponent();

            this.formname = form;
            this.control = control;
            this.formtext = formtext;
            this.IsButton = IsButton;
            this.Controltext = controltext;
        }
        #endregion

        #region parameter

        public string formname { get; set; }
        public string control { get; set; }
        public string formtext { get; set; }

        public bool IsButton { get; set; }

        public string Controltext { get; set; }


        #endregion

        #region opjects

        VibrantLib.UserManagement.Usermanagement usermanage = new VibrantLib.UserManagement.Usermanagement();

        #endregion
        private void SetActions_Load(object sender, EventArgs e)
        {
            txtMenu.Text = Program.mainform.CurrentMenu;
            txtFormname.Text = formname;
            txtFormText.Text = formtext;
            txtControl.Text = control;
            if(Controltext.Contains("&"))
            {
                Controltext=Controltext.Substring(Controltext.IndexOf("&")+1);
            }

            txtActionName.Text = Controltext;
            if (IsButton)
            {
                chkIsSaveButton.Show();
            }

            /// check allready exist control or not
            /// created 2016-10-28
            /// 
            var thisformaction = usermanage.GetActionName(txtMenu.Text, formname, control);
            if(thisformaction.Count==1)
            {
                
                var paction=thisformaction[0];
                if((bool)paction.issavebutton)
                {
                    txtActionName.Text=paction.actionname;

                    chkIsSaveButton.Checked = (bool)paction.issavebutton;
                    if((bool)paction.forsave)
                    {
                        chkSaveAction.Enabled = false;

                    }
                    else
                    {
                        chkUpdateAction.Enabled = false;
                    }
                    txtActionName.SelectAll();
                }
                else
                {
                    if(MessageBox.Show("This Control Allready Have A Action. \nPlease Remove That Action To Add Another Action","Info",MessageBoxButtons.OK,MessageBoxIcon.Information)==DialogResult.OK)
                    {
                        this.Close();
                    }

                }
                

            }
            else if(thisformaction.Count==2)
            {

                if (MessageBox.Show("This Control Allready Have Two Action Of Save Button. \nPlease Remove That Action To Add Another Action", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                {
                    this.Close();
                }
            }
            else if(thisformaction.Count!=0)
            {
                this.Close();
            }
        }


        private void BtnSaveAction_Click(object sender, EventArgs e)
        {
            if (Validataion())
            {
                if (usermanage.SaveAction(txtMenu.Text,
                       txtFormname.Text,
                       txtControl.Text,
                       txtActionName.Text,
                       radioWillVisible.Checked,
                       radioWillEnable.Checked,
                       chkIsSaveButton.Checked,
                       chkSaveAction.Checked,
                       chkUpdateAction.Checked
                    ))
                {
                    Program.mainform.SetStatusMessage = "Actions Set Successful";
                    this.Close();
                }
            }
        }

        private bool Validataion()
        {
            errorProvider1.Clear();
            bool flag = true;
            if (txtMenu.Text == "")
            {
                flag = false;
                errorProvider1.SetError(txtMenu, "this can Not be Blank");
            }
            if (txtFormname.Text == "")
            {
                flag = false;
                errorProvider1.SetError(txtFormname, "this can Not be Blank");
            }
            if (txtFormText.Text == "")
            {
                flag = false;
                errorProvider1.SetError(txtFormText, "this can Not be Blank");
            }
            if (txtControl.Text == "")
            {
                flag = false;
                errorProvider1.SetError(txtControl, "this can Not be Blank");
            }
            if (txtActionName.Text == "")
            {
                flag = false;
                errorProvider1.SetError(txtActionName, "this can Not be Blank");
            }
            return flag;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIsSaveButton.Checked)
            {
                gbSaveButtonActions.Show();
            }
            else
            {
                gbSaveButtonActions.Hide();
            }
        }

    }
}
