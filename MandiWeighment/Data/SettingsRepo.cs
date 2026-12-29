using System;
using System.Data;
using System.Data.SqlClient;

namespace MandiWeighment.Data
{
    internal sealed class FtpSettings
    {
        internal string Url;
        internal string User;
        internal string Password;
        internal bool UseTls;
    }

    internal sealed class SettingsRepo
    {
        internal FtpSettings LoadFtp()
        {
            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = new SqlCommand(
                "SELECT FtpUrl, FtpUser, FtpPassword, FtpUseTls FROM dbo.MandiWeighmentSettings WHERE SettingsId = 1", connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("FTP settings have not been saved in Tool > Setting.");
                    return new FtpSettings {
                        Url = reader.GetString(0), User = reader.GetString(1),
                        Password = reader.GetString(2), UseTls = reader.GetBoolean(3)
                    };
                }
            }
        }

        internal void SaveFtp(FtpSettings settings)
        {
            FtpTransfer.Validate(settings);
            using (SqlConnection connection = new SqlConnection(Constr.constr))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                using (SqlCommand command = new SqlCommand(@"
UPDATE dbo.MandiWeighmentSettings WITH (UPDLOCK, SERIALIZABLE)
SET FtpUrl = @url, FtpUser = @user, FtpPassword = @password, FtpUseTls = @tls
WHERE SettingsId = 1;
IF @@ROWCOUNT = 0
    INSERT INTO dbo.MandiWeighmentSettings (SettingsId, FtpUrl, FtpUser, FtpPassword, FtpUseTls)
    VALUES (1, @url, @user, @password, @tls);", connection, transaction))
                {
                    command.Parameters.Add("@url", SqlDbType.NVarChar, 2048).Value = settings.Url;
                    command.Parameters.Add("@user", SqlDbType.NVarChar, 256).Value = settings.User;
                    command.Parameters.Add("@password", SqlDbType.NVarChar, 256).Value = settings.Password;
                    command.Parameters.Add("@tls", SqlDbType.Bit).Value = settings.UseTls;
                    command.ExecuteNonQuery();
                    transaction.Commit();
                }
            }
        }
    }
}
