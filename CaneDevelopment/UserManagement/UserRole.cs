using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VibrantLib.UserManagement;
using VibrantLib;
using VibrantLib.Model;

namespace CaneDevelopment.UserManagement
{
    public partial class UserRole : SForm
    {
        #region objects
        VibrantLib.UserManagement.Usermanagement usermanagement = new VibrantLib.UserManagement.Usermanagement();
        List<VibrantLib.Model.formaction> formactions = null;
        List<int> ActionsList = new List<int>();
        #endregion


        #region variable
        int rolegroupid = 0;
        List<userrole> userrolelist;
        #endregion
        public UserRole()
        {
            InitializeComponent();
        }

        private void UserRole_Load(object sender, EventArgs e)
        {
            san_form1.start();
            LoadMainTree();
            DateTime dt = new DateTime();

        }
        private void LoadMainTree()
        {
            treeMenuActions.Nodes.Clear();
            formactions = usermanagement.GetFormAction();
            var menus = formactions.Select(s => s.menu).Distinct().ToList();
            TreeNodeCollection maincollection = treeMenuActions.Nodes;
            foreach (string menu in menus)
            {

                TreeNode node = maincollection.Add(menu, menu, 0, 0);
                addforms(node);

            }
        }

        private void addforms(TreeNode node)
        {
            var Forms = formactions.Where(w => w.menu == node.Text).Select(s => s.formname).Distinct().ToList();
            foreach (string form in Forms)
            {

                TreeNode formnode = node.Nodes.Add(form, form, 1, 1);
                addactions(formnode, node.Text);
            }
        }

        private void addactions(TreeNode formnode, string menu)
        {
            var Actions = formactions.Where(w => w.menu == menu && w.formname == formnode.Text).Select(s => new { s.id, s.actionname }).Distinct().ToList();
            foreach (var action in Actions)
            {
                formnode.Nodes.Add(action.id.ToString(), action.actionname, 2, 2);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (treeMenuActions.SelectedNode != null)
            {
                TreeNode selectednode = treeMenuActions.SelectedNode;
                if (selectednode.Nodes.Count > 0)
                {
                    try
                    {
                        TreeNode node1 = selectednode.Nodes[0];

                        if (node1.Nodes.Count > 0)
                        {
                            TreeNode rootnode = (TreeNode)selectednode.Clone();
                            treeUserAction.Nodes.Add(rootnode);
                            selectednode.Remove();
                        }
                        else
                        {
                            TreeNode parent = selectednode.Parent;

                            if (treeUserAction.Nodes.ContainsKey(parent.Text))
                            {
                                TreeNode userparent = treeUserAction.Nodes.Find(parent.Text, false)[0];
                                TreeNode tn = (TreeNode)selectednode.Clone();
                                userparent.Nodes.Add(tn);
                                selectednode.Remove();
                            }
                            else
                            {
                                TreeNode parentnode = treeUserAction.Nodes.Add(parent.Text, parent.Text, 0, 0);

                                TreeNode tn = (TreeNode)selectednode.Clone();
                                parentnode.Nodes.Add(tn);
                                selectednode.Remove();
                            }


                        }
                    }
                    catch
                    {

                    }

                }
                else
                {
                    try
                    {
                        TreeNode parent1 = selectednode.Parent;
                        TreeNode parent2 = parent1.Parent;

                        TreeNode[] searchforroot = treeUserAction.Nodes.Find(parent2.Text, false);
                        if (searchforroot.Count() > 0)
                        {
                            parent2 = searchforroot[0];
                            TreeNode[] searchforsecond = parent2.Nodes.Find(parent1.Text, false);
                            if (searchforsecond.Count() > 0)
                            {
                                parent1 = searchforsecond[0];
                                TreeNode tn = (TreeNode)selectednode.Clone();
                                parent1.Nodes.Add(tn);
                                selectednode.Remove();
                            }
                            else
                            {
                                TreeNode parentnode1 = new TreeNode(parent1.Text, 0, 0);
                                parent2.Nodes.Add(parentnode1);

                                TreeNode tn = (TreeNode)selectednode.Clone();
                                parentnode1.Nodes.Add(tn);
                                selectednode.Remove();
                            }
                        }
                        else
                        {
                            TreeNode parentnode2 = new TreeNode(parent2.Text, 0, 0);
                            treeUserAction.Nodes.Add(parentnode2);

                            TreeNode parentnode1 = new TreeNode(parent1.Text, 0, 0);
                            parentnode2.Nodes.Add(parentnode1);

                            TreeNode tn = (TreeNode)selectednode.Clone();
                            parentnode1.Nodes.Add(tn);
                            selectednode.Remove();
                        }
                    }
                    catch
                    {

                    }
                }
            }
        }

        private void p_main_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtUserCode_TextChanged(object sender, EventArgs e)
        {

            txtUserName.Text = new VibrantLib.Classes.Clerks().GetUserName(txtUserCode.Text);
        }

        private void txtRoleGroup_Leave(object sender, EventArgs e)
        {
            if (txtRoleGroup.Text != "")
            {
                rolegroupid = usermanagement.GetRoleGroupID(txtRoleGroup.Text);
                List<VibrantLib.Model.grouprole> grouprolelist = usermanagement.GetGroupWiseRole(rolegroupid);
                foreach (VibrantLib.Model.grouprole grouprole in grouprolelist)
                {
                    //string menu = usermanagement.GetActionMenu();
                    //string form = usermanagement.GetActionForm();

                    //GroupActionItem groupactionitem = new GroupActionItem()
                    //{
                    //   =grouprole.action.ToString(),

                    //};
                }
            }
            else
            {
                rolegroupid = 0;
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (validated())
                {
                    ActionsList.Clear();
                    foreach (TreeNode node in treeUserAction.Nodes)
                    {
                        GetFormAction(node);
                    }
                    bool allowCreateAction = chkAllowCreateAction.Checked;
                    if (rolegroupid > 0)
                    {
                        if (usermanagement.SaveUserRole(Convert.ToInt16(txtUserCode.Text), Convert.ToInt16(rolegroupid), ActionsList, allowCreateAction))
                        {
                            MessageBox.Show("User role save successfuly");
                            Reset();
                        }
                        else
                        {
                            MessageBox.Show("Problem in saving role \nPlease try after some time ");
                        }
                    }
                    else
                    {
                        if (usermanagement.SaveUserRole(Convert.ToInt16(txtUserCode.Text), ActionsList, allowCreateAction))
                        {
                            MessageBox.Show("User role save successfuly");
                            Reset();
                        }
                        else
                        {
                            MessageBox.Show("Problem in saving role \nPlease try after some time ");
                        }
                    }

                }
            }
            catch (Exception ex)
            {

            }
        }

        private void Reset()
        {

            new DoBlank(this);
            LoadMainTree();
            treeUserAction.Nodes.Clear();
        }
        private void reset()
        {
            txtUserCode.Text = "";
            treeUserAction.Nodes.Clear();
            treeMenuActions.Nodes.Clear();
            LoadMainTree();

            ActionsList.Clear();
        }

        private void GetFormAction(TreeNode Nodes)
        {
            foreach (TreeNode node in Nodes.Nodes)
            {
                if (node.Nodes.Count > 0)
                {
                    GetFormAction(node);
                }
                else
                {
                    int key = 0;
                    int.TryParse(node.Name, out key);
                    ActionsList.Add(key);
                }
            }
        }

        private bool validated()
        {
            errorProvider1.Clear();

            bool flag = true;
            if (txtUserName.Text == "")
            {
                errorProvider1.SetError(txtUserName, "Please Enter Valid User Code");
                flag = false;
            }

            if (treeUserAction.Nodes.Count == 0 && txtRoleGroup.Text == "")
            {
                string msg = "Select any Group or transfer any action";
                errorProvider1.SetError(treeUserAction, msg);
                errorProvider1.SetError(txtRoleGroup, msg);
                flag = false;
            }
            return flag;
        }


        private void listBox1_KeyDown(object sender, KeyEventArgs e)
        {
            // if delete button will press
            if (e.KeyCode == Keys.Delete)
            {
                // message will show it will delete parmanetly
                if (MessageBox.Show("Are you Sure To Delete This Action From This User") == DialogResult.OK)
                {
                    // data will delete from database and delete from there
                }
            }
        }

        private void txtUserCode_Leave(object sender, EventArgs e)
        {
            try
            {
                // at the time of leave from this action all old action will come hare and show to list at the running time
                treeUserRoles.Nodes.Clear();
                if (txtUserCode.Text.Trim().Length > 0 && txtUserName.Text.Trim().Length > 0)
                {
                    // get roleactions 
                    userrolelist = usermanagement.getUserRoles(txtUserCode.Text.Trim());
                    if(userrolelist!=null)
                    {
                        foreach(var userrole in userrolelist)
                        {
                            string role = string.Format("{0}/{1}/{2}", userrole.formaction.menu, userrole.formaction.formname, userrole.formaction.actionname);
                            treeUserRoles.Nodes.Add(userrole.actions.ToString(), role, 2, 1);
                        }
                    }
                    else
                    {
                        MessageBox.Show(VibrantLib.utility.utility.LibraryErrorMsg,"Proble,m");
                    }
                }
                else
                {
                    Program.mainform.Current_Status = "User Code Is Not Valid";
                }

            }
            catch (Exception ex)
            {
                
                throw;
            }
        }

        private void treeUserRoles_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void treeUserRoles_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if(treeUserRoles.SelectedNode!=null)
                {
                    if(e.KeyCode==Keys.Delete)
                    {
                        // getting selected node key as name
                        int actionid = Convert.ToInt32(treeUserRoles.SelectedNode.Name);
                        userrole role = userrolelist.Where(w => w.actions == actionid).FirstOrDefault();
                        formaction row = role.formaction;
                        string msg = string.Format("Are you sure to delete this action ?\nMenu = {0} \nForm = {1} \nAction = {2}", row.menu, row.formname, row.actionname);
                        if (MessageBox.Show(msg, "Action Deletion", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                        {
                            string usercode = txtUserCode.Text.Trim();
                            if (usermanagement.DeleteUserRole(usercode, actionid))
                            {
                                MessageBox.Show(string.Format("This Action Deleted \nMenu = {0} \nForm = {1} \nAction = {2}", row.menu, row.formname, row.actionname));
                                treeUserRoles.SelectedNode.Remove();
                                
                            }
                            else
                            {
                                MessageBox.Show(string.Format("This Action  Not Deleted \nMenu = {0} \nForm = {1} \nAction = {2} \n Error : {3}", row.menu, row.formname, row.actionname,VibrantLib.utility.utility.LibraryErrorMsg));
                            }
                        }
                    }
                    else
                    {

                    }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                Program.mainform.Current_Status = ex.Message;
            }
        }
    }
    
}
