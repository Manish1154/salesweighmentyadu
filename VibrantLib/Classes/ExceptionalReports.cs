using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.oracle;

namespace VibrantLib.Classes
{
    public class ExceptionalReports
    {
        #region TareWeightDifferenceinRecipt
        public DataTable AbnormalwiseDetails(DateTime dtfrom, DateTime dtTo)
        {
            string q = @"SELECT aw_loc_cd as CenterCode,c_name as CenterName,aw_truck as TruckNo,aw_doc_no as TareSlip,aw_date as Truckdate,AW_FST_REMARKS AS Remarks " +
                        "from VIB_ABNORMAL_WMNT " +
                        "join VIB_centre on c_code = aw_loc_cd " +
                        "join VIB_TRUCKDAT on AW_DOC_NO = T_GETPASS and aw_loc_cd = t_centre " +
                        "join VIB_trucks on T_TRUCK = tr_no " +
                        "where  CAST(aw_date AS DATE) BETWEEN ('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "')  and aw_reason = 2  " +
                        "order by AW_Date ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        //public DataTable TruckDatwiseDetails(string weight, DateTime dtfrom, DateTime dtTo)
        //{
        //     string q = @"with cte as (SELECT  t_centre as CenterCode, c_name as CenterName, t_truck as TruckNo, t_getpass as TareSlip, t_date as Truckdate, tr_tare as standardwt, t_tare as actualwt, (tr_tare - t_tare) as Diffintarewt  " +
        //                 "from VIB_TRUCKDAT " +
        //                 "join VIB_centre on c_code = t_centre " +
        //                 "join VIB_trucks on T_TRUCK = tr_no " +
        //                 "where  CAST(t_date AS DATE) BETWEEN ('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') " +
        //                 "order by t_centre) " +
        //                 "select* from cte where Diffintarewt > '" + weight + "' " +
        //                 "ORDER BY Diffintarewt";
        //    return oracle.OracleDb.get_Table(q, Constr.constr);
        //}
        #endregion

        #region GrossWeightDiffrenceinRecipt
        public DataTable RefSlipwiseDetails(DateTime dtfrom, DateTime dtTo)
        {
            string q = @"SELECT AW_DOC_NO , T_TRUCK AS TRUCKNO,T_CENTRE AS CENTERCODE,C_NAME AS CENTRENAME,T_CHALLAN AS CHALLANNO,T_TOKEN AS TOKENNO,aw_doc_no, T_TT_DATE_TIME AS TOKENDATETIME, T_GETPASS AS GROSSSLIP, T_GR_DATE_TIME AS GROSSDATETIME, T_GROSS AS GROSSWEIGHT, T_TR_DATE_TIME AS TAREDATETIME, T_TARE AS TAREWEIGHT " +
                        "FROM VIB_TRUCKDAT " +
                        "JOIN VIB_CENTRE ON C_CODE = T_CENTRE " +
                        "JOIN VIB_ABNORMAL_WMNT ON aw_ref_doc_no = T_TOKEN  " +
                        "WHERE CAST(T_DATE AS DATE)  BETWEEN ('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') AND AW_REASON = 1 ORDER BY AW_DATE ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable SlipTruckdatwiseDetails(string slipno)
        {
            string q = @"SELECT T_TRUCK AS TRUCKNO,T_CENTRE AS CENTRECODE, C_NAME AS CENTRENAME,T_CHALLAN AS CHALLANNO,T_TOKEN AS TOKENNO,T_TT_DATE_TIME AS TOKENDATETIME , T_GETPASS AS GROSSSLIP, T_GR_DATE_TIME AS GROSSDATETIME,T_GROSS AS GROSSWEIGHT,T_TR_DATE_TIME AS TAREDATETIME,T_TARE AS TAREWEIGHT " +
                        "FROM VIB_TRUCKDAT " +
                        "JOIN VIB_CENTRE ON C_CODE = T_CENTRE " +
                        "WHERE T_TOKEN='" + slipno + "'";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region DiffingrosstareMintimeinminutes
        public DataTable Purchasewisedetailse(DateTime dtfrom, DateTime dtTo, string Time)
        {
            string q = @"SELECT M_VILL AS VILLAGECODE, M_GROW AS GROWERCODE,G_NAME AS GROWERNAME , M_IND_NO AS INDENTNO, M_GROS_NO AS GROSSSLIP , M_GR_DATE_TIME AS GROSSDATE, M_GROSS AS GROSSWT , M_NUMBER AS TARESLIP,AW_FST_REMARKS AS REMARKS  " +
                        "FROM VIB_MILL_PUR " +
                        "JOIN VIB_GROWER ON G_CODE = M_GROW  AND G_VILL=M_VILL " +
                        "JOIN VIB_ABNORMAL_WMNT ON AW_DOC_NO = M_GROS_NO " +
                        "WHERE AW_REASON = 4 AND M_CENTRE = 100 AND(DATEDIFF(MINUTE,AW_DATE_TIME , M_GR_DATE_TIME)) < '" + Time + "' AND CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "')" +
                        "ORDER BY M_DATE,M_GROW,M_VILL,M_NUMBER";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region DiffingrosstaretimeMorethaninhour
        public DataTable PurchasewiseGrtimeMorethanTrtimeinhour(DateTime dtfrom, DateTime dtTo)
        {
            string q = @"SELECT M_VILL AS VILLAGECODE, M_GROW AS GROWERCODE,G_NAME AS GROWERNAME,G_FATHER AS GROWERFATHERNAME, M_IND_NO AS INDENTNO, M_GROS_NO AS GROSSSLIP , M_GR_DATE_TIME AS GROSSDATE, M_GROSS AS GROSSWT , M_NUMBER AS TARESLIP,AW_FST_REMARKS AS REMARKS " +
                        "FROM VIB_MILL_PUR " +
                        "JOIN VIB_GROWER ON G_CODE = M_GROW AND G_VILL=M_VILL " +
                        "JOIN VIB_ABNORMAL_WMNT ON AW_DOC_NO = M_GROS_NO " +
                        "WHERE M_CENTRE = 100 AND CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') AND AW_REASON =5 " +
                        "ORDER BY M_DATE,M_GROW,M_VILL,M_NUMBER ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region DiffinTokenAndGrossTimemorethXhour
        public DataTable GrosswisetokenandGrtimediffmax(DateTime dtfrom, DateTime dtTo, string Time)
        {
            string q = @"SELECT GR_VILL AS VILLAGECODE, GR_GROWR AS GROWERCODE , GR_NAME AS GROWERNAME,G_FATHER AS FATHERNAME, GR_INDNO AS INDENTNO,GR_TOKEN AS TOKENNO,GR_T_DATE_TIME AS TOKENDATETIME,GR_NO AS GROSSSILP, AW_DATE_TIME AS ABNORMALDATETIME, cast((datediff( minute, AW_DATE_TIME , GR_T_DATE_TIME))/60 as numeric(10, 2)) AS TIMEDIFFINMIN " +
                        "FROM VIB_GROSS " +
                        "JOIN VIB_GROWER ON GR_GROWR = G_CODE AND GR_VILL = G_VILL " +
                        "JOIN VIB_ABNORMAL_WMNT ON GR_NO = AW_DOC_NO " +
                        "WHERE AW_REASON = 8 AND (datediff( minute, AW_DATE_TIME , GR_T_DATE_TIME))> '" + Time + "' AND CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') " +
                        "ORDER BY AW_DATE";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable MillpurwiseTokenandGrtimediffmax(DateTime dtfrom, DateTime dtTo, string Time)
        {
            string q = @"SELECT M_VILL AS VILLAGECODE, M_GROW AS GROWERCODE , G_NAME AS GROWERNAME,G_FATHER AS FATHERNAME, M_IND_NO AS INDENTNO,M_TOK_NO AS TOKENNO,M_T_DATE_TIME AS TOKENDATETIME,M_GROS_NO AS GROSSSILP, AW_DATE_TIME AS ABNORMALDATETIME, cast((datediff(minute, AW_DATE_TIME,M_T_DATE_TIME ))/ 60 as NUMERIC(10, 2)) AS TIMEDIFFINMIN  " +
                        "FROM VIB_MILL_PUR  " +
                        "JOIN VIB_GROWER ON M_GROW = G_CODE AND M_VILL = G_VILL  " +
                        "JOIN VIB_ABNORMAL_WMNT ON M_TOK_NO = AW_DOC_NO " +
                        "WHERE AW_REASON = 8 AND(datediff(minute,AW_DATE_TIME , M_T_DATE_TIME)) > '" + Time + "' AND CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') " +
                        "ORDER BY AW_DATE";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region DiffinTokenAndGrossTimeminmumthXhour
        public DataTable GrosswisetokenandGrtimediffmin(DateTime dtfrom, DateTime dtTo, string Time)
        {
            string q = @"SELECT GR_VILL AS VILLAGECODE, GR_GROWR AS GROWERCODE , GR_NAME AS GROWERNAME,G_FATHER AS FATHERNAME, GR_INDNO AS INDENTNO,GR_TOKEN AS TOKENNO,GR_T_DATE_TIME AS TOKENDATETIME,GR_NO AS GROSSSILP, AW_DATE_TIME AS ABNORMALDATETIME, cast((datediff(minute ,AW_DATE_TIME , GR_T_DATE_TIME)) / 60 as numeric(10, 2)) AS TIMEDIFFINMIN  " +
                        "FROM VIB_GROSS " +
                        "JOIN VIB_GROWER ON GR_GROWR = G_CODE AND GR_VILL = G_VILL " +
                        "JOIN VIB_ABNORMAL_WMNT ON GR_NO = AW_DOC_NO " +
                        "WHERE AW_REASON = 9 AND (datediff(minute,AW_DATE_TIME,GR_T_DATE_TIME)) > '" + Time + "' AND CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') " +
                        "ORDER BY AW_DATE";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable MillpurwiseTokenandGrtimediffmin(DateTime dtfrom, DateTime dtTo, string Time)
        {
            string q = @" SELECT M_VILL AS VILLAGECODE, M_GROW AS GROWERCODE , G_NAME AS GROWERNAME,G_FATHER AS FATHERNAME, M_IND_NO AS INDENTNO,M_TOK_NO AS TOKENNO,M_T_DATE_TIME AS TOKENDATETIME,M_GROS_NO AS GROSSSILP, AW_DATE_TIME AS ABNORMALDATETIME, cast((DATEDIFF(minute,AW_DATE_TIME,M_T_DATE_TIME )) / 60 as NUMERIC(10, 2)) AS TIMEDIFFINMIN  " +
                        " FROM VIB_MILL_PUR  " +
                        " JOIN VIB_GROWER ON M_GROW = G_CODE AND M_VILL = G_VILL  " +
                        " JOIN VIB_ABNORMAL_WMNT ON M_TOK_NO = AW_DOC_NO " +
                         "WHERE AW_REASON = 9 AND (DATEDIFF(minute,AW_DATE_TIME,M_T_DATE_TIME)) > '" + Time + "' AND CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') " +
                         "ORDER BY AW_DATE";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region ActualTareWtislessthanMinTareWt
        public DataTable Diffintarewtsmin(DateTime dtfrom, DateTime dtTo)
        {
            string q = @"SELECT M_DATE AS MDATE,M_NUMBER AS PURCHYNO,M_VILL AS VILLAGECODE,M_GROW AS GROWERCODE,M_NAME AS GROWERNAME,G_FATHER AS FATHERNAME,M_IND_NO AS INDENTNO,C_NAME AS CENTRENAME,MD_NAME AS MODENAME,AW_FST_REMARKS " +
                        "FROM VIB_MILL_PUR " +
                        "JOIN VIB_GROWER ON M_GROW = G_CODE AND M_VILL=G_VILL " +
                        "JOIN VIB_CENTRE ON M_IND_CN = C_CODE " +
                        "JOIN VIB_MODES ON M_MODE = MD_CODE " +
                        "JOIN VIB_ABNORMAL_WMNT ON M_GROS_NO = AW_DOC_NO " +
                        "WHERE AW_REASON=12 AND CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') " +
                        "ORDER BY AW_DATE_TIME";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region ActualTareWtisMorethanMaxTareWt
        public DataTable Diffintarewtsmax(DateTime dtfrom, DateTime dtTo)
        {
            string q = @"SELECT M_DATE AS MDATE,M_NUMBER AS PURCHYNO,M_VILL AS VILLAGECODE,M_GROW AS GROWERCODE,M_NAME AS GROWERNAME,G_FATHER AS FATHERNAME,M_IND_NO AS INDENTNO,C_NAME AS CENTRENAME,MD_NAME AS MODENAME,MD_MAX_TARE_LIMIT AS MAXTAREWT,AW_FST_REMARKS
                         FROM VIB_MILL_PUR 
                         JOIN VIB_GROWER ON M_GROW = G_CODE AND M_VILL=G_VILL 
                         JOIN VIB_CENTRE ON M_IND_CN = C_CODE 
                         JOIN VIB_MODES ON M_MODE = MD_CODE 
                         JOIN VIB_ABNORMAL_WMNT ON M_GROS_NO = AW_DOC_NO 
                         WHERE  AW_REASON=13 AND CAST(AW_DATE AS DATE) between '" + dtfrom.ToString("dd-MMM-yyyy") + "' and '" + dtTo.ToString("dd-MMM-yyyy") + "' ORDER BY AW_DATE_TIME";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }


        #endregion

        #region ActualGrossWtislessthanMinGrossWt
        public DataTable DiffinMinGrosswts(DateTime dtfrom, DateTime dtTo)
        {
            string q = @"SELECT M_DATE AS MDATE,M_NUMBER AS PURCHYNO,M_VILL AS VILLAGECODE,M_GROW AS GROWERCODE,M_NAME AS GROWERNAME,G_FATHER AS FATHERNAME,M_IND_NO AS INDENTNO,C_NAME AS CENTRENAME,MD_NAME AS MODENAME,AW_FST_REMARKS " +
                        "FROM VIB_MILL_PUR " +
                        "JOIN VIB_GROWER ON M_GROW = G_CODE AND M_VILL=G_VILL " +
                        "JOIN VIB_CENTRE ON M_CENTRE = C_CODE " +
                        "JOIN VIB_MODES ON M_MODE = MD_CODE " +
                        "JOIN VIB_ABNORMAL_WMNT ON M_GROS_NO = AW_DOC_NO " +
                        "WHERE CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') AND AW_REASON=15 ORDER BY AW_DATE_TIME";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region ActualGrossWtisMorethanMaxGrossWt
        public DataTable DiffinMaxGrosswts(DateTime dtfrom, DateTime dtTo)
        {
            string q = @"SELECT M_DATE AS MDATE,M_NUMBER AS PURCHYNO,M_VILL AS VILLAGECODE,M_GROW AS GROWERCODE,M_NAME AS GROWERNAME,G_FATHER AS FATHERNAME,M_IND_NO AS INDENTNO,C_NAME AS CENTRENAME,MD_NAME AS MODENAME,AW_FST_REMARKS " +
                        "FROM VIB_MILL_PUR  " +
                        "JOIN VIB_GROWER ON M_GROW = G_CODE AND M_VILL=G_VILL " +
                        "JOIN VIB_CENTRE ON M_IND_CN = C_CODE " +
                        "JOIN VIB_MODES ON M_MODE = MD_CODE " +
                        "JOIN VIB_ABNORMAL_WMNT ON M_GROS_NO = AW_DOC_NO " +
                        "WHERE CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') AND AW_REASON=14 " +
                        "ORDER BY AW_DATE_TIME ";
            return oracle.OracleDb.get_Table(q, Constr.constr);

        }
        #endregion

        #region ActualTRWtisMorethanMaxTRWtinRecipt
        public DataTable DiffinMaxTarewts(DateTime dtfrom, DateTime dtTo)
        {
            string q = @"SELECT T_CENTRE AS CENTRECODE,C_NAME AS CENTRENAME,T_TRUCK AS TRUCKNO,T_GETPASS AS TARESLIP,T_TR_DATE_TIME AS TAREDATETIME,MD_MAX_TARE_LIMIT AS MAXTAREWT,T_TARE AS ACTUALTAREWT,(T_TARE - MD_MAX_TARE_LIMIT)AS DIFFINTAREWT " +
                        "FROM VIB_TRUCKDAT " +
                        "JOIN VIB_CENTRE ON T_CENTRE = C_CODE " +
                        "JOIN VIB_MODES ON T_MODE = MD_CODE " +
                        "JOIN VIB_ABNORMAL_WMNT ON AW_DOC_NO = T_GETPASS " +
                        "WHERE CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') AND AW_REASON=19 " +
                        "ORDER BY AW_DATE_TIME";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region ActualTRWtisLessthanMinTRWtinRecipt
        public DataTable DiffinMinTarewts(DateTime dtfrom, DateTime dtTo)
        {
            string q = @"SELECT T_CENTRE AS CENTRECODE,C_NAME AS CENTRENAME,T_TRUCK AS TRUCKNO,T_GETPASS AS TARESLIP,T_TR_DATE_TIME AS TAREDATETIME,MD_MIN_TARE AS MINTAREWT,T_TARE AS ACTUALTAREWT,(MD_MIN_TARE - T_TARE)AS DIFFINTAREWT " +
                        "FROM VIB_TRUCKDAT " +
                        "JOIN VIB_CENTRE ON T_CENTRE = C_CODE " +
                        "JOIN VIB_MODES ON T_MODE = MD_CODE " +
                        "JOIN VIB_ABNORMAL_WMNT ON AW_DOC_NO = T_GETPASS " +
                        "WHERE CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') AND AW_REASON=18 " +
                        "ORDER BY AW_DATE_TIME";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region ConsecutiveGrossWeightDiffrencePurchase
        public DataTable RefSlipwiseDetailsPur(DateTime dtfrom, DateTime dtTo)
        {
            string q = @"SELECT AW_DOC_NO,M_GROW , G_NAME,M_CENTRE AS CENTRECODE,C_NAME AS CENTRENAME,M_NUMBER AS PURCHYNO,M_GR_DATE_TIME AS GROSSDATETIME, M_GROSS AS GROSSWT,M_TR_DATE_TIME AS TAREDATETIME,M_TARE AS TAREWT " +
                        "FROM VIB_MILL_PUR  " +
                        "JOIN VIB_GROWER ON M_GROW=G_CODE AND M_VILL=G_VILL " +
                        "JOIN VIB_CENTRE ON M_CENTRE = C_CODE " +
                        "JOIN VIB_ABNORMAL_WMNT ON M_TOK_NO = AW_REF_DOC_NO " +
                        "WHERE AW_REASON=21 AND CAST(AW_DATE AS DATE)  BETWEEN ('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "')";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable SlipwiseMILLPURDetails(string slipno)
        {
            string q = @"SELECT M_TOK_NO AS SLIPNO,M_GROW , G_NAME, M_CENTRE AS CENTRECODE,C_NAME AS CENTRENAME,M_NUMBER AS PURCHYNO,M_GR_DATE_TIME AS GROSSDATETIME,M_GROSS AS GROSSWT,M_TR_DATE_TIME AS TAREDATETIME,M_TARE AS TAREWT " +
                        "FROM VIB_MILL_PUR " +
                         "JOIN VIB_GROWER ON M_GROW=G_CODE AND M_VILL=G_VILL " +
                        "JOIN VIB_CENTRE ON M_CENTRE = C_CODE " +
                        "WHERE M_TOK_NO='" + slipno + "'";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable SlipGrosswiseDetails(string slipno)
        {
            string q = @"SELECT GR_NO AS SLIPNO,GR_GROWR,G_NAME, GR_CN_CD AS CENTRECODE,C_NAME AS CENTRENAME,GR_INDNO AS PURCHYNO,GR_DATE_TIME AS GROSSDATETIME,GR_QTY AS GROSSWT " +
                        "FROM VIB_GROSS " +
                        "JOIN VIB_GROWER ON GR_GROWR=G_CODE AND GR_VILL=G_VILL " +
                        "JOIN VIB_CENTRE ON GR_CN_CD = C_CODE " +
                        "WHERE GR_NO ='" + slipno + "'";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region UnserialTokenToGrossinPurchase
        public DataTable UnserialTokengross(DateTime dtfrom, DateTime dtTo)
        {
            string q = @"SELECT M_VILL AS VILLAGECODE,  M_GROW AS GROWERCODE,G_NAME AS GROWERNAME,G_FATHER AS GROWERFATHERNAME,M_TOK_NO AS TOKENNO,M_T_DATE_TIME AS TOKENDATETIME,M_MODE AS MODECODE,MD_NAME AS MODENAME,M_IND_NO AS INDENTNO, AW_FST_REMARKS AS REMARK " +
                        "FROM VIB_MILL_PUR " +
                        "JOIN VIB_GROWER ON M_GROW = G_CODE AND M_VILL=G_VILL " +
                        "JOIN VIB_MODES ON M_MODE=MD_CODE " +
                        "JOIN VIB_ABNORMAL_WMNT ON M_TOK_NO = AW_DOC_NO  " +
                        "WHERE AW_REASON=51 AND CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') ORDER BY AW_DATE";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable GrossWUnserialTokengross(DateTime dtfrom, DateTime dtTo)
        {
            string q = @"SELECT GR_VILL AS VILLAGECODE, GR_GROWR AS GROWERCODE,G_NAME AS GROWERNAME,G_FATHER AS GROWERFATHERNAME,GR_TOKEN AS TOKENNO, GR_T_DATE_TIME AS TOKENDATETIME,GR_MODE AS MODECODE,MD_NAME AS MODENAME,GR_INDNO AS INDENTNO,AW_FST_REMARKS AS REMARK " +
                        "FROM VIB_GROSS " +
                        "JOIN VIB_GROWER ON GR_GROWR = G_CODE AND GR_VILL=G_VILL " +
                        "JOIN VIB_MODES ON GR_MODE = MD_CODE " +
                        "JOIN VIB_ABNORMAL_WMNT ON GR_TOKEN = AW_DOC_NO   " +
                        "WHERE AW_REASON=51 AND CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') ORDER BY AW_DATE";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region UnserialTokenToGrossinRecipt
        public DataTable UnserialTokengrossRecipt(DateTime dtfrom, DateTime dtTo)
        {
            string q = @"SELECT T_CENTRE AS CENTRECODE,C_NAME AS CENTRENAME,T_TRUCK AS TRUCKNO,T_CHALLAN AS CHALLANNO,T_TR_DATE_TIME AS TAREDATE,AW_FST_REMARKS AS REMARK " +
                        "FROM VIB_TRUCKDAT " +
                        "JOIN VIB_CENTRE ON T_CENTRE=C_CODE " +
                        "JOIN VIB_ABNORMAL_WMNT ON T_TOKEN=AW_DOC_NO " +
                        "WHERE AW_REASON=52 AND CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') ORDER BY AW_DATE";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        //public DataTable GrossWUnserialTokengross(DateTime dtfrom, DateTime dtTo)
        //{
        //    string q = "  SELECT GR_VILL AS VILLAGECODE, GR_GROWR AS GROWERCODE,G_NAME AS GROWERNAME,G_FATHER AS GROWERFATHERNAME,GR_TOKEN AS TOKENNO, GR_T_DATE_TIME AS TOKENDATETIME,GR_MODE AS MODECODE,MD_NAME AS MODENAME,GR_INDNO AS INDENTNO,AW_FST_REMARKS AS REMARK FROM VIB_GROSS JOIN VIB_GROWER ON GR_GROWR = G_CODE JOIN VIB_MODES ON GR_MODE = MD_CODE JOIN VIB_ABNORMAL_WMNT ON GR_TOKEN = AW_DOC_NO   WHERE CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "')";
        //    return oracle.OracleDb.get_Table(q, Constr.constr);
        //}
        #endregion

        #region CentretrucklastTrAndnextTokentime
        public DataTable Firstwmnttruckdat(DateTime dtfrom, DateTime dtTo)
        {
            //string q = " with cte as (SELECT aw_loc_cd as CenterCode,c_name as CenterName,aw_truck as TruckNo,aw_doc_no as TareSlip,aw_date as Truckdate,tr_tare as standardwt,t_tare as actualwt, (tr_tare - t_tare) as Diffintarewt   from ABNORMAL_WMNT join centre on c_code = aw_loc_cd join TRUCKDAT on AW_DOC_NO = T_GETPASS and aw_loc_cd = t_centre join trucks on T_TRUCK = tr_no where  CAST(aw_date AS DATE) BETWEEN ('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "')  and aw_reason = 2  order by aw_loc_cd) select* from cte ORDER BY Diffintarewt";
            string q = @"SELECT AW_TRUCK, T_TRUCK AS TRUCKNO,T_CENTRE AS CENTERCODE,C_NAME AS CENTRENAME,T_TOKEN AS TOKENNO,aw_doc_no, T_TT_DATE_TIME AS TOKENDATETIME, T_GETPASS AS GROSSSLIP, T_GR_DATE_TIME AS GROSSDATETIME, T_GROSS AS GROSSWEIGHT, T_TR_DATE_TIME AS TAREDATETIME,T_TARE AS TAREWEIGHT " +
                       "FROM VIB_TRUCKDAT " +
                       "JOIN VIB_CENTRE ON C_CODE = T_CENTRE " +
                       "JOIN VIB_ABNORMAL_WMNT ON aw_doc_no = T_TOKEN AND T_TRUCK=AW_TRUCK   " +
                       "WHERE T_TARE>0 and CAST(T_DATE AS DATE)  BETWEEN  '" + dtfrom.ToString("dd-MMM-yyyy") + "' and '" + dtTo.ToString("dd-MMM-yyyy") + "'" +
                       "ORDER BY T_TR_DATE_TIME ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }      
        public DataTable Secondwmnttruckdatwise(string truckno, string T_getpass)
        {
            //string q = " with cte as (SELECT aw_loc_cd as CenterCode,c_name as CenterName,aw_truck as TruckNo,aw_doc_no as TareSlip,aw_date as Truckdate,tr_tare as standardwt,t_tare as actualwt, (tr_tare - t_tare) as Diffintarewt   from ABNORMAL_WMNT join centre on c_code = aw_loc_cd join TRUCKDAT on AW_DOC_NO = T_GETPASS and aw_loc_cd = t_centre join trucks on T_TRUCK = tr_no where  CAST(aw_date AS DATE) BETWEEN ('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "')  and aw_reason = 2  order by aw_loc_cd) select* from cte ORDER BY Diffintarewt";
            string q = @"SELECT * FROM (SELECT TOP 1 T_TRUCK AS TRUCKNO,T_CENTRE AS CENTRECODE,C_NAME AS CENTRENAME,T_TOKEN AS TOKENNO,
        T_TT_DATE_TIME AS TOKENDATETIME,T_GETPASS AS GROSSSLIP,T_GR_DATE_TIME AS GROSSDATETIME,T_GROSS AS GROSSWEIGHT,T_TR_DATE_TIME AS TAREDATETIME,
        T_TARE AS TAREWEIGHT
        FROM VIB_TRUCKDAT 
        JOIN VIB_CENTRE ON C_CODE = T_CENTRE 
        WHERE T_TRUCK='"+ truckno + "'AND T_TT_DATE_TIME > (SELECT T_TR_DATE_TIME FROM VIB_TRUCKDAT WHERE T_GETPASS= '"+T_getpass+"') ORDER BY T_TT_DATE_TIME) X";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable Tokenwisesecondwmnt(string truckno, string T_getpass)
        {
            string q = @"SELECT* FROM(SELECT TOP 1 TT_TRUCK AS TRUCKNO, TT_CNT AS CENTRECODE, C_NAME AS CENTRENAME, TT_NO AS TOKENNO, TT_DATE_TIME AS TOKENDATETIME  " +
                       "FROM VIB_T_TOKEN " +
                       "JOIN VIB_CENTRE ON C_CODE = TT_CNT " +
                       "WHERE TT_TRUCK = '" + truckno + "' AND TT_DATE_TIME>(SELECT T_TR_DATE_TIME FROM VIB_TRUCKDAT WHERE T_GETPASS='" + T_getpass + "') order by TT_DATE_TIME)X";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region HourlyCaneArrivalinNos
        public DataTable HourlyArrivaldatapurchase(DateTime dtTo)
        {
            string q = @"Select HH,SUM(CART)CART,SUM(TROLLY)TROLLY from (
                         select cast(Format(m_t_date_time, 'HH') as int)HH,
                         (CASE WHEN MD_GROUP = 1 THEN 1 ELSE 0 END)CART,
                         (CASE WHEN MD_GROUP<> 1 THEN 1 ELSE 0 END)TROLLY
                         from vib_mill_pur
                         JOIN VIB_MODES ON MD_CODE = M_MODE" +
                         @" WHERE M_CENTRE = 100 and CAST(m_tok_dt AS DATE) = '" + dtTo.ToString("dd-MMM-yyyy") + "'" + @"
                         UNION ALL
                         select cast(Format(GR_T_DATE_TIME, 'HH') as int)HH,
                         (CASE WHEN MD_GROUP = 1 THEN 1 ELSE 0 END)CART,
                         (CASE WHEN MD_GROUP<> 1 THEN 1 ELSE 0 END)TROLLY
                         from vib_GROSS
                         JOIN VIB_MODES ON MD_CODE = GR_MODE
                         WHERE CAST(GR_T_DT AS DATE) = '" + dtTo.ToString("dd-MMM-yyyy") + "'" + @"
                         UNION ALL
                         select cast(Format(TK_DATE_TIME, 'HH') as int)HH,
                         (CASE WHEN MD_GROUP = 1 THEN 1 ELSE 0 END)CART,
                         (CASE WHEN MD_GROUP<> 1 THEN 1 ELSE 0 END)TROLLY
                         from vib_TOKEN
                         JOIN VIB_MODES ON MD_CODE = TK_MODE
                         WHERE CAST(tk_date AS DATE) ='" + dtTo.ToString("dd-MMM-yyyy") + "'" + @"
                         )x
                         GROUP BY HH
                         ORDER BY HH";
            return oracle.OracleDb.get_Table(q, Constr.constr);

        }
        public DataTable HourlyArrivaldataRecipt(DateTime dtTo)
        {
            string q = @"Select HH,SUM(T_TRUCK)T_TRUCK FROM
                        (
                        select cast(Format(T_TT_DATE_TIME,'HH') as int)HH,1 T_TRUCK 
                        from vib_truckdat 
                        where CAST(T_A_MILLDT AS DATE) = '" + dtTo.ToString("dd-MMM-yyyy") + "'" + @" 
                        UNION ALL
                        select cast(Format(TT_DATE_TIME,'HH') as int)HH,1 TT_TRUCK 
                        from vib_T_TOKEN
                        where CAST(TT_DATE AS DATE) ='" + dtTo.ToString("dd-MMM-yyyy") + "'" + @"  
                        )x
                        GROUP BY HH
                        ORDER BY HH";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region HourlyUnloadedVechicles
        public DataTable HourlyUnloadVechiclesdatapurchase(DateTime dtTo)
        {
            string q = @"Select HH,SUM(CART)CART,SUM(TROLLY)TROLLY from (
                           select cast(Format(M_TR_DATE_TIME, 'HH') as int)HH,
                           (CASE WHEN MD_GROUP = 1 THEN 1 ELSE 0 END)CART,
                           (CASE WHEN MD_GROUP<> 1 THEN 1 ELSE 0 END)TROLLY
                           from vib_mill_pur
                           JOIN VIB_MODES ON MD_CODE = M_MODE 
                           WHERE M_CENTRE = 100 and CAST(M_TARE_DT AS DATE) ='" + dtTo.ToString("dd-MMM-yyyy") + "'" + @"
                           )x
                           GROUP BY HH
                           ORDER BY HH";
            return oracle.OracleDb.get_Table(q, Constr.constr);

        }
        public DataTable HourlyUnloadVechiclesdataRecipt(DateTime dtTo)
        {
            string q = @"Select HH,SUM(T_TRUCK)T_TRUCK FROM
                        (
                        select cast(Format(T_TR_DATE_TIME,'HH') as int)HH,1 T_TRUCK 
                        from vib_truckdat 
                        where  T_Tare>0 and T_DATE  ='" + dtTo.ToString("dd-MMM-yyyy") + "'" + @"
                        )x
                        GROUP BY HH
                        ORDER BY HH";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region GiraGanna
        public DataRow GiraGannadetailRecipt(string ChallanNo)
        {
            string q = @"SELECT C_NAME,T_CENTRE,T_TRUCK,T_GROSS,T_TARE 
                      FROM VIB_TRUCKDAT
                      JOIN VIB_CENTRE ON C_CODE = T_CENTRE
                      WHERE T_CHALLAN = '" + ChallanNo + "'";
            return oracle.OracleDb.get_DataRow(q, Constr.constr);

        }
        public String GiraGannaLogchecking(string ChallanNo)
        {
            string q = @"select Count(*) from gira_ganna where GI_CHLNO = '" + ChallanNo + "'";
            return oracle.OracleDb.get_String(q, Constr.constr);

        }
        public int updategrossGiraGannaRecipt(string ChallanNo, string GrossWt)
        {
            string sql = "";
            sql = "UPDATE VIB_TRUCKDAT SET T_GROSS='" + GrossWt + "' , T_GROSS_ORG='" + GrossWt + "' WHERE T_CHALLAN = '" + ChallanNo + "'";
            return oracle.OracleDb.ExecuteNonQuery(sql, Constr.constr);

        }
        public int InsertgrossintoGiraGanna(string ChallanNo, string Appno, string GrossWt, string AddWt, string FinalWt, string ApprBY)
        {
            string sql = "";
            sql = "INSERT INTO GIRA_GANNA (GI_APPNO,GI_CHLNO,GI_CHLQTY,GI_QTYADD,GI_FCHLQTY,GI_OPER,GI_APPBY,GI_SYNC,GI_DATE,GI_INSDTTM) values('" + Appno + "','" + ChallanNo + "','" + GrossWt + "','" + AddWt + "','" + FinalWt + "','" + Constr.currentuser + "','" + ApprBY + "','1',CAST(getdate() AS DATE),getdate())";
            return oracle.OracleDb.ExecuteNonQuery(sql, Constr.constr);

        }
        #endregion

        #region CentrePendingReport
        public DataTable PendingReportCentrewise(string CentreFrom, string CentreTo, DateTime dtfrom, DateTime dtTo)
        {
            string q = @"select cch_centre,c_name,cch_challan_no,CCH_TRUCK_NO,CL_CODE,CL_NAME,Format(CCH_DEP_DATETIME,'dd-MM-yyyy HH:mm')CCH_CNT_DEP_DT
                        from VIB_CNT_CHALLAN_HHT
                        left outer join vib_centre on cch_centre=c_code
                        left outer join VIB_CENTRE_CLERK on cl_code = CCH_CLERK
                        where not exists(Select 1 from  Vib_truckdat where t_challan=cch_challan_no)
                        and not exists(Select 1 from  Vib_T_token where tt_chln=cch_challan_no)
                        AND cch_centre BETWEEN '" + CentreFrom + "' AND '" + CentreTo + "' AND CAST(CCH_DEP_DATETIME AS DATE) BETWEEN ('" + dtfrom.ToString("dd-MMM-yyyy") + "')and('" + dtTo.ToString("dd-MMM-yyyy") + "') " + @"
                        ORDER BY CCH_DEP_DATETIME,cch_centre,cch_challan_no ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region DiffingrosstareMintimeinminutesinRecipt
        public DataTable ReciptwiseGrossTareMinTimedetails(DateTime dtfrom, DateTime dtTo, string Time)
        {
            string q = @"SELECT T_TRUCK,T_CENTRE,C_NAME,T_CHALLAN,T_GETPASS,T_GR_DATE_TIME,T_GROSS,T_TR_DATE_TIME,T_TARE,AW_FST_REMARKS FROM VIB_TRUCKDAT
                        JOIN VIB_CENTRE ON T_CENTRE=C_CODE
                        JOIN VIB_ABNORMAL_WMNT ON T_GETPASS=AW_DOC_NO
                        WHERE AW_REASON=6 and (DATEDIFF(MINUTE,T_TR_DATE_TIME , T_GR_DATE_TIME))<'" + Time + "'  and CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "')" + @"
                        Order By AW_date ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region DiffingrosstareMorethantimeinHoursinRecipt
        public DataTable ReciptwiseGrossTareMaxTimedetails(DateTime dtfrom, DateTime dtTo, string Time)
        {
            string q = @"SELECT T_TRUCK,T_CENTRE,C_NAME,T_CHALLAN,T_GETPASS,T_GR_DATE_TIME,T_GROSS,T_TR_DATE_TIME,T_TARE,AW_FST_REMARKS FROM VIB_TRUCKDAT
                         JOIN VIB_CENTRE ON T_CENTRE=C_CODE
                         JOIN VIB_ABNORMAL_WMNT ON T_GETPASS=AW_DOC_NO
                         WHERE AW_REASON=7 and (DATEDIFF(MINUTE,T_TR_DATE_TIME , T_GR_DATE_TIME))>'" + Time + "'and CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "')" + @"
                         Order By AW_date ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region DiffingrosstokenMintimeinminutesReciptCase
        public DataTable ReciptwiseGrossTokenMinTimedetails(DateTime dtfrom, DateTime dtTo, string Time)
        {
            string q = @"SELECT T_TRUCK,T_CENTRE,C_NAME,T_CHALLAN,T_TOKEN,T_TT_DATE_TIME,T_GETPASS,T_GR_DATE_TIME,T_GROSS,AW_FST_REMARKS 
                         FROM VIB_TRUCKDAT
                         JOIN VIB_CENTRE ON T_CENTRE=C_CODE
                         JOIN VIB_ABNORMAL_WMNT ON T_GETPASS=AW_DOC_NO
                         WHERE AW_REASON=11 AND (DATEDIFF(MINUTE,T_GR_DATE_TIME , T_TT_DATE_TIME))<'" + Time + "' and CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "')" + @"
                         Order By AW_date ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region DiffingrosstokenMorethaninReciptCase
        public DataTable ReciptwiseGrossTokenMaxTimedetails(DateTime dtfrom, DateTime dtTo, string Time)
        {
            string q = @"SELECT T_TRUCK,T_CENTRE,C_NAME,T_CHALLAN,T_TOKEN,T_TT_DATE_TIME,T_GETPASS,T_GR_DATE_TIME,T_GROSS,AW_FST_REMARKS 
                         FROM VIB_TRUCKDAT
                         JOIN VIB_CENTRE ON T_CENTRE=C_CODE
                         JOIN VIB_ABNORMAL_WMNT ON T_token=AW_DOC_NO
                         WHERE AW_REASON=10 AND (DATEDIFF(MINUTE , T_GR_DATE_TIME , T_TT_DATE_TIME)) >'" + Time + "' and CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "')" + @"
                         Order By AW_date ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region ActualGrossWtisMorethanMaxGrossWtinRecipt
        public DataTable ReciptwiseActualGrossWtisMaxDifneGrosswt(DateTime dtfrom, DateTime dtTo)
        {
            string q = @"SELECT T_TRUCK,T_CENTRE,C_NAME,T_CHALLAN,T_GETPASS,T_GR_DATE_TIME,T_GROSS,AW_FST_REMARKS FROM VIB_TRUCKDAT
                        JOIN VIB_CENTRE ON T_CENTRE=C_CODE
                        JOIN VIB_ABNORMAL_WMNT ON T_TOKEN=AW_DOC_NO
                        WHERE AW_REASON=16 and  CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "')" + @"
                        Order By AW_date ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region ActualGrossWtislessthanMinGrossWtinRecipt
        public DataTable ReciptwiseActualGrossWtLessThanDifneGrosswt(DateTime dtfrom, DateTime dtTo)
        {
            string q = @"SELECT T_TRUCK,T_CENTRE,C_NAME,T_CHALLAN,T_GETPASS,T_GR_DATE_TIME,T_GROSS,AW_FST_REMARKS FROM VIB_TRUCKDAT
                        JOIN VIB_CENTRE ON T_CENTRE=C_CODE
                        JOIN VIB_ABNORMAL_WMNT ON T_TOKEN=AW_DOC_NO
                        WHERE AW_REASON=17 and  CAST(AW_DATE AS DATE) BETWEEN('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "')" + @"
                        Order By AW_date ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region VarietyChangedform
        public DataTable VarietyChangedReport(DateTime dtfrom, DateTime dtTo)
        {
            string q = @"SELECT M_VILL,M_GROW,G_NAME,C_CODE, C_NAME,M_NUMBER,M_IND_NO,M_VAR,M_DATE,COUNT(*) AS COUNT,sum(M_GROSS-M_TARE-M_JOONA)as qty, 
                         Case WHEN LEFT(IS_CATEG,1)='0' THEN 'Burnt' WHEN LEFT(IS_CATEG,1)='1' THEN 'Early' WHEN LEFT(IS_CATEG,1)='2' THEN 'GENERAL' WHEN LEFT(IS_CATEG,1)='3' THEN 'REJECT' ELSE '' END AS ISCATEG,
                         Case WHEN LEFT(M_CATEG,1)='0' THEN 'Burnt' WHEN LEFT(M_CATEG,1)='1' THEN 'Early' WHEN LEFT(M_CATEG,1)='2' THEN 'GENERAL' WHEN LEFT(M_CATEG,1)='3' THEN 'REJECT' ELSE '' END AS MCATEG
                         ,LEFT(IS_CATEG,1)as Iscat,LEFT(M_CATEG,1)as Mcat FROM VIB_MILL_PUR 
                         JOIN VIB_ISSUED ON m_ind_no = is_no 
                         JOIN VIB_CENTRE ON M_IND_CN=C_CODE 
                         JOIN VIB_GROWER ON M_VILL=G_VILL AND M_GROW=G_CODE  
                         WHERE LEFT(IS_CATEG,1) !=0 and LEFT(M_CATEG,1)!=0 and CAST(M_DATE AS DATE)  BETWEEN ('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') " + @"
                         GROUP BY M_VILL,M_GROW,G_NAME,C_NAME,C_CODE,M_NUMBER,M_IND_NO,M_VAR,M_DATE,IS_CATEG,M_CATEG 
                         ORDER BY M_DATE";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region Morethanoneweighmentforparticulargrowerinaday
        public DataTable FirstWeightmentbygrower(DateTime dtfrom, DateTime dtTo, int Type)
        {
            string Condition = "";
            if (Type == 0)
            {
                Condition = " and M_centre=100 ";
            }
            else if (Type == 1)
            {
                Condition = " and M_centre<>100 ";
            }

            string q = @"SELECT M_VILL,V_NAME,M_GROW,G_NAME,G_FATHER,M_DATE,M_NUMBER,M_IND_NO,M_TOK_NO,M_TOK_TM,M_TOK_OPR,M_GROSS,M_GROS_TM,M_GROS_OPR,M_TARE,M_TARE_TM,M_TARE_OPR,(M_GROSS-M_TARE)AS NETWEIGHT
                        FROM VIB_MILL_PUR m1   
                        JOIN VIB_VILLAGE ON M_VILL=V_CODE
                        JOIN VIB_GROWER ON  M_VILL=G_VILL AND M_GROW=G_CODE
                        WHERE CAST(M_DATE AS DATE) BETWEEN ('" + dtfrom.ToString("dd-MMM-yyyy") + "')and ('" + dtTo.ToString("dd-MMM-yyyy") + "') " + @"
                        AND (SELECT Count(*) from VIB_MILL_PUR m2 where m1.m_vill=m2.m_vill and m1.m_grow=m2.m_grow and CAST(m1.M_DATE AS DATE)=CAST(m2.M_DATE AS DATE))>1 " + Condition + @"
                        ORDER BY M_DATE, M_VILL, M_GROW";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion

        #region CentrePurchaseSummary
        public DataTable CentrePurchaseSummary(string CentFrom, string CentTo, DateTime dtfrom, DateTime dtTo, int type)
        {
            string Condition = "";
            if (type == 0)
            {
                Condition = " AND M_SOC < '50' ";
            }
            else if (type == 1)
            {
                Condition = " AND M_SOC > '50' ";
            }
            string q = @"SELECT C_NAME,M_CENTRE,SO_NAME,M_SOC,M_IND_CN,
                         SUM(CASE WHEN LEFT(M_CATEG,1) = 1 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)EARLY, 
                         SUM(CASE WHEN LEFT(M_CATEG,1) = 2 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)GENRAL,
                         SUM(CASE WHEN LEFT(M_CATEG,1) = 3 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)REJECTED,
                         SUM(CASE WHEN M_CATEG = 0 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)BURNT,
                         SUM(M_GROSS-M_TARE-M_JOONA)AS TOTAL,
                         SUM(M_AMOUNT)AS TOTALAMOUNT 
                         FROM VIB_MILL_PUR
                         JOIN VIB_CENTRE ON C_CODE=M_CENTRE
                         JOIN VIB_SOCIETY ON SO_CODE=M_SOC
                         WHERE CAST(M_DATE AS DATE) BETWEEN ('" + dtfrom.ToString("dd-MMM-yyyy") + "') AND ('" + dtTo.ToString("dd-MMM-yyyy") + "') AND M_CENTRE BETWEEN '" + CentFrom + "' AND '" + CentTo + "' " + Condition + " " + @"
                         GROUP BY C_NAME,M_CENTRE,SO_NAME,M_SOC,M_IND_CN
                         ORDER BY SO_NAME,C_NAME";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        //Condition = " M_SOC > '50' ";
        #endregion

        #region CrushingReport
        public DataTable CrushingmodedeatispurchaseUpToday(DateTime dtfrom)
        {
            string q = @"SELECT 
                         SUM(CASE WHEN (M_MODE) = 1 THEN 1 ELSE 0 END)CARTCount ,
                         SUM(CASE WHEN (M_MODE) = 1 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)CART ,
                         CAST(AVG(CASE WHEN (M_MODE) = 1 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)AS NUMERIC(9,0))AVGCART, 
                         SUM(CASE WHEN (M_MODE) = 2 THEN 2 ELSE 0 END)TROLLYCount ,
                         SUM(CASE WHEN (M_MODE) = 2 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)TROLLY,
                         CAST(AVG(CASE WHEN (M_MODE) = 2 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)AS NUMERIC(9,0))AVGTROLLY, 
                         SUM(CASE WHEN (M_MODE) = 4 THEN 4 ELSE 0 END)TROLLY40Count ,
                         SUM(CASE WHEN (M_MODE) = 4 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)TROLLY40,
                         CAST(AVG(CASE WHEN (M_MODE) = 4 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)AS NUMERIC(9,0))AVGTROLLY40
                         FROM VIB_MILL_PUR
                         WHERE M_SOC < '50' AND CAST(M_TARE_DT AS DATE) ='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @"
                         ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CrushingmodedeatispurchaseUpTodate(DateTime dtfrom)
        {
            string q = @"SELECT 
                         SUM(CASE WHEN (M_MODE) = 1 THEN 1 ELSE 0 END)CARTCount ,
                         SUM(CASE WHEN (M_MODE) = 1 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)CART ,
                         CAST(AVG(CASE WHEN (M_MODE) = 1 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)AS NUMERIC(9,0))AVGCART, 
                         SUM(CASE WHEN (M_MODE) = 2 THEN 2 ELSE 0 END)TROLLYCount ,
                         SUM(CASE WHEN (M_MODE) = 2 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)TROLLY,
                         CAST(AVG(CASE WHEN (M_MODE) = 2 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)AS NUMERIC(9,0))AVGTROLLY, 
                         SUM(CASE WHEN (M_MODE) = 4 THEN 4 ELSE 0 END)TROLLY40Count ,
                         SUM(CASE WHEN (M_MODE) = 4 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)TROLLY40,
                         CAST(AVG(CASE WHEN (M_MODE) = 4 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)AS NUMERIC(9,0))AVGTROLLY40
                         FROM VIB_MILL_PUR
                         WHERE M_SOC < '50' AND CAST(M_TARE_DT AS DATE) <='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @"
                         ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CrushingmodedeatispurchaseBiharToday(DateTime dtfrom)
        {
            string q = @"SELECT 
                         SUM(CASE WHEN (M_MODE) = 1 THEN 1 ELSE 0 END)CARTCount ,
                         SUM(CASE WHEN (M_MODE) = 1 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)CART ,
                         CAST(AVG(CASE WHEN (M_MODE) = 1 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)AS NUMERIC(9,0))AVGCART, 
                         SUM(CASE WHEN (M_MODE) = 2 THEN 2 ELSE 0 END)TROLLYCount ,
                         SUM(CASE WHEN (M_MODE) = 2 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)TROLLY,
                         CAST(AVG(CASE WHEN (M_MODE) = 2 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)AS NUMERIC(9,0))AVGTROLLY, 
                         SUM(CASE WHEN (M_MODE) = 4 THEN 4 ELSE 0 END)TROLLY40Count ,
                         SUM(CASE WHEN (M_MODE) = 4 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)TROLLY40,
                         CAST(AVG(CASE WHEN (M_MODE) = 4 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)AS NUMERIC(9,0))AVGTROLLY40
                         FROM VIB_MILL_PUR
                         WHERE M_SOC > '50' AND CAST(M_TARE_DT AS DATE) ='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @"
                         ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CrushingmodedeatispurchaseBiharTodate(DateTime dtfrom)
        {
            string q = @"SELECT 
                         SUM(CASE WHEN (M_MODE) = 1 THEN 1 ELSE 0 END)CARTCount ,
                         SUM(CASE WHEN (M_MODE) = 1 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)CART ,
                         CAST(AVG(CASE WHEN (M_MODE) = 1 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)AS NUMERIC(9,0))AVGCART, 
                         SUM(CASE WHEN (M_MODE) = 2 THEN 2 ELSE 0 END)TROLLYCount ,
                         SUM(CASE WHEN (M_MODE) = 2 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)TROLLY,
                         CAST(AVG(CASE WHEN (M_MODE) = 2 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)AS NUMERIC(9,0))AVGTROLLY, 
                         SUM(CASE WHEN (M_MODE) = 4 THEN 4 ELSE 0 END)TROLLY40Count ,
                         SUM(CASE WHEN (M_MODE) = 4 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)TROLLY40,
                         CAST(AVG(CASE WHEN (M_MODE) = 4 THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)AS NUMERIC(9,0))AVGTROLLY40
                         FROM VIB_MILL_PUR
                         WHERE M_SOC > '50' AND CAST(M_TARE_DT AS DATE) <='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @"
                         ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CrushingmodedeatisRecipttoday(DateTime dtfrom)
        {
            string q = @"SELECT  SUM(CASE WHEN (T_MODE) = 6 THEN 6 ELSE 0 END)TRUCK10WCount ,
                         SUM(CASE WHEN (T_MODE) = 6 THEN (T_GROSS-T_TARE-T_JOONA) ELSE 0 END)TRUCK10W ,
                         CAST(AVG(CASE WHEN (T_MODE) = 6 THEN (T_GROSS-T_TARE-T_JOONA) ELSE 0 END)AS NUMERIC(9,0))AVGTRUCK10W,
                         SUM(CASE WHEN (T_MODE) = 7 THEN 7 ELSE 0 END)TROLLACount,
                         SUM(CASE WHEN (T_MODE) = 7 THEN (T_GROSS-T_TARE-T_JOONA) ELSE 0 END)TROLLA,
                         CAST(AVG(CASE WHEN (T_MODE) = 7 THEN (T_GROSS-T_TARE-T_JOONA) ELSE 0 END)AS NUMERIC(9,0))AVGTROLLA
                         FROM VIB_TRUCKDAT
                         WHERE  CAST(T_DATE AS DATE) ='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @"
                         ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CrushingmodedeatisRecipttodate(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN (T_MODE) = 6 THEN 6 ELSE 0 END)TRUCK10WCount ,
                         SUM(CASE WHEN (T_MODE) = 6 THEN (T_GROSS-T_TARE-T_JOONA) ELSE 0 END)TRUCK10W ,
                         CAST(AVG(CASE WHEN (T_MODE) = 6 THEN (T_GROSS-T_TARE-T_JOONA) ELSE 0 END)AS NUMERIC(9,0))AVGTRUCK10W,
                         SUM(CASE WHEN (T_MODE) = 7 THEN 7 ELSE 0 END)TROLLACount,
                         SUM(CASE WHEN (T_MODE) = 7 THEN (T_GROSS-T_TARE-T_JOONA) ELSE 0 END)TROLLA,
                         CAST(AVG(CASE WHEN (T_MODE) = 7 THEN (T_GROSS-T_TARE-T_JOONA) ELSE 0 END)AS NUMERIC(9,0))AVGTROLLA
                         FROM VIB_TRUCKDAT
                         WHERE  CAST(T_DATE AS DATE) <='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @"
                         ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable SumofPurchase(DateTime dtfrom)
        {
            string q = "SELECT (SELECT SUM(CASE WHEN(M_MODE) IN('1', '2', '4') THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) FROM VIB_MILL_PUR  WHERE CAST(M_TARE_DT AS DATE) = '" + dtfrom.ToString("dd-MMM-yyyy") + "')TODAY, " +
                       "(SELECT SUM(CASE WHEN(M_MODE) IN('1', '2', '4') THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) FROM VIB_MILL_PUR  WHERE CAST(M_TARE_DT AS DATE) <= '" + dtfrom.ToString("dd-MMM-yyyy") + "')TODATE ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable SumofCentre(DateTime dtfrom)
        {
            string q = "SELECT (SELECT SUM(CASE WHEN (T_MODE) IN('6','7') THEN (T_GROSS-T_TARE-T_JOONA) ELSE 0 END)TRUCK10W FROM VIB_TRUCKDAT WHERE  CAST(T_DATE AS DATE)='" + dtfrom.ToString("dd-MMM-yyyy") + "')TODAY,  " +
                       "(SELECT SUM(CASE WHEN (T_MODE)IN('6','7') THEN (T_GROSS-T_TARE-T_JOONA) ELSE 0 END)TRUCK10W FROM VIB_TRUCKDAT WHERE  CAST(T_DATE AS DATE)<= '" + dtfrom.ToString("dd-MMM-yyyy") + "')TODATE ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable UPTODAYWT(DateTime dtfrom)
        {
            string q = "SELECT(SELECT SUM(CASE WHEN M_MODE IN('1', '2', '4') THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) FROM VIB_MILL_PUR WHERE M_SOC < 50 AND CAST(M_DATE AS DATE) = '" + dtfrom.ToString("dd-MMM-yyyy") + "') + " +
                "(SELECT SUM(CASE WHEN T_MODE IN('6', '7') THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END) FROM VIB_TRUCKDAT JOIN VIB_CENTRE ON C_CODE = T_CENTRE WHERE C_SOC_CD<50 AND CAST(T_DATE AS DATE) = '" + dtfrom.ToString("dd-MMM-yyyy") + "') AS D1 " +
                " ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable UPTODAYWTR(DateTime dtfrom)
        {
            string q = "SELECT(SELECT SUM(CASE WHEN M_MODE IN('1', '2', '4') THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) FROM VIB_MILL_PUR WHERE M_SOC < 3   AND CAST(M_DATE AS DATE) = '" + dtfrom.ToString("dd-MMM-yyyy") + "') + " +
                "(SELECT SUM(CASE WHEN T_MODE IN('6', '7') THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END) FROM VIB_TRUCKDAT JOIN VIB_CENTRE ON C_CODE = T_CENTRE WHERE C_SOC_CD<3  AND CAST(T_DATE AS DATE) = '" + dtfrom.ToString("dd-MMM-yyyy") + "') AS D2 " +
                " ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable UPTODAYWTA(DateTime dtfrom)
        {
            string q = "SELECT (SELECT SUM(CASE WHEN M_MODE IN('1', '2', '4') THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) FROM VIB_MILL_PUR WHERE M_SOC >= 3 and M_SOC < 50 AND CAST(M_DATE AS DATE) = '" + dtfrom.ToString("dd-MMM-yyyy") + "') + " +
                "(SELECT SUM(CASE WHEN T_MODE IN('6', '7') THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END) FROM VIB_TRUCKDAT JOIN VIB_CENTRE ON C_CODE = T_CENTRE WHERE C_SOC_CD >= 3  AND C_SOC_CD<50 AND CAST(T_DATE AS DATE) = '" + dtfrom.ToString("dd-MMM-yyyy") + "') AS D3 " +
                "";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable UPTODATEWT(DateTime dtfrom)
        {
            string q = "SELECT(SELECT SUM(CASE WHEN M_MODE IN('1', '2', '4') THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) FROM VIB_MILL_PUR WHERE M_SOC < 50 AND CAST(M_DATE AS DATE) <= '" + dtfrom.ToString("dd-MMM-yyyy") + "') + " +
                "(SELECT SUM(CASE WHEN T_MODE IN('6', '7') THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END) FROM VIB_TRUCKDAT JOIN VIB_CENTRE ON C_CODE = T_CENTRE WHERE C_SOC_CD<50 AND CAST(T_DATE AS DATE) <= '" + dtfrom.ToString("dd-MMM-yyyy") + "') AS D4 " +
                " ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable UPTODATEWTR(DateTime dtfrom)
        {
            string q = "SELECT(SELECT SUM(CASE WHEN M_MODE IN('1', '2', '4') THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) FROM VIB_MILL_PUR WHERE M_SOC < 3   AND CAST(M_DATE AS DATE) <= '" + dtfrom.ToString("dd-MMM-yyyy") + "') + " +
                "(SELECT SUM(CASE WHEN T_MODE IN('6', '7') THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END) FROM VIB_TRUCKDAT JOIN VIB_CENTRE ON C_CODE = T_CENTRE WHERE C_SOC_CD<3  AND CAST(T_DATE AS DATE) <= '" + dtfrom.ToString("dd-MMM-yyyy") + "') AS D5 " +
                " ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable UPTODATEWTA(DateTime dtfrom)
        {
            string q = "SELECT (SELECT SUM(CASE WHEN M_MODE IN('1', '2', '4') THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) FROM VIB_MILL_PUR WHERE M_SOC >= 3 and M_SOC < 50 AND CAST(M_DATE AS DATE) <= '" + dtfrom.ToString("dd-MMM-yyyy") + "') + " +
                "(SELECT SUM(CASE WHEN T_MODE IN('6', '7') THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END) FROM VIB_TRUCKDAT JOIN VIB_CENTRE ON C_CODE = T_CENTRE WHERE C_SOC_CD >= 3  AND C_SOC_CD<50 AND CAST(T_DATE AS DATE) <= '" + dtfrom.ToString("dd-MMM-yyyy") + "') AS D6 " +
                "";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable BIHARTODAYWT(DateTime dtfrom)
        {
            string q = "SELECT SUM (CASE WHEN M_MODE IN ('1','2','4') THEN (M_GROSS-M_TARE-M_JOONA) ELSE 0 END)BIHARTODAYTOTAL FROM VIB_MILL_PUR WHERE M_SOC > 50 AND CAST(M_DATE AS DATE) ='" + dtfrom.ToString("dd-MMM-yyyy") + "' ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable BIHARTODATEWT(DateTime dtfrom)
        {
            string q = "SELECT SUM(CASE WHEN M_MODE IN ('1','2','4') THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)BIHARTODATETOTAL FROM VIB_MILL_PUR WHERE M_SOC > 50 AND CAST(M_DATE AS DATE) <= '" + dtfrom.ToString("dd-MMM-yyyy") + "'";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable PURCHASEMILLPURO(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN M_SOC = 1 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)PRATAPPUR,
                          SUM(CASE WHEN M_SOC = 2 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)BHATPARRANI,
                          SUM(CASE WHEN M_SOC = 4 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)BAITALPUR,
                          SUM(CASE WHEN M_SOC = 5 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)DEORIA,
                          SUM(CASE WHEN M_SOC = 7 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)LARROAD,
                          SUM(CASE WHEN M_SOC = 8 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)BARAHAJ,
                          SUM(CASE WHEN M_SOC = 9 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)BHATANI,
                          SUM(CASE WHEN M_SOC = 10 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)SALEMPUR,
                          SUM(CASE WHEN M_SOC = 11 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)NONKHARKHUKHUNDU,
                          SUM(CASE WHEN M_SOC = 12 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) SATRAON,
                          SUM(CASE WHEN M_SOC = 15 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) RASARA,
                          SUM(CASE WHEN M_SOC = 16 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) GHOSHI,
                          SUM(CASE WHEN M_SOC = 20 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) DHURIAPAR,
                          SUM(CASE WHEN M_SOC = 51 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) ZDCMAIRWA,
                          SUM(CASE WHEN M_SOC = 52 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)ZDCNEWSIWAN,
                          SUM(CASE WHEN M_SOC = 53 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)ZDCHATHUWA,
                          SUM(CASE WHEN M_SOC = 54 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)ZDCDHANAHA,
                          SUM(CASE WHEN M_SOC = 55 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)SASAMUSASUGARMILLAREA,
                          SUM(CASE WHEN M_SOC = 56 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)ZDCOUTOF744
                          FROM VIB_MILL_PUR WHERE CAST(M_DATE AS DATE) ='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CENTRETRUCKDATO(DateTime dtfrom)
        {
            string q = @" SELECT SUM(CASE WHEN C_SOC_CD =1 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)PRATAPPUR,
                          SUM(CASE WHEN C_SOC_CD =2 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)BHATPARRANI,
                          SUM(CASE WHEN C_SOC_CD =4 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)BAITALPUR,
                          SUM(CASE WHEN C_SOC_CD =5 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)DEORIA,
                          SUM(CASE WHEN C_SOC_CD =7 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)LARROAD,
                          SUM(CASE WHEN C_SOC_CD =8 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)BARAHAJ,
                          SUM(CASE WHEN C_SOC_CD =9 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)BHATANI,
                          SUM(CASE WHEN C_SOC_CD =10 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)SALEMPUR,
                          SUM(CASE WHEN C_SOC_CD =11 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)NONKHARKHUKHUNDU,
                          SUM(CASE WHEN C_SOC_CD =12 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END) SATRAON,
                          SUM(CASE WHEN C_SOC_CD =15 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END) RASARA,
                          SUM(CASE WHEN C_SOC_CD =16 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END) GHOSHI,
                          SUM(CASE WHEN C_SOC_CD =20 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END) DHURIAPAR,
                          SUM(CASE WHEN C_SOC_CD =51 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END) ZDCMAIRWA,
                          SUM(CASE WHEN C_SOC_CD =52 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)ZDCNEWSIWAN,
                          SUM(CASE WHEN C_SOC_CD =53 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)ZDCHATHUWA,
                          Sum(Case When C_SOC_CD =54 Then(T_GROSS - T_TARE - T_JOONA) Else 0 End)Zdcdhanaha,
                          Sum(Case When C_SOC_CD =55 Then(T_GROSS - T_TARE - T_JOONA) Else 0 End)Sasamusasugarmillarea,
                          Sum(Case When C_SOC_CD =56 Then(T_GROSS - T_TARE - T_JOONA) Else 0 End)Zdcoutof744
                          From VIB_TRUCKDAT JOIN VIB_CENTRE ON C_CODE=T_CENTRE Where CAST(T_Date AS DATE)='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable PURCHASEMILLPURT(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN M_SOC = 1 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)PRATAPPUR,
                          SUM(CASE WHEN M_SOC = 2 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)BHATPARRANI,
                          SUM(CASE WHEN M_SOC = 4 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)BAITALPUR,
                          SUM(CASE WHEN M_SOC = 5 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)DEORIA,
                          SUM(CASE WHEN M_SOC = 7 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)LARROAD,
                          SUM(CASE WHEN M_SOC = 8 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)BARAHAJ,
                          SUM(CASE WHEN M_SOC = 9 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)BHATANI,
                          SUM(CASE WHEN M_SOC = 10 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)SALEMPUR,
                          SUM(CASE WHEN M_SOC = 11 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)NONKHARKHUKHUNDU,
                          SUM(CASE WHEN M_SOC = 12 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) SATRAON,
                          SUM(CASE WHEN M_SOC = 15 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) RASARA,
                          SUM(CASE WHEN M_SOC = 16 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) GHOSHI,
                          SUM(CASE WHEN M_SOC = 20 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) DHURIAPAR,
                          SUM(CASE WHEN M_SOC = 51 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END) ZDCMAIRWA,
                          SUM(CASE WHEN M_SOC = 52 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)ZDCNEWSIWAN,
                          SUM(CASE WHEN M_SOC = 53 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)ZDCHATHUWA,
                          SUM(CASE WHEN M_SOC = 54 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)ZDCDHANAHA,
                          SUM(CASE WHEN M_SOC = 55 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)SASAMUSASUGARMILLAREA,
                          SUM(CASE WHEN M_SOC = 56 THEN(M_GROSS - M_TARE - M_JOONA) ELSE 0 END)ZDCOUTOF744
                          FROM VIB_MILL_PUR WHERE CAST(M_DATE AS DATE) <='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CENTRETRUCKDATT(DateTime dtfrom)
        {
            string q = @" SELECT SUM(CASE WHEN C_SOC_CD =1 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)PRATAPPUR,
                          SUM(CASE WHEN C_SOC_CD =2 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)BHATPARRANI,
                          SUM(CASE WHEN C_SOC_CD =4 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)BAITALPUR,
                          SUM(CASE WHEN C_SOC_CD =5 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)DEORIA,
                          SUM(CASE WHEN C_SOC_CD =7 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)LARROAD,
                          SUM(CASE WHEN C_SOC_CD =8 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)BARAHAJ,
                          SUM(CASE WHEN C_SOC_CD =9 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)BHATANI,
                          SUM(CASE WHEN C_SOC_CD =10 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)SALEMPUR,
                          SUM(CASE WHEN C_SOC_CD =11 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)NONKHARKHUKHUNDU,
                          SUM(CASE WHEN C_SOC_CD =12 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END) SATRAON,
                          SUM(CASE WHEN C_SOC_CD =15 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END) RASARA,
                          SUM(CASE WHEN C_SOC_CD =16 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END) GHOSHI,
                          SUM(CASE WHEN C_SOC_CD =20 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END) DHURIAPAR,
                          SUM(CASE WHEN C_SOC_CD =51 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END) ZDCMAIRWA,
                          SUM(CASE WHEN C_SOC_CD =52 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)ZDCNEWSIWAN,
                          SUM(CASE WHEN C_SOC_CD =53 THEN(T_GROSS - T_TARE - T_JOONA) ELSE 0 END)ZDCHATHUWA,
                          Sum(Case When C_SOC_CD =54 Then(T_GROSS - T_TARE - T_JOONA) Else 0 End)Zdcdhanaha,
                          Sum(Case When C_SOC_CD =55 Then(T_GROSS - T_TARE - T_JOONA) Else 0 End)Sasamusasugarmillarea,
                          Sum(Case When C_SOC_CD =56 Then(T_GROSS - T_TARE - T_JOONA) Else 0 End)Zdcoutof744
                          From VIB_TRUCKDAT JOIN VIB_CENTRE ON C_CODE=T_CENTRE Where CAST(T_Date AS DATE)<='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable PURCHASETODAYVARIETYTOTALUP(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN LEFT(M_CATEG, 1) = 1 THEN(M_GROSS - M_TARE - M_JOONA)ELSE 0 END) AS EARLYUP,
                           SUM(CASE WHEN LEFT(M_CATEG, 1) = 0 THEN(M_GROSS - M_TARE - M_JOONA)ELSE 0 END) AS BURNTUP,
                           SUM(CASE WHEN LEFT(M_CATEG, 1) = 2 THEN(M_GROSS - M_TARE - M_JOONA)ELSE 0 END) AS GENUP,
                           SUM(CASE WHEN LEFT(M_CATEG, 1) = 3 THEN(M_GROSS - M_TARE - M_JOONA)ELSE 0 END) AS REJUP
                           FROM VIB_MILL_PUR WHERE M_SOC<50 AND CAST(M_DATE AS DATE)= '" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CENTREWISETODAYVARIETYTOTALUP(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN LEFT(T_CATEG,1)=1 THEN (T_GROSS-T_TARE-T_JOONA)ELSE 0 END) AS EARLYUP,
                        SUM(CASE WHEN LEFT(T_CATEG,1)=0 THEN (T_GROSS-T_TARE-T_JOONA)ELSE 0 END) AS BURNTUP,
                        SUM(CASE WHEN LEFT(T_CATEG,1)=2 THEN (T_GROSS-T_TARE-T_JOONA)ELSE 0 END) AS GENUP,
                        SUM(CASE WHEN LEFT(T_CATEG,1)=3 THEN (T_GROSS-T_TARE-T_JOONA)ELSE 0 END) AS REJUP
                        FROM VIB_TRUCKDAT JOIN VIB_CENTRE ON T_CENTRE=C_CODE WHERE C_SOC_CD<50 AND CAST(T_DATE AS DATE)='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable PURCHASETODATEVARIETYTOTALUP(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN LEFT(M_CATEG, 1) = 1 THEN(M_GROSS - M_TARE - M_JOONA)ELSE 0 END) AS EARLYUP,
                           SUM(CASE WHEN LEFT(M_CATEG, 1) = 0 THEN(M_GROSS - M_TARE - M_JOONA)ELSE 0 END) AS BURNTUP,
                           SUM(CASE WHEN LEFT(M_CATEG, 1) = 2 THEN(M_GROSS - M_TARE - M_JOONA)ELSE 0 END) AS GENUP,
                           SUM(CASE WHEN LEFT(M_CATEG, 1) = 3 THEN(M_GROSS - M_TARE - M_JOONA)ELSE 0 END) AS REJUP
                           FROM VIB_MILL_PUR WHERE M_SOC<50 AND CAST(M_DATE AS DATE)<= '" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CENTREWISETODATEVARIETYTOTALUP(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN LEFT(T_CATEG,1)=1 THEN (T_GROSS-T_TARE-T_JOONA)ELSE 0 END) AS EARLYUP,
                        SUM(CASE WHEN LEFT(T_CATEG,1)=0 THEN (T_GROSS-T_TARE-T_JOONA)ELSE 0 END) AS BURNTUP,
                        SUM(CASE WHEN LEFT(T_CATEG,1)=2 THEN (T_GROSS-T_TARE-T_JOONA)ELSE 0 END) AS GENUP,
                        SUM(CASE WHEN LEFT(T_CATEG,1)=3 THEN (T_GROSS-T_TARE-T_JOONA)ELSE 0 END) AS REJUP
                        FROM VIB_TRUCKDAT JOIN VIB_CENTRE ON T_CENTRE=C_CODE WHERE C_SOC_CD<50 AND CAST(T_DATE AS DATE)<='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable PURCHASETODAYVARIETYTOTALBI(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN LEFT(M_CATEG, 1) = 1 THEN(M_GROSS - M_TARE - M_JOONA)ELSE 0 END) AS EARLYBI,
                           SUM(CASE WHEN LEFT(M_CATEG, 1) = 0 THEN(M_GROSS - M_TARE - M_JOONA)ELSE 0 END) AS BURNTBI,
                           SUM(CASE WHEN LEFT(M_CATEG, 1) = 2 THEN(M_GROSS - M_TARE - M_JOONA)ELSE 0 END) AS GENBI,
                           SUM(CASE WHEN LEFT(M_CATEG, 1) = 3 THEN(M_GROSS - M_TARE - M_JOONA)ELSE 0 END) AS REJBI
                           FROM VIB_MILL_PUR WHERE M_SOC>50 AND CAST(M_DATE AS DATE)= '" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CENTREWISETODAYVARIETYTOTALBI(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN LEFT(T_CATEG,1)=1 THEN (T_GROSS-T_TARE-T_JOONA)ELSE 0 END) AS EARLYBI,
                        SUM(CASE WHEN LEFT(T_CATEG,1)=0 THEN (T_GROSS-T_TARE-T_JOONA)ELSE 0 END) AS BURNTBI,
                        SUM(CASE WHEN LEFT(T_CATEG,1)=2 THEN (T_GROSS-T_TARE-T_JOONA)ELSE 0 END) AS GENBI,
                        SUM(CASE WHEN LEFT(T_CATEG,1)=3 THEN (T_GROSS-T_TARE-T_JOONA)ELSE 0 END) AS REJBI
                        FROM VIB_TRUCKDAT JOIN VIB_CENTRE ON T_CENTRE=C_CODE WHERE C_SOC_CD>50 AND CAST(T_DATE AS DATE)='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable PURCHASETODATEVARIETYTOTALBI(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN LEFT(M_CATEG, 1) = 1 THEN(M_GROSS - M_TARE - M_JOONA)ELSE 0 END) AS EARLYBI,
                           SUM(CASE WHEN LEFT(M_CATEG, 1) = 0 THEN(M_GROSS - M_TARE - M_JOONA)ELSE 0 END) AS BURNTBI,
                           SUM(CASE WHEN LEFT(M_CATEG, 1) = 2 THEN(M_GROSS - M_TARE - M_JOONA)ELSE 0 END) AS GENBI,
                           SUM(CASE WHEN LEFT(M_CATEG, 1) = 3 THEN(M_GROSS - M_TARE - M_JOONA)ELSE 0 END) AS REJBI
                           FROM VIB_MILL_PUR WHERE M_SOC>50 AND CAST(M_DATE AS DATE)<= '" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CENTREWISETODATEVARIETYTOTALBI(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN LEFT(T_CATEG,1)=1 THEN (T_GROSS-T_TARE-T_JOONA)ELSE 0 END) AS EARLYBI,
                        SUM(CASE WHEN LEFT(T_CATEG,1)=0 THEN (T_GROSS-T_TARE-T_JOONA)ELSE 0 END) AS BURNTBI,
                        SUM(CASE WHEN LEFT(T_CATEG,1)=2 THEN (T_GROSS-T_TARE-T_JOONA)ELSE 0 END) AS GENBI,
                        SUM(CASE WHEN LEFT(T_CATEG,1)=3 THEN (T_GROSS-T_TARE-T_JOONA)ELSE 0 END) AS REJBI
                        FROM VIB_TRUCKDAT JOIN VIB_CENTRE ON T_CENTRE=C_CODE WHERE C_SOC_CD>50 AND CAST(T_DATE AS DATE)<='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CENTREOPRATEDONDATE(DateTime dtfrom)
        {
            string q = @"SELECT COUNT (DISTINCT T_CENTRE) AS OPCENTRE FROM VIB_TRUCKDAT WHERE T_TARE>0 AND CAST(T_DATE AS DATE) ='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CENTREOPRATEDTODATE(DateTime dtfrom)
        {
            string q = @"SELECT COUNT (DISTINCT T_CENTRE)AS OPCENTRE FROM VIB_TRUCKDAT WHERE T_TARE>0 AND CAST(T_DATE AS DATE) <='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CENTRETODATETROLLA(DateTime dtfrom)
        {
            string q = @"SELECT COUNT(T_MODE) AS TROLLA FROM VIB_TRUCKDAT WHERE T_MODE='7' AND CAST(T_DATE AS DATE)<='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CENTREONDATETROLLA(DateTime dtfrom)
        {
            string q = @"SELECT COUNT(T_MODE)AS TROLLA FROM VIB_TRUCKDAT WHERE T_MODE='7' AND CAST(T_DATE AS DATE)='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CENTRETODATETRUCK(DateTime dtfrom)
        {
            string q = @"SELECT COUNT(T_MODE) TRUCK FROM VIB_TRUCKDAT WHERE T_MODE='6'  AND CAST(T_DATE AS DATE)<='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable CENTREONDATETRUCK(DateTime dtfrom)
        {
            string q = @"SELECT COUNT(T_MODE) TRUCK FROM VIB_TRUCKDAT WHERE T_MODE='6'  AND CAST(T_DATE AS DATE)='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable SimilarWtCaseONdate(DateTime dtfrom)
        {
            string q = @"SELECT COUNT(AW_REASON) SimilarWt FROM VIB_ABNORMAL_WMNT WHERE AW_REASON='1' AND CAST(AW_DATE AS DATE) ='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable SimilarWtCaseTOdate(DateTime dtfrom)
        {
            string q = @"SELECT COUNT(AW_REASON) SimilarWt FROM VIB_ABNORMAL_WMNT WHERE AW_REASON='1' AND CAST(AW_DATE AS DATE) <='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @" ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable GetYardbalance()
        {
            return OracleDb.get_Dataset(@"select md_code_grp as tk_mode, count(*) as Nof  from vib_token left join vib_modes on md_code =tk_mode group by md_code_grp order by tk_mode", Constr.constr).Tables[0];

        }
        public DataTable TokenBalancePurchaseUP(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN TK_MODE =1 THEN 1 ELSE 0 END)AS CART ,
                        SUM(CASE WHEN TK_MODE =2 THEN 1 ELSE 0 END)AS TROLLEY40 ,
                        SUM(CASE WHEN TK_MODE =4 THEN 1 ELSE 0 END)AS TROLLEY60,
                        SUM(CASE WHEN TK_MODE =5 THEN 1 ELSE 0 END)AS TRUCK ,
                        SUM(CASE WHEN TK_MODE =6 THEN 1 ELSE 0 END)AS TRUCK10W ,
                        SUM(CASE WHEN TK_MODE =7 THEN 1 ELSE 0 END)AS TROLLA,
                        SUM(CASE WHEN TK_MODE =9 THEN 1 ELSE 0 END)AS TRUCK
                        FROM VIB_TOKEN
                        JOIN VIB_CENTRE ON TK_CN_CD=C_CODE
                        WHERE C_SOC_CD<50 AND CAST(TK_DATE AS DATE)='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @"
                        GROUP BY TK_MODE";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable TokenBalancePurchaseBI(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN TK_MODE =1 THEN 1 ELSE 0 END)AS CART ,
                        SUM(CASE WHEN TK_MODE =2 THEN 1 ELSE 0 END)AS TROLLEY40 ,
                        SUM(CASE WHEN TK_MODE =4 THEN 1 ELSE 0 END)AS TROLLEY60,
                        SUM(CASE WHEN TK_MODE =5 THEN 1 ELSE 0 END)AS TRUCK ,
                        SUM(CASE WHEN TK_MODE =6 THEN 1 ELSE 0 END)AS TRUCK10W ,
                        SUM(CASE WHEN TK_MODE =7 THEN 1 ELSE 0 END)AS TROLLA,
                        SUM(CASE WHEN TK_MODE =9 THEN 1 ELSE 0 END)AS TRUCK
                        FROM VIB_TOKEN
                        JOIN VIB_CENTRE ON TK_CN_CD=C_CODE
                        WHERE C_SOC_CD>50 AND CAST(TK_DATE AS DATE)='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @"
                        GROUP BY TK_MODE";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable TokenBalanceCentreUP(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN TT_MODE =1 THEN 1 ELSE 0 END)AS CART ,
                        SUM(CASE WHEN TT_MODE =2 THEN 1 ELSE 0 END)AS TROLLEY40 ,
                        SUM(CASE WHEN TT_MODE =4 THEN 1 ELSE 0 END)AS TROLLEY60,
                        SUM(CASE WHEN TT_MODE =5 THEN 1 ELSE 0 END)AS TRUCK ,
                        SUM(CASE WHEN TT_MODE =6 THEN 1 ELSE 0 END)AS TRUCK10W ,
                        SUM(CASE WHEN TT_MODE =7 THEN 1 ELSE 0 END)AS TROLLA,
                        SUM(CASE WHEN TT_MODE =9 THEN 1 ELSE 0 END)AS TRUCK
                        FROM VIB_T_TOKEN
                        JOIN VIB_CENTRE ON TT_CNT=C_CODE
                        WHERE C_SOC_CD<50 AND CAST(TT_DATE AS DATE)='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @"
                        GROUP BY TT_MODE";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable TokenBalanceCentreBI(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN TT_MODE =1 THEN 1 ELSE 0 END)AS CART ,
                        SUM(CASE WHEN TT_MODE =2 THEN 1 ELSE 0 END)AS TROLLEY40 ,
                        SUM(CASE WHEN TT_MODE =4 THEN 1 ELSE 0 END)AS TROLLEY60,
                        SUM(CASE WHEN TT_MODE =5 THEN 1 ELSE 0 END)AS TRUCK ,
                        SUM(CASE WHEN TT_MODE =6 THEN 1 ELSE 0 END)AS TRUCK10W ,
                        SUM(CASE WHEN TT_MODE =7 THEN 1 ELSE 0 END)AS TROLLA,
                        SUM(CASE WHEN TT_MODE =9 THEN 1 ELSE 0 END)AS TRUCK
                        FROM VIB_T_TOKEN
                        JOIN VIB_CENTRE ON TT_CNT=C_CODE
                        WHERE C_SOC_CD>50 AND CAST(TT_DATE AS DATE)='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @"
                        GROUP BY TT_MODE";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable WatingdongaPurchaseUP(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN GR_MODE =1 THEN 1 ELSE 0 END)AS CART ,
                        SUM(CASE WHEN GR_MODE =2 THEN 1 ELSE 0 END)AS TROLLEY40 ,
                        SUM(CASE WHEN GR_MODE =4 THEN 1 ELSE 0 END)AS TROLLEY60,
                        SUM(CASE WHEN GR_MODE =5 THEN 1 ELSE 0 END)AS TRUCK ,
                        SUM(CASE WHEN GR_MODE =6 THEN 1 ELSE 0 END)AS TRUCK10W ,
                        SUM(CASE WHEN GR_MODE =7 THEN 1 ELSE 0 END)AS TROLLA,
                        SUM(CASE WHEN GR_MODE =9 THEN 1 ELSE 0 END)AS TRUCK
                        FROM VIB_GROSS
                        JOIN VIB_CENTRE ON GR_CN_CD=C_CODE
                        WHERE C_SOC_CD<50 AND CAST(GR_DATE AS DATE)='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @"
                        GROUP BY GR_MODE";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable WatingdongaPurchaseBI(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN GR_MODE =1 THEN 1 ELSE 0 END)AS CART ,
                        SUM(CASE WHEN GR_MODE =2 THEN 1 ELSE 0 END)AS TROLLEY40 ,
                        SUM(CASE WHEN GR_MODE =4 THEN 1 ELSE 0 END)AS TROLLEY60,
                        SUM(CASE WHEN GR_MODE =5 THEN 1 ELSE 0 END)AS TRUCK ,
                        SUM(CASE WHEN GR_MODE =6 THEN 1 ELSE 0 END)AS TRUCK10W ,
                        SUM(CASE WHEN GR_MODE =7 THEN 1 ELSE 0 END)AS TROLLA,
                        SUM(CASE WHEN GR_MODE =9 THEN 1 ELSE 0 END)AS TRUCK
                        FROM VIB_GROSS
                        JOIN VIB_CENTRE ON GR_CN_CD=C_CODE
                        WHERE C_SOC_CD>50 AND CAST(GR_DATE AS DATE)='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @"
                        GROUP BY GR_MODE";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable WatingdongaCentreUP(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN T_MODE =1 THEN 1 ELSE 0 END)AS CART ,
                        SUM(CASE WHEN T_MODE =2 THEN 1 ELSE 0 END)AS TROLLEY40 ,
                        SUM(CASE WHEN T_MODE =4 THEN 1 ELSE 0 END)AS TROLLEY60,
                        SUM(CASE WHEN T_MODE =5 THEN 1 ELSE 0 END)AS TRUCK ,
                        SUM(CASE WHEN T_MODE =6 THEN 1 ELSE 0 END)AS TRUCK10W ,
                        SUM(CASE WHEN T_MODE =7 THEN 1 ELSE 0 END)AS TROLLA,
                        SUM(CASE WHEN T_MODE =9 THEN 1 ELSE 0 END)AS TRUCK
                        FROM VIB_TRUCKDAT
                        JOIN VIB_CENTRE ON T_CENTRE=C_CODE
                        WHERE C_SOC_CD<50 AND CAST(T_DATE AS DATE)='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @"
                        GROUP BY T_MODE ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable WatingdongaCentreBI(DateTime dtfrom)
        {
            string q = @"SELECT SUM(CASE WHEN T_MODE =1 THEN 1 ELSE 0 END)AS CART ,
                        SUM(CASE WHEN T_MODE =2 THEN 1 ELSE 0 END)AS TROLLEY40 ,
                        SUM(CASE WHEN T_MODE =4 THEN 1 ELSE 0 END)AS TROLLEY60,
                        SUM(CASE WHEN T_MODE =5 THEN 1 ELSE 0 END)AS TRUCK ,
                        SUM(CASE WHEN T_MODE =6 THEN 1 ELSE 0 END)AS TRUCK10W ,
                        SUM(CASE WHEN T_MODE =7 THEN 1 ELSE 0 END)AS TROLLA,
                        SUM(CASE WHEN T_MODE =9 THEN 1 ELSE 0 END)AS TRUCK
                        FROM VIB_TRUCKDAT
                        JOIN VIB_CENTRE ON T_CENTRE=C_CODE
                        WHERE C_SOC_CD>50 AND CAST(T_DATE AS DATE)='" + dtfrom.ToString("dd-MMM-yyyy") + "'" + @"
                        GROUP BY T_MODE";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        #endregion
    }
}
