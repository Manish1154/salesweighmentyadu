using System;
using System.Data.SqlClient;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using MandiWeighment.Data;

namespace MandiWeighment.Forms
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
        }

        private FtpSettings Values()
        {
            return new FtpSettings { Url = url.Text.Trim(), User = user.Text.Trim(), Password = password.Text, UseTls = tls.Checked };
        }

        private void Form_Load(object sender, EventArgs e)
        {
            try
            {
                FtpSettings settings = new SettingsRepo().LoadFtp();
                url.Text = settings.Url; user.Text = settings.User;
                password.Text = settings.Password; tls.Checked = settings.UseTls;
            }
            catch (InvalidOperationException ex) { MessageBox.Show(this, ex.Message); }
            catch (SqlException ex) { MessageBox.Show(this, "Unable to load FTP settings: " + ex.Message); }
        }

        private async void Test_Click(object sender, EventArgs e)
        {
            FtpSettings settings = Values();
            test.Enabled = save.Enabled = false;
            try
            {
                await Task.Run(delegate { FtpTransfer.Test(settings); });
                if (!IsDisposed) MessageBox.Show(this, "FTP connection succeeded.");
            }
            catch (WebException ex) { if (!IsDisposed) MessageBox.Show(this, "FTP connection failed: " + ex.Message); }
            catch (InvalidOperationException ex) { if (!IsDisposed) MessageBox.Show(this, ex.Message); }
            finally { if (!IsDisposed) test.Enabled = save.Enabled = true; }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            try
            {
                new SettingsRepo().SaveFtp(Values());
                MessageBox.Show(this, "FTP settings saved for all systems.");
            }
            catch (InvalidOperationException ex) { MessageBox.Show(this, ex.Message); }
            catch (SqlException ex) { MessageBox.Show(this, "Unable to save FTP settings: " + ex.Message); }
        }
    }
}
