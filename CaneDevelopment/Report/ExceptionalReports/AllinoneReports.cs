using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class AllinoneReports : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        Alignment alig = new Alignment();
        public AllinoneReports()
        {
            InitializeComponent();
        }
        private void PresssMudBookingReport_Load(object sender, EventArgs e)
        {
            san_form1.start();
            DateTime dtCur = Constr.getDateTime();
            //dtpfromDDate.Value = dtCur;
            dtpToDDate.Value = dtCur;
            //txtweight.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=209", Constr.constr);
            //cbWtType.SelectedIndex = 0;
           txttimediff7.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=53", Constr.constr);
           txttimediff8.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=52", Constr.constr);
           txtWtdiff9.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=209", Constr.constr);
           txttimediff10.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=102", Constr.constr);
           //txttimediff11.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=103", Constr.constr);
           txttimediff17.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=202", Constr.constr);
           txttimediff18.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=253", Constr.constr);
           txttimediff19.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=202", Constr.constr);
           txttimediff20.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=202", Constr.constr);
           ddltype.SelectedIndex = 0;
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            int ReportCount=0;
            int _Tempout = 0;
            if (cb1.Checked)
            {
                ActualTareWtisMorethanMaxTareWt objRep1 = new ActualTareWtisMorethanMaxTareWt();
                _Tempout = objRep1.processReport(dtpfromDDate.Value, dtpToDDate.Value, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb2.Checked)
            {
                ActualTareWtislessthanMinTareWt objRep2 = new ActualTareWtislessthanMinTareWt();
                _Tempout = objRep2.processReport(dtpfromDDate.Value, dtpToDDate.Value, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb3.Checked)
            {
                ActualTRWtisMorethanMaxTRWtinRecipt objRep3 = new ActualTRWtisMorethanMaxTRWtinRecipt();
                _Tempout = objRep3.processReport(dtpfromDDate.Value, dtpToDDate.Value, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb4.Checked)
            {
                ActualTRWtisLessthanMinTRWtinRecipt objRep4 = new ActualTRWtisLessthanMinTRWtinRecipt();
                _Tempout = objRep4.processReport(dtpfromDDate.Value, dtpToDDate.Value, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb5.Checked)
            {
                ActualGrossWtisMorethanMaxGrossWt objRep5 = new ActualGrossWtisMorethanMaxGrossWt();
                _Tempout = objRep5.processReport(dtpfromDDate.Value, dtpToDDate.Value, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb6.Checked)
            {
                ActualGrossWtislessthanMinGrossWt objRep6 = new ActualGrossWtislessthanMinGrossWt();
                _Tempout = objRep6.processReport(dtpfromDDate.Value, dtpToDDate.Value, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb7.Checked)
            {
                DiffinTokenAndGrossTimemorethXhour objRep7 = new DiffinTokenAndGrossTimemorethXhour();
                _Tempout = objRep7.processReport(dtpfromDDate.Value, dtpToDDate.Value, txttimediff7.Text, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb8.Checked)
            {
                DiffinTokenAndGrossTimeminmumthXhour objRep8 = new DiffinTokenAndGrossTimeminmumthXhour();
                _Tempout = objRep8.processReport(dtpfromDDate.Value, dtpToDDate.Value, txttimediff8.Text, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb9.Checked)
            {
                GrossWeightDiffrenceinRecipt objRep9 = new GrossWeightDiffrenceinRecipt();
                _Tempout = objRep9.processReport(dtpfromDDate.Value, dtpToDDate.Value, txtWtdiff9.Text, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb10.Checked)
            {
                DiffingrosstareMintimeinminutes objRep10 = new DiffingrosstareMintimeinminutes();
                _Tempout = objRep10.processReport(dtpfromDDate.Value, dtpToDDate.Value, txttimediff10.Text, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb11.Checked)
            {
                DiffingrosstaretimeMorethaninhour objRep11 = new DiffingrosstaretimeMorethaninhour();
                _Tempout = objRep11.processReport(dtpfromDDate.Value, dtpToDDate.Value,  false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb12.Checked)
            {
                TareWeightDifferenceinRecipt objRep12 = new TareWeightDifferenceinRecipt();
                _Tempout = objRep12.processReport(dtpfromDDate.Value, dtpToDDate.Value, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb13.Checked)
            {
                UnserialTokenToGrossinPurchase objRep13 = new UnserialTokenToGrossinPurchase();
                _Tempout = objRep13.processReport(dtpfromDDate.Value, dtpToDDate.Value, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb14.Checked)
            {
                UnserialTokenToGrossinRecipt objRep14 = new UnserialTokenToGrossinRecipt();
                _Tempout = objRep14.processReport(dtpfromDDate.Value, dtpToDDate.Value, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb15.Checked)
            {
                ConsecutiveGrossWeightDiffrencePurchase objRep15 = new ConsecutiveGrossWeightDiffrencePurchase();
                _Tempout = objRep15.processReport(dtpfromDDate.Value, dtpToDDate.Value, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb16.Checked)
            {
                CentretrucklastTrAndnextTokenTime objRep16 = new CentretrucklastTrAndnextTokenTime();
                _Tempout = objRep16.processReport(dtpfromDDate.Value, dtpToDDate.Value, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb17.Checked)
            {
                DiffingrosstareMintimeinminutesinRecipt objRep17 = new DiffingrosstareMintimeinminutesinRecipt();
                _Tempout = objRep17.processReport(dtpfromDDate.Value, dtpToDDate.Value,txttimediff17.Text, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb18.Checked)
            {
                DiffingrosstareMorethantimeinHoursinRecipt objRep18 = new DiffingrosstareMorethantimeinHoursinRecipt();
                _Tempout = objRep18.processReport(dtpfromDDate.Value, dtpToDDate.Value,txttimediff18.Text, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb19.Checked)
            {
                DiffinTokenAndGrossTimeminmuminMinutesinRecipt objRep19 = new DiffinTokenAndGrossTimeminmuminMinutesinRecipt();
                _Tempout = objRep19.processReport(dtpfromDDate.Value, dtpToDDate.Value, txttimediff19.Text, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb20.Checked)
            {
                DiffinTokenAndGrossTimeMorethanXhourinRecipt objRep20 = new DiffinTokenAndGrossTimeMorethanXhourinRecipt();
                _Tempout = objRep20.processReport(dtpfromDDate.Value, dtpToDDate.Value, txttimediff20.Text, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb21.Checked)
            {
                ActualGrossWtisMorethanMaxGrossWtinRecipt objRep21 = new ActualGrossWtisMorethanMaxGrossWtinRecipt();
                _Tempout = objRep21.processReport(dtpfromDDate.Value, dtpToDDate.Value, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb22.Checked)
            {
                ActualGrossWtislessthanMinGrossWtinRecipt objRep22 = new ActualGrossWtislessthanMinGrossWtinRecipt();
                _Tempout = objRep22.processReport(dtpfromDDate.Value, dtpToDDate.Value, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb23.Checked)
            {
                VarietyChangedform objRep23 = new VarietyChangedform();
                int rpttype;
                if (rbtLtoU.Checked)
                {
                    rpttype = 1;
                }
                else
                {
                    rpttype = 2;
                }
                _Tempout = objRep23.processReport(dtpfromDDate.Value, dtpToDDate.Value, rpttype, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            if (cb24.Checked)
            {
                Morethanoneweighmentforparticulargrowerinaday objRep24 = new Morethanoneweighmentforparticulargrowerinaday();

                _Tempout = objRep24.processReport(dtpfromDDate.Value, dtpToDDate.Value, ddltype.SelectedIndex, false);
                if (_Tempout > 0)
                {
                    ReportCount = ReportCount + 1;
                }
            }
            MessageBox.Show("Report Generated ");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}

