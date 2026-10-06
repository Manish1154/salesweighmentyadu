using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CaneDevelopment.UserManagement
{
    public partial class RemoveAction : Form
    {
        #region property
        private string ControlName { get; set; }
        private string FormName { get; set; }
        private string MenuName { get; set; }
        public List<VibrantLib.Model.formaction> controlaction { get; set; }

        #endregion

        #region object
        VibrantLib.UserManagement.Usermanagement usermanagement = new VibrantLib.UserManagement.Usermanagement();
        #endregion
        public RemoveAction(string form, string menu, string control)
        {
            InitializeComponent();

            ControlName = control;
            FormName = form;
            MenuName = menu;
        }

        private void chkIsSaveButton_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void delete1_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure to delete it?\nAfter delete this is not applicable with any user or group.","Warning",MessageBoxButtons.OKCancel,MessageBoxIcon.Warning)==DialogResult.OK)
            {
               if( usermanagement.DeleteAction(controlaction))
               {
                   MessageBox.Show("Action Deleted");
                   this.Close();
               }

            }
        }

        private void RemoveAction_Load(object sender, EventArgs e)
        {
            txtControl.Text = ControlName;
            controlaction = usermanagement.GetActionName(MenuName, FormName, ControlName);
            if(controlaction.Count>0)
            {
                txtControl.Text = ControlName;
                var paction = controlaction[0];
                txtActionName.Text = paction.actionname;

                

                ///will visible true false
                ///
                if((bool)paction.willvisible)
                {
                    radioWillVisible.Checked = true;
                }
                else if ((bool)paction.willenable)
                {
                    radioWillEnable.Checked = true;
                }

                /// is save button action 
                /// 
                if((bool)paction.issavebutton)
                {
                    chkIsSaveButton.Checked = true;

                    /// is save and update both action is there
                    /// 
                    if (controlaction.Count == 2)
                    {
                        var paction2 = controlaction[1];
                        txtActionName2.Text = paction2.actionname;

                    }
                }
                
            }
            else
            {
                var message=MessageBox.Show("There is no any action on this control","Information",MessageBoxButtons.OK);
                if(message==DialogResult.OK)
                {
                    this.Close();
                }
            }
        }
    }
}
