using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MandiWeighment
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["MandiWeighment"];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                MessageBox.Show("Configure the separate MandiWeighment database connection before starting.");
                return;
            }

            try
            {
                GWControl.ConfigureDigitizerDevelopmentMode(ConfigurationManager.AppSettings["DigitizerDevelopmentMode"]);
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(setting.ConnectionString);
                if (string.IsNullOrWhiteSpace(builder.DataSource) || string.IsNullOrWhiteSpace(builder.InitialCatalog))
                    throw new ArgumentException("The connection must specify a SQL Server and a database.");
                Constr.Mainconstr = builder.ConnectionString;
                using (frmLogin login = new frmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }
                Application.Run(new MainForm());
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Configuration error: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Unable to start MandiWeighment: " + ex.Message);
            }
        }
    }
}
