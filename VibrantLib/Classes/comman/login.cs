using System;
using System.Data;
using VibrantLib.Classes.oracle;

namespace VibrantLib.Classes.comman
{
    public class login:Comman
    {
        public login()
        {
            TableName = "UserDatabases";
        }
        #region object

        //connection 
       // efconn db = new efconn();

        #endregion 


        public string getpassword(string userid)
        {
            //return db.view_users.Where(w => w.u_code == Convert.ToInt32(userid) && w.OC_Name == "user").Select(s => s.u_password).FirstOrDefault();
            return get_text_data("select u_password from view_users where u_code=@user and oc_name='users' and status=1", Parameter("user", userid));
            
        }
        public DataTable GetPass(string userid)
        {
            try
            {
                //return get_data_set("Select u_password from Users join Officer_Category  on u_CategoryCode = OC_ID  where u_Code=@user and oc_name='users'  and status=1", Parameter("user", userid)).Tables[0];
                return OracleDb.get_Table("SELECT PASSWD3,CAST(VALIDITY_DATE AS DATE)VALIDITY_DATE,GETDATE() CURDATE,ISLogin,Machine,USER_LOGIN,isactive,USER_NAME FROM VIBUSERS where upper(USER_LOGIN)='" + userid.ToUpper()+ "'",Constr.Mainconstr);
            }
            catch (Exception ex)
            {
            
            }
            return null;
        }


        public DataTable GetSeason(string userid)
        {
            try
            {
                return get_data_set("if exists (select Distinct Season from Databases where id in(select DatabaseId from userdatabases where UserId = @user)) begin select Distinct Id, Season,lastdb from Databases where id in(select DatabaseId from userdatabases where UserId = @user) order by  lastdb desc end else begin 	select Id, Season,lastdb from Databases order by  ID desc end", Parameter("user", userid)).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return null;
        }


        public string getusername(string userid)
        {           
           return OracleDb.get_String("sELECT user_name FROM VIBUSERS where upper(USER_LOGIN)='" + userid.ToUpper() + "'",Constr.Mainconstr);
        }
        //public void UpdateLastLoginTime(string userid)
        //{
        //   OracleDb.get_String("UPDATE VIBUSERS SET LAST_LOGIN_DATE=SYSDATE WHERE  upper(USER_LOGIN)='" + userid.ToUpper() + "'", Constr.Mainconstr);
        //}

        public DataSet GetSeason()
        {
           // return get_data_set("Select Season from Databases order by Season desc");
            return OracleDb.get_Dataset("Select '2020-2021' as Season from dual", Constr.Mainconstr);
        }


        public string getuserna(string userid)
        {
            return get_text_data_mainDB("select u_name from users where u_code=@user ", Parameter("user", userid));
        }

        public DataSet GetSeason1()
        {
            return get_data_set_mainDB("Select id, Season from Databases order by Season desc");
        }

        public void start(string p1, string p2)
        {
            data.Clear();
            data.Add("UserId", p1);
            data.Add("DatabaseId", p2);
          
        }
    }
}
