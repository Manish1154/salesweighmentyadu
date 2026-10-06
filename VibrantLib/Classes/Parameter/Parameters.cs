using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VibrantLib.Model;

namespace VibrantLib.Classes.Parameter
{
    public class Parameters
    {
        #region objects
        efconn db = new efconn();
        #endregion

        public List<parameter> GetParametersList()
        {
            try
            {
                var parameterslist = db.parameters.ToList();
                return parameterslist;
            }
            catch (Exception ex)
            {
                utility.utility.LibraryErrorMsg = ex.Message;
                return null;
            }
        }

        public bool DeleteParameter(object id)
        {
            try
            {
                if (id != null)
                {
                    var parameter = db.parameters.Where(w => w.id.ToString() == id.ToString()).FirstOrDefault();
                    db.parameters.Remove(parameter);
                    if (db.SaveChanges() > 0)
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
                utility.utility.LibraryErrorMsg = ex.Message;
                return false;
            }
        }

        public bool SaveParameter(string name, string discription, int valuetype, double numaric, bool boolean, string str, DateTime date)
        {
            try
            {
                db.parameters.Add(new parameter()
                {
                    name = name,
                    discription = discription,
                    valuetype = (byte)valuetype,
                    numaricvalue = (decimal)numaric,
                    booleanvalue = boolean,
                    stringvalue = str,
                    datevalue = date,
                    status=true,
                    unit=(byte)Constr.Unit,
                    cr_by = Constr.user.u_code,
                    cr_date = Constr.getDateTime()
                });
                if (db.SaveChanges() > 0)
                {
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                utility.utility.LibraryErrorMsg = ex.Message;
                return false;
            }
        }

        public bool UpdateParameter(string ID, string discription, int valuetype, double numaric, bool boolean, string str, DateTime date)
        {
            try
            {
                parameter Parameter=db.parameters.Where(w=>w.id.ToString()==ID).FirstOrDefault();

                if(Parameter.id.ToString()==ID)
                {
                    Parameter.discription = discription;
                    Parameter.valuetype = (byte)valuetype;
                    Parameter.numaricvalue = (decimal)numaric;
                    Parameter.booleanvalue = boolean;
                    Parameter.stringvalue = str;
                    Parameter.datevalue = date;

                    db.SaveChanges();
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

        public parameter GetParameter(string ID)
        {
            try
            {
                parameter param = db.parameters.Where(w => w.id.ToString() == ID).First();
                if(param!=null)
                {
                    return param;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                utility.utility.LibraryErrorMsg = "erro :" + ex.Message;
                return null;
            }
        }
    }
}
