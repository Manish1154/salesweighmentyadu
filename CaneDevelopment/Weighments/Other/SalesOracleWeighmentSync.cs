using System;
using System.Data;
using System.Globalization;
using CaneDevelopment.Weighments.Other;
using Oracle.ManagedDataAccess.Client;

namespace CaneDevelopment.Weighment.Other
{
    internal static class SalesOracleWeighmentSync
    {
        private const string FinancialYear = "2026-27";

        internal static void Record(DataRow token, string factory, string item, bool isSugar,
            bool hasDeliveryOrder, decimal weight, bool isTare, DateTime weightDate,
            string narration, string operatorName)
        {
            bool isAutoToken = string.Equals(token["OTHER_license"].ToString().Trim(), "AUTO_TOKEN", StringComparison.OrdinalIgnoreCase);

            factory = factory.Trim().ToUpperInvariant();
            item = item.Trim().ToUpperInvariant();
            if (item == "SU1")
                item = "RSU";

            if (item.Length == 0)
                throw new InvalidOperationException("Oracle sales item is missing.");
            if (factory.Length == 0 || factory.Length > 3)
                throw new InvalidOperationException("Invalid Oracle factory ID: " + factory);

            int tokenNumber;
            if (!int.TryParse(token["OTH_NO"].ToString(), out tokenNumber) || tokenNumber <= 0)
                throw new InvalidOperationException("Invalid weighment token number.");
            int direction;
            if (!int.TryParse(token["OTH_WMNT_TYPE"].ToString(), out direction) || (direction != 1 && direction != 2))
                throw new InvalidOperationException("Invalid weighment direction.");
            string truck = token["OTH_TRUCK"].ToString().Trim().ToUpperInvariant();
            if (truck.Length == 0)
                throw new InvalidOperationException("Truck number is missing.");

            decimal deliveryOrder = 0;
            if (!isAutoToken)
            {
                string orderText = token["OTHER_IGP"].ToString().Trim();
                if (!decimal.TryParse(orderText, NumberStyles.Integer, CultureInfo.InvariantCulture, out deliveryOrder) ||
                    deliveryOrder < 0 || ((isSugar || hasDeliveryOrder) && deliveryOrder == 0))
                    throw new InvalidOperationException("Invalid delivery order number: " + orderText);
            }

            using (OracleConnection connection = new OracleConnection(Oth_GatePass.GetSalesOracleConnectionString()))
            {
                connection.Open();
                using (OracleTransaction transaction = connection.BeginTransaction())
                {
                    if (!isAutoToken && (isSugar || hasDeliveryOrder))
                    {
                        UpdateDeliveryOrder(connection, transaction, factory, item, truck, tokenNumber,
                            deliveryOrder, weight, isTare, weightDate, isSugar);
                        UpdateDeliveryOrderWeight(connection, transaction, factory, item, truck, tokenNumber,
                            deliveryOrder, weight, isTare, weightDate, narration, operatorName, isSugar);
                    }
                    else if ((direction == 1 && isTare) || (direction == 2 && !isTare))
                    {
                        if (token.IsNull("OTH_TOKENDATETIME"))
                            throw new InvalidOperationException("Token date and time are missing.");
                        InsertWeight(connection, transaction, factory, item, truck, tokenNumber,
                            isAutoToken ? (decimal?)null : deliveryOrder,
                            direction, Convert.ToDateTime(token["OTH_TOKENDATETIME"]), weight,
                            isTare, weightDate, narration, operatorName);
                    }
                    else
                    {
                        UpdateTokenWeight(connection, transaction, factory, item, truck, tokenNumber,
                            weight, isTare, weightDate, narration, operatorName);
                    }
                    transaction.Commit();
                }
            }
        }

        private static void UpdateDeliveryOrder(OracleConnection connection, OracleTransaction transaction,
            string factory, string item, string truck, int token, decimal order, decimal weight,
            bool isTare, DateTime date, bool isSugar)
        {
            string prefix = isTare ? "tare" : "gross";
            string sql = "UPDATE sales." + (isSugar ? "sales_do" : "sales_dooth") +
                " SET do_" + prefix + "wt=:weight, do_" + prefix + "dt=:weightDate, do_" + prefix +
                "tm=:weightTime" + (isTare ? ", do_tknno=:token" : "") +
                " WHERE fact_id=:factory AND do_finyr=:year AND do_" + prefix +
                "wt=0 AND SUBSTR(UPPER(TRIM(do_trkno)), -LENGTH(:truck))=:truck AND do_no=:orderNo" +
                (isSugar ? "" : " AND do_item=:item");
            using (OracleCommand command = CreateCommand(connection, transaction, sql))
            {
                AddWeightParameters(command, weight, date);
                if (isTare) Add(command, "token", OracleDbType.Int32, token);
                Add(command, "factory", OracleDbType.Varchar2, factory);
                Add(command, "year", OracleDbType.Varchar2, FinancialYear);
                Add(command, "truck", OracleDbType.Varchar2, truck);
                Add(command, "orderNo", OracleDbType.Decimal, order);
                if (!isSugar) Add(command, "item", OracleDbType.Varchar2, item);
                ExecuteSingle(command, "delivery order");
            }
        }

        private static void UpdateDeliveryOrderWeight(OracleConnection connection, OracleTransaction transaction,
            string factory, string item, string truck, int token, decimal order, decimal weight,
            bool isTare, DateTime date, string narration, string operatorName, bool isSugar)
        {
            string prefix = isTare ? "tare" : "gross";
            string sql = "UPDATE sales.sales_weight2 SET wt_" + prefix + "wt=:weight, wt_" +
                prefix + "dt=:weightDate, wt_" + prefix + "tm=:weightTime" +
                (isTare ? ", wt_prn=1, wt_tknno=:token" : ", wt_narration=:narration") +
                (!isTare && !isSugar ? ", wt_grossopr=:operatorName" : "") +
                " WHERE fact_id=:factory AND wt_" + prefix + "wt=0 AND " +
                (isTare ? "UPPER(TRIM(wt_trkno))=:truck" :
                    "SUBSTR(UPPER(TRIM(wt_trkno)), -LENGTH(:truck))=:truck") +
                " AND wt_dono=:orderNo" + (isSugar ? "" : " AND wt_item=:item");
            using (OracleCommand command = CreateCommand(connection, transaction, sql))
            {
                AddWeightParameters(command, weight, date);
                if (isTare) Add(command, "token", OracleDbType.Int32, token);
                else Add(command, "narration", OracleDbType.Varchar2, narration);
                if (!isTare && !isSugar) Add(command, "operatorName", OracleDbType.Varchar2, operatorName);
                Add(command, "factory", OracleDbType.Varchar2, factory);
                Add(command, "truck", OracleDbType.Varchar2, truck);
                Add(command, "orderNo", OracleDbType.Decimal, order);
                if (!isSugar) Add(command, "item", OracleDbType.Varchar2, item);
                ExecuteSingle(command, "delivery order weighment");
            }
        }

        private static void InsertWeight(OracleConnection connection, OracleTransaction transaction,
            string factory, string item, string truck, int token, decimal? order, int direction,
            DateTime tokenDate, decimal weight, bool isTare, DateTime date, string narration, string operatorName)
        {
            const string sql = @"INSERT INTO sales.sales_weight2
                (FACT_ID,WT_ITEM,WT_TKNNO,WT_TKNDT,WT_TKNTM,WT_STORE,WT_WMNT_TYPE,WT_TRKNO,WT_DONO,
                 WT_GROSSWT,WT_GROSSDT,WT_GROSSTM,WT_TAREWT,WT_TAREDT,WT_TARETM,WT_CALWT,
                 WT_NARRATION,WT_CHLNO,WT_GROSSOPR,WT_TAREOPR,WT_FLAG,WT_PRN)
                VALUES (:factory,:item,:token,:tokenDate,:tokenTime,0,:direction,:truck,:orderNo,
                 :gross,:grossDate,:grossTime,:tare,:tareDate,:tareTime,0,
                 :narration,0,:grossOperator,:tareOperator,0,1)";
            using (OracleCommand command = CreateCommand(connection, transaction, sql))
            {
                Add(command, "factory", OracleDbType.Varchar2, factory);
                Add(command, "item", OracleDbType.Varchar2, item);
                Add(command, "token", OracleDbType.Int32, token);
                Add(command, "tokenDate", OracleDbType.Date, tokenDate.Date);
                Add(command, "tokenTime", OracleDbType.Varchar2, FormatTime(tokenDate));
                Add(command, "direction", OracleDbType.Int32, direction);
                Add(command, "truck", OracleDbType.Varchar2, truck);
                Add(command, "orderNo", OracleDbType.Decimal, order.HasValue ? (object)order.Value : DBNull.Value);
                Add(command, "gross", OracleDbType.Decimal, isTare ? 0m : weight);
                Add(command, "grossDate", OracleDbType.Date, isTare ? (object)DBNull.Value : date.Date);
                Add(command, "grossTime", OracleDbType.Varchar2, isTare ? (object)DBNull.Value : FormatTime(date));
                Add(command, "tare", OracleDbType.Decimal, isTare ? weight : 0m);
                Add(command, "tareDate", OracleDbType.Date, isTare ? (object)date.Date : DBNull.Value);
                Add(command, "tareTime", OracleDbType.Varchar2, isTare ? (object)FormatTime(date) : DBNull.Value);
                Add(command, "narration", OracleDbType.Varchar2, narration);
                Add(command, "grossOperator", OracleDbType.Varchar2, isTare ? (object)DBNull.Value : operatorName);
                Add(command, "tareOperator", OracleDbType.Varchar2, isTare ? (object)operatorName : DBNull.Value);
                ExecuteSingle(command, "new weighment");
            }
        }

        private static void UpdateTokenWeight(OracleConnection connection, OracleTransaction transaction,
            string factory, string item, string truck, int token, decimal weight, bool isTare,
            DateTime date, string narration, string operatorName)
        {
            string prefix = isTare ? "tare" : "gross";
            string sql = "UPDATE sales.sales_weight2 SET wt_" + prefix + "opr=:operatorName," +
                " wt_narration=:narration, wt_" + prefix + "wt=:weight, wt_" + prefix +
                "dt=:weightDate, wt_" + prefix + "tm=:weightTime WHERE fact_id=:factory AND wt_" +
                prefix + "wt=0 AND SUBSTR(UPPER(TRIM(wt_trkno)), -LENGTH(:truck))=:truck" +
                " AND wt_tknno=:token AND wt_item=:item";
            using (OracleCommand command = CreateCommand(connection, transaction, sql))
            {
                Add(command, "operatorName", OracleDbType.Varchar2, operatorName);
                Add(command, "narration", OracleDbType.Varchar2, narration);
                AddWeightParameters(command, weight, date);
                Add(command, "factory", OracleDbType.Varchar2, factory);
                Add(command, "truck", OracleDbType.Varchar2, truck);
                Add(command, "token", OracleDbType.Int32, token);
                Add(command, "item", OracleDbType.Varchar2, item);
                ExecuteSingle(command, "token weighment");
            }
        }

        private static OracleCommand CreateCommand(OracleConnection connection, OracleTransaction transaction, string sql)
        {
            OracleCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = sql;
            command.BindByName = true;
            return command;
        }

        private static void AddWeightParameters(OracleCommand command, decimal weight, DateTime date)
        {
            Add(command, "weight", OracleDbType.Decimal, weight);
            Add(command, "weightDate", OracleDbType.Date, date.Date);
            Add(command, "weightTime", OracleDbType.Varchar2, FormatTime(date));
        }

        private static string FormatTime(DateTime date)
        {
            return date.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
        }

        private static void Add(OracleCommand command, string name, OracleDbType type, object value)
        {
            command.Parameters.Add(name, type).Value = value;
        }

        private static void ExecuteSingle(OracleCommand command, string description)
        {
            int affected = command.ExecuteNonQuery();
            if (affected != 1)
                throw new InvalidOperationException("Oracle " + description + " matched " + affected + " rows; expected exactly one.");
        }
    }
}
