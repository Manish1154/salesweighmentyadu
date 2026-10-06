using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Classes.Activity
{
    public class ExcessPurchyAdjustment : comman.Comman
    {

        DataSet dsGrower = null;
        DataSet dsIndent = null;
        public void PurchyAdjustment(int Mode)
        {
            dsGrower = GetGrower();
            dsIndent = GetIndentData(Mode);
            StringBuilder sbRowNumbers = new StringBuilder();
            foreach (DataRow dr in dsGrower.Tables[0].Rows)
            {
                int CartWaight, Vill, Code,  noofpurchy;
                decimal NetExcess;
                int.TryParse(dr["g_vill"].ToString(), out Vill);
                int.TryParse(dr["g_code"].ToString(), out Code);
                int.TryParse(dr["cartweight"].ToString(), out CartWaight);
                decimal.TryParse(dr["NetExcess"].ToString(), out NetExcess);
                noofpurchy =(int) NetExcess / CartWaight;
                if (noofpurchy > 0)
                {
                    DataRow[] drIndents = dsIndent.Tables[0].Select("I_VILL=" + Vill + " and I_GROW=" + Code);
                    int Count = 0;
                    foreach (DataRow drPurchy in drIndents)
                    {
                        long RowNo;
                        long.TryParse(drPurchy["I_ROWNO"].ToString(), out RowNo);
                        sbRowNumbers.Append(RowNo + ",");
                        Count++;
                        if (Count >= noofpurchy)
                        {
                            break;
                        }
                    }
                }

            }
            string data=sbRowNumbers.ToString();
            if (data.Length > 0)
            {
                data=data.Substring(0, data.Length - 1);
                updateAdjustmentPurchy(data);
            }
        }

        DataSet GetGrower()
        {
            string Query = "declare @cartweight int=0;Select @cartweight=md_qty from Mode where md_code=1; Select g_vill,g_code,@cartweight cartweight, ((ISNULL(g_excess,0)-isnull(g_short,0))-((Select COUNT(*) from Indents  where I_VILL=g_vill and I_GROW=g_code and I_STATUS=1)*@cartweight))NetExcess  from Grower where (ISNULL(g_excess,0)-isnull(g_short,0))>=(((Select COUNT(*) from Indents  where I_VILL=g_vill and I_GROW=g_code and I_STATUS=1)*@cartweight)+@cartweight)";
            return get_data_set(Query);
        }
        DataSet GetIndentData(int Mode)
        {
            string Query = "";
            if (Mode == 0)
            {
                Query = "Select I_VILL,I_GROW,I_ROWNO from Indents where I_STATUS=0 order by I_FTN,I_COL";
            }
            else
            {
                Query = "Select I_VILL,I_GROW,I_ROWNO from Indents where I_STATUS=0 order by I_FTN desc,I_COL desc ";
            }
            return get_data_set(Query);
        }
        bool updateAdjustmentPurchy(string RowNumbers)
        {
            string Query = "Update Indents set I_STATUS=1 where I_ROWNO in(" + RowNumbers + ")";
           return execute_non_query(Query);
        }

    }
}
