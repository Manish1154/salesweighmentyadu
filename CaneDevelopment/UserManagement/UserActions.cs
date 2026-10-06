using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Model;

namespace CaneDevelopment.UserManagement
{
    public partial class UserActions : Component
    {
        public UserActions()
        {
            InitializeComponent();
        }

        public UserActions(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }

        #region variable
        Form currentForm = null;
        ContextMenuStrip contextmenu = null;
        #endregion

        #region property
        [Category("Forms")]
        [DisplayName("Current Form")]
        public Form CurrentForm
        {
            get
            {
                return currentForm;
            }
            set
            {
                currentForm = value;
                currentForm.Load += currentForm_Load;
            }
        }


        #endregion

        #region object
        VibrantLib.UserManagement.Usermanagement usermanagement = new VibrantLib.UserManagement.Usermanagement();
        List<formaction> thisfomractions = null;
        #endregion

        public bool WillShowSaveButton()
        {
            try
            {
                int savecount = thisfomractions.Where(w => w.issavebutton == true).Count();
                if(savecount>0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
            return false;
        }

        public void HideSaveButton(bool condition,Button SaveButton)
        {
            //if(condition==false)
            //{
            //    SaveButton.Visible = false;
            //}
            //else
            //{
            //    SaveButton.Visible = true;
            //}
            SaveButton.Visible = true;
        }

        public bool IsSaveAllowed()
        {
            //try
            //{
            //    int savecount = thisfomractions.Where(w => w.issavebutton == true && w.forsave == true).Count();
            //    if(savecount==1)
            //    {
            //        return true;
            //    }
            //    else
            //    {
            //        return false;
            //    }
            //}
            //catch
            //{
            //    return false;
            //}
            return true;
        }

        public bool IsUpdateAllowed()
        {
            //try
            //{
            //    int savecount = thisfomractions.Where(w => w.issavebutton == true && w.forupdate == true).Count();
            //    if (savecount == 1)
            //    {
            //        return true;
            //    }
            //    else
            //    {
            //        return false;
            //    }
            //}
            //catch
            //{
            //    return false;
            //}
            return true;
        }

        void currentForm_Load(object sender, EventArgs e)
        {
            /// check is allow_action creation for this user
            /// created 2016-10-25
            /// 
            return;
            if (usermanagement.IsAllowedForAction())
            {
                contextmenu = new ContextMenuStrip(this.components);
                ToolStripMenuItem addtoaction = new ToolStripMenuItem();
                /// add to action properties
                /// 
                addtoaction.Text = "Add as to action";
                addtoaction.Name = "addtoaction";
                addtoaction.Click += addtoaction_Click;

                ToolStripMenuItem removeaction = new ToolStripMenuItem();
                /// remove from action properties
                /// 
                removeaction.Text = "Remove from action";
                removeaction.Name = "removeaction";
                removeaction.Click += removeaction_Click;

                contextmenu.Items.Add(addtoaction);
                contextmenu.Items.Add(removeaction);
                int count = currentForm.Controls.Count;
                foreach (Control ctr in currentForm.Controls)
                {
                    SetContextMenuToControls(ctr);
                }
            }

            string menu = Program.mainform.CurrentMenu, formname = this.CurrentForm.Name;
            if (Constr.UserActions != null)
            {
                thisfomractions = Constr.UserActions.Where(w => w.menu == menu && w.formname == formname).ToList();
                if (thisfomractions.Count() > 0)
                {
                    var Allactions = usermanagement.GetAllActionOfThisForm(menu, formname);
                    foreach (formaction action in Allactions)
                    {
                        Control thiscontrol = this.CurrentForm.Controls.Find(action.controlname, true).FirstOrDefault();
                        if (thisfomractions.Where(w=>w.id==action.id).Count()==0)
                        {
                            if ((bool)action.willvisible)
                            {
                                thiscontrol.Visible = false;
                            }
                            else if ((bool)action.willenable)
                            {
                                thiscontrol.Enabled = false;
                            }

                        }
                    }
                }
            }


        }

        private void SetContextMenuToControls(Control control)
        {
            foreach (Control ctr in control.Controls)
            {
                
                SetContextMenuToControls(ctr);
                
            }
            control.ContextMenuStrip = contextmenu;
        }

        private void SetContextMenuToToolstripitem(ToolStripButton item)
        {
            
        }

        void removeaction_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem clickeditem = (ToolStripMenuItem)sender;
            if (clickeditem != null)
            {
                // Retrieve the ContextMenuStrip that owns this ToolStripItem
                ContextMenuStrip owner = clickeditem.Owner as ContextMenuStrip;
                if (owner != null)
                {
                    // Get the control that is displaying this context menu
                    Control sourceControl = owner.SourceControl;
                    RemoveAction removeaction = null;
                    removeaction = new RemoveAction(CurrentForm.Name,Program.mainform.CurrentMenu, sourceControl.Name);
                    removeaction.ShowDialog();
                }

            }
        }

        void addtoaction_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem clickeditem = (ToolStripMenuItem)sender;
            if (clickeditem != null)
            {
                // Retrieve the ContextMenuStrip that owns this ToolStripItem
                ContextMenuStrip owner = clickeditem.Owner as ContextMenuStrip;
                if (owner != null)
                {
                    // Get the control that is displaying this context menu
                    Control sourceControl = owner.SourceControl;
                    SetActions setactions = null;
                    if (sourceControl.GetType() == typeof(Button))
                    {
                        setactions = new SetActions(currentForm.Name, currentForm.Text, sourceControl.Name,sourceControl.Text, true);
                    }
                    else
                    {
                        setactions = new SetActions(currentForm.Name, currentForm.Text, sourceControl.Name,sourceControl.Text);
                    }
                    setactions.ShowDialog();
                }

            }

        }
    }
}
