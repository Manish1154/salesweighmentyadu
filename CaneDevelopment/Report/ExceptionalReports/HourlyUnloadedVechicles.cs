using sql_san;
using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class HourlyUnloadedVechicles : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        Alignment alig = new Alignment();
        public HourlyUnloadedVechicles()
        {
            InitializeComponent();
        }
        private void PresssMudBookingReport_Load(object sender, EventArgs e)
        {
            san_form1.start();
            DateTime dtCur = GWControl.GetCrussDate();
            dtpToDDate.Value = dtCur;
            Binddate();
            BindToday();
          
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
                int TCartToDay = 0, TTrollyToDay = 0, TTruckToDay = 0;
                int TCartYesterday = 0, TTrollyYesterday = 0, TTruckYesterday = 0;
                int TCartBYesterday = 0, TTrollyBYesterday = 0, TTruckBYesterday = 0;
                for (int i = 0; i <= LastControlID; i++)
                {
                    #region Todat
                    string TrolleyControl = "txtt" + "c" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        int TodayCart = Convert.ToInt32(tbx.Text);
                        TCartToDay = TCartToDay + TodayCart;
                    }
                    TrolleyControl = "txtt" + "t" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        int TodayTrolley = Convert.ToInt32(tbx.Text);
                        TTrollyToDay = TTrollyToDay + TodayTrolley;
                    }

                    TrolleyControl = "txtt" + "tt" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        int TodayTruck = Convert.ToInt32(tbx.Text);
                        TTruckToDay = TTruckToDay + TodayTruck;
                    }
                    #endregion

                    #region Yesterday
                    TrolleyControl = "txty" + "c" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        int TodayCart = Convert.ToInt32(tbx.Text);
                        TCartYesterday = TCartYesterday + TodayCart;
                    }
                    TrolleyControl = "txty" + "t" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        int TodayTrolley = Convert.ToInt32(tbx.Text);
                        TTrollyYesterday = TTrollyYesterday + TodayTrolley;
                    }

                    TrolleyControl = "txty" + "tt" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        int TodayTruck = Convert.ToInt32(tbx.Text);
                        TTruckYesterday = TTruckYesterday + TodayTruck;
                    }
                    #endregion

                    #region BeforeYesterday
                    TrolleyControl = "txtby" + "c" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        int TodayCart = Convert.ToInt32(tbx.Text);
                        TCartBYesterday = TCartBYesterday + TodayCart;
                    }
                    TrolleyControl = "txtby" + "t" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        int TodayTrolley = Convert.ToInt32(tbx.Text);
                        TTrollyBYesterday = TTrollyBYesterday + TodayTrolley;
                    }

                    TrolleyControl = "txtby" + "tt" + i;
                    tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                    if (tbx != null)
                    {
                        int TodayTruck = Convert.ToInt32(tbx.Text);
                        TTruckBYesterday = TTruckBYesterday + TodayTruck;
                    }
                    #endregion
                }
                int VYC = TCartYesterday - TCartBYesterday;
                int VYT = TTrollyYesterday - TTrollyBYesterday;
                int VYTruck = TTruckYesterday - TTruckBYesterday;
                int VTC = TCartToDay - TCartYesterday;
                int VTT = TTrollyToDay - TTrollyYesterday;
                int VTTruck = TTruckToDay - TTruckYesterday;
                txtVYC.Text = VYC.ToString();
                txtVYT.Text = VYT.ToString();
                txtVYTruck.Text = VYTruck.ToString();
                txtVTC.Text = VTC.ToString();
                txtVTT.Text = VTT.ToString();
                txtVTTRUCK.Text = VTTruck.ToString();
            }
        }
        void BindByDate(DateTime dt, string ControlStr)
        {
            int purchaseCart; int PurchaseTrolly; int ReciptTrucks;
            int TpurchaseCart = 0; int TPurchaseTrolly = 0; int TReciptTrucks = 0;
            DataTable Dtpurchase = ERS.HourlyUnloadVechiclesdatapurchase(dt);
            DataTable DtRecipt = ERS.HourlyUnloadVechiclesdataRecipt(dt);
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
                        int.TryParse(_Cart, out purchaseCart);
                        int.TryParse(_Trolley, out PurchaseTrolly);
                    }
                }
                if (DtRecipt != null && DtRecipt.Rows.Count > 0)
                {
                    DataRow[] drs = DtRecipt.Select("HH=" + i);
                    if (drs != null && drs.Length > 0)
                    {
                        string _Trucks = drs[0]["T_TRUCK"].ToString();
                        int.TryParse(_Trucks, out ReciptTrucks);
                    }
                }
                string CartControl = ControlStr + "c" + getControlID(i);
                TextBox tbx = this.Controls.Find(CartControl, true).FirstOrDefault() as TextBox;
                if (tbx != null)
                {
                    tbx.Text = purchaseCart.ToString();
                }
                string TrolleyControl = ControlStr + "t" + getControlID(i);
                tbx = this.Controls.Find(TrolleyControl, true).FirstOrDefault() as TextBox;
                if (tbx != null)
                {
                    tbx.Text = PurchaseTrolly.ToString();
                }
                string TruckControl = ControlStr + "tt" + getControlID(i);
                tbx = this.Controls.Find(TruckControl, true).FirstOrDefault() as TextBox;
                if (tbx != null)
                {
                    tbx.Text = ReciptTrucks.ToString();
                }
                TpurchaseCart += purchaseCart;
                TPurchaseTrolly += PurchaseTrolly;
                TReciptTrucks += ReciptTrucks;
            }
            string TCartControl = ControlStr + "c24";
            TextBox ttbx = this.Controls.Find(TCartControl, true).FirstOrDefault() as TextBox;
            if (ttbx != null)
            {
                ttbx.Text = TpurchaseCart.ToString();
            }

            string TTrolleyControl = ControlStr + "t24";
            ttbx = this.Controls.Find(TTrolleyControl, true).FirstOrDefault() as TextBox;
            if (ttbx != null)
            {
                ttbx.Text = TPurchaseTrolly.ToString();
            }
            string TTruckControl = ControlStr + "tt24";
            ttbx = this.Controls.Find(TTruckControl, true).FirstOrDefault() as TextBox;
            if (ttbx != null)
            {
                ttbx.Text = TReciptTrucks.ToString();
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

