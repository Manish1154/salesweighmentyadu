using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CloseError
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {

                if (System.IO.File.Exists("vibclose.txt"))
                {
                    string Data = System.IO.File.ReadAllText("vibclose.txt");
                    if (Data == "ok")
                    {
                        break;
                    }
                }

                foreach (var process in System.Diagnostics.Process.GetProcesses())
                {
                    try
                    {
                        if (process.MainWindowTitle == "Weight.exe - Entry Point Not Found")
                        {
                            process.CloseMainWindow();
                        }

                    }
                    catch { }
                }
                System.Threading.Thread.Sleep(100);
            }
        }
    }
}
