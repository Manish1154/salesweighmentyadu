using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Classes
{
    public class PurchyFormat : comman.Comman
    {
        public PurchyFormat()
        {
            TableName = "Purchy_Format";
        }
        public DataSet getData()
        {
            string query = "Select PF_ID ID, PF_COLUMN [COLUMN], PF_HEADER HEADER, PF_REMARK REMARK, PF_LINE_NO LINE, PF_ROW_FR  R_FR, PF_FROM_TO R_TO from Purchy_Format ";
            return get_data_set(query);
        }

        public void start(string FiledName, string LineNo, string RowFrom, string Rowto, string Header, string Remark)
        {
            data.Clear();
            data.Add("PF_COLUMN", FiledName);
            data.Add("PF_HEADER", Header);
            data.Add("PF_REMARK", Remark);
            data.Add("PF_LINE_NO", LineNo);
            data.Add("PF_ROW_FR", RowFrom);
            data.Add("PF_FROM_TO", Rowto);

        }

        public void start(string code)
        {
            data.Clear();
            data.Add("PF_ID", code,true);
        }

        public void start(string ID,string FiledName, string LineNo, string RowFrom, string Rowto, string Header, string Remark)
        {
            data.Clear();
            data.Add("PF_ID", ID,true);
            data.Add("PF_COLUMN", FiledName);
            data.Add("PF_HEADER", Header);
            data.Add("PF_REMARK", Remark);
            data.Add("PF_LINE_NO", LineNo);
            data.Add("PF_ROW_FR", RowFrom);
            data.Add("PF_FROM_TO", Rowto);
        }
    }
}
