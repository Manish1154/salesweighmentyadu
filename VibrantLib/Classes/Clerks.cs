using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
using VibrantLib.Classes.comman;  
using System.Data.SqlClient;
using sql_san;
using VibrantLib.Model;  

namespace VibrantLib.Classes
{
public class Clerks:Comman
    {
        public Clerks()
        {
            TableName = "Users";
            ConIndex = 1;
        }

        public User GetCurrentUser()
        {
            return GetUser(Constr.user.u_code.ToString());
            
        }
        public User GetUser(string userid)
        {
            try
            {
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
                return user;
            }
            catch (Exception ex)
            {
                return null;
            }
            
        }

        public bool UpdateUserMobile(short u_code,byte[] password)
        {
            string query = "update users set u_password=@password where u_code=@code";
            return execute_non_query(query, Parameter("password", password), Parameter("code", u_code));

        }
        public User GetUsersList(string userid)
        {
            try
            {
                User user = null;
                DataSet dds = get_data_set("select u_code, u_name, u_hname, u_ContactNumber, u_CategoryCode, u_Description, u_password, u_surveyor_login, u_admin_login, u_centre_login, u_valid_from, u_valid_to, Cr_by, UP_by, Cr_Date, Up_Date, Date, Status, Unit, cr_login_status, computer_id, ip from users");
                if (dds != null)
                {
                    List<User> users = dds.Tables[0].AsEnumerable().Select(ds => new User { 
                    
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
                    }).ToList();
                }
                return user;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public System.Data.DataTable get_grid_data(string code, string name, string description,string Description, string OC_Name,int surveylogin,int adminloign)
        {
            string query = "Select u_code, u_name, u_hname,Status, u_Description,OC_Name,u_surveyor_login 'survey login',u_admin_login 'admin login' from Users left outer join Officer_Category on Users.u_CategoryCode=Officer_Category.OC_ID where isnull(u_code,'') like @code and isnull(u_name,'') like @name  and isnull(u_Description,'') like @discription  and isnull(OC_Name,'') like @OC_Name ";
            if(surveylogin==1)
            {
                query += " and u_surveyor_login=1 ";
            }
            if(adminloign==1)
            {
                query += " and u_admin_login=1";
            }


            return get_data_set(query, Parameter("@code", "%" + code + "%"), Parameter("@name", "%" + name + "%"), Parameter("@discription", "%" + description + "%"), Parameter("@OC_Name", "%" + OC_Name + "%")).Tables[0];  

        }
        /*Cr_by
    UP_by
    Cr_Date
    Up_Date*/
        public void start(string code, string name, string hindiname, DateTime dtFrom, DateTime dtTo, string u_ContactNumber, string u_CategoryCode, string Status, string u_Description, string password, int surveylogin, int adminlogin, int weighmentlogin) 
        {
           
            data.Clear();  
            TableName = "Users";  
            data.Add("u_code", code, true);  
            data.Add("u_name", name);  
            data.Add("u_hname", hindiname);  
           // data.Add("u_ContactNumber", u_ContactNumber);  
            data.Add("u_CategoryCode", u_CategoryCode);  
            data.Add("Status", Status);  
            data.Add("u_Description", u_Description);
            //data.Add("u_password", password);
            data.Add("u_surveyor_login", surveylogin.ToString());
            data.Add("u_admin_login", adminlogin.ToString());
            string fromDate = "01/01/1900";
            if (dtFrom.Date != new DateTime().Date)
            {
                fromDate = dtFrom.ToString("MM/dd/yyyy");
            }
            data.Add("u_valid_From", fromDate);
            string ToDate = "01/01/1900";
            if (dtTo.Date != new DateTime().Date)
            {
                ToDate = dtTo.ToString("MM/dd/yyyy");
            }
            data.Add("u_valid_to", ToDate);
            data.Add("Cr_by", Constr.currentuser);
            data.Add("Cr_Date", true);
            data.Add("u_centre_login", weighmentlogin.ToString());

        }
        public void UpdatePassAndMobile(string u_code,string Pass, string Mobile)
        {
           
                //// using (SqlConnection connection = new SqlConnection(Constr.constr))
                //{
                //    //connection.Open();
                //    // SqlCommand // cmd = new SqlCommand();
                //    // cmd.Connection = connection;
                //    //cmd.CommandType = CommandType.Text;
                //   string query = "Update Users set U_password=@pass,U_ContactNumber=@contact where U_code=@code";
                //    SqlParameter p = new SqlParameter();
                //    p.Value = utility.utility.StringToByts(Pass);
                //    p.SqlDbType = SqlDbType.VarBinary;
                //    p.ParameterName = "@pass";
                //    //cmd.Parameters.Add(p);
                //    SqlParameter p2 = new SqlParameter();
                //    p2.Value = utility.utility.StringToByts(Mobile);
                //    p2.SqlDbType = SqlDbType.VarBinary;
                //    p2.ParameterName = "@contact";
                //    //cmd.Parameters.Add(p2);
                //    SqlParameter p3 = new SqlParameter();
                //    p3.Value = u_code;
                //    p3.SqlDbType = SqlDbType.Int;
                //    p3.ParameterName = "@code";
                //    //cmd.Parameters.Add(p3);
                //    //cmd.ExecuteNonQuery();
                //    execute_non_query(query, p, p2, p3);
                //}                      
        }
        public void start(string code, string name, string hindiname, DateTime dtFrom, DateTime dtTo, string u_ContactNumber, string u_CategoryCode, string Status, string u_Description, string password, bool isUpdate, int surveylogin, int adminlogin, int weighmentlogin)
        {

            data.Clear();
            TableName = "Users";
            data.Add("u_code", code, true);
            data.Add("u_name", name);
            data.Add("u_hname", hindiname);
           // data.Add("u_ContactNumber", u_ContactNumber);
            data.Add("u_CategoryCode", u_CategoryCode);
            data.Add("Status", Status);
            data.Add("u_Description", u_Description);
           // data.Add("u_password", password);
            data.Add("u_surveyor_login", surveylogin.ToString());
            string fromDate = "01/01/1900";
            if (dtFrom.Date != new DateTime().Date)
            {
                fromDate = dtFrom.ToString("MM/dd/yyyy");
            }
            data.Add("u_valid_From", fromDate);
            string ToDate = "01/01/1900";
            if (dtTo.Date != new DateTime().Date)
            {
                ToDate = dtTo.ToString("MM/dd/yyyy");
            }
            data.Add("u_valid_to", ToDate);
            data.Add("u_admin_login", adminlogin.ToString());
            data.Add("u_centre_login", weighmentlogin.ToString());
            data.Add("up_by", Constr.currentuser);
            data.Add("up_Date", true);
        }

        public bool UpdateUserLogin(string userid,string computerid,string ip)
        {
            data.Clear();
            data.Add("u_code",userid,true);
            data.Add("cr_login_status","1");
            data.Add("computer_id",computerid);
            data.Add("ip",ip);
            return update();
        }
        public void start(string code)
        {
            data.Clear();  
            TableName = "Users";  
            data.Add("u_code", code, true);  
            

        }
        public void officerstart(string code,string Name)
        {
            TableName = "Officer_Category";  
            data.Clear();  
            data.Add("OC_ID", code, true);  
            data.Add("OC_NAME", Name);  
        }

        public DataRow get_single_record(string code)
        {
            //
            string query = "Select  u_code, u_name,u_surveyor_login,u_admin_login,u_centre_login, u_hname, u_ContactNumber,u_CategoryCode,Status, u_Description,OC_Name,u_password,convert(varchar,u_valid_From,103) u_valid_From, convert(varchar,u_valid_to,103) u_valid_to from Users left outer join Officer_Category on Users.u_CategoryCode=Officer_Category.OC_ID where u_code=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }
        public DataRow get_single_record_Officer_Category(string code)
        {
            string query = " Select OC_ID,OC_NAME from dbo.Officer_Category where OC_ID=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }

        public string GetClerkName(string clerkcode)
        {
            /// to get clerk name from user table 
            /// created => 2016-9-15
            /// 
            return get_text_data("select u_name from users where u_code=@ucode and u_centre_login=1", Parameter("ucode", clerkcode));
        }

        public string GetDivisionIncharge(string ClerkCode)
        {
            return get_text_data("Select u_name from Users u join Officer_Category c on u.u_CategoryCode=c.OC_ID where c.OC_Name='Division Incharge' and   u.u_code=" + ClerkCode + "");  
        }

        public string GetZoneOfficerName(string Code)
        {
            return get_text_data("Select u_name from Users u join Officer_Category c on u.u_CategoryCode=c.OC_ID where c.OC_Name='Zonal Incharge' and   u.u_code=" + Code + "");  
        }

        public string GetUserName(string clerkcode)
        {
            /// to get clerk name from user table 
            /// created => 2016-10-20
            /// 
            return get_text_data("select u_name from users where u_code=@ucode", Parameter("ucode", clerkcode));
        }

        public DataTable GetClerk(string ClerkCode)
        {
            return get_data_set("select u_code,u_name,u_password,u_surveyor_login from users where u_surveyor_login=1  and u_code=@ucode", Parameter("ucode", ClerkCode)).Tables[0];
        }


        internal bool IsUserExist(string user)
        {
            try
            {
                if(Convert.ToInt32(get_text_data("select count(u_code) from users where u_code=@user",Parameter("user",user)))>0)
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

        public DataTable GetClerksUIDPass()
        {
            return get_data_set("select u_code,u_name,u_password,u_surveyor_login from users where u_surveyor_login=1").Tables[0];
        }
    }
}
