using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.oracle;

namespace VibrantLib.Classes
{
    public class OthPrint
    {
        #region OthPrint
        public DataTable OthPrinting(string OthNo)
        {
            string q = @"Select Oth_No,OTH_TOKEN_DATE,OTH_TRUCK,OTH_SUPPLIER,VD_NAME,IT_DESC,OTH_GROSS,OTH_GROSS_DATE,right('0000'+cast(OTH_GROSS_TIME as varchar),4)OTH_GROSS_TIME,OTH_TARE,OTH_TARE_DATE,right('0000'+cast(OTH_TARE_TIME as varchar),4)OTH_TARE_TIME,(OTH_GROSS-OTH_TARE)NETWT,OTH_TARE_OPER,OTH_TR_FIMG,OTH_TR_BIMG,OTH_GR_FIMG,OTH_GR_BIMG,OTH_TOK_FIMG,OTH_TOK_BIMG FROM VIB_OTHER_CANE 
            Left join VIB_OTH_VENDOR on OTH_SUPPLIER=VD_CODE
            Left join VIB_OTHER_ITEM on OTH_ITEM=IT_CODE
            Where Oth_No='" + OthNo + "'";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

    }
}
