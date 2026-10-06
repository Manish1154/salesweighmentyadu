using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Model;

namespace VibrantLib.Classes
{
    public class UserDatabases:comman.Comman
    {

        internal MDatabase GetActiveDatabaseForUser(string dbdid)
        {
            try
            {
                MDatabase mdb;
                string query = "select ServerIP,DatabaseName,UserName,Password from Databases d where Id=@dbdid";//and IsDefault=1
                DataRow userdb = get_data_row(query, Parameter("dbdid", dbdid));
                if(userdb!=null && userdb.ItemArray.Count()>0)
                {
                    // then this will database of user
                   return  mdb = new MDatabase()
                    {
                        Server = userdb["ServerIP"].ToString(),
                        Database = userdb["DatabaseName"].ToString(),
                        UserID = userdb["UserName"].ToString(),
                        Password = (byte[])userdb["Password"]
                    };
                }
                //else
                //{
                //    // then get database from database tables which will default for all
                //    query = "select ServerIP,DatabaseName,UserName,Password from Databases where Lastdb=1";
                //    userdb = get_data_row(query);
                //    if (userdb != null && userdb.ItemArray.Count() > 0)
                //    {
                //        // then this will database of user
                //        return mdb = new MDatabase()
                //        {
                //            Server = userdb["ServerIP"].ToString(),
                //            Database = userdb["DatabaseName"].ToString(),
                //            UserID = userdb["UserName"].ToString(),
                //            Password = (byte[])userdb["Password"]
                //        };
                //    }
                    
                //}
                else
                {
                    utility.utility.LibraryErrorMsg = "Contact to service Department to manage database";
                    return null;
                }

            }
            catch (Exception ex)
            {
                utility.utility.LibraryErrorMsg = ex.Message;
                return null;
            }
        }

        //internal MDatabase GetActiveSeasonForUser(string user)
        //{
        //    try
        //    {
        //        MDatabase mdb;
        //        string query = "select Season,ServerIP,DatabaseName,UserName,Password from userDatabases ud join Databases d on d.ID=ud.DatabaseID where userid=@user " ;//and IsDefault=1";
        //        DataRow userdb = get_data_row(query, Parameter("user", user));
        //        if (userdb != null && userdb.ItemArray.Count() > 0)
        //        {
        //            // then this will database of user
        //            return mdb = new MDatabase()
        //            {
        //                Server = userdb["ServerIP"].ToString(),
        //                Database = userdb["DatabaseName"].ToString(),
        //                UserID = userdb["UserName"].ToString(),
        //                Password = (byte[])userdb["Password"]
        //            };
        //        }
        //        else
        //        {
        //            // then get database from database tables which will default for all
        //            query = "Select Season from Databases order by Season desc ";
        //            userdb = get_data_row(query);
        //            if (userdb != null && userdb.ItemArray.Count() > 0)
        //            {
        //                // then this will database of user
        //                return mdb = new MDatabase()
        //                {
        //                    Server = userdb["ServerIP"].ToString(),
        //                    Database = userdb["DatabaseName"].ToString(),
        //                    UserID = userdb["UserName"].ToString(),
        //                    Password = (byte[])userdb["Password"]
        //                };
        //            }
        //            else
        //            {
        //                utility.utility.LibraryErrorMsg = "Contact to service Department to manage database";
        //                return null;
        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        utility.utility.LibraryErrorMsg = ex.Message;
        //        return null;
        //    }
        //}

        public MDatabase GetActiveSeasonForUser(string user)
        {
            try
            {
                MDatabase mdb;
                string query = "select Season,ServerIP,DatabaseName,UserName,Password from userDatabases ud join Databases d on d.ID=ud.DatabaseID where userid=@user ";//and IsDefault=1";
                DataRow userdb = get_data_row(query, Parameter("user", user));
                if (userdb != null && userdb.ItemArray.Count() > 0)
                {
                    // then this will database of user
                    return mdb = new MDatabase()
                    {
                        Season = userdb["Season"].ToString(),
                        Server = userdb["ServerIP"].ToString(),
                        Database = userdb["DatabaseName"].ToString(),
                        UserID = userdb["UserName"].ToString(),
                        Password = (byte[])userdb["Password"]
                    };
                }
                else
                {
                    // then get database from database tables which will default for all
                    query = "Select Season from Databases order by Season desc ";
                    userdb = get_data_row(query);
                    if (userdb != null && userdb.ItemArray.Count() > 0)
                    {
                        // then this will database of user
                        return mdb = new MDatabase()
                        {
                            Season = userdb["Season"].ToString(),
                            Server = userdb["ServerIP"].ToString(),
                            Database = userdb["DatabaseName"].ToString(),
                            UserID = userdb["UserName"].ToString(),
                            Password = (byte[])userdb["Password"]
                        };
                    }
                    else
                    {
                        utility.utility.LibraryErrorMsg = "Contact to service Department to manage database";
                        return null;
                    }
                }

            }
            catch (Exception ex)
            {
                utility.utility.LibraryErrorMsg = ex.Message;
                return null;
            }
        }
       
        public List<MDatabase> GetSeasonForUserList(string user)
        {
            try
            {
                ConIndex = 1;
                List<MDatabase> mdb=new List<MDatabase>();
                string query = "select Season,ServerIP,DatabaseName,UserName,Password from userDatabases ud join Databases d on d.ID=ud.DatabaseID where userid=@user ";//and IsDefault=1";
                DataSet userdblist = get_data_set(query, Parameter("user", user));
                if (userdblist != null && userdblist.Tables[0].Rows.Count > 0)
                {
                    // then this will database of user

                    return mdb = userdblist.Tables[0].AsEnumerable().Select(row => new MDatabase
                    {
                        Season = row["Season"].ToString(),
                        Server = row["ServerIP"].ToString(),
                        Database = row["DatabaseName"].ToString(),
                        UserID = row["UserName"].ToString(),
                        Password = (byte[])row["Password"]
                    }).ToList(); 
                }
                else
                {
                    // then get database from database tables which will default for all
                    query = "Select Season,ServerIP,DatabaseName,UserName,Password from Databases order by Season desc ";
                    userdblist = get_data_set(query);
                    if (userdblist != null && userdblist.Tables[0].Rows.Count > 0)
                    {
                        // then this will database of user
                        return mdb = userdblist.Tables[0].AsEnumerable().Select(row => new MDatabase
                        {
                            Season = row["Season"].ToString(),
                            Server = row["ServerIP"].ToString(),
                            Database = row["DatabaseName"].ToString(),
                            UserID = row["UserName"].ToString(),
                            Password = (byte[])row["Password"]
                        }).ToList(); 
                    }
                    else
                    {
                        utility.utility.LibraryErrorMsg = "Contact to service Department to manage database";
                        return null;
                    }
                }

            }
            catch (Exception ex)
            {
                utility.utility.LibraryErrorMsg = ex.Message;
                return null;
            }
        }
    }
}
