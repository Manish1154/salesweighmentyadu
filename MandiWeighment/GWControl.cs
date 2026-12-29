using System;
using System.Data;
using System.Data.SqlClient;
using MandiWeighment.Data;

namespace MandiWeighment
{
    public static partial class GWControl
    {
        internal const int FactoryCodeParameterId = 1;
        private static MandiKanta kanta;

        public static int FACTORY_CODE { get; private set; }
        public static string HostName { get; private set; }
        public static string MACAddress { get; private set; }
        public static string LocalIPAddress { get; private set; }
        public static string InternetIP { get; private set; }
        public static string CPUID { get; private set; }
        public static string HDID { get; private set; }
        public static bool DIGITIZER_DEVELOPMENT_MODE { get; private set; }

        public static int KANTA_COUNTERNO { get { return RequireKanta().Id; } }
        public static string KANTA_WEIGHTPORTNAME { get { return RequireKanta().Port; } }
        public static int KANTA_BAUDRATE { get { return RequireKanta().BaudRate; } }
        public static int KANTA_DIGITIZERTYPE { get { return RequireKanta().DigitizerType; } }
        public static string KANTA_ANPR_FIRST { get { return RequireKanta().Device1; } }
        public static string KANTA_ANPR_SECOND { get { return RequireKanta().Device2; } }
        public static string KANTA_ANPR_THIRD { get { return RequireKanta().Device3; } }

        internal static void InitializeSystem(string hostName, string macAddress,
            string localIPAddress, string cpuId, string hdId)
        {
            HostName = hostName;
            MACAddress = macAddress;
            LocalIPAddress = localIPAddress;
            InternetIP = "";
            CPUID = cpuId;
            HDID = hdId;
        }

        internal static void LoadWeightParameters()
        {
            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = new SqlCommand(
                "SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID = @id", connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = FactoryCodeParameterId;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("WEIGHT_PARAM 1 (factory code) is missing.");
                    long value;
                    if (!long.TryParse(Convert.ToString(reader["CON_VALUE"]), out value))
                        throw new InvalidOperationException("WEIGHT_PARAM 1 (factory code) is invalid.");
                    if (reader.Read())
                        throw new InvalidOperationException("WEIGHT_PARAM 1 (factory code) has duplicate rows.");
                    ApplyWeightParameter(FactoryCodeParameterId, value);
                }
            }
        }

        internal static bool ApplyWeightParameter(int id, long value)
        {
            if (id != FactoryCodeParameterId)
                return false;
            long minimum, maximum;
            if (!CheckValidate(id, value, out minimum, out maximum))
                throw new InvalidOperationException("WEIGHT_PARAM 1 (factory code) must be between " +
                    minimum + " and " + maximum + ".");
            FACTORY_CODE = checked((int)value);
            return true;
        }

        internal static void ConfigureDigitizerDevelopmentMode(string setting)
        {
            bool enabled;
            if (setting == null)
                enabled = false;
            else if (!bool.TryParse(setting, out enabled))
                throw new InvalidOperationException("DigitizerDevelopmentMode must be true or false.");
            DIGITIZER_DEVELOPMENT_MODE = enabled;
        }

        internal static void SetKanta(MandiKanta value)
        {
            if (value == null)
                throw new ArgumentNullException("value");
            kanta = value;
        }

        internal static void ClearKanta()
        {
            kanta = null;
        }

        private static MandiKanta RequireKanta()
        {
            if (kanta == null)
                throw new InvalidOperationException("Weighbridge settings have not been loaded.");
            return kanta;
        }
    }
}
