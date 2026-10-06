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
    public partial class UserRoleGroup : SForm
    {

        #region objects
        VibrantLib.UserManagement.Usermanagement usermanagement = new VibrantLib.UserManagement.Usermanagement();
        List<VibrantLib.Model.formaction> formactions = null;
        List<int> ActionsList = new List<int>();
        List<VibrantLib.Model.RoleGroup> RoleGroupList = null;
        List<GroupRoleAction> grouprolelist = new List<GroupRoleAction>();
        #endregion

        #region properties

        public int UpdateMode { get; set; }
        public int groupcode { get; set; }
        #endregion

        public UserRoleGroup()
        {
            InitializeComponent();
        }

        private void listBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void UserRoleGroup_Load(object sender, EventArgs e)
        {
            // get from formaction table When form is opening
            // create date 2016/10/1
            san_form1.start();
            userActions1.HideSaveButton(userActions1.WillShowSaveButton(), btnSave);
            LoadRoleGroups();
            LoadMainTree();
            treeActions.ExpandAll();
            treeUserAction.ExpandAll();
            UpdateMode = 0;

            
        }

        private void LoadRoleGroups()
        {
            RoleGroupList = usermanagement.GetRoleGroupList();
            listRoleGroup.Items.Clear();
            foreach(VibrantLib.Model.RoleGroup rolegroup in RoleGroupList)
            {
                listRoleGroup.Items.Add(rolegroup.GroupName + " (" + rolegroup.ActionCount + ")");
            }
            
        }

        private void LoadMainTree()
        {
            formactions = usermanagement.GetFormAction();
            var menus = formactions.Select(s => s.menu).Distinct().ToList();
            TreeNodeCollection maincollection = treeActions.Nodes;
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



        private void listMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            /// on Menu change form will come according to 
        }

        private void btnSwift_Click(object sender, EventArgs e)
        {

            if (treeActions.SelectedNode != null)
            {
                TreeNode selectednode = treeActions.SelectedNode;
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

        private void treeActions_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if(Validation())
                {
                    foreach(TreeNode node in treeUserAction.Nodes)
                    {
                        GetFormAction(node);
                    }
                    if (UpdateMode == 0 && userActions1.IsSaveAllowed())
                    {
                        if (usermanagement.SaveRoleGroup(txtUserGroup.Text, ActionsList))
                        {
                            MessageBox.Show("Role Group Created Successfuly");
                            reset();
                        }
                        else
                        {
                            MessageBox.Show("Role Group Not Created ! Try Again");
                        }
                    }
                    else if(UpdateMode==1 && userActions1.IsUpdateAllowed())
                    {
                        if(usermanagement.UpdateGroupRole())
                        {

                        }
                    }

                }
            }
            catch(Exception ex)
            {

            }
        }

        private void reset()
        {
            txtUserGroup.Text = "";
            treeUserAction.Nodes.Clear();
            treeActions.Nodes.Clear();
            LoadMainTree();
            LoadRoleGroups();
            ActionsList.Clear();
        }

        private void GetFormAction(TreeNode Nodes)
        {
            foreach(TreeNode node in Nodes.Nodes)
            {
                if(node.Nodes.Count>0)
                {
                    GetFormAction(node);
                }
                else
                {
                    int key=0;
                    int.TryParse(node.Name,out key);
                    ActionsList.Add(key);
                }
            }
        }

        private bool Validation()
        {
            bool flag = true ;
            if(txtUserGroup.Text=="")
            {
                errorProvider1.SetError(txtUserGroup, "Can Not be Blank");
                flag = false;
            }
            if(treeUserAction.Nodes.Count==0)
            {
                errorProvider1.SetError(treeUserAction, "Please Add Actions in Tree");
                flag = false;
            }
            return flag;
        }

        private void listRoleGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int groupid=RoleGroupList[listRoleGroup.SelectedIndex].GroupID;
                 grouprolelist = usermanagement.GetGroupWiseRoleWithAction(groupid);

                treegroupactions.Nodes.Clear();

                //var menus = grouprolelist.Select(s => s.Menu).Distinct();
                //foreach(string menu in menus)
                //{
                //    TreeNode node = new TreeNode(menu,0,0);
                //    var forms = grouprolelist.Where(w => w.Menu == menu).Select(s => s.Form).Distinct();
                //    foreach(string form in forms)
                //    {
                //        TreeNode node1 = new TreeNode(form,1,1);
                //        var actions = grouprolelist.Where(w => w.Menu == menu & w.Form == form).Select(s =>new {s.ActionID, s.Action});
                //        foreach(var action in actions)
                //        {
                //            node1.Nodes.Add(action.ActionID.ToString(), action.Action, 2);
                //        }
                //        node.Nodes.Add(node1);
                //    }
                //    treegroupactions.Nodes.Add(node);
                //}

                foreach (var row in grouprolelist)
                {
                    string nodetext = row.Menu + "/" + row.Form + "/" + row.Action;
                    treegroupactions.Nodes.Add(row.ActionID.ToString(), nodetext, 2);
                }

                //treegroupactions.ExpandAll();
                txtUserGroup.Text = grouprolelist.Select(s => s.GroupName).FirstOrDefault();
                groupcode = groupid;
                SetUpdateMode(true);
            }
            catch(Exception ex)
            {
                MessageBox.Show("Problem in getting data of this group please close the form and retry");
            }

        }

        private void SetUpdateMode(bool status)
        {
            if(status==true)
            {
                UpdateMode = 1;
                txtUserGroup.Enabled = false;
            }
            else
            {
                UpdateMode = 0;
                txtUserGroup.Enabled = true ;
                txtUserGroup.Text = "";
            }
        }

        private void savebtn1_Click(object sender, EventArgs e)
        {
            SetUpdateMode(false);
        }

        private void treegroupactions_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if(e.KeyCode==Keys.Delete)
                {
                    TreeNode selectednode = treegroupactions.SelectedNode;
                    if(selectednode!=null)
                    {
                        int actionid=Convert.ToInt32(selectednode.Name);
                        var row=grouprolelist.Where(w=>w.ActionID==actionid).FirstOrDefault();
                        string msg=string.Format("Are you sure to delete this action ?\nMenu = {0} \nForm = {1} \nAction = {2}",row.Menu,row.Form,row.Action);
                        if(MessageBox.Show(msg,"Action Deletion",MessageBoxButtons.OKCancel,MessageBoxIcon.Warning)==DialogResult.OK)
                        {
                            if(usermanagement.DeleteGroupRole(groupcode,actionid))
                            {
                                MessageBox.Show(string.Format("This Action Deleted \nMenu = {0} \nForm = {1} \nAction = {2}", row.Menu, row.Form, row.Action));
                                selectednode.Remove();
                                LoadRoleGroups();
                            }
                            else
                            {
                                MessageBox.Show(string.Format("This Action  Not Deleted \nMenu = {0} \nForm = {1} \nAction = {2}", row.Menu, row.Form, row.Action));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                
            }
        }
    }
}


