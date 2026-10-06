using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace VibrantLib.Classes.Weighment
{
    public  class WeighmentReport : comman.Comman
    {
        public DataTable GetYardPosition(string FromCentre,string ToCentre,DateTime FromDate,DateTime ToDate)
        {
            return get_data_set("Select dbo.Token.T_CentreCode, dbo.Centre.c_name, COUNT(dbo.Token.T_ModSupp) AS CountM, dbo.Mode.md_name, dbo.Mode.md_code FROM dbo.Token INNER JOIN dbo.Centre ON dbo.Token.T_CentreCode = dbo.Centre.c_code INNER JOIN dbo.Mode ON dbo.Token.T_ModSupp = dbo.Mode.md_code where CONVERT (nvarchar,T_Date1,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and  T_CentreCode between " + FromCentre + " and " + ToCentre + "  GROUP BY dbo.Token.T_CentreCode, dbo.Centre.c_name, dbo.Mode.md_name, dbo.Mode.md_code").Tables[0];
        }

        public DataTable GetTokenPosition(string FromCentre, string ToCentre, DateTime FromDate, DateTime ToDate)
        {
            return get_data_set("SELECT  Centre.c_name, Ttoken.tt_CenterCode, COUNT(Ttoken.tt_TokenDate) AS CountMod FROM Centre INNER JOIN Ttoken ON Centre.c_code = Ttoken.tt_CenterCode  where CONVERT (nvarchar,tt_TokenDate,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and  tt_CenterCode between " + FromCentre + " and " + ToCentre + "  GROUP BY  Ttoken.tt_CenterCode,Centre.c_name").Tables[0];
        }

        public DataTable GetGrossPosition(string FromCentre, string ToCentre, DateTime FromDate, DateTime ToDate)
        {
            return get_data_set("SELECT  Centre.c_name, TGross.tg_center_code, COUNT(TGross.tg_token_date) AS CountMod FROM Centre INNER JOIN TGross ON Centre.c_code = TGross.tg_center_code  where CONVERT (nvarchar,tg_token_date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and  tg_center_code between " + FromCentre + " and " + ToCentre + " GROUP BY Centre.c_name, TGross.tg_center_code").Tables[0];
        }

        public DataTable GetGrossPosition2(string FromCentre, string ToCentre, DateTime FromDate, DateTime ToDate)
        {
            return get_data_set("SELECT Gross.G_TokCentre,Centre.c_name, Mode.md_name, Mode.md_code,COUNT(Gross.G_ModSupp) AS CountM FROM Gross INNER JOIN Mode ON Gross.G_ModSupp = Mode.md_code INNER JOIN Centre ON Gross.G_TokCentre= Centre.c_code  where CONVERT (nvarchar,G_Date1,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and  G_TokCentre between " + FromCentre + " and " + ToCentre + " GROUP BY Gross.G_TokCentre,Centre.c_name,Mode.md_code,Mode.md_name").Tables[0];
        }

        public DataTable GetCrushingSummaryYardBalance(string GateCode,DateTime FromDate,DateTime ToDate,string Hed)
        {
            return get_data_set("Select md_code ,md_name,OurtYard=(Select COUNT(T_IndentNo) from Token where T_ModSupp=md_code),DONGA=(Select COUNT(G_IndentNo) from Gross where G_ModSupp=md_code),TDOurtYard1=(Select COUNT(tt_Challan_No) from Ttoken where md_code=4 and tt_BorderCode=0),TDDONGA1=(Select COUNT(tg_chalan_no) from TGross where md_code=4 and tg_border_code=0),TDOurtYard2=(Select COUNT(tt_Challan_No) from Ttoken where md_code=4 and tt_BorderCode>0),TDDONGA2=(Select COUNT(tg_chalan_no) from TGross where md_code=4 and tg_border_code>0),ONDateTOTSUM=(Select ISnull(sum(M_FinalWt),0) from MILL_PUR where M_MODE=md_code and M_CENTRE in(" + GateCode + ",35) and CONVERT(nvarchar,M_DATE,111)='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'),TOGateTOTCount=(Select COUNT(M_IND_NO) from MILL_PUR where M_MODE=md_code and M_CENTRE in(" + GateCode + ",35) and CONVERT(nvarchar,M_DATE,111)<='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'),GateTOTSUM=(Select ISnull(sum(M_FinalWt),0) from MILL_PUR where M_MODE=md_code and M_CENTRE in(" + GateCode + ",35) and CONVERT(nvarchar,M_DATE,111)<='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'), RecOnDateSum1=(Select ISnull(sum(tt_netWeight),0) from TTare where md_code=4 and CONVERT(nvarchar,tt_date,111)='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and tt_BorderCode=0),RecTOCountDate1=(Select COUNT(tt_chalanNo) from TTare where md_code=4 and CONVERT(nvarchar,tt_date,111)<='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and tt_BorderCode=0),RecTODateSumm1=(Select ISnull(sum(tt_netWeight),0) from TTare where md_code=4 and CONVERT(nvarchar,tt_date,111)<='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and tt_BorderCode=0),RecOnDateSum2=(Select ISnull(sum(tt_netWeight),0) from TTare where md_code=4 and CONVERT(nvarchar,tt_date,111)='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and tt_BorderCode>0),RecTOCountDate2=(Select COUNT(tt_chalanNo) from TTare where md_code=4 and CONVERT(nvarchar,tt_date,111)<='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and tt_BorderCode>0),RecTODateSumm2=(Select ISnull(sum(tt_netWeight),0) from TTare where md_code=4 and CONVERT(nvarchar,tt_date,111)<='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and tt_BorderCode>0),'DateFromTo'='" + ToDate + "','Header'='" + Hed + "' from Mode").Tables[0];
        }

        public DataTable GetTokenTOGrossDiff(string  SocietyFrom,string SocietyTo,string CircleFrom,string CircleTo,string CenterFrom,string CenterTo,string VillageFrom,string VillageTo,string GrowerFrom,string GrowerTo,string ZoneFrom,string ZoneTo,string DiviFrom,string DiviTo,DateTime FromDate,DateTime ToDate)
        {
            return get_data_set("SELECT  GetDate() as CurDate,MD_NAME,dbo.MyFarmers.G_NAME, dbo.MyFarmers.G_FATHER, dbo.MyFarmers.V_NAME, dbo.MILL_PUR.M_IND_NO, dbo.MILL_PUR.M_DATE, CONVERT(char(16),dbo.MILL_PUR.M_TOK_DT, 120) AS M_TOK_DT, CONVERT(char(16), dbo.MILL_PUR.M_GROS_DT, 120) AS M_GROS_DT, dbo.MyFarmers.G_SOC_CD,dbo.MyFarmers.V_circle, dbo.MyFarmers.G_VILL, dbo.MyFarmers.G_CODE, dbo.MILL_PUR.M_CENTRE, dbo.MILL_PUR.M_Alt_Cen FROM dbo.MyFarmers INNER JOIN dbo.MILL_PUR ON dbo.MyFarmers.G_VILL = dbo.MILL_PUR.M_VILL AND dbo.MyFarmers.G_CODE = dbo.MILL_PUR.M_GROW where g_soc_cd between " + SocietyFrom + " and " + SocietyTo + " and   v_circle Between " + CircleFrom + " and " + CircleTo + "  and dbo.MILL_PUR.M_CENTRE between " + CenterFrom + " and " + CenterTo + " and g_vill between " + VillageFrom + " and  " + VillageTo + " and g_code  between " + GrowerFrom + " and " + GrowerTo + " and V_Zone between " + ZoneFrom + " and " + ZoneTo + " and V_DivisionCode between " + DiviFrom + " and " + DiviTo + " and CONVERT(nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' ").Tables[0];
        }

        public DataTable GetGateSameGrossWeightList(DateTime FromDate,DateTime ToDate ,string FromTime,string ToTime)
        {
            return get_data_set("SELECT  CONVERT(char(11),GETDATE(), 103)+CONVERT(char(10),GETDATE() , 8) as CurDate,M_IND_NO,CONVERT(char(16),M_GROS_DT,120) as M_GROS_DT,M_GrossSlipNo,md_name,M_MODE,M_GROSS,M_VILL,M_GROW,g_name,g_father,v_name from ViewSameGrossWeightList a  where CONVERT(nvarchar,M_GROS_DT,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.Day + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.Day + "' and CONVERT(nvarchar,M_GROS_DT,8) between '" + FromTime + "' and '" + ToTime + "'  and exists(Select COUNT(M_IND_NO) from  ViewSameGrossWeightList  where M_GROSS=a.M_GROSS and CONVERT(nvarchar,M_GROS_DT,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.Day + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.Day + "' and CONVERT(nvarchar,M_GROS_DT,8) between '" + FromTime + "' and '" + ToTime + "' group by M_GROSS having( COUNT(M_IND_NO)>1 ))").Tables[0];
        }

        public DataTable GetCentreSameGrossWeightList(DateTime FromDate, DateTime ToDate, string FromTime, string ToTime)
        {
            return get_data_set("SELECT  CONVERT(char(11),GETDATE(), 103)+CONVERT(char(10),GETDATE() , 8) as CurDate,tt_chalanNo,CONVERT(char(16),tt_GroDateTime,120) as GDate,tt_gate_pass_no,tt_truckno,TR_NAME,c_name,tt_center,tt_grossWeight from ViewSameGrossWeightListCentre a  where CONVERT(nvarchar,tt_GroDateTime,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.Day + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.Day + "' and CONVERT(nvarchar,tt_GroDateTime,8) between '" + FromTime + "' and '" + ToTime + "'  and exists(Select COUNT(tt_chalanNo) from  ViewSameGrossWeightListCentre  where tt_grossWeight=a.tt_grossWeight and CONVERT(nvarchar,tt_GroDateTime,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.Day + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.Day + "' and CONVERT(nvarchar,tt_GroDateTime,8) between '" + FromTime + "' and '" + ToTime + "' group by tt_grossWeight having( COUNT(tt_chalanNo)>1 ))").Tables[0];
        }

        public string GetOnDateCrushingCountNoOfVehicle(string ModeCode,DateTime Date,string GateCode)
        {
            return get_text_data("Select Isnull(Count(M_IND_NO),0) from MILL_PUR where M_MODE in (" + ModeCode + ") and CONVERT(nvarchar,M_DATE,111)='" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + "' and M_CENTRE in(" + GateCode + ",35)");
        }

        public string GetOnDateCruchingQuantity(string ModeCode, DateTime Date, string GateCode)
        {
            return get_text_data("Select Isnull(Sum(M_FinalWt),0) from MILL_PUR where M_MODE in (" + ModeCode + ") and CONVERT(nvarchar,M_DATE,111)='" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + "' and M_CENTRE in(" + GateCode + ",35)");
        }

        public string GetCountVehicleOUTYard(string ModeCode,string GateCode)
        {
            return get_text_data("Select ISnull(Count(T_IndentNo),0) from Token where T_ModSupp in (" + ModeCode + ") and T_CentreCode in(" + GateCode + ",35)");
        }

        public string GetCountVehicleATDonga(string ModeCode,string GateCode)
        {
            return get_text_data("Select ISnull(Count(G_IndentNo),0) from Gross where G_ModSupp in (" + ModeCode + ") and G_TokCentre in(" + GateCode + ",35)");
        }

        public string GetCountVehicleTODate(string ModeCode,DateTime Date,string GateCode)
        {
            return get_text_data("Select Isnull(Count(M_IND_NO),0) from MILL_PUR where M_MODE in (" + ModeCode + ") and CONVERT(nvarchar,M_DATE,111)<='" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + "' and M_CENTRE in(" + GateCode + ",35)");
        }

        public string GetTODateQuantity(string ModeCode,DateTime Date,string GateCode)
        {
            return get_text_data("Select Isnull(Sum(M_FinalWt),0) from MILL_PUR where M_MODE in (" + ModeCode + ") and CONVERT(nvarchar,M_DATE,111)<='" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + "' and M_CENTRE in(" + GateCode + ",35)");
        }

        public string GetCentreVehicleCountOnDate(DateTime Date,string GateCode)
        {
            return get_text_data("Select IsNull(Count(tt_chalanNo),0) from TTare where CONVERT(nvarchar,tt_date,111) ='" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + "' and tt_center not in(" + GateCode + ",35)");
        }

        public string GetCentreOnDateQuantity(DateTime Date,string GateCode)
        {
            return get_text_data("Select IsNull(Sum(tt_netWeight),0) from TTare where CONVERT(nvarchar,tt_date,111) ='" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + "' and tt_center not in(" + GateCode + ",35)");
        }

        public string GetCentreVehicleCountOUTYard(string GateCode)
        {
            return get_text_data("Select ISnull(Count(tt_Challan_No),0) from Ttoken where  tt_CenterCode not in(" + GateCode + ",35)");
        }

        public string GetCentreVehicleCountATDonga(string GateCode)
        {
            return get_text_data("Select ISnull(Count(tg_chalan_no),0) from TGross where  tg_center_code not in(" + GateCode + ",35)");
        }
         
        public string GetCentreVehicleCountTODate(DateTime Date,string GateCode)
        {
            return get_text_data("Select IsNull(Count(tt_chalanNo),0) from TTare where CONVERT(nvarchar,tt_date,111)<='" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + "' and tt_center not in(" + GateCode + ",35)");
        }

        public string GetCentreTODateQuantity(DateTime Date,string GateCode)
        {
            return get_text_data("Select IsNull(Sum(tt_netWeight),0) from TTare where CONVERT(nvarchar,tt_date,111)<='" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + "' and tt_center not in(" + GateCode + ",35)");
        }

        public DataTable GetGateHourWiseCrushing(DateTime Date,string GateCode)
        {
            return get_data_set("select ROW_NUMBER() over (order by datepart(hour,M_DATE)) rownum , SUM(M_finalwt) as FinWt,datepart(hour,M_DATE) as hou from MILL_PUR where CONVERT(nvarchar,M_DATE,111)='" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + "' and M_CENTRE in(" + GateCode + ",35) group by M_finalwt,datepart(hour,M_DATE)").Tables[0];
        }

        public DataTable GetCentreHourWiseCrushing(DateTime Date,string GateCode)
        {
            return get_data_set("select ROW_NUMBER() over (order by datepart(hour,tt_date)) rownum , SUM(tt_netWeight) as FinWt,datepart(hour,tt_date) as hou from TTare where CONVERT(nvarchar,tt_date,111)='" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + "' and tt_center not in(" + GateCode + ",35) group by tt_netWeight,datepart(hour,tt_date)").Tables[0];
        }

        public string Get6AMTO6PMTotalCrushing(DateTime Date,string GateCode)
        {
            return get_text_data("Select isnull(isnull(SUM(M_finalwt),0)+(Select Isnull(SUM(tt_netWeight),0) from TTare where CONVERT(nvarchar,tt_date,111)='" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + "'  and  CONVERT(nvarchar,tt_date,111)+' '+convert(char(2), tt_date, 108)  between '" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + " 10" + "' and '" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + " 21" + "'),0)  from MILL_PUR where CONVERT(nvarchar,M_DATE,111)='" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + "' and M_CENTRE in(" + GateCode + ",35)  and  CONVERT(nvarchar,M_DATE,111)+' '+convert(char(2), M_DATE, 108)  between '" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + " 10" + "' and '" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + " 21" + "'");
        }

        public DataTable GetGrossTOTareDiff(string SocietyFrom,string  SocietyTo,string  CircleFrom,string CircleTo,string CenterFrom,string CenterTo,string VillageFrom ,string VillageTo,string GrowerFrom,string GrowerTo,string ZoneFrom,string ZoneTo,string DiviFrom,string DiviTo,DateTime FromDate,DateTime ToDate)
        {
            return get_data_set("SELECT  GetDate() as CurDate,MD_NAME,dbo.MyFarmers.G_NAME, dbo.MyFarmers.G_FATHER, dbo.MyFarmers.V_NAME, dbo.MILL_PUR.M_IND_NO, dbo.MILL_PUR.M_DATE, CONVERT (char(16), dbo.MILL_PUR.m_cr_date, 120) AS TareDate, CONVERT(char(16), dbo.MILL_PUR.M_GROS_DT, 120) AS M_GROS_DT, dbo.MyFarmers.G_SOC_CD,dbo.MyFarmers.V_circle, dbo.MyFarmers.G_VILL, dbo.MyFarmers.G_CODE, dbo.MILL_PUR.M_CENTRE, dbo.MILL_PUR.M_Alt_Cen FROM dbo.MyFarmers INNER JOIN dbo.MILL_PUR ON dbo.MyFarmers.G_VILL = dbo.MILL_PUR.M_VILL AND dbo.MyFarmers.G_CODE = dbo.MILL_PUR.M_GROW where g_soc_cd between " + SocietyFrom + " and " + SocietyTo + " and   v_circle Between " + CircleFrom + " and " + CircleTo + "  and dbo.MILL_PUR.M_CENTRE between " + CenterFrom + " and " + CenterTo + " and g_vill between " + VillageFrom + " and  " + VillageTo + " and g_code  between " + GrowerFrom + " and " + GrowerTo + " and V_Zone between " + ZoneFrom + " and " + ZoneTo + " and V_DivisionCode between " + DiviFrom + " and " + DiviTo + " and CONVERT(nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' ").Tables[0];
        }

        public DataTable GetDreiseReport(DateTime FromDate,DateTime ToDate,string Header,string GateCode ,string CenterFrom,string CenterTo,string SocietyFrom,string SocietyTo)
        {
            return get_data_set("SELECT   M_CENTRE,c_name, ONDatePurFWt=sum (case when CONVERT (nvarchar,M_DATE,111)='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'  then M_FinalWt else 0 end ),ToDatePurFWt=sum (case when CONVERT (nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'  then M_FinalWt else 0 end ),ONPurRec=(Select ONDayRec=isnull(SUM(case when CONVERT (nvarchar,tt_date,111)='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'  then tt_netWeight else 0 end ),0) From TTare where tt_center=M_CENTRE) ,ToDatePurRec=(Select ONDayRec=isnull(SUM(case when CONVERT(nvarchar,tt_date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'  then tt_netWeight else 0 end ),0) From TTare where tt_center=M_CENTRE ),'DateFromTo'='" + FromDate.ToString("dd/MM/yyyy") + "'+'-To-'+'" + ToDate.ToString("dd/MM/yyyy") + "','Header'='" + Header + "' FROM  MILL_PUR INNER JOIN Centre ON M_CENTRE = c_code where M_CENTRE in(" + GateCode + ",35) and M_CENTRE between " + CenterFrom + " and " + CenterTo + " and M_SOC between " + SocietyFrom + " and " + SocietyTo + " GROUP BY M_CENTRE,c_name").Tables[0];
        }

        public DataTable GetDreiseReport1(DateTime FromDate, DateTime ToDate, string Header, string GateCode, string CenterFrom, string CenterTo)
        {
            return get_data_set("SELECT   c_code,c_name, ONPurRec=isnull(SUM(case when CONVERT (nvarchar,tt_date,111)='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'  then tt_netWeight else 0 end ),0) ,ToDatePurRec=isnull(SUM(case when CONVERT(nvarchar,tt_date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'  then tt_netWeight else 0 end ),0),'DateFromTo'='" + FromDate.ToString("dd/MM/yyyy") + "'+'-To-'+'" + ToDate.ToString("dd/MM/yyyy") + "','Header'='" + Header + "' FROM  TTare INNER Join Centre ON c_code = tt_center   where tt_center not in(Select M_CENTRE from MILL_PUR) and tt_center!=" + GateCode + " and tt_center between " + CenterFrom + " and " + CenterTo + "  GROUP BY c_code,c_name").Tables[0];
        }

        public DataTable GetDailyCrushingReportCentre(DateTime Date,string BorderNonBorder)
        {
            StringBuilder strb = new StringBuilder();
            strb.Append("SELECT   dbo.TTare.tt_CaneCateg, dbo.Cane_type.Name, SUM(dbo.TTare.tt_netWeight) AS NetWt, dbo.TTare.tt_Shift,Count(dbo.TTare.tt_date) as VNo ,CONVERT(char(10), dbo.TTare.tt_date, 111) AS Date FROM  dbo.TTare INNER JOIN dbo.Cane_type ON dbo.TTare.tt_CaneCateg = dbo.Cane_type.Code where CONVERT(char(10), dbo.TTare.tt_date, 111)  <= '" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + "'");
            if (BorderNonBorder.ToUpper() == "A")
            {
                strb.Append(" and tt_BorderCode=0");
            }
            else if (BorderNonBorder.ToUpper() == "B")
            {
                strb.Append(" and tt_BorderCode>0");
            }
            strb.Append(" GROUP BY dbo.TTare.tt_CaneCateg, dbo.Cane_type.Name, dbo.TTare.tt_Shift, CONVERT(char(10), dbo.TTare.tt_date, 111)");
            return get_data_set(strb.ToString()).Tables[0];
        }

        public DataTable GetDailyCrushingReportGate(DateTime Date,string GateCode,string BorderNonBorder)
        {
            StringBuilder strb = new StringBuilder();
            strb.Append("select dbo.MILL_PUR.M_CATEG, dbo.Cane_type.Name, CONVERT(char(10), dbo.MILL_PUR.M_DATE, 111) AS M_Date, SUM(dbo.MILL_PUR.M_FinalWt) AS MFinWt,Count(M_MODE) as VNo,M_MODE,md_name FROM  dbo.MILL_PUR INNER JOIN dbo.Cane_type ON dbo.MILL_PUR.M_CATEG = dbo.Cane_type.Code INNER JOIN dbo.Mode ON dbo.MILL_PUR.M_MODE = dbo.Mode.md_code where CONVERT(nvarchar,M_DATE,111)  <= '" + Date.Year + "/" + Date.ToString("MM") + "/" + Date.ToString("dd") + "' and M_CENTRE in(" + GateCode + ",35)  ");
            if (BorderNonBorder.ToUpper() == "A")
            {
                strb.Append(" and M_BD_CD=0");
            }
            else if (BorderNonBorder.ToUpper() == "B")
            {
                strb.Append(" and M_BD_CD>0");
            }
            strb.Append(" GROUP BY dbo.MILL_PUR.M_CATEG, dbo.Cane_type.Name,M_MODE,md_name, CONVERT(char(10), dbo.MILL_PUR.M_DATE, 111)");
            return get_data_set(strb.ToString()).Tables[0];
        }

        public DataTable GetClerkWiseDreiseGateReport(DateTime FromDate,DateTime ToDate,string FromCentre,string ToCentre,string FromSociety,string ToSociety,string Hed,string GateCode)
        {
            return get_data_set("SELECT   M_CENTRE,c_name,u_code,u_name,FromDate='" + FromDate.ToString("dd") + "/" + FromDate.ToString("MM") + "/" + FromDate.Year + "',ToDate='" + ToDate.ToString("dd") + "/" + ToDate.ToString("MM") + "/" + ToDate.Year + "',MIN(M_NUMBER) as FrMPNo,MAX(M_NUMBER) as ToMPNo,ONDatePurFWt=sum (case when CONVERT (nvarchar,M_DATE,111)='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'  then M_FinalWt else 0 end ),ToDatePurFWt=(Select sum (M_FinalWt) From MILL_PUR Where CONVERT(nvarchar,M_DATE,111) <='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and M_CENTRE=e.M_CENTRE and M_W_CLERK=u_code),FrCHNo=(Select MIN(tt_chalanNo) from TTare where tt_center=M_CENTRE and tt_Clerk=u_code and CONVERT(nvarchar,tt_date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' ),TOCHNo=(Select max(tt_chalanNo) from TTare where tt_center=M_CENTRE and tt_Clerk=u_code and CONVERT(nvarchar,tt_date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' ),ONPurRec=(Select ONDayRec=Isnull(SUM(case when CONVERT (nvarchar,tt_date,111)='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'  then tt_netWeight else 0 end ),0) From TTare where tt_center=e.M_CENTRE and tt_Clerk=u_code) ,ToDatePurRec=(Select ONDayRec=IsNull(SUM(case when CONVERT(nvarchar,tt_date,111) <='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'  then tt_netWeight else 0 end ),0) From TTare where tt_center=e.M_CENTRE and tt_Clerk=u_code),'DateFromTo'='" + FromDate + "'+'-To-'+'" + ToDate + "','Header'='" + Hed + "' FROM  MILL_PUR e INNER JOIN Centre ON M_CENTRE = c_code inner join Users on u_code=M_W_CLERK where CONVERT(nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and M_CENTRE not in(" + GateCode + ",35) and M_CENTRE between " + FromCentre + " and " + ToCentre + " and M_SOC between " + FromSociety + " and " + ToSociety + " GROUP BY u_code,u_name,M_CENTRE,c_name").Tables[0];
        }
         
        public DataTable GetClerkWiseDreiseCentreReport(DateTime FromDate,DateTime ToDate,string CentreFrom,string CentreTo,string SocietyFrom,string SocietyTO,string Hed,string GateCode)
        {
            return get_data_set("SELECT   c_code,c_name,u_code,u_name,FromDate='" + FromDate.ToString("dd") + "/" + FromDate.ToString("MM") + "/" + FromDate.Year + "',ToDate='" + ToDate.ToString("dd") + "/" + ToDate.ToString("MM") + "/" + ToDate.Year + "',FrCHNo=MIN(tt_chalanNo),TOCHNo=max(tt_chalanNo), ONPurRec=SUM(case when CONVERT (nvarchar,tt_date,111)='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'  then tt_netWeight else 0 end ) ,ToDatePurRec=(Select SUM(tt_netWeight) from TTare where CONVERT(nvarchar,tt_date,111) <='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'  and tt_center=c_code and tt_Clerk=u_code),'DateFromTo'='" + FromDate + "'+'-To-'+'" + ToDate + "','Header'='" + Hed + "' FROM  TTare  INNER Join Centre ON c_code = tt_center inner join Users on u_code=tt_Clerk  where CONVERT(nvarchar,tt_date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and tt_center not in(Select M_CENTRE from MILL_PUR) and tt_center not in(" + GateCode + ",35) and tt_center between " + CentreFrom + " and " + CentreTo + "  GROUP BY c_code,c_name,u_code,u_name").Tables[0];
        }

        public DataTable GetCategoryVarietyWiseReport(DateTime FromDate,DateTime ToDate,string CategoryFrom,string CategoryTo,string VarietyFrom,string VarietyTO,string GateCode,string Hed)
        {
            return get_data_set("Select ee.M_CATEG,Name,ee.M_VAR,vr_name,SUM(case when CONVERT(nvarchar,ee.M_DATE,111)='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' then ee.M_FinalWt else 0 end ) as OnDateNetWt ,OnDateCategTOT=(Select ISNull(SUM(et.M_FinalWt),0) from MILL_PUR et where CONVERT(nvarchar,et.M_DATE,111) = '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and et.M_CATEG=ee.M_CATEG and et.M_CENTRE in(" + GateCode + ",35)) ,TODateNetWt=(Select SUM(e.M_FinalWt) from MILL_PUR e where  CONVERT(nvarchar,e.M_DATE,111) <= '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and e.M_CATEG=ee.M_CATEG and e.M_VAR=ee.M_VAR),TODateCategTOT=(Select ISNull(SUM(et1.M_FinalWt),0) from MILL_PUR et1 where CONVERT(nvarchar,et1.M_DATE,111) <= '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and et1.M_CATEG=ee.M_CATEG and et1.M_CENTRE in(" + GateCode + ",35)),OnDateCategGTOT=(Select ISNull(SUM(et2.M_FinalWt),0) from MILL_PUR et2 where CONVERT(nvarchar,et2.M_DATE,111) = '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and et2.M_CENTRE in(" + GateCode + ",35)),TODateCategGTOT=(Select ISNull(SUM(et3.M_FinalWt),0) from MILL_PUR et3 where CONVERT(nvarchar,et3.M_DATE,111) <= '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and et3.M_CENTRE in(" + GateCode + ",35)),'DateFromTo'='" + FromDate + "'+'-To-'+'" + ToDate + "','Header'='" + Hed + "' from MILL_PUR ee join Cane_type on Code=ee.M_CATEG Left outer join Variety on vr_code=ee.M_VAR  where CONVERT(nvarchar,ee.M_date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and ee.M_CATEG between " + CategoryFrom + " and " + CategoryTo + " and ee.M_VAR between " + VarietyFrom + " and " + VarietyTO + " and ee.M_CENTRE in(" + GateCode + ",35) group by ee.M_CATEG,Name,ee.M_VAR,vr_name order By ee.M_CATEG,ee.M_VAR").Tables[0];
        }

        public DataTable GetCashPaymentReport(string Hed,string FromSociety,string ToSociety,string CentreFrom,string CentreTO,string VillageFrom,string VillageTo,string GrowerFrom,string GrowerTo,string CashierFrom,string CashierTO,DateTime MillDateFrom,DateTime MillDateTO,DateTime CashierFromDate,DateTime CashierToDate)
        {
            return get_data_set("SELECT P_SHEET,P_MPUR_NO,P_VILL_CD,P_GRO_CD,g_name,g_father,v_name,convert(nvarchar,P_PAY_DATE,103)as P_PAY_DATE ,P_Soc_CD,P_Centre,P_Cashier,u_name,SO_NAME,c_name,M_DATE,P_FinWt,P_PAYBLE_AMT,P_PAY_AMT,'Header'='" + Hed + "' from View_DateWiseCashPaymentList where  P_Soc_CD between " + FromSociety + " and " + ToSociety + "  and   P_Centre between " + CentreFrom + " and " + CentreTO + "  and  P_VILL_CD between " + VillageFrom + " and " + VillageTo + " and  P_GRO_CD between " + GrowerFrom + " and " + GrowerTo + " and P_Cashier between " + CashierFrom + " and " + CashierTO + "  and CONVERT(nvarchar,M_DATE,111) between '" + MillDateFrom.Year + "/" + MillDateFrom.ToString("MM") + "/" + MillDateFrom.ToString("dd") + "' and '" + MillDateTO.Year + "/" + MillDateTO.ToString("MM") + "/" + MillDateTO.ToString("dd") + "' and CONVERT(nvarchar,P_PAY_DATE,111) between '" + CashierFromDate.Year + "/" + CashierFromDate.ToString("MM") + "/" + CashierFromDate.ToString("dd") + "' and '" + CashierToDate.Year + "/" + CashierToDate.ToString("MM") + "/" + CashierToDate.ToString("dd") + "' order by convert(nvarchar,P_PAY_DATE,103),P_sheet").Tables[0];
        }

        public DataTable GetCanePurchaseSummaryDateWise(string SocietyFrom,string SocietyTo,string CircleFrom,string CircleTo ,string CenterFrom,string CenterTo,string VillageFrom,string VillageTo,string GrowerFrom,string GrowerTo,string ZoneFrom,string ZoneTo,string DiviFrom,string DiviTo,string FromMode,string ToMode,string FromCateg,string ToCateg,DateTime FromDate,DateTime ToDate)
        {
            return get_data_set("SELECT  GetDate() as CurDate,M_BD_CD,M_SOC,c_name,SO_NAME,M_CATEG,Name,Sum(Weight) as CWeight,Sum(case when M_PAYABLE>0 then M_PAYABLE else Amount end) as Amount, CONVERT(nvarchar,Date,111) as Date From View_CanePurchaseSumm1  where M_SOC between " + SocietyFrom + " and " + SocietyTo + " and   v_circle Between " + CircleFrom + " and " + CircleTo + "  and M_BD_CD between " + CenterFrom + " and " + CenterTo + " and M_VILL between " + VillageFrom + " and  " + VillageTo + " and M_GROW  between " + GrowerFrom + " and " + GrowerTo + " and V_Zone between " + ZoneFrom + " and " + ZoneTo + " and V_DivisionCode between " + DiviFrom + " and " + DiviTo + " and M_MODE between " + FromMode + " and " + ToMode + " and M_CATEG between " + FromCateg + " and " + ToCateg + " and CONVERT(nvarchar,Date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' group by  CONVERT(nvarchar,Date,111),M_BD_CD,M_SOC,c_name,SO_NAME,M_CATEG,Name").Tables[0];
        }

        public DataTable GetCanePurchaseSummaryBroder(string SocietyFrom,string SocietyTo,string CircleFrom,string CircleTo,string CenterFrom,string CenterTo,string VillageFrom,string VillageTo,string GrowerFrom,string GrowerTo,string ZoneFrom,string ZoneTo,string DiviFrom,string DiviTo,string FromMode,string ToMode,string FromCateg,string ToCateg,DateTime FromDate,DateTime ToDate)
        {
            return get_data_set("SELECT  GetDate() as CurDate,M_BD_CD,M_SOC,c_name,SO_NAME,M_CATEG,Name,Sum(Weight) as CWeight,Sum(case when M_PAYABLE>0 then M_PAYABLE else Amount end) as Amount From View_CanePurchaseSumm1  where M_SOC between " + SocietyFrom + " and " + SocietyTo + " and   v_circle Between " + CircleFrom + " and " + CircleTo + "  and M_BD_CD between " + CenterFrom + " and " + CenterTo + " and M_VILL between " + VillageFrom + " and  " + VillageTo + " and M_GROW  between " + GrowerFrom + " and " + GrowerTo + " and V_Zone between " + ZoneFrom + " and " + ZoneTo + " and V_DivisionCode between " + DiviFrom + " and " + DiviTo + " and M_MODE between " + FromMode + " and " + ToMode + " and M_CATEG between " + FromCateg + " and " + ToCateg + " and CONVERT(nvarchar,Date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' group by M_BD_CD,M_SOC,c_name,SO_NAME,M_CATEG,Name").Tables[0];
        }

        public DataTable GetCanePurchaseSummaryFullAmount(string SocietyFrom,string SocietyTo,string CircleFrom,string CircleTo,string CenterFrom,string CenterTo,string VillageFrom,string VillageTo,string GrowerFrom,string GrowerTo,string ZoneFrom,string ZoneTo,string DiviFrom,string DiviTo,string FromMode,string ToMode,string FromCateg,string ToCateg,DateTime FromDate,DateTime ToDate)
        {
            return get_data_set("SELECT  GetDate() as CurDate,M_CENTRE,M_SOC,c_name,SO_NAME,M_CATEG,Name,Sum(Weight) as CWeight,Sum(Amount) as Amount From View_CanePurchaseSumm  where M_SOC between " + SocietyFrom + " and " + SocietyTo + " and   v_circle Between " + CircleFrom + " and " + CircleTo + "  and M_CENTRE between " + CenterFrom + " and " + CenterTo + " and M_VILL between " + VillageFrom + " and  " + VillageTo + " and M_GROW  between " + GrowerFrom + " and " + GrowerTo + " and V_Zone between " + ZoneFrom + " and " + ZoneTo + " and V_DivisionCode between " + DiviFrom + " and " + DiviTo + " and M_MODE between " + FromMode + " and " + ToMode + " and M_CATEG between " + FromCateg + " and " + ToCateg + " and CONVERT(nvarchar,Date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' group by M_CENTRE,M_SOC,c_name,SO_NAME,M_CATEG,Name").Tables[0];
        }

        public DataTable GetCanePurchaseSummarySMPAmount(string SocietyFrom, string SocietyTo, string CircleFrom, string CircleTo, string CenterFrom, string CenterTo, string VillageFrom, string VillageTo, string GrowerFrom, string GrowerTo, string ZoneFrom, string ZoneTo, string DiviFrom, string DiviTo, string FromMode, string ToMode, string FromCateg, string ToCateg, DateTime FromDate, DateTime ToDate)
        {
            return get_data_set("SELECT  GetDate() as CurDate,M_CENTRE,M_SOC,c_name,SO_NAME,M_CATEG,Name,Sum(Weight) as CWeight,Sum(M_SMP_AMT) as Amount From View_CanePurchaseSumm  where M_SOC between " + SocietyFrom + " and " + SocietyTo + " and   v_circle Between " + CircleFrom + " and " + CircleTo + "  and M_CENTRE between " + CenterFrom + " and " + CenterTo + " and M_VILL between " + VillageFrom + " and  " + VillageTo + " and M_GROW  between " + GrowerFrom + " and " + GrowerTo + " and V_Zone between " + ZoneFrom + " and " + ZoneTo + " and V_DivisionCode between " + DiviFrom + " and " + DiviTo + " and M_MODE between " + FromMode + " and " + ToMode + " and M_CATEG between " + FromCateg + " and " + ToCateg + " and CONVERT(nvarchar,Date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' group by M_CENTRE,M_SOC,c_name,SO_NAME,M_CATEG,Name").Tables[0];
        }

        public DataTable GetCanePurchaseDayBook(string SocietyFrom,string SocietyTo,string ZoneFrom,string ZoneTo,string DiviFrom,string DiviTo,string CenterFrom,string CenterTo,string CircleFrom,string CircleTo,string VillageFrom,string VillageTo,string GrowerFrom,string GrowerTo,DateTime FromDate,DateTime ToDate)
        {
            StringBuilder strb = new StringBuilder();
            strb.Append("select GetDate() as CurDate,M_NUMBER,g_vill,g_code,v_name,g_name,g_father,M_GROSS,M_TARE ,M_JOONA,net=(M_GROSS-M_TARE-M_JOONA),g_soc_cd ,SO_NAME ,g_cnt_cd ,c_name ,M_AMOUNT,M_CATEG=(case when M_CATEG in (1,10) then 'EARLY' else case when m_categ iN  (2,20) THEN 'GENERAL' ELSE Case when m_categ in (3,30) then 'REJECTED' else 'BURNT CANE' end end end),md_code ,md_name ,M_IND_no ,M_DATE=CONVERT(char(11),m_date,105) from MyFarmers,MILL_PUR where g_vill=M_VILL and g_code=M_GROW");
            strb.Append(" and g_soc_cd between " + SocietyFrom + " and " + SocietyTo + " and V_Zone between " + ZoneFrom + " and " + ZoneTo + " and V_DivisionCode between " + DiviFrom + " and " + DiviTo + " and   g_cnt_cd between " + CenterFrom + " and " + CenterTo + " and  v_circle between " + CircleFrom + " and " + CircleTo + " and  g_vill between " + VillageFrom + " and " + VillageTo + " and  g_code between " + GrowerFrom + " and " + GrowerTo + "  and CONVERT(nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.Day + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.Day + "' order by CONVERT(nvarchar,M_DATE,111),M_NUMBER");
            return get_data_set(strb.ToString()).Tables[0];
        }

        public DataTable GetCanePurchaseDayBookPurchase(string Hed ,string SocietyFrom,string SocietyTo,string ZoneFrom,string ZoneTo,string DiviFrom,string DiviTo,string CenterFrom,string CenterTo,string CircleFrom,string CircleTo,string VillageFrom,string VillageTo,string GrowerFrom,string GrowerTo,DateTime FromDate,DateTime ToDate)
        {
            return get_data_set("SELECT M_CENTRE,c_name,M_SOC,SO_NAME,M_MODE,md_name,M_CATEG,Name,M_NUMBER,M_VILL,M_GROW,v_name,g_name,g_father,M_IND_NO,M_GROSS,M_TARE,M_JOONA,M_FinalWt,(case when M_PAYABLE >0 then M_PAYABLE else  M_AMOUNT end) as M_AMOUNT,M_HologramNo,m_bd_cd,BoderName,'DateFromTo'='" + FromDate.ToString("dd/MM/yyyy") + "'+'-To-'+'" + ToDate.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "',CONVERT(nvarchar,M_DATE,103) as MDate from View_CanePurchaseDayBook1 where  M_SOC between " + SocietyFrom + " and " + SocietyTo + " and V_Zone between " + ZoneFrom + " and " + ZoneTo + " and V_DivisionCode between " + DiviFrom + " and " + DiviTo + " and   m_bd_cd between " + CenterFrom + " and " + CenterTo + " and  v_circle between " + CircleFrom + " and " + CircleTo + " and  M_VILL between " + VillageFrom + " and " + VillageTo + " and  M_GROW between " + GrowerFrom + " and " + GrowerTo + "  and CONVERT(nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and m_bd_cd>0 order by M_SOC,M_CENTRE,M_CATEG,M_MODE, CONVERT(nvarchar,M_DATE,111),M_NUMBER").Tables[0];
        }

        public DataTable GetCanePurchaseDayBookSociety(string Hed, string SocietyFrom, string SocietyTo, string ZoneFrom, string ZoneTo, string DiviFrom, string DiviTo, string CenterFrom, string CenterTo, string CircleFrom, string CircleTo, string VillageFrom, string VillageTo, string GrowerFrom, string GrowerTo, DateTime FromDate, DateTime ToDate)
        {
            return get_data_set("SELECT M_CENTRE,c_name,M_SOC,SO_NAME,M_MODE,md_name,M_CATEG,Name,M_NUMBER,M_VILL,M_GROW,v_name,g_name,g_father,M_IND_NO,M_GROSS,M_TARE,M_JOONA,M_FinalWt,(case when M_PAYABLE >0 then M_PAYABLE else  M_AMOUNT end) as M_AMOUNT,M_HologramNo,m_bd_cd,BoderName,'DateFromTo'='" + FromDate.ToString("dd/MM/yyyy") + "'+'-To-'+'" + ToDate.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "',CONVERT(nvarchar,M_DATE,103) as MDate from View_CanePurchaseDayBookSocicetyReport where  M_SOC between " + SocietyFrom + " and " + SocietyTo + " and V_Zone between " + ZoneFrom + " and " + ZoneTo + " and V_DivisionCode between " + DiviFrom + " and " + DiviTo + " and   M_CENTRE between " + CenterFrom + " and " + CenterTo + " and  v_circle between " + CircleFrom + " and " + CircleTo + " and  M_VILL between " + VillageFrom + " and " + VillageTo + " and  M_GROW between " + GrowerFrom + " and " + GrowerTo + "  and CONVERT(nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'  order by M_SOC,M_CENTRE,M_CATEG,M_MODE, CONVERT(nvarchar,M_DATE,111),M_NUMBER").Tables[0];
        }

        public DataTable GetCanePurchaseDayBookNormal(string Hed, string SocietyFrom, string SocietyTo, string ZoneFrom, string ZoneTo, string DiviFrom, string DiviTo, string CenterFrom, string CenterTo, string CircleFrom, string CircleTo, string VillageFrom, string VillageTo, string GrowerFrom, string GrowerTo, DateTime FromDate, DateTime ToDate)
        {
            return get_data_set("SELECT M_CENTRE,c_name,M_SOC,SO_NAME,M_MODE,md_name,M_CATEG,Name,M_NUMBER,M_VILL,M_GROW,v_name,g_name,g_father,M_IND_NO,M_GROSS,M_TARE,M_JOONA,M_FinalWt,M_AMOUNT,M_HologramNo,m_bd_cd,'DateFromTo'='" + FromDate.ToString("dd/MM/yyyy") + "'+'-To-'+'" + ToDate.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "',CONVERT(nvarchar,M_DATE,103) as MDate from View_CanePurchaseDayBook where  M_SOC between " + SocietyFrom + " and " + SocietyTo + " and V_Zone between " + ZoneFrom + " and " + ZoneTo + " and V_DivisionCode between " + DiviFrom + " and " + DiviTo + " and   M_CENTRE between " + CenterFrom + " and " + CenterTo + " and  v_circle between " + CircleFrom + " and " + CircleTo + " and  M_VILL between " + VillageFrom + " and " + VillageTo + " and  M_GROW between " + GrowerFrom + " and " + GrowerTo + "  and CONVERT(nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and m_bd_cd=0 order by M_SOC,M_CENTRE,M_CATEG,M_MODE, CONVERT(nvarchar,M_DATE,111),M_NUMBER").Tables[0];
        }

        public DataTable GetCanePurchaseDayBookBorder(string Hed, string SocietyFrom, string SocietyTo, string ZoneFrom, string ZoneTo, string DiviFrom, string DiviTo, string CenterFrom, string CenterTo, string CircleFrom, string CircleTo, string VillageFrom, string VillageTo, string GrowerFrom, string GrowerTo, DateTime FromDate, DateTime ToDate)
        {
            return get_data_set("SELECT M_CENTRE,c_name,M_SOC,SO_NAME,M_MODE,md_name,M_CATEG,Name,M_NUMBER,M_VILL,M_GROW,v_name,g_name,g_father,M_IND_NO,M_GROSS,M_TARE,M_JOONA,M_FinalWt,(case when M_PAYABLE >0 then M_PAYABLE else  M_AMOUNT end) as M_AMOUNT,M_HologramNo,m_bd_cd,BoderName,'DateFromTo'='" + FromDate.ToString("dd/MM/yyyy") + "'+'-To-'+'" + ToDate.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "',CONVERT(nvarchar,M_DATE,103) as MDate from View_CanePurchaseDayBook where  M_SOC between " + SocietyFrom + " and " + SocietyTo + " and V_Zone between " + ZoneFrom + " and " + ZoneTo + " and V_DivisionCode between " + DiviFrom + " and " + DiviTo + " and   m_bd_cd between " + CenterFrom + " and " + CenterTo + " and  v_circle between " + CircleFrom + " and " + CircleTo + " and  M_VILL between " + VillageFrom + " and " + VillageTo + " and  M_GROW between " + GrowerFrom + " and " + GrowerTo + "  and CONVERT(nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and m_bd_cd>0 order by M_SOC,M_CENTRE,M_CATEG,M_MODE, CONVERT(nvarchar,M_DATE,111),M_NUMBER").Tables[0];
        }

        public DataTable GEtCanePurchaseDayBookAll(string Hed, string SocietyFrom, string SocietyTo, string ZoneFrom, string ZoneTo, string DiviFrom, string DiviTo, string CenterFrom, string CenterTo, string CircleFrom, string CircleTo, string VillageFrom, string VillageTo, string GrowerFrom, string GrowerTo, DateTime FromDate, DateTime ToDate)
        {
            return get_data_set("SELECT M_CENTRE,c_name,M_SOC,SO_NAME,M_MODE,md_name,M_CATEG,Name,M_NUMBER,M_VILL,M_GROW,v_name,g_name,g_father,M_IND_NO,M_GROSS,M_TARE,M_JOONA,M_FinalWt,M_AMOUNT,M_HologramNo,m_bd_cd,BoderName,'DateFromTo'='" + FromDate.ToString("dd/MM/yyyy") + "'+'-To-'+'" + ToDate.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "',CONVERT(nvarchar,M_DATE,103) as MDate from View_CanePurchaseDayBook where  M_SOC between " + SocietyFrom + " and " + SocietyTo + " and V_Zone between " + ZoneFrom + " and " + ZoneTo + " and V_DivisionCode between " + DiviFrom + " and " + DiviTo + " and   M_CENTRE between " + CenterFrom + " and " + CenterTo + " and  v_circle between " + CircleFrom + " and " + CircleTo + " and  M_VILL between " + VillageFrom + " and " + VillageTo + " and  M_GROW between " + GrowerFrom + " and " + GrowerTo + "  and CONVERT(nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'  order by M_SOC,M_CENTRE,M_CATEG,M_MODE, CONVERT(nvarchar,M_DATE,111),M_NUMBER").Tables[0];
        }

        public DataTable GetCanePurchase(DateTime FromDate,DateTime ToDate,string Hed ,string CenterFrom,string CenterTo,string SocietyFrom,string SocietyTo)
        {
            return get_data_set("SELECT  M_CENTRE,c_name,M_SOC,SO_NAME,M_PurDate as M_DATE,Opening=(Select IsNull(SUM(M_FinalWt),0) from MILL_PUR where CONVERT (nvarchar,M_DATE,111) < '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and M_CENTRE=e.M_CENTRE and M_SOC=e.M_SOC),ONDatePurFWt=sum (M_FinalWt),ToDatePurFWt=sum (case when CONVERT (nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'  then M_FinalWt else 0 end ),'DateFromTo'='" + FromDate.ToString("dd/MM/yyyy") + "'+'-To-'+'" + ToDate.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "' FROM  MILL_PUR e INNER JOIN Centre ON M_CENTRE = c_code inner join Society on SO_CODE=M_SOC where CONVERT (nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'   and  M_CENTRE between " + CenterFrom + " and " + CenterTo + " and M_SOC between " + SocietyFrom + " and " + SocietyTo + " GROUP BY M_SOC,SO_NAME,M_CENTRE,c_name,M_PurDate Order by M_PurDate").Tables[0];
        }

        public DataTable GetCanePurchaseDateCategoryWise(DateTime FromDate, DateTime ToDate, string Hed, string CenterFrom, string CenterTo, string SocietyFrom, string SocietyTo)
        {
            return get_data_set("SELECT  M_CENTRE,c_name,M_SOC,SO_NAME,M_PurDate as M_DATE,OnDayEarly=sum(case when M_CATEG=1 or name='EARLY' then M_FinalWt else 0 end ),OnDayGeneral=sum (case when M_CATEG=2 or name='GENERAL' then M_FinalWt else 0 end ),OnDayRejected=sum (case when M_CATEG=3 or name='REJECTED'  then M_FinalWt else 0 end ),OnDayBURNT=sum (case when M_CATEG=0 or name='BURNT'  then M_FinalWt else 0 end ),EarlyOpen=(Select isnull(sum(M_FinalWt),0) From MILL_PUR where CONVERT (nvarchar,M_DATE,111) < '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and M_CATEG=1  and M_CENTRE=e.M_CENTRE and M_SOC=e.M_SOC),GeneralOpen=(Select isnull(sum(M_FinalWt),0) From MILL_PUR where CONVERT (nvarchar,M_DATE,111) < '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and M_CATEG=2 and M_CENTRE=e.M_CENTRE and M_SOC=e.M_SOC),RejectedOpen=(Select isnull(sum(M_FinalWt),0) From MILL_PUR where CONVERT (nvarchar,M_DATE,111) < '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and M_CATEG=3  and M_CENTRE=e.M_CENTRE and M_SOC=e.M_SOC),BURNTOprn=(Select isnull(sum(M_FinalWt),0) From MILL_PUR where CONVERT (nvarchar,M_DATE,111) < '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and M_CATEG=0  and M_CENTRE=e.M_CENTRE and M_SOC=e.M_SOC),'DateFromTo'='" + FromDate.ToString("dd/MM/yyyy") + "'+'-To-'+'" + ToDate.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "' FROM  MILL_PUR e INNER JOIN Centre ON M_CENTRE = c_code inner join Society on SO_CODE=M_SOC Inner Join Cane_type c on code=M_CATEG where CONVERT (nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and  M_CENTRE between " + CenterFrom + " and " + CenterTo + " and M_SOC between " + SocietyFrom + " and " + SocietyTo + " GROUP BY M_SOC,SO_NAME,M_CENTRE,c_name,M_PurDate order by M_PurDate").Tables[0];
        }

        public DataTable GetATGAteReport(DateTime FromDate,DateTime ToDate,string  Hed ,string CenterFrom,string CenterTo,string SocietyFrom,string SocietyTo)
        {
            return get_data_set("Select SUM(M_FinalWt) as Total,SUM(case when M_Alt_Cen!=M_CENTRE then M_FinalWt else 0 end) as ATGate,SUM(case when M_CENTRE=M_Alt_Cen and M_Alt_Cen!=800 then M_FinalWt else 0 end) as CentPur,M_Alt_Cen,c_name,'DateFromTo'='" + FromDate.ToString("dd/MM/yyyy") + "'+'-To-'+'" + ToDate.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "' FROM  MILL_PUR join Centre on c_code=M_Alt_Cen where CONVERT (nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'   and  M_Alt_Cen between " + CenterFrom + " and " + CenterTo + " and M_SOC between " + SocietyFrom + " and " + SocietyTo + " group by c_name,M_Alt_Cen Order by M_Alt_Cen").Tables[0];
        }

        public DataTable GetATGate(DateTime FromDate, DateTime ToDate, string Hed, string CenterFrom, string CenterTo, string SocietyFrom, string SocietyTo)
        {
            return get_data_set("Select CONVERT(char(11),GETDATE(), 103)+CONVERT(char(10),GETDATE() , 8) as CurDate,M_Alt_Cen ,c_name,M_SOC,SO_NAME,ondatewgt=sum (case when CONVERT (nvarchar,M_DATE,111)='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'  then M_FinalWt else 0 end ),todatewgt=sum (case when CONVERT (nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'   then M_FinalWt else 0 end )  from MILL_PUR join Centre on c_code=M_Alt_Cen join Society on SO_CODE=M_SOC where  CONVERT (nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and  M_SOC between " + SocietyFrom + " and " + SocietyTo + " and M_CENTRE between " + CenterFrom + " and " + CenterTo + " and M_CENTRE!=M_Alt_Cen  group by M_SOC,SO_NAME,M_Alt_Cen,c_name order by M_SOC").Tables[0];
        }

        public DataTable GetAcknowledgementList(string Hed ,string TagNoFrom,string TagNoTo,string IssNoFrom,string IssNoTo,DateTime FromDate,DateTime ToDate)
        {
            return get_data_set("SELECT IS_MODE,md_name,categ,Name,IS_VILL,IS_GROW,g_name,g_father,v_name,IS_CENTRE,c_name,IS_NO,IS_DS_DT,is_tag,'Header'='" + Hed + "' from View_AcknowledgementList where is_tag between  " + TagNoFrom + " and " + TagNoTo + " and IS_NO between " + IssNoFrom + " and " + IssNoTo + " and CONVERT (nvarchar,IS_DS_DT,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' order by IS_CENTRE,IS_NO,IS_MODE").Tables[0];
        }

        public DataTable GetATGATE(DateTime FromDate,DateTime ToDate,string SocietyFrom,string SocietyTo ,string CenterFrom,string CenterTo,string Gate)
        {
            return get_data_set("Select CONVERT(char(11),GETDATE(), 103)+CONVERT(char(10),GETDATE() , 8) as CurDate,M_CENTRE ,c_name,M_SOC,SO_NAME,ondatewgt=sum (case when CONVERT (nvarchar,M_DATE,111)='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.Day + "'  then M_FinalWt else 0 end ),todatewgt=sum (case when CONVERT (nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.Day + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.Day + "'   then M_FinalWt else 0 end )  from MILL_PUR join Centre on c_code=M_CENTRE join Society on SO_CODE=M_SOC where  CONVERT (nvarchar,M_DATE,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.Day + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.Day + "' and  M_SOC between " + SocietyFrom + " and " + SocietyTo + " and M_CENTRE between " + CenterFrom + " and " + CenterTo + " and M_CENTRE!=" + Gate + "  group by M_SOC,SO_NAME,M_CENTRE,c_name order by M_SOC").Tables[0];
        }

        public DataTable GetCaneReceipts(DateTime FromDate,DateTime ToDate,string SocietyFrom,string SocietyTo,string CenterFrom,string CenterTo)
        {
            return get_data_set("Select CONVERT(char(11),GETDATE(), 103)+CONVERT(char(10),GETDATE() , 8) as CurDate,tt_center ,c_name,SO_CODE as c_soccd,ondateveh=Sum(case when CONVERT (nvarchar,tt_date,111)='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' then 1 else 0 end),ondatewgt=sum (case when CONVERT (nvarchar,tt_date,111)='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'  then tt_netWeight else 0 end ),todateveh=Sum(case when CONVERT (nvarchar,tt_date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' then 1 else 0 end),todatewgt=sum (case when CONVERT (nvarchar,tt_date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'   then tt_netWeight else 0 end )  from TTare join Centre on c_code=tt_center join Society on SO_CODE=c_soc_cd where CONVERT (nvarchar,tt_date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and c_soc_cd between " + SocietyFrom + " and " + SocietyTo + " and tt_center between " + CenterFrom + " and " + CenterTo + "  group by tt_center,c_name,SO_NAME,SO_CODE").Tables[0];
        }

        public DataTable GetCaneCentreWiseReceipts(string SocietyFrom,string SocietyTo,string CenterFrom,string CenterTo,DateTime FromDate,DateTime ToDate,string Hed)
        {
            return get_data_set("SELECT tt_center,c_name,c_soc_cd,SO_NAME,tt_trans,TR_NAME,tt_gate_pass_no,tt_date,tt_truckno,tt_chalanNo,tt_grossWeight,tt_tareWeight,tt_joonaWeight,ToWeight=(Select Sum(tt_netWeight) from View_CentreReceipts  where CONVERT (nvarchar,tt_date,111)<='" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' and c_soc_cd=e.c_soc_cd and tt_center=e.tt_center),'DateFromTo'='" + FromDate.ToString("dd/MM/yyyy") + "'+'-To-'+'" + ToDate.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "',tt_netWeight from View_CentreReceipts e where c_soc_cd between  " + SocietyFrom + " and " + SocietyTo + " and tt_center between " + CenterFrom + " and " + CenterTo + " and CONVERT (nvarchar,tt_date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' order by tt_chalanNo").Tables[0];
        }

        public DataTable GetCaneCentreTransWiseReceipts(string SocietyFrom,string SocietyTo,string CenterFrom,string CenterTo,DateTime FromDate,DateTime ToDate,string Hed)
        {
            return get_data_set("SELECT tt_center,c_name,c_soc_cd,SO_NAME,tt_trans,TR_NAME,tt_gate_pass_no,tt_date,tt_truckno,tt_chalanNo,tt_grossWeight,tt_tareWeight,tt_joonaWeight,'DateFromTo'='" + FromDate.ToString("dd/MM/yyyy") + "'+'-To-'+'" + ToDate.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "',tt_netWeight from View_CentreReceipts where c_soc_cd between  " + SocietyFrom + " and " + SocietyTo + " and tt_center between " + CenterFrom + " and " + CenterTo + " and CONVERT (nvarchar,tt_date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "'").Tables[0];
        }

        public DataTable GetTransCentWiseSummary(DateTime FromDate,DateTime ToDate,string  Hed,string SocietyFrom,string SocietyTo,string CenterFrom,string CenterTo)
        {
            return get_data_set("SELECT tt_center,isnull(c_tp_rt,0) as c_tp_rt,c_name,c_soc_cd,SO_NAME,tt_trans,TR_NAME,tt_gate_pass_no,tt_date,tt_truckno,tt_chalanNo,tt_grossWeight,tt_tareWeight,tt_joonaWeight,'DateFromTo'='" + FromDate.ToString("dd/MM/yyyy") + "'+'-To-'+'" + ToDate.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "',tt_netWeight from View_CentreReceipts where c_soc_cd between  " + SocietyFrom + " and " + SocietyTo + " and tt_center between " + CenterFrom + " and " + CenterTo + " and CONVERT (nvarchar,tt_date,111) between '" + FromDate.Year + "/" + FromDate.ToString("MM") + "/" + FromDate.ToString("dd") + "' and '" + ToDate.Year + "/" + ToDate.ToString("MM") + "/" + ToDate.ToString("dd") + "' order by tt_trans,tt_center").Tables[0];
        }

        //public DataTable GetTransportWiseORCentreWise(DateTime DateFrom,DateTime DateTo,string Hed,string CentreFrom,string CentreTo,string TransFrom,string TransTo)
        //{
        //    return get_data_set("Select  TR_CODE,TR_NAME,tr_father,c_code,c_name,isnull(c_tp_rt,0)c_tp_rt,SUM(tt_netWeight)wt,AMT=(isnull(c_tp_rt,0)*SUM(tt_netWeight)),(Select isnull(SUM(TD_Amount),0) from Deduction where  TD_Is_Trans=1 and CONVERT(date,TD_Date) between '" + DateFrom.Year + "/" + DateFrom.ToString("MM") + "/" + DateFrom.ToString("dd") + "' and '" + DateTo.Year + "/" + DateTo.ToString("MM") + "/" + DateTo.ToString("dd") + "' and TD_Code=TR_CODE)Ded,'DateFromTo'='" + DateFrom.ToString("dd/MM/yyyy") + "'+'-To-'+'" + DateTo.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "' from TTare join Transporter on TR_CODE=tt_trans join Centre on c_code=tt_center  where   tt_center between " + CentreFrom + " and " + CentreTo + " and   tt_trans between " + TransFrom + " and " + TransTo + "  and CONVERT(nvarchar,tt_date,111) between '" + DateFrom.Year + "/" + DateFrom.ToString("MM") + "/" + DateFrom.ToString("dd") + "' and '" + DateTo.Year + "/" + DateTo.ToString("MM") + "/" + DateTo.ToString("dd") + "'  group by TR_CODE,TR_NAME,tr_father,c_code,c_name,c_tp_rt").Tables[0];
        //}
        public DataTable GetTransportWiseORCentreWise(DateTime DateFrom, DateTime DateTo, string Hed, string CentreFrom, string CentreTo, string TransFrom, string TransTo)
        {
            return get_data_set("Select  TR_CODE,TR_NAME,tr_father,c_code,c_name,isnull(c_tp_rt,0)c_tp_rt,SUM(tt_netWeight)wt,AMT=(isnull(c_tp_rt,0)*SUM(tt_netWeight)),0 Ded,'DateFromTo'='" + DateFrom.ToString("dd/MM/yyyy") + "'+'-To-'+'" + DateTo.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "' from TTare join Transporter on TR_CODE=tt_trans join Centre on c_code=tt_center  where   tt_center between " + CentreFrom + " and " + CentreTo + " and   tt_trans between " + TransFrom + " and " + TransTo + "  and CONVERT(nvarchar,tt_date,111) between '" + DateFrom.Year + "/" + DateFrom.ToString("MM") + "/" + DateFrom.ToString("dd") + "' and '" + DateTo.Year + "/" + DateTo.ToString("MM") + "/" + DateTo.ToString("dd") + "'  group by TR_CODE,TR_NAME,tr_father,c_code,c_name,c_tp_rt").Tables[0];
        }
        public DataTable GetTransportDetails(bool TruckWiseSum,bool Details,DateTime DateFrom,DateTime DateTo,string Hed ,string CentreFrom ,string CentreTo,string TransFrom,string TransTo)
        {
            StringBuilder strb = new StringBuilder();
            if(Details)
            {
                strb.Append("Select tt_truckno,tt_date,tt_netWeight,tt_trans,tr.TR_NAME,tt_center,c.c_name,c.c_tp_rt ,Amt=tt_netWeight*c.c_tp_rt,TT=0,tt_chalanNo,'DateFromTo'='" + DateFrom.ToString("dd/MM/yyyy") + "'+'-To-'+'" + DateTo.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "' From TTare t Join Transporter tr on tr.TR_CODE=t.tt_trans join Centre c on c.c_code=t.tt_center   where   tt_center between " + CentreFrom + " and " + CentreTo + " and   tt_trans between " + TransFrom + " and " + TransTo + "  and CONVERT(nvarchar,tt_date,111) between '" + DateFrom.Year + "/" + DateFrom.ToString("MM") + "/" + DateFrom.ToString("dd") + "' and '" + DateTo.Year + "/" + DateTo.ToString("MM") + "/" + DateTo.ToString("dd") + "'  order by tt_chalanNo,tt_trans,tr.TR_NAME,tt_center");
            }
            else if (TruckWiseSum)
            {
                strb.Append("Select tt_truckno,tt_date,tt_netWeight,tt_trans,tr.TR_NAME,tt_center,c.c_name,c.c_tp_rt ,Amt=tt_netWeight*c.c_tp_rt,TT=1,'DateFromTo'='" + DateFrom.ToString("dd/MM/yyyy") + "'+'-To-'+'" + DateTo.ToString("dd/MM/yyyy") + "','Header'='" + Hed + "' From TTare t Join Transporter tr on tr.TR_CODE=t.tt_trans join Centre c on c.c_code=t.tt_center   where   tt_center between " + CentreFrom + " and " + CentreTo + " and   tt_trans between " + TransFrom + " and " + TransTo + "  and CONVERT(nvarchar,tt_date,111) between '" + DateFrom.Year + "/" + DateFrom.ToString("MM") + "/" + DateFrom.ToString("dd") + "' and '" + DateTo.Year + "/" + DateTo.ToString("MM") + "/" + DateTo.ToString("dd") + "'  order by tt_trans,tr.TR_NAME,tt_center");
            }
            return get_data_set(strb.ToString()).Tables[0];
        }
    }
}
