using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

/// <summary>
/// Summary description for UpdateLog
/// </summary>
public class UpdateLog
{
    public UpdateLog()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    CentreMasterCla Cnt = new CentreMasterCla();
    public void UpdateLogData(string Factory, DataTable dtold, DataTable dtNew, string TableName, string Opration, string Users, string PKeycols)
    {
        string[] pcols = PKeycols.Split(',');
        if (dtold.Rows.Count > 0 && dtNew.Rows.Count > 0)
        {
            foreach (DataRow item in dtold.Rows)
            {
                DataRow DrNew = dtNew.Rows[0];
                foreach (DataColumn column in dtold.Columns)
                {
                    string col = column.ColumnName.ToString();
                    if (item[col].ToString() != DrNew[col].ToString())
                    {
                        string Query = "";
                        if (pcols.Count() == 1)
                        {
                            string Code1 = item[pcols[0]].ToString();
                            Query = @" select sep.value [Description]    from sys.tables st   
                                      inner join sys.columns sc on st.object_id = sc.object_id
                                      left join sys.extended_properties sep on st.object_id = sep.major_id
                                      and sc.column_id = sep.minor_id and sep.name = 'MS_Description'
                                       where st.name ='" + TableName + "'   and sc.name = '" + col + "'";
                            object Data1 = OracleDb.get_String(Query, Constr.constr);string Desc = " ";
                            if (Data1 != null)
                            {
                                if (Data1.ToString().Length > 0)
                                {
                                    Desc = Data1.ToString();
                                }
                            }
                            Cnt.InsertVibLog(Code1.Trim(), "0", TableName+"_"+Opration, col, item[col].ToString(), DrNew[col].ToString());
                            //Query = "INSERT INTO dbo.Viblog(L_FACTORY,L_OPRATION,L_TABLE,L_Code1,L_Col,L_DESC,L_OLD_VAL,L_NEW_VAL,L_DATE,L_USER)VALUES ('" + Factory + "','" + Opration + "','" + TableName + "','" + Code1 + "','" + col + "','" + Desc + "','" + item[col].ToString() + "','" + DrNew[col].ToString() + "',getdate(),'" + Users + "')";
                            //SqlHelper.ExecuteNonQuery(CnSettings.cnString1, CommandType.Text, Query);
                        }
                    }
                }
            }
        }
    }
}