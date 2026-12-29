using CaneDevelopment.Weighment;
using ReaderB;
using sql_san;
using Symbol.RFID3;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using VibrantLib.Classes;
using VibrantLib.Model;
using VibrantLib.utility;
using PalikaServerApplication;

namespace CaneDevelopment
{
    public partial class frmMain : Form
    {

        static TcpClient client_Controller;
        static NetworkStream stream_Controller;
        ////private byte fComAdr = 0xff;
        ////private int frmcomportindex;
        ////private int fOpenComIndex;
        ////private int fCmdRet = 30;
        private byte fComAdr1 = 255;
        private byte fComAdr2 = 255;
        private int frmcomportindex1;
        private int frmcomportindex2;
        private byte fBaud;
        public byte fComAdr = 255;
        private int fOpenComIndex;
        private bool ComOpen1 = false;
        private bool ComOpen2 = false;


        private static int SensorWFLGCounter = 0;
        private static int SensorGreenBTNCounter = 0;
        private static int UHF1Counter = 0;
        private static int UHF2Counter = 0;

        private static string LastAnprTruck = "";
        private static string LastAnprTruck_Out = "";
        private ToolStripMenuItem temp;
        private string ServerName = "";
        private TagData m_ReadTag = null;
        internal RFIDReader m_ReaderAPI;
        internal bool m_IsConnected;
        private delegate void UpdateStatus(Events.StatusEventData eventData);
        private UpdateStatus m_UpdateStatusHandler = null;
        private delegate void UpdateRead(Events.ReadEventData eventData);
        private UpdateRead m_UpdateReadHandler = null;
        internal AccessOperationResult m_AccessOpResult;
        internal class AccessOperationResult
        {
            public RFIDResults m_Result;
            public String m_VendorMessage;
            public String m_StatusDescription;
            public ACCESS_OPERATION_CODE m_OpCode;

            public AccessOperationResult()
            {
                m_Result = RFIDResults.RFID_NO_ACCESS_IN_PROGRESS;
                m_OpCode = ACCESS_OPERATION_CODE.ACCESS_OPERATION_READ;
            }
        }
        //enum Factory
        //{
        //    Rosa,
        //    Syohara,
        //    Hargoan,
        //    Alise,
        //}

        public frmMain()
        {
            try
            {
                try
                {
                    if (!Directory.Exists(@"log"))
                    {
                        // Create the directory
                        Directory.CreateDirectory(@"log");
                        //Console.WriteLine($"Folder created at: {folderPath}");
                    }
                    if (!Directory.Exists(@"ImgFileBackup"))
                    {
                        // Create the directory
                        Directory.CreateDirectory(@"ImgFileBackup");
                        //Console.WriteLine($"Folder created at: {folderPath}");
                    }
                }
                catch (Exception ex)
                {
                }



                System.IO.File.WriteAllText("QueryLog.txt", String.Empty);
                GWControl.DBQUERY_LOG = 1;
                string Config = ConfigurationManager.ConnectionStrings["connmain"].ConnectionString.ToString();
                string[] readText = System.IO.File.ReadAllLines("server.txt");
                int i = 0;
                string IP = "", User = "", Password = "", DataBase = "";
                string PrKey = "vib26021";
                string PbKey = "vib26022";
                foreach (string s in readText)
                {
                    if (i == 0)
                    {
                        //IP = "DESKTOP-H0TD6NF";
                        IP = EncryptData.Decrypt(s, PrKey, PbKey);
                        ServerName = IP;
                    }
                    else if (i == 1)
                    {
                        User = EncryptData.Decrypt(s, PrKey, PbKey);
                    }
                    else if (i == 2)
                    {
                        Password = EncryptData.Decrypt(s, PrKey, PbKey);
                    }
                    i++;
                }

                Config = String.Format(Config, IP, User, Password);
                // MessageBox.Show(Config);
                //Connection.sqlcon = new ConnectionWork().setConnection(Config);
                //Connection.sqlcon.Open();
                //if (Connection.sqlcon.State == ConnectionState.Open)
                //{
                //connectionpool.sqlpool.Add(Connection.sqlcon);
                Constr.Mainconstr = Config;
                frmLogin login = new frmLogin();
                login.ShowDialog();


                m_IsConnected = false;
                InitializeComponent();
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Application.Exit();
            }
        }
        #region properties
        public string SetStatusMessage
        {
            get
            {
                return this.toolstrip_message.Text;
            }

            set
            {
                this.toolstrip_message.Text = value;
            }
        }
        public string CurrentMenu { get; set; }
        #endregion
        #region Objects
        VibrantLib.UserManagement.Usermanagement usermanagement = new VibrantLib.UserManagement.Usermanagement();
        #endregion

        public void SplashStart()
        {
            Application.Run(new SplaceScreen());
        }
        SForm frm = null;

        Panel[] menupanels;
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        private void Form1_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void StartApplication()
        {
            string RFIDPATH = "";
            if (ConfigurationManager.AppSettings["RFIDPATH"] != null)
            {
                RFIDPATH = ConfigurationManager.AppSettings["RFIDPATH"].ToString();
            }
            //"D:\PC Backup\DRIVE G\Weightment\Weightment 26-27\yadu\TestCam\TestCam\bin\Debug\TestCam.exe"
            string exeFolder = Path.GetDirectoryName(RFIDPATH);
            string exePath = exeFolder + "\\TestCam.exe";

            string processName = Path.GetFileNameWithoutExtension(exePath);
            if (Process.GetProcessesByName(processName).Length == 0)
            {
                if (System.IO.File.Exists(exePath))
                {
                    Process.Start(exePath);
                }
                else
                {
                    MessageBox.Show("EXE not found:\n" + exePath);
                }
            }
        }



        private void frmMain_Load(object sender, EventArgs e)
        {
            try
            {
                //CheckVersion();
                this.Hide();
                //GWControl.GreenButtonPressed = 1;
                //GWControl.SensorWFLG = 1;
                GWControl.UHF_LIMIT = 100;
                DateTime DTCurDate = Constr.getDateTimeWL();
                if (DTCurDate < new DateTime(2028, 10, 31, 11, 30, 0))
                {
                    this.toolstrip_message.Text = "";
                    foreach (Control ctr in this.Controls)
                    {
                        //if (ctr is MdiClient)
                        // ctr.BackgroundImage = Properties.Resources.IMG_20160321_082545; ;
                    }
                    this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                    label11.Text = this.Text;
                    this.WindowState = FormWindowState.Maximized;
                    VibrantLib.Classes.Constr.ComPort = "COM3";
                    Constr.EXEDate = "RD 23.10.2026";
                    LBLUserName.Text = "Welcome:" + Constr.currentuser.Trim();
                    LBLUserName.ForeColor = Color.Red;
                    System.IO.File.WriteAllText("ErrorLog.txt", String.Empty);
                }
                else
                {
                    MessageBox.Show("Something went wrong");
                    Application.Exit();
                    return;
                }
                //lblBuldDate.Text = "V" + Application.ProductVersion;
                #region user management and role checking       



                ///check user allready login or not 
                ///create date 2016-10-25
                ///
                //if (usermanagement.Get_UserLogin(Constr.currentuser))
                //{
                //    /// if allready login
                //    /// 
                //    User user = Constr.user;
                //    if (user.computer_id == Environment.MachineName && user.ip == VibrantLib.utility.utility.GetIPAddress())
                //    {
                //        /// if same computer the avoid this
                //        /// 

                //    }
                //    else
                //    {
                //        MessageBox.Show("This user '" + user.u_name + "' allready Login in another Computer '" + user.computer_id + "' and ip '" + user.ip + "' \nPlease Contact Administrator ", "Allready Login");                   
                //    }
                //}
                //else
                //{
                //    usermanagement.Set_UserLogin(Constr.currentuser);
                //}

                /// hide all menus
                /// created 2016-10-2 updated 2016-11-08
                /// 
                //WebClient client = new WebClient();
                string response = "false";
                //if(Constr.user.u_admin_login==1)
                //{
                //    response = "true";
                //}
                //try
                //{
                //    client.Proxy = System.Net.HttpWebRequest.GetSystemWebProxy();
                //    response = client.DownloadString("http://6.2.2.4/visplcmsmain/cmsapi/isadmin/" + Constr.currentuser);

                //}
                //catch (Exception ex)
                //{
                //    //client.Proxy = System.Net.HttpWebRequest.GetSystemWebProxy();
                //    //response = client.DownloadString("http://6.2.2.4/visplcmsmain/cmsapi/isadmin/" + Constr.currentuser);
                //}


                //if (!(response.ToString().ToLower().Trim() == "true"))
                //{
                //    #region hide all menus
                //    foreach (ToolStripMenuItem topmenuitem in menuStrip1.Items)
                //    {
                //        HideAllMenuItems(topmenuitem);
                //        topmenuitem.Visible = false;
                //    }

                //    #endregion

                //    #region get all action of this user
                //    //// created 2016-10-2
                //    List<formaction> userformactions = usermanagement.GetUserAllActions();
                //    ShowMenuAccordingToAction(userformactions);
                //    #endregion


                //}
                //else
                //{
                //    // show all databases to connect
                //    //VibrantLib.Classes.UserDatabases userdatabases = new UserDatabases();
                //    //List<MDatabase> dblist= userdatabases.GetSeasonForUserList(Constr.currentuser);
                //    //foreach(MDatabase mdb in dblist)
                //    //{
                //    //    ToolStripMenuItem item = new ToolStripMenuItem();
                //    //    item.Text = mdb.Season;
                //    //    item.Tag = mdb;
                //    //    item.Click += dbitem_Click;
                //    //    item.CheckOnClick = true;
                //    //    databasesConnectionToolStripMenuItem.DropDownItems.Add(item);
                //    //    if(mdb.Database==Constr.DatabaseName)
                //    //    {
                //    //        temp = item;
                //    //        temp.CheckState = CheckState.Checked;
                //    //    }
                //    //}
                //}



                #endregion

                #region reset date format
                //if (utility.CheckAndUpdateDate())
                //{
                //    MessageBox.Show("Please Restart Software");
                //    Application.Exit();
                //}
                #endregion

                #region check version for new
                ////if (!utility.ChackForNewVersion())
                ////{
                ////    MessageBox.Show("Please Contact To IT For New Software Version");
                ////    Application.Exit();
                ////}
                #endregion

                //new Thread(showclock).Start();
                #region set Current date and time on screen
                //DateTime currentdatetime = Constr.getDateTime();
                //TimeSpan utctimespan = TimeZone.CurrentTimeZone.GetUtcOffset(currentdatetime);
                SetStatusMessage = ("Welcome ( " + Constr.UserName).ToUpper() + " )";

                #endregion
                //timer1.Start();
                //DateTime currentdatetime = Constr.getDateTime();

                //MessageBox.Show(currentdatetime.Month.ToString("MM"));
                if (Constr.constr != null)
                {
                    DataTable dt = GWControl.getActionUser(Constr.currentuser);
                    if (Constr.currentuser.ToLower() != "su")
                    {
                        foreach (ToolStripMenuItem main in menuStrip1.Items)
                        {
                            #region MainMenu                   
                            DataRow[] dr = dt.Select("AM_NAME='" + main.Name.ToLower() + "'");
                            if (dr.Count() > 0)
                            {
                                if (dr[0]["AU_UCODE"].ToString().Length > 0)
                                {
                                    main.Visible = true;
                                }
                                else
                                {
                                    main.Visible = false;
                                }
                            }
                            #endregion

                            foreach (ToolStripMenuItem sub1 in main.DropDownItems)
                            {
                                bool SubEnable = false;
                                #region Sub1
                                dr = dt.Select("AM_NAME='" + sub1.Name.ToLower() + "'");
                                if (dr.Count() > 0)
                                {
                                    if (dr[0]["AU_UCODE"].ToString().Length > 0)
                                    {
                                        sub1.Visible = true;
                                        SubEnable = true;
                                    }
                                    else
                                    {
                                        sub1.Visible = false;
                                        SubEnable = false;
                                    }
                                }
                                //bool MainEnable = false;
                                int founddata = 0;
                                #endregion
                                foreach (ToolStripMenuItem sub2 in sub1.DropDownItems)
                                {
                                    #region Sub2
                                    dr = dt.Select("AM_NAME='" + sub2.Name.ToLower() + "'");
                                    if (dr.Count() > 0)
                                    {
                                        if (dr[0]["AU_UCODE"].ToString().Length > 0)
                                        {
                                            sub2.Visible = true;
                                            SubEnable = true;
                                            founddata = 1;
                                        }
                                        else
                                        {
                                            sub2.Visible = false;
                                            if (founddata == 0)
                                            {
                                                SubEnable = false;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        sub2.Visible = false;
                                    }
                                    #endregion
                                }
                                sub1.Visible = SubEnable;
                            }
                        }
                    }
                    else
                    {
                        otherWeighmentBackupReportToolStripMenuItem.Visible = true;
                    }
                    #region Default Show
                    //changePasswordToolStripMenuItem.Visible = true;
                    #endregion

                    GWControl.SetData(0);
                    GWControl.setLogin();
                    if (GWControl.MANUAL_WEIGHTMENT == 1)
                    {
                        exitCounterToolStripMenuItem.Visible = false;
                        cardReissuanceToolStripMenuItem.Visible = false;
                        cardNumberAsignToolStripMenuItem.Visible = false;
                        cardFreeToolStripMenuItem.Visible = false;
                        label11.Text = "COUNTER (" + GWControl.KANTA_COUNTERNO + ")" + ("   V2.4(" + Constr.EXEDate + ")");
                    }
                    else
                    {
                        label11.Text = "COUNTER (" + GWControl.KANTA_COUNTERNO + ")" + ("   V2.4(" + Constr.EXEDate + ")");
                    }
                    if (GWControl.OTH_TOKEN_IMPLEMENT != 1)
                    {
                        gatePassToolStripMenuItem.Visible = false;
                    }
                    if (GWControl.FACTORY_CODE != 50)
                    {
                        overWeightToolStripMenuItem.Visible = false;
                    }
                    if (GWControl.FACTORY_CODE != 60)
                    {
                        giraGannaToolStripMenuItem.Visible = false;
                    }
                    //if (GWControl.FACTORY_CODE == 72)
                    //{
                    //    foreach (Control ctr in this.Controls)
                    //    {
                    //        if (ctr is MdiClient)
                    //            ctr.BackgroundImage = Properties.Resources.Bindal;
                    //    }
                    //}
                    //else
                    //{
                    foreach (Control ctr in this.Controls)
                    {
                        //if (ctr is MdiClient)
                        //    ctr.BackgroundImage = Properties.Resources.IMG_20160321_082545;
                    }
                    //}

                    //else
                    //{
                    //    gatePassToolStripMenuItem.Visible = false;
                    //}
                    //DateTime dtNow = VibrantLib.Classes.Constr.getDateTime();
                    //SYSTEMTIME st = new SYSTEMTIME();
                    //st.wYear = (short)dtNow.Year; // must be short
                    //st.wMonth = (short)dtNow.Month;
                    //st.wDay = (short)dtNow.Day;
                    //st.wHour = (short)dtNow.Hour;
                    //st.wMinute = (short)dtNow.Minute;
                    //st.wSecond = (short)dtNow.Second;
                    //SetSystemTime(ref st);
                    // ActivityToolStripMenuItem.Visible = false;
                    if (GWControl.DBQUERY_LOG == 0) System.IO.File.WriteAllText("QueryLog.txt", String.Empty);
                    this.Refresh();
                    LBLDatabaseName.Text = "CS:" + GWControl.SEASON;
                    lblServer.Text = ServerName;

                }
                if (GWControl.KANTA_VOICE == 1)
                {
                    //StartJob();
                }
                this.Show();
                weighmentToolStripMenuItem.Select();
                menuStrip1.Focus();
                //weighmentToolStripMenuItem.Select();
                //new Thread(CheckVersion).Start();
                string UHF1IP = "";
                string UHF1Port = "";
                string UHF2IP = "";
                string UHF2Port = "";
                string ControllerIP = "";
                string ControllerPort = "";
                string Query = "select [K_UHFIIP], [K_UHFIIIP], [K_CONTROLLERIP], [K_UHFIPORT], [K_UHFIIPORT], [K_CONTROLLERPORT] FROM KANTA WHERE K_ID>0 and  K_ID=" + GWControl.KANTA_COUNTERNO;
                DataRow KKantaRow = VibrantLib.Classes.oracle.OracleDb.get_DataRow(Query, Constr.constr);
                if (KKantaRow != null)
                {
                    UHF1IP = KKantaRow["K_UHFIIP"].ToString();
                    UHF1Port = KKantaRow["K_UHFIPORT"].ToString();
                    UHF2IP = KKantaRow["K_UHFIIIP"].ToString();
                    UHF2Port = KKantaRow["K_UHFIIPORT"].ToString();
                    ControllerIP = KKantaRow["K_CONTROLLERIP"].ToString();
                    ControllerPort = KKantaRow["K_CONTROLLERPORT"].ToString();
                }

                #region OLD

                #region RFID FIRST
                //if (UHF1IP.Length > 5)
                //{
                //    int port, openresult = 0;
                //    string stringIP = UHF1IP;
                //    fComAdr = Convert.ToByte("FF", 16); // $FF;
                //    if ((stringIP == "") || (GWControl.KANTA_CameraI_User == ""))
                //        MessageBox.Show("Config error!", "information");
                //    port = Convert.ToInt32(UHF1Port);
                //    openresult = StaticClassReaderB.OpenNetPort(port, stringIP, ref fComAdr, ref frmcomportindex);
                //    fOpenComIndex = frmcomportindex;
                //    if ((openresult == 0x35) || (openresult == 0x30))
                //    {
                //        MessageBox.Show("TCPIP error", "Information");
                //        StaticClassReaderB.CloseNetPort(frmcomportindex);
                //        this.BeginInvoke(new MethodInvoker(() =>
                //        {
                //            toolstrip_message.Text = "UHF NOT CONNECTED";
                //        }));
                //        return;
                //    }
                //    this.BeginInvoke(new MethodInvoker(() =>
                //    {
                //        toolstrip_message.Text = "UHF CONNECTED";
                //    }));
                //    Task.Run(() =>
                //    {
                //        try
                //        {
                //            #region old
                //            //while (true)
                //            //{

                //            //    this.BeginInvoke(new MethodInvoker(() =>
                //            //    {
                //            //        toolstrip_message.Text = "";
                //            //    }));
                //            //    byte[] ScanModeData = new byte[40960];
                //            //    int ValidDatalength, i;
                //            //    string temp, temps;
                //            //    ValidDatalength = 0;
                //            //    fCmdRet = StaticClassReaderB.ReadActiveModeData(ScanModeData, ref ValidDatalength, frmcomportindex);
                //            //    if (fCmdRet == 0)
                //            //    {
                //            //        temp = "";
                //            //        temps = ByteArrayToHexString(ScanModeData);
                //            //        for (i = 0; i < ValidDatalength; i++)
                //            //        {
                //            //            temp = temp + temps.Substring(i * 2, 2) + "";
                //            //            if (temp.Length == 36)
                //            //            {
                //            //               //temp = temp.Substring(8, 24);
                //            //                break;
                //            //            }
                //            //        }                                   
                //            //        temp = temp.Replace(" ", "");
                //            //        if (temp.Length <= 30)
                //            //        {
                //            //            temp = "";
                //            //        }
                //            //        if (temp.Length > 5)
                //            //        {
                //            //            UHF1Counter = 0;
                //            //            GWControl.UHFNO1 = temp;
                //            //        }
                //            //        //else
                //            //        //{
                //            //        //    UHF1Counter++;
                //            //        //    if (UHF1Counter > 100)
                //            //        //    {
                //            //        //        GWControl.UHFNO1 = "";
                //            //        //    }
                //            //        //}
                //            //        this.BeginInvoke(new MethodInvoker(() =>
                //            //        {
                //            //            toolstrip_message.Text = "RF1=>" + temp;
                //            //        }));

                //            //    }
                //            //    else
                //            //    {
                //            //        UHF1Counter++;
                //            //        if (UHF1Counter > 100)
                //            //        {
                //            //           //GWControl.UHFNO1 = "";
                //            //            this.BeginInvoke(new MethodInvoker(() =>
                //            //            {
                //            //                toolstrip_message.Text = "RF1=>NOT Found"+ UHF1Counter;
                //            //            }));
                //            //            if (UHF1Counter > 1000) { UHF1Counter = 0; }
                //            //        }
                //            //    }
                //            //    Thread.Sleep(100);
                //            //}
                //            #endregion

                //            while (true)
                //            {
                //                string temps = "";
                //                byte[] EPC = new byte[5000];
                //                byte AdrTID = 0;
                //                byte LenTID = 0;
                //                byte TIDFlag = 0;
                //                int Totallen = 0;
                //                int CardNum = 0;
                //                fCmdRet = StaticClassReaderB.Inventory_G2(ref fComAdr, AdrTID, LenTID, TIDFlag, EPC, ref Totallen, ref CardNum, frmcomportindex);
                //                if ((fCmdRet == 1) | (fCmdRet == 2) | (fCmdRet == 3) | (fCmdRet == 4) | (fCmdRet == 0xFB))//代表已查找结束，
                //                {
                //                    byte[] daw = new byte[Totallen];
                //                    Array.Copy(EPC, daw, Totallen);
                //                    temps = ByteArrayToHexString(daw);
                //                    if (Totallen > 0)
                //                    {
                //                        temps = temps.Replace(" ", "");
                //                        if (temps.Length == 52)
                //                        {
                //                            string part1 = temps.Substring(0, 26);
                //                            string part2 = temps.Substring(26, 26);
                //                            bool part1Valid = part1.StartsWith("0C3416");
                //                            bool part2Valid = part2.StartsWith("0CE280");
                //                            if (part1Valid)
                //                            {
                //                                temps = part1;
                //                            }
                //                            else if (part2Valid)
                //                            {
                //                                temps = part1;
                //                            }
                //                        }
                //                        else if (temps.Length == 26)
                //                        {
                //                            if (temps.StartsWith("0C3416") || temps.StartsWith("0CE280"))
                //                            {

                //                            }
                //                            else
                //                            {
                //                                temps = temps.Substring(0, 7);
                //                            }
                //                        }
                //                        if (temps.Length > 10 && temps.Length < 50)
                //                        {
                //                            UHF1Counter = 0;
                //                            GWControl.UHFNO1 = temps;
                //                        }
                //                        else
                //                        {
                //                            UHF1Counter++;
                //                            if (UHF1Counter > 100)
                //                            {
                //                                GWControl.UHFNO1 = "";
                //                                this.BeginInvoke(new MethodInvoker(() =>
                //                                {
                //                                    toolstrip_message.Text = "RF1=>NOT Found LEN" + UHF1Counter;
                //                                }));
                //                                if (UHF1Counter > 1000) { UHF1Counter = 0; }
                //                            }
                //                        }
                //                        this.BeginInvoke(new MethodInvoker(() =>
                //                        {
                //                            toolstrip_message.Text = "RF1=>" + temps;
                //                        }));
                //                    }
                //                    else
                //                    {
                //                        UHF1Counter++;
                //                        if (UHF1Counter > 100)
                //                        {
                //                            GWControl.UHFNO1 = "";
                //                            this.BeginInvoke(new MethodInvoker(() =>
                //                            {
                //                                toolstrip_message.Text = "RF1=>NOT Found" + UHF1Counter;
                //                            }));
                //                            if (UHF1Counter > 1000) { UHF1Counter = 0; }
                //                        }
                //                    }
                //                }
                //                else
                //                {
                //                    this.BeginInvoke(new MethodInvoker(() =>
                //                    {
                //                        toolstrip_message.Text = "RF1=>INVALID RETURN";
                //                    }));
                //                }

                //                Thread.Sleep(500);
                //            }
                //        }
                //        catch (Exception ex)
                //        {
                //            this.BeginInvoke(new MethodInvoker(() =>
                //            {
                //                toolstrip_message.Text = ex.Message;
                //            }));
                //        }
                //    });
                //}
                //else
                //{
                //    this.BeginInvoke(new MethodInvoker(() =>
                //    {
                //        toolstrip_message.Text = "NOT Active";
                //    }));
                //}
                #endregion


                #region RFID Second         
                //string RFIDPATH = "";
                //if (ConfigurationManager.AppSettings["RFIDPATH"] != null)
                //{
                //    RFIDPATH = ConfigurationManager.AppSettings["RFIDPATH"].ToString();
                //}
                //if (RFIDPATH.Length > 0)
                //{
                //    //StartApplication();
                //    Task.Run(() =>
                //    {
                //        try
                //        {
                //            while (true)
                //            {
                //                string RFD = ReadFileWithoutLock(RFIDPATH);
                //                RFD = RFD.Replace("\r", "").Replace("\n", "");
                //                GWControl.UHFNO2 = RFD;
                //                Thread.Sleep(500);
                //                this.BeginInvoke(new MethodInvoker(() =>
                //                {
                //                    toolStripUHF2.Text = "RF2" + GWControl.UHFNO2;
                //                }));

                //            }
                //        }
                //        catch (Exception ex)
                //        {
                //            this.BeginInvoke(new MethodInvoker(() =>
                //            {
                //                toolStripUHF2.Text = ex.Message;
                //            }));
                //        }
                //    });
                //}
                #endregion

                #endregion
                try
                {
                    if (UHF1IP.Length > 5)
                    {
                        fBaud = Convert.ToByte(5);
                        int openresult = 0;
                        fComAdr1 = 255;
                        int port = Convert.ToInt32(UHF1Port);
                        fComAdr = Convert.ToByte("FF", 16);
                        string IPAddr = UHF1IP.Trim();
                        openresult = RWDev1.OpenNetPort(port, IPAddr, ref fComAdr1, ref frmcomportindex1);
                        if ((openresult == 53 ? true : openresult == 48))
                        {
                            RWDev1.CloseComPort();
                            ComOpen1 = false;
                            MessageBox.Show("UHF1 Not Connected");
                            this.BeginInvoke(new MethodInvoker(() =>
                            {
                                toolstrip_message.Text = "UHF1 NOT CONNECTED";
                            }));
                        }
                        if (openresult == 0)
                        {
                            this.BeginInvoke(new MethodInvoker(() =>
                            {
                                toolstrip_message.Text = "UHF1 CONNECTED";
                            }));
                            ComOpen1 = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                try
                {
                    if (UHF2IP.Length > 5)
                    {
                        int openresult = 0;
                        fComAdr2 = 255;
                        int port = Convert.ToInt32(UHF2Port.Trim());
                        string IPAddr = UHF2IP.Trim();
                        openresult = RWDev2.OpenNetPort(port, IPAddr, ref fComAdr2, ref frmcomportindex2);
                        if ((openresult == 53 ? true : openresult == 48))
                        {
                            RWDev2.CloseNetPort(frmcomportindex2);
                            ComOpen2 = false;
                            MessageBox.Show("UHF2 Not Connected");
                            this.BeginInvoke(new MethodInvoker(() =>
                            {
                                toolStripUHF2.Text = "UHF2 NOT CONNECTED";
                            }));
                        }
                        if (openresult == 0)
                        {
                            this.BeginInvoke(new MethodInvoker(() =>
                            {
                                toolStripUHF2.Text = "UHF2  CONNECTED";
                            }));
                            ComOpen2 = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                if (ComOpen2 || ComOpen1)
                {
                    Task.Run(() =>
              {
                  while (true)
                  {

                      if (ComOpen1)
                      {

                          int num = Convert.ToInt32(UHF1Port);
                          string temps = "";
                          int num1 = 0;
                          int num2 = 0;
                          byte[] numArray = new byte[5000];
                          byte num3 = 0;
                          byte num4 = 0;
                          byte num5 = 0;
                          num1 = 0;
                          int num6 = 48;
                          num6 = RWDev1.Inventory_G2(ref fComAdr1, num3, num4, num5, numArray, ref num2, ref num1, num);

                          Thread.Sleep(500);
                          if ((num6 == 1) | (num6 == 2) | (num6 == 3) | (num6 == 4) | (num6 == 0xFB))//代表已查找结束，
                          {

                              byte[] daw = new byte[num2];
                              Array.Copy(numArray, daw, num2);
                              temps = ByteArrayToHexString(daw);
                              if (num1 > 0)
                              {
                                  temps = temps.Replace(" ", "");
                                  if (temps.Length > 10)
                                  {

                                      UHF1Counter = 0;
                                      GWControl.UHFNO1 = temps;
                                      this.BeginInvoke(new MethodInvoker(() =>
                                      {
                                          toolstrip_message.Text = temps;
                                      }));
                                  }
                                  else
                                  {

                                      UHF1Counter++;
                                      if (UHF1Counter > GWControl.UHF_LIMIT)
                                      {
                                          GWControl.UHFNO1 = "";
                                          this.BeginInvoke(new MethodInvoker(() =>
                                          {
                                              toolstrip_message.Text = "RF1=>NOT Found LEN" + UHF1Counter;
                                          }));
                                          if (UHF1Counter > 1000) { UHF1Counter = 100; }
                                      }
                                      else
                                      {
                                          this.BeginInvoke(new MethodInvoker(() =>
                                          {
                                              toolstrip_message.Text = GWControl.UHFNO1 + " NF=>" + UHF1Counter;
                                          }));
                                      }
                                  }

                              }
                              else
                              {
                                  UHF1Counter++;
                                  if (UHF1Counter > GWControl.UHF_LIMIT)
                                  {
                                      GWControl.UHFNO1 = "";
                                      this.BeginInvoke(new MethodInvoker(() =>
                                      {
                                          toolstrip_message.Text = "RF1=>NOT Found LEN" + UHF1Counter;
                                      }));
                                      if (UHF1Counter > 1000) { UHF1Counter = 100; }
                                  }
                                  else
                                  {
                                      this.BeginInvoke(new MethodInvoker(() =>
                                      {
                                          toolstrip_message.Text = GWControl.UHFNO1 + " NF=>" + UHF1Counter;
                                      }));
                                  }
                              }

                          }
                          else
                          {
                              this.BeginInvoke(new MethodInvoker(() =>
                              {
                                  toolstrip_message.Text = "RF1=>invalid" + UHF1Counter;
                              }));
                          }
                      }
                      if (ComOpen2)
                      {
                          string temps = "";
                          int num = Convert.ToInt32(UHF2Port);
                          int num1 = 0;
                          int num2 = 0;
                          byte[] numArray = new byte[5000];
                          byte num3 = 0;
                          byte num4 = 0;
                          byte num5 = 0;
                          num1 = 0;
                          int num6 = 48;
                          Application.DoEvents();
                          num6 = RWDev2.Inventory_G2(ref fComAdr1, num3, num4, num5, numArray, ref num2, ref num1, num);
                          if ((num6 == 1) | (num6 == 2) | (num6 == 3) | (num6 == 4) | (num6 == 0xFB))//代表已查找结束，
                          {
                              byte[] daw = new byte[num2];
                              Array.Copy(numArray, daw, num2);
                              temps = ByteArrayToHexString(daw);
                              if (num1 > 0)
                              {
                                  temps = temps.Replace(" ", "");
                                  if (temps.Length > 10)
                                  {
                                      UHF2Counter = 0;
                                      GWControl.UHFNO2 = temps;
                                      this.BeginInvoke(new MethodInvoker(() =>
                                      {
                                          toolStripUHF2.Text = temps;
                                      }));
                                  }
                                  else
                                  {
                                      UHF2Counter++;
                                      if (UHF2Counter > GWControl.UHF_LIMIT)
                                      {
                                          GWControl.UHFNO2 = "";
                                          this.BeginInvoke(new MethodInvoker(() =>
                                          {
                                              toolStripUHF2.Text = "RF2=>NOT Found LEN" + UHF2Counter;
                                          }));
                                          if (UHF2Counter > 1000) { UHF2Counter = 100; }
                                      }
                                      else
                                      {
                                          this.BeginInvoke(new MethodInvoker(() =>
                                          {
                                              toolStripUHF2.Text = GWControl.UHFNO2 + " NF=>" + UHF2Counter;
                                          }));
                                      }
                                  }
                              }
                              else
                              {
                                  UHF2Counter++;
                                  if (UHF2Counter > GWControl.UHF_LIMIT)
                                  {
                                      GWControl.UHFNO2 = "";
                                      this.BeginInvoke(new MethodInvoker(() =>
                                      {
                                          toolStripUHF2.Text = "RF2=>NOT Found LEN" + UHF2Counter;
                                      }));
                                      if (UHF2Counter > 1000) { UHF2Counter = 100; }
                                  }
                                  else
                                  {
                                      this.BeginInvoke(new MethodInvoker(() =>
                                      {
                                          toolStripUHF2.Text = GWControl.UHFNO2 + " NF=>" + UHF2Counter;
                                      }));
                                  }
                              }
                          }
                          else
                          {
                              this.BeginInvoke(new MethodInvoker(() =>
                              {
                                  toolstrip_message.Text = "RF2=>invalid" + UHF1Counter;
                              }));
                          }
                      }
                  }
              });
                }


                #region Controller
                //ControllerIP = "";
                //if (ControllerIP.Length > 5)
                //{
                //    client_Controller = new TcpClient();
                //    int _ControllerPort = Convert.ToInt32(ControllerPort);
                //    client_Controller.Connect(ControllerIP, _ControllerPort);
                //    stream_Controller = client_Controller.GetStream();
                //    Task.Run(() =>
                //    {
                //        try
                //        {
                //            while (client_Controller != null && client_Controller.Connected)
                //            {
                //                byte[] buffer = new byte[4096];
                //                int count = stream_Controller.Read(
                //                    buffer,
                //                    0,
                //                    buffer.Length
                //                );
                //                if (count == 0)
                //                {
                //                    this.BeginInvoke(new MethodInvoker(() =>
                //                    {
                //                        toostripController.Text = "NO Data Found Controller:" + DateTime.Now.ToString("HHmmss");
                //                    }));
                //                    break;
                //                }
                //                string data = Encoding.ASCII.GetString(
                //                    buffer,
                //                    0,
                //                    count
                //                );
                //                data = data.Replace("\r", "").Replace("\n", "");

                //                if (data.Contains("IW") || data.Contains("OW"))
                //                {
                //                    SensorWFLGCounter = 0;
                //                    GWControl.SensorWFLG = 1;
                //                }
                //                else
                //                {
                //                    SensorWFLGCounter++;
                //                    if (SensorWFLGCounter > 20)
                //                    {
                //                        GWControl.SensorWFLG = 0;
                //                    }
                //                }
                //                if (data.Contains("%"))
                //                {
                //                    SensorGreenBTNCounter = 0;
                //                    GWControl.GreenButtonPressed = 1;
                //                }
                //                else
                //                {
                //                    SensorGreenBTNCounter++;
                //                    if (SensorGreenBTNCounter > 20)
                //                    {
                //                        GWControl.GreenButtonPressed = 0;
                //                    }
                //                }
                //                this.BeginInvoke(new MethodInvoker(() =>
                //                {
                //                    toostripController.Text = data + DateTime.Now.ToString("HHmmss");
                //                }));
                //                Thread.Sleep(200);
                //            }

                //        }
                //        catch (Exception ex)
                //        {
                //            this.BeginInvoke(new MethodInvoker(() =>
                //            {
                //                toostripController.Text = ex.Message;
                //            }));
                //        }
                //    });
                //}
                #endregion





            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.StackTrace);
            }
        }
        static string ReadFileWithoutLock(string filePath)
        {
            try
            {
                using (FileStream fs = new FileStream(
                    filePath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete))
                using (StreamReader reader = new StreamReader(fs))
                {
                    return reader.ReadToEnd();
                }
            }
            catch
            {
                return "";
            }
        }



        //public static void SendText(string txt)
        //{
        //    try
        //    {
        //        if (client_Controller != null && client_Controller.Connected)
        //        {
        //            string command = txt;
        //            byte[] data = Encoding.ASCII.GetBytes(command);
        //            stream_Controller.WriteAsync(data, 0, data.Length);
        //            stream_Controller.FlushAsync();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //    }
        //}

        private string ByteArrayToHexString(byte[] data)
        {
            StringBuilder sb = new StringBuilder(data.Length * 3);
            foreach (byte b in data)
                sb.Append(Convert.ToString(b, 16).PadLeft(2, '0'));
            return sb.ToString().ToUpper();

        }



        #region RF
        private void Events_ReadNotify(object sender, Events.ReadEventArgs readEventArgs)
        {
            try
            {
                this.Invoke(m_UpdateReadHandler, new object[] { readEventArgs.ReadEventData });
            }
            catch (Exception)
            {

            }
        }
        public void Events_StatusNotify(object sender, Events.StatusEventArgs statusEventArgs)
        {
            try
            {
                this.Invoke(m_UpdateStatusHandler, new object[] { statusEventArgs.StatusEventData });
            }
            catch (Exception)
            {
            }
        }
        string functionCallStatusLabel = "";
        private void myUpdateStatus(Events.StatusEventData eventData)
        {
            switch (eventData.StatusEventType)
            {
                case Symbol.RFID3.Events.STATUS_EVENT_TYPE.INVENTORY_START_EVENT:
                    functionCallStatusLabel = "Inventory started";
                    break;
                case Symbol.RFID3.Events.STATUS_EVENT_TYPE.INVENTORY_STOP_EVENT:
                    functionCallStatusLabel = "Inventory stopped";
                    break;
                case Symbol.RFID3.Events.STATUS_EVENT_TYPE.ACCESS_START_EVENT:
                    functionCallStatusLabel = "Access Operation started";
                    break;
                case Symbol.RFID3.Events.STATUS_EVENT_TYPE.ACCESS_STOP_EVENT:
                    functionCallStatusLabel = "Access Operation stopped";

                    //if (this.m_SelectedTagID == string.Empty)
                    //{
                    //    uint successCount, failureCount;
                    //    successCount = failureCount = 0;
                    //    m_ReaderAPI.Actions.TagAccess.GetLastAccessResult(ref successCount, ref failureCount);
                    //    functionCallStatusLabel.Text = "Access completed - Success Count: " + successCount.ToString()
                    //        + ", Failure Count: " + failureCount.ToString();
                    //}
                    //resetButtonState();
                    break;
                case Symbol.RFID3.Events.STATUS_EVENT_TYPE.BUFFER_FULL_WARNING_EVENT:
                    functionCallStatusLabel = " Buffer full warning";
                    myUpdateRead(null);
                    break;
                case Symbol.RFID3.Events.STATUS_EVENT_TYPE.BUFFER_FULL_EVENT:
                    functionCallStatusLabel = "Buffer full";
                    myUpdateRead(null);
                    break;
                case Symbol.RFID3.Events.STATUS_EVENT_TYPE.DISCONNECTION_EVENT:
                    functionCallStatusLabel = "Disconnection Event " + eventData.DisconnectionEventData.DisconnectEventInfo.ToString();
                    // connectBackgroundWorker.RunWorkerAsync("Disconnect");
                    this.Invoke((MethodInvoker)delegate
                    {
                        lblRF.ForeColor = Color.Red;
                        lblRF.Text = "RF:" + functionCallStatusLabel;
                    });


                    break;
                case Symbol.RFID3.Events.STATUS_EVENT_TYPE.ANTENNA_EVENT:
                    functionCallStatusLabel = "Antenna Status Update";
                    break;
                case Symbol.RFID3.Events.STATUS_EVENT_TYPE.READER_EXCEPTION_EVENT:
                    functionCallStatusLabel = "Reader ExceptionEvent " + eventData.ReaderExceptionEventData.ReaderExceptionEventInfo;
                    break;
                default:
                    break;



            }

        }
        private void myUpdateRead(Events.ReadEventData eventData)
        {


            Symbol.RFID3.TagData[] tagData = m_ReaderAPI.Actions.GetReadTags(1000);
            if (tagData != null)
            {
                for (int nIndex = 0; nIndex < tagData.Length; nIndex++)
                {
                    if (tagData[nIndex].OpCode == ACCESS_OPERATION_CODE.ACCESS_OPERATION_NONE ||
                        (tagData[nIndex].OpCode == ACCESS_OPERATION_CODE.ACCESS_OPERATION_READ &&
                        tagData[nIndex].OpStatus == ACCESS_OPERATION_STATUS.ACCESS_SUCCESS))
                    {
                        Symbol.RFID3.TagData tag = tagData[nIndex];
                        GWControl.RFTAG = tag.TagID;
                        GWControl.dtLastRFReadTime = DateTime.Now;
                        this.Invoke((MethodInvoker)delegate
                        {
                            //  lblUHFDATA.ForeColor = Color.Gr;
                            lblUHFDATA.Text = GWControl.RFTAG;
                        });
                    }
                }
            }
        }
        #endregion


        #region AnprCamera

        private async Task StartJob()
        {
            try
            {
                int MaxSecond = GWControl.AutoCaptureSecond;
                if (MaxSecond <= 0)
                {
                    MaxSecond = 2;
                }
                while (true)
                {

                    //Task taskIn = null;
                    //Task taskOut = null;
                    try
                    {
                        string[] anpripdata = GWControl.KANTA_CameraI_IP.Split(new Char[] { ':' });
                        string ip = anpripdata[0];
                        await Task.Run(() => CapturePlate(GWControl.KANTA_CameraI_User, GWControl.KANTA_CameraI_Pass, ip, "GateIN"));
                    }
                    catch (Exception ex)
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            lblLastIN.ForeColor = Color.Red;
                            lblLastIN.Text = ex.Message;
                        });
                    }
                    try
                    {
                        string[] anpripdata = GWControl.KANTA_CameraII_IP.Split(new Char[] { ':' });
                        string ip = anpripdata[0];
                        await Task.Run(() => CapturePlate(GWControl.KANTA_CameraII_User, GWControl.KANTA_CameraII_Pass, ip, "GateOUT"));
                    }
                    catch (Exception ex)
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            lblLastOut.ForeColor = Color.Red;
                            lblLastOut.Text = ex.Message;
                        });
                    }
                    // Task.WaitAll(taskIn, taskOut);
                    await Task.Delay(TimeSpan.FromSeconds(MaxSecond));
                }

            }
            catch (Exception ex)
            {

                lblLastIN.ForeColor = Color.Red;
                lblLastIN.Text = ex.Message;
            }

        }





        async Task CapturePlate(string _username, string _password, string _IP, string OprationType)
        {
            string username = _username;
            string password = _password;
            string url = $"http://{_IP}/ISAPI/Traffic/MNPR/channels/1?laneNo=1&OSD=1";
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.Timeout = 30000;
            request.ReadWriteTimeout = 30000;
            request.Credentials = new NetworkCredential(username, password);
            request.PreAuthenticate = true;
            request.KeepAlive = true;
            try
            {
                using (var response = (HttpWebResponse)await request.GetResponseAsync())
                {
                    string contentType = response.ContentType;
                    Console.WriteLine("Content-Type: " + contentType);

                    using (var stream = response.GetResponseStream())
                    {
                        if (contentType != null && contentType.StartsWith("multipart/mixed"))
                        {
                            string boundary = GetBoundary(contentType);
                            await ParseMultipartAsync(stream, boundary, OprationType);
                        }
                        else
                        {
                            using (var reader = new StreamReader(stream))
                            {
                                string text = await reader.ReadToEndAsync();
                                // Console.WriteLine("Response:\n" + text);
                            }
                        }
                    }
                }
            }
            catch (WebException ex)
            {
                throw;

            }
        }





        static string GetBoundary(string contentType)
        {
            var parts = contentType.Split(new string[] { "boundary=" }, StringSplitOptions.None);
            if (parts.Length > 1)
                return parts[1].Trim();
            throw new Exception("Boundary not found in Content-Type header.");
        }

        async Task ParseMultipartAsync(Stream stream, string boundary, string OprationType)
        {
            byte[] boundaryBytes = Encoding.ASCII.GetBytes("--" + boundary);
            byte[] buffer = new byte[8192];
            MemoryStream partBuffer = new MemoryStream();

            while (true)
            {
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (bytesRead == 0)
                    break;

                partBuffer.Write(buffer, 0, bytesRead);
                byte[] data = partBuffer.ToArray();

                int boundaryIndex = IndexOf(data, boundaryBytes);
                if (boundaryIndex >= 0)
                {
                    // Split at boundary
                    byte[] partData = new byte[boundaryIndex];
                    Array.Copy(data, 0, partData, 0, boundaryIndex);

                    // Process part (check headers and save)
                    ProcessPartAsync(partData, OprationType);
                    partBuffer.Dispose();
                    Thread.Sleep(500);
                    //if (label1.Text == "2") { Thread.Sleep(1000 * 2); }
                    //
                    // Reset buffer after boundary
                    int remaining = data.Length - boundaryIndex - boundaryBytes.Length;
                    partBuffer = new MemoryStream();
                    if (remaining > 0)
                        partBuffer.Write(data, boundaryIndex + boundaryBytes.Length, remaining);
                }
            }
        }

        void ProcessPartAsync(byte[] partData, string OprationType)
        {
            string partText = Encoding.UTF8.GetString(partData);

            // Split headers and body
            int headerEnd = partText.IndexOf("\r\n\r\n");
            if (headerEnd < 0) return;
            string headers = partText.Substring(0, headerEnd);
            byte[] bodyBytes = new byte[partData.Length - (headerEnd + 4)];
            Array.Copy(partData, headerEnd + 4, bodyBytes, 0, bodyBytes.Length);

            if (headers.Contains("image/jpeg"))
            {
            }
            else if (headers.Contains("application/xml") || headers.Contains("text/xml"))
            {
                string xmlText = Encoding.UTF8.GetString(bodyBytes);
                GetPlateNumberFromXml(xmlText, OprationType);
                //Console.WriteLine($"📄 XML Received:\n{xmlText}\n");
            }

        }

        int IndexOf(byte[] buffer, byte[] pattern)
        {
            for (int i = 0; i < buffer.Length - pattern.Length + 1; i++)
            {
                bool match = true;
                for (int j = 0; j < pattern.Length; j++)
                {
                    if (buffer[i + j] != pattern[j]) { match = false; break; }
                }
                if (match) return i;
            }
            return -1;
        }






        string GetPlateNumberFromXml(string xml, string Type)
        {
            try
            {
                // Load XML document
                XDocument doc = XDocument.Parse(xml);
                // Define the namespace used in Hikvision ISAPI XML
                XNamespace ns = "http://www.isapi.org/ver20/XMLSchema";
                // Extract the plate number element
                string plate = doc.Descendants(ns + "licensePlate").FirstOrDefault()?.Value ?? "";
                // Optional: Get other useful data
                string color = doc.Descendants(ns + "color").FirstOrDefault()?.Value ?? "";
                string vehicleType = doc.Descendants(ns + "vehicleType").FirstOrDefault()?.Value ?? "";
                string dateTime = doc.Descendants(ns + "dateTime").FirstOrDefault()?.Value ?? "";
                string picNum = doc.Descendants(ns + "picNum").FirstOrDefault()?.Value ?? "";

                //
                if (Type == "GateIN")
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        lblLastTruck.ForeColor = Color.Green;
                        lblLastTruck.Text = plate + " " + DateTime.Now.ToString("HH:mm:ss");
                    });

                    if (LastAnprTruck != plate)
                    {
                        if (plate.ToLower() != "unknown")
                        {
                            int TranNumber = UpdateGateIn(plate);
                            if (TranNumber > 0)
                            {
                                this.Invoke((MethodInvoker)delegate
                                {
                                    lblLastIN.ForeColor = Color.Green;
                                    lblLastIN.Text = TranNumber.ToString() + "  " + plate + " " + DateTime.Now.ToString("HH:mm:ss");
                                });
                            }

                        }

                    }

                    LastAnprTruck = plate;
                }
                else
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        lblLastTruck_out.ForeColor = Color.Green;
                        lblLastTruck_out.Text = plate + " " + DateTime.Now.ToString("HH:mm:ss");
                    });

                    if (LastAnprTruck_Out != plate)
                    {
                        if (plate.ToLower() != "unknown")
                        {
                            int TranNumber = UpdateGateOut(plate);
                            if (TranNumber > 0)
                            {
                                this.Invoke((MethodInvoker)delegate
                                {
                                    lblLastOut.ForeColor = Color.Green;
                                    lblLastOut.Text = TranNumber.ToString() + "  " + plate + " " + DateTime.Now.ToString("HH:mm:ss");
                                });
                            }

                        }
                    }
                    LastAnprTruck_Out = plate;
                }
                return plate;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        private int UpdateGateIn(string _Trcukno)
        {
            string Query = "Select top(1) OTH_NO from vib_other_cane where OTH_GROSS=0 and OTH_TARE=0 and OTH_CANCEL=0 and OTH_GATEIN=0 and OTH_TRUCK='" + _Trcukno + "'";
            string Countdata = VibrantLib.Classes.oracle.OracleDb.get_String(Query, Constr.constr);
            if (Countdata.Trim().Length > 0)
            {

                Query = "update vib_other_cane set OTH_GATEIN=1,OTH_GATE_DT=getdate() where OTH_GROSS=0 and OTH_TARE=0 and OTH_CANCEL=0 and OTH_GATEIN=0 and oth_no='" + Countdata + "'";
                int a = VibrantLib.Classes.oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
                if (a > 0)
                {
                    return Convert.ToInt32(Countdata);
                }

            }
            return 0;
        }
        private int UpdateGateOut(string _Trcukno)
        {
            string Query = "Select top(1) OTH_NO from vib_other_cane where OTH_GATEIN=1 and OTH_CANCEL=9 and  OTH_GATEOUT=0 and OTH_TRUCK='" + _Trcukno + "' order by oth_no desc";
            string Countdata = VibrantLib.Classes.oracle.OracleDb.get_String(Query, Constr.constr);
            if (Countdata.Trim().Length > 0)
            {
                Query = "update vib_other_cane set OTH_GATEOUT=1,OTH_GATEOUT_DT=getdate() where  OTH_GATEOUT=0 and oth_no='" + Countdata + "'";
                int a = VibrantLib.Classes.oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
                if (a > 0)
                {
                    return Convert.ToInt32(Countdata);
                }

            }
            Query = "Select top(1) OTH_NO from vib_other_cane where OTH_GROSS>0 and OTH_TARE>0 and  OTH_GATEOUT=0 and OTH_TRUCK='" + _Trcukno + "' order by oth_no desc";
            Countdata = VibrantLib.Classes.oracle.OracleDb.get_String(Query, Constr.constr);
            if (Countdata.Trim().Length > 0)
            {
                Query = "update vib_other_cane set OTH_GATEOUT=1,OTH_GATEOUT_DT=getdate() where  OTH_GATEOUT=0 and oth_no='" + Countdata + "'";
                int a = VibrantLib.Classes.oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
                if (a > 0)
                {
                    return Convert.ToInt32(Countdata);
                }

            }
            return 0;
        }



        #endregion





        void dbitem_Click(object sender, EventArgs e)
        {
            try
            {
                temp.CheckState = CheckState.Unchecked;
                ToolStripMenuItem item = (ToolStripMenuItem)sender;
                string connectionstring = "Data source={0};  Initial Catalog={1};user id={2};password={3}; MultipleActiveResultSets=True";
                if (connectionpool.sqlpool.Count > 1)
                {
                    SqlConnection con = connectionpool.sqlpool[0];
                    if (con.State == ConnectionState.Open)
                    {
                        MDatabase mdb = (MDatabase)item.Tag;
                        con.Close();
                        string pwd = VibrantLib.utility.utility.ByteToString(mdb.Password);
                        Constr.constr = string.Format(connectionstring, mdb.Server, mdb.Database, mdb.UserID, pwd);
                        Constr.DatabaseName = mdb.Database;
                        Connection.sqlcon = new SqlConnection(Constr.constr);
                        connectionpool.sqlpool[0] = Connection.sqlcon;
                        Connection.sqlcon.Open();
                        if (mdb.Database == Constr.DatabaseName)
                        {
                            temp = null;
                            temp = item;
                            temp.CheckState = CheckState.Checked;
                        }
                        MessageBox.Show("Connection Changed");
                        LBLDatabaseName.Text = "DB  " + Constr.DatabaseName;
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        //public void CheckVersion()
        //{
        //    VibrantLib.Classes.Season season = new VibrantLib.Classes.Season();
        //    string softwareversion = Application.ProductVersion;
        //    if (season.IsHigherVersion(softwareversion))
        //    {
        //        if (season.UpdateSoftwareVersion(softwareversion))
        //        {
        //            ControlParameters parameters = new ControlParameters();
        //            parameters.Initialize();
        //            // query initialize
        //            season.ExecuteInitQuery(Properties.Resources.query);

        //        }
        //        else
        //        {
        //            MessageBox.Show(utility.LibraryErrorMsg);
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("Please Contact To IT For New Software Version");
        //          Application.Exit();

        //    }
        //}
        IEnumerable<string> menulist;
        private void ShowMenuAccordingToAction(List<formaction> userformactions)
        {
            menulist = userformactions.Select(s => s.menu).Distinct();
            foreach (ToolStripItem menu in menuStrip1.Items)
            {
                visibletruelist.Add(menu);
                visiblerelatedmenu((ToolStripMenuItem)menu);
                visibletruelist.Remove(menu);
            }
        }

        List<ToolStripItem> visibletruelist = new List<ToolStripItem>();
        private void visiblerelatedmenu(ToolStripMenuItem topmenu)
        {
            foreach (ToolStripItem menu in topmenu.DropDownItems)
            {
                if (menulist.Contains(menu.Name))
                {
                    menu.Visible = true;
                    setvisiblefromlist();
                }
                else
                {
                    visibletruelist.Add(menu);
                    visiblerelatedmenu((ToolStripMenuItem)menu);
                    visibletruelist.Remove(menu);
                }
            }

        }

        private void setvisiblefromlist()
        {
            foreach (ToolStripItem item in visibletruelist)
            {
                item.Visible = true;
            }
        }
        private void HideAllMenuItems(ToolStripMenuItem topmenuitem)
        {
            foreach (ToolStripMenuItem menuitem in topmenuitem.DropDownItems)
            {
                if (menuitem.DropDownItems.Count > 0)
                {
                    HideAllMenuItems(menuitem);
                    menuitem.Visible = false;
                }
                else
                {
                    menuitem.Visible = false;
                }
            }
        }
        [StructLayout(LayoutKind.Sequential)]
        public struct SYSTEMTIME
        {
            public short wYear;
            public short wMonth;
            public short wDayOfWeek;
            public short wDay;
            public short wHour;
            public short wMinute;
            public short wSecond;
            public short wMilliseconds;
        }
        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool SetSystemTime(ref SYSTEMTIME st);

        private void timer1_Tick(object sender, EventArgs e)
        {
            //try
            //{
            //    timer1.Stop();
            //    LBLDateTime.Text = Constr.getDateTimeWL().ToString("dd/MM/yyyy hh:mm tt");
            //    if (DateTime.Now.Subtract(GWControl.dtLastRFReadTime).TotalSeconds > 5)
            //    {
            //        GWControl.RFTAG = "UHF53454351";
            //        this.Invoke((MethodInvoker)delegate
            //        {
            //            lblUHFDATA.Text = "";
            //        });
            //    }
            //}
            //catch (Exception ex)
            //{
            //    timer1.Interval = 1000 * 60;
            //    timer1.Start();
            //}
            //finally
            //{
            //    timer1.Interval = 1000 * 60;
            //    timer1.Start();
            //}
        }
        public void activateSideMenu(Panel menuPanel)
        {
            menuPanel.Visible = true;
            foreach (Panel p in menupanels)
            {
                if (p != menuPanel && p.Visible)
                {
                    p.Visible = false;
                }
            }
        }
        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void activityToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void transactionsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        public void callform(ToolStripMenuItem menuitem)
        {
            CurrentMenu = menuitem.Name;
            bool match = false;
            foreach (Form form in this.MdiChildren)
            {
                if (frm.Text == form.Text)
                {
                    form.Activate();
                    TabPage tp = ((TabPage)form.Tag);
                    tabForm.SelectedTab = tp;
                    match = true;
                }
            }
            if (match == false)
            {
                tabForm.Visible = true;
                TabPage tp = new TabPage(frm.Text.Trim());
                tp.Enter += tp_Enter;
                tp.Tag = frm;
                frm.Tag = tp;
                tabForm.TabPages.Add(tp);
                tabForm.SelectedTab = tp;
                frm.FormClosed += frm_FormClosed;

                frm.MdiParent = this;
                frm.MenuName = CurrentMenu;
                Constr.CurrentFormName = string.Format("{0}/{1}={2}", CurrentMenu, frm.Name, frm.Text);
                frm.Dock = DockStyle.Fill;
                frm.FormBorderStyle = FormBorderStyle.None;
                frm.Show();
                if (frm.Controls.ContainsKey("p_main"))
                {
                    new works().SetInCenter(frm, frm.Controls["p_main"]);
                }
                frm.Activated += frm_Activated;
                frm = null;
            }
            if (this.MdiChildren.Count() > 0)
            {
                tableLayoutPanel1.Visible = false;
            }

        }

        public void CloseAndOpenform(SForm frm, ToolStripMenuItem menuitem)
        {
            this.frm = frm;
            CurrentMenu = menuitem.Name;
            foreach (Form form in this.MdiChildren)
            {
                if (frm.Text == form.Text)
                {
                    form.Close();
                }
            }

            tabForm.Visible = true;
            TabPage tp = new TabPage(frm.Text.Trim());
            tp.Enter += tp_Enter;
            tp.Tag = frm;
            frm.Tag = tp;
            tabForm.TabPages.Add(tp);
            tabForm.SelectedTab = tp;
            frm.FormClosed += frm_FormClosed;

            frm.MdiParent = this;
            frm.MenuName = CurrentMenu;
            Constr.CurrentFormName = string.Format("{0}/{1}={2}", CurrentMenu, frm.Name, frm.Text);
            frm.Dock = DockStyle.Fill;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Show();
            if (frm.Controls.ContainsKey("p_main"))
            {
                new works().SetInCenter(frm, frm.Controls["p_main"]);
            }
            frm.Activated += frm_Activated;
            frm = null;

        }
        void frm_Activated(object sender, EventArgs e)
        {
            SForm activatedform = (SForm)sender;
            CurrentMenu = activatedform.MenuName;
        }

        private void callform()
        {

            bool match = false;
            foreach (Form form in this.MdiChildren)
            {
                if (frm.Text == form.Text)
                {
                    form.Activate();
                    TabPage tp = ((TabPage)form.Tag);
                    tabForm.SelectedTab = tp;
                    match = true;
                }
            }
            if (match == false)
            {
                tabForm.Visible = true;
                TabPage tp = new TabPage(frm.Text.Trim());
                tp.Enter += tp_Enter;
                tp.Tag = frm;
                frm.Tag = tp;
                tabForm.TabPages.Add(tp);
                tabForm.SelectedTab = tp;
                frm.FormClosed += frm_FormClosed;

                frm.MdiParent = this;

                frm.Dock = DockStyle.Fill;
                frm.FormBorderStyle = FormBorderStyle.None;
                frm.Show();
                if (frm.Controls.ContainsKey("p_main"))
                {
                    new works().SetInCenter(frm, frm.Controls["p_main"]);
                }

            }
        }


        void frm_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                Form frm = (Form)sender;
                TabPage tp = (TabPage)frm.Tag;
                tabForm.TabPages.Remove(tp);

                // get active mdi children
                Form activeform = this.ActiveMdiChild;
                tp = (TabPage)activeform.Tag;
                tp.Select();
            }
            catch
            { }
            if (this.MdiChildren.Count() > 1)
            {
                tableLayoutPanel1.Visible = false;
            }
            else
            {
                tableLayoutPanel1.Visible = true;
            }
        }

        void tp_Enter(object sender, EventArgs e)
        {
            try
            {
                TabPage tp = ((TabPage)sender);
                Form frm = (Form)tp.Tag;
                frm.Activate();
            }
            catch
            {

            }

        }

        public string Current_Status
        {
            get
            {
                return this.lbl_work_status.Text;
            }
            set
            {
                this.lbl_work_status.Text = value;
            }
        }

        /// <summary>
        /// Sunil Code 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
            }
            //foreach (Control ctr in this.Controls)
            //{
            //    if (ctr is MdiClient)
            //        ctr.BackgroundImage = Properties.Resources.Bindal;
            //}
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            /// when form will going to close
            /// created 2016-10-25
            /// User will Free when close
            /// 
            //usermanagement.Set_UserLogout();
            if (m_IsConnected)
            {

                Task.Run(() =>
                {
                    try
                    {
                        if (m_ReaderAPI != null && m_ReaderAPI.IsConnected)
                        {
                            m_ReaderAPI.Actions.Inventory.Stop();
                            m_ReaderAPI.Disconnect();
                            m_IsConnected = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error disconnecting: " + ex.Message);
                    }
                });
            }
            if (Connection.sqlcon != null)
                Connection.sqlcon.Close();
            GWControl.setLogOut();


        }


        private void purchaseTokenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.MANUAL_WEIGHTMENT == 1)
            {
                frm = new Weighment.MPurchaseTokenCaneWeighment();
                callform(purchaseTokenToolStripMenuItem);
            }
            else
            {
                frm = new Weighment.PurchaseTokenCaneWeighment();
                callform(purchaseTokenToolStripMenuItem);
            }
        }

        private void centreTokenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.MANUAL_WEIGHTMENT == 1)
            {
                frm = new Weighment.MToken();
                callform(purchaseTokenToolStripMenuItem);
            }
            else
            {
                frm = new Weighment.Token();
                callform(centreTokenToolStripMenuItem);
            }
        }

        private void settingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.SetPort();
            callform(settingToolStripMenuItem);
        }

        private void paymentLockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm = new Weighments.MillPurchyPaymentLock();
            //callform(paymentLockToolStripMenuItem);
        }

        private void cancleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm = new Weighments.CancelForm();
            //callform(cancleToolStripMenuItem);
        }

        private void checkPrintFromToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm = new Check_Form();
            //callform(checkPrintFromToolStripMenuItem);
        }

        private void dailyCrushingReportToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void centreReceiptsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void yardPositionToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        bool CheckAnOtherWeightForm()
        {
            List<string> frmnames = new List<string>();
            frmnames.Add("PurchaseGrossCaneWeighment");
            frmnames.Add("Gross Weighment (Truck) (CanTrGross)");
            frmnames.Add("PurchaseTareCaneWeighment");
            frmnames.Add("Centre Tare Weighment (Truck)");
            bool CheckFormOpen = false;
            foreach (Form form in this.MdiChildren)
            {
                if (frm.Text == form.Text)
                {
                    return false;
                }
                if (frmnames.Any(s => s.Contains(form.Text)))
                {
                    MessageBox.Show("Please Close " + form.Text + " First");
                    CheckFormOpen = true;
                    break;
                }
            }
            return CheckFormOpen;
        }



        //private void parameterGroupToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frm = new Parameters.ParameterGroup();
        //    callform(parameterGroupToolStripMenuItem);
        //}

        private void centreGrossToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.MANUAL_WEIGHTMENT == 1)
            {
                frm = new Weighment.MGrossWeighment();
                if (!CheckAnOtherWeightForm())
                {
                    callform(centreGrossToolStripMenuItem);
                }
            }
            else
            {
                frm = new Weighment.GrossWeighment();
                callform(centreGrossToolStripMenuItem);
            }
        }

        private void purchaseGrossToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.MANUAL_WEIGHTMENT == 1 && GWControl.FACTORY_CODE != 50)
            {
                frm = new Weighment.MPurchaseGrossCaneWeighment();
                if (!CheckAnOtherWeightForm())
                {
                    callform(purchaseTokenToolStripMenuItem);
                }
            }
            else if (GWControl.MANUAL_WEIGHTMENT == 1 && GWControl.FACTORY_CODE == 50)
            {
                frm = new Weighment.MPurchaseGrossCaneWeighment_Gola();
                if (!CheckAnOtherWeightForm())
                {
                    callform(purchaseTokenToolStripMenuItem);
                }
            }
            else
            {
                frm = new Weighment.PurchaseGrossCaneWeighment();
                callform(purchaseGrossToolStripMenuItem);
            }
        }

        private void purchaseTareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.MANUAL_WEIGHTMENT == 1)
            {
                frm = new Weighment.MPurchaseTareCaneWeighment();
                if (!CheckAnOtherWeightForm())
                {
                    callform(purchaseTareToolStripMenuItem);
                }
            }
            else
            {
                frm = new Weighment.PurchaseTareCaneWeighment();
                callform(purchaseTareToolStripMenuItem);
            }
        }

        private void centreTareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.MANUAL_WEIGHTMENT == 1)
            {
                frm = new Weighment.MTareWeighment();
                if (!CheckAnOtherWeightForm())
                {
                    callform(centreTareToolStripMenuItem);
                }
            }
            else
            {
                frm = new Weighment.TareWeighment();
                callform(centreTareToolStripMenuItem);
            }

        }

        private void cancelRecieptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm = new Weighments.RecieptCancel();
            //callform(cancelRecieptToolStripMenuItem);
        }

        //private void gatePurchaseToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frm = new CaneDevelopment.Weighments.GatePurchase();
        //    callform(gatePurchaseToolStripMenuItem);
        //}

        private void cardNumberAsignToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.AsignCardNumber();
            callform(cardNumberAsignToolStripMenuItem);
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm = new CaneDevelopment.Weighments.UsbPrint();
            //callform(printToolStripMenuItem);
        }

        private void purchyModifiedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Constr.user.u_code == 1001)
            {
                frm = new CaneDevelopment.Weighments.PurchyModification();
                callform(cardNumberAsignToolStripMenuItem);
            }
        }

        private void hourlyCrushToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Report.FrmHourlyCrushingReport();
            callform(cardNumberAsignToolStripMenuItem);
        }

        private void crushReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.CrushReport();
            callform(cardNumberAsignToolStripMenuItem);
        }

        private void weightmentsheetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.WieghtmentSheet();
            callform(cardNumberAsignToolStripMenuItem);
        }

        private void dailyCrushingReportToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Report.frmDailyCrushingReoprt();
            callform(cardNumberAsignToolStripMenuItem);
        }

        private void centreReceiptsReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Reports.Centre.frmCenWisCaneRecSumm();
            callform(cardNumberAsignToolStripMenuItem);
        }

        private void enquiryToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }



        private void yardPositionToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

            frm = new CaneDevelopment.Report.YardPosition();
            callform(cardNumberAsignToolStripMenuItem);

        }

        private void cardFreeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.CardFree();
            callform(cardFreeToolStripMenuItem);
        }

        private void transporterToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }


        private void returnBankSummaryCoopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ReturnBankSummary();
            //callform(bankSummaryToolStripMenuItem);    
        }

        private void gateFreeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm = new CaneDevelopment.Report.FreePurchyUpdate();
            //callform(gateFreeToolStripMenuItem);
        }

        private void hHCControlToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void kantaMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.Katta();
            callform(kantaMasterToolStripMenuItem);
        }

        private void parameterSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.ParameterSetting();
            callform(parameterSettingToolStripMenuItem);
        }

        private void refreshParameterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Constr.constr != null)
            {
                GWControl.SetData(0);
                MessageBox.Show("PARAMETER REFRESH SUCCESSFULLY");
                //TYPE PRINT.VIB>LPT1"
                //ProcessStartInfo processinfo = new ProcessStartInfo("cmd.exe", "/c TYPE PRINT.VIB");
                //Process.Start(processinfo);

            }
        }

        private void purchaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Enquiry.PurchaseReIssuance();
            callform(purchaseToolStripMenuItem);
        }

        private void purchaseExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.PURCHASE_EXIT_COUNTER_IMPLEMENT == 1)
            {
                frm = new PurchaseExit();
                callform(purchaseExitToolStripMenuItem);
            }
            else
            {
                MessageBox.Show("EXIT COUNTER NOT ALLOWED");
            }
        }

        private void centreExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.CENTRE_EXIT_COUNTER_IMPLEMENT == 1)
            {
                frm = new CentreExit();
                callform(centreExitToolStripMenuItem);
            }
            else
            {
                MessageBox.Show("EXIT COUNTER NOT ALLOWED");
            }
        }

        private void centreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Enquiry.CentreReIssuance();
            callform(centreToolStripMenuItem);
        }

        private void printSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Tool.PurchyPrintingSetting();
            callform(printSettingToolStripMenuItem);
        }
        private void purchaseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new Weighment.PurchaseReprint();
            callform(printSettingToolStripMenuItem);
        }

        private void centreToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new Weighment.CentreReprint();
            callform(centreToolStripMenuItem1);
        }

        private void purchaseToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frm = new Enquiry.PurchaseCancel();
            callform(purchaseToolStripMenuItem2);
        }

        private void centreToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frm = new Enquiry.CentreCancel();
            callform(centreToolStripMenuItem2);
        }

        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void allowParameterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.WeightmentParamUser();
            callform(allowParameterToolStripMenuItem);
        }
        private void actionMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.ActionMenu();
            callform(actionMenuToolStripMenuItem);
        }

        private void actionUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.ActionUser();
            callform(actionUserToolStripMenuItem);
        }

        private void userMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.UserMaster();
            callform(userMasterToolStripMenuItem);
        }

        private void allowAbnormalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.Abnormal_Allow();
            callform(allowAbnormalToolStripMenuItem);
        }

        private void validateCounterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.ValidateCounter();
            callform(validateCounterToolStripMenuItem);
        }

        private void abnormalControlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.AbnormalControl();
            callform(abnormalControlToolStripMenuItem);
        }

        private void abnormalRightsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.AbnormalRights();
            callform(abnormalRightsToolStripMenuItem);
        }

        private void abnormalApprovedUserRightsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.AbnormalAppRights();
            callform(abnormalApprovedUserRightsToolStripMenuItem);
        }

        private void manualTokenNoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.ManualTokenNo();
            callform(manualTokenNoToolStripMenuItem);
        }

        private void userReleaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.UserRelease();
            callform(userReleaseToolStripMenuItem);
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.ChangePassword();
            callform(changePasswordToolStripMenuItem);
        }
        private void enquiryToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Enquiry.WeighmentsEnquiry();
            callform(enquiryToolStripMenuItem1);
        }

        private void issuedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.IssuedQuery();
            callform(issuedQueryToolStripMenuItem);
        }

        private void purchaseTokenToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Enquiry.TokenEnquiry(purchaseTokenToolStripMenuItem1);
            callform(purchaseTokenToolStripMenuItem1);
        }

        private void purchaseGrossToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.GrossEnquiry(purchaseGrossToolStripMenuItem1);
            callform(purchaseGrossToolStripMenuItem1);
        }

        private void centreTokenToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Enquiry.TruckTokenEnquiry(centreTokenToolStripMenuItem1);
            callform(centreTokenToolStripMenuItem1);
        }

        private void centreGrossToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Enquiry.TruckdatEnq(centreGrossToolStripMenuItem1);
            callform(centreGrossToolStripMenuItem1);
        }

        private void millPurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Enquiry.MillPurSearch(millPurToolStripMenuItem);
            callform(millPurToolStripMenuItem);
        }

        private void challanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Enquiry.ChallanEnquiry(challanToolStripMenuItem);
            callform(challanToolStripMenuItem);
        }

        private void gatePendingGrossToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.GrossPending();
            callform(gatePendingGrossToolStripMenuItem);
        }

        private void gatePendingTareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.TarePending();
            callform(gatePendingTareToolStripMenuItem);
        }

        private void centrePendingGrossToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.TokenPending();
            callform(centrePendingGrossToolStripMenuItem);
        }

        private void centrePendingTareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.CentreTarePending();
            callform(centrePendingTareToolStripMenuItem);
        }
        private void frmMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (tabForm.TabCount == 0)
            {
                weighmentToolStripMenuItem.Select();
                menuStrip1.Focus();
            }
            else if (e.KeyData == Keys.F10)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do You Want Exit ?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void pressmudToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Pressmud();
            callform(pressmudToolStripMenuItem);
        }

        private void cancelPressmudToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.PressmudCancel();
            callform(cancelPressmudToolStripMenuItem);
        }

        private void pressmudSpecialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.PressmudSpecial();
            callform(pressmudSpecialToolStripMenuItem);
        }

        private void pressmudReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.PresssMudBookingReport();
            callform(pressmudReportToolStripMenuItem);
        }

        private void gatePassToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //int Is_Smart = 0;
            //try
            //{
            //    if (ConfigurationManager.AppSettings["OthSmart"].ToString() != null)
            //    {
            //        int.TryParse(ConfigurationManager.AppSettings["OthSmart"].ToString(), out Is_Smart);
            //    }
            //}
            //catch (Exception ex)
            //{
            //}


            //if (Is_Smart == 1)
            //{
            //    frm = new CaneDevelopment.Weighments.Other.Oth_GatePassSmart();
            //    callform(gatePassToolStripMenuItem);
            //}
            //else
            //{
            frm = new CaneDevelopment.Weighments.Other.Oth_GatePass();
            callform(gatePassToolStripMenuItem);

        }

        private void weightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //int Is_Smart = GWControl.KANTA_SEQ_FREE;
            //if (GWControl.OTH_TOKEN_IMPLEMENT == 1)
            //{
            //    if (Is_Smart == 1)
            //    {
            frm = new CaneDevelopment.Weighment.Other.Oth_SugarWeightSmart();
            callform(gatePassToolStripMenuItem);
            //    }
            //    else
            //    {
            //        frm = new CaneDevelopment.Weighment.Other.Oth_SugarWeight();
            //        callform(gatePassToolStripMenuItem);
            //    }
            //}
        }

        private void hourlyCrusingReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.FACTORY_CODE == 63)
            {
                frm = new CaneDevelopment.Report.HCrusingReport();
                callform(hourlyCrusingReportToolStripMenuItem);
            }
            else
            {
                frm = new CaneDevelopment.Report.HourlyCrusingReport();
                callform(hourlyCrusingReportToolStripMenuItem);
            }
        }

        private void allowAbnormalToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Other.Oth_Abnormal_Allow();
            callform(allowAbnormalToolStripMenuItem1);
        }

        private void cancelToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighment.Other.Oth_Cancel();
            callform(cancelToolStripMenuItem1);
        }

        private void reprintToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighment.Other.Oth_Reprint();
            callform(reprintToolStripMenuItem);
        }

        private void sugarDistributionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.SugarSales();
            callform(sugarDistributionToolStripMenuItem);
        }

        private void enquiryToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Other.OtherTokenEnquiry(enquiryToolStripMenuItem2);
            callform(enquiryToolStripMenuItem2);
        }
        private void dongaLimitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.ValidateYard(dongaLimitToolStripMenuItem);
            callform(dongaLimitToolStripMenuItem);
        }

        private void otherWeightmwntReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Report.OtherWeightReport();
            callform(otherWeightmwntReportToolStripMenuItem);
        }

        private void otherWeighmentBackupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.Other.OtherWeighmentBackup();
            callform(otherWeighmentBackupToolStripMenuItem);
        }

        private void otherWeighmentBackupReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Report.OtherWeightBackupReport();
            callform(otherWeighmentBackupReportToolStripMenuItem);
        }

        private void abnormalRightsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Oth_AbnormalRights();
            callform(abnormalRightsToolStripMenuItem1);
        }

        private void itemMaterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Other_ItemMaster(itemMaterToolStripMenuItem);
            callform(itemMaterToolStripMenuItem);
        }

        private void serverPrintToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.ServerPrint();
            callform(serverPrintToolStripMenuItem);
        }

        private void gatePassToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Other.Dist_GatePass();
            callform(gatePassToolStripMenuItem1);
        }

        private void weightToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighment.Other.Dist_Weight();
            callform(weightToolStripMenuItem1);
        }

        private void purchyPortingToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frm = new CaneDevelopment.Weighments.PurchyPorting();
            callform(purchyPortingToolStripMenuItem);
        }

        private void actualTareWtMoreThanMaxTareWtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ActualTareWtisMorethanMaxTareWt();
            callform(actualTareWtMoreThanMaxTareWtToolStripMenuItem);
        }

        private void actualTareWtMoreThanMaxTareWtToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ActualTareWtislessthanMinTareWt();
            callform(actualTareWtMoreThanMaxTareWtToolStripMenuItem);
        }

        private void actualTareWtMoreThanMaxTareWtReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ActualTRWtisMorethanMaxTRWtinRecipt();
            callform(actualTareWtMoreThanMaxTareWtReciptToolStripMenuItem);
        }

        private void actualTareWtLessThanMinTareWtReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ActualTRWtisLessthanMinTRWtinRecipt();
            callform(actualTareWtLessThanMinTareWtReciptToolStripMenuItem);
        }

        private void actualGrossWtMoreThanMaxGrossWtToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frm = new CaneDevelopment.Report.ActualGrossWtisMorethanMaxGrossWt();
            callform(actualGrossWtMoreThanMaxGrossWtToolStripMenuItem);
        }

        private void actualGrossWtLessThanLessGrossWtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ActualGrossWtislessthanMinGrossWt();
            callform(actualGrossWtLessThanLessGrossWtToolStripMenuItem);
        }

        private void grossAndTokenMaxTimeDiffInHourToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DiffinTokenAndGrossTimemorethXhour();
            callform(grossAndTokenMaxTimeDiffInHourToolStripMenuItem);
        }

        private void grossAndTokenMinTimeDiffInHourToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DiffinTokenAndGrossTimeminmumthXhour();
            callform(grossAndTokenMinTimeDiffInHourToolStripMenuItem);
        }

        private void grossWeightDifferenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.GrossWeightDiffrenceinRecipt();
            callform(grossWeightDifferenceToolStripMenuItem);
        }

        private void grossWeightDifferenceInMinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DiffingrosstareMintimeinminutes();
            callform(grossWeightDifferenceInMinToolStripMenuItem);
        }

        private void grossWeightDifferenceInHoursToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DiffingrosstaretimeMorethaninhour();
            callform(grossWeightDifferenceInHoursToolStripMenuItem);
        }

        private void tareWeightDifferenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.TareWeightDifferenceinRecipt();
            callform(tareWeightDifferenceToolStripMenuItem);
        }

        private void unserialTokenToGrossInPurchaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.UnserialTokenToGrossinPurchase();
            callform(unserialTokenToGrossInPurchaseToolStripMenuItem);
        }

        private void unserialTokenToGrossInReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.UnserialTokenToGrossinRecipt();
            callform(unserialTokenToGrossInReciptToolStripMenuItem);
        }

        private void hourlyArrivalToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.HourlyCaneArrivalinNos();
            callform(hourlyArrivalToolStripMenuItem);
        }

        private void giraGannaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.GiraGanna();
            callform(giraGannaToolStripMenuItem);
        }

        private void hourlyArrivalQtyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.HourlyCaneArrivalinQtls();
            callform(hourlyArrivalQtyToolStripMenuItem);
        }

        private void hourlyUnloadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.HourlyUnloadedVechicles();
            callform(hourlyUnloadToolStripMenuItem);
        }

        private void consecutiveGrossWeightDifferencePurchaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ConsecutiveGrossWeightDiffrencePurchase();
            callform(consecutiveGrossWeightDifferencePurchaseToolStripMenuItem);
        }

        private void centreTruckLastTareAndNextTokenTimeDiffrenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.CentretrucklastTrAndnextTokenTime();
            callform(centreTruckLastTareAndNextTokenTimeDiffrenceToolStripMenuItem);
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.CentretrucklastTrAndnextTokenTime();
            callform(centreTruckLastTareAndNextTokenTimeDiffrenceToolStripMenuItem);
        }

        private void toolStripTruckTransit_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ChallanPendingReport();
            callform(toolStripTruckTransit);
        }

        private void overWeightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.OverWeightEnq(overWeightToolStripMenuItem);
            callform(overWeightToolStripMenuItem);
        }

        private void grossWtAndTareWtTimeDifferenceLessThanInMinutesReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DiffingrosstareMintimeinminutesinRecipt();
            callform(grossWtAndTareWtTimeDifferenceLessThanInMinutesReciptToolStripMenuItem);
        }

        private void grossWtAndTareWtTimeDifferenceMoreThanInHoursReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DiffingrosstareMorethantimeinHoursinRecipt();
            callform(grossWtAndTareWtTimeDifferenceMoreThanInHoursReciptToolStripMenuItem);
        }

        private void grossAndTokenTimeDifferenceInLessThanInMinutesReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DiffinTokenAndGrossTimeminmuminMinutesinRecipt();
            callform(grossAndTokenTimeDifferenceInLessThanInMinutesReciptToolStripMenuItem);
        }

        private void grossAndTokenTimeDifferenceInMoreThanInHoursReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DiffinTokenAndGrossTimeMorethanXhourinRecipt();
            callform(grossAndTokenTimeDifferenceInMoreThanInHoursReciptToolStripMenuItem);
        }

        private void actualGrossWtMoreThanMaxGrossWtInReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ActualGrossWtisMorethanMaxGrossWtinRecipt();
            callform(actualGrossWtMoreThanMaxGrossWtInReciptToolStripMenuItem);
        }

        private void actualGrossWtLessThanMaxGrossWtInReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ActualGrossWtislessthanMinGrossWtinRecipt();
            callform(actualGrossWtLessThanMaxGrossWtInReciptToolStripMenuItem);
        }

        private void varietyChangedReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.VarietyChangedform();
            callform(varietyChangedReportsToolStripMenuItem);
        }

        private void moreThanOneWeighmentForAParticularGrowerInADayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.Morethanoneweighmentforparticulargrowerinaday();
            callform(moreThanOneWeighmentForAParticularGrowerInADayToolStripMenuItem);
        }

        private void allInOneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.AllinoneReports();
            callform(allInOneToolStripMenuItem);
        }

        private void exitCounterToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighment.OtherExit();
            callform(exitCounterToolStripMenuItem1);
        }

        private void crushingReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.CrushingReport();
            callform(crushingReportToolStripMenuItem);
        }

        private void modeMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.ModeMaster();
            callform(manualTokenNoToolStripMenuItem);
        }

        private void centreMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.CentreMaster();
            callform(centreMasterToolStripMenuItem);
        }

        private void officerMasterToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.OfficerMaster();
            callform(officerMasterToolStripMenuItem1);
        }

        private void villageMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.VillageMaster();
            callform(villageMasterToolStripMenuItem);
        }

        private void growerMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.GrowerMaster();
            callform(growerMasterToolStripMenuItem);
        }

       

        private void purchaseGrossVerifyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.MANUAL_WEIGHTMENT == 0)
            {
                frm = new Weighment.VerifyGross();
                callform(purchaseGrossVerifyToolStripMenuItem);
            }
            else
            {
                verifyGrossToolStripMenuItem.Visible = false;
            }

        }

      

        private void vendorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.VendorMaster(vendorToolStripMenuItem);
            callform(vendorToolStripMenuItem);
        }

        private void top_panel_Paint(object sender, PaintEventArgs e)
        {

        }

       

        private void cardReissuanceToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighment.Other.CardReissuance();
            callform(cardReissuanceToolStripMenuItem1);
        }



        private void reportToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.OtherWeightReportXML();
            callform(reportToolStripMenuItem1);
        }

        private void autoTokenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Other.Oth_AutoToken();
            callform(autoTokenToolStripMenuItem);
        }

        private void cardMappingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Other.Oth_CardMST();
            callform(cardMappingToolStripMenuItem);
        }

       

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ActivityToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void otherWeighmentToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void anprAllowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.AnprCheck();
            callform(anprAllowToolStripMenuItem);
        }

        private void dataImportToolToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        //private void pressmudToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frm = new CaneDevelopment.Weighments.Pressmud();
        //    callform(pressmudToolStripMenuItem);
        //}

        //private void cancelPressmudToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frm = new CaneDevelopment.Weighments.PressmudCancel();
        //    callform(cancelPressmudToolStripMenuItem);
        //}
    }
}
