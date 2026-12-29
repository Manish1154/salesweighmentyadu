using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace MandiWeighment.Data
{
    internal sealed class QueuedImage
    {
        internal long Slip;
        internal int? Weighbridge;
        internal string Camera;
        internal bool Gross;
        internal string FileName;
    }

    internal static class FtpTransfer
    {
        private static int processing;
        private const string UploadedMarkerSuffix = ".ftp-uploaded";

        internal static string QueuePath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MandiWeighment", "FtpQueue"); }
        }

        internal static string ImageFileName(int weighbridge, long slip, string camera, bool gross, bool isAnpr, DateTime utc)
        {
            if (weighbridge <= 0 || slip <= 0 || utc.Kind != DateTimeKind.Utc)
                throw new ArgumentException("A valid weighbridge, slip and UTC timestamp are required.");
            return "wb_" + weighbridge.ToString(CultureInfo.InvariantCulture) + "_" +
                ImageBase(slip, camera, gross, isAnpr) + "_" +
                utc.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture) + ".jpg";
        }

        private static string ImageBase(long slip, string camera, bool gross, bool isAnpr)
        {
            return slip.ToString(CultureInfo.InvariantCulture) + "_" + camera + "_" +
                (gross ? "gr" : "tr") + (isAnpr ? "_npr" : "");
        }

        private static string LegacyImageBase(long slip, string camera, bool gross, bool isAnpr)
        {
            return slip.ToString(CultureInfo.InvariantCulture) + "_" + ImageBase(slip, camera, gross, isAnpr);
        }

        internal static string DatabasePendingPath(string queuePath, string connectionString)
        {
            SqlConnectionStringBuilder connection = new SqlConnectionStringBuilder(connectionString);
            if (string.IsNullOrWhiteSpace(connection.DataSource) || string.IsNullOrWhiteSpace(connection.InitialCatalog))
                throw new InvalidOperationException("The database server and database name are required for the image queue.");
            string identity = connection.DataSource.Trim().ToUpperInvariant() + "\n" +
                connection.InitialCatalog.Trim().ToUpperInvariant();
            using (SHA256 hash = SHA256.Create())
            {
                string key = BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(identity))).Replace("-", "");
                return Path.Combine(queuePath, "database-pending", key);
            }
        }

        private static QueuedImage ParsePendingImage(string filename)
        {
            string[] parts = Path.GetFileNameWithoutExtension(filename).Split('_');
            long slip;
            int weighbridge = 0;
            bool legacy = parts[0] != "wb";
            if ((legacy && parts.Length != 4 && parts.Length != 5) ||
                (!legacy && parts.Length != 6 && parts.Length != 7 && parts.Length != 8))
                throw new InvalidOperationException("Invalid queued image filename: " + filename);
            int offset = legacy ? 0 : 2;
            bool duplicatedId = legacy || (parts[offset + 1] != "front" &&
                parts[offset + 1] != "top" && parts[offset + 1] != "back");
            int cameraIndex = offset + (duplicatedId ? 2 : 1);
            int minimumLength = cameraIndex + (legacy ? 2 : 3);
            if (parts.Length != minimumLength && parts.Length != minimumLength + 1)
                throw new InvalidOperationException("Invalid queued image filename: " + filename);
            DateTime timestamp = DateTime.MinValue;
            if ((!legacy && (
                    !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out weighbridge) ||
                    weighbridge <= 0 ||
                    !DateTime.TryParseExact(parts[parts.Length - 1], "yyyyMMddHHmmssfff", CultureInfo.InvariantCulture,
                        DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out timestamp))) ||
                !long.TryParse(parts[offset], NumberStyles.None, CultureInfo.InvariantCulture, out slip) || slip <= 0 ||
                (duplicatedId && parts[offset] != parts[offset + 1]) ||
                (parts[cameraIndex] != "front" && parts[cameraIndex] != "top" && parts[cameraIndex] != "back") ||
                (parts[cameraIndex + 1] != "gr" && parts[cameraIndex + 1] != "tr"))
                throw new InvalidOperationException("Invalid queued image filename: " + filename);
            bool anpr = parts.Length == minimumLength + 1;
            if (anpr && parts[cameraIndex + 2] != "npr")
                throw new InvalidOperationException("Invalid queued image filename: " + filename);
            bool gross = parts[cameraIndex + 1] == "gr";
            string camera = parts[cameraIndex];
            string imageBase = duplicatedId ? LegacyImageBase(slip, camera, gross, anpr) :
                ImageBase(slip, camera, gross, anpr);
            string expected = legacy ? imageBase + ".jpg" :
                "wb_" + weighbridge.ToString(CultureInfo.InvariantCulture) + "_" + imageBase + "_" +
                timestamp.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture) + ".jpg";
            if (!string.Equals(filename, expected, StringComparison.Ordinal))
                throw new InvalidOperationException("Invalid queued image filename: " + filename);
            return new QueuedImage { Slip = slip, Weighbridge = legacy ? (int?)null : weighbridge,
                Camera = camera, Gross = gross, FileName = filename };
        }

        private static void CheckOtherDatabaseQueues(string queuePath, string pendingPath)
        {
            string parent = Path.Combine(queuePath, "database-pending");
            if (!Directory.Exists(parent))
                return;
            foreach (string directory in Directory.GetDirectories(parent))
            {
                if (!string.Equals(Path.GetFullPath(directory), Path.GetFullPath(pendingPath), StringComparison.OrdinalIgnoreCase) &&
                    (Directory.GetFiles(directory, "*.jpg").Length != 0 ||
                     Directory.GetFiles(directory, "*.jpg" + UploadedMarkerSuffix).Length != 0))
                    throw new InvalidOperationException("Images are also waiting for another database configuration on this computer.");
            }
        }

        internal static Uri Validate(FtpSettings settings)
        {
            Uri uri;
            if (settings == null || string.IsNullOrWhiteSpace(settings.Url) ||
                !Uri.TryCreate(settings.Url.Trim(), UriKind.Absolute, out uri) ||
                uri.Scheme != Uri.UriSchemeFtp || uri.UserInfo.Length != 0 ||
                uri.Query.Length != 0 || uri.Fragment.Length != 0)
                throw new InvalidOperationException("Enter an ftp:// URL without credentials, query or fragment.");
            if (string.IsNullOrWhiteSpace(settings.User) || string.IsNullOrEmpty(settings.Password))
                throw new InvalidOperationException("Enter the FTP username and password.");
            return new Uri(uri.AbsoluteUri.TrimEnd('/') + "/");
        }

        private static FtpWebRequest CreateRequest(FtpSettings settings, Uri uri, string method)
        {
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uri);
            request.Method = method;
            request.Credentials = new NetworkCredential(settings.User, settings.Password);
            request.EnableSsl = settings.UseTls;
            request.UseBinary = true;
            request.KeepAlive = false;
            request.Timeout = 15000;
            request.ReadWriteTimeout = 15000;
            return request;
        }

        internal static void Test(FtpSettings settings)
        {
            FtpWebRequest request = CreateRequest(settings, Validate(settings), WebRequestMethods.Ftp.ListDirectory);
            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse()) { }
        }

        internal static void ProcessQueue()
        {
            string queuePath = QueuePath;
            string pendingPath = DatabasePendingPath(queuePath, Constr.constr);
            ProcessQueue(queuePath, pendingPath, delegate { return new SettingsRepo().LoadFtp(); },
                delegate(QueuedImage image) { new MandiRepository().RecordImage(image); },
                delegate(QueuedImage image, DateTime uploadedAt) { new MandiRepository().RecordImageUploaded(image, uploadedAt); });
        }

        internal static void ProcessQueue(string queuePath, string pendingPath, Func<FtpSettings> loadSettings,
            Action<QueuedImage> recordImage, Action<QueuedImage, DateTime> recordUploaded)
        {
            if (Interlocked.Exchange(ref processing, 1) != 0)
                return;
            try
            {
                Directory.CreateDirectory(queuePath);
                using (FileStream queueLock = new FileStream(Path.Combine(queuePath, "upload.lock"),
                    FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
                {
                    if (Directory.Exists(pendingPath))
                    {
                        foreach (string marker in Directory.GetFiles(pendingPath, "*.jpg" + UploadedMarkerSuffix))
                            CompleteUploadedImage(marker, recordUploaded);
                    }
                    string[] pendingFiles = Directory.Exists(pendingPath)
                        ? Directory.GetFiles(pendingPath, "*.jpg") : new string[0];
                    foreach (string file in pendingFiles)
                    {
                        if (File.Exists(Path.Combine(queuePath, Path.GetFileName(file))))
                            throw new InvalidOperationException("Two queued images have the same filename: " + Path.GetFileName(file));
                        recordImage(ParsePendingImage(Path.GetFileName(file)));
                    }
                    string[] legacyFiles = Directory.GetFiles(queuePath, "*.jpg");
                    if (pendingFiles.Length == 0 && legacyFiles.Length == 0)
                    {
                        CheckOtherDatabaseQueues(queuePath, pendingPath);
                        return;
                    }
                    FtpSettings settings = loadSettings();
                    Uri baseUri = Validate(settings);
                    foreach (string file in pendingFiles)
                    {
                        UploadFile(settings, baseUri, file);
                        string marker = WriteUploadedMarker(file, DateTime.UtcNow);
                        CompleteUploadedImage(marker, recordUploaded);
                    }
                    foreach (string file in legacyFiles)
                    {
                        UploadFile(settings, baseUri, file);
                        File.Delete(file);
                    }
                    CheckOtherDatabaseQueues(queuePath, pendingPath);
                }
            }
            finally { Interlocked.Exchange(ref processing, 0); }
        }

        private static string WriteUploadedMarker(string file, DateTime uploadedAt)
        {
            string marker = file + UploadedMarkerSuffix;
            string temporary = marker + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (FileStream stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.ASCII))
                {
                    writer.Write(uploadedAt.ToString("O", CultureInfo.InvariantCulture));
                    writer.Flush();
                    stream.Flush(true);
                }
                File.Move(temporary, marker);
                return marker;
            }
            finally
            {
                if (File.Exists(temporary))
                    File.Delete(temporary);
            }
        }

        private static void CompleteUploadedImage(string marker, Action<QueuedImage, DateTime> recordUploaded)
        {
            string file = marker.Substring(0, marker.Length - UploadedMarkerSuffix.Length);
            QueuedImage image = ParsePendingImage(Path.GetFileName(file));
            DateTime uploadedAt;
            if (!DateTime.TryParseExact(File.ReadAllText(marker), "O", CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out uploadedAt) || uploadedAt.Kind != DateTimeKind.Utc)
                throw new InvalidOperationException("Invalid FTP upload marker for " + image.FileName + ".");
            recordUploaded(image, uploadedAt);
            File.Delete(file);
            File.Delete(marker);
        }

        private static void UploadFile(FtpSettings settings, Uri baseUri, string file)
        {
            Uri destination = new Uri(baseUri, Uri.EscapeDataString(Path.GetFileName(file)));
            FtpWebRequest request = CreateRequest(settings, destination, WebRequestMethods.Ftp.UploadFile);
            using (FileStream input = File.OpenRead(file))
            using (Stream output = request.GetRequestStream())
                input.CopyTo(output);
            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse()) { }
        }
    }
}
