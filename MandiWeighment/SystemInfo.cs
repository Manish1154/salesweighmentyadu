using System;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace MandiWeighment
{
    internal static class SystemInfo
    {
        internal static string GetMACAddress()
        {
            try
            {
                foreach (NetworkInterface adapter in NetworkInterface.GetAllNetworkInterfaces())
                {
                    string address = adapter.GetPhysicalAddress().ToString();
                    if (address.Length > 0)
                        return address;
                }
                Trace.TraceWarning("No MAC address found.");
            }
            catch (NetworkInformationException ex) { Trace.TraceWarning("Unable to read MAC address: {0}", ex.Message); }
            return "";
        }

        internal static string GetLocalIPAddress()
        {
            try
            {
                IPAddress address = Dns.GetHostEntry(Dns.GetHostName()).AddressList
                    .FirstOrDefault(item => item.AddressFamily == AddressFamily.InterNetwork);
                if (address != null)
                    return address.ToString();
                Trace.TraceWarning("No local IPv4 address found.");
            }
            catch (SocketException ex) { Trace.TraceWarning("Unable to read local IP address: {0}", ex.Message); }
            return "";
        }

        internal static string GetCPUID()
        {
            try
            {
                string id = "Demo";
                using (ManagementObjectSearcher search = new ManagementObjectSearcher("Select * From Win32_processor"))
                using (ManagementObjectCollection processors = search.Get())
                {
                    foreach (ManagementObject processor in processors)
                    {
                        using (processor)
                            id = Convert.ToString(processor["ProcessorID"]);
                    }
                }
                if (id == "Demo")
                    Trace.TraceWarning("No processor ID found.");
                return id;
            }
            catch (ManagementException ex) { Trace.TraceWarning("Unable to read processor ID: {0}", ex.Message); }
            catch (COMException ex) { Trace.TraceWarning("Unable to read processor ID: {0}", ex.Message); }
            catch (UnauthorizedAccessException ex) { Trace.TraceWarning("Unable to read processor ID: {0}", ex.Message); }
            return "Demo";
        }

        internal static string HDID()
        {
            try
            {
                using (ManagementObject disk = new ManagementObject(@"win32_logicaldisk.deviceid=""c:"""))
                {
                    disk.Get();
                    return Convert.ToString(disk["VolumeSerialNumber"]);
                }
            }
            catch (ManagementException ex) { Trace.TraceWarning("Unable to read disk ID: {0}", ex.Message); }
            catch (COMException ex) { Trace.TraceWarning("Unable to read disk ID: {0}", ex.Message); }
            catch (UnauthorizedAccessException ex) { Trace.TraceWarning("Unable to read disk ID: {0}", ex.Message); }
            return "Not Found";
        }
    }
}
