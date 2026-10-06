using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Classes.Weighment;

namespace CaneDevelopment.Report
{
    public partial class HCrusingReport : SForm
    {
        decimal Cavg = 0, tsavg = 0, tmavg = 0, tlavg = 0, cntavg = 0, totalPavgbi = 0, totalPavgup = 0;
        int totalPnobi = 0, totalPnoup = 0;
        bool IsReferesh = false;
        WReport objWR = new WReport();
        Alignment alig = new Alignment();
        public HCrusingReport()
        {
            InitializeComponent();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        string getdt = "";
        int _time = 0;
        int _gettime = 0;
        private void HourlyCrusingReport_Load(object sender, EventArgs e)
        {
            //GetFormat();
            //GetReportdt();
            //GetData();
            timer1.Start();

        }
        private void getqty()
        {
            DataTable dt = objWR.getTOTALqty(getdt);
            int totalcentre; decimal centreqty;
            int.TryParse(dt.Rows[0]["Totalcentre"].ToString(), out totalcentre);
            txtnoofcntop.Text = totalcentre.ToString("0");
            decimal.TryParse(dt.Rows[0]["Centreqty"].ToString(), out centreqty);
            txtcentreqty.Text = centreqty.ToString("0.00");
            txtnooftruck.Text = OracleDb.get_String("select COUNT(M_MODE) AS TRUCKS from vib_mill_pur WHERE M_centre!=100 and M_MODE =5 and CAST(m_date AS DATE)<='" + getdt + "'", Constr.constr);
            if (txtnooftruck.Text == "")
            {
                txtnooftruck.Text = "0";
            }
        }
        private void GetReportdt()
        {
            //string time = OracleDb.get_String(@"select prm_value from pulseparam1 where prm_id in (100025)");
            string time = OracleDb.get_String(@"select CAST(Format(s_chedatetime,'hhmm')AS INT) DatechangTime from season", Constr.constr);
            int.TryParse(time.ToString(), out _time);
            string gettime = OracleDb.get_String(@"select Format(GETDATE(),'HHmm')", Constr.constr);
            int.TryParse(gettime, out _gettime);
            if (_gettime < _time)
            {
                getdt = OracleDb.get_String(@"select Format(GETDATE()-1,'dd-MM-yyyy')", Constr.constr);
            }
            else
            {
                getdt = OracleDb.get_String(@"select Format(GETDATE(),'dd-MM-yyyy')", Constr.constr);
            }
            dateTimePicker1.Value = Convert.ToDateTime(getdt); ;

        }

        private void GetData()
        {
            getqty();
            GetFormat();
            GettodayCrush();
            GetYardbalance();
            GetGross();
            GetondateCrush();
            GethourlyData(getdt);
        }
        private void GetYardbalance()
        {
            int _yardtotal = 0, yardtotal = 0, noofcartup = 0, nooftrollyup = 0, nooftrollymup = 0, nooftrollylup = 0, noofcartbi = 0, nooftrolleybi = 0, nooftrolleymbi = 0, nooftrolleylbi = 0;
            decimal avgvalue = 0, totalavg = 0, upcart = 0, uptrolley = 0, uptrolleym = 0, uptrolleyl = 0, bicart = 0, bitrolley = 0, bitrolleym = 0, bitrolleyl = 0;
            DataTable dt = objWR.GetYardbalanceupdated();
            if (dt.Rows.Count > 0)
            {
                for (int a = 0; a < dt.Rows.Count; a++)
                {
                    int gsoccd;
                    int.TryParse(dt.Rows[0]["g_soc_cd"].ToString(), out gsoccd);
                    if (dt.Rows[a]["TK_MODE"].ToString() == "1")
                    {
                        lblYardcart.Text = dt.Rows[a]["NOF"].ToString();
                        int.TryParse(lblYardcart.Text, out yardtotal);
                        avgvalue = yardtotal * Cavg;
                        lblYardcartWgt.Text = avgvalue.ToString("0.00");
                        if (gsoccd < 50)
                        {
                            noofcartup = yardtotal;
                            upcart = avgvalue;
                        }
                        if (gsoccd > 50)
                        {
                            noofcartbi = yardtotal;
                            bicart = avgvalue;
                        }

                    }
                    else if (dt.Rows[a]["TK_MODE"].ToString() == "2")
                    {
                        lblYardTrolleyS.Text = dt.Rows[a]["NOF"].ToString();
                        int.TryParse(lblYardTrolleyS.Text, out yardtotal);
                        avgvalue = yardtotal * tsavg;
                        lblYardTrolleySWgt.Text = avgvalue.ToString("0.00");
                        if (gsoccd < 50)
                        {
                            nooftrollyup = yardtotal;
                            uptrolley = avgvalue;
                        }
                        if (gsoccd > 50)
                        {
                            nooftrolleybi = yardtotal;
                            bitrolley = avgvalue;
                        }
                    }
                    else if (dt.Rows[a]["TK_MODE"].ToString() == "3")
                    {
                        lblYardTrolleyM.Text = dt.Rows[a]["NOF"].ToString();
                        int.TryParse(lblYardTrolleyM.Text, out yardtotal);
                        avgvalue = yardtotal * tmavg;
                        lblYardTrolleyMWgt.Text = avgvalue.ToString("0.00");
                        if (gsoccd < 50)
                        {
                            nooftrollymup = yardtotal;
                            uptrolleym = avgvalue;
                        }
                        if (gsoccd > 50)
                        {
                            nooftrolleymbi = yardtotal;
                            bitrolleym = avgvalue;
                        }
                    }
                    else
                    {
                        lblYardTrolleyL.Text = dt.Rows[a]["NOF"].ToString();
                        int.TryParse(lblYardTrolleyL.Text, out yardtotal);
                        avgvalue = yardtotal * tlavg;
                        lblYardTrolleyLWgt.Text = avgvalue.ToString("0.00");
                        if (gsoccd < 50)
                        {
                            nooftrollylup = yardtotal;
                            uptrolleyl = avgvalue;
                        }
                        if (gsoccd > 50)
                        {
                            nooftrolleylbi = yardtotal;
                            bitrolleyl = avgvalue;
                        }

                    }
                    totalPavgup = upcart + uptrolley + uptrolleym + uptrolleyl;
                    totalPavgbi = bicart + bitrolley + bitrolleym + bitrolleyl;
                    totalPnoup = noofcartup + nooftrollyup + nooftrollymup + nooftrollylup;
                    totalPnobi = noofcartbi + nooftrolleybi + nooftrolleymbi + nooftrolleylbi;
                    lblYardSGUp.Text = totalPavgup.ToString();
                    lblYardSGBihar.Text = totalPavgbi.ToString();

                    _yardtotal = _yardtotal + yardtotal;
                    totalavg = totalavg + avgvalue;
                }
            }
            lblYardcnt.Text = OracleDb.get_String("select count(*) as Nof from vib_t_token ", Constr.constr);//where tt_cnt in (select c_code from vib_centre where c_alloted =1)");
            int.TryParse(lblYardcnt.Text, out yardtotal);

            ///avg centre
            avgvalue = yardtotal * cntavg;
            lblYardcntWgt.Text = avgvalue.ToString("0.00");
            totalavg = totalavg + avgvalue;
            _yardtotal = _yardtotal + yardtotal;
            lblYardTotal.Text = _yardtotal.ToString();

            ///avg total
            lblYardTotalWgt.Text = totalavg.ToString("0.00");

            //upyardcnt
            string totaldataup;
            int upyardtotal;
            int yarduptotal;
            totaldataup = OracleDb.get_String("select count(*) from vib_t_token join vib_centre on c_code=tt_cnt where c_soc_cd<50 ", Constr.constr);//where tt_cnt in (select c_code from vib_centre where c_alloted =1)");
            int.TryParse(totaldataup, out upyardtotal);
            yarduptotal = upyardtotal + totalPnoup;
            lblYardUp.Text = yarduptotal.ToString();
            //_yardtotal = _yardtotal + upyardtotal;
            avgvalue = upyardtotal * cntavg;
            lblYardSCUp.Text = avgvalue.ToString("0.00");
            totalPavgup = totalPavgup + avgvalue;
            lblYardUpWgt.Text = totalPavgup.ToString("0.00");
            //biharyardcnt
            string totalbi;
            int biharyardtotal;
            int yardbihartotal;
            totalbi = OracleDb.get_String("select count(*) from vib_t_token join vib_centre on c_code=tt_cnt where c_soc_cd>50 ", Constr.constr);//where tt_cnt in (select c_code from vib_centre where c_alloted =1)");
            int.TryParse(totalbi, out biharyardtotal);
            yardbihartotal = biharyardtotal + totalPnobi;
            lblYardBihar.Text = yardbihartotal.ToString();
            //_yardtotal = _yardtotal + biharyardtotal;
            avgvalue = biharyardtotal * cntavg;
            lblYardSCBihar.Text = avgvalue.ToString("0.00");
            totalPavgbi = totalPavgbi + avgvalue;
            lblYardBiharWgt.Text = totalPavgbi.ToString("0.00");
        }
        private void GetGross()
        {
            int _yardtotal = 0, yardtotal = 0, noofcartup = 0, nooftrollyup = 0, nooftrollymup = 0, nooftrollylup = 0, noofcartbi = 0, nooftrolleybi = 0, nooftrolleymbi = 0, nooftrolleylbi = 0;
            decimal avgvalue = 0, totalavg = 0, upcart = 0, uptrolley = 0, uptrolleym = 0, uptrolleyl = 0, bicart = 0, bitrolley = 0, bitrolleym = 0, bitrolleyl = 0; ;
            DataTable dt = objWR.GetGrossDataUPDATED();
            if (dt.Rows.Count > 0)
            {
                for (int a = 0; a < dt.Rows.Count; a++)
                {
                    int gsoccd;
                    int.TryParse(dt.Rows[0]["g_soc_cd"].ToString(), out gsoccd);

                    if (dt.Rows[a]["GR_MODE"].ToString() == "1")
                    {
                        lblDongacart.Text = dt.Rows[a]["NOF"].ToString();
                        int.TryParse(lblDongacart.Text, out yardtotal);
                        avgvalue = yardtotal * Cavg;
                        lblDongaCartWgt.Text = avgvalue.ToString("0.00");
                        if (gsoccd < 50)
                        {
                            noofcartup = yardtotal;
                            upcart = avgvalue;
                        }
                        if (gsoccd > 50)
                        {
                            noofcartbi = yardtotal;
                            bicart = avgvalue;
                        }
                    }
                    else if (dt.Rows[a]["gr_mode"].ToString() == "2")
                    {
                        lblDongaTrolleyS.Text = dt.Rows[a]["NOF"].ToString();
                        int.TryParse(lblDongaTrolleyS.Text, out yardtotal);
                        avgvalue = yardtotal * tsavg;
                        lblDongaTrolleySWgt.Text = avgvalue.ToString("0.00");
                        if (gsoccd < 50)
                        {
                            nooftrollyup = yardtotal;
                            uptrolley = avgvalue;
                        }
                        if (gsoccd > 50)
                        {
                            nooftrolleybi = yardtotal;
                            bitrolley = avgvalue;
                        }
                    }
                    else if (dt.Rows[a]["gr_mode"].ToString() == "3")
                    {
                        lblDongaTrolleyM.Text = dt.Rows[a]["NOF"].ToString();
                        int.TryParse(lblDongaTrolleyM.Text, out yardtotal);
                        avgvalue = yardtotal * tmavg;
                        lblDongaTrolleyMWgt.Text = avgvalue.ToString("0.00");
                        if (gsoccd < 50)
                        {
                            nooftrollymup = yardtotal;
                            uptrolleym = avgvalue;
                        }
                        if (gsoccd > 50)
                        {
                            nooftrolleymbi = yardtotal;
                            bitrolleym = avgvalue;
                        }
                    }
                    else
                    {
                        lblDongaTrolleyL.Text = dt.Rows[a]["NOF"].ToString();
                        int.TryParse(lblDongaTrolleyL.Text, out yardtotal);
                        avgvalue = yardtotal * tlavg;
                        lblDongaTrolleyLWgt.Text = avgvalue.ToString("0.00");
                        if (gsoccd < 50)
                        {
                            nooftrollylup = yardtotal;
                            uptrolleyl = avgvalue;
                        }
                        if (gsoccd > 50)
                        {
                            nooftrolleylbi = yardtotal;
                            bitrolleyl = avgvalue;
                        }
                    }
                    totalPavgup = upcart + uptrolley + uptrolleym + uptrolleyl;
                    totalPavgbi = bicart + bitrolley + bitrolleym + bitrolleyl;
                    totalPnoup = noofcartup + nooftrollyup + nooftrollymup + nooftrollylup;
                    totalPnobi = noofcartbi + nooftrolleybi + nooftrolleymbi + nooftrolleylbi;
                    lblDongaSGUp.Text = totalPavgup.ToString();
                    lblDongaSGBihar.Text = totalPavgbi.ToString();
                    _yardtotal = _yardtotal + yardtotal;
                    totalavg = totalavg + avgvalue;
                }
            }
            lblDongaCnt.Text = OracleDb.get_String("select count(*) as Nof from vib_truckdat where t_tare <= 0 ", Constr.constr);//and vib_t_centre in (select c_code from centre where c_alloted =1)");
            int.TryParse(lblDongaCnt.Text, out yardtotal);

            ///avg centre
            avgvalue = yardtotal * cntavg;
            lblDongacntWgt.Text = avgvalue.ToString("0.00");
            totalavg = totalavg + avgvalue;
            _yardtotal = _yardtotal + yardtotal;
            lblDongaTotal.Text = _yardtotal.ToString();
            ///avg total
            lblDongaTotalWgt.Text = totalavg.ToString("0.00");
            //upyardcnt
            string totaldataup;
            int upyardtotal;
            int yarduptotal;
            totaldataup = OracleDb.get_String("select count(*) as Nof  from vib_truckdat join vib_centre on T_CENTRE=c_code where t_tare <= 0 and c_soc_cd<50 ", Constr.constr);//where tt_cnt in (select c_code from vib_centre where c_alloted =1)");
            int.TryParse(totaldataup, out upyardtotal);
            yarduptotal = upyardtotal + totalPnoup;
            lblDongaUp.Text = yarduptotal.ToString();
            //_yardtotal = _yardtotal + upyardtotal;
            avgvalue = upyardtotal * cntavg;
            lblDongaSCUp.Text = avgvalue.ToString("0.00");
            totalPavgup = totalPavgup + avgvalue;
            lblDongaUpWgt.Text = totalPavgup.ToString("0.00");
            //biharyardcnt
            string totalbi;
            int biharyardtotal;
            int yardbihartotal;
            totalbi = OracleDb.get_String("select count(*) as Nof  from vib_truckdat join vib_centre on T_CENTRE=c_code where t_tare <= 0 and c_soc_cd>50 ", Constr.constr);//where tt_cnt in (select c_code from vib_centre where c_alloted =1)");
            int.TryParse(totalbi, out biharyardtotal);
            yardbihartotal = biharyardtotal + totalPnobi;
            lblDongaBihar.Text = yardbihartotal.ToString();
            //_yardtotal = _yardtotal + biharyardtotal;
            avgvalue = biharyardtotal * cntavg;
            lblDongaSCBihar.Text = avgvalue.ToString("0.00");
            totalPavgbi = totalPavgbi + avgvalue;
            lblDongaBiharWgt.Text = totalPavgbi.ToString("0.00");
        }
        private void GetondateCrush()
        {
            int _yardtotal = 0, yardtotal = 0;
            decimal total = 0, _total = 0, todayavg = 0;
            DataTable dt = objWR.GetondateCrushData(getdt);
            if (dt.Rows.Count > 0)
            {
                for (int a = 0; a < dt.Rows.Count; a++)
                {

                    if (dt.Rows[a]["m_mode"].ToString() == "1")
                    {
                        lblCrushDayCart.Text = dt.Rows[a]["NOF"].ToString();
                        lblCrushDayCartWgt.Text = Convert.ToDecimal(dt.Rows[a]["Net_wt"]).ToString("0.00");
                        int.TryParse(lblCrushDayCart.Text, out yardtotal);
                        decimal.TryParse(lblCrushDayCartWgt.Text, out total);
                        if (total > 0)
                        {
                            todayavg = Math.Round(total / yardtotal, 2);
                        }
                        lblCrushDayCartAvg.Text = todayavg.ToString("0.00");
                    }
                    else if (dt.Rows[a]["m_mode"].ToString() == "2")
                    {
                        lblCrushDayTrolleyS.Text = dt.Rows[a]["NOF"].ToString();
                        lblCrushDayTrolleySWgt.Text = Convert.ToDecimal(dt.Rows[a]["Net_wt"]).ToString("0.00");
                        int.TryParse(lblCrushDayTrolleyS.Text, out yardtotal);
                        decimal.TryParse(lblCrushDayTrolleySWgt.Text, out total);
                        if (total > 0)
                        {
                            todayavg = Math.Round(total / yardtotal, 2);
                        }
                        lblCrushDayTrolleySAvg.Text = todayavg.ToString("0.00");
                    }
                    else if (dt.Rows[a]["m_mode"].ToString() == "3")
                    {
                        lblCrushDayTrolleyM.Text = dt.Rows[a]["NOF"].ToString();
                        lblCrushDayTrolleyMWgt.Text = Convert.ToDecimal(dt.Rows[a]["Net_wt"]).ToString("0.00");
                        int.TryParse(lblCrushDayTrolleyM.Text, out yardtotal);
                        decimal.TryParse(lblCrushDayTrolleyMWgt.Text, out total);
                        if (total > 0)
                        {
                            todayavg = Math.Round(total / yardtotal, 2);
                        }
                        lblCrushDayTrolleyMAvg.Text = todayavg.ToString("0.00");
                    }
                    else
                    {
                        lblCrushDayTrolleyL.Text = dt.Rows[a]["NOF"].ToString();
                        lblCrushDayTrolleyLWgt.Text = Convert.ToDecimal(dt.Rows[a]["Net_wt"]).ToString("0.00");
                        int.TryParse(lblCrushDayTrolleyL.Text, out yardtotal);
                        decimal.TryParse(lblCrushDayTrolleyLWgt.Text, out total);
                        if (total > 0)
                        {
                            todayavg = Math.Round(total / yardtotal, 2);
                        }
                        lblCrushDayTrolleyLAvg.Text = todayavg.ToString("0.00");
                    }
                    _yardtotal = _yardtotal + yardtotal;
                    _total = _total + total;
                }
            }
            DataRow dr = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(t_gross-t_tare-t_joona),0) as net_wt from vib_truckdat where CAST(t_date AS DATE) ='" + getdt + "' and t_tare > 0 ", Constr.constr);//and t_centre in (select c_code from vib_centre where c_alloted=1)");
            if (dr != null)
            {
                lblCrushDayCnt.Text = dr["Nof"].ToString();
                lblCrushDayCntWgt.Text = Convert.ToDecimal(dr["Net_wt"]).ToString("0.00");
                int.TryParse(lblCrushDayCnt.Text, out yardtotal);
                decimal.TryParse(lblCrushDayCntWgt.Text, out total);
                if (total > 0)
                {
                    todayavg = Math.Round(total / yardtotal, 2);
                }
                lblCrushDayCntAvg.Text = todayavg.ToString("0.00");
            }
            _yardtotal = _yardtotal + yardtotal;
            lblCrushDayTotal.Text = _yardtotal.ToString();
            _total = _total + total;
            lblCrushTotalWgt.Text = _total.ToString();
            if (_total > 0)
            {
                todayavg = Math.Round(_total / _yardtotal, 2);

            }
            lblCrushTotalAvg.Text = todayavg.ToString("0.00");

            DataTable dtup = objWR.GetondateCrushDataupdatedup(getdt);
            decimal pupwt = 0;
            if (dtup != null && dtup.Rows.Count > 0)
            {
                decimal.TryParse(dtup.Rows[0]["Net_wt"].ToString(), out pupwt);
            }
            else
            {
                pupwt = 0;
            }
            lblCrushSGDayUp.Text = pupwt.ToString("0.00");
            DataRow drup = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(t_gross-t_tare-t_joona),0) as net_wt from vib_truckdat join vib_centre on t_centre=c_code where c_soc_cd<50 and CAST(t_date AS DATE) ='" + getdt + "' and t_tare > 0 ", Constr.constr);//and t_centre in (select c_code from vib_centre where c_alloted=1)");
            decimal cupwt = 0;
            if (drup != null)
            {
                decimal.TryParse(drup["Net_wt"].ToString(), out cupwt);
            }
            else
            {
                cupwt = 0;
            }
            decimal tupwt = 0;
            tupwt = pupwt + cupwt;
            lblCrushUpWgt.Text = tupwt.ToString("0.00");
            lblCrushSCDayUp.Text = cupwt.ToString("0.00");
            DataTable dtbi = objWR.GetondateCrushDataupdatedbihar(getdt);
            decimal pbiwt = 0;
            if (dtbi != null && dtbi.Rows.Count > 0)
            {
                decimal.TryParse(dtbi.Rows[0]["Net_wt"].ToString(), out pbiwt);
            }
            else
            {
                pbiwt = 0;
            }
            lblCrushSGDayBihar.Text = pbiwt.ToString("0.00");
            DataRow drbi = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(t_gross-t_tare-t_joona),0) as net_wt from vib_truckdat join vib_centre on t_centre=c_code where c_soc_cd>50 and CAST(t_date AS DATE) ='" + getdt + "' and t_tare > 0 ", Constr.constr);//and t_centre in (select c_code from vib_centre where c_alloted=1)");
            decimal cbiwt = 0;
            if (drbi != null)
            {
                decimal.TryParse(drbi["Net_wt"].ToString(), out cbiwt);
            }
            else
            {
                cbiwt = 0;
            }

            decimal tbiwt = 0;
            tbiwt = pbiwt + cbiwt;
            lblCrushBiharWgt.Text = tbiwt.ToString("0.00");
            lblCrushSCDayBihar.Text = cbiwt.ToString("0.00");
        }
        private void GettodayCrush()
        {
            int _yardtotal = 0, yardtotal = 0;
            decimal total = 0, _total = 0, todayavg = 0;
            DataTable dt = objWR.GettodayCrushData(getdt);
            if (dt.Rows.Count > 0)
            {
                for (int a = 0; a < dt.Rows.Count; a++)
                {
                    if (dt.Rows[a]["m_mode"].ToString() == "1")
                    {
                        lblCrushToDayCart.Text = dt.Rows[a]["NOF"].ToString();
                        lblCrushToDayCartWgt.Text = Convert.ToDecimal(dt.Rows[a]["Net_wt"]).ToString("0.00");
                        int.TryParse(lblCrushToDayCart.Text, out yardtotal);
                        decimal.TryParse(lblCrushToDayCartWgt.Text, out total);
                        if (total > 0)
                        {
                            todayavg = Math.Round(total / yardtotal, 2);
                        }
                        lblCrushToDayCartAvg.Text = todayavg.ToString("0.00");
                        ///avg For Token & Gross
                        Cavg = todayavg;
                    }
                    else if (dt.Rows[a]["m_mode"].ToString() == "2")
                    {
                        lblCrushToDayTrolleyS.Text = dt.Rows[a]["NOF"].ToString();
                        lblCrushToDayTrolleySWgt.Text = Convert.ToDecimal(dt.Rows[a]["Net_wt"]).ToString("0.00");
                        int.TryParse(lblCrushToDayTrolleyS.Text, out yardtotal);
                        decimal.TryParse(lblCrushToDayTrolleySWgt.Text, out total);
                        if (total > 0)
                        {
                            todayavg = Math.Round(total / yardtotal, 2);
                        }
                        lblCrushToDayTrolleySAvg.Text = todayavg.ToString("0.00");
                        ///avg For Token & Gross
                        tsavg = todayavg;
                    }
                    else if (dt.Rows[a]["m_mode"].ToString() == "3")
                    {
                        lblCrushToDayTrolleyM.Text = dt.Rows[a]["NOF"].ToString();
                        lblCrushToDayTrolleyMWgt.Text = Convert.ToDecimal(dt.Rows[a]["Net_wt"]).ToString("0.00");
                        int.TryParse(lblCrushToDayTrolleyM.Text, out yardtotal);
                        decimal.TryParse(lblCrushToDayTrolleyMWgt.Text, out total);
                        if (total > 0)
                        {
                            todayavg = Math.Round(total / yardtotal, 2);
                        }
                        lblCrushToDayTrolleyMAvg.Text = todayavg.ToString("0.00");
                        ///avg For Token & Gross
                        tmavg = todayavg;
                    }
                    else
                    {
                        lblCrushToDayTrolleyL.Text = dt.Rows[a]["NOF"].ToString();
                        lblCrushToDayTrolleyLWgt.Text = Convert.ToDecimal(dt.Rows[a]["Net_wt"]).ToString("0.00");
                        int.TryParse(lblCrushToDayTrolleyL.Text, out yardtotal);
                        decimal.TryParse(lblCrushToDayTrolleyLWgt.Text, out total);
                        if (total > 0)
                        {
                            todayavg = Math.Round(total / yardtotal, 2);

                        }
                        lblCrushToDayTrolleyLAvg.Text = todayavg.ToString("0.00");
                        ///avg For Token & Gross
                        tlavg = todayavg;
                    }
                    _yardtotal = _yardtotal + yardtotal;
                    _total = _total + total;
                }
            }
            DataRow dr = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(t_gross-t_tare-t_joona),0) as net_wt from vib_truckdat where CAST(t_date AS DATE) <='" + getdt + "' and t_tare > 0 ", Constr.constr);//and t_centre in (select c_code from vib_centre where c_alloted=1)");
            if (dr != null)
            {
                lblCrushToDayCnt.Text = dr["Nof"].ToString();
                lblCrushToDayCntWgt.Text = Convert.ToDecimal(dr["Net_wt"]).ToString("0.00");
                int.TryParse(lblCrushToDayCnt.Text, out yardtotal);
                decimal.TryParse(lblCrushToDayCntWgt.Text, out total);
                if (total > 0)
                {
                    todayavg = Math.Round(total / yardtotal, 2);
                }
                lblCrushToDayCntAvg.Text = todayavg.ToString("0.00");
                ///avg For Token & Gross
                cntavg = todayavg;
            }
            _yardtotal = _yardtotal + yardtotal;
            lblCrushToDayTotal.Text = _yardtotal.ToString();
            _total = _total + total;
            lblCrushTodtTotalWgt.Text = _total.ToString("0.00");
            if (_total > 0)
            {
                todayavg = Math.Round(_total / _yardtotal, 2);
            }
            lblCrushTodtTotalAvg.Text = todayavg.ToString("0.00");

            DataTable dtup = objWR.GettodayCrushDataupdatedup(getdt);
            decimal pupwt = 0;
            if (dtup != null && dtup.Rows.Count > 0)
            {
                decimal.TryParse(dtup.Rows[0]["Net_wt"].ToString(), out pupwt);
            }
            else
            {
                pupwt = 0;
            }
            lblCrushSGToDayUp.Text = pupwt.ToString("0.00");
            DataRow drup = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(t_gross-t_tare-t_joona),0) as net_wt from vib_truckdat join vib_centre on t_centre=c_code where c_soc_cd<50 and CAST(t_date AS DATE) <='" + getdt + "' and t_tare > 0 ", Constr.constr);//and t_centre in (select c_code from vib_centre where c_alloted=1)");
            decimal cupwt = 0;
            if (drup != null)
            {
                decimal.TryParse(drup["Net_wt"].ToString(), out cupwt);
            }
            else
            {
                cupwt = 0;
            }
            decimal tupwt = 0;
            tupwt = pupwt + cupwt;
            lblCrushTodtUpWgt.Text = tupwt.ToString("0.00");
            lblCrushSCToDayUp.Text = cupwt.ToString("0.00");
            DataTable dtbi = objWR.GettodayCrushDataupdatedbihar(getdt);
            decimal pbiwt = 0;
            if (dtbi != null && dtbi.Rows.Count > 0)
            {
                decimal.TryParse(dtbi.Rows[0]["Net_wt"].ToString(), out pbiwt);
            }
            else
            {
                pbiwt = 0;
            }
            lblCrushSGToDayBihar.Text = pbiwt.ToString("0.00");
            DataRow drbi = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(t_gross-t_tare-t_joona),0) as net_wt from vib_truckdat join vib_centre on t_centre=c_code where c_soc_cd>50 and CAST(t_date AS DATE) <='" + getdt + "' and t_tare > 0 ", Constr.constr);//and t_centre in (select c_code from vib_centre where c_alloted=1)");
            decimal cbiwt = 0;
            if (drbi != null)
            {
                decimal.TryParse(drbi["Net_wt"].ToString(), out cbiwt);
            }
            else
            {
                cbiwt = 0;
            }

            decimal tbiwt = 0;
            tbiwt = pbiwt + cbiwt;
            lblCrushTodtBiharWgt.Text = tbiwt.ToString("0.00");
            lblCrushSCToDayBihar.Text = cbiwt.ToString("0.00");
        }
        int Hourno = 0; decimal Hourwt = 0;
        int truckno = 0; decimal truckwt = 0;
        decimal Runingtotal = 0; decimal T06amTO06pm = 0; decimal T06PmTO06am = 0;
        decimal TotalCrush = 0; decimal Hourly_Crushing = 0; decimal Rate_Of_Crush = 0;
        decimal Exp_Crushing = 0; decimal Temp_Hour_Wt = 0; decimal Temp_Hour_Crushing = 0;
        int NofHour = 0;
        //int a = 0; int b = 0;
        private void GethourlyData(string getdt)
        {
            Hourno = 0; Hourwt = 0;
            truckno = 0; truckwt = 0;
            Runingtotal = 0; T06amTO06pm = 0; T06PmTO06am = 0;
            TotalCrush = 0; Hourly_Crushing = 0; Rate_Of_Crush = 0;
            Exp_Crushing = 0; Temp_Hour_Wt = 0; Temp_Hour_Crushing = 0;
            NofHour = 0;
            for (int i = 6; i < 14; i++)
            {
                int a = i * 100;
                int b = (i + 1) * 100;

                DataRow dr = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(m_gross-m_tare-M_joona),0) as Net_wt from vib_mill_pur where CAST(m_date AS DATE)='" + getdt + "' and m_centre in (100,98) and  CAST(m_tare_tm AS NUMERIC) >='" + a + "' and  CAST(m_tare_tm AS NUMERIC) <'" + b + "'", Constr.constr);
                if (dr != null)
                {
                    int.TryParse(dr["Nof"].ToString(), out Hourno);
                    decimal.TryParse(dr["Net_wt"].ToString(), out Hourwt);
                }

                DataRow dr1 = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(t_gross-t_tare-t_joona),0) as Net_wt from vib_truckdat where t_tare >0  and CAST(t_date AS DATE) ='" + getdt + "' and CAST(t_time AS NUMERIC) >='" + a + "' and CAST(t_time AS NUMERIC) <'" + b + "'", Constr.constr);
                if (dr1 != null)
                {
                    int.TryParse(dr1["Nof"].ToString(), out truckno);
                    decimal.TryParse(dr1["Net_wt"].ToString(), out truckwt);
                }
                Hourno = Hourno + truckno;
                Hourwt = Hourwt + truckwt;
                Runingtotal = Runingtotal + Hourwt;
                T06amTO06pm = T06amTO06pm + Hourwt;

                if (Hourwt > 0)
                {
                    NofHour = NofHour + 1;
                    Hourly_Crushing = Hourly_Crushing + Hourwt;
                    Temp_Hour_Wt = Hourwt;
                }

                if (i == 6)
                {
                    lblsftA6wgt.Text = Hourwt.ToString("0.00");
                    if (Hourwt > 0)
                    {
                        lblsftA6RuningTotal.Text = Runingtotal.ToString();
                    }
                }

                if (i == 7)
                {
                    lblsftA7wgt.Text = Hourwt.ToString("0.00");
                    if (Hourwt > 0)
                    {
                        lblsftA7RuningTotal.Text = Runingtotal.ToString();
                    }

                }
                if (i == 8)
                {
                    lblsftA8wgt.Text = Hourwt.ToString("0.00");
                    if (Hourwt > 0)
                    {
                        lblsftA8RuningTotal.Text = Runingtotal.ToString();
                    }
                }

                if (i == 9)
                {
                    lblsftA9wgt.Text = Hourwt.ToString("0.00");
                    if (Hourwt > 0)
                    {
                        lblsftA9RuningTotal.Text = Runingtotal.ToString();
                    }
                }
                if (i == 10)
                {
                    lblsftA10wgt.Text = Hourwt.ToString("0.00");
                    if (Hourwt > 0)
                    {
                        lblsftA10RuningTotal.Text = Runingtotal.ToString();
                    }
                }
                if (i == 11)
                {
                    lblsftA11wgt.Text = Hourwt.ToString("0.00");
                    if (Hourwt > 0)
                    {
                        lblsftA11RuningTotal.Text = Runingtotal.ToString();
                    }
                }
                if (i == 12)
                {
                    lblsftA12wgt.Text = Hourwt.ToString("0.00");
                    if (Hourwt > 0)
                    {
                        lblsftA12RuningTotal.Text = Runingtotal.ToString();
                    }
                }
                if (i == 13)
                {
                    lblsftA13wgt.Text = Hourwt.ToString("0.00");
                    if (Hourwt > 0)
                    {
                        lblsftA13RuningTotal.Text = Runingtotal.ToString();
                    }
                }
            }
            TotalCrush = TotalCrush + Runingtotal;
            lblsftAtotalwgt.Text = Runingtotal.ToString("0.00");
            Runingtotal = 0;

            for (int i = 14; i < 22; i++)
            {
                int a = i * 100;
                int b = (i + 1) * 100;

                DataRow dr = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(m_gross-m_tare-M_joona),0) as Net_wt from vib_mill_pur where CAST(m_date AS DATE)='" + getdt + "' and m_centre in  (100,98) and CAST(m_tare_tm  AS NUMERIC)  >='" + a + "' and CAST(m_tare_tm  AS NUMERIC)  <'" + b + "'", Constr.constr);
                if (dr != null)
                {
                    int.TryParse(dr["Nof"].ToString(), out Hourno);
                    decimal.TryParse(dr["Net_wt"].ToString(), out Hourwt);
                }

                DataRow dr1 = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(t_gross-t_tare-t_joona),'0.00') as Net_wt from vib_truckdat where t_tare >0  and CAST(t_date AS DATE) ='" + getdt + "' and CAST(t_time AS NUMERIC) >='" + a + "' and CAST(t_time AS NUMERIC) <'" + b + "'", Constr.constr);
                if (dr1 != null)
                {
                    int.TryParse(dr1["Nof"].ToString(), out truckno);
                    decimal.TryParse(dr1["Net_wt"].ToString(), out truckwt);
                }

                Hourno = Hourno + truckno;
                Hourwt = Hourwt + truckwt;
                Runingtotal = Runingtotal + Hourwt;

                if (Hourwt > 0)
                {
                    NofHour = NofHour + 1;
                    Hourly_Crushing = Hourly_Crushing + Hourwt;
                    Temp_Hour_Wt = Hourwt;
                }

                if (i == 14)
                {
                    lblsftB14wgt.Text = Hourwt.ToString("0.00");
                    if (Hourwt > 0)
                    {
                        lblsftB14RuningTotal.Text = Runingtotal.ToString();
                    }

                    T06amTO06pm = T06amTO06pm + Hourwt;
                }

                if (i == 15)
                {
                    lblsftB15wgt.Text = Hourwt.ToString("0.00");
                    if (Hourwt > 0)
                    {
                        lblsftB15RuningTotal.Text = Runingtotal.ToString();
                    }

                    T06amTO06pm = T06amTO06pm + Hourwt;
                }
                if (i == 16)
                {
                    lblsftB16wgt.Text = Hourwt.ToString("0.00");
                    if (Hourwt > 0)
                    {
                        lblsftB16RuningTotal.Text = Runingtotal.ToString();
                    }

                    T06amTO06pm = T06amTO06pm + Hourwt;
                }

                if (i == 17)
                {
                    lblsftB17wgt.Text = Hourwt.ToString("0.00");
                    if (Hourwt > 0)
                    {
                        lblsftB17RuningTotal.Text = Runingtotal.ToString();
                    }

                    T06amTO06pm = T06amTO06pm + Hourwt;
                    lbl6amTo6pmCrush.Text = T06amTO06pm.ToString("0.00");
                }
                if (i == 18)
                {
                    lblsftB18wgt.Text = Hourwt.ToString("0.00");
                    if (Hourwt > 0)
                    {
                        lblsftB18RuningTotal.Text = Runingtotal.ToString();
                    }

                    T06PmTO06am = T06PmTO06am + Hourwt;

                }
                if (i == 19)
                {
                    lblsftB19wgt.Text = Hourwt.ToString("0.00");
                    if (Hourwt > 0)
                    {
                        lblsftB19RuningTotal.Text = Runingtotal.ToString();
                    }
                    T06PmTO06am = T06PmTO06am + Hourwt;
                }
                if (i == 20)
                {
                    lblsftB20wgt.Text = Hourwt.ToString("0.00");
                    if (Hourwt > 0)
                    {
                        lblsftB20RuningTotal.Text = Runingtotal.ToString();
                    }
                    T06PmTO06am = T06PmTO06am + Hourwt;
                }
                if (i == 21)
                {
                    lblsftB21wgt.Text = Hourwt.ToString("0.00");
                    if (Hourwt > 0)
                    {
                        lblsftB21RuningTotal.Text = Runingtotal.ToString();
                    }
                    T06PmTO06am = T06PmTO06am + Hourwt;
                }
            }
            TotalCrush = TotalCrush + Runingtotal;
            lblsftBtotalwgt.Text = Runingtotal.ToString("0.00");
            Runingtotal = 0;
            int I = 22;

            ///shift C
            ShiftC:
            int _a = I * 100;
            int _b = (I + 1) * 100;

            DataRow _dr = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(m_gross-m_tare-M_joona),0) as Net_wt from vib_mill_pur where CAST(m_date AS DATE)='" + getdt + "' and m_centre in  (100,98) and CAST(m_tare_tm  AS NUMERIC)  >='" + _a + "' and CAST(m_tare_tm  AS NUMERIC)  <'" + _b + "'", Constr.constr);
            if (_dr != null)
            {
                int.TryParse(_dr["Nof"].ToString(), out Hourno);
                decimal.TryParse(_dr["Net_wt"].ToString(), out Hourwt);

            }

            DataRow dr2 = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(t_gross-t_tare-t_joona),0) as Net_wt from vib_truckdat where t_tare >0  and CAST(t_date AS DATE) ='" + getdt + "' and CAST(t_time AS NUMERIC) >='" + _a + "' and CAST(t_time AS NUMERIC) <'" + _b + "'", Constr.constr);
            if (dr2 != null)
            {
                int.TryParse(dr2["Nof"].ToString(), out truckno);
                decimal.TryParse(dr2["Net_wt"].ToString(), out truckwt);
            }

            Hourno = Hourno + truckno;
            Hourwt = Hourwt + truckwt;
            Runingtotal = Runingtotal + Hourwt;

            if (Hourwt > 0)
            {
                NofHour = NofHour + 1;
                Hourly_Crushing = Hourly_Crushing + Hourwt;
                Temp_Hour_Wt = Hourwt;
            }
            if (I == 22)
            {
                lblsftC22wgt.Text = Hourwt.ToString("0.00");
                if (Hourwt > 0)
                {
                    lblsftC22RuningTotal.Text = Runingtotal.ToString();
                }

                T06PmTO06am = T06PmTO06am + Hourwt;

            }

            if (I == 23)
            {
                lblsftC23wgt.Text = Hourwt.ToString("0.00");
                if (Hourwt > 0)
                {
                    lblsftC23RuningTotal.Text = Runingtotal.ToString();
                }

                T06PmTO06am = T06PmTO06am + Hourwt;
            }
            if (I == 0)
            {
                lblsftC0wgt.Text = Hourwt.ToString("0.00");
                if (Hourwt > 0)
                {
                    lblsftC0RuningTotal.Text = Runingtotal.ToString();
                }

                T06PmTO06am = T06PmTO06am + Hourwt;
            }

            if (I == 1)
            {
                lblsftC1wgt.Text = Hourwt.ToString("0.00");
                if (Hourwt > 0)
                {
                    lblsftC1RuningTotal.Text = Runingtotal.ToString();
                }

                T06PmTO06am = T06PmTO06am + Hourwt;
                lbl6amTo6pmCrush.Text = T06amTO06pm.ToString("0.00");
            }
            if (I == 2)
            {
                lblsftC2wgt.Text = Hourwt.ToString("0.00");
                if (Hourwt > 0)
                {
                    lblsftC2RuningTotal.Text = Runingtotal.ToString();
                }

                T06PmTO06am = T06PmTO06am + Hourwt;

            }
            if (I == 3)
            {
                lblsftC3wgt.Text = Hourwt.ToString("0.00");
                if (Hourwt > 0)
                {
                    lblsftC3RuningTotal.Text = Runingtotal.ToString();
                }
                T06PmTO06am = T06PmTO06am + Hourwt;
            }
            if (I == 4)
            {
                lblsftC4wgt.Text = Hourwt.ToString("0.00");
                if (Hourwt > 0)
                {
                    lblsftC4RuningTotal.Text = Runingtotal.ToString();
                }
                T06PmTO06am = T06PmTO06am + Hourwt;
            }
            if (I == 5)
            {
                lblsftC5wgt.Text = Hourwt.ToString("0.00");
                if (Hourwt > 0)
                {
                    lblsftC5RuningTotal.Text = Runingtotal.ToString();
                }
                T06PmTO06am = T06PmTO06am + Hourwt;
            }

            I = I + 1;
            if (I == 24)
            {
                I = 0;
            }
            if (I != 6)
            {
                goto ShiftC;
            }

            TotalCrush = TotalCrush + Runingtotal;
            lblsftCtotalwgt.Text = Runingtotal.ToString("0.00");

            Rate_Of_Crush = 0;
            Exp_Crushing = 0;
            Temp_Hour_Crushing = Hourly_Crushing;
            if (NofHour > 1 && NofHour < 24)
            {
                NofHour = NofHour - 1;
                Temp_Hour_Crushing = Hourly_Crushing - Temp_Hour_Wt;
            }
            if (NofHour > 0)
            {
                decimal TempRateCrush = (Temp_Hour_Crushing / NofHour);
                Rate_Of_Crush = Math.Round(TempRateCrush, 2);
                decimal Tempcrush = (Temp_Hour_Crushing * 24) / NofHour;
                Exp_Crushing = Math.Round(Tempcrush, 2);
            }
            lblRateCrush.Text = Rate_Of_Crush.ToString("0.00");
            lblExpectedCrush.Text = Exp_Crushing.ToString("0.00");
            lbl6pmTo6amCrush.Text = T06PmTO06am.ToString("0.00");
            lbltotalcrush.Text = TotalCrush.ToString("0.00");
            Runingtotal = 0;
            //////Yesterday Crush
            DateTime _yesdt = Convert.ToDateTime(getdt).AddDays(-1);
            string dt = _yesdt.ToString("dd-MMM-yyyy");
            string _yesterday_Purchase = OracleDb.get_String(@"select ISNULL(sum(m_gross-m_tare-m_joona),0) from vib_mill_pur where CAST(m_date AS DATE) ='" + dt + "' and m_centre  in (100,98) ", Constr.constr);
            string _yesterday_Rcpt = OracleDb.get_String(@"select ISNULL(sum(t_gross-t_tare-t_joona),0) from vib_truckdat where t_tare > 0 and CAST(t_date AS DATE) = '" + dt + "'", Constr.constr);
            decimal _Purchase = 0; decimal _yesterdayRept = 0;
            decimal.TryParse(_yesterday_Purchase.ToString(), out _Purchase);
            decimal.TryParse(_yesterday_Rcpt.ToString(), out _yesterdayRept);
            decimal YesterdayTotal = (_yesterdayRept + _Purchase);
            lblyesterday.Text = YesterdayTotal.ToString("0.00");
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            int pageNo = 0;
            StringBuilder strb = new StringBuilder();
            DateTime date = DateTime.Now;
            string DATE1 = DateTime.Parse(date.ToString()).ToString("dd/MM/yyyy");
            string Time = DateTime.Parse(date.ToString()).ToString("hh:mm");
            string Header = GWControl.UNIT_NAME; //season.GetUnitName(Session["Factory"].ToString());
            string SEASON = GWControl.SEASON; //season.GetSeasonYear(Session["Factory"].ToString());
            strb.Append("\r\n");
            strb.Append("\f\r\n");
            strb.Append("\r\n");
            strb.Append("".PadRight(37) + GWControl.HeaderName + "" + Header + "");
            strb.Append("\r\n");
            strb.Append("".PadRight(25) + "Hourly Crushing Report                     ");
            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("Report Date  :" + alig.PutLeft(getdt, ' ', 10) + "  TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("\r\n");
            strb.Append("DATE       :" + DATE1 + "".PadRight(70) + "Page No.:" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("\r\n");
            strb.Append("Crushing Date "+ getdt + "          Time "+ lbltime.Text+ "           No Of Centre Oprated  "+ txtnoofcntop.Text+ "         Centre Qty "+txtcentreqty.Text+ "       No Of Trucks  "+ txtnooftruck.Text);
            strb.Append("\r\n");
          
            string YardSCUp = alig.PutLeft(lblYardSCUp.Text.ToString().Trim(), ' ', 11); string YardSCBihar = alig.PutLeft(lblYardSCBihar.Text.ToString().Trim(), ' ', 11);
            string YardSGUp = alig.PutLeft(lblYardSGUp.Text.ToString().Trim(), ' ', 11); string YardSGBihar = alig.PutLeft(lblYardSGBihar.Text.ToString().Trim(), ' ', 11);
            strb.Append("===========================================================================================================================================================");
            strb.Append("\r\n");
            strb.Append("Mode       |<--- Out Yard ----->    | <---- At Donga ---->    | <------OnDate Crushed-------->    | <------ToDate Crushed-------->|< ----- Out Yard ----->|");
            strb.Append("\r\n");
            strb.Append("           | No.          Weight    |  No.          Weight    |  No.          Weight      Avg.    |  No.          Weight      Avg.|         Centre :      |");
            strb.Append("\r\n");
            strb.Append("===========|========================|=========================|===================================|===============================|                       |");
            strb.Append("\r\n");
            strb.Append("-----------|------------------------|-------------------------|-----------------------------------|-------------------------------|UP   : " + YardSCUp + "     |");
            #region yard
            string Yardcart = alig.PutLeft(lblYardcart.Text.ToString().Trim(), ' ', 5);            string YardcartWgt = alig.PutLeft(lblYardcartWgt.Text.ToString().Trim(), ' ', 11);
            string YardTrolleyS = alig.PutLeft(lblYardTrolleyS.Text.ToString().Trim(), ' ', 5);    string YardTrolleySWgt = alig.PutLeft(lblYardTrolleySWgt.Text.ToString().Trim(), ' ', 11);
            string YardTrolleyM = alig.PutLeft(lblYardTrolleyM.Text.ToString().Trim(), ' ', 5);    string YardTrolleyMWgt = alig.PutLeft(lblYardTrolleyMWgt.Text.ToString().Trim(), ' ', 11);
            string YardTrolleyL = alig.PutLeft(lblYardTrolleyL.Text.ToString().Trim(), ' ', 5);    string YardTrolleyLWgt = alig.PutLeft(lblYardTrolleyLWgt.Text.ToString().Trim(), ' ', 11);
            string Yardcnt = alig.PutLeft(lblYardcnt.Text.ToString().Trim(), ' ', 5);              string YardcntWgt = alig.PutLeft(lblYardcntWgt.Text.ToString().Trim(), ' ', 11);
            string YardTotal = alig.PutLeft(lblYardTotal.Text.ToString().Trim(), ' ', 5);          string YardTotalWgt = alig.PutLeft(lblYardTotalWgt.Text.ToString().Trim(), ' ', 11);
            string YardUp = alig.PutLeft(lblYardUp.Text.ToString().Trim(), ' ', 5);                string YardUpWgt = alig.PutLeft(lblYardUpWgt.Text.ToString().Trim(), ' ', 11);
            string YardBihar = alig.PutLeft(lblYardBihar.Text.ToString().Trim(), ' ', 5);          string YardBiharWgt = alig.PutLeft(lblYardBiharWgt.Text.ToString().Trim(), ' ', 11);
             
            #endregion

            #region Donga
            string Dongacart = alig.PutLeft(lblDongacart.Text.ToString().Trim(), ' ', 5);           string DongaCartWgt = alig.PutLeft(lblDongaCartWgt.Text.ToString().Trim(), ' ', 11);
            string DongaTrolleyS = alig.PutLeft(lblDongaTrolleyS.Text.ToString().Trim(), ' ', 5);   string DongaTrolleySWgt = alig.PutLeft(lblDongaTrolleySWgt.Text.ToString().Trim(), ' ', 11);
            string DongaTrolleyM = alig.PutLeft(lblDongaTrolleyM.Text.ToString().Trim(), ' ', 5);   string DongaTrolleyMWgt = alig.PutLeft(lblDongaTrolleyMWgt.Text.ToString().Trim(), ' ', 11);
            string DongaTrolleyL = alig.PutLeft(lblDongaTrolleyL.Text.ToString().Trim(), ' ', 5);   string DongaTrolleyLWgt = alig.PutLeft(lblDongaTrolleyLWgt.Text.ToString().Trim(), ' ', 11);
            string DongaCnt = alig.PutLeft(lblDongaCnt.Text.ToString().Trim(), ' ', 5);             string DongacntWgt = alig.PutLeft(lblDongacntWgt.Text.ToString().Trim(), ' ', 11);
            string DongaTotal = alig.PutLeft(lblDongaTotal.Text.ToString().Trim(), ' ', 5);         string DongaTotalWgt = alig.PutLeft(lblDongaTotalWgt.Text.ToString().Trim(), ' ', 11);
            string DongaUp = alig.PutLeft(lblDongaUp.Text.ToString().Trim(), ' ', 5);               string DongaUpWgt = alig.PutLeft(lblDongaUpWgt.Text.ToString().Trim(), ' ', 11);
            string DongaBihar = alig.PutLeft(lblDongaBihar.Text.ToString().Trim(), ' ', 5);         string DongaBiharWgt = alig.PutLeft(lblDongaBiharWgt.Text.ToString().Trim(), ' ', 11);

            string DongaSCUp = alig.PutLeft(lblDongaSCUp.Text.ToString().Trim(), ' ', 11);          string DongaSCBihar = alig.PutLeft(lblDongaSCBihar.Text.ToString().Trim(), ' ', 11);
            string DongaSGUp = alig.PutLeft(lblDongaSGUp.Text.ToString().Trim(), ' ', 11);          string DongaSGBihar = alig.PutLeft(lblDongaSGBihar.Text.ToString().Trim(), ' ', 11);

            #endregion

            #region Ondate
            string CrushDayCart = alig.PutLeft(lblCrushDayCart.Text.ToString().Trim(), ' ', 5);           string CrushDayCartWgt = alig.PutLeft(lblCrushDayCartWgt.Text.ToString().Trim(), ' ', 11);           string CrushDayCartAvg = alig.PutLeft(lblCrushDayCartAvg.Text.ToString().Trim(), ' ', 5);
            string CrushDayTrolleyS = alig.PutLeft(lblCrushDayTrolleyS.Text.ToString().Trim(), ' ', 5);   string CrushDayTrolleySWgt = alig.PutLeft(lblCrushDayTrolleySWgt.Text.ToString().Trim(), ' ', 11);   string CrushDayTrolleySAvg = alig.PutLeft(lblCrushDayTrolleySAvg.Text.ToString().Trim(), ' ', 5);
            string CrushDayTrolleyM = alig.PutLeft(lblCrushDayTrolleyM.Text.ToString().Trim(), ' ', 5);   string CrushDayTrolleyMWgt = alig.PutLeft(lblCrushDayTrolleyMWgt.Text.ToString().Trim(), ' ', 11);   string CrushDayTrolleyMAvg = alig.PutLeft(lblCrushDayTrolleyMAvg.Text.ToString().Trim(), ' ', 5);
            string CrushDayTrolleyL = alig.PutLeft(lblCrushDayTrolleyL.Text.ToString().Trim(), ' ', 5);   string CrushDayTrolleyLWgt = alig.PutLeft(lblCrushDayTrolleyLWgt.Text.ToString().Trim(), ' ', 11);   string CrushDayTrolleyLAvg = alig.PutLeft(lblCrushDayTrolleyLAvg.Text.ToString().Trim(), ' ', 5);
            string CrushDayCnt = alig.PutLeft(lblCrushDayCnt.Text.ToString().Trim(), ' ', 5);             string CrushDaycntWgt = alig.PutLeft(lblCrushDayCntWgt.Text.ToString().Trim(), ' ', 11);             string CrushDayCntAvg = alig.PutLeft(lblCrushDayCntAvg.Text.ToString().Trim(), ' ', 5);
            string CrushDayTotal = alig.PutLeft(lblCrushDayTotal.Text.ToString().Trim(), ' ', 5);         string CrushDayTotalWgt = alig.PutLeft(lblCrushTotalWgt.Text.ToString().Trim(), ' ', 11);            string CrushTotalAvg = alig.PutLeft(lblCrushTotalAvg.Text.ToString().Trim(), ' ', 5);
                                                                                                          string CrushDayUpWgt = alig.PutLeft(lblCrushUpWgt.Text.ToString().Trim(), ' ', 11);                  
                                                                                                          string CrushDayBiharWgt = alig.PutLeft(lblCrushBiharWgt.Text.ToString().Trim(), ' ', 11);
            string CrushSCDayUp = alig.PutLeft(lblCrushSCDayUp.Text.ToString().Trim(), ' ', 11);          string CrushSCDayBihar = alig.PutLeft(lblCrushSCDayBihar.Text.ToString().Trim(), ' ', 11);
            string CrushSGDayUp = alig.PutLeft(lblCrushSGDayUp.Text.ToString().Trim(), ' ', 11);          string CrushSGDayBihar = alig.PutLeft(lblCrushSGDayBihar.Text.ToString().Trim(), ' ', 11);

            #endregion

            #region Ondate
            string CrushToDayCart = alig.PutLeft(lblCrushToDayCart.Text.ToString().Trim(), ' ', 5);          string CrushToDayCartWgt = alig.PutLeft(lblCrushToDayCartWgt.Text.ToString().Trim(), ' ', 11);            string CrushToDayCartAvg = alig.PutLeft(lblCrushToDayCartAvg.Text.ToString().Trim(), ' ', 5);
            string CrushToDayTrolleyS = alig.PutLeft(lblCrushToDayTrolleyS.Text.ToString().Trim(), ' ', 5);  string CrushToDayTrolleySWgt = alig.PutLeft(lblCrushToDayTrolleySWgt.Text.ToString().Trim(), ' ', 11);    string CrushToDayTrolleySAvg = alig.PutLeft(lblCrushToDayTrolleySAvg.Text.ToString().Trim(), ' ', 5);
            string CrushToDayTrolleyM = alig.PutLeft(lblCrushToDayTrolleyM.Text.ToString().Trim(), ' ', 5);  string CrushToDayTrolleyMWgt = alig.PutLeft(lblCrushToDayTrolleyMWgt.Text.ToString().Trim(), ' ', 11);    string CrushToDayTrolleyMAvg = alig.PutLeft(lblCrushToDayTrolleyMAvg.Text.ToString().Trim(), ' ', 5);
            string CrushToDayTrolleyL = alig.PutLeft(lblCrushToDayTrolleyL.Text.ToString().Trim(), ' ', 5);  string CrushToDayTrolleyLWgt = alig.PutLeft(lblCrushToDayTrolleyLWgt.Text.ToString().Trim(), ' ', 11);    string CrushToDayTrolleyLAvg = alig.PutLeft(lblCrushToDayTrolleyLAvg.Text.ToString().Trim(), ' ', 5);
            string CrushToDayCnt = alig.PutLeft(lblCrushToDayCnt.Text.ToString().Trim(), ' ', 5);            string CrushToDaycntWgt = alig.PutLeft(lblCrushToDayCntWgt.Text.ToString().Trim(), ' ', 11);              string CrushToDayCntAvg = alig.PutLeft(lblCrushToDayCntAvg.Text.ToString().Trim(), ' ', 5);
            string CrushToDayTotal = alig.PutLeft(lblCrushToDayTotal.Text.ToString().Trim(), ' ', 5);        string CrushToDayTotalWgt = alig.PutLeft(lblCrushTodtTotalWgt.Text.ToString().Trim(), ' ', 11);             string CrushToDayTotalAvg = alig.PutLeft(lblCrushTodtTotalAvg.Text.ToString().Trim(), ' ', 5);
                                                                                                             string CrushToDayUpWgt = alig.PutLeft(lblCrushTodtUpWgt.Text.ToString().Trim(), ' ', 11);
                                                                                                             string CrushToDayBiharWgt = alig.PutLeft(lblCrushTodtBiharWgt.Text.ToString().Trim(), ' ', 11);
            string CrushSCToDayUp = alig.PutLeft(lblCrushSCToDayUp.Text.ToString().Trim(), ' ', 12);           string CrushSCToDayBihar = alig.PutLeft(lblCrushSCToDayBihar.Text.ToString().Trim(), ' ', 12);
            string CrushSGToDayUp = alig.PutLeft(lblCrushSGToDayUp.Text.ToString().Trim(), ' ', 12);           string CrushSGToDayBihar = alig.PutLeft(lblCrushSGToDayBihar.Text.ToString().Trim(), ' ', 12);

            #endregion

            strb.Append("\r\n");
            strb.Append("CART       |" + Yardcart + "    " + YardcartWgt + "    |" + Dongacart + "     " + DongaCartWgt + "    |" + CrushDayCart + "     " + CrushDayCartWgt + "     " + CrushDayCartAvg + "    |" + CrushToDayCart + "     " + CrushToDayCartWgt + "     " + CrushToDayCartAvg+ "|                       |");
            strb.Append("\r\n" + "           |                        |                         |                                   |                               |Bihar: " + YardSCBihar + "     |");
            strb.Append("\r\n");
            strb.Append("Trolley -S |"+YardTrolleyS +"    "+ YardTrolleySWgt + "    |" + DongaTrolleyS + "     " + DongaTrolleySWgt + "    |" + CrushDayTrolleyS + "     " + CrushDayTrolleySWgt + "     " + CrushDayTrolleySAvg + "    |" + CrushToDayTrolleyS + "     " + CrushToDayTrolleySWgt + "     " + CrushToDayTrolleySAvg + "|         Gate          |");
            strb.Append("\r\n" + "           |                        |                         |                                   |                               |UP   : " + YardSGUp + "     |");
            strb.Append("\r\n");
            strb.Append("Trolley -M |"+ YardTrolleyM + "    " + YardTrolleyMWgt + "    |" + DongaTrolleyM + "     " + DongaTrolleyMWgt + "    |" + CrushDayTrolleyM + "     " + CrushDayTrolleyMWgt + "     " + CrushDayTrolleyMAvg + "    |" + CrushToDayTrolleyM + "     " + CrushToDayTrolleyMWgt + "     " + CrushToDayTrolleyMAvg + "|                       |");
            strb.Append("\r\n" + "           |                        |                         |                                   |                               |Bihar: " + YardSGBihar + "     |");
            strb.Append("\r\n");
            strb.Append("Trolley -L |"+ YardTrolleyL + "    " + YardTrolleyLWgt + "    |" + DongaTrolleyL + "     " + DongaTrolleyLWgt + "    |" + CrushDayTrolleyL + "     " + CrushDayTrolleyLWgt + "     " + CrushDayTrolleyLAvg + "    |" + CrushToDayTrolleyL + "     " + CrushToDayTrolleyLWgt + "     " + CrushToDayTrolleyLAvg + "|-----------------------|");
            strb.Append("\r\n");
            strb.Append("-----------|------------------------|-------------------------|-----------------------------------|-------------------------------" + "|<------ At Donga ----->|");
            strb.Append("\r\n");
            strb.Append("Centre :   |"+ Yardcnt + "    " + YardcntWgt + "    |" + DongaCnt + "     " + DongacntWgt + "    |" + CrushDayCnt + "     " + CrushDaycntWgt + "     " + CrushDayCntAvg + "    |" + CrushToDayCnt + "     " + CrushToDaycntWgt + "     " + CrushToDayCntAvg + "|         Centre :      |");
            strb.Append("\r\n");
            strb.Append("-----------|------------------------|-------------------------|-----------------------------------|-------------------------------" + "|                       |");
            strb.Append("\r\n");
            strb.Append("Total  :   |"+ YardTotal + "    " + YardTotalWgt + "    |" + DongaTotal + "     " + DongaTotalWgt + "    |" + CrushDayTotal + "     " + CrushDayTotalWgt + "     " + CrushTotalAvg + "    |" + CrushToDayTotal + "     " + CrushToDayTotalWgt + "     " + CrushToDayTotalAvg + "|UP   : " + DongaSCUp + "     |");
            strb.Append("\r\n");
            strb.Append("-----------|------------------------|-------------------------|-----------------------------------|-------------------------------" + "|                       |");
            strb.Append("\r\n");
            strb.Append("UP  :      |"+ YardUp + "    " + YardUpWgt + "    |" + DongaUp + "     " + DongaUpWgt + "    |          "+ CrushDayUpWgt + "              |          " + CrushDayUpWgt + "          |Bihar: " + DongaSCBihar + "     |");
            strb.Append("\r\n");
            strb.Append("-----------|------------------------|-------------------------|-----------------------------------|-------------------------------" + "|         Gate          |");
            strb.Append("\r\n");
            strb.Append("Bihar :    |"+ YardBihar + "    " + YardBiharWgt + "    |" + DongaBihar + "     " + DongaBiharWgt + "    |          " + CrushDayBiharWgt + "              |          " + CrushDayBiharWgt + "          |UP   : " + DongaSGUp + "     |");
            strb.Append("\r\n" + "           |                        |                         |                                   |                               |                       |");
            strb.Append("\r\n");
            strb.Append("==================================================================================================================================|Bihar: " + DongaSGBihar + "     |");
            strb.Append("\r\n");
            strb.Append("Shift A      <----- 06 AM To 2 PM ----->  |  Shift B     <----- 02 PM To 10 PM -----> |   Shift C   <----- 10 PM To 06 AM ----->  |-----------------------|");
            strb.Append("\r\n");   
            strb.Append("                   Weight      Total      |                      Weight      Total    |                       Weight     Total    |<----OnDate Crushed--->|");
            strb.Append("\r\n");
            strb.Append("==========================================|===========================================|===========================================|         Centre :      |");

            #region HOUR1
            string sftA6wgt = alig.PutLeft(lblsftA6wgt.Text.ToString().Trim(), ' ', 11);    string sftA6RuningTotal = alig.PutLeft(lblsftA6RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftA7wgt = alig.PutLeft(lblsftA7wgt.Text.ToString().Trim(), ' ', 11);     string sftA7RuningTotal = alig.PutLeft(lblsftA7RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftA8wgt = alig.PutLeft(lblsftA8wgt.Text.ToString().Trim(), ' ', 11);     string sftA8RuningTotal = alig.PutLeft(lblsftA8RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftA9wgt = alig.PutLeft(lblsftA9wgt.Text.ToString().Trim(), ' ', 11);     string sftA9RuningTotal = alig.PutLeft(lblsftA9RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftA10wgt = alig.PutLeft(lblsftA10wgt.Text.ToString().Trim(), ' ', 11);   string sftA10RuningTotal = alig.PutLeft(lblsftA10RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftA11wgt = alig.PutLeft(lblsftA11wgt.Text.ToString().Trim(), ' ', 11);   string sftA11RuningTotal = alig.PutLeft(lblsftA11RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftA12wgt = alig.PutLeft(lblsftA12wgt.Text.ToString().Trim(), ' ', 11);   string sftA12RuningTotal = alig.PutLeft(lblsftA12RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftA13wgt = alig.PutLeft(lblsftA13wgt.Text.ToString().Trim(), ' ', 11);   string sftA13RuningTotal = alig.PutLeft(lblsftA13RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftAtotalwgt = alig.PutLeft(lblsftAtotalwgt.Text.ToString().Trim(), ' ', 11); 
            #endregion

            #region HOUR2
            string sftB14wgt = alig.PutLeft(lblsftB14wgt.Text.ToString().Trim(), ' ', 11);  string sftB14RuningTotal = alig.PutLeft(lblsftB14RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftB15wgt = alig.PutLeft(lblsftB15wgt.Text.ToString().Trim(), ' ', 11);  string sftB15RuningTotal = alig.PutLeft(lblsftB15RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftB16wgt = alig.PutLeft(lblsftB16wgt.Text.ToString().Trim(), ' ', 11);  string sftB16RuningTotal = alig.PutLeft(lblsftB16RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftB17wgt = alig.PutLeft(lblsftB17wgt.Text.ToString().Trim(), ' ', 11);  string sftB17RuningTotal = alig.PutLeft(lblsftB17RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftB18wgt = alig.PutLeft(lblsftB18wgt.Text.ToString().Trim(), ' ', 11);  string sftB18RuningTotal = alig.PutLeft(lblsftB18RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftB19wgt = alig.PutLeft(lblsftB19wgt.Text.ToString().Trim(), ' ', 11);  string sftB19RuningTotal = alig.PutLeft(lblsftB19RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftB20wgt = alig.PutLeft(lblsftB20wgt.Text.ToString().Trim(), ' ', 11);  string sftB20RuningTotal = alig.PutLeft(lblsftB20RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftB21wgt = alig.PutLeft(lblsftB21wgt.Text.ToString().Trim(), ' ', 11);  string sftB21RuningTotal = alig.PutLeft(lblsftB21RuningTotal.Text.ToString().Trim(), ' ', 11);
            #endregion

            #region HOUR3
            string sftC22wgt = alig.PutLeft(lblsftC22wgt.Text.ToString().Trim(), ' ', 11); string sftC22RuningTotal = alig.PutLeft(lblsftC22RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftC23wgt = alig.PutLeft(lblsftC23wgt.Text.ToString().Trim(), ' ', 11); string sftC23RuningTotal = alig.PutLeft(lblsftC23RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftC0wgt = alig.PutLeft(lblsftC0wgt.Text.ToString().Trim(), ' ', 11);   string sftC0RuningTotal = alig.PutLeft(lblsftC0RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftC1wgt = alig.PutLeft(lblsftC1wgt.Text.ToString().Trim(), ' ', 11);   string sftC1RuningTotal = alig.PutLeft(lblsftC1RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftC2wgt = alig.PutLeft(lblsftC2wgt.Text.ToString().Trim(), ' ', 11);   string sftC2RuningTotal = alig.PutLeft(lblsftC2RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftC3wgt = alig.PutLeft(lblsftC3wgt.Text.ToString().Trim(), ' ', 11);   string sftC3RuningTotal = alig.PutLeft(lblsftC3RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftC4wgt = alig.PutLeft(lblsftC4wgt.Text.ToString().Trim(), ' ', 11);   string sftC4RuningTotal = alig.PutLeft(lblsftC4RuningTotal.Text.ToString().Trim(), ' ', 11);
            string sftC5wgt = alig.PutLeft(lblsftC5wgt.Text.ToString().Trim(), ' ', 11);   string sftC5RuningTotal = alig.PutLeft(lblsftC5RuningTotal.Text.ToString().Trim(), ' ', 11);
            #endregion

            strb.Append("\r\n                                          |                                           |                                           |                       |");
            strb.Append("\r\n");
            strb.Append("6 AM To  7  AM"+ sftA6wgt + ""+ sftA6RuningTotal+ "      |   2 PM To  3  PM" + sftB14wgt + "" + sftB14RuningTotal + "    |  10 PM To 11  PM" + sftC22wgt + "" + sftC22RuningTotal + "    |UP   : " + CrushSCDayUp + "     | ");
            strb.Append("\r\n                                          |                                           |                                           |                       |");
            strb.Append("\r\n");
            strb.Append("7 AM To  8  AM"+ sftA7wgt + "" + sftA7RuningTotal + "      |   3 PM To  4  PM" + sftB15wgt + "" + sftB15RuningTotal + "    |  11 PM To 12  AM" + sftC23wgt + "" + sftC23RuningTotal + "    |Bihar: " + CrushSCDayBihar + "     | ");
            strb.Append("\r\n                                          |                                           |                                           |         Gate          |");
            strb.Append("\r\n");
            strb.Append("8 AM To  9  AM"+ sftA8wgt + "" + sftA8RuningTotal + "      |   4 PM To  5  PM" + sftB16wgt + "" + sftB16RuningTotal + "    |  12 AM To  1  AM" + sftC0wgt + "" + sftC0RuningTotal + "    |UP   : " + CrushSGDayUp + "     | ");
            strb.Append("\r\n                                          |                                           |                                           |                       |");
            strb.Append("\r\n");
            strb.Append("9 AM To 10  AM"+ sftA9wgt + "" + sftA9RuningTotal + "      |   5 PM To  6  PM" + sftB17wgt + "" + sftB17RuningTotal + "    |   1 AM To  2  AM" + sftC1wgt + "" + sftC1RuningTotal + "    |Bihar: " + CrushSGDayBihar + "     | ");
            strb.Append("\r\n                                          |                                           |                                           |-----------------------|");
            strb.Append("\r\n");
            strb.Append("10 AM To 11 AM"+ sftA10wgt + "" + sftA10RuningTotal + "      |   6 PM To  7  PM" + sftB18wgt + "" + sftB18RuningTotal + "    |   2 AM To  3  AM" + sftC2wgt + "" + sftC2RuningTotal + "    |<----ToDate Crushed--->| ");
            strb.Append("\r\n                                          |                                           |                                           |         Centre :      |");
            strb.Append("\r\n");
            strb.Append("11 AM To 12 PM"+ sftA11wgt + "" + sftA11RuningTotal + "      |   7 PM To  8  PM" + sftB19wgt + "" + sftB19RuningTotal + "    |   3 AM To  4  AM" + sftC3wgt + "" + sftC3RuningTotal + "    |UP   :" + CrushSCToDayUp + "     |  ");
            strb.Append("\r\n                                          |                                           |                                           |                       |");
            strb.Append("\r\n");
            strb.Append("12 PM To 1  PM" + sftA12wgt + "" + sftA12RuningTotal + "      |   8 PM To  9  PM" + sftB20wgt + "" + sftB20RuningTotal + "    |   4 AM To  5  AM" + sftC4wgt + "" + sftC4RuningTotal + "    |Bihar:" + CrushSCToDayBihar + "     |  ");
            strb.Append("\r\n                                          |                                           |                                           |         Gate          |");
            strb.Append("\r\n");
            strb.Append("1 PM To  2  PM" + sftA13wgt + "" + sftA13RuningTotal + "      |   9 PM To  10 PM" + sftB21wgt + "" + sftB21RuningTotal + "    |   5 AM To  6  AM" + sftC5wgt + "" + sftC5RuningTotal + "    |UP   :" + CrushSGToDayUp + "     | ");
            strb.Append("\r\n");
            strb.Append("------------------------------------------|-------------------------------------------|-------------------------------------------|                       |");
            strb.Append("\r\n");
            strb.Append("Total--       " + sftAtotalwgt + "                 |                 " + sftAtotalwgt + "               |                 " + sftAtotalwgt + "               |Bihar:" + CrushSGToDayBihar + "     | ");
            strb.Append("\r\n");
            strb.Append("===========================================================================================================================================================");
            strb.Append("\r\n");
            strb.Append("\r\n");
            #region HOUR3
            string RateCrush = alig.PutLeft(lblRateCrush.Text.ToString().Trim(), ' ', 11); 
            string sixamTosixpmCrush = alig.PutLeft(lbl6amTo6pmCrush.Text.ToString().Trim(), ' ', 11);
            string totalcrush = alig.PutLeft(lbltotalcrush.Text.ToString().Trim(), ' ', 11); 
            string yesterday = alig.PutLeft(lblyesterday.Text.ToString().Trim(), ' ', 11); 
            string ExpectedCrush = alig.PutLeft(lblExpectedCrush.Text.ToString().Trim(), ' ', 11);
            string sixpmTosixamCrush = alig.PutLeft(lbl6pmTo6amCrush.Text.ToString().Trim(), ' ', 11);

            #endregion
            strb.Append("Rate Of Crush      " + RateCrush + "  Expected Cane Crush (AVG): " + ExpectedCrush);
            strb.Append("\r\n");
            strb.Append("\r\n");
            strb.Append("6 AM  TO   6  PM   " + sixamTosixpmCrush + "  6 PM  TO   6  AM           " + sixpmTosixamCrush);
            strb.Append("\r\n");
            strb.Append("\r\n");
            strb.Append("Total Crushed      " + totalcrush);
            strb.Append("\r\n");
            strb.Append("\r\n");
            strb.Append("Crush Yesterday    " + yesterday);
            strb.Append("\r\n");
            strb.Append("\r\n");
            FileStream fs = new FileStream("HCrushing Report.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
            fs.SetLength(0);
            StreamWriter sw = new StreamWriter(fs);
            sw.Write(strb);
            sw.Close();
            fs.Close();
            frmTextReport frm = new frmTextReport("HCrushing Report.txt", strb.ToString());
            frm.ShowDialog();
            
        }

        private void GetFormat()
        {
            lbltime.Text = OracleDb.get_String(@"select Format(GETDATE(),'HH:MI')", Constr.constr);

            //token
            lblYardcart.Text = "    0"; lblYardcartWgt.Text = "    0.00";
            lblYardTrolleyS.Text = "    0"; lblYardTrolleySWgt.Text = "    0.00";
            lblYardTrolleyM.Text = "    0"; lblYardTrolleyMWgt.Text = "    0.00";
            lblYardTrolleyL.Text = "    0"; lblYardTrolleyLWgt.Text = "    0.00";
            lblYardcnt.Text = "    0"; lblYardcntWgt.Text = "    0.00";
            //lblYardcnt2.Text = "    0"; lblYardcnt2Wgt.Text = "    0.00";
            lblYardTotal.Text = "    0"; lblYardTotalWgt.Text = "    0.00";

            //Gross
            //lblDongacnt2.Text = "    0"; lblDongacnt2Wgt.Text = "    0.00";
            lblDongaCnt.Text = "    0"; lblDongacntWgt.Text = "    0.00";
            lblDongaTrolleyL.Text = "    0"; lblDongaTrolleyLWgt.Text = "    0.00";
            lblDongaTrolleyM.Text = "    0"; lblDongaTrolleyMWgt.Text = "    0.00";
            lblDongaTrolleyS.Text = "    0"; lblDongaTrolleySWgt.Text = "    0.00";
            lblDongacart.Text = "    0"; lblDongaCartWgt.Text = "    0.00";
            lblDongaTotal.Text = "    0"; lblDongaTotalWgt.Text = "    0.00";

            //Ondate
            //lblCrushDayCnt2.Text = "    0"; lblCrushDayCnt2Wgt.Text = "    0.00";
            lblCrushDayCartAvg.Text = "    0.00";
            lblCrushDayCnt.Text = "    0"; lblCrushDayCntWgt.Text = "    0.00"; lblCrushDayTrolleySAvg.Text = "    0.00";
            lblCrushDayTrolleyL.Text = "    0"; lblCrushDayTrolleyLWgt.Text = "    0.00"; lblCrushDayTrolleyMAvg.Text = "    0.00";
            lblCrushDayTrolleyM.Text = "    0"; lblCrushDayTrolleyMWgt.Text = "    0.00"; lblCrushDayTrolleyLAvg.Text = "    0.00";
            lblCrushDayTrolleyS.Text = "    0"; lblCrushDayTrolleySWgt.Text = "    0.00"; lblCrushDayCntAvg.Text = "    0.00";
            lblCrushDayCart.Text = "    0"; lblCrushDayCartWgt.Text = "    0.00"; //lblCrushDayCnt2Avg.Text = "    0.00";
            lblCrushDayTotal.Text = "    0"; lblCrushTotalWgt.Text = "    0.00"; lblCrushTotalAvg.Text = "    0.00";

            //Todate
            //lblCrushToDayCnt2.Text = "    0"; lblCrushToDayCnt2Wgt.Text = "    0.00"; lblCrushToDayCnt2Avg.Text = "    0.00";
            lblCrushToDayCnt.Text = "    0"; lblCrushToDayCntWgt.Text = "    0.00"; lblCrushToDayCntAvg.Text = "    0.00";
            lblCrushToDayTrolleyL.Text = "    0"; lblCrushToDayTrolleyLWgt.Text = "    0.00"; lblCrushToDayTrolleyLAvg.Text = "    0.00";
            lblCrushToDayTrolleyM.Text = "    0"; lblCrushToDayTrolleyMWgt.Text = "    0.00"; lblCrushToDayTrolleyMAvg.Text = "    0.00";
            lblCrushToDayTrolleyS.Text = "    0"; lblCrushToDayTrolleySWgt.Text = "    0.00"; lblCrushToDayTrolleySAvg.Text = "    0.00";
            lblCrushToDayCart.Text = "    0"; lblCrushToDayCartWgt.Text = "    0.00"; lblCrushToDayCartAvg.Text = "    0.00";
            lblCrushToDayTotal.Text = "    0"; lblCrushTodtTotalWgt.Text = "    0.00"; lblCrushTodtTotalAvg.Text = "    0.00";

            // 06 AM TO 02 PM                     ToDate
            lblsftA6wgt.Text = "    0.00"; lblsftA13RuningTotal.Text = "    0.00";
            lblsftA7wgt.Text = "    0.00"; lblsftA12RuningTotal.Text = "    0.00";
            lblsftA8wgt.Text = "    0.00"; lblsftA11RuningTotal.Text = "    0.00";
            lblsftA9wgt.Text = "    0.00"; lblsftA10RuningTotal.Text = "    0.00";
            lblsftA10wgt.Text = "    0.00"; lblsftA9RuningTotal.Text = "    0.00";
            lblsftA11wgt.Text = "    0.00"; lblsftA8RuningTotal.Text = "    0.00";
            lblsftA12wgt.Text = "    0.00"; lblsftA7RuningTotal.Text = "    0.00";
            lblsftA13wgt.Text = "    0.00"; lblsftA6RuningTotal.Text = "    0.00";
            lblsftAtotalwgt.Text = "    0.00";

            // 02 PM TO 10 PM                     ToDate
            lblsftB21wgt.Text = "    0.00"; lblsftB21RuningTotal.Text = "    0.00";
            lblsftB20wgt.Text = "    0.00"; lblsftB20RuningTotal.Text = "    0.00";
            lblsftB19wgt.Text = "    0.00"; lblsftB19RuningTotal.Text = "    0.00";
            lblsftB18wgt.Text = "    0.00"; lblsftB18RuningTotal.Text = "    0.00";
            lblsftB17wgt.Text = "    0.00"; lblsftB17RuningTotal.Text = "    0.00";
            lblsftB16wgt.Text = "    0.00"; lblsftB16RuningTotal.Text = "    0.00";
            lblsftB15wgt.Text = "    0.00"; lblsftB15RuningTotal.Text = "    0.00";
            lblsftB14wgt.Text = "    0.00"; lblsftB14RuningTotal.Text = "    0.00";
            lblsftBtotalwgt.Text = "    0.00";

            // 02 PM TO 10 PM                     ToDate
            lblsftC5wgt.Text = "    0.00"; lblsftC5RuningTotal.Text = "    0.00";
            lblsftC4wgt.Text = "    0.00"; lblsftC4RuningTotal.Text = "    0.00";
            lblsftC3wgt.Text = "    0.00"; lblsftC3RuningTotal.Text = "    0.00";
            lblsftC2wgt.Text = "    0.00"; lblsftC2RuningTotal.Text = "    0.00";
            lblsftC1wgt.Text = "    0.00"; lblsftC1RuningTotal.Text = "    0.00";
            lblsftC0wgt.Text = "    0.00"; lblsftC0RuningTotal.Text = "    0.00";
            lblsftC23wgt.Text = "    0.00"; lblsftC23RuningTotal.Text = "    0.00";
            lblsftC22wgt.Text = "    0.00"; lblsftC22RuningTotal.Text = "    0.00";
            lblsftCtotalwgt.Text = "    0.00";

            //details
            lblRateCrush.Text = "    0.00"; lblExpectedCrush.Text = "    0.00";
            lbl6amTo6pmCrush.Text = "    0.00"; lbl6pmTo6amCrush.Text = "    0.00";
            lbltotalcrush.Text = "    0.00";
            if (IsReferesh)
            {
                #region Label Update
                getqty();
                lblYardcart.Update(); lblYardcartWgt.Update();
                lblYardTrolleyS.Update(); lblYardTrolleySWgt.Update();
                lblYardTrolleyM.Update(); lblYardTrolleyMWgt.Update();
                lblYardTrolleyL.Update(); lblYardTrolleyLWgt.Update();
                lblYardcnt.Update(); lblYardcntWgt.Update();
                // lblYardcnt2.Update(); lblYardcnt2Wgt.Update();
                lblYardTotal.Update(); lblYardTotalWgt.Update();

                //Gross
                //lblDongacnt2.Update(); lblDongacnt2Wgt.Update();
                lblDongaCnt.Update(); lblDongacntWgt.Update();
                lblDongaTrolleyL.Update(); lblDongaTrolleyLWgt.Update();
                lblDongaTrolleyM.Update(); lblDongaTrolleyMWgt.Update();
                lblDongaTrolleyS.Update(); lblDongaTrolleySWgt.Update();
                lblDongacart.Update(); lblDongaCartWgt.Update();
                lblDongaTotal.Update(); lblDongaTotalWgt.Update();

                //Ondate
                //lblCrushDayCnt2.Update(); lblCrushDayCnt2Wgt.Update(); 
                lblCrushDayCartAvg.Update();
                lblCrushDayCnt.Update(); lblCrushDayCntWgt.Update(); lblCrushDayTrolleySAvg.Update();
                lblCrushDayTrolleyL.Update(); lblCrushDayTrolleyLWgt.Update(); lblCrushDayTrolleyMAvg.Update();
                lblCrushDayTrolleyM.Update(); lblCrushDayTrolleyMWgt.Update(); lblCrushDayTrolleyLAvg.Update();
                lblCrushDayTrolleyS.Update(); lblCrushDayTrolleySWgt.Update(); lblCrushDayCntAvg.Update();
                lblCrushDayCart.Update(); lblCrushDayCartWgt.Update(); //lblCrushDayCnt2Avg.Update();
                lblCrushDayTotal.Update(); lblCrushTotalWgt.Update(); lblCrushTotalAvg.Update();

                //Todate
                // lblCrushToDayCnt2.Update(); lblCrushToDayCnt2Wgt.Update(); lblCrushToDayCnt2Avg.Update();
                lblCrushToDayCnt.Update(); lblCrushToDayCntWgt.Update(); lblCrushToDayCntAvg.Update();
                lblCrushToDayTrolleyL.Update(); lblCrushToDayTrolleyLWgt.Update(); lblCrushToDayTrolleyLAvg.Update();
                lblCrushToDayTrolleyM.Update(); lblCrushToDayTrolleyMWgt.Update(); lblCrushToDayTrolleyMAvg.Update();
                lblCrushToDayTrolleyS.Update(); lblCrushToDayTrolleySWgt.Update(); lblCrushToDayTrolleySAvg.Update();
                lblCrushToDayCart.Update(); lblCrushToDayCartWgt.Update(); lblCrushToDayCartAvg.Update();
                lblCrushToDayTotal.Update(); lblCrushTodtTotalWgt.Update(); lblCrushTodtTotalAvg.Update();

                // 06 AM TO 02 PM                     ToDate
                lblsftA6wgt.Update(); lblsftA13RuningTotal.Update();
                lblsftA7wgt.Update(); lblsftA12RuningTotal.Update();
                lblsftA8wgt.Update(); lblsftA11RuningTotal.Update();
                lblsftA9wgt.Update(); lblsftA10RuningTotal.Update();
                lblsftA10wgt.Update(); lblsftA9RuningTotal.Update();
                lblsftA11wgt.Update(); lblsftA8RuningTotal.Update();
                lblsftA12wgt.Update(); lblsftA7RuningTotal.Update();
                lblsftA13wgt.Update(); lblsftA6RuningTotal.Update();
                lblsftAtotalwgt.Update();

                // 02 PM TO 10 PM                     ToDate
                lblsftB21wgt.Update(); lblsftB21RuningTotal.Update();
                lblsftB20wgt.Update(); lblsftB20RuningTotal.Update();
                lblsftB19wgt.Update(); lblsftB19RuningTotal.Update();
                lblsftB18wgt.Update(); lblsftB18RuningTotal.Update();
                lblsftB17wgt.Update(); lblsftB17RuningTotal.Update();
                lblsftB16wgt.Update(); lblsftB16RuningTotal.Update();
                lblsftB15wgt.Update(); lblsftB15RuningTotal.Update();
                lblsftB14wgt.Update(); lblsftB14RuningTotal.Update();
                lblsftBtotalwgt.Update();

                // 02 PM TO 10 PM                     ToDate
                lblsftC5wgt.Update(); lblsftC5RuningTotal.Update();
                lblsftC4wgt.Update(); lblsftC4RuningTotal.Update();
                lblsftC3wgt.Update(); lblsftC3RuningTotal.Update();
                lblsftC2wgt.Update(); lblsftC2RuningTotal.Update();
                lblsftC1wgt.Update(); lblsftC1RuningTotal.Update();
                lblsftC0wgt.Update(); lblsftC0RuningTotal.Update();
                lblsftC23wgt.Update(); lblsftC23RuningTotal.Update();
                lblsftC22wgt.Update(); lblsftC22RuningTotal.Update();
                lblsftCtotalwgt.Update();

                //details
                lblRateCrush.Update(); lblExpectedCrush.Update();
                lbl6amTo6pmCrush.Update(); lbl6pmTo6amCrush.Update();
                lbltotalcrush.Update();
                #endregion
            }


            // Thread.Sleep(500);
        }

        private void label150_Click(object sender, EventArgs e)
        {

        }

        private void label156_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)//refresh
        {
            IsReferesh = true;
            GetReportdt();
            dateTimePicker1.Value = Convert.ToDateTime(getdt.ToString());
            GetData();

        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                timer1.Stop();
                GetReportdt();
                GetData();
                dateTimePicker1.Value = Convert.ToDateTime(getdt.ToString());
                lbltime.Text = OracleDb.get_String(@"select Format(GETDATE(),'HH:mm')", Constr.constr);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                timer1.Interval = 1000 * 30;
                timer1.Start();

            }
        }
        
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            getdt = dateTimePicker1.Value.ToString("dd-MMM-yyyy");
            button1.Focus();
            getqty();
            GetData();
        }

        private void lbltime_TextChanged(object sender, EventArgs e)
        {
            //string closetime = DateTime.Now.ToString("HHmm");
            //int _close = 0;
            //int.TryParse(closetime.ToString(), out _close);
            //if (_close == _time)
            //{
            //    GetReportdt();
            //    dateTimePicker1.Value = Convert.ToDateTime(getdt.ToString()); 
            //}
            getqty();
        }
    }
}
