using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using VibrantLib.Classes;
using VibrantLib.Classes.comman;
using VibrantLib;
using sql_san;

namespace VibrantLib.Parameters
{
    [AttributeUsage(AttributeTargets.Property)]
    public class parameter : Attribute
    {
        public string DatabaseKey { get; set; }
        public string DefaultValue { get; set; }
        public string Description { get; set; }
        public string Group { get; set; }
    }
    public class paramvalue : parameter
    {
        public string PropertyName { get; set; }
        public Type DataType { get; set; }
        public int IntValue { get; set; }
        public string StringValue { get; set; }
        public bool BoolValue { get; set; }
        public DateTime DatetimeValue { get; set; }
    }
    public class ControlParameters : Comman
    {


        #region properties


        [parameter(DatabaseKey = "smsonsurvey", DefaultValue = "0", Group = "survey")]
        public bool SmsOnSurvey { get; set; }

        [parameter(DatabaseKey = "LockLogin", DefaultValue = "0", Group = "survey")]
        public bool LockLoginSurvey { get; set; }

        [parameter(DatabaseKey = "SIMReq", DefaultValue = "0", Group = "survey hht")]
        public bool SIMReqonSurvey { get; set; }

        [parameter(DatabaseKey = "AutoFTP", DefaultValue = "0", Group = "survey hht")]
        public bool AutoFTPSurvey { get; set; }

        [parameter(DatabaseKey = "GMobNo", DefaultValue = "0", Group = "survey hht")]
        public bool GrowerMobNo { get; set; }

        [parameter(DatabaseKey = "SurClerk", DefaultValue = "1", Group = "survey hht")]
        public bool SurClerk { get; set; }

        [parameter(DatabaseKey = "SocClerk", DefaultValue = "0", Group = "survey hht")]
        public bool SocClerk { get; set; }

        [parameter(DatabaseKey = "AnSpaces", DefaultValue = "00", Group = "survey hht")]
        public string AnSpaces { get; set; }

        [parameter(DatabaseKey = "StopSurvey", DefaultValue = "0", Group = "survey hht")]
        public bool StopSurvey { get; set; }

        [parameter(DatabaseKey = "SiteCode", DefaultValue = "111010", Group = "survey hht")]
        public string SiteCode { get; set; }

        [parameter(DatabaseKey = "StartHr", DefaultValue = "04", Group = "survey hht")]
        public string StartHr { get; set; }

        [parameter(DatabaseKey = "StopHr", DefaultValue = "23", Group = "survey hht")]
        public string StopHr { get; set; }

        [parameter(DatabaseKey = "Online", DefaultValue = "2", Group = "survey hht")]
        public bool Online { get; set; }

        [parameter(DatabaseKey = "FTPAddr", DefaultValue = "122.160.148.013", Group = "survey hht")]
        public string FTPAddr { get; set; }

        [parameter(DatabaseKey = "FTPUsrNm", DefaultValue = "kumbhi", Group = "survey hht")]
        public string FTPUsrName { get; set; }

        [parameter(DatabaseKey = "FTPPWD", DefaultValue = "kumbhi123", Group = "survey hht")]
        public string FTPPassword { get; set; }

        [parameter(DatabaseKey = "StaticIP", DefaultValue = "059.145.161.209", Group = "survey hht")]
        public string StaticIP { get; set; }

        [parameter(DatabaseKey = "StaticPort", DefaultValue = "5000", Group = "survey hht")]
        public string StaticPort { get; set; }

        [parameter(DatabaseKey = "URL", DefaultValue = "", Group = "survey hht")]
        public string URL { get; set; }

        [parameter(DatabaseKey = "HideArea", DefaultValue = "0", Group = "survey hht")]
        public bool HideArea { get; set; }

        [parameter(DatabaseKey = "GPSPts", DefaultValue = "1", Group = "survey hht")]
        public bool GPSPts { get; set; }

        [parameter(DatabaseKey = "ShareInPer", DefaultValue = "1", Group = "survey hht")]
        public bool ShareInPer { get; set; }

        [parameter(DatabaseKey = "100PerShare", DefaultValue = "0", Group = "survey hht")]
        public bool HunPerShare { get; set; }

        [parameter(DatabaseKey = "MinLen", DefaultValue = "005", Group = "survey hht")]
        public string MinLen { get; set; }

        [parameter(DatabaseKey = "MaxLen", DefaultValue = "450", Group = "survey hht")]
        public string MaxLen { get; set; }

        [parameter(DatabaseKey = "SidediffPer", DefaultValue = "00", Group = "survey hht")]
        public string SidediffPer { get; set; }

        [parameter(DatabaseKey = "MobOprCd", DefaultValue = "1", Group = "survey hht")]
        public bool MobOprCd { get; set; }

        [parameter(DatabaseKey = "GetPlantMethod", DefaultValue = "1", Group = "survey hht")]
        public bool GetPlantMethod { get; set; }

        [parameter(DatabaseKey = "GetCropCond", DefaultValue = "1", Group = "survey hht")]
        public bool GetCropCond { get; set; }

        [parameter(DatabaseKey = "GetDisease", DefaultValue = "1", Group = "survey hht")]
        public bool GetDisease { get; set; }

        [parameter(DatabaseKey = "GetSocClerk", DefaultValue = "0", Group = "survey hht")]
        public bool GetSocClerk { get; set; }

        [parameter(DatabaseKey = "GetPlntDate", DefaultValue = "1", Group = "survey hht")]
        public bool GetPlntDate { get; set; }

        [parameter(DatabaseKey = "GetIrrigation", DefaultValue = "0", Group = "survey hht")]
        public bool GetIrrigation { get; set; }

        [parameter(DatabaseKey = "GetSoilType", DefaultValue = "0", Group = "survey hht")]
        public bool GetSoilType { get; set; }

        [parameter(DatabaseKey = "GetLandType", DefaultValue = "0", Group = "survey hht")]
        public bool GetLandType { get; set; }

        [parameter(DatabaseKey = "GetBorderCrop", DefaultValue = "1", Group = "survey hht")]
        public bool GetBorderCrop { get; set; }

        [parameter(DatabaseKey = "GetPlotType", DefaultValue = "1", Group = "survey hht")]
        public bool GetPlotType { get; set; }

        [parameter(DatabaseKey = "GetGashtiNo", DefaultValue = "0", Group = "survey hht")]
        public bool GetGashtiNo { get; set; }

        [parameter(DatabaseKey = "GetFortNo", DefaultValue = "0", Group = "survey hht")]
        public bool GetFortNo { get; set; }

        [parameter(DatabaseKey = "GetInterCrop", DefaultValue = "0", Group = "survey hht")]
        public bool GetInterCrop { get; set; }

        [parameter(DatabaseKey = "SMSRecMobNo", DefaultValue = "918173002968", Group = "survey hht")]
        public string SMSRecMobNo { get; set; }

        [parameter(DatabaseKey = "Plant", DefaultValue = "0", Group = "survey hht")]
        public bool Plant { get; set; }

        [parameter(DatabaseKey = "Ratoon1", DefaultValue = "1", Group = "survey hht")]
        public bool Ratoon1 { get; set; }

        [parameter(DatabaseKey = "Ratoon2", DefaultValue = "3", Group = "survey hht")]
        public bool Ratoon2 { get; set; }

        [parameter(DatabaseKey = "Autumn", DefaultValue = "2", Group = "survey hht")]
        public bool Autumn { get; set; }

        [parameter(DatabaseKey = "FTPHr1", DefaultValue = "08", Group = "survey hht")]
        public string FTPHr1 { get; set; }

        [parameter(DatabaseKey = "FTPHr2", DefaultValue = "12", Group = "survey hht")]
        public string FTPHr2 { get; set; }

        [parameter(DatabaseKey = "FTPHr3", DefaultValue = "14", Group = "survey hht")]
        public string FTPHr3 { get; set; }

        [parameter(DatabaseKey = "FTPHr4", DefaultValue = "17", Group = "survey hht")]
        public string FTPHr4 { get; set; }

        [parameter(DatabaseKey = "McCd", DefaultValue = "001", Group = "survey hht")]
        public string McCd { get; set; }

        [parameter(DatabaseKey = "IsXML", DefaultValue = "0", Group = "survey hht")]
        public bool IsXML { get; set; }

        [parameter(DatabaseKey = "SiteNm1", DefaultValue = "", Group = "survey hht")]
        public string SiteNm1 { get; set; }

        [parameter(DatabaseKey = "SiteNm2", DefaultValue = "", Group = "survey hht")]
        public string SiteNm2 { get; set; }

        [parameter(DatabaseKey = "tokentogross", DefaultValue = "10", Group = "weighment token")]
        public int TokenToGross { get; set; }

        [parameter(DatabaseKey = "grosstotare", DefaultValue = "10", Group = "weighment tare")]
        public int GrossToTare { get; set; }

        [parameter(DatabaseKey = "Unit", DefaultValue = "1", Group = "company")]
        public int Unit { get; set; }

        [parameter(DatabaseKey = "Gross To Gross", DefaultValue = "2", Group = "weighment gross")]
        public int GrossToGross { get; set; }

        [parameter(DatabaseKey = "Unit Name", DefaultValue = "Sugar Mill", Group = "company")]
        public string UnitName { get; set; }

        [parameter(DatabaseKey = "Security", DefaultValue = "0", Group = "company")]
        public int Security { get; set; }

        [parameter(DatabaseKey = "TDS", DefaultValue = "1", Group = "company")]
        public int Tds { get; set; }

        [parameter(DatabaseKey = "Security For Trans", DefaultValue = "0", Group = "company")]
        public int SecurityforTrans { get; set; }

        [parameter(DatabaseKey = "canesupplylimit", DefaultValue = "5000.00", Group = "weighment token")]
        public int CaneSupplyLimit { get; set; }

        [parameter(DatabaseKey = "UnknownGrowerCode", DefaultValue = "99999", Group = "survey")]
        public int UnknownGrowerCode { get; set; }


        [parameter(DatabaseKey = "addpurchyaccordingtomode", DefaultValue = "0", Group = "calender")]
        public bool LastPurchyAccordingToMode { get; set; }

        [parameter(DatabaseKey = "IssueLastPurchyAccordingMode", DefaultValue = "0", Group = "calender")]
        public bool IssueLastPurchyAccordingMode { get; set; }

        [parameter(DatabaseKey = "calonloadtable", DefaultValue = "0", Group = "calender")]
        public bool CalenderOnLoadTable { get; set; }

        [parameter(DatabaseKey = "calendertype", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public int CalenderType { get; set; }

        [parameter(DatabaseKey = "fortnight", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public int FortNight { get; set; }

        [parameter(DatabaseKey = "column", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public int Column { get; set; }
        [parameter(DatabaseKey = "factoryavgsupply", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public int FactoryAvgSupply { get; set; }
        [parameter(DatabaseKey = "purchyonmode", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public bool PurchyOnMode { get; set; }
        [parameter(DatabaseKey = "minquantalpurchy", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public int MinQuantalPurchy { get; set; }
        [parameter(DatabaseKey = "standerspurchyweight", DefaultValue = "20", Group = "calender", Description = "Balence Calender")]
        public int StandardPurchyWeight { get; set; }
        [parameter(DatabaseKey = "activesccalendar", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public bool ActiveScCalendar { get; set; }
        [parameter(DatabaseKey = "activeFFcalendar", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public bool ActiveFFCalendar { get; set; }
        [parameter(DatabaseKey = "smallgroweronpurchy", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public bool SmallGrowerOnPurchy { get; set; }
        [parameter(DatabaseKey = "smallgrowerpurchyquantal", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public int SmallGrowerPurchyQuantal { get; set; }
        [parameter(DatabaseKey = "ratoonwithautumn", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public bool RatoonWithAutumn { get; set; }
        [parameter(DatabaseKey = "scsmallgrower", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public bool ScSmallGrower { get; set; }
        [parameter(DatabaseKey = "ffsmallgrower", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public bool FFSmallGrower { get; set; }
        [parameter(DatabaseKey = "partipercent", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public int PartiPercent { get; set; }
        [parameter(DatabaseKey = "partiipercent", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public int PartiiPercent { get; set; }
        [parameter(DatabaseKey = "sattaongrater", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public bool SattaOnGrater { get; set; }
        [parameter(DatabaseKey = "smallgrowercriterianame", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public string SmallGrowerCriteriaName { get; set; }
        [parameter(DatabaseKey = "maxtotpurchy", DefaultValue = "12", Group = "calender", Description = "Balence Calender")]
        public int MaxTotalPurchy { get; set; }

        [parameter(DatabaseKey = "dayno", DefaultValue = "7", Group = "calender", Description = "Balence Calender")]
        public int DayNo { get; set; }
        [parameter(DatabaseKey = "gapforcolumnmarking", DefaultValue = "8", Group = "calender", Description = "Balence Calender")]
        public int GapForColumnMarking { get; set; }

        [parameter(DatabaseKey = "earlynotgraterthen", DefaultValue = "50", Group = "calender", Description = "Balence Calender")]
        public int EarlyNotGraterThen { get; set; }

        [parameter(DatabaseKey = "earlycaseerearlyto", DefaultValue = "1", Group = "calender", Description = "Balence Calender")]
        public int EarlycaseerEarlyto { get; set; }
        [parameter(DatabaseKey = "earlycaseerratoonto", DefaultValue = "1", Group = "calender", Description = "Balence Calender")]
        public int EarlycaseerRatoonto { get; set; }
        [parameter(DatabaseKey = "earlycaseeaealyto", DefaultValue = "1", Group = "calender", Description = "Balence Calender")]
        public int EarlycaseeaEarlyto { get; set; }
        [parameter(DatabaseKey = "earlycaseeaautumnto", DefaultValue = "2", Group = "calender", Description = "Balence Calender")]
        public int EarlycaseeaAutumnto { get; set; }

        [parameter(DatabaseKey = "earlycaseepealyto", DefaultValue = "1", Group = "calender", Description = "Balence Calender")]
        public int EarlycaseepEarlyto { get; set; }
        [parameter(DatabaseKey = "earlycaseepplantto", DefaultValue = "3", Group = "calender", Description = "Balence Calender")]
        public int EarlycaseepPlantto { get; set; }

        [parameter(DatabaseKey = "earlycaseprioritywisesepration", DefaultValue = "1", Group = "calender", Description = "Balence Calender")]
        public bool EarlycasePriorityWiseSepration { get; set; }

        [parameter(DatabaseKey = "ratooncaseonlyratoonsatta", DefaultValue = "0", Group = "calender", Description = "Balence Calender")]
        public bool RatoonCaseOnlyRatoonSatta { get; set; }
        [parameter(DatabaseKey = "ratooncaseratoonpercent", DefaultValue = "60", Group = "calender", Description = "Balence Calender")]
        public int RatoonCaseRatoonPercent { get; set; }

        [parameter(DatabaseKey = "ratooncaseonbonding", DefaultValue = "1", Group = "calender", Description = "Balence Calender")]
        public bool RatoonCaseOnBonding { get; set; }
        [parameter(DatabaseKey = "ratooncaseprioritywisesepration", DefaultValue = "1", Group = "calender", Description = "Balence Calender")]
        public bool RatoonCasePriorityWiseSepration { get; set; }

        [parameter(DatabaseKey = "ratooncaseerearlyto", DefaultValue = "1", Group = "calender", Description = "Balence Calender")]
        public int ratooncaseerearlyto { get; set; }
        [parameter(DatabaseKey = "ratooncaseerratoonto", DefaultValue = "1", Group = "calender", Description = "Balence Calender")]
        public int ratooncaseerratoonto { get; set; }
        [parameter(DatabaseKey = "ratooncasegrgenralto", DefaultValue = "2", Group = "calender", Description = "Balence Calender")]
        public int ratooncasegrgenralto { get; set; }
        [parameter(DatabaseKey = "ratooncasegrratoonto", DefaultValue = "1", Group = "calender", Description = "Balence Calender")]
        public int ratooncasegrratoonto { get; set; }

        [parameter(DatabaseKey = "ratooncaserrrejectto", DefaultValue = "3", Group = "calender", Description = "Balence Calender")]
        public int ratooncaserrrejectto { get; set; }
        [parameter(DatabaseKey = "ratooncaserrratoonto", DefaultValue = "1", Group = "calender", Description = "Balence Calender")]
        public int ratooncaserrratoonto { get; set; }

        [parameter(DatabaseKey = "earlyconditionrunfirst", DefaultValue = "1", Group = "calender", Description = "Balence Calender")]
        public bool EarlyConditionRunFirst { get; set; }
        [parameter(DatabaseKey = "earlyratoonrunonebyone", DefaultValue = "1", Group = "calender", Description = "Balence Calender")]
        public bool EarlyRatoonRunOneByOne { get; set; }

        [parameter(DatabaseKey = "asnewmemberonzerotwosupply", DefaultValue = "1", Group = "basicquota", Description = "Balence Calender")]
        public bool asnewmemberonzerotwosupply { get; set; }




        #endregion

        #region Method

        public ControlParameters()
        {
            TableName = "parameters";
        }
        public string GetDatabaseKey(string key)
        {

            string ColumnName = "";
            PropertyInfo p = typeof(ControlParameters).GetProperty(key);
            if (p.GetCustomAttributes(false).Count() > 0)
            {
                foreach (Attribute attr in p.GetCustomAttributes(false))
                {
                    parameter param = (parameter)attr;
                    ColumnName = param.DatabaseKey;
                }
            }
            else
            {
                ColumnName = key;
            }
            return ColumnName;
        }
        public object GetPropertyDatabaseValue(string key)
        {
            string ColumnName = "";
            PropertyInfo p = typeof(ControlParameters).GetProperty(key);
            foreach (Attribute attr in p.GetCustomAttributes(false))
            {
                parameter param = (parameter)attr;
                ColumnName = param.DatabaseKey;


                DataRow keyvalue = get_data_row("select valuetype,numaricvalue,booleanvalue,stringvalue,datevalue from " + TableName + " where name='" + ColumnName + "'");
                int valuetype = 0;
                int.TryParse(keyvalue["valuetype"].ToString(), out valuetype);

                switch (valuetype)
                {
                    case 1:
                        return keyvalue["numaricvalue"];

                    case 2:
                        return keyvalue["booleanvalue"];

                    case 3:
                        return keyvalue["stringvalue"];

                    case 4:
                        return keyvalue["datevalue"];

                    default:
                        break;
                }
                break;
            }
            return "";
        }
        public object GetPropertyDatabaseValues(List<string> keys)
        {
            ControlParameters ctrparams = new ControlParameters();
            string ColumnName = "";
            foreach (string key in keys)
            {
                PropertyInfo p = typeof(ControlParameters).GetProperty(key);
                foreach (Attribute attr in p.GetCustomAttributes(false))
                {
                    parameter param = (parameter)attr;

                    ColumnName = param.DatabaseKey;


                    DataRow keyvalue = get_data_row("select valuetype,numaricvalue,booleanvalue,stringvalue,datevalue from " + TableName + " where name='" + ColumnName + "'");
                    int valuetype = (int)keyvalue["valuetype"];

                    switch (valuetype)
                    {
                        case 1:
                            return keyvalue["numaricvalue"];

                        case 2:
                            return keyvalue["booleanvalue"];

                        case 3:
                            return keyvalue["stringvalue"];

                        case 4:
                            return keyvalue["datevalue"];

                        default:
                            break;
                    }
                    break;
                }
            }

            return "";
        }
        public void Initialize()
        {
            DataTable dt = get_data_set(@"select id, name, discription, valuetype, numaricvalue, booleanvalue, stringvalue, datevalue, cr_by, cr_date, status, unit from parameters").Tables[0];
            List<Model.parameter> dbparameters = dt.AsEnumerable().Select(s => new Model.parameter()
            {
                id = (int)s["id"],
                name = (string)s["name"],
                discription = (string)s["discription"],
                valuetype = (byte)s["valuetype"],
                numaricvalue = (decimal)s["numaricvalue"],
                booleanvalue = (bool)s["booleanvalue"],
                stringvalue = (string)s["stringvalue"],
                datevalue = (DateTime)(s["datevalue"].ToString().Trim() == "" ? new DateTime(1900, 01, 01).ToShortDateString() : s["datevalue"]),
                cr_by = (short)s["cr_by"],
                cr_date = (DateTime)s["cr_date"],
                status = (bool)s["status"],
                unit = (byte)s["unit"]
            }).ToList();

            List<Model.parameter> newparameters = new List<Model.parameter>();

            PropertyInfo[] parray = typeof(ControlParameters).GetProperties();
            foreach (PropertyInfo p in parray)
            {
                foreach (Attribute attr in p.GetCustomAttributes(false))
                {
                    parameter param = (parameter)attr;
                    string rowkey = param.DatabaseKey;
                    if (dbparameters.Where(w => w.name == rowkey).Count() <= 0)
                    {
                        Model.parameter new_parameter = new Model.parameter()
                        {
                            name = rowkey,
                            discription = "Auto Genrated",
                            cr_by = 0,
                            cr_date = DateTime.Now,
                            status = true,
                            unit = 1,
                            numaricvalue = 0,
                            booleanvalue = false,
                            datevalue = new DateTime(1900, 01, 01),
                            stringvalue = ""
                        };

                        string rowdefaultvalue = param.DefaultValue;
                        byte valuetype = 0;
                        if (p.PropertyType == typeof(int) || p.PropertyType == typeof(decimal) || p.PropertyType == typeof(float))
                        {
                            new_parameter.valuetype = 1;
                            decimal value = 0;
                            decimal.TryParse(param.DefaultValue, out value);
                            new_parameter.numaricvalue = value;
                        }
                        else if (p.PropertyType == typeof(bool))
                        {
                            new_parameter.valuetype = 2;
                            bool value = param.DefaultValue == "1" ? true : false;
                            new_parameter.booleanvalue = value;
                        }
                        else if (p.PropertyType == typeof(string))
                        {
                            new_parameter.valuetype = 3;
                            string value = param.DefaultValue;
                            new_parameter.stringvalue = value;
                        }
                        else if (p.PropertyType == typeof(DateTime))
                        {
                            new_parameter.valuetype = 4;
                            DateTime value;
                            DateTime.TryParse(param.DefaultValue, out value);
                            new_parameter.datevalue = value;
                        }

                        newparameters.Add(new_parameter);
                        break;
                    }

                }
            }
            DataTable checkvalue = newparameters.AsDataTable();
            // bulk insert
            BulkInsert(checkvalue);


        }

        
        #endregion


    }
    public class ParamUpdate
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }

    public static class ParameterExtensions
    {
        private static readonly string expressionCannotBeNullMessage = "The expression cannot be null.";
        private static readonly string invalidExpressionMessage = "Invalid expression.";

        public static List<parameter> GetParameterFullValues<T>(this T instance, string groupname) where T : ControlParameters
        {
            try
            {
                List<parameter> paramlist = new List<parameter>();
                PropertyInfo[] allproperty = instance.GetType().GetProperties();
                //var values = allproperty.Where(s => ((PropertyInfo)((s.GetCustomAttributes(false)).Where(sc => ((parameter)sc).Group != null & ((parameter)sc).Group.Contains(groupname)))).Name==s.Name);
                foreach (PropertyInfo p in allproperty)
                {
                    //var values = p.GetCustomAttributes(false).Where(w => ((parameter)w).Group != null & ((parameter)w).Group.Contains(groupname));
                    foreach (Attribute attr in p.GetCustomAttributes(false))
                    {
                        parameter para = (parameter)attr;
                        if (para.Group != null && para.Group.Contains(groupname))
                        {
                            paramlist.Add(para);
                        }
                    }

                }

                return paramlist;
            }
            catch (Exception ex)
            {
                // 
                return null;
            }
        }
        public static object GetMembervalue<T>(this T instance, Expression<Func<T, object>> expression)
        {
            string key = GetMemberName(expression.Body);
            object returnvalue = "";

            if (instance.GetType() == typeof(ControlParameters))
            {
                returnvalue = (new ControlParameters()).GetPropertyDatabaseValue(key);
            }
            return returnvalue;

        }

        public static U GetDBvalue<T, U>(this T instance, Expression<Func<T, U>> expression) where T : ControlParameters
        {
            object parsevalue = default(U);
            string key = GetMemberName(expression.Body);
            object returnvalue = "";
            if (instance.GetType() == typeof(ControlParameters))
            {
                parsevalue = Convert.ChangeType((new ControlParameters()).GetPropertyDatabaseValue(key), typeof(U));
            }
            return (U)parsevalue;

        }
        public static string GetMemberName<T>(this T instance, Expression<Func<T, object>> expression)
        {
            string key = GetMemberName(expression.Body);
            return key;

        }

        public static string GetDatabaseKey<T>(this T instance, Expression<Func<T, object>> expression)
        {
            string key = GetMemberName(expression.Body);
            return new ControlParameters().GetDatabaseKey(key);
            //return key;

        }
        public static List<string> GetDatabaseKeyList<T>(this T instance, Expression<Func<T, object>> expression)
        {

            List<MemberInfo> keys = GetMemberList(expression.Body);
            ControlParameters param = new ControlParameters();
            List<string> keylist = new List<string>();
            foreach (MemberInfo info in keys)
            {
                keylist.Add(param.GetDatabaseKey(info.Name));
            }
            return keylist;
            //return new ControlParameters().GetDatabaseKey(key);
            //return key;

        }

        public static List<string> UpdateParameters<T>(this T instance, Expression<Func<T, object>> expression)
        {

            List<MemberInfo> keys = GetMemberList(expression.Body);
            ControlParameters param = new ControlParameters();
            List<string> keylist = new List<string>();
            foreach (MemberInfo info in keys)
            {
                keylist.Add(param.GetDatabaseKey(info.Name));
            }
            return keylist;
            //return new ControlParameters().GetDatabaseKey(key);
            //return key;

        }

        public static List<MemberInfo> GetMemberList(Expression expression)
        {
            if (expression is NewExpression)
            {
                // Property, field of method returning value type
                var newExpression = (NewExpression)expression;
                return newExpression.Members.ToList();
                //return GetMemberName(unaryExpression);
            }
            string type = expression.GetType().ToString();
            return null;
        }
        private static string GetMemberName(Expression expression)
        {
            if (expression == null)
            {
                throw new ArgumentException(expressionCannotBeNullMessage);
            }
            if (expression is MemberExpression)
            {
                // Reference type property or field
                var memberExpression = (MemberExpression)expression;
                return memberExpression.Member.Name;
            }
            if (expression is MethodCallExpression)
            {
                // Reference type method
                var methodCallExpression = (MethodCallExpression)expression;
                return methodCallExpression.Method.Name;
            }
            if (expression is UnaryExpression)
            {
                // Property, field of method returning value type
                var unaryExpression = (UnaryExpression)expression;
                return GetMemberName(unaryExpression);
            }

            throw new ArgumentException(invalidExpressionMessage);
        }
        private static string GetMemberName(UnaryExpression unaryExpression)
        {
            if (unaryExpression.Operand is MethodCallExpression)
            {
                var methodExpression = (MethodCallExpression)unaryExpression.Operand;
                return methodExpression.Method.Name;
            }
            return ((MemberExpression)unaryExpression.Operand).Member.Name;
        }
    }
}
