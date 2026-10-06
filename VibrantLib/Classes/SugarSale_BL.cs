using System.Data;

namespace VibrantLib.Classes
{
    public class SugarSale_BL
    {       
        public DataRow getSugarrate()
        {
            return oracle.OracleDb.get_DataRow("select ISNULL(sr_rate,0) SRATE,Format(getdate(),'dd-Mon-yyyy')DT from sugar_rate where sr_date = CAST(getdate() AS DATE)", Constr.constr);
        }

        public DataRow getGrowerDetails(string vcode, string gcode)
        {
            return oracle.OracleDb.get_DataRow("Select g_soc_cd,So_name,So_paid_upto_dt as Datefrom ,So_last_pay_dt as Dateto,g_lock,g_pay_lock,decode(g_bankcd,999,0,'',0,g_bankcd)as bankcd,g_name ,g_father,RPAD(SUBSTR(g_ADHAR,1,2),length(g_ADHAR)-4,'X')||substr(g_ADHAR,length(g_ADHAR)-3,length(g_ADHAR)) as  g_aadhar_no,G_PHONNO g_mob_number,g_bankcd,g_bankac,(select bnk_name from vib_banks where bnk_code=g_bankcd) as Bnkname,(select BNK_IFSC from vib_banks where bnk_code=g_bankcd) as Ifsccode from VIB_grower ,vib_society where so_code =g_soc_cd and g_vill ='" + vcode + "' and g_code ='" + gcode + "'", Constr.constr);
        }

        public DataRow GetVillage(string vcode)
        {
            return oracle.OracleDb.get_DataRow("select v_NAME from vib_VILLAGE where V_CODE  ='" + vcode + "'", Constr.constr);
        }

        public DataRow GrowerSummary(string vcode, string gcode)
        {
            return oracle.OracleDb.get_DataRow("select count(*) as Pur,sum(m_gross-m_tare-m_joona) as Net ,sum(m_amount)as Amount,sum(M_amount-m_adv_amt) as Balance from vib_mill_pur where m_pay_lock =0  and m_amount > m_adv_amt and m_number not in (select p_mpur_no from vib_payments where p_mpur_no=m_number )  and m_vill ='" + vcode + "'and M_GROW='" + gcode + "'", Constr.constr);
        }

        public DataTable GetGridDataview(string vcode, string gcode)
        {
         return  oracle.OracleDb.get_Table(@"select * from (select row_number()over(order by m_date desc) as Srno,m_centre , m_number,Format(m_date,'dd-Mon-yyyy')as m_date,m_amount,m_adv_amt ,(m_amount-m_adv_amt)  as Bal from vib_mill_pur,vib_grower where m_vill=g_vill and m_grow=g_code and g_pay_lock=0 and m_pay_lock=0 and m_amount > m_adv_amt and m_number not in (select p_mpur_no from vib_payments where p_mpur_no=m_number )  and m_vill ='" + vcode + "'and M_GROW='" + gcode + "' order by m_Date desc, m_number desc ) order by Srno", Constr.constr);
        }

        public DataRow GetFreezDate()
        {
            return oracle.OracleDb.get_DataRow(@"select Con_value as Gatecode,(select prm_value from Pulseparam4 where prm_id =100003) as FreezDate from Weight_param where con_id =8", Constr.constr);
        }

        public DataRow GetAdvanceloand(string vcode, string gcode)
        {
            return oracle.OracleDb.get_DataRow("select ISNULL(sum(m_adv_amt),0)as Purchy_adv from vib_mill_pur ,vib_grower where m_vill=g_vill and m_grow=g_code and g_pay_lock=0 and m_pay_lock=0  and m_amount > m_adv_amt and m_number not in (select p_mpur_no from vib_payments where p_mpur_no=m_number ) and m_vill ='" + vcode + "' and m_grow ='" + gcode + "'", Constr.constr);
        }

        public DataRow GetFactLoan(string vcode, string gcode)
        {
            string ltype = oracle.OracleDb.get_String("select PRM_VALUE from PULSEPARAM3 WHERE PRM_ID IN (100008)", Constr.constr);
            return oracle.OracleDb.get_DataRow("select ISNULL(sum(l_amount-l_loan_r),0)as Loan_amt from vib_loans,vib_loan_type where l_type=lm_code and lm_fact=1 and l_type not in (" + ltype.ToString() + ")  and l_vill ='" + vcode + "' and l_grow ='" + gcode + "'", Constr.constr);
        }

        public DataRow GetSocietyloan(string vcode, string gcode)
        {
            return oracle.OracleDb.get_DataRow("select ISNULL(sum(l_amount-l_loan_r),0)as Loan_amt from vib_loans,vib_loan_type where l_type=lm_code and lm_fact <>1  and l_vill ='" + vcode + "' and l_grow ='" + gcode + "'", Constr.constr);
        }

        public DataRow GetInqueloan(string vcode, string gcode)
        {
            return oracle.OracleDb.get_DataRow("select ISNULL(sum(ad_adv_Paid),0)as Adv_paid_already from vib_advpay_dtl where ad_neft_lotno =0  and ad_vill ='" + vcode + "' and ad_grow ='" + gcode + "'", Constr.constr);
        }

        public DataRow GetSinglePurchyDetails(string pnumber)
        {
            return oracle.OracleDb.get_DataRow(@"select (m_adv_amt) as Advamt,(m_gross-m_tare-m_joona) as Netwt,m_categ as Categ from vib_mill_pur where m_number ='" + pnumber + "'", Constr.constr);
        }

        public DataTable GetGridDataviewFillter(string vcode, string gcode, string number)
        {
            return oracle.OracleDb.get_Dataset(@"select * from (select row_number()over(order by m_date desc) as Srno,m_centre , m_number,Format(m_date,'dd-Mon-yyyy')as m_date,m_amount,m_adv_amt ,(m_amount-m_adv_amt)  as Bal from vib_mill_pur,vib_grower where m_vill=g_vill and m_grow=g_code and g_pay_lock=0 and m_pay_lock=0 and m_amount > m_adv_amt and m_number not in (select p_mpur_no from vib_payments where p_mpur_no=m_number )  and m_vill ='" + vcode + "'and M_GROW='" + gcode + "' and m_number = '" + number + "' order by m_Date desc, m_number desc ) order by Srno", Constr.constr).Tables[0];           
        }

        public string getNextToken()
        {
          return  oracle.OracleDb.get_String("select ISNULL(Max(SUG_token),0)+1 from Sug_bag", Constr.constr);
        }
        
        public int SaveData(string Query)
        {
            return oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
        }

    }
}
