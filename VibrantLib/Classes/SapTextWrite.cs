using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Classes
{
    public class SapTextWrite
    {
        public string AppendOtherWeightOnSap(string Result)
        {
            DataRow Drdata=null;
            string ReturnData = "";
            try
            {
                try
                {
                    string Query = @"select OTH_NO,OTH_TRUCK,OTHER_IGP,OTH_NARRATION,OTH_TRANSPORTER,oth_ExciseGatePass,IT_DESC,OTH_DRIVER,USER_NAME,'B' oth_shift,
format(OTH_TAREDATETIME,'yyyy-MM-dd')'First Weight date',
format(OTH_TAREDATETIME,'HH:mm:ss')'First Weight time',
format((OTH_TARE),'0')GROSS,
format(OTH_GROSSDATETIME,'yyyy-MM-dd')'Second Weight date',
format(OTH_GROSSDATETIME,'HH:mm:ss')'Second Weight Time',
format((OTH_GROSS),'0')TARE,
format((case when ((OTH_GROSS)-(OTH_TARE))>0 then ((OTH_GROSS)-(OTH_TARE)) else 0 end),'0')NET
from VIB_OTHER_CANE 
left outer join vib_other_item on OTH_ITEM=IT_CODE
left outer join VIBUSERS on USER_LOGIN=OTH_GROSS_OPER
where OTH_NO=" + Result;
                    DataTable dtHelp = VibrantLib.Classes.oracle.OracleDb.get_Table(Query, Constr.constr);
                    if (dtHelp != null && dtHelp.Rows.Count > 0)
                    {
                        Drdata = dtHelp.Rows[0];
                    }
                }
                catch (Exception ex)
                {
                }
                if (Drdata == null) return "Data Not Found";               
                string filePath = ConfigurationManager.AppSettings["SAPFILE"].ToString();
                if (!File.Exists(filePath))
                {
                    File.Create(filePath).Close();                   
                }               
                using (StreamWriter sw = new StreamWriter(filePath,false))
                {
                    foreach (var cell in Drdata.ItemArray)
                    {
                        sw.WriteLine(cell.ToString()+",");
                    }
                }
                //string filePathServer = ConfigurationManager.AppSettings["SAPFILESERVER"].ToString();
                //if(filePath!= filePathServer)File.Copy(filePath, filePathServer,true);
                ReturnData = "done";
            }
            catch (Exception ex)
            {
                ReturnData = ex.Message;
            }
            return ReturnData;
        }

    }
}
