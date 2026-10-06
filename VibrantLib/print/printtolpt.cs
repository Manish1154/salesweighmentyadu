using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;


namespace VibrantLib.print
{
    public static class Printtolpt
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern SafeFileHandle CreateFile(string lpFileName, FileAccess dwDesiredAccess, uint dwShareMode, IntPtr lpSecurityAttributes, FileMode dwCreationDisposition, uint dwFlagsAndAttributes, IntPtr hTemplateFile);
        public static string crlf = Convert.ToChar(13).ToString() + Convert.ToChar(10).ToString();
        public static string crpf = Convert.ToChar(12).ToString() + Convert.ToChar(10).ToString();        
        public static string LPT1 ="";
        public static bool Print(string command)
        {
            
            bool isPrinter = false;
            // Command to be sent to the printer
            
            try
            {
                if(LPT1==null || LPT1=="")
                {
                    LPT1 = "LPT1:";
                }
                // Create a buffer with the command
                Byte[] buffer = new byte[command.Length];
                buffer = System.Text.Encoding.ASCII.GetBytes(command);

                // Use the CreateFile external func to connect to the LPT1 port
                SafeFileHandle printer = CreateFile(LPT1, FileAccess.Write, 0, IntPtr.Zero, FileMode.OpenOrCreate, 0, IntPtr.Zero);

                // Test si imprimant valide
                if (!printer.IsInvalid)
                {
                    isPrinter = true;
                    // Open the filestream to the lpt1 port and send the command
                    FileStream lpt1 = new FileStream(printer, FileAccess.ReadWrite);
                    lpt1.Write(buffer, 0, buffer.Length);
                    // Close the FileStream connection
                    lpt1.Close();
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message;
            }

            return isPrinter;
        }
    }
}
