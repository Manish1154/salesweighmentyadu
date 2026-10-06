using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using VibrantLib.utility;
using sql_san;
using System.Windows.Forms;

namespace VibrantLib.Classes
{
    public class Season : comman.Comman
    {
        public Season()
        {
            TableName = "season";
        }
        public DataSet GetSingleRecord(string Id)
        {
            string sql = "";
            if (Id != "")
            {
                sql = "Select s_code, s_name, s_pur_rate, s_dis_rate, s_premium from Season where s_code='" + Id + "'";
            }
            else
            {
                sql = "Select s_code, s_name, s_pur_rate, s_dis_rate, s_premium from Season";
            }
            return get_data_set(sql);


        }
        public DataSet SearchRecord(string code, string Name)
        {
            string sql = "";

            sql = "Select s_code, s_name, s_pur_rate, s_dis_rate, s_premium from Season where isnull(s_code,'') like'" + code.Trim() + "%' and isnull(s_name,'') like'" + Name.Trim() + "%'";
            return get_data_set(sql);


        }
        public void InserData(string Code, string Name, string s_pur_rate, string s_dis_rate, string s_premium)
        {
            //s_code, s_name, s_pur_rate, s_dis_rate, s_premium
            string sql = "";
            sql = "Insert into Season(s_code, s_name, s_pur_rate, s_dis_rate, s_premium)values('" + Code + "','" + Name + "','" + s_pur_rate + "','" + s_dis_rate + "','" + s_premium + "')";
            execute_non_query(sql);

        }
        public void UpdateData(string Code, string Name, string s_pur_rate, string s_dis_rate, string s_premium)
        {

            string sql = "";
            sql = "update Season set s_name='" + Name + "',s_pur_rate='" + s_pur_rate + "', s_dis_rate='" + s_dis_rate + "',s_premium='" + s_premium + "'" + " where s_code='" + Code + "'";
            execute_non_query(sql);
        }
        public void Deletedata(string Code)
        {
            string sql = "";
            sql = "Delete from Season where s_code='" + Code + "'";
            execute_non_query(sql);
        }

        //public string get_Season_Name(string s_code)
        //{
        //    return get_text_data("select s_name from Season  where s_code=@s_code", new SqlParameter("s_code", s_code));
        //}
        public string get_Season_Year()
        {
            return get_text_data("Select top 1 s_StartYear from Season");
        }

        public string GetOnleShiftStartTime()
        {
            return get_text_data("Select S_ShiftStartTime from Season");
        }

        public string get_FactAvgSUp()
        {
            return get_text_data("Select top 1 S_avgsup from Season");
        }

        public string getProductionPercent()
        {
            return get_text_data("Select top 1 s_prod_per from Season");
        }

        public string GetSeasonCartCode()
        {
            return get_text_data("Select S_SetCartCode from Season");
        }

        public string GetCartTokenNo()
        {
            return get_text_data("Select isnull(S_SetCartTokenNo,0) from Season");
        }

        public string GetSeasonYear()
        {
            return get_text_data("Select cast(s_StartYear as varchar)+'-'+cast(s_StartYear+1 as varchar)season from  Season");
        }

        public string GetTokenNo()
        {
            return get_text_data("Select isnull(S_SetTokenNo,0) from Season");
        }

        public string GetSeasonStartdate()
        {
            return oracle.OracleDb.get_String("select S_SeasonStartDate from Season", Constr.constr);
        }

        public string getSeasonGateCode()
        {
            return get_text_data("Select S_SGT_Cd from Season");
        }

        public DataTable getseasonTokenValid()
        {
            return oracle.OracleDb.get_Table("Select S_SetTokValidDay,S_TokValidityOnOff,S_CaneTypeEnb from Season", Constr.constr);
        }

        public string getseasonCTEarly()
        {
            return oracle.OracleDb.get_String("Select S_CTEarly from Season", Constr.constr);
        }

        public string getseasonCTGeneral()
        {
            return oracle.OracleDb.get_String("Select S_CTGeneral from Season", Constr.constr);
        }

        public string getseasonCTRejected()
        {
            return oracle.OracleDb.get_String("Select S_CTRejected from Season", Constr.constr);
        }

        public DataRow getShitStartTime()
        {
            return null;// oracle.OracleDb.get_Dataset("Select S_ShiftStartTime,S_ShiftHour,0 as Time,S_CheDateTime from Season",Constr.constr).Tables[0];
        }

        public DataTable GetShiftStartTimeGateCode()
        {
            return get_data_set("Select S_ShiftStartTime,S_ShiftHour,Time=0,S_SGT_Cd from Season").Tables[0];
        }

        public string getGrossWeightDiff()
        {
            return get_text_data("Select S_SetGrossWtDiff from Season");
        }

        public string getseasonGrossSlipNo()
        {
            return get_text_data("Select isnull(S_SetGrossSlipNo,0) from Season");
        }

        public string getGrossWeightTimeDiff()
        {
            return get_text_data("Select S_SetGrossWtTime from Season");
        }

        public DataTable getNumOfTokenValid()
        {
            return get_data_set("Select S_SetNumTokValid,S_GorValidityOnOff from Season").Tables[0];
        }

        public string GetSeasonTareSlipNo()
        {
            return get_text_data("Select isnull(S_SetTareSlipNo,0) from Season");
        }


        public DataTable GetCentreRate()
        {
            return get_data_set("Select S_CMEarlySMPRate,S_CMEarlyAddRate,S_CMEarlyTotalRate,S_CMGenSMPRate,S_CMGenAddRate,S_CMGenTotRate,S_CMRejSMPRate,S_CMRejAddRate,S_CMRejTotRate from Season").Tables[0];
        }

        public string GetTareWeightTimeDiff()
        {
            return get_text_data("Select S_SetTareWtTime from Season");
        }

        public DataTable GetSeasonCartCodeMillPurNo()
        {
            return get_data_set("Select S_SetCartCode,S_SetMillPurCen from Season").Tables[0];
        }

        public string GeSeasontTruckToken()
        {
            return get_text_data("Select isnull(S_TruckTokenNo,0) from Season");
        }

        public string TruckGatePassNo()
        {
            return get_text_data("Select isnull(S_TruckGatePassNo,0) from Season");
        }

        public string GetTruckGrossWTTimeDiff()
        {
            return get_text_data("Select S_TruckGrossWtTime from Season");
        }

        public string GetUnitName()
        {
            return get_text_data("Select UnitName from unit");
        }

        public string GetTareSlipNo()
        {
            return get_text_data("Select isnull(S_TruckTareSlipNo,0) from Season");
        }

        public string GetTruckTareTime()
        {
            return get_text_data("Select S_TruckTareWtTime from Season");
        }

        public string GetTareWTDiff()
        {
            return get_text_data("Select S_SetTareWtDiff from Season");
        }

        public DataTable GetSeasonDetails()
        {
            return oracle.OracleDb.get_Table("Select * from Season", Constr.constr);
        }

        public bool UpDateShiftStartTimeORShiftHour(DateTime S_CheDateTime, DateTime S_SEASONSTARTDATE, String S_SEASON, String Joona_percent,string PStndValUpdate)
        {
            bool s = false;
            if (oracle.OracleDb.ExecuteNonQuery("Update Season set S_CheDateTime='" + S_CheDateTime.ToString("yyyy/MM/dd HH:mm") + "',S_SEASONSTARTDATE='" + S_SEASONSTARTDATE.ToString("yyyy/MM/dd") + "',S_SEASON='" + S_SEASON + "',Joona_percent='" + Joona_percent + "',PStndValUpdate='"+PStndValUpdate+"' ", Constr.constr) > 0)
            {
                s = true;
            }
            return s;
        }

        public bool SetTokenInfo(string SetTokenNo, string SetTokenValidDay, string SetCartTokenNo, string SetCartCode, string TokValidityOnOff)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_SetTokenNo='" + SetTokenNo + "',S_SetTokValidDay='" + SetTokenValidDay + "',S_SetCartTokenNo='" + SetCartTokenNo + "',S_SetCartCode='" + SetCartCode + "',S_TokValidityOnOff='" + TokValidityOnOff + "'"))
            {
                s = true;
            }
            return s;
        }

        public bool SetGrossInfo(string SetGrossSlipNo, string SetNumOfTokValid, string GroValidityOnOff, string SetGrossWTTime, string SetGrossWtDiff)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_SetGrossSlipNo='" + SetGrossSlipNo + "',S_SetNumTokValid='" + SetNumOfTokValid + "',S_GorValidityOnOff='" + GroValidityOnOff + "' , S_SetGrossWtTime='" + SetGrossWTTime + "' , S_SetGrossWtDiff='" + SetGrossWtDiff + "'"))
            {
                s = true;
            }
            return s;
        }

        public bool SetTareInfo(string SetTareSlipNo, string SetCartTareSlipNo, string SetNumOfGrossSlipVali, string SetTareValidOnOff, string SetTareWTTime, string SetTareWtDiff)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_SetTareSlipNo='" + SetTareSlipNo + "', S_SetCartTareSlipNo='" + SetCartTareSlipNo + "' ,S_SetNumGSlipValid='" + SetNumOfGrossSlipVali + "',S_TareValidOnOff='" + SetTareValidOnOff + "' , S_SetTareWtTime='" + SetTareWTTime + "' , S_SetTareWtDiff='" + SetTareWtDiff + "'"))
            {
                s = true;
            }
            return s;
        }

        public bool SetCentreRate(string CMEarlySMP, string CMEarlyADD, string CMEarlyTotal, string CMGeneralSMP, string CMGeneralADD, string CMGeneralTotal, string CMRejSMP, string CMRejADD, string CMRejTotal)
        {
            bool s = false;
            if (execute_non_query("UPdate Season set S_CMEarlySMPRate='" + CMEarlySMP + "',S_CMEarlyAddRate='" + CMEarlyADD + "',S_CMEarlyTotalRate='" + CMEarlyTotal + "',S_CMGenSMPRate='" + CMGeneralSMP + "',S_CMGenAddRate='" + CMGeneralADD + "',S_CMGenTotRate='" + CMGeneralTotal + "',S_CMRejSMPRate='" + CMRejSMP + "',S_CMRejAddRate='" + CMRejADD + "',S_CMRejTotRate='" + CMRejTotal + "'"))
            {
                s = true;
            }
            return s;
        }

        public bool SetGateRate(string GMEarlySMP, string GMEarlyADD, string GMEarlyTotal, string GMGeneralSMP, string GMGeneralADD, string GMGeneralTotal, string GMRejSMP, string GMRejADD, string GMRejTotal)
        {
            bool s = false;
            if (execute_non_query("UPdate Season set S_GMEarlySMPRate='" + GMEarlySMP + "',S_GMEarlyAddRate='" + GMEarlyADD + "',S_GMEarlyTotRate='" + GMEarlyTotal + "',S_GMGenSMPRate='" + GMGeneralSMP + "',S_GMGenAddRate='" + GMGeneralADD + "',S_GMGenTotRate='" + GMGeneralTotal + "',S_GMRejSMPRate='" + GMRejSMP + "',S_GMRejAddRate='" + GMRejADD + "',S_GMRejTotRate='" + GMRejTotal + "'"))
            {
                s = true;
            }
            return s;
        }

        public bool SetCaneType(string Early, string General, string Rejected)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_CTEarly='" + Early.Trim() + "',S_CTGeneral='" + General.Trim() + "',S_CTRejected='" + Rejected.Trim() + "'"))
            {
                s = true;
            }
            return s;
        }

        public bool SetSeasonStartDate(string Date)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_SeasonStartDate='" + Date + "'"))
            {
                s = true;
            }
            return s;
        }

        public bool SetTruckTokenNo(string TruckTokenNo)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_TruckTokenNo='" + TruckTokenNo + "'"))
            {
                s = true;
            }
            return s;
        }

        public bool SetTruckGrossSlipNoandWtTime(string SetGrossSlipNo, string SetGrossWTTime)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_TruckGatePassNo='" + SetGrossSlipNo + "',S_TruckGrossWtTime='" + SetGrossWTTime + "'"))
            {
                s = true;
            }
            return s;
        }

        public bool SetTruckTareSlipNoandWTTime(string SetTareSlipNo, string SetTareWTTime)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_TruckTareSlipNo='" + SetTareSlipNo + "',S_TruckTareWtTime='" + SetTareWTTime + "'"))
            {
                s = true;
            }
            return s;
        }

        public bool SetUnitName(string UnitName)
        {
            bool s = false;
            if (oracle.OracleDb.ExecuteNonQuery("Update Season set UnitName='" + UnitName + "'", Constr.constr) > 0)
            {
                s = true;
            }
            return s;
        }

        public bool SetPrintPurchy(string PrintPurchy)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_Print_Purchy_Flag=" + PrintPurchy + ""))
            {
                s = true;
            }
            return s;
        }

        public bool SetIVRSQSMSWEBSIT(string IVRSNO, string QSMS, string WebSite)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_IvrsNo='" + IVRSNO + "',S_QmsNo='" + QSMS + "',S_website='" + WebSite + "'"))
            {
                s = true;
            }
            return s;
        }

        public bool SetDateChangeTime(string DateChangeTime)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_CheDateTime='" + DateChangeTime + "'"))
            {
                s = true;
            }
            return s;
        }

        public bool SetImagePatch(string S_IMGPATH, string S_URLID, string S_URLPass)
        {
            bool s = false;
            if (oracle.OracleDb.ExecuteNonQuery("Update Season set S_IMGPATH='" + S_IMGPATH + "',S_URLID='" + S_URLID + "',S_URLPass='" + S_URLPass + "'", Constr.constr) > 0)
            {
                s = true;
            }
            return s;
        }
        public bool SetRate(string UP_SMP_EARLY_RATE, string UP_TOT_EARLY_RATE, string UP_SMP_GENERAL_RATE, string UP_TOT_GENERAL_RATE, string UP_SMP_REJECTED_RATE, string UP_TOT_REJECTED_RATE)
        {
            bool s = false;
            if (oracle.OracleDb.ExecuteNonQuery("Update Season set UP_SMP_EARLY_RATE='" + UP_SMP_EARLY_RATE + "',UP_TOT_EARLY_RATE='" + UP_TOT_EARLY_RATE + "',UP_SMP_GENERAL_RATE='" + UP_SMP_GENERAL_RATE + "',UP_TOT_GENERAL_RATE='" + UP_TOT_GENERAL_RATE + "',UP_SMP_REJECTED_RATE='" + UP_SMP_REJECTED_RATE + "',UP_TOT_REJECTED_RATE='" + UP_TOT_REJECTED_RATE + "'", Constr.constr) > 0)
            {
                s = true;
            }
            return s;
        }

        public bool SetBillaHour(string BillaHour)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_BillaHour='" + BillaHour + "'"))
            {
                s = true;
            }
            return s;
        }

        public bool SetCaneTypeEnableTrueFalse(string Value)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_CaneTypeEnb=" + Value + "s"))
            {
                s = true;
            }
            return s;
        }

        public bool SetMillPurCentreWise(string Value)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_SetMillPurCen=" + Value + ""))
            {
                s = true;
            }
            return s;
        }

        public bool SetGateCode(string GateCode)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_SGT_Cd=" + GateCode + ""))
            {
                s = true;
            }
            return s;
        }

        public bool SetKantaOnIndentNo(string KantaNo, string User, string IndentNo)
        {
            bool s = false;
            if (execute_non_query("update Token set T_KattaNo='" + KantaNo + "',T_up_by='" + User + "',T_UP_Date=getdate() where T_IndentNo='" + IndentNo + "'"))
            {
                s = true;
            }
            return s;
        }

        public string ValidIndentNo(string IndentNo)
        {
            string s = get_text_data("Select 1 from Token where T_IndentNo=" + IndentNo + "");
            return s;
        }

        public bool SetVoucherInfo(string SetVoucherOpPayDate, string VoucherOpTillDate, string VoucherPassword)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_Voucher_OpPayDate='" + SetVoucherOpPayDate + "',S_Voucher_OpPayTillDate='" + VoucherOpTillDate + "',S_Voucher_Pass='" + VoucherPassword + "'"))
            {
                s = true;
            }
            return s;
        }

        public bool SetCardSetting(bool ModeWise, bool CategoryWise)
        {
            bool s = false; string c = "0";
            if (CategoryWise)
            {
                c = "1";
            }
            if (execute_non_query("Update Season set S_CardSetting=" + c + " "))
            {
                s = true;
            }
            return s;
        }

        public bool SetStartWeighmentSetting(bool Vehicle, bool Card)
        {
            bool s = false; string c = "0";
            if (Card)
            {
                c = "1";
            }
            if (execute_non_query("Update Season set S_VehicleSetting=" + c + " "))
            {
                s = true;
            }
            return s;
        }

        public bool SetCardNoOnorOff(string a)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_VehicleSetting=" + a + " "))
            {
                s = true;
            }
            return s;
        }

        public bool SetKantaNoOnorOff(string a)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_KantaNoValidation=" + a + " "))
            {
                s = true;
            }
            return s;
        }

        public bool SetKantaSettingModeORGateCenBodWise(string a)
        {
            bool s = false;
            if (execute_non_query("Update Season set S_KantaSetting=" + a + " "))
            {
                s = true;
            }
            return s;
        }

        public DataTable getUnitNameCurDate()
        {
            return get_data_set("Select UnitName,CONVERT(char(11),GETDATE(), 103)+CONVERT(char(10),GETDATE() , 8) as CurDate from Unit").Tables[0];
        }

        public DataTable GetSeasonStartDateGateCode()
        {
            return get_data_set("Select  CONVERT(char(11),S_SeasonStartDate, 120) as CropDate,S_SGT_Cd from Season").Tables[0];
        }

        public DataTable GetUnitNameCruntSeason()
        {
            return get_data_set("Select UnitName , CONVERT(char(11),GETDATE(), 103)+CONVERT(char(10),GETDATE() , 8) as CurDate ,CONVERT(nvarchar,GETDATE(), 111) as Season from Unit").Tables[0];
        }

        public DataTable GetCardSetting()
        {
            return oracle.OracleDb.get_Table("Select S_CardSetting,S_CardNoValidation,S_KantaSetting from Season", Constr.constr);
        }

        public string GetCardNoSetting()
        {
            return get_text_data("Select S_CardNoValidation from Season");
        }

        public string GetVehicleSetting()
        {
            return get_text_data("Select S_VehicleSetting from Season");
        }

        public DataTable KantaANDVehicleValidationONOFF()
        {
            return get_data_set("Select S_VehicleSetting,S_KantaNoValidation from Season").Tables[0];
        }

        public string GetKantaSettingModeORGateCentBordWise()
        {
            return get_text_data("Select S_KantaSetting from Season");
        }

        #region new code

        private List<int> VersionToArray(string softwareversion)
        {
            List<int> versionlist = new List<int>();
            string[] versionparts = softwareversion.Split('.');
            foreach (string versionpart in versionparts)
            {
                int part = Convert.ToInt32(versionpart);
                versionlist.Add(part);
            }
            return versionlist;
        }
        public bool IsHigherVersion(string softwareversion)
        {
            try
            {
                string databaseversion = get_text_data("select S_softwarevertion from Season");
                if (databaseversion != null && databaseversion != "")
                {
                    if (softwareversion == databaseversion)
                    {
                        return true;
                    }
                    else
                    {
                        List<int> dbversion = VersionToArray(databaseversion);
                        List<int> softversion = VersionToArray(softwareversion);
                        for (int i = 0; i < 4; i++)
                        {
                            if (dbversion[i] != softversion[i])
                            {
                                if (softversion[i] > dbversion[i])
                                {
                                    return true;

                                }
                            }
                        }
                        return false;
                    }
                }
                else
                {
                    utility.utility.LibraryErrorMsg = "Version Not set in Database";
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

        }



        public bool UpdateSoftwareVersion(string softwareversion)
        {
            try
            {

                data.Clear();
                data.Add("S_softwarevertion", softwareversion);
                if (update())
                {
                    return true;
                }
                else
                {
                    utility.utility.LibraryErrorMsg = "Software Version not updated";
                    return false;
                }

            }
            catch (Exception ex)
            {
                utility.utility.LibraryErrorMsg = ex.Message;
                return false;
            }
        }

        #endregion

        public void ExecuteInitQuery(string query)
        {
            try
            {
                execute_non_query(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Init query Execution error=" + ex.Message);

            }
        }

        public string getTokenKantaFlg()
        {
            return get_text_data("Select s_tokenflg from Season");
        }


    }
}
