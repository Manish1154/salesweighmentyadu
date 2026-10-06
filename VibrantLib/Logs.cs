using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using VibrantLib.Classes;
using VibrantLib.Classes.comman;

namespace VibrantLib
{
    public class Logs:Comman
    {
        //static string MainLogFolder = "VibDBLog";
        //public enum LogType{FormOpen,FormClose,DataInsert,DataUpdate,DataDelete,Error,CustomError,Information};
        //public static bool Start()
        //{
        //   /// EventLogEntryType.
        //   /// 
        //    if (!EventLog.SourceExists(MainLogFolder))
        //    {
        //        EventSourceCreationData eventSourceData = new EventSourceCreationData(MainLogFolder, MainLogFolder);
        //        EventLog.CreateEventSource(eventSourceData);
        //    }
        //    return true;
        //}

        
        //public static bool Log_Insert(string table)
        //{
        //    try
        //    {
        //        string msg=string.Format("Data Inserted in {0} , Data={1} , by={2} {3}", table, "", Constr.user.u_code, Constr.user.u_name);
        //        EventLog.WriteEntry(MainLogFolder, msg);
        //        new Logs().LogDBInsert(LogType.DataInsert, msg);

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        Log_Error(ex);
        //    }
        //    return true;
        //}
        //public static bool Log_FormOpen(string FormName)
        //{
        //    try
        //    {
        //        string msg=string.Format("Form {0} Opened {1} on Server datetime {2} ",FormName,DateTime.Now,Constr.getDateTime());
        //        EventLog.WriteEntry(MainLogFolder,msg );
        //        new Logs().LogDBInsert(LogType.FormOpen, msg);
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        Log_Error(ex);
        //    }
        //    return true;
        //}
        //public static bool Log_FormClose(string Formname)
        //{
        //    try
        //    {
        //        string msg=string.Format("Form {0} Closed {1}on Server datetime {2} ", Formname, DateTime.Now, Constr.getDateTime());
        //        EventLog.WriteEntry(MainLogFolder, msg);
        //        new Logs().LogDBInsert(LogType.FormClose,msg);
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        Log_Error(ex);
        //    }
        //    return true;
        //}
        //public static bool Log_Error(Exception e)
        //{
        //    try
        //    {
        //        EventLog.WriteEntry(MainLogFolder, e.StackTrace, EventLogEntryType.Error);
        //        new Logs().LogDBInsert(LogType.Error, e.StackTrace);
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        //utility.utility.LibraryErrorMsg = ex.Message;
        //    }
        //    return false;
        //}
        //public static bool Log_Error(string msg, int lineno)
        //{
        //    try
        //    {
        //        string errormsg = string.Format("{0} => line no{1}", msg, lineno);
        //        EventLog.WriteEntry(MainLogFolder,errormsg, EventLogEntryType.Error);
        //        new Logs().LogDBInsert(LogType.Error,errormsg);
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        //utility.utility.LibraryErrorMsg = ex.Message;
        //    }
        //    return false;
        //}

        //public static bool Log_Information(params object[] values)
        //{
        //    try
        //    {
        //        string msg= string.Join("\n=>", values);
        //        string errormsg = msg;
        //        EventLog.WriteEntry(MainLogFolder, errormsg, EventLogEntryType.Information);
        //        new Logs().LogDBInsert(LogType.Information, errormsg);
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        //utility.utility.LibraryErrorMsg = ex.Message;
        //    }
        //    return false;
        //}

        //public bool LogDBInsert(LogType type,string message)
        //{
        //    ConIndex = 1;
        //    TableName = "userworks";
        //    data.Clear();
        //    data.Add("form", Constr.CurrentFormName);
        //    data.Add("msgtype", type.ToString());
        //    data.Add("msg", message);
        //    data.Add("cr_date", true);
        //    data.Add("cr_by", Constr.user.u_code.ToString());
        //    data.Add("unit", Constr.Unit.ToString());
        //    insert();
        //    return true;
        //}
    }
}
