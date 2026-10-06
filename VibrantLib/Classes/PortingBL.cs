using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
    public class PortingBL
    {
        public void InsertDataInTemp(string VIB_FACT_NAME, string VIB_SOCIETY_NAME, string VIB_VILL_NAME, string VIB_GRW_NAME, string VIB_FATH_NAME, string VIB_BANK_NAME, string VIB_BRANCK_NAME, string VIB_SUPPLY_NAME, string VIB_CENTRE_NAME, string VIB_PURCHY_NUMBER, string VIB_SOC_CODE, string VIB_GRW_VILL, string VIB_GRW_CODE, string VIB_UNIQUE_CODE, string VIB_BNK_CODE, string VIB_IFSC_CODE, string VIB_BANK_ACCOUNT, string VIB_CATEG_PURCHYT, string VIB_CATEG_NAME, string VIB_SUP_MODE, string VIB_MODE_WT, string VIB_CENTRE_CODE, string VIB_ISSUE_TYPE, string VIB_ISSUE_TYPE_NAME, string VIB_CAL_NO, string VIB_FTN_NO, string VIB_COL_NO, string VIB_LONEE_FLAG, string VIB_ISSUE_DATE, string VIB_DEL_DATE, string VIB_STATUS_PURCHY, string VIB_STATUS_PURCHY_NAME)
        {
            string Query = "INSERT INTO VIB_ISSUED_PORTING(VIB_FACT_NAME,         VIB_SOCIETY_NAME,                     VIB_VILL_NAME,           VIB_GRW_NAME,           VIB_FATH_NAME,            VIB_BANK_NAME,            VIB_BRANCK_NAME,             VIB_SUPPLY_NAME,           VIB_CENTRE_NAME,            VIB_PURCHY_NUMBER,            VIB_SOC_CODE,            VIB_GRW_VILL,            VIB_GRW_CODE,            VIB_UNIQUE_CODE,            VIB_BNK_CODE,            VIB_IFSC_CODE,            VIB_BANK_ACCOUNT,             VIB_CATEG_PURCHYT,           VIB_CATEG_NAME,            VIB_SUP_MODE,            VIB_MODE_WT,            VIB_CENTRE_CODE,            VIB_ISSUE_TYPE,             VIB_ISSUE_TYPE_NAME,           VIB_CAL_NO,            VIB_FTN_NO,            VIB_COL_NO,            VIB_LONEE_FLAG,             VIB_ISSUE_DATE,           VIB_DEL_DATE,            VIB_STATUS_PURCHY,            VIB_STATUS_PURCHY_NAME,                  VIB_NODE_NAME,   VIB_SYS_DT_TM,  VIB_UPDATE_FLG,VIB_USER)" +
                                                  " VALUES('" + VIB_FACT_NAME + "','" + VIB_SOCIETY_NAME + "',   '" + VIB_VILL_NAME + "',  '" + VIB_GRW_NAME + "',  '" + VIB_FATH_NAME + "',   '" + VIB_BANK_NAME + "',   '" + VIB_BRANCK_NAME + "',   '" + VIB_SUPPLY_NAME + "',   '" + VIB_CENTRE_NAME + "',   '" + VIB_PURCHY_NUMBER + "',   '" + VIB_SOC_CODE + "',   '" + VIB_GRW_VILL + "',   '" + VIB_GRW_CODE + "',   '" + VIB_UNIQUE_CODE + "',   '" + VIB_BNK_CODE + "',   '" + VIB_IFSC_CODE + "',   '" + VIB_BANK_ACCOUNT + "',   '" + VIB_CATEG_PURCHYT + "',   '" + VIB_CATEG_NAME + "',   '" + VIB_SUP_MODE + "',   '" + VIB_MODE_WT + "',   '" + VIB_CENTRE_CODE + "',   '" + VIB_ISSUE_TYPE + "',   '" + VIB_ISSUE_TYPE_NAME + "',   '" + VIB_CAL_NO + "',   '" + VIB_FTN_NO + "',   '" + VIB_COL_NO + "',   '" + VIB_LONEE_FLAG + "',   '" + VIB_ISSUE_DATE + "',   '" + VIB_DEL_DATE + "',   '" + VIB_STATUS_PURCHY + "',   '" + VIB_STATUS_PURCHY_NAME + "',   '" + GWControl.HostName + "',   getdate(),  0,'" + Constr.currentuser + "')";
            oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
        }
        public void ResetData()
        {
            if (GWControl.IMP_DELETE_LOG == 1)
            {
                string Query = "DELETE  FROM VIB_ISSUED_PORTING WHERE VIB_NODE_NAME='" + GWControl.HostName + "'";
                oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
            }
        }
        public DataSet GetIssuePortingFV()
        {
            string Query = "select VIB_PURCHY_NUMBER,VIB_DEL_DATE from VIB_ISSUED_PORTING";            
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }
        public DataSet GetSocMaster()
        {
            string Query = "";
            if (GWControl.IMP_DELETE_LOG == 1)
            {
                Query = "Select SO_CU_CODE,SO_NAME FROM vib_Society where SO_CU_CODE in(select VIB_SOC_CODE  FROM VIB_ISSUED_PORTING WHERE VIB_NODE_NAME='" + GWControl.HostName + "' ) ";
            }
            else
            {
                Query = "Select SO_CU_CODE,SO_NAME FROM vib_Society where SO_CU_CODE in(select VIB_SOC_CODE  FROM VIB_ISSUED_PORTING WHERE VIB_UPDATE_FLG=0  ) ";
            }
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }
        public string GetSocByCU(string SO_CU_CODE)
        {
            string Query = "Select SO_CODE FROM vib_Society where SO_CU_CODE='" + SO_CU_CODE + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }

        public DataSet GetDataFromTemp(string Soc)
        {
            string Query = "";
            if (GWControl.IMP_DELETE_LOG == 1)
            {
                Query = "select *  FROM VIB_ISSUED_PORTING WHERE VIB_UPDATE_FLG='0' AND VIB_SOC_CODE='" + Soc + "' and  VIB_NODE_NAME='" + GWControl.HostName + "' ";
            }
            else
            {
                Query = "select *  FROM VIB_ISSUED_PORTING WHERE VIB_UPDATE_FLG='0' AND VIB_SOC_CODE='" + Soc + "' ";
            }
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }
        public void InsertIssued(string VIB_PURCHY_NUMBER, int VIB_SOC_CODE, string VIB_GRW_VILL, string VIB_GRW_CODE, string VIB_CATEG_PURCHYT, string VIB_SUP_MODE, string VIB_CENTRE_CODE, string VIB_ISSUE_TYPE, string VIB_CAL_NO, string VIB_FTN_NO, string VIB_COL_NO, string VIB_LONEE_FLAG, DateTime VIB_ISSUE_DATE, DateTime VIB_DEL_DATE, string VIB_STATUS_PURCHY, string VIB_STATUS_PURCHY_NAME, int Reval, int indsrno)
        {
            string Query = "";
            if (GWControl.FACTORY_CODE == 50 || GWControl.FACTORY_CODE == 51 || GWControl.FACTORY_CODE == 52)
            {
                if (VIB_CATEG_PURCHYT == "21") { VIB_CATEG_PURCHYT = "31"; }
                else if (VIB_CATEG_PURCHYT == "22") { VIB_CATEG_PURCHYT = "32"; }
                else if (VIB_CATEG_PURCHYT == "23") { VIB_CATEG_PURCHYT = "33"; }
                else if (VIB_CATEG_PURCHYT == "31") { VIB_CATEG_PURCHYT = "35"; }
                else if (VIB_CATEG_PURCHYT == "32") { VIB_CATEG_PURCHYT = "35"; }
                else if (VIB_CATEG_PURCHYT == "33") { VIB_CATEG_PURCHYT = "36"; }
                string is_alt_cn = oracle.OracleDb.get_String("Select c_alt_code from vib_centre where c_code=" + VIB_CENTRE_CODE + "", Constr.constr);
                Query = "INSERT INTO VIB_IMP_ISSUED(                     IS_NO,                IS_VILL,           IS_GROW,                     IS_CATEG,              IS_FTN,               IS_COL,                IS_MODE,               IS_CENTRE,                 IS_STATUS,                                            IS_IS_DT,                                         IS_DS_DT,                  IS_TYPE,           IS_CAL_NO,                  IS_SOC,IS_REVAL,IS_INDSR,IS_USER,is_alt_cn)" +
                                                  " VALUES('" + VIB_PURCHY_NUMBER + "',  '" + VIB_GRW_VILL + "','" + VIB_GRW_CODE + "',  '" + VIB_CATEG_PURCHYT + "',  '" + VIB_FTN_NO + "',  '" + VIB_COL_NO + "',  '" + VIB_SUP_MODE + "',  '" + VIB_CENTRE_CODE + "',  '" + VIB_STATUS_PURCHY + "',    '" + VIB_ISSUE_DATE.ToString("dd-MMM-yyyy") + "',  '" + VIB_DEL_DATE.ToString("dd-MMM-yyyy") + "', '" + VIB_ISSUE_TYPE + "',  '" + VIB_CAL_NO + "',   '" + VIB_SOC_CODE + "','" + Reval + "','" + indsrno + "','" + Constr.currentuser + "','" + is_alt_cn + "')";
            }
            else if (GWControl.FACTORY_CODE == 54)
            {
                string is_alt_cn = oracle.OracleDb.get_String("Select v_cnt_cd  from vib_Village where v_code=" + VIB_GRW_VILL + "", Constr.constr);
                Query = "INSERT INTO VIB_IMP_ISSUED(                     IS_NO,                IS_VILL,           IS_GROW,                     IS_CATEG,              IS_FTN,               IS_COL,                IS_MODE,               IS_CENTRE,                 IS_STATUS,                                            IS_IS_DT,                                         IS_DS_DT,                  IS_TYPE,           IS_CAL_NO,                  IS_SOC,IS_REVAL,IS_INDSR,IS_USER,is_alt_cn)" +
                                                  " VALUES('" + VIB_PURCHY_NUMBER + "',  '" + VIB_GRW_VILL + "','" + VIB_GRW_CODE + "',  '" + VIB_CATEG_PURCHYT + "',  '" + VIB_FTN_NO + "',  '" + VIB_COL_NO + "',  '" + VIB_SUP_MODE + "',  '" + VIB_CENTRE_CODE + "',  '" + VIB_STATUS_PURCHY + "',    '" + VIB_ISSUE_DATE.ToString("dd-MMM-yyyy") + "',  '" + VIB_DEL_DATE.ToString("dd-MMM-yyyy") + "', '" + VIB_ISSUE_TYPE + "',  '" + VIB_CAL_NO + "',   '" + VIB_SOC_CODE + "','" + Reval + "','" + indsrno + "','" + Constr.currentuser + "','" + is_alt_cn + "')";
            }
            else
            {
                Query = "INSERT INTO VIB_IMP_ISSUED(                     IS_NO,                IS_VILL,           IS_GROW,                     IS_CATEG,              IS_FTN,               IS_COL,                IS_MODE,               IS_CENTRE,                 IS_STATUS,                                            IS_IS_DT,                                         IS_DS_DT,                  IS_TYPE,           IS_CAL_NO,                  IS_SOC,IS_REVAL,IS_INDSR,IS_USER)" +
                                              " VALUES('" + VIB_PURCHY_NUMBER + "',  '" + VIB_GRW_VILL + "','" + VIB_GRW_CODE + "',  '" + VIB_CATEG_PURCHYT + "',  '" + VIB_FTN_NO + "',  '" + VIB_COL_NO + "',  '" + VIB_SUP_MODE + "',  '" + VIB_CENTRE_CODE + "',  '" + VIB_STATUS_PURCHY + "',    '" + VIB_ISSUE_DATE.ToString("dd-MMM-yyyy") + "',  '" + VIB_DEL_DATE.ToString("dd-MMM-yyyy") + "', '" + VIB_ISSUE_TYPE + "',  '" + VIB_CAL_NO + "',   '" + VIB_SOC_CODE + "','" + Reval + "','" + indsrno + "','" + Constr.currentuser + "')";
            }             
            oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
        }
        public int UpdateUPDATE_FLG(string VIB_PURCHY_NUMBER,string FLG)
        {
            string Query = "Update VIB_ISSUED_PORTING set VIB_UPDATE_FLG='"+ FLG + "' where VIB_PURCHY_NUMBER='" + VIB_PURCHY_NUMBER + "' ";
            return oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
        }
        public DataRow GetIssued(string IS_NO)
        {
            string Query = "select IS_NO,IS_VILL,IS_GROW,IS_REVAL,IS_IS_DT,IS_DS_DT,IS_OLDNO,IS_STATUS   FROM VIB_IMP_ISSUED WHERE IS_NO='" + IS_NO + "'";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }
        public DataRow GetGrower(string Vill, string Grow)
        {
            string Query = "SELECT G_VILL,G_CODE,G_NAME, G_FATHER, G_SOC_CD, G_CNT_CD, G_MODE, G_YR_MEM, G_ALT_CN, G_SOC_MEM, G_PHONE, G_UNIQUE_CODE, G_ADHAR_NO,G_REMARK, G_ENT_DATE,G_LOCK FROM VIB_grower WHERE G_VILL='" + Vill + "' AND G_CODE='" + Grow + "'";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }
        public DataTable GetGrower()
        {
            string Query = "SELECT G_VILL,G_CODE,G_NAME, G_FATHER, G_MODE,G_ALT_CN, G_UNIQUE_CODE,G_LOCK FROM VIB_grower";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }


        public void InsertGrower(string G_VILL, string G_CODE, string g_nAME, string G_FATHER, string G_SOC_CD, string G_CNT_CD, string G_MODE, string G_YR_MEM, string G_ALT_CN, string G_UNIQUE_CODE)
        {
            if (GWControl.GROWER_NAME_OR_FATHER_NAME>0)
            {
                if (g_nAME.Length > GWControl.GROWER_NAME_OR_FATHER_NAME)
                {
                    g_nAME = g_nAME.Substring(0, GWControl.GROWER_NAME_OR_FATHER_NAME);
                }
                if (G_FATHER.Length > GWControl.GROWER_NAME_OR_FATHER_NAME)
                {
                    G_FATHER = G_FATHER.Substring(0, GWControl.GROWER_NAME_OR_FATHER_NAME);
                }
            }
            string Query = @"insert into VIB_grower (G_VILL, G_CODE, g_nAME, G_FATHER, G_SOC_CD, G_CNT_CD,G_MODE, G_YR_MEM, G_ALT_CN, G_SOC_MEM, g_phone, G_UNIQUE_CODE, G_ADHAR_NO,g_remark,g_ent_date )
                                          values('" + G_VILL + "', '" + G_CODE + "', '" + g_nAME + "', '" + G_FATHER + "', '" + G_SOC_CD + "', '" + G_CNT_CD + "', '" + G_MODE + "', '" + G_YR_MEM + "', '" + G_ALT_CN + "', '1', '0', '" + G_UNIQUE_CODE + "', '0', 'Add By progarm. Issued'+getdate(),  getdate()) ";
            oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
        }
        public void UpdateGrower(string Village, string Grower, string Column, string StringValue)
        {
            string Query = @"Update  VIB_grower set " + Column + "='" + StringValue + "' where G_VILL='" + Village + "' and G_CODE='" + Grower + "'";
            oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
        }

        public DataRow GetVillage(string Vill)
        {
            string Query = "select V_CODE,V_ALLOTED FROM VIB_VILLAGE WHERE V_CODE='" + Vill + "'";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }
        public DataTable GetVillage()
        {
            string Query = "select V_CODE,V_ALLOTED,V_CNT_CD FROM VIB_VILLAGE";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }

        public DataRow GetMode(string Mode)
        {
            string Query = "select MD_CODE,MD_NAME,MD_AGENCY_CODE FROM VIB_MODES WHERE MD_AGENCY_CODE='" + Mode + "'";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }
        public DataTable GetMode()
        {
            string Query = "select MD_CODE,MD_NAME,MD_AGENCY_CODE FROM VIB_MODES";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }

        public DataRow GetCentre(string Code)
        {
            string Query = "select C_CODE,C_CENTALLOTED FROM VIB_CENTRE WHERE C_CODE='" + Code + "'";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }
        public DataTable GetCentre()
        {
            string Query = "select C_CODE,C_CENTALLOTED FROM VIB_CENTRE";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }
        public int UpdateIssued(string IS_NO)
        {
            string NewISno = oracle.OracleDb.get_String("SELECT ISNULL(MAX(IS_NO),0)+1 FROM VIB_IMP_ISSUED WHERE IS_NO<500000", Constr.constr);
            string Query = "Update VIB_IMP_ISSUED set IS_NO='" + NewISno + "',IS_STATUS=9,IS_OLDNO='" + IS_NO + "' where IS_NO='" + IS_NO + "' ";
            return oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);

        }
        public void AddInLogTable(string PurchyNo, string Remark)
        {
            string Query = "INSERT INTO VIB_ISSUED_LOG(VIB_FACT_NAME,VIB_SOCIETY_NAME,VIB_VILL_NAME,VIB_GRW_NAME,VIB_FATH_NAME,VIB_BANK_NAME,VIB_BRANCK_NAME,VIB_SUPPLY_NAME,VIB_CENTRE_NAME,VIB_PURCHY_NUMBER,VIB_SOC_CODE,VIB_GRW_VILL,VIB_GRW_CODE,VIB_UNIQUE_CODE,VIB_BNK_CODE,VIB_IFSC_CODE,VIB_BANK_ACCOUNT,VIB_CATEG_PURCHYT,VIB_CATEG_NAME,VIB_SUP_MODE,VIB_MODE_WT,VIB_CENTRE_CODE,VIB_ISSUE_TYPE,VIB_ISSUE_TYPE_NAME,VIB_CAL_NO,VIB_FTN_NO,VIB_COL_NO,VIB_LONEE_FLAG,VIB_ISSUE_DATE,VIB_DEL_DATE,VIB_STATUS_PURCHY,VIB_STATUS_PURCHY_NAME,VIB_REMARK,VIB_DATETIME,VIB_NODE,VIB_USER)" +
                                                "Select VIB_FACT_NAME,VIB_SOCIETY_NAME,VIB_VILL_NAME,VIB_GRW_NAME,VIB_FATH_NAME,VIB_BANK_NAME,VIB_BRANCK_NAME,VIB_SUPPLY_NAME,VIB_CENTRE_NAME,VIB_PURCHY_NUMBER,VIB_SOC_CODE,VIB_GRW_VILL,VIB_GRW_CODE,VIB_UNIQUE_CODE,VIB_BNK_CODE,VIB_IFSC_CODE,VIB_BANK_ACCOUNT,VIB_CATEG_PURCHYT,VIB_CATEG_NAME,VIB_SUP_MODE,VIB_MODE_WT,VIB_CENTRE_CODE,VIB_ISSUE_TYPE,VIB_ISSUE_TYPE_NAME,VIB_CAL_NO,VIB_FTN_NO,VIB_COL_NO,VIB_LONEE_FLAG,VIB_ISSUE_DATE,VIB_DEL_DATE,VIB_STATUS_PURCHY,VIB_STATUS_PURCHY_NAME,'" + Remark + "',getdate(),'" + GWControl.HostName + "','" + Constr.currentuser + "' FROM VIB_ISSUED_PORTING WHERE   VIB_NODE_NAME='" + GWControl.HostName + "' AND VIB_PURCHY_NUMBER='" + PurchyNo + "'";
            oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
        }

    }


}
