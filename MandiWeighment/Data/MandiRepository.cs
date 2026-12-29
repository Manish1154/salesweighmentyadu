using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace MandiWeighment.Data
{
    internal enum CameraMode
    {
        None = 0,
        Front = 1,
        Back = 2,
        FrontBack = 3,
        Top = 4,
        All = 5,
        FrontTop = 6,
        TopBack = 7
    }

    internal static class CameraSelection
    {
        internal static bool HasFront(CameraMode mode)
        {
            return mode == CameraMode.Front || mode == CameraMode.FrontBack ||
                mode == CameraMode.FrontTop || mode == CameraMode.All;
        }

        internal static bool HasTop(CameraMode mode)
        {
            return mode == CameraMode.Top || mode == CameraMode.FrontTop ||
                mode == CameraMode.TopBack || mode == CameraMode.All;
        }

        internal static bool HasBack(CameraMode mode)
        {
            return mode == CameraMode.Back || mode == CameraMode.FrontBack ||
                mode == CameraMode.TopBack || mode == CameraMode.All;
        }
    }

    internal sealed class MandiKanta
    {
        public int Id;
        public string Port;
        public int BaudRate;
        public int DigitizerType;
        public int CameraMode;
        public string Device1;
        public string Device2;
        public string Device3;
        public bool AllowGross;
        public bool AllowTare;
        public CameraSettings Front;
        public CameraSettings Top;
        public CameraSettings Back;
    }

    internal sealed class CameraSettings
    {
        public string Address;
        public string User;
        public string Password;
        public bool IsAnpr;
    }

    internal sealed class MandiDetails
    {
        public long Id;
        public string VehicleNo;
        public string VehicleType;
        public string Customer;
        public string Material;
        public string Receiver;
        public string GateEntryNo;
        public decimal? Gross;
        public decimal? Tare;
        public DateTime? GrossDate;
        public DateTime? TareDate;
    }

    internal sealed class VehicleResolution
    {
        public string VehicleNo;
        public MandiDetails Pending;
    }

    internal sealed class AnprReading
    {
        public string Device;
        public long Id;
        public string VehicleNo;
    }

    internal sealed class MandiRepository
    {
        private readonly string connectionString = Constr.constr;
        private const string Columns = "MW_ID, MW_VEHICLE_NO, MW_VEHICLE_TYPE, MW_CUSTOMER, MW_MATERIAL, MW_RECEIVER, MW_GATE_ENTRY_NO, MW_GROSS, MW_TARE, MW_GROSS_DATE, MW_TARE_DATE";

        public MandiKanta GetKanta(bool requireIndicator)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vib.txt");
            if (!File.Exists(path))
                throw new InvalidOperationException("Create vib.txt beside the application and enter the weighbridge ID.");
            int id;
            if (!int.TryParse(File.ReadAllText(path).Trim(), out id) || id <= 0)
                throw new InvalidOperationException("vib.txt must contain a valid weighbridge ID.");

            const string sql = @"SELECT K_COMPUTERID, K_WEIGHTPORTNAME, K_BAUDRATE, K_DIGITIZERTYPE, K_CAMERA_MODE,
K_CAMERAI_IP, K_CAMERAI_USER, K_CAMERAI_PASS, K_CAMERAII_IP, K_CAMERAII_USER, K_CAMERAII_PASS,
K_CAMERAIII_IP, K_CAMERAIII_USER, K_CAMERAIII_PASS,
K_ANPR_FIRST, K_ANPR_SECOND, K_ANPR_THIRD, K_CAMERAI_IS_ANPR, K_CAMERAII_IS_ANPR, K_CAMERAIII_IS_ANPR,
K_ALLOW_GROSS, K_ALLOW_TARE FROM dbo.WeighbridgeMaster WHERE K_ID = @id";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("The weighbridge ID in vib.txt was not found.");
                    if (!string.Equals(Convert.ToString(reader["K_COMPUTERID"]).Trim(), Environment.MachineName, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException("The weighbridge computer name does not match this computer.");
                    MandiKanta kanta = new MandiKanta { Id = id };
                    if (requireIndicator)
                    {
                        int baudRate, type;
                        if (!int.TryParse(Convert.ToString(reader["K_BAUDRATE"]), out baudRate) || baudRate <= 0 ||
                            !int.TryParse(Convert.ToString(reader["K_DIGITIZERTYPE"]), out type) || type < 1 || type > 9)
                            throw new InvalidOperationException("Configure a valid baud rate and digitizer type (1-9) in Weighbridge Master.");
                        kanta.Port = Convert.ToString(reader["K_WEIGHTPORTNAME"]).Trim();
                        if (kanta.Port.Length == 0)
                            throw new InvalidOperationException("Configure the weight port in Weighbridge Master.");
                        kanta.BaudRate = baudRate;
                        kanta.DigitizerType = type;
                    }
                    ConfigureSettings(kanta, reader);
                    kanta.Front = ReadCamera(reader, "K_CAMERAI");
                    kanta.Top = ReadCamera(reader, "K_CAMERAII");
                    kanta.Back = ReadCamera(reader, "K_CAMERAIII");
                    return kanta;
                }
            }
        }

        private static CameraSettings ReadCamera(IDataRecord reader, string prefix)
        {
            return new CameraSettings
            {
                Address = Convert.ToString(reader[prefix + "_IP"]).Trim(),
                User = Convert.ToString(reader[prefix + "_USER"]).Trim(),
                Password = Convert.ToString(reader[prefix + "_PASS"]).Trim(),
                IsAnpr = Convert.ToBoolean(reader[prefix + "_IS_ANPR"])
            };
        }

        public DataTable GetPending()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                "SELECT MW_ID AS [Slip No], MW_GATE_ENTRY_NO AS [Gate Entry No], MW_VEHICLE_NO AS [Vehicle No], MW_CUSTOMER AS Customer, MW_MATERIAL AS Material, MW_GROSS AS [Gross kg], MW_GROSS_DATE AS [Gross Date], MW_TARE AS [Tare kg], MW_TARE_DATE AS [Tare Date] FROM dbo.MANDI_WEIGHMENT WHERE MW_COMPLETE = 0 ORDER BY MW_ID DESC", connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public string GetLptPort(int weighbridge)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("SELECT K_LPTPORT FROM dbo.WeighbridgeMaster WHERE K_ID = @id", connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = weighbridge;
                connection.Open();
                object result = command.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    throw new InvalidOperationException("The selected weighbridge has no LPT port configured.");
                return Convert.ToString(result).Trim();
            }
        }

        internal static string ImageColumn(string camera, bool gross)
        {
            string position;
            switch (camera)
            {
                case "front": position = "FRONT"; break;
                case "top": position = "TOP"; break;
                case "back": position = "BACK"; break;
                default: throw new ArgumentException("Unknown camera position.", "camera");
            }
            return "MW_" + (gross ? "GROSS_" : "TARE_") + position + "_IMAGE";
        }

        internal static string ImageUploadColumn(string camera, bool gross)
        {
            string imageColumn = ImageColumn(camera, gross);
            return imageColumn.Substring(0, imageColumn.Length - "_IMAGE".Length) + "_UPLOADED_AT";
        }

        internal void RecordImage(QueuedImage image)
        {
            string column = ImageColumn(image.Camera, image.Gross);
            string uploadColumn = ImageUploadColumn(image.Camera, image.Gross);
            string weight = image.Gross ? "MW_GROSS" : "MW_TARE";
            string kanta = image.Gross ? "MW_GROSS_KANTA" : "MW_TARE_KANTA";
            string sql = "UPDATE dbo.MANDI_WEIGHMENT SET " + uploadColumn + " = CASE WHEN " + column +
                " = @filename THEN " + uploadColumn + " ELSE NULL END, " + column +
                " = @filename WHERE MW_ID = @id AND " + weight + " IS NOT NULL" +
                (image.Weighbridge.HasValue ? " AND " + kanta + " = @kanta" : "") +
                " AND (" + column + " IS NULL OR " + column + " = '' OR " + column + " = @filename); SELECT @@ROWCOUNT;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@id", SqlDbType.BigInt).Value = image.Slip;
                command.Parameters.Add("@filename", SqlDbType.NVarChar, 255).Value = image.FileName;
                if (image.Weighbridge.HasValue)
                    command.Parameters.Add("@kanta", SqlDbType.Int).Value = image.Weighbridge.Value;
                connection.Open();
                if (Convert.ToInt32(command.ExecuteScalar()) != 1)
                    throw new InvalidOperationException("The saved weighment or image column for " + image.FileName +
                        " is missing or has a different filename. The image remains queued.");
            }
        }

        internal void RecordImageUploaded(QueuedImage image, DateTime uploadedAtUtc)
        {
            string column = ImageColumn(image.Camera, image.Gross);
            string uploadColumn = ImageUploadColumn(image.Camera, image.Gross);
            string kanta = image.Gross ? "MW_GROSS_KANTA" : "MW_TARE_KANTA";
            string sql = "UPDATE dbo.MANDI_WEIGHMENT SET " + uploadColumn + " = COALESCE(" + uploadColumn +
                ", @uploadedAt) WHERE MW_ID = @id AND " + column + " = @filename" +
                (image.Weighbridge.HasValue ? " AND " + kanta + " = @kanta" : "") + "; SELECT @@ROWCOUNT;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@id", SqlDbType.BigInt).Value = image.Slip;
                command.Parameters.Add("@filename", SqlDbType.NVarChar, 255).Value = image.FileName;
                SqlParameter time = command.Parameters.Add("@uploadedAt", SqlDbType.DateTime2);
                time.Scale = 3;
                time.Value = uploadedAtUtc;
                if (image.Weighbridge.HasValue)
                    command.Parameters.Add("@kanta", SqlDbType.Int).Value = image.Weighbridge.Value;
                connection.Open();
                if (Convert.ToInt32(command.ExecuteScalar()) != 1)
                    throw new InvalidOperationException("Cannot record FTP upload for " + image.FileName +
                        " because its weighment or image filename has changed.");
            }
        }

        public List<AnprReading> GetLatestAnpr(MandiKanta kanta)
        {
            List<AnprReading> readings = new List<AnprReading>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                foreach (string device in new[] { kanta.Device1, kanta.Device2, kanta.Device3 })
                {
                    if (string.IsNullOrWhiteSpace(device) ||
                        readings.Exists(r => string.Equals(r.Device, device, StringComparison.OrdinalIgnoreCase)))
                        continue;
                    using (SqlCommand command = new SqlCommand(
                        @"SELECT TOP (1) ID, VehicleNumber FROM dbo.ANPR_Passages
WHERE DeviceID = @device AND LEN(VehicleNumber) > 6 ORDER BY ID DESC", connection))
                    {
                        command.Parameters.Add("@device", SqlDbType.VarChar, 100).Value = device;
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            AnprReading reading = new AnprReading { Device = device, Id = 0, VehicleNo = "" };
                            if (reader.Read())
                            {
                                reading.Id = Convert.ToInt64(reader["ID"]);
                                reading.VehicleNo = Convert.ToString(reader["VehicleNumber"]).Trim();
                            }
                            readings.Add(reading);
                        }
                    }
                }
            }
            return readings;
        }

        public MandiDetails Get(long id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                return Get(connection, null, id);
            }
        }

        public VehicleResolution ResolveVehicle(string vehicle)
        {
            string normalized = vehicle.Trim().ToUpperInvariant();
            if (normalized.Length == 0 || normalized.Length > 50)
                throw new ArgumentException("Enter a vehicle number of up to 50 characters.");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    long? pendingId = null;
                    using (SqlCommand command = new SqlCommand(
                        @"SELECT MW_ID FROM dbo.MANDI_WEIGHMENT WITH (UPDLOCK, HOLDLOCK)
WHERE MW_COMPLETE = 0 AND UPPER(LTRIM(RTRIM(MW_VEHICLE_NO))) = @vehicle", connection, transaction))
                    {
                        command.Parameters.Add("@vehicle", SqlDbType.NVarChar, 50).Value = normalized;
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read()) pendingId = Convert.ToInt64(reader[0]);
                            if (reader.Read())
                                throw new InvalidOperationException("More than one pending transaction exists for this vehicle. Select the correct transaction from the pending list.");
                        }
                    }
                    if (pendingId.HasValue)
                    {
                        MandiDetails pending = Get(connection, transaction, pendingId.Value);
                        transaction.Commit();
                        return new VehicleResolution { VehicleNo = normalized, Pending = pending };
                    }

                    transaction.Commit();
                    return new VehicleResolution { VehicleNo = normalized };
                }
            }
        }

        private static MandiDetails Get(SqlConnection connection, SqlTransaction transaction, long id)
        {
            string locking = transaction == null ? "" : " WITH (UPDLOCK, HOLDLOCK)";
            using (SqlCommand command = new SqlCommand("SELECT " + Columns + " FROM dbo.MANDI_WEIGHMENT" + locking + " WHERE MW_ID = @id", connection, transaction))
            {
                command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("The weighment record was not found.");
                    return new MandiDetails
                    {
                        Id = id,
                        VehicleNo = Convert.ToString(reader["MW_VEHICLE_NO"]),
                        VehicleType = Convert.ToString(reader["MW_VEHICLE_TYPE"]),
                        Customer = Convert.ToString(reader["MW_CUSTOMER"]),
                        Material = Convert.ToString(reader["MW_MATERIAL"]),
                        Receiver = Convert.ToString(reader["MW_RECEIVER"]),
                        GateEntryNo = Convert.ToString(reader["MW_GATE_ENTRY_NO"]),
                        Gross = reader.IsDBNull(reader.GetOrdinal("MW_GROSS")) ? (decimal?)null : Convert.ToDecimal(reader["MW_GROSS"]),
                        Tare = reader.IsDBNull(reader.GetOrdinal("MW_TARE")) ? (decimal?)null : Convert.ToDecimal(reader["MW_TARE"]),
                        GrossDate = reader.IsDBNull(reader.GetOrdinal("MW_GROSS_DATE")) ? (DateTime?)null : Convert.ToDateTime(reader["MW_GROSS_DATE"]),
                        TareDate = reader.IsDBNull(reader.GetOrdinal("MW_TARE_DATE")) ? (DateTime?)null : Convert.ToDateTime(reader["MW_TARE_DATE"])
                    };
                }
            }
        }

        public MandiDetails Save(MandiDetails details, MandiKanta kanta, bool gross, Func<decimal> captureWeight)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    MandiKanta camera = GetCurrentCameraSettings(connection, transaction, kanta.Id);
                    if (camera.CameraMode != kanta.CameraMode ||
                        camera.Device1 != kanta.Device1 || camera.Device2 != kanta.Device2 || camera.Device3 != kanta.Device3 ||
                        !SameCamera(camera.Front, kanta.Front) || !SameCamera(camera.Top, kanta.Top) ||
                        !SameCamera(camera.Back, kanta.Back))
                        throw new InvalidOperationException("Camera settings have changed. Close and reopen the weighment form.");
                    if (gross ? !camera.AllowGross : !camera.AllowTare)
                        throw new InvalidOperationException((gross ? "Gross" : "Tare") + " transactions are not allowed for this weighbridge.");
                    if (details.Id == 0)
                        ValidateNewVehicle(connection, transaction, details);
                    else
                    {
                        MandiDetails stored = Get(connection, transaction, details.Id);
                        if (!string.Equals(stored.VehicleNo, details.VehicleNo, StringComparison.OrdinalIgnoreCase) ||
                            (gross ? stored.Gross.HasValue || !stored.Tare.HasValue : stored.Tare.HasValue || !stored.Gross.HasValue))
                            throw new InvalidOperationException("The pending transaction has changed. Refresh and load it again.");
                        details = stored;
                    }

                    decimal weight = captureWeight();
                    string anprId = null, anprDevice = null;
                    bool closeAbnormal = false;
                    if (details.Id != 0 && camera.CameraMode != 0 &&
                        (camera.Device1.Length != 0 || camera.Device2.Length != 0 || camera.Device3.Length != 0))
                    {
                        AnprReading reading = GetLatestAnpr(connection, transaction, camera);
                        if (reading == null)
                            throw new InvalidOperationException("No ANPR reading is available for the second weighment.");
                        anprId = reading.Id.ToString();
                        anprDevice = reading.Device;
                        string block = AbnormalRepository.CheckVehicle(connection, transaction, details, kanta.Id, reading.VehicleNo, out closeAbnormal);
                        if (block != null)
                        {
                            transaction.Commit();
                            throw new InvalidOperationException(block);
                        }
                    }
                    string field = gross ? "GROSS" : "TARE";
                    string other = gross ? "TARE" : "GROSS";
                    string sql;
                    if (details.Id == 0)
                    {
                        sql = "INSERT INTO dbo.MANDI_WEIGHMENT (MW_VEHICLE_NO, MW_VEHICLE_TYPE, MW_CUSTOMER, MW_MATERIAL, MW_RECEIVER, MW_GATE_ENTRY_NO, MW_" + field +
                            ", MW_" + field + "_DATE, MW_" + field + "_BY, MW_" + field + "_KANTA, MW_" + field + "_ANPR_ID, MW_" + field + "_ANPR_DEVICE, MW_COMPLETE) " +
                            "OUTPUT INSERTED.MW_ID VALUES (@vehicle, @type, @customer, @material, @receiver, @gateEntry, @weight, GETDATE(), @user, @kanta, @anprId, @device, 0)";
                    }
                    else
                    {
                        string comparison = gross ? "@weight >= MW_TARE" : "@weight <= MW_GROSS";
                        sql = "UPDATE dbo.MANDI_WEIGHMENT SET MW_" + field + " = @weight, MW_" + field + "_DATE = GETDATE(), MW_" + field +
                            "_BY = @user, MW_" + field + "_KANTA = @kanta, MW_" + field + "_ANPR_ID = @anprId, MW_" + field +
                            "_ANPR_DEVICE = @device, MW_COMPLETE = 1 OUTPUT INSERTED.MW_ID WHERE MW_ID = @id AND MW_COMPLETE = 0 AND MW_VEHICLE_NO = @vehicle AND MW_" +
                            field + " IS NULL AND MW_" + other + " IS NOT NULL AND " + comparison;
                    }
                    using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                    {
                        command.Parameters.Add("@id", SqlDbType.BigInt).Value = details.Id;
                        command.Parameters.Add("@vehicle", SqlDbType.NVarChar, 50).Value = details.VehicleNo;
                        command.Parameters.Add("@type", SqlDbType.NVarChar, 100).Value = details.VehicleType;
                        command.Parameters.Add("@customer", SqlDbType.NVarChar, 200).Value = details.Customer;
                        command.Parameters.Add("@material", SqlDbType.NVarChar, 200).Value = details.Material;
                        command.Parameters.Add("@receiver", SqlDbType.NVarChar, 200).Value = details.Receiver;
                        command.Parameters.Add("@gateEntry", SqlDbType.NVarChar, 100).Value = details.GateEntryNo ?? "";
                        SqlParameter weightParameter = command.Parameters.Add("@weight", SqlDbType.Decimal);
                        weightParameter.Precision = 12;
                        weightParameter.Scale = 2;
                        weightParameter.Value = weight;
                        command.Parameters.Add("@user", SqlDbType.NVarChar, 100).Value = Constr.currentuser;
                        command.Parameters.Add("@kanta", SqlDbType.Int).Value = kanta.Id;
                        command.Parameters.Add("@anprId", SqlDbType.NVarChar, 100).Value = (object)anprId ?? DBNull.Value;
                        command.Parameters.Add("@device", SqlDbType.NVarChar, 100).Value = (object)anprDevice ?? DBNull.Value;
                        object id = command.ExecuteScalar();
                        if (id == null)
                            throw new InvalidOperationException("The pending record has changed, or gross is less than tare. Refresh the pending list.");
                        MandiDetails saved = Get(connection, transaction, Convert.ToInt64(id));
                        if (Math.Abs(captureWeight() - weight) > 5)
                            throw new InvalidOperationException("The indicator weight changed while saving. Please weigh again.");
                        if (closeAbnormal)
                            AbnormalRepository.CompleteVehicleRequest(connection, transaction, details.Id, kanta.Id);
                        transaction.Commit();
                        return saved;
                    }
                }
            }
        }

        private static void ValidateNewVehicle(SqlConnection connection, SqlTransaction transaction, MandiDetails details)
        {
            string vehicle = details.VehicleNo.Trim().ToUpperInvariant();
            using (SqlCommand command = new SqlCommand(
                @"SELECT COUNT(*) FROM dbo.MANDI_WEIGHMENT WITH (UPDLOCK, HOLDLOCK)
WHERE MW_COMPLETE = 0 AND UPPER(LTRIM(RTRIM(MW_VEHICLE_NO))) = @vehicle", connection, transaction))
            {
                command.Parameters.Add("@vehicle", SqlDbType.NVarChar, 50).Value = vehicle;
                if (Convert.ToInt32(command.ExecuteScalar()) != 0)
                    throw new InvalidOperationException("This vehicle has a pending transaction. Refresh and load it before saving.");
            }
        }

        private static MandiKanta GetCurrentCameraSettings(SqlConnection connection, SqlTransaction transaction, int id)
        {
            const string sql = @"SELECT K_CAMERA_MODE, K_ANPR_FIRST, K_ANPR_SECOND, K_ANPR_THIRD, K_AI,
K_CAMERAI_IP, K_CAMERAI_USER, K_CAMERAI_PASS, K_CAMERAII_IP, K_CAMERAII_USER, K_CAMERAII_PASS,
K_CAMERAIII_IP, K_CAMERAIII_USER, K_CAMERAIII_PASS,
K_CAMERAI_IS_ANPR, K_CAMERAII_IS_ANPR, K_CAMERAIII_IS_ANPR, K_ALLOW_GROSS, K_ALLOW_TARE
FROM dbo.WeighbridgeMaster WITH (HOLDLOCK) WHERE K_ID = @id";
            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("The selected weighbridge no longer exists.");
                    MandiKanta camera = new MandiKanta { Id = id };
                    ConfigureSettings(camera, reader);
                    camera.Front = ReadCamera(reader, "K_CAMERAI");
                    camera.Top = ReadCamera(reader, "K_CAMERAII");
                    camera.Back = ReadCamera(reader, "K_CAMERAIII");
                    if (Convert.ToInt32(reader["K_AI"]) != 0 && HasNonAnprCamera(reader, (CameraMode)camera.CameraMode))
                        throw new InvalidOperationException("AI checking for non-ANPR cameras is not yet available. Saving is blocked while AI is enabled.");
                    return camera;
                }
            }
        }

        private static bool SameCamera(CameraSettings first, CameraSettings second)
        {
            return first.IsAnpr == second.IsAnpr && first.Address == second.Address &&
                first.User == second.User && first.Password == second.Password;
        }

        private static bool HasNonAnprCamera(IDataRecord reader, CameraMode mode)
        {
            return (CameraSelection.HasFront(mode) &&
                        !Convert.ToBoolean(reader["K_CAMERAI_IS_ANPR"])) ||
                   (CameraSelection.HasTop(mode) &&
                        !Convert.ToBoolean(reader["K_CAMERAII_IS_ANPR"])) ||
                   (CameraSelection.HasBack(mode) &&
                        !Convert.ToBoolean(reader["K_CAMERAIII_IS_ANPR"]));
        }

        private static void ConfigureSettings(MandiKanta kanta, IDataRecord reader)
        {
            int mode;
            if (!int.TryParse(Convert.ToString(reader["K_CAMERA_MODE"]), out mode) ||
                !Enum.IsDefined(typeof(CameraMode), mode))
                throw new InvalidOperationException("Configure a valid camera mode in Weighbridge Master.");
            CameraMode selected = (CameraMode)mode;
            bool firstEnabled = CameraSelection.HasFront(selected) && Convert.ToBoolean(reader["K_CAMERAI_IS_ANPR"]);
            bool secondEnabled = CameraSelection.HasTop(selected) && Convert.ToBoolean(reader["K_CAMERAII_IS_ANPR"]);
            bool thirdEnabled = CameraSelection.HasBack(selected) && Convert.ToBoolean(reader["K_CAMERAIII_IS_ANPR"]);
            string first = Convert.ToString(reader["K_ANPR_FIRST"]).Trim();
            string second = Convert.ToString(reader["K_ANPR_SECOND"]).Trim();
            string third = Convert.ToString(reader["K_ANPR_THIRD"]).Trim();
            if (mode != 0 && ((firstEnabled && first.Length == 0) || (secondEnabled && second.Length == 0) ||
                (thirdEnabled && third.Length == 0)))
                throw new InvalidOperationException("Configure the device ID for each enabled ANPR camera in Weighbridge Master.");
            kanta.CameraMode = mode;
            kanta.Device1 = firstEnabled ? first : "";
            kanta.Device2 = secondEnabled ? second : "";
            kanta.Device3 = thirdEnabled ? third : "";
            kanta.AllowGross = Convert.ToBoolean(reader["K_ALLOW_GROSS"]);
            kanta.AllowTare = Convert.ToBoolean(reader["K_ALLOW_TARE"]);
        }

        private static AnprReading GetLatestAnpr(SqlConnection connection, SqlTransaction transaction, MandiKanta kanta)
        {
            AnprReading latest = null;
            foreach (string candidate in new[] { kanta.Device1, kanta.Device2, kanta.Device3 })
            {
                if (string.IsNullOrWhiteSpace(candidate))
                    continue;
                using (SqlCommand command = new SqlCommand("SELECT TOP (1) ID, VehicleNumber FROM dbo.ANPR_Passages WHERE DeviceID = @device AND LEN(VehicleNumber) > 6 ORDER BY ID DESC", connection, transaction))
                {
                    command.Parameters.Add("@device", SqlDbType.VarChar, 100).Value = candidate;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            long id = Convert.ToInt64(reader["ID"]);
                            string plate = Convert.ToString(reader["VehicleNumber"]).Trim();
                            if (plate.Length > 50)
                                throw new InvalidOperationException("The ANPR vehicle number exceeds 50 characters.");
                            if (latest == null || id > latest.Id)
                                latest = new AnprReading { Id = id, Device = candidate, VehicleNo = plate };
                        }
                    }
                }
            }
            return latest;
        }
    }
}
