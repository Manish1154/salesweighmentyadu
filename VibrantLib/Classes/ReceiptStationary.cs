using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes
{
   public class ReceiptStationary : Comman
    {
       public ReceiptStationary()
        {
            TableName = "St_Receipt";
        }
      

        public string getCenterName(string code)
        {
            return get_text_data("Select c_name from VIB_Centre where c_code=@code", Parameter("@code", code));
        }
        public void start(string ST_CODE,string ST_CATG,string ST_NUMBER,string ST_FLAG)
        {            
            data.Clear();
            data.Add("ST_CODE", ST_CODE);
            data.Add("ST_CATG", ST_CATG);
            data.Add("ST_NUMBER", ST_NUMBER);
            data.Add("ST_FLAG", ST_FLAG);
        }

        public string CheckPurchyNo(string fv ,string tv)
        {
            return get_text_data("Select COUNT(*) count from VIB_ST_CHALLAN where ST_NUMBER between @fv and @tv", Parameter("@fv", fv), Parameter("@tv", tv));
        }

        public bool Updatestatus(string ChallanNo, SqlTransaction transaction = null)
        {
            //data.Clear();
            //data.Add("ST_FLAG", "1");
            //data.Add("ST_NUMBER", ChallanNo, true);
            //if (transaction != null)
            //{
            //    return update(transaction);
            //}
            //else
            //    return update();
            return false;
        }
        public void saveReceipt(string p, string ef, string et, string gf, string gt, string rf, string rt,string Bor,out string count)
        {
            // using (SqlConnection connection = new SqlConnection(Constr.constr))
            //{
            //    //connection.Open();
            //    // SqlCommand // cmd = new SqlCommand();
            //    // cmd.Connection = connection;
            //    //cmd.CommandType = System.Data.CommandType.StoredProcedure;
            //    string query = "saveReceipt";
            //    SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
            //    execute_Procedure(query,
            //    Parameter("@code", p),
            //    Parameter("@e1", ef),
            //    Parameter("@e2", et),
            //    Parameter("@g1", gf),
            //    Parameter("@g2", gt),
            //    Parameter("@r1", rf),
            //    Parameter("@r2", rt),
            //    Parameter("@Bor", Bor),
            //    Parameter("@User", Constr.currentuser),
            //    outCount);

            //    count = outCount.Value.ToString();
            //connection.Close();
            // }
            count = "";
        }

        public DataTable GetStationaryDetail(string ChallanNo)
        {
            return get_data_set("select ST_NUMBER,ST_CODE,ST_CATG,ST_Bo from St_Receipt where ST_NUMBER=@ChallanNo and ST_FLAG=0 ", Parameter("ChallanNo", ChallanNo)).Tables[0];
        }

        public DataTable GetChallanDetail(string ChallanNo,string Centre)
        {
            string Query = @"SELECT CCH_CENTRE, c_name ,CCH_CHALLAN_NO,  CCH_TRUCK_NO, MD_CODE,MD_NAME,CCH_NILL_TRIP,  CCH_PLOT_NILL,  CCH_CANE_TYPE,  CCH_BALANCE_QTY,  
                                CCH_CNT_ARR_DT,  CCH_CNT_DEP_DT,  CCH_CNT_DEP_TM,  CCH_CNT_ARR_TM,  CCH_CLERK,cl_name,
                                CCH_TRANSPORTER_CODE,T.TP_NAME AS TNAME ,CCH_LOADER_CODE,L.LD_NAME AS LNAME,getdate() AS CruDate,CAST (CCH_DATE AS DATE) as CCH_DATE,FORMAT(CCH_SYS_DATE,'HHmm')CTIME,ISNULL(CCH_WEIGHT_FLAG,0)CCH_WEIGHT_FLAG,isnull(TR_CATEG,0)TR_CATEG
                                FROM VIB_CNT_CHALLAN_HHT
                                left outer join VIB_TRANS t on t.tp_code = CCH_TRANSPORTER_CODE
                                left outer join VIB_LOADER l on l.LD_code = CCH_LOADER_CODE
                                left outer join VIB_TRUCKS on CCH_TRUCK_NO = TR_NO
                                left outer join CENTRE_MODES_MAP on CMD_CODE=TR_MODE
                                left outer join VIB_MODES on CMD_MODECODE = MD_CODE
                                left outer join VIB_CENTRE_CLERK on cl_code = CCH_CLERK
                                left outer join VIB_Centre on c_code = CCH_CENTRE
                                WHERE CCH_CHALLAN_NO =" + ChallanNo+ "  and CCH_CENTRE='"+ Centre + "'";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }

        public int CheckChallanInSt_challanInManual(string ChallanNo, string Centre)
        {
            int RCount;
            string Data= oracle.OracleDb.get_String("Select count(*) from VIB_ST_CHALLAN where CH_CENTRE=" + Centre+" and "+ChallanNo+" between  CH_FROM and CH_TILL",Constr.constr);
            int.TryParse(Data, out RCount);
            return RCount;
        }
        public int CheckPriprintSlip(string PSlip, string Centre)
        {
            int RCount;
            string Data = oracle.OracleDb.get_String("Select count(*) from VIB_stat_control where ST_CNT='"+ Centre + "' and ST_NO='"+ PSlip + "'", Constr.constr);
            int.TryParse(Data, out RCount);
            return RCount;
        }

        public DataRow GetChallanDetailsInSt_challan(string ChallanNo, string Centre)
        {
          return oracle.OracleDb.get_DataRow("Select * from VIB_ST_CHALLAN where CH_CENTRE=" + Centre + " and " + ChallanNo + " between  CH_FROM and CH_TILL", Constr.constr);
            
        }


        public DataTable getPendingChallanList(DateTime FrmDate, DateTime ToDate, string Hed)
        {
            return get_data_set("Select ST_Number,ST_CATG,ST_CODE,c_name,Name,'DateFromTo'='" + FrmDate.ToString("MM/dd/yyyy") + "'+'-To-'+'" + ToDate.ToString("MM/dd/yyyy") + "','Header'='" + Hed + "' FROM  St_Receipt join Centre on c_code=ST_CODE join Cane_type on code=ST_CATG/10 where ST_Number between (Select MIN(tt_chalanNo) from TTare where CONVERT(nvarchar,tt_date,111) between '" + FrmDate.Year + "/" + FrmDate.ToString("MM") + "/" + FrmDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "') and (Select MAX(tt_chalanNo) from TTare where CONVERT(nvarchar,tt_date,111) between '" + FrmDate.Year + "/" + FrmDate.ToString("MM") + "/" + FrmDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "') and ST_Number Not in (Select tt_chalanNo from TTare) ").Tables[0];
        }

      
    }
}
