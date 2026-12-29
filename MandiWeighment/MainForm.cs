using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using MandiWeighment.Data;

namespace MandiWeighment
{
    public class MainForm : Form
    {
        private readonly ToolStripMenuItem kantaMenu;
        private readonly ToolStripMenuItem userMenu;
        private readonly ToolStripMenuItem weighmentMenu;
        private readonly ToolStripMenuItem parameterMenu;
        private readonly ToolStripMenuItem abnormalMenu;
        private readonly ToolStripMenuItem abnormalRightsMenu;
        private readonly ToolStripMenuItem printSettingMenu;
        private readonly ToolStripMenuItem ftpSettingMenu;
        private bool sessionStarted;
        private readonly Timer ftpTimer = new Timer { Interval = 60000 };
        private readonly ToolStripStatusLabel ftpStatus = new ToolStripStatusLabel("Starting application...");
        private bool ftpRunning;
        private bool ftpRetryRequested;
        private bool sessionStarting;
        private bool closeAfterSessionStarts;

        public MainForm()
        {
            Text = "Mandi Weighment";
            IsMdiContainer = true;
            WindowState = FormWindowState.Maximized;
            Font = new Font("Calibri", 10F);

            MenuStrip menu = new MenuStrip();
            ToolStripMenuItem master = new ToolStripMenuItem("Master");
            kantaMenu = new ToolStripMenuItem("Weighbridge Master");
            userMenu = new ToolStripMenuItem("User Master");
            ToolStripMenuItem activity = new ToolStripMenuItem("Activity");
            weighmentMenu = new ToolStripMenuItem("Mandi Weighment");
            abnormalMenu = new ToolStripMenuItem("Abnormal Approval");
            ToolStripMenuItem tools = new ToolStripMenuItem("Tool");
            parameterMenu = new ToolStripMenuItem("Parameter Setting");
            abnormalRightsMenu = new ToolStripMenuItem("Mandi Abnormal Rights");
            printSettingMenu = new ToolStripMenuItem("Print Setting");
            ftpSettingMenu = new ToolStripMenuItem("Setting");
            kantaMenu.Visible = false;
            userMenu.Visible = false;
            weighmentMenu.Visible = false;
            parameterMenu.Visible = false;
            abnormalMenu.Visible = false;
            abnormalRightsMenu.Visible = false;
            printSettingMenu.Visible = false;
            ftpSettingMenu.Visible = false;
            kantaMenu.Click += KantaMenu_Click;
            userMenu.Click += UserMenu_Click;
            weighmentMenu.Click += WeighmentMenu_Click;
            parameterMenu.Click += ParameterMenu_Click;
            abnormalMenu.Click += AbnormalMenu_Click;
            abnormalRightsMenu.Click += AbnormalRightsMenu_Click;
            printSettingMenu.Click += PrintSettingMenu_Click;
            ftpSettingMenu.Click += delegate { ShowMdiChild(delegate { return new Forms.SettingsForm(); }); };
            master.DropDownItems.Add(kantaMenu);
            master.DropDownItems.Add(userMenu);
            menu.Items.Add(master);
            activity.DropDownItems.Add(weighmentMenu);
            activity.DropDownItems.Add(abnormalMenu);
            menu.Items.Add(activity);
            tools.DropDownItems.Add(parameterMenu);
            tools.DropDownItems.Add(abnormalRightsMenu);
            tools.DropDownItems.Add(printSettingMenu);
            tools.DropDownItems.Add(ftpSettingMenu);
            menu.Items.Add(tools);
            Controls.Add(menu);
            StatusStrip status = new StatusStrip();
            status.Items.Add(ftpStatus);
            Controls.Add(status);
            ftpTimer.Tick += delegate { RetryFtpQueue(); };
            MainMenuStrip = menu;
            MainMenuStrip.Enabled = false;
            Load += MainForm_Load;
            FormClosing += MainForm_FormClosing;
            FormClosed += MainForm_FormClosed;
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                HashSet<string> permissions = await Task.Run(delegate
                {
                    InitializeSettings();
                    return GetPermissions();
                });
                if (IsDisposed || Disposing) return;
                ftpStatus.Text = "Starting user session...";
                sessionStarting = true;
                try
                {
                    await Task.Run((Action)StartSession);
                    sessionStarted = true;
                }
                finally { sessionStarting = false; }
                if (IsDisposed || Disposing) return;
                if (closeAfterSessionStarts)
                {
                    Close();
                    return;
                }
                ApplyPermissions(permissions);
                MainMenuStrip.Enabled = true;
                ftpTimer.Start();
                RetryFtpQueue();
            }
            catch (SqlException ex)
            {
                ShowInitializationFailure(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowInitializationFailure(ex.Message);
            }
            catch (ArgumentException ex)
            {
                ShowInitializationFailure(ex.Message);
            }
        }

        private void ShowInitializationFailure(string message)
        {
            if (IsDisposed || Disposing) return;
            MessageBox.Show(this, "Unable to initialize the application: " + message);
            Close();
        }

        private static void InitializeSettings()
        {
            string hostName = Environment.MachineName;
            string macAddress = SystemInfo.GetMACAddress();
            string localIPAddress = SystemInfo.GetLocalIPAddress();
            string cpuId = SystemInfo.GetCPUID();
            string hdId = SystemInfo.HDID();
            GWControl.InitializeSystem(hostName, macAddress, localIPAddress, cpuId, hdId);
            GWControl.LoadWeightParameters();
        }

        private static HashSet<string> GetPermissions()
        {
            HashSet<string> permissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (string.Equals(Constr.currentuser, "SU", StringComparison.OrdinalIgnoreCase))
                return permissions;

            const string query = @"SELECT m.AM_NAME FROM ActionMenu m
JOIN ActionUser u ON m.AM_CODE = u.AU_AMCODE
WHERE ISNULL(m.AM_STATUS, 0) = 1 AND u.AU_UCODE = @user";
            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@user", SqlDbType.NVarChar, 100).Value = Constr.currentuser;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        permissions.Add(reader["AM_NAME"].ToString());
                    }
                }
            }
            return permissions;
        }

        private void ApplyPermissions(HashSet<string> permissions)
        {
            bool superUser = string.Equals(Constr.currentuser, "SU", StringComparison.OrdinalIgnoreCase);
            kantaMenu.Visible = superUser || permissions.Contains("kantaMasterToolStripMenuItem");
            userMenu.Visible = superUser || permissions.Contains("userMasterToolStripMenuItem");
            weighmentMenu.Visible = superUser || permissions.Contains("mandiWeighmentToolStripMenuItem");
            parameterMenu.Visible = superUser || permissions.Contains("parameterSettingToolStripMenuItem");
            abnormalMenu.Visible = superUser || permissions.Contains("mandiAbnormalApprovalToolStripMenuItem");
            abnormalRightsMenu.Visible = superUser;
            printSettingMenu.Visible = superUser || permissions.Contains("printSettingToolStripMenuItem");
            ftpSettingMenu.Visible = superUser || permissions.Contains("mandiSettingsToolStripMenuItem");
        }

        private static void StartSession()
        {
            const string update = @"UPDATE VIBUSERS SET MACHINE = @machine, LAST_LOGIN_DATE = GETDATE(), ISLOGIN = 1
WHERE UPPER(USER_LOGIN) = UPPER(@user)
AND (ISLOGIN = 0 OR UPPER(MACHINE) = UPPER(@machine) OR UPPER(USER_LOGIN) = 'SU')";
            const string log = @"INSERT INTO User_log (Usr_loginid, Usr_machine, Usr_logInDtTm)
VALUES (@user, @machine, GETDATE())";
            using (SqlConnection connection = new SqlConnection(Constr.constr))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    using (SqlCommand command = new SqlCommand(update, connection, transaction))
                    {
                        command.Parameters.Add("@user", SqlDbType.NVarChar, 100).Value = Constr.currentuser;
                        command.Parameters.Add("@machine", SqlDbType.NVarChar, 128).Value = GWControl.HostName;
                        if (command.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("The user is already logged in on another machine or no longer exists.");
                    }
                    using (SqlCommand command = new SqlCommand(log, connection, transaction))
                    {
                        command.Parameters.Add("@user", SqlDbType.NVarChar, 100).Value = Constr.currentuser;
                        command.Parameters.Add("@machine", SqlDbType.NVarChar, 128).Value = GWControl.HostName;
                        command.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (sessionStarting)
            {
                e.Cancel = true;
                closeAfterSessionStarts = true;
                ftpStatus.Text = "Waiting for session startup before closing...";
            }
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            ftpTimer.Stop();
            ftpTimer.Dispose();
            if (!sessionStarted)
                return;
            try
            {
                const string update = "UPDATE VIBUSERS SET ISLOGIN = 0 WHERE UPPER(USER_LOGIN) = UPPER(@user)";
                const string log = @"UPDATE User_log SET USR_LOGOUTDTTM = GETDATE()
WHERE UPPER(USR_LOGINID) = UPPER(@user) AND USR_LOGINDTTM =
    (SELECT MAX(USR_LOGINDTTM) FROM User_log WHERE UPPER(USR_LOGINID) = UPPER(@user))";
                using (SqlConnection connection = new SqlConnection(Constr.constr))
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        using (SqlCommand command = new SqlCommand(update, connection, transaction))
                        {
                            command.Parameters.Add("@user", SqlDbType.NVarChar, 100).Value = Constr.currentuser;
                            command.ExecuteNonQuery();
                        }

                        using (SqlCommand command = new SqlCommand(log, connection, transaction))
                        {
                            command.Parameters.Add("@user", SqlDbType.NVarChar, 100).Value = Constr.currentuser;
                            command.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Logout failed: " + ex.Message);
            }
        }

        internal async void RetryFtpQueue()
        {
            if (ftpRunning)
            {
                ftpRetryRequested = true;
                return;
            }
            ftpRunning = true;
            ftpStatus.Text = "FTP queue: checking...";
            try
            {
                await Task.Run(delegate { FtpTransfer.ProcessQueue(); });
                if (!IsDisposed) ftpStatus.Text = "FTP queue: up to date";
            }
            catch (SqlException ex) { SetFtpFailure(ex.Message); }
            catch (WebException ex) { SetFtpFailure(ex.Message); }
            catch (IOException ex) { SetFtpFailure(ex.Message); }
            catch (UnauthorizedAccessException ex) { SetFtpFailure(ex.Message); }
            catch (InvalidOperationException ex) { SetFtpFailure(ex.Message); }
            finally
            {
                ftpRunning = false;
                if (ftpRetryRequested && !IsDisposed)
                {
                    ftpRetryRequested = false;
                    RetryFtpQueue();
                }
            }
        }

        private void SetFtpFailure(string message)
        {
            if (!IsDisposed)
                ftpStatus.Text = "FTP queue: retry pending - " + message;
        }

        private void KantaMenu_Click(object sender, EventArgs e)
        {
            ShowMdiChild(delegate
            {
                Master.WeighbridgeMaster form = new Master.WeighbridgeMaster();
                form.MenuName = "kantaMasterToolStripMenuItem";
                return form;
            });
        }

        private void UserMenu_Click(object sender, EventArgs e)
        {
            ShowMdiChild(delegate
            {
                Weighments.UserMaster form = new Weighments.UserMaster();
                form.MenuName = "userMasterToolStripMenuItem";
                return form;
            });
        }

        private void WeighmentMenu_Click(object sender, EventArgs e)
        {
            ShowMdiChild(delegate { return new Forms.MandiWeighmentForm(); });
        }

        private void ParameterMenu_Click(object sender, EventArgs e)
        {
            ShowMdiChild(delegate
            {
                Weighments.ParameterSetting form = new Weighments.ParameterSetting();
                form.MenuName = "parameterSettingToolStripMenuItem";
                return form;
            });
        }

        private void AbnormalMenu_Click(object sender, EventArgs e)
        {
            ShowMdiChild(delegate { return new Forms.Oth_Abnormal_Allow(); });
        }

        private void AbnormalRightsMenu_Click(object sender, EventArgs e)
        {
            ShowMdiChild(delegate { return new Forms.Oth_AbnormalRights(); });
        }

        private void PrintSettingMenu_Click(object sender, EventArgs e)
        {
            ShowMdiChild(delegate { return new Forms.PurchyPrintingSetting(); });
        }

        private void ShowMdiChild<T>(Func<T> createForm) where T : Form
        {
            foreach (Form child in MdiChildren)
            {
                if (child.GetType() == typeof(T))
                {
                    if (child.WindowState == FormWindowState.Minimized)
                        child.WindowState = FormWindowState.Normal;
                    child.Activate();
                    return;
                }
            }

            T form = createForm();
            try
            {
                form.MdiParent = this;
                form.Show();
            }
            finally
            {
                if (!form.Visible)
                    form.Dispose();
            }
        }
    }
}
