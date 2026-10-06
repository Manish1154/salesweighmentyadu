using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VibrantLib.Classes.comman;
using VibrantLib.Model;
using VibrantLib.Classes;
using System.Windows.Forms;
using System.Data;
using VibrantLib.utility;

namespace VibrantLib.UserManagement
{
    public class Usermanagement : Comman
    {

        #region object

        //connection 
        efconn db = new efconn();

        #endregion

        public Usermanagement()
        {
            ConIndex = 1;
        }

        public bool SaveAction(string menu, string formname, string controlname, string actionname, bool willvisible, bool willenable, bool issavebutton, bool forsave, bool forupdate)
        {
            // which will return 
            bool flag = false;

            /// set database actions
            /// created => 2016-9-8
            /// updated => 2016-9-27
            #region changeing entity framework to ado 2017-05-24
            //formaction action = new formaction()
            //{
            //    menu = menu,
            //    formname = formname,
            //    controlname = controlname,
            //    actionname = actionname,
            //    willvisible = willvisible,
            //    willenable = willenable,
            //    issavebutton = issavebutton,
            //    forsave = forsave,
            //    forupdate = forupdate,
            //    cr_by = Convert.ToInt32(Constr.currentuser),
            //    cr_date = Constr.getDateTime(),
            //    status = true
            //};

            //db.formactions.Add(action);

            //if (db.SaveChanges() > 0)
            //{
            //    flag = true;
            //}
            //else
            //{
            //    flag = false;
            //}
            #endregion
            #region new code 2017-05-24
            TableName = "formactions";
            data.Clear();
            data.Add("menu", menu);
            data.Add("formname", formname);
            data.Add("controlname", controlname);
            data.Add("actionname", actionname);
            data.Add("issavebutton", issavebutton == true ? "1" : "0");
            data.Add("willvisible", willvisible == true ? "1" : "0");
            data.Add("willenable", willenable == true ? "1" : "0");
            data.Add("forsave", forsave == true ? "1" : "0");
            data.Add("forupdate", forupdate == true ? "1" : "0");
            data.Add("cr_by", Constr.currentuser);
            data.Add("cr_date", true);
            data.Add("status", "1");

            if (insert())
            {
                flag = true;
            }
            else
            {
                flag = false;
            }
            #endregion

            return flag;
        }

        public void test()
        {
            db.View_CanePurchaseSumm.Where(w => w.M_SOC >= 1 && w.M_SOC <= 10).ToList();
        }

        public object GetMenuList()
        {
            try
            {
                string query = "select distinct menu from formactions";
                DataTable dt = get_data_set(query).Tables[0];
                List<string> menulist = dt.AsEnumerable().Select(row =>
                    row["menu"].ToString()
                ).ToList();

                return menulist;
            }
            catch (Exception ex)
            {
                utility.utility.LibraryErrorMsg = ex.StackTrace;
                return null;
            }
            //var list = db.formactions.Select(s => s.menu).Distinct().ToList();
            //return list;
        }

        public List<formaction> GetFormAction(int actionid=0)
        {
            try
            {
                string query = "select * from formactions";
                if(actionid!=0)
                {
                    query += " where id=@actionid ";
                }
                //order by 
                query += " order by menu,formname,actionname";
                DataTable dt = get_data_set(query, Parameter("actionid",actionid)).Tables[0];
                if (dt != null)
                {
                    List<formaction> formactions = dt.AsEnumerable().Select(row => new formaction
                    {
                        id = Convert.ToInt16(row["id"]),
                        menu = row["menu"].ToString(),
                        formname = row["formname"].ToString(),
                        controlname = row["controlname"].ToString(),
                        actionname = row["actionname"].ToString(),
                        issavebutton = Convert.ToBoolean(row["issavebutton"]),
                        forsave = Convert.ToBoolean(row["forsave"]),
                        forupdate = Convert.ToBoolean(row["forupdate"]),
                        willvisible = Convert.ToBoolean(row["willvisible"]),
                        willenable = Convert.ToBoolean(row["willenable"]),
                        unit = Convert.ToByte(row["unit"]),
                        status = Convert.ToBoolean(row["status"])
                    }).ToList();

                    return formactions;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                utility.utility.LibraryErrorMsg = ex.Message;
                return null;
            }
            //return db.formactions.OrderBy(o => new { o.menu, o.formname, o.actionname }).ToList();
        }


        public bool SaveRoleGroup(string roleGroup, List<int> ActionsList)
        {
            bool flag = true;
            //actiongroup ActionGroup = new actiongroup()
            //{
            //    groupname = roleGroup,
            //    cr_by = Convert.ToInt16(Constr.currentuser),
            //    cr_date = Constr.getDateTime()
            //};
            TableName = "actiongroup";
            data.Clear();
            data.Add("groupname", roleGroup);
            data.Add("cr_by", Constr.currentuser);
            data.Add("cr_date", true);
            if (insert())
            {

                foreach (short key in ActionsList)
                {
                    TableName = "grouprole";
                    data.Clear();
                    data.Add("groupid", InsertedID);
                    data.Add("action", key.ToString());
                    data.Add("cr_by", Constr.currentuser);
                    data.Add("cr_date", true);
                    insert();
                    //db.grouproles.Add(new grouprole()
                    //{
                    //    groupid = ActionGroup.id,
                    //    action = key,
                    //    cr_by = Convert.ToInt16(Constr.currentuser),
                    //    cr_date = Constr.getDateTime()
                    //});
                }

            }
            //db.actiongroups.Add(ActionGroup);
            //db.SaveChanges();

            //db.SaveChanges();

            return flag;
        }

        public List<RoleGroup> GetRoleGroupList()
        {

            //var forreturn = (from a in db.actiongroups
            //                 join g in db.grouproles on a.id equals g.groupid into RoleGroupList
            //                 select new RoleGroup
            //                 {
            //                     GroupID = a.id,
            //                     GroupName = a.groupname,
            //                     ActionCount = RoleGroupList.Where(w => w.groupid == a.id).Count()
            //                 }).ToList();
            try
            {
                string query = "select a.id Groupid,a.groupname GroupName,count(g.groupid) ActionCount from actiongroup a join grouprole g on a.id=g.groupid group by a.id,a.groupname ";
                DataSet ds = get_data_set(query);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    List<RoleGroup> rolegroups = ds.Tables[0].AsEnumerable().Select(row => new RoleGroup
                    {
                        GroupID = Convert.ToInt32(row["Groupid"]),
                        GroupName = row["GroupName"].ToString(),
                        ActionCount = Convert.ToInt32(row["ActionCount"])
                    }).ToList();

                    return rolegroups;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.StackTrace);
                return null;
            }

            //return (List<RoleGroup>)forreturn;
        }

        public bool SaveUserRole(short UserCode, short RoleGroup, List<int> ActionsList, bool AllowCreateAction)
        {
            bool flag = true;
            try
            {
                //usergroup UserGroup = new usergroup()
                //{
                //    groupid = RoleGroup,
                //    userid = UserCode,
                //    cr_by = Convert.ToInt16(Constr.currentuser),
                //    cr_date = Constr.getDateTime(),
                //};
                TableName = "usergroup";
                data.Clear();
                data.Add("groupid", RoleGroup.ToString());
                data.Add("userid", UserCode.ToString());
                data.Add("cr_by", Constr.currentuser.ToString());
                data.Add("cr_date", true);
                if (insert())
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                    return flag;
                }
                //db.usergroups.Add(UserGroup);
                //if (db.SaveChanges() > 0)
                //{
                //    flag = true;
                //}
                //else
                //{
                //    flag = false;
                //    return flag;
                //}
                foreach (short action in ActionsList)
                {
                    //db.userroles.Add(new userrole()
                    //{
                    //    userid = UserCode,
                    //    actions = action,
                    //    cr_by = Convert.ToInt16((Constr.currentuser)),
                    //    cr_date = Constr.getDateTime(),
                    //});
                    TableName = "userrole";
                    data.Clear();
                    data.Add("userid", UserCode.ToString());
                    data.Add("actions", action.ToString());
                    data.Add("cr_by", Constr.currentuser.ToString());
                    data.Add("cr_date", true);
                    insert();
                }
                //if (ActionsList.Count > 0)
                //{
                //    if (db.SaveChanges() > 0)
                //    {
                //        flag = true;
                //    }
                //    else
                //    {
                //        flag = false;
                //        return flag;
                //    }
                //}
                return flag;

            }
            catch (Exception ex)
            {
                MessageBox.Show("error : " + ex.StackTrace);
            }
            return flag;
        }
        public bool SaveUserRole(short UserCode, List<int> ActionsList, bool AllowCreateAction)
        {
            bool flag = true;
            try
            {
                //db.updatedatabase();
                foreach (short action in ActionsList)
                {
                    //db.userroles.Add(new userrole()
                    //{
                    //    userid = UserCode,
                    //    actions = action,
                    //    cr_by = Convert.ToInt16(Constr.currentuser),
                    //    cr_date = Constr.getDateTime(),
                    //});

                    TableName = "userrole";
                    data.Clear();
                    data.Add("userid", UserCode.ToString());
                    data.Add("actions", action.ToString());
                    data.Add("cr_by", Constr.currentuser.ToString());
                    data.Add("cr_date", true);
                    if (insert())
                    {

                    }
                    else
                    {
                        return false;
                    }
                }
                //if (ActionsList.Count > 0)
                //{
                //    if (db.SaveChanges() > 0)
                //    {
                //        flag = true;
                //    }
                //    else
                //    {
                //        flag = false;
                //        return flag;
                //    }
                //}
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show("error : " + ex.StackTrace);
            }
            return flag;
        }

        public int GetRoleGroupID(string group)
        {
            //return db.actiongroups.Where(w => w.groupname == group).Select(s => s.id).FirstOrDefault();
            string query = "select id from actiongroup where groupname=@groupname order by id";
            return (int)get_object_data(query, Parameter("groupname", group));
        }

        public List<grouprole> GetGroupWiseRole(int rolegroupid)
        {
            //return db.grouproles.Where(w => w.groupid == rolegroupid).ToList();
            try
            {
                string query = "select * from grouprole where groupid=@groupid";
                DataSet ds = get_data_set(query, Parameter("groupid", rolegroupid.ToString()));
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    List<grouprole> grouproles = ds.Tables[0].AsEnumerable().Select(row => new grouprole
                    {
                        id = (int)row["id"],
                        action = (short)row["action"],
                        groupid = (short)row["groupid"],
                        cr_by = (short)row["cr_by"],
                        cr_date = (DateTime)row["cr_date"],
                        status = (bool)row["status"],
                        unit = (byte)row["unit"],
                        up_by = (short)row["up_by"],
                        up_date = (DateTime)row["up_date"]
                    }).ToList();

                    return grouproles;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }


        }

        public string GetActionMenu(int Action)
        {
            //return db.formactions.Where(w => w.id == Action).Select(s => s.menu).FirstOrDefault();
            string query = "select menu from formactions where id=@action";
            return get_object_data(query, Parameter("action", Action.ToString())).ToString();
        }

        public string GetActionForm(int Action)
        {
            //return db.formactions.Where(w => w.id == Action).Select(s => s.formname).FirstOrDefault();
            string query = "select formname from formactions id=@action";
            return get_object_data(query, Parameter("action", Action.ToString())).ToString();
        }

        public void Set_UserLogin(string userid)
        {
            string computername = Environment.MachineName;
            //int user_id = Convert.ToInt32(userid);
            //User user = new Clerks().GetUser(userid);
            Clerks clerk = new Clerks();
            clerk.UpdateUserLogin(userid, computername, utility.utility.GetIPAddress());
            //User user = new Clerks()
            //user.cr_login_status = true;
            //user.computer_id = computername;
            //user.ip = utility.utility.GetIPAddress();
            Constr.user = clerk.GetUser(userid);

            //db.SaveChanges();

        }

        public bool Get_UserLogin(string userid)
        {
            try
            {
                int UserID = Convert.ToInt32(userid);
                User user = null;
                DataRow ds = get_data_row("select u_code, u_name, u_hname, u_ContactNumber, u_CategoryCode, u_Description, u_password, u_surveyor_login, u_admin_login, u_centre_login, u_valid_from, u_valid_to, Cr_by, UP_by, Cr_Date, Up_Date, Date, Status, Unit, cr_login_status, computer_id, ip from users where u_code=@ucode", Parameter("ucode", userid));
                if (ds != null)
                {

                    user = new User()
                    {
                        u_code = Convert.ToInt16(ds["u_code"]),
                        u_name = ds["u_name"].ToString(),
                        u_hname = ds["u_hname"].ToString(),
                        u_ContactNumber = ds["u_ContactNumber"].ToString(),
                        u_CategoryCode = (int)ds["u_CategoryCode"],
                        u_Description = ds["u_Description"].ToString(),
                        u_password = (byte[])ds["u_password"],
                        u_surveyor_login = (byte)ds["u_surveyor_login"],
                        u_admin_login = (byte)ds["u_admin_login"],
                        u_centre_login = (byte)ds["u_centre_login"],
                        u_valid_from = (DateTime)ds["u_valid_from"],
                        u_valid_to = (DateTime)ds["u_valid_to"],
                        Cr_by = (int)ds["Cr_by"],
                        UP_by = (int)ds["UP_by"],
                        Cr_Date = (DateTime)ds["Cr_Date"],
                        Up_Date = (DateTime)ds["Up_Date"],
                        Date = (DateTime)ds["Date"],
                        Status = (byte)ds["Status"],
                        Unit = (byte)ds["Unit"],
                        cr_login_status = (bool)ds["cr_login_status"],
                        computer_id = ds["computer_id"].ToString(),
                        ip = ds["ip"].ToString()
                    };
                }

                if (user.cr_login_status == true)
                {
                    Constr.user = user;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                
                return false;
            }
            
        }


        public bool MatchUserLogin()
        {


            string ip = get_text_data("select ip from users where u_code=" + Constr.user.u_code);
            string computerid = get_text_data("select Computer_id from users where u_code=" + Constr.user.u_code);
            if (ip == Constr.user.ip && computerid == Constr.user.computer_id)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public void Set_UserLogout()
        {
            try
            {

                //User user = db.Users.Where(w => w.u_code == Constr.user.u_code).FirstOrDefault();
                //db.Entry(user).Reload();
                //user.cr_login_status = false;
                //user.ip = "0";
                //user.computer_id = "0";
                //db.SaveChanges();

                /// updated - pradeep 2017-06-21 - converting entity framework to ado.net
                /// 
                string query = "update users set cr_login_status=0,ip='0',computer_id='0' where u_code=@code";
                this.execute_non_query(query, Parameter("code", Constr.user.u_code.ToString()));

                Application.Exit();
            }
            catch (Exception ex)
            {

            }

        }

        public bool IsAllowedForAction()
        {
            try
            {

                User user = Constr.user;
                //db.Entry(user).Reload();
                bool isallow = (bool)get_object_data("select allow_action from usergroup where userid=@userid", Parameter("userid", user.u_code));

                //usergroup UserGroup = db.usergroups.Where(w => w.userid == user.u_code).FirstOrDefault();
                if (isallow)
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

            }
            return false;
        }

        public List<formaction> GetUserAllActions()
        {
            User currentuser = Constr.user;
            List<formaction> UserActions = new List<formaction>();
            int groupid = 0;
            string group_id = get_text_data("select groupid from usergroup where userid=@userid", Parameter("userid", currentuser.u_code.ToString()));
            int.TryParse(group_id, out groupid);
            if (groupid > 0)
            {
                /// get all action from this group
                /// 
                string query = "select a.* from grouprole g join formactions a on g.action=a.id where groupid=@groupid";
                DataSet ds_groupaction = get_data_set(query, Parameter("groupid", group_id));
                if (ds_groupaction != null && ds_groupaction.Tables.Count > 0)
                {
                    DataTable dt_groupactions = ds_groupaction.Tables[0];
                    foreach (DataRow row in dt_groupactions.Rows)
                    {
                        try
                        {
                            formaction action = new formaction()
                            {
                                //, , , , , , , , , , cr_by, cr_date, up_by, up_date, unit, status
                                actionname = row["actionname"].ToString(),
                                controlname = row["controlname"].ToString(),
                                formname = row["formname"].ToString(),
                                forsave = Convert.ToInt32(row["forsave"]) == 1 ? true : false,
                                forupdate = Convert.ToInt32(row["forupdate"]) == 1 ? true : false,
                                id = Convert.ToInt16(row["id"]),
                                issavebutton = Convert.ToInt32(row["issavebutton"]) == 1 ? true : false,
                                menu = row["menu"].ToString(),
                                willenable = Convert.ToInt32(row["willenable"]) == 1 ? true : false,
                                willvisible = Convert.ToInt32(row["willvisible"]) == 1 ? true : false,

                            };

                            UserActions.Add(action);
                        }
                        catch
                        {

                        }


                    }

                }


            }

            /// get user roles 
            /// 
            DataSet ds_userarole = get_data_set("select a.* from userrole u join formactions a on u.actions=a.id where u.userid=@userid ", Parameter("userid", currentuser.u_code.ToString()));
            if (ds_userarole != null && ds_userarole.Tables.Count > 0)
            {
                DataTable dt_userrole = ds_userarole.Tables[0];
                foreach (DataRow row in dt_userrole.Rows)
                {
                    try
                    {
                        formaction action = new formaction()
                        {
                            //, , , , , , , , , , cr_by, cr_date, up_by, up_date, unit, status
                            actionname = row["actionname"].ToString(),
                            controlname = row["controlname"].ToString(),
                            formname = row["formname"].ToString(),
                            forsave = Convert.ToInt32(row["forsave"]) == 1 ? true : false,
                            forupdate = Convert.ToInt32(row["forupdate"]) == 1 ? true : false,
                            id = Convert.ToInt16(row["id"]),
                            issavebutton = Convert.ToInt32(row["issavebutton"]) == 1 ? true : false,
                            menu = row["menu"].ToString(),
                            willenable = Convert.ToInt32(row["willenable"]) == 1 ? true : false,
                            willvisible = Convert.ToInt32(row["willvisible"]) == 1 ? true : false,

                        };

                        UserActions.Add(action);
                    }
                    catch
                    {

                    }

                }
            }
            Constr.UserActions = UserActions.Distinct().ToList();
            return Constr.UserActions;

        }

        public List<userrole> getUserRoles(string UserCode)
        {
            try
            {
                // check user existence
                if (GetUserExist(UserCode))
                {

                    //return db.userroles.Where(w => w.userid.ToString() == UserCode).ToList();
                    string query = "select * from userrole where userid=@user";
                    DataSet ds = get_data_set(query, Parameter("user", UserCode));
                    if (ds != null)
                    {
                        List<userrole> userroles = ds.Tables[0].AsEnumerable().Select(row => new userrole
                        {
                            id = Convert.ToInt32(row["id"]),
                            actions = Convert.ToInt16(row["actions"]),
                            status = Convert.ToBoolean( row["status"]),
                            unit = Convert.ToByte (row["unit"]),
                            cr_by = Convert.ToInt16(row["cr_by"]),
                            cr_date = Convert.ToDateTime(row["cr_date"]),
                            up_by = Convert.ToInt16(row["up_by"]),
                            up_date = Convert.ToDateTime(row["up_date"]),
                            userid = Convert.ToInt16( row["userid"]),
                            formaction = GetFormAction(Convert.ToInt16(row["actions"])).FirstOrDefault()
                        }).ToList();

                        return userroles;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    utility.utility.LibraryErrorMsg = "User Not Exist";
                    return null;
                }
            }
            catch (Exception ex)
            {
                utility.utility.LibraryErrorMsg = ex.Message;
                return null;
            }
        }
        private List<formaction> GetFormActions(DataSet ds)
        {
            try
            {

                if (ds != null)
                {
                    List<formaction> formactions = new List<formaction>();
                    //= ds.Tables[0].AsEnumerable().Select(row => new formaction
                    //{

                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        formaction forma = new formaction();
                        forma.id = (short)row["id"];
                        forma.actionname = row["actionname"].ToString();
                        forma.controlname = row["controlname"].ToString();
                        forma.cr_by = (int)row["cr_by"];
                        forma.cr_date = (DateTime)row["cr_date"];
                        forma.formname = row["formname"].ToString();
                        forma.forsave = (bool)row["forsave"];
                        forma.forupdate = (bool)row["forupdate"];
                        forma.issavebutton = (bool)row["issavebutton"];
                        forma.menu = row["menu"].ToString();
                        forma.status = (bool)row["status"];
                        forma.unit = (byte)row["unit"];
                        forma.up_by = Convert.ToInt32(row["up_by"]);
                        forma.up_date = (DateTime)row["up_date"];
                        forma.willenable = (bool)row["willenable"];
                        forma.willvisible = (bool)row["willvisible"];
                        formactions.Add(forma);
                    }
                    //}).ToList();

                    return formactions;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public List<formaction> GetActionName(string menu, string formname, string control)
        {
            //return db.formactions.Where(w => w.menu == menu && w.formname == formname && w.controlname == control).ToList();
            try
            {
                string query = "select isnull(id,0) id, isnull(menu,0) menu, isnull(formname,0) formname, isnull(controlname,0) controlname, isnull(actionname,0) actionname, isnull(issavebutton,0) issavebutton, isnull(forsave,0) forsave, isnull(forupdate,0) forupdate, isnull(willvisible,0) willvisible, isnull(willenable,0) willenable, isnull(cr_by,0) cr_by, isnull(cr_date,0) cr_date, isnull(up_by,0) up_by, isnull(up_date,0) up_date, isnull(unit,0) unit, status from formactions where menu=@menu and formname=@formname and controlname=@control";
                DataSet ds = get_data_set(query, Parameter("menu", menu), Parameter("formname", formname), Parameter("control", control));
                return GetFormActions(ds);
                //if (ds != null)
                //{
                //    List<formaction> formactions = ds.Tables[0].AsEnumerable().Select(row => new formaction
                //    {
                //        id=(short)row["id"],
                //        actionname=row["actionname"],
                //        controlname = row["controlname"],
                //        cr_by = (int)row["cr_by"],
                //        cr_date = (DateTime)row["cr_date"],
                //        formname = row["formname"],
                //        forsave = (bool)row["forsave"],
                //        forupdate=(bool)row["forupdate"],
                //        issavebutton=(bool)row["issavebutton"],
                //        menu=row["menu"],
                //        status=(bool)row["status"],
                //        unit=(byte)row["unit"],
                //        up_by=(int)row["up_by"],
                //        up_date=(DateTime)row["up_date"],
                //        willenable=(bool)row["willenable"],
                //        willvisible=(bool)row["willvisible"]

                //    }).ToList();

                //    return formactions;
                //}
                //else
                //{
                //    return null;
                //}
            }
            catch (Exception ex)
            {
                return null;
            }



        }

        public List<formaction> GetAllActionOfThisForm(string menu, string formname)
        {
            try
            {
                //return db.formactions.Where(w => w.menu == menu && w.formname == formname).ToList();
                string query = "select isnull(id,0) id, isnull(menu,0) menu, isnull(formname,0) formname, isnull(controlname,0) controlname, isnull(actionname,0) actionname, isnull(issavebutton,0) issavebutton, isnull(forsave,0) forsave, isnull(forupdate,0) forupdate, isnull(willvisible,0) willvisible, isnull(willenable,0) willenable, isnull(cr_by,0) cr_by, isnull(cr_date,0) cr_date, isnull(up_by,0) up_by, isnull(up_date,0) up_date, isnull(unit,0) unit, status from formactions where menu=@menu and formname=@formname";
                DataSet ds = get_data_set(query, Parameter("menu", menu), Parameter("formname", formname));
                return GetFormActions(ds);
            }
            catch
            {
                return null;
            }
            return null;
        }

        public bool DeleteAction(List<formaction> controlaction)
        {
            try
            {
                string idtodelete = string.Join(",", controlaction.Select(s => s.id).ToArray());
                string query = "delete from formactions where id in (" + idtodelete + ")";
                return execute_non_query(query);
                //foreach (formaction action in controlaction)
                //{
                //    db.formactions.Remove(action);
                //}
                //if (db.SaveChanges() > 0)
                //{
                //    return true;
                //}
            }
            catch
            {
                return false;
            }
            return false;
        }

        //public List<GroupRoleAction> GetGroupWiseRoleWithAction(int groupid)
        //{

        //}

        public List<GroupRoleAction> GetGroupWiseRoleWithAction(int groupid)
        {

            //db.actiongroups.Select(s => new { s.groupname, s.grouproles });
            //var forreturn = (from a in db.actiongroups
            //                 join g in db.grouproles on a.id equals g.groupid
            //                 join f in db.formactions on g.action equals f.id
            //                 where a.id == (short)groupid
            //                 orderby f.menu, f.formname, f.actionname
            //                 select new GroupRoleAction
            //                 {
            //                     ActionID = f.id,
            //                     GroupID = a.id,
            //                     GroupName = a.groupname,
            //                     Action = f.actionname,
            //                     Menu = f.menu,
            //                     Form = f.formname

            //                 }).ToList();

            string query = "select f.id actionid,a.id groupid,a.groupname groupname,f.actionname action,f.menu menu,f.formname form from actiongroup a join grouprole g on a.id=g.groupid join formactions f on g.action=f.id where a.id=@groupid order by f.menu,f.formname,f.actionname";
            DataSet ds = get_data_set(query, Parameter("groupid", groupid));
            if (ds != null)
            {
                List<GroupRoleAction> groleactions = ds.Tables[0].AsEnumerable().Select(row => new GroupRoleAction
                {
                    ActionID =Convert.ToInt32(row["actionid"]),
                    GroupID=Convert.ToInt32(row["groupid"]),
                    GroupName=row["groupname"].ToString(),
                    Action=row["action"].ToString(),
                    Menu=row["menu"].ToString(),
                    Form=row["form"].ToString()
                }).ToList();

                return groleactions;
            }

            return null ;
        }

        public bool UpdateGroupRole()
        {
            return false;
        }

        public bool DeleteGroupRole(int groupcode, int actionid)
        {
            try
            {
                //grouprole Grouprole = db.grouproles.Where(w => w.groupid == groupcode & w.action == actionid).FirstOrDefault();
                //db.grouproles.Remove(Grouprole);
                //if (db.SaveChanges() > 0)
                //{
                //    return true;
                //}

                string query = "delete from grouprole where groupid=@groupid and action=@actionid";
                return execute_non_query(query, Parameter("groupid", groupcode.ToString()), Parameter("actionid", actionid));
                //return false;
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }

        public bool CheckCurrentPassword(string password)
        {
            bool flag = true;
            try
            {
                Clerks clerk = new Clerks();

                User user = clerk.GetCurrentUser();
                    //db.Users.Where(w => w.u_code == Constr.user.u_code).FirstOrDefault();
                Constr.user = user;
                if (password == utility.utility.ByteToString(user.u_password))
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                }
            }
            catch (Exception ex)
            {
                flag = false;
            }

            return flag;
        }

        public bool CheckMobileNumber(string number)
        {
            try
            {
                User user = Constr.user;
                if (number == user.u_ContactNumber)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool ChangePassword(string userid, string newpassword)
        {
            try
            {
                if (userid.Trim() == Constr.user.u_code.ToString())
                {
                    //db.Users.Where(w => w.u_code.ToString() == userid).FirstOrDefault();
                    //var user = new Clerks().GetCurrentUser();
                    //user.u_password = utility.utility.StringToByts(newpassword);
                    //if (db.SaveChanges() > 0)
                    //{
                    //    //send sms on mobile number 
                    //    return true;
                    //}
                    //else
                    //{
                    //    utility.utility.LibraryErrorMsg = "password not updated in database";
                    //    return false;
                    //}
                    return new Clerks().UpdateUserMobile(Constr.user.u_code, utility.utility.StringToByts(newpassword));
                }
                else
                {
                    utility.utility.LibraryErrorMsg = "Userid Not Matched";
                    return false;
                }

            }
            catch (Exception ex)
            {
                utility.utility.LibraryErrorMsg = ex.Message;
                return false;
            }

        }

        public bool GetUserExist(string userid)
        {
            try
            {
                if (userid.Trim().Length > 0)
                {
                    //User user = db.Users.Where(w => w.u_code.ToString() == userid.ToString()).FirstOrDefault();
                    string query = "select status from users where u_code=@usercode";
                    byte userstatus = (byte)get_object_data(query, Parameter("usercode", userid));
                    if (userstatus != null)
                    {
                        if (userstatus == 1)
                            return true;
                        else
                            return false;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                utility.utility.LibraryErrorMsg = ex.Message;
                return false;
            }
        }

        public bool SendRequestToForgotPassword(string userid)
        {
            try
            {
                if (userid.Trim().Length > 0)
                {
                    //User user = db.Users.Where(w => w.u_code.ToString() == userid).FirstOrDefault();
                    string query = "select status from users where u_code=@usercode";
                    byte userstatus = (byte)get_object_data(query, Parameter("usercode", userid));
                    if (userstatus != null)
                    {
                        string message = "I forgot my password and please reset my password";
                        byte[] msgbyte = utility.utility.StringToByts(message);
                        db.messages.Add(new message()
                        {
                            msg = msgbyte,
                            msgtype = "forget password",
                            msgto = 0,
                            cr_by = Convert.ToInt32(userid),
                            cr_date = Constr.getDateTime()
                        });

                        TableName = "users";
                        data.Clear();
                        data.Add("u_code", userid, true);
                        data.Add("status", "0");
                        update();

                        //db.SaveChanges();
                    }


                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                utility.utility.LibraryErrorMsg = ex.Message;
                return false;
            }
        }

        //public void GetUnit()
        //{
        //    try
        //    {
        //        parameter param = db.parameters.Where(w => w.name.ToLower().Trim() == "unit").FirstOrDefault();
        //        int unit=(int)get_object_data("numaricvalue","parameters",)
        //        if (param != null)
        //        {
        //            Constr.Unit = (int)param.numaricvalue;
        //        }
        //        else
        //        {
        //            MessageBox.Show("Unit Not Found");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Unit Not Found");
        //        utility.utility.LibraryErrorMsg = "error :" + ex.Message;
        //    }
        //}

        public bool CheckMobileNumber(string Userid, string mobilenumber)
        {
            try
            {
                //User user = db.Users.Where(w => w.u_code.ToString().Trim().ToLower() == Userid.Trim().ToLower()).FirstOrDefault();
                string query = "select u_contactnumber from users where u_code=@code";
                byte[] ContactNumber = (byte[])get_object_data(query, Parameter("code", Userid));
                if (ContactNumber != null)
                {
                    if (utility.utility.ByteToString(ContactNumber).Trim() == mobilenumber.Trim())
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                utility.utility.LibraryErrorMsg = "Error :" + ex.Message;
                return false;
            }
        }

        public bool DeleteUserRole(string usercode, int actionid)
        {
            try
            {
                // check user code
                if (GetUserExist(usercode))
                {
                    // user role
                    //userrole Userrole = db.userroles.Where(w => w.userid.ToString() == usercode & w.actions == actionid).FirstOrDefault();
                    string query = "delete from userrole where userid=@userid and actions=@actionid";
                    return execute_non_query(query, Parameter("userid", usercode),Parameter("actionid",actionid));
                    //if (Userrole != null)
                    //{
                    //    db.userroles.Remove(Userrole);
                    //    if (db.SaveChanges() > 0)
                    //    {
                    //        return true;
                    //    }
                    //}
                    //else
                    //{
                    //    utility.utility.LibraryErrorMsg = "Action ID Not Currect";
                    //    return false;
                    //}
                }
                else
                {
                    utility.utility.LibraryErrorMsg = "User Does Not Exist";
                    return false;
                }
                return false;
            }
            catch (Exception ex)
            {
                utility.utility.LibraryErrorMsg = ex.Message;
                return false;
            }
        }
    }
}
