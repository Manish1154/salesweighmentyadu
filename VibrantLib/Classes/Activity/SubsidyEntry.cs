using System;  
using System.Collections.Generic;  
using System.Linq;  
using System.Text;  
using System.Data.SqlClient;  
using VibrantLib.Classes.comman;  
using Microsoft.ApplicationBlocks.Data;  
using System.Data;  

namespace VibrantLib.Classes.Activity
{
public class SubsidyEntry : Comman
    {

        public void Start(string sb_type, string sb_doc, string sb_srno, string acdo, string village, string grower, DateTime date, string quantity, string distance, string labourrate, string transrate)
        {
            data.Clear();  
            data.Add("sb_type", sb_type,true);  
            data.Add("sb_doc_no", sb_doc,true);  
            data.Add("sb_sr_no", sb_srno,true);  
            data.Add("sb_acdo", acdo);  
            data.Add("SB_VILLAGE", village);  
            data.Add("SB_GROWER", grower);  
            data.Add("SB_DATE", date.ToString("MM/dd/yyyy"));  
            data.Add("SB_QUANTITY", quantity);  
            data.Add("SB_DISTANCE", distance);  
            data.Add("SB_LABOUR_RATE", labourrate);  
            data.Add("SB_TRANSPORTER_RATE", transrate);  

        }

        public void Start(string sub_type, string sb_doc, string srno)
        {
            data.Clear();  
            data.Add("sb_type", sub_type, true);  
            data.Add("sb_doc_no", sb_doc, true);  
            data.Add("sb_sr_no", srno, true);  
        }


        public DataTable get_data_for_grid(string subsidy_type, string doc_no, string sr_no)
        {
            //try
            //{

            //    string query = "select sb_type,SB_DOC_NO,SB_ACDO,U_NAME,SB_SR_NO,SB_VILLAGE,V_NAME,SB_GROWER,G_NAME,SB_DATE,SB_QUANTITY,SB_DISTANCE,SB_LABOUR_RATE,SB_TRANSPORTER_RATE from SUBSIDY sb join Village v on sb.SB_VILLAGE=v.v_code join Grower g on SB_GROWER=g_code join Users u on SB_ACDO=u.u_code WHERE sb_type like @sbtype and sb_doc_no like @docno and sb_sr_no like @srno";  
            //    DataSet ds = get_data_set(query, new SqlParameter("sbtype", "%" + subsidy_type + "%"), new SqlParameter("docno", "%" + doc_no + "%"), new SqlParameter("srno", "%" + sr_no + "%"));  
            //    if (ds != null)
            //    {
            //        return ds.Tables[0];  
            //    }
            //    else
            //    {
            //        return null;  
            //    }
                
            //}
            //catch (Exception exx)
            //{

            //}
            return null;  
        }
    }
}
