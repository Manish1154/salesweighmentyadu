using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using MandiWeighment.Data;

namespace MandiWeighment.Printing
{
    [XmlRoot("root")]
    public class PurchyPrintRoot
    {
        [XmlElement("report")]
        public PurchyPrintReport Report { get; set; }
    }

    public class PurchyPrintReport
    {
        [XmlElement("page")]
        public PurchyPrintPage Page { get; set; }
    }

    public class PurchyPrintPage
    {
        [XmlAttribute]
        public int Lines { get; set; }
        [XmlAttribute]
        public int Purchyies { get; set; }
        [XmlElement]
        public List<Element> ViewElement { get; set; }
    }

    [XmlInclude(typeof(ValueElement))]
    [XmlInclude(typeof(RepeatElement))]
    public class Element
    {
        [XmlAttribute]
        public string Name { get; set; }
        [XmlAttribute]
        public string ViewType { get; set; }
        [XmlAttribute]
        public int PointX { get; set; }
        [XmlAttribute]
        public int PointY { get; set; }
    }

    public class ValueElement : Element
    {
        [XmlElement]
        public string Value { get; set; }
        [XmlElement]
        public int Row { get; set; }
        [XmlElement]
        public int Column { get; set; }
    }

    public class RepeatElement : Element
    {
        [XmlAttribute]
        public int Times { get; set; }
        [XmlElement]
        public int Row { get; set; }
    }

    internal static class MandiPrintFormat
    {
        internal static readonly string[] Fields =
        {
            "SLIP_NO", "WEIGHBRIDGE_NO", "GATE_ENTRY_NO", "VEHICLE_NO", "VEHICLE_TYPE", "PARTY", "MATERIAL", "RECEIVER",
            "GROSS_WEIGHT", "GROSS_DATE", "GROSS_TIME", "TARE_WEIGHT", "TARE_DATE", "TARE_TIME", "NET_WEIGHT"
        };

        internal static string ActivePath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MandiWeighment", "MandiWeighment.purformat"); }
        }

        internal static PurchyPrintRoot LoadActive()
        {
            string path = File.Exists(ActivePath) ? ActivePath : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MandiWeighment.purformat");
            PurchyPrintRoot format = Load(path);
            MapLegacyGateHeader(format);
            return format;
        }

        internal static void MapLegacyGateHeader(PurchyPrintRoot format)
        {
            List<ValueElement> elements = format.Report.Page.ViewElement.Cast<ValueElement>().ToList();
            if (elements.Any(e => e.ViewType == "columnvalue" &&
                string.Equals(e.Value, "GATE_ENTRY_NO", StringComparison.OrdinalIgnoreCase)))
                return;
            List<ValueElement> headers = elements.Where(e =>
                (e.ViewType == "textvalue" || e.ViewType == "txtvalue") &&
                string.Equals(e.Value.Trim(), "GATE NO.-", StringComparison.OrdinalIgnoreCase)).ToList();
            if (headers.Count != 1)
                return;
            ValueElement header = headers[0];
            List<ValueElement> candidates = elements.Where(e => e.ViewType == "columnvalue" &&
                string.Equals(e.Value, "WEIGHBRIDGE_NO", StringComparison.OrdinalIgnoreCase) &&
                e.Row == header.Row && e.Column >= header.Column + header.Value.Length).ToList();
            if (candidates.Count == 1)
                candidates[0].Value = "GATE_ENTRY_NO";
        }

        internal static PurchyPrintRoot Load(string path)
        {
            XmlReaderSettings settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 1048576 };
            PurchyPrintRoot format;
            using (XmlReader reader = XmlReader.Create(path, settings))
                format = (PurchyPrintRoot)new XmlSerializer(typeof(PurchyPrintRoot)).Deserialize(reader);
            Validate(format);
            return format;
        }

        internal static void SaveActive(PurchyPrintRoot format)
        {
            Validate(format);
            string directory = Path.GetDirectoryName(ActivePath);
            Directory.CreateDirectory(directory);
            string temporary = Path.Combine(directory, "MandiWeighment." + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (XmlWriter writer = XmlWriter.Create(temporary, new XmlWriterSettings { Indent = true, Encoding = new UTF8Encoding(false) }))
                    new XmlSerializer(typeof(PurchyPrintRoot)).Serialize(writer, format);
                if (File.Exists(ActivePath))
                    File.Replace(temporary, ActivePath, null);
                else
                    File.Move(temporary, ActivePath);
            }
            finally
            {
                if (File.Exists(temporary))
                    File.Delete(temporary);
            }
        }

        internal static void Validate(PurchyPrintRoot format)
        {
            if (format == null || format.Report == null || format.Report.Page == null ||
                format.Report.Page.ViewElement == null || format.Report.Page.Lines < 1 || format.Report.Page.Lines > 99)
                throw new InvalidOperationException("The print format must have a page with 1 to 99 lines.");
            if (format.Report.Page.ViewElement.Count == 0)
                throw new InvalidOperationException("Add at least one print element.");
            foreach (Element element in format.Report.Page.ViewElement)
            {
                ValueElement value = element as ValueElement;
                if (value == null)
                    throw new InvalidOperationException("Repeat elements are not supported in Mandi print formats.");
                if (value.Row < 1 || value.Row > format.Report.Page.Lines || value.Column < 1 || value.Column > 160)
                    throw new InvalidOperationException("Every print element needs a valid row and a column from 1 to 160.");
                if (string.IsNullOrEmpty(value.Value))
                    throw new InvalidOperationException("Every print element needs a value.");
                if (value.ViewType == "columnvalue")
                {
                    if (!Fields.Contains(value.Value, StringComparer.OrdinalIgnoreCase))
                        throw new InvalidOperationException("Unknown Mandi print field: " + value.Value);
                }
                else if (value.ViewType != "textvalue" && value.ViewType != "txtvalue")
                    throw new InvalidOperationException("Unsupported print element type: " + value.ViewType);
            }
        }

        internal static string Render(PurchyPrintRoot format, MandiDetails details, int weighbridge)
        {
            Validate(format);
            if (!string.IsNullOrEmpty(details.GateEntryNo) &&
                !format.Report.Page.ViewElement.Cast<ValueElement>().Any(e => e.ViewType == "columnvalue" &&
                    string.Equals(e.Value, "GATE_ENTRY_NO", StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("The print design does not contain GATE_ENTRY_NO. Add it in Tool > Print Setting before printing.");
            Dictionary<string, string> fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "SLIP_NO", details.Id.ToString(CultureInfo.InvariantCulture) },
                { "WEIGHBRIDGE_NO", weighbridge.ToString(CultureInfo.InvariantCulture) },
                { "GATE_ENTRY_NO", details.GateEntryNo },
                { "VEHICLE_NO", details.VehicleNo }, { "VEHICLE_TYPE", details.VehicleType },
                { "PARTY", details.Customer }, { "MATERIAL", details.Material }, { "RECEIVER", details.Receiver },
                { "GROSS_WEIGHT", Weight(details.Gross) }, { "GROSS_DATE", Date(details.GrossDate) }, { "GROSS_TIME", Time(details.GrossDate) },
                { "TARE_WEIGHT", Weight(details.Tare) }, { "TARE_DATE", Date(details.TareDate) }, { "TARE_TIME", Time(details.TareDate) },
                { "NET_WEIGHT", details.Gross.HasValue && details.Tare.HasValue ? Weight(details.Gross.Value - details.Tare.Value) : "" }
            };
            StringBuilder output = new StringBuilder();
            List<ValueElement> elements = format.Report.Page.ViewElement.Cast<ValueElement>().ToList();
            for (int row = 1; row <= format.Report.Page.Lines; row++)
            {
                StringBuilder line = new StringBuilder();
                foreach (ValueElement item in elements.Where(e => e.Row == row).OrderBy(e => e.Column))
                {
                    string value = item.ViewType == "columnvalue" ? fields[item.Value] : item.Value;
                    value = value ?? "";
                    if (value.Any(c => c < 32 || c > 126))
                        throw new InvalidOperationException("Print values must contain printable ASCII characters only.");
                    int start = item.Column - 1;
                    if (start < line.Length)
                        throw new InvalidOperationException("Print elements overlap on row " + row + ". Adjust the format.");
                    line.Append(' ', start - line.Length);
                    line.Append(value);
                }
                output.Append(line.ToString().TrimEnd()).Append("\r\n");
            }
            return output.ToString();
        }

        private static string Weight(decimal? weight) { return weight.HasValue ? weight.Value.ToString("0.##", CultureInfo.InvariantCulture) + "kg" : ""; }
        private static string Date(DateTime? date) { return date.HasValue ? date.Value.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture) : ""; }
        private static string Time(DateTime? date) { return date.HasValue ? date.Value.ToString("HH:mm:ss", CultureInfo.InvariantCulture) : ""; }
    }
}
