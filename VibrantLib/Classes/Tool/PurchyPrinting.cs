using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes.Tool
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
    public enum elementtype { columnvalue, textvalue };
    public class ValueElement : Element
    {
        public ValueElement()
        {
            ViewType = elementtype.columnvalue.ToString();
        }
        public ValueElement(elementtype type)
        {
            ViewType = type.ToString();
        }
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
    public class PurchyPrinting:Comman
    {
        public PurchyPrinting()
        {
            ConIndex = 0;
        }

        public string[] GetColumnsForPurchy(string ViewName)
        {
            try
            {
                ViewName = ViewName.ToUpper();
                string query = "SELECT column_name FROM information_schema.columns WHERE table_name = '" + ViewName+ "'";
                DataTable columnsdt= oracle.OracleDb.get_Table(query,Constr.constr);
                string[] columnsarray=columnsdt.Rows.OfType<DataRow>().Select(s => s[0].ToString()).ToArray();
                return columnsarray;

            }
            catch (Exception ex)
            {              
                return null;
            }
        }
    }
}
