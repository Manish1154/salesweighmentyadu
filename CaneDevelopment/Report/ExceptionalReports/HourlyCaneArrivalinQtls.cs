using sql_san;
using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Classes.Weighment;

namespace CaneDevelopment.Report
{

    public partial class HourlyCaneArrivalinQtls : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        Alignment alig = new Alignment();
        Decimal TruckAvg = 0, CardAvg = 0, TrolleyAvg = 0;
        public HourlyCaneArrivalinQtls()
        {
            InitializeComponent();
        }
        private void PresssMudBookingReport_Load(object sender, EventArgs e)
        {
            san_form1.start();
            DateTime dtCur = GWControl.GetCrussDate();
            dtpToDDate.Value = dtCur;
            getAvg();
            Binddate();
            BindToday();

        }

        private void getAvg()
        {

            DataRow dr = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(t_gross-t_tare-t_joona),0) as net_wt from vib_truckdat where  t_tare > 0 ", Constr.constr);
            if (dr != null)
            {
                int yardtotal = 0;
                decimal total = 0;
                int.TryParse(dr["Nof"].ToString(), out yardtotal);
                decimal.TryParse(dr["Net_wt"].ToString(), out total);
                if (total > 0)
                {
                    TruckAvg = Math.Round(total / yardtotal, 2);
                }
            }
            WReport objWR = new WReport();
            DataTable dt = objWR.GetondateCrushDataWD();
            for (int a = 0; a < dt.Rows.Count; a++)
            {
                if (dt.Rows[a]["m_mode"].ToString() == "1")
                {
                    int yardtotal = 0;
                    decimal total = 0;
                    int.TryParse(dt.Rows[a]["Nof"].ToString(), out yardtotal);
                    decimal.TryParse(dt.Rows[a]["Net_wt"].ToString(), out total);
                    if (total > 0)
                    {
                        CardAvg = Math.Round(total / yardtotal, 2);
                    }
                }
                else if (dt.Rows[a]["m_mode"].ToString() == "2")
                {
                    int yardtotal = 0;
                    decimal total = 0;
                    int.TryParse(dt.Rows[a]["Nof"].ToString(), out yardtotal);
                    decimal.TryParse(dt.Rows[a]["Net_wt"].ToString(), out total);
                    if (total > 0)
                    {
                        TrolleyAvg = Math.Round(total / yardtotal, 2);
                    }
                }
            }
        }

        private void Binddate()
        {
            txtt.Text = dtpToDDate.Value.ToString("dd-MMM-yyyy");
            var yesterday = DateTime.Parse(dtpToDDate.Value.ToString()).AddDays(-1);
            txty.Text = yesterday.ToString("dd-MMM-yyyy");
            var Byesterday = DateTime.Parse(dtpToDDate.Value.ToString()).AddDays(-2);
            txtby.Text = Byesterday.ToString("dd-MMM-yyyy");
        }
        private void BindToday()
        {
            BindByDate(dtpToDDate.Value, "txtt");
            BindByDate(dtpToDDate.Value.AddDays(-1), "txty");
            BindByDate(dtpToDDate.Value.AddDays(-2), "txtby");
            DateTime dtCur = GWControl.GetCrussDate();
            if (dtCur.Hour == 6)
            {
                //lblvariance.Text = "Variance upto 6-7 Hrs.-->>";
                lblvariance.Text = "";
                txtVYC.Text = txtVYT.Text = txtVYTruck.Text = "";
                txtVYT.Text = txtVTT.Text = txtVTTRUCK.Text = "";
            }
            else
            {
                int varhours = dtCur.Hour;
                if (varhours == 0)
                {
                    varhours = 23;
                }
                else
                {
                    varhours = varhours - 1;
                }
                lblvariance.Text = "Variance upto " + varhours.ToString() + "-" + (varhours + 1).ToString() + " Hrs.-->>";
                int LastControlID = Convert.ToInt32(getControlID(varhours));
                TextBox tbx;
                decimal TCartToDay = 0, TTrollyToDay = 0, TTruckToDay = 0;
                decimal TCartYesterday = 0, TTrollyYesterday = 0, TTruckYesterday = 0;
                decimal TCartBYesterday = 0, TTrollyBYesterday = 0, TTruckBYesterday = 0;
                for (int i = 0; i <= LastControlID; i++)
                {
                    #region Todat
                    string TrolleyControl = "txtt" + "c" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        decimal TodayCart = Convert.ToDecimal(tbx.Text);
                        TCartToDay = TCartToDay + TodayCart;
                    }
                    TrolleyControl = "txtt" + "t" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        decimal TodayTrolley = Convert.ToDecimal(tbx.Text);
                        TTrollyToDay = TTrollyToDay + TodayTrolley;
                    }

                    TrolleyControl = "txtt" + "tt" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        decimal TodayTruck = Convert.ToDecimal(tbx.Text);
                        TTruckToDay = TTruckToDay + TodayTruck;
                    }
                    #endregion

                    #region Yesterday
                    TrolleyControl = "txty" + "c" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        decimal TodayCart = Convert.ToDecimal(tbx.Text);
                        TCartYesterday = TCartYesterday + TodayCart;
                    }
                    TrolleyControl = "txty" + "t" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        decimal TodayTrolley = Convert.ToDecimal(tbx.Text);
                        TTrollyYesterday = TTrollyYesterday + TodayTrolley;
                    }

                    TrolleyControl = "txty" + "tt" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        decimal TodayTruck = Convert.ToDecimal(tbx.Text);
                        TTruckYesterday = TTruckYesterday + TodayTruck;
                    }
                    #endregion

                    #region BeforeYesterday
                    TrolleyControl = "txtby" + "c" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        decimal TodayCart = Convert.ToDecimal(tbx.Text);
                        TCartBYesterday = TCartBYesterday + TodayCart;
                    }
                    TrolleyControl = "txtby" + "t" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        decimal TodayTrolley = Convert.ToDecimal(tbx.Text);
                        TTrollyBYesterday = TTrollyBYesterday + TodayTrolley;
                    }

                    TrolleyControl = "txtby" + "tt" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        decimal TodayTruck = Convert.ToDecimal(tbx.Text);
                        TTruckBYesterday = TTruckBYesterday + TodayTruck;
                    }
                    #endregion
                }
                decimal VYC = TCartYesterday - TCartBYesterday;
                decimal VYT = TTrollyYesterday - TTrollyBYesterday;
                decimal VYTruck = TTruckYesterday - TTruckBYesterday;
                decimal VTC = TCartToDay - TCartYesterday;
                decimal VTT = TTrollyToDay - TTrollyYesterday;
                decimal VTTruck = TTruckToDay - TTruckYesterday;
                txtVYC.Text = VYC.ToString("0.00");
                txtVYT.Text = VYT.ToString("0.00");
                txtVYTruck.Text = VYTruck.ToString("0.00");
                txtVTC.Text = VTC.ToString("0.00");
                txtVTT.Text = VTT.ToString("0.00");
                txtVTTRUCK.Text = VTTruck.ToString("0.00");
            }
        }
        void BindByDate(DateTime dt, string ControlStr)
        {
            decimal purchaseCart; decimal PurchaseTrolly; decimal ReciptTrucks;
            decimal TpurchaseCart = 0; decimal TPurchaseTrolly = 0; decimal TReciptTrucks = 0;
            DataTable Dtpurchase = ERS.HourlyArrivaldatapurchase(dt);
            DataTable DtRecipt = ERS.HourlyArrivaldataRecipt(dt);
            for (int i = 0; i <= 23; i++)
            {
                ReciptTrucks = PurchaseTrolly = purchaseCart = 0;
                if (Dtpurchase != null && Dtpurchase.Rows.Count > 0)
                {
                    DataRow[] drs = Dtpurchase.Select("HH=" + i);
                    if (drs != null && drs.Length > 0)
                    {
                        string _Cart = drs[0]["CART"].ToString();
                        string _Trolley = drs[0]["TROLLY"].ToString();
                        decimal.TryParse(_Cart, out purchaseCart);
                        decimal.TryParse(_Trolley, out PurchaseTrolly);
                    }
                }
                if (DtRecipt != null && DtRecipt.Rows.Count > 0)
                {
                    DataRow[] drs = DtRecipt.Select("HH=" + i);
                    if (drs != null && drs.Length > 0)
                    {
                        string _Trucks = drs[0]["T_TRUCK"].ToString();
                        decimal.TryParse(_Trucks, out ReciptTrucks);
                    }
                }
                string CartControl = ControlStr + "c" + getControlID(i);
                TextBox tbx = this.Controls.Find(CartControl, true).FirstOrDefault() as TextBox;
                if (tbx != null)
                {
                    //tbx.Text = (purchaseCart * CardAvg).ToString("0.00");
                    tbx.Text = ((purchaseCart * CardAvg) + (PurchaseTrolly * TrolleyAvg)).ToString("0.00");
                }
                string TrolleyControl = ControlStr + "t" + getControlID(i);
                tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                if (tbx != null)
                {
                    tbx.Text = (ReciptTrucks * TruckAvg).ToString("0.00");
                }
                string TruckControl = ControlStr + "tt" + getControlID(i);
                tbx = this.Controls.Find(TruckControl, true).FirstOrDefault() as TextBox;
                if (tbx != null)
                {
                    tbx.Text = ((purchaseCart * CardAvg) + (PurchaseTrolly * TrolleyAvg) + (ReciptTrucks * TruckAvg)).ToString("0.00");
                }
                TpurchaseCart += (purchaseCart * CardAvg) + (PurchaseTrolly * TrolleyAvg);
                TPurchaseTrolly += (ReciptTrucks * TruckAvg);
                TReciptTrucks += (purchaseCart * CardAvg) + (PurchaseTrolly * TrolleyAvg) + (ReciptTrucks * TruckAvg);
            }
            string TCartControl = ControlStr + "c24";
            TextBox ttbx = this.Controls.Find(TCartControl, true).FirstOrDefault() as TextBox;
            if (ttbx != null)
            {
                ttbx.Text = TpurchaseCart.ToString("0.00");
            }

            string TTrolleyControl = ControlStr + "t24";
            ttbx = this.Controls.Find(TTrolleyControl, true).FirstOrDefault() as TextBox;
            if (ttbx != null)
            {
                ttbx.Text = TPurchaseTrolly.ToString("0.00");
            }
            string TTruckControl = ControlStr + "tt24";
            ttbx = this.Controls.Find(TTruckControl, true).FirstOrDefault() as TextBox;
            if (ttbx != null)
            {
                ttbx.Text = TReciptTrucks.ToString("0.00");
            }
        }

        string getControlID(int Hours)
        {
            string CountrolID = "";
            if (Hours < 6)
            {
                CountrolID = (Hours + 18).ToString();
            }
            else
            {
                CountrolID = (Hours - 6).ToString();
            }
            return CountrolID;
        }
        private void btnProcess_Click(object sender, EventArgs e)
        {

            BindToday();
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dtpToDDate_ValueChanged(object sender, EventArgs e)
        {
            Binddate();
        }
    }
}

