using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Management;
using System.Net;
using System.Net.Sockets;
using System.Management;
using Microsoft.Win32;
using VibrantLib.Model;
using System.Reflection;


namespace VibrantLib.utility
{

    public class utility
    {
        #region objects
        public static efconn db = new efconn();
        public static string Librarymsg { get; set; }
        public static string LibraryErrorMsg { get; set; }

        #endregion
        public static string GetProcessorID()
        {

            var mbs = new ManagementObjectSearcher("Select ProcessorId From Win32_processor");
            ManagementObjectCollection mbsList = mbs.Get();
            string id = "";
            foreach (ManagementObject mo in mbsList)
            {
                id = mo["ProcessorId"].ToString();
                break;
            }
            return id;
        }

        public static string GetIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            return null;
        }

        public static byte[] StringToByts(string Val)
        {
            return Encoding.ASCII.GetBytes(Val);
        }
        public static string ByteToString(byte[] BinaryData)
        {
            return Encoding.ASCII.GetString(BinaryData).Trim();
        }

        public static string AddDecimal(decimal TareWt)
        {
            try
            {
                string wt = "";
                if (!TareWt.ToString().Contains("."))
                {
                    wt = TareWt + ".00";
                }
                else
                {
                    wt = TareWt.ToString();
                }
                // wt = TareWt.ToString("0.00");
                return wt;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        public static string TruncateDecimal(string value, int count)
        {
            try
            {
                if (value.Contains("."))
                {
                    string afterpoint = value.Substring(value.IndexOf(".") + 1);
                    if (afterpoint.Length > count)
                    {
                        return value.Substring(value.IndexOf(".") + 1 + count, count);
                    }
                    else if (afterpoint.Length == 1)
                    {
                        return value + "0";
                    }
                    else
                    {
                        return value;
                    }
                }
                else
                {
                    return value;
                }
            }
            catch (Exception ex)
            {
                return "";
            }

        }

        public static bool CheckAndUpdateDate()
        {
            bool flag = false;


            // RegistryKey, represents a key-level node at windows registry
            // Registry, represents a root keys in windows registry
            // CurrentUser, reads windows registry base key HKEY_CURRENT_USER
            RegistryKey rkey = Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true);
            string dateformat = rkey.GetValue("sShortDate").ToString();
            if (dateformat != "M/d/yyyy")
            {
                // Set value for short Date Format
                //rkey.SetValue("sShortDate", "M/d/yyyy");
                flag = false;
            }

            return flag;
        }
        public static string GetSystemDateFormat()
        {
            RegistryKey rkey = Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true);
            string dateformat = rkey.GetValue("sShortDate").ToString();
            return dateformat;
        }

        public static int GetShiftRunningHours(DateTime rundate, TimeSpan ShiftSt)
        {
            try
            {
                TimeSpan shiftstarttime = ShiftSt; //(TimeSpan)db.Seasons.First().S_ShiftStartTime;
                DateTime currentdatetime = VibrantLib.Classes.Constr.getDateTime();
                if (currentdatetime.Hour >= shiftstarttime.Hours && rundate.Date < currentdatetime.Date)
                {
                    return (24 * 60);
                }


                DateTime shiftdatetime = new DateTime();

                if (currentdatetime.Hour < shiftstarttime.Hours)
                {
                    DateTime backdate = currentdatetime.AddDays(-1);
                    shiftdatetime = new DateTime(backdate.Year, backdate.Month, backdate.Day, shiftstarttime.Hours, 0, 0);
                }
                else
                {
                    DateTime backdate = currentdatetime;
                    shiftdatetime = new DateTime(backdate.Year, backdate.Month, backdate.Day, shiftstarttime.Hours, 0, 0);
                }
                TimeSpan diff = currentdatetime.Subtract(shiftdatetime);
                int totalhour = 0;
                if (diff.Days >= 1)
                {
                    totalhour = (24 * 60);
                }
                else
                {
                    totalhour = Convert.ToInt32(diff.TotalMinutes);
                }

                return totalhour;
            }
            catch (Exception ex)
            {
                return 0;
            }
            return 0;
        }

        public static bool ChackForNewVersion()
        {
            bool flag = true;
            //Version version = Assembly.GetEntryAssembly().GetName().Version;
            //if(db.Seasons.First().S_softwarevertion==version.ToString())
            //{
            //    flag = true;
            //}
            //else
            //{
            //    flag = false;
            //}
            return flag;
        }

        public static string SetDateFormat(DateTime datevalue)
        {
            return string.Format(@"{0}/{1}/{2}", datevalue.ToString("yyyy"), datevalue.ToString("MM"), datevalue.ToString("dd"));

        }

        public static bool SendSms(string number)
        {
            try
            {
                using (WebClient clint = new WebClient())
                {

                }
            }
            catch (Exception ex)
            {

            }
            return false;
        }

    }
}
