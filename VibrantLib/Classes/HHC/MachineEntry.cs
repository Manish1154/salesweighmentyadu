using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.HHC
{
   public class MachineEntry:comman.Comman
    {
       public MachineEntry()
       {
           TableName = "HHCVIS_MachineID";
       }
        public void start(string code)
        {
            data.Clear();
            data.Add("M_MachineCD", code,true);
        }

        public void start(string Machine, int Survey, int Weighments,DateTime dtFrom,DateTime dtTo,string TimeFrom,string TimeTo)
        {           
            data.Clear();
            data.Add("M_MachineID", Machine);
            data.Add("M_StpWt", Weighments.ToString());
            data.Add("M_StpSurvey", Survey.ToString());            
            data.Add("M_ValidDateFrom", dtFrom.ToString("MM/dd/yyyy"));
            data.Add("M_ValidDateTo", dtTo.ToString("MM/dd/yyyy"));
            data.Add("M_ValidTimeFrom", TimeFrom);
            data.Add("M_ValidTimeTo", TimeTo);
        }

        public System.Data.DataTable getGridData()
        {
            return get_data_set("Select M_MachineCD ID, M_MachineID 'Machine NO', M_StpWt 'Weighment', M_StpSurvey 'Survey',M_ValidDateFrom ValidDateFrom,	M_ValidDateTo ValidDateTo,	M_ValidTimeFrom ValidTimeFrom,	M_ValidTimeTo ValidTimeTo from HHCVIS_MachineID order by M_MachineCD").Tables[0];
        }

        public void start(string Machine, int Survey, int Weighments, string id, DateTime dtFrom, DateTime dtTo, string TimeFrom, string TimeTo)
        {
            data.Clear();
            data.Add("M_MachineCD", id, true);
            data.Add("M_MachineID", Machine);
            data.Add("M_StpWt", Weighments.ToString());
            data.Add("M_StpSurvey", Survey.ToString());
            data.Add("M_ValidDateFrom", dtFrom.ToString("MM/dd/yyyy"));
            data.Add("M_ValidDateTo", dtTo.ToString("MM/dd/yyyy"));
            data.Add("M_ValidTimeFrom", TimeFrom);
            data.Add("M_ValidTimeTo", TimeTo);
        }
    }
}
