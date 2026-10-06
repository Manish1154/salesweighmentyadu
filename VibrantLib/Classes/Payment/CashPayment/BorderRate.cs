using sql_san;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Classes.Payment.CashPayment
{
    public class BorderRate:comman.Comman
    {

        public string getBorderName(string code)
        {
            return get_text_data("Select c_name from centre where c_code=@code", Parameter("@code", code));
        }

        public string getPass()
        {
            return get_text_data("Select r_value from remark where r_id=1");
        }

        public bool CheckIndent(string chalanfrom, string chalanto,string status)
        {
            string data;
            data = get_text_data("Select top 1 1  from BorderRate where	" + chalanfrom + "	between  B_IND_FROM and B_IND_TO and B_Flag="+status+"");
            data += get_text_data("Select top 1 1  from BorderRate where	" + chalanto + "	between  B_IND_FROM and B_IND_TO and B_Flag=" + status + "");
            if (data.Trim().Length == 0)
            {
                return true;
            }
            return false;
        }        
        public int InsertBorderRate(string B_CODE, string B_IND_FROM, string B_IND_TO, string B_ERRATE, string B_GRRATE, string B_RRRATE, string B_DOCNO, string B_LINENO,string data)
        {
            //
            DateTime dtcurrent=Constr.getDateTime();
            int Status = 0;
            // using (SqlConnection connection = new SqlConnection(Constr.constr))
            {
                //connection.Open();
                // SqlCommand // cmd = new SqlCommand();
                // cmd.Connection = connection;
                //cmd.CommandType = CommandType.Text;
                string query = "INSERT INTO BorderRate(B_CODE, B_IND_FROM, B_IND_TO, B_ERRATE, B_GRRATE, B_RRRATE, B_DOCNO, B_LINENO, B_DATE, B_CRBY, B_CRDATE,B_Flag) VALUES(@B_CODE, @B_IND_FROM, @B_IND_TO, @B_ERRATE, @B_GRRATE, @B_RRRATE, @B_DOCNO, @B_LINENO, GETDATE(), @B_CRBY, GETDATE(),@flag)";
                if(execute_non_query(query,
                Parameter("@B_CODE", B_CODE),
                Parameter("@B_IND_FROM", B_IND_FROM),
                Parameter("@B_IND_TO", B_IND_TO),
                Parameter("@B_ERRATE", B_ERRATE),
                Parameter("@B_GRRATE", B_GRRATE),
                Parameter("@B_RRRATE", B_RRRATE),
                Parameter("@B_DOCNO", B_DOCNO),
                Parameter("@B_LINENO", B_LINENO),
                Parameter("@flag", data),
                Parameter("@B_CRBY", Constr.currentuser)))
                {
                    Status = 1;
                }
                //Status=cmd.ExecuteNonQuery();
                
                if (data == "0")
                {
                    // cmd = new SqlCommand();
                    // cmd.Connection = connection;
                    //cmd.CommandType = CommandType.Text;
                    query = "Update Issued set is_tag=1,IS_TAG_DATE=GETDATE(),IS_up_by='"+Constr.currentuser+"',IS_up_Date=getdate(),IS_DS_DT='" + dtcurrent.ToString("MM/dd/yyyy") + "' where IS_NO between " + B_IND_FROM + " and " + B_IND_TO + " and is_status=0";
                    //Status = cmd.ExecuteNonQuery();
                    if(execute_non_query(query))
                    {
                        Status = 1;
                    }
                }
             
            }
            return Status;
        }

        public DataSet getChalanData(long Chalan_No_From, long Chalan_No_To)
        {
            return get_data_set("sELECT * FROM bORDERRATE where b_chalan between @chalanfrom and @chalanto", Parameter("@chalanfrom", Chalan_No_From.ToString()), Parameter("@chalanto", Chalan_No_To.ToString()));
        }

        public string CheckData(string chalanfrom, string chalanTo, string Bcode)
        {
            return get_text_data("select count(*) from BorderRate where b_code=@code and B_CHALAN BETWEEN @CHALANFROM AND @CHALANTO", Parameter("@CHALANFROM", chalanfrom.ToString()), Parameter("@CHALANTO", chalanTo.ToString()), Parameter("@code", Bcode.ToString()));
        }

        public bool CheckIndentTable(string Indent)
        {
            string data;
            data = get_text_data("Select 1 from Issued where IS_NO=@IsNo and IS_STATUS=0", Parameter("IsNo", Indent));            
            if (data=="1")
            {
                return true;
            }
            return false;
        }

        public double GetBorderRate(DateTime TokDate, string BoderCode, string Categ,string IndentNo)
        {
            double Rate = 0;
            //Select B_ERRATE,B_GRRATE,B_RRRATE From BorderRate where '998001120' between B_IND_FROM and B_IND_TO and B_CODE=403   order by b_date desc
            //DataTable dt = get_data_set("Select B_ERRATE,B_GRRATE,B_RRRATE From BorderRate where B_DATE=(Select Max(B_DATE) from BorderRate where CONVERT(nvarchar,B_DATE,111)<='" + TokDate.Year + "/" + TokDate.ToString("MM") + "/" + TokDate.ToString("dd") + "' and B_CODE=" + BoderCode + "  and B_Flag=0) and B_CODE=" + BoderCode + "  and B_Flag=0").Tables[0];
            DataTable dt = get_data_set("Select B_ERRATE,B_GRRATE,B_RRRATE From BorderRate where "+IndentNo+" between B_IND_FROM and B_IND_TO and B_CODE="+BoderCode+" and B_Flag=0  order by b_date desc").Tables[0];
            if(dt.Rows.Count>0)
            {
                if(Categ.ToUpper()=="EARLY")
                {
                    Rate = Convert.ToDouble(dt.Rows[0]["B_ERRATE"].ToString());
                }
                else if (Categ.ToUpper() == "GENERAL")
                {
                    Rate = Convert.ToDouble(dt.Rows[0]["B_GRRATE"].ToString());
                }
                else if (Categ.ToUpper() == "REJECTED")
                {
                    Rate = Convert.ToDouble(dt.Rows[0]["B_RRRATE"].ToString());
                }
            }
            return Rate;
        }

        public string GetBorderCode(string IndentNo)
        {
            string BDCD = get_text_data("Select B_CODE from BorderRate where " + IndentNo + " between B_IND_FROM and B_IND_TO and B_Flag=0 order by  b_id desc");
            if (BDCD == null || BDCD == "")
            {
                BDCD = "0";
            }
            return BDCD;
        }

        public int TagStatus(string IndNo)
        {
            int a = 0;
            string tag = get_text_data("Select is_tag from ISSUED where IS_NO="+IndNo+"");
            if(tag!="")
            {
                a = Convert.ToInt32(tag);
            }
            return a;
        }

        public double GetCHBorderRate(DateTime TokDate, string BoderCode, string Categ,string CHNO)
        {
            double Rate = 0;
            //DataTable dt = get_data_set("Select B_ERRATE,B_GRRATE,B_RRRATE From BorderRate where B_DATE=(Select Max(B_DATE) from BorderRate where CONVERT(nvarchar,B_DATE,111)<='" + TokDate.Year + "/" + TokDate.Month.ToString("MM") + "/" + TokDate.Day.ToString("dd") + "' and B_CODE=" + BoderCode + "  and B_Flag=1) and B_CODE=" + BoderCode + "  and B_Flag=1").Tables[0];
            DataTable dt = get_data_set("Select B_ERRATE,B_GRRATE,B_RRRATE From BorderRate where  " + CHNO + " between B_IND_FROM and B_IND_TO and B_CODE=" + BoderCode + "  and B_Flag=1 order by b_date desc").Tables[0];
            if (dt.Rows.Count > 0)
            {
                if (Categ.ToUpper() == "EARLY")
                {
                    Rate = Convert.ToDouble(dt.Rows[0]["B_ERRATE"].ToString());
                }
                else if (Categ.ToUpper() == "GENERAL")
                {
                    Rate = Convert.ToDouble(dt.Rows[0]["B_GRRATE"].ToString());
                }
                else if (Categ.ToUpper() == "REJECTED")
                {
                    Rate = Convert.ToDouble(dt.Rows[0]["B_RRRATE"].ToString());
                }
            }
            return Rate;
        }

        public string GetCHBorderCode(string IndentNo)
        {
            string BDCD = get_text_data("Select B_CODE from BorderRate where " + IndentNo + " between B_IND_FROM and B_IND_TO and B_Flag=1");
            if (BDCD == null && BDCD == "")
            {
                BDCD = "0";
            }
            return BDCD;
        }
    }
}
