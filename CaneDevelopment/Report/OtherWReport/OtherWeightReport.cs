using ClosedXML.Excel;
using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class OtherWeightReport : SForm
    {
        readonly OtherWeightQuery obj;
        readonly bool isBackup;
        Alignment alig = new Alignment();
        public OtherWeightReport() : this(false)
        {
        }

        public OtherWeightReport(bool isBackup)
        {
            this.isBackup = isBackup;
            obj = new OtherWeightQuery(isBackup);
            InitializeComponent();
            if (isBackup)
            {
                Text = "Other Weighment Backup Report";
                label3.Text = "Other Weighment Backup Report";
            }
        }

        private string TokenNumber(object value)
        {
            string number = value.ToString().Trim();
            return isBackup ? number.PadLeft(13) : alig.PutLeft(number, ' ', 8);
        }

        private string ReportFileName(string name)
        {
            return isBackup ? "Backup " + name : name;
        }

        private string ReportHeading(string name)
        {
            return isBackup ? "Backup " + name : name;
        }

        private string TokenHeading(string heading)
        {
            return isBackup ? heading.Replace("Token No", "Token No     ") : heading;
        }

        private string TokenExtraSpace
        {
            get { return isBackup ? "     " : ""; }
        }
        private void PresssMudBookingReport_Load(object sender, EventArgs e)
        {
            san_form1.start();
            DateTime dtCur = Constr.getDateTime();
            dtpfromDDate.Value = dtCur;
            dtpToDDate.Value = dtCur;
            dtpToDDate.Value = dtpToDDate.Value.AddMonths(1);
            cbWtType.SelectedIndex = 0;
            cbReportType.SelectedIndex = 0;
        }

        private void cbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isItemWise = cbReportType.SelectedIndex == 1;
            lblSelectItem.Visible = isItemWise;
            cbSelectItem.Visible = isItemWise;
            if (!isItemWise || cbSelectItem.DataSource != null)
                return;

            try
            {
                DataSet itemData = new OtherItemMst().Getdata("");
                if (itemData == null || itemData.Tables.Count == 0)
                {
                    MessageBox.Show("Could not load the item master.");
                    return;
                }

                DataTable items = new DataTable();
                items.Columns.Add("ItemCode", typeof(string));
                items.Columns.Add("Display", typeof(string));
                items.Rows.Add("", "All");
                foreach (DataRow item in itemData.Tables[0].Rows)
                {
                    string code = item["IT_CODE"].ToString().Trim();
                    int itemCode;
                    if (!int.TryParse(code, out itemCode))
                        throw new InvalidOperationException("The item master contains an invalid item code: " + code);
                    string direction = item["IT_INOUT"].ToString().Trim();
                    string directionName = direction == "1" ? "Outward" : direction == "2" ? "Inward" : "Unknown";
                    items.Rows.Add(code, code + " - " + item["IT_DESC"].ToString().Trim() + " - " + directionName);
                }

                cbSelectItem.DisplayMember = "Display";
                cbSelectItem.ValueMember = "ItemCode";
                cbSelectItem.DataSource = items;
                cbSelectItem.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading items: " + ex.Message);
            }
        }


        public string TokenNoWiseDetail_Head(int pageNo)
        {
            StringBuilder strb = new StringBuilder();
            DateTime date = DateTime.Now;
            string DATE1 = DateTime.Parse(date.ToString()).ToString("dd/MM/yyyy");
            string Time = DateTime.Parse(date.ToString()).ToString("hh:mm");
            string Header = GWControl.UNIT_NAME; //season.GetUnitName(Session["Factory"].ToString());
            string SEASON = GWControl.SEASON; //season.GetSeasonYear(Session["Factory"].ToString());
            strb.Append("\r\n");
            if (pageNo > 0)
                strb.Append("\f\r\n");
            strb.Append("\r\n");
            strb.Append("".PadRight(47) + Header + "");
            strb.Append("\r\n");
            strb.Append("".PadRight(40) + ReportHeading(" Token No wise Store Weighment Ladger                                                    "));

            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season     :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtpfromDDate.Value.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtpToDDate.Value.ToString("dd/MM/yyyy"), ' ', 10) + " " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(70) + "Page No.   :" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("=============================================================================================================================");
            strb.Append("\r\n");
            strb.Append(TokenHeading("SrNo Token No Item Code & Description           Truck No   Token Date Gross Date Gross Oper.  Gross Wt    Tare Wt     Net Wt"));
            strb.Append("\r\n");
            strb.Append("      Wt.Type	 Supplier                                  Token Oper  Tare Date Tare Oper.  	");
            strb.Append("\r\n");
            strb.Append("=============================================================================================================================");
            strb.Append("\r\n");
            return strb.ToString();
        }


        public string Summary_Head(int pageNo)
        {
            StringBuilder strb = new StringBuilder();
            DateTime date = DateTime.Now;
            string DATE1 = DateTime.Parse(date.ToString()).ToString("dd/MM/yyyy");
            string Time = DateTime.Parse(date.ToString()).ToString("hh:mm");
            string Header = GWControl.UNIT_NAME; //season.GetUnitName(Session["Factory"].ToString());
            string SEASON = GWControl.SEASON; //season.GetSeasonYear(Session["Factory"].ToString());
            strb.Append("\r\n");
            if (pageNo > 0)
                strb.Append("\f\r\n");
            strb.Append("\r\n");
            strb.Append("".PadRight(47) + Header + "");
            strb.Append("\r\n");
            strb.Append(ReportHeading("Date/Item wise Store Weighment Summary                                                  "));

            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season     :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtpfromDDate.Value.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtpToDDate.Value.ToString("dd/MM/yyyy"), ' ', 10) + " " + "TIME :" + Time + "");
            strb.Append("\r\n");
            strb.Append("DO Number  :" + (string.IsNullOrWhiteSpace(txtDoNumber.Text) ? "All" : txtDoNumber.Text.Trim()));
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(40) + "Page No.   :" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("=======================================================================================");
            strb.Append("\r\n");
            strb.Append("Item Code & Description           Wt.Type  Total  After  After    Wm.    Wm.      Total");
            strb.Append("\r\n");
            strb.Append("                                           Vech.  Gross   Tare  Pend. Compl.     Weight");
            strb.Append("\r\n");
            strb.Append("=======================================================================================");
            strb.Append("\r\n");
            return strb.ToString();
        }



        public string Pending_Head(int pageNo)
        {
            StringBuilder strb = new StringBuilder();
            DateTime date = DateTime.Now;
            string DATE1 = DateTime.Parse(date.ToString()).ToString("dd/MM/yyyy");
            string Time = DateTime.Parse(date.ToString()).ToString("hh:mm");
            string Header = GWControl.UNIT_NAME; //season.GetUnitName(Session["Factory"].ToString());
            string SEASON = GWControl.SEASON; //season.GetSeasonYear(Session["Factory"].ToString());
            strb.Append("\r\n");
            if (pageNo > 0)
                strb.Append("\f\r\n");
            strb.Append("\r\n");
            strb.Append("".PadRight(47) + Header + "");
            strb.Append("\r\n");
            strb.Append("".PadRight(40) + ReportHeading(" Pending Weighment Detail                                                    "));

            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season     :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtpfromDDate.Value.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtpToDDate.Value.ToString("dd/MM/yyyy"), ' ', 10) + " " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(50) + "Page No.   :" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("============================================================================================");
            strb.Append("\r\n");
            strb.Append(TokenHeading("SrNo Token No Item Code & Description           Truck No   Token Date   Gross Wt    Tare Wt"));
            strb.Append("\r\n");
            strb.Append("      Wt.Type    Supplier                                  Token Oper               ");
            strb.Append("\r\n");
            strb.Append("============================================================================================");
            strb.Append("\r\n");
            return strb.ToString();
        }


        public string ItemWiseLadger_Head(int pageNo, string ItemDesc)
        {
            StringBuilder strb = new StringBuilder();
            DateTime date = DateTime.Now;
            string DATE1 = DateTime.Parse(date.ToString()).ToString("dd/MM/yyyy");
            string Time = DateTime.Parse(date.ToString()).ToString("hh:mm");
            string Header = GWControl.UNIT_NAME; //season.GetUnitName(Session["Factory"].ToString());
            string SEASON = GWControl.SEASON; //season.GetSeasonYear(Session["Factory"].ToString());
            strb.Append("\r\n");
            if (pageNo > 0)
                strb.Append("\f\r\n");
            strb.Append("\r\n");
            strb.Append("".PadRight(47) + Header + "");
            strb.Append("\r\n");
            strb.Append("".PadRight(40) + ReportHeading("Item wise Store Weighment Ladger                                                    "));

            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season     :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("Item Code & Description:  " + ItemDesc);
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtpfromDDate.Value.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtpToDDate.Value.ToString("dd/MM/yyyy"), ' ', 10) + " " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(50) + "Page No.   :" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("================================================================================================================");
            strb.Append("\r\n");
            strb.Append(TokenHeading("SrNo Token No Supplier             Truck No   Token Date Gross Date Gross Oper.  Gross Wt    Tare Wt     Net Wt"));
            strb.Append("\r\n");
            strb.Append("              Wt.Type                         Token Oper  Tare Date Tare Oper.");
            strb.Append("\r\n");
            strb.Append("================================================================================================================");
            strb.Append("\r\n");
            return strb.ToString();
        }

        public string DateItemWiseLadger_Head(int pageNo, string DateData)
        {
            StringBuilder strb = new StringBuilder();
            DateTime date = DateTime.Now;
            string DATE1 = DateTime.Parse(date.ToString()).ToString("dd/MM/yyyy");
            string Time = DateTime.Parse(date.ToString()).ToString("hh:mm");
            string Header = GWControl.UNIT_NAME; //season.GetUnitName(Session["Factory"].ToString());
            string SEASON = GWControl.SEASON; //season.GetSeasonYear(Session["Factory"].ToString());
            strb.Append("\r\n");
            if (pageNo > 0)
                strb.Append("\f\r\n");
            strb.Append("\r\n");
            strb.Append("".PadRight(47) + Header + "");
            strb.Append("\r\n");
            strb.Append("".PadRight(40) + ReportHeading("Date/Item wise Store Weighment Detail                                                    "));

            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season     :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("Token Date :" + DateData);
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtpfromDDate.Value.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtpToDDate.Value.ToString("dd/MM/yyyy"), ' ', 10) + " " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(50) + "Page No.   :" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("================================================================================================================");
            strb.Append("\r\n");
            strb.Append(TokenHeading("SrNo Token No Supplier             Truck No   Token Oper Gross Date Gross Oper.  Gross Wt    Tare Wt     Net Wt"));
            strb.Append("\r\n");
            strb.Append("              Wt.Type                                     Tare Date Tare Oper.");
            strb.Append("\r\n");
            strb.Append("================================================================================================================");
            strb.Append("\r\n");
            return strb.ToString();
        }







        private void btnProcess_Click(object sender, EventArgs e)
        {
            int weightType;
            switch (cbWtType.SelectedIndex)
            {
                case 0: weightType = 0; break;
                case 1: weightType = 2; break;
                case 2: weightType = 1; break;
                default:
                    MessageBox.Show("Please select a weighment type.");
                    return;
            }

            int ReportDt = 0;
            if (cbReportdt.Checked)
            {
                ReportDt = 1;
            }

            if (cbReportType.SelectedIndex == 0)
            {
                #region Token No wise Store Weighment Ladger
                DataTable Set = obj.TokenNoWiseDetail(txtItemFrom.Text, txtItemTo.Text, dtpfromDDate.Value, dtpToDDate.Value, ReportDt, cbCancel.Checked, weightType, txtDoNumber.Text);
                if (Set != null && Set.Rows.Count > 0)
                {

                    StringBuilder strb = new StringBuilder();
                    Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0; decimal TGross = 0; decimal TTare = 0; decimal TNet = 0;
                    decimal TotalGross = 0, TotalTare = 0;
                    // Call REport column Header
                    strb.Append(TokenNoWiseDetail_Head(pageNo));
                    // End Report column Header
                    for (int a = 0; a < Set.Rows.Count; a++)
                    {

                        if (Set.Rows.Count > 0)
                        {
                            string OTH_NO = TokenNumber(Set.Rows[a]["OTH_NO"]);
                            string IT_CODE = alig.PutLeft(Set.Rows[a]["IT_CODE"].ToString().Trim(), ' ', 3);
                            string IT_DESC = alig.PutRight(Set.Rows[a]["IT_DESC"].ToString().Trim(), ' ', 30);
                            string OTH_TRUCK = alig.PutRight(Set.Rows[a]["OTH_TRUCK"].ToString().Trim(), ' ', 10);
                            string OTH_TOKEN_DATE = alig.PutRight(Set.Rows[a]["OTH_TOKEN_DATE"].ToString().Trim(), ' ', 10);
                            string OTH_GROSS_DATE = alig.PutRight(Set.Rows[a]["OTH_GROSS_DATE"].ToString().Trim(), ' ', 10);
                            string OTH_TARE_DATE = alig.PutRight(Set.Rows[a]["OTH_TARE_DATE"].ToString().Trim(), ' ', 10);
                            string OTH_GROSS = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["OTH_GROSS"].ToString()).ToString("0.00").Trim(), ' ', 6);
                            string OTH_TARE = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["OTH_TARE"].ToString()).ToString("0.00").Trim(), ' ', 10);
                            string NETW = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["NETW"].ToString()).ToString("0.00").Trim(), ' ', 10);
                            string WTTYPE = alig.PutLeft(Set.Rows[a]["WTTYPE"].ToString().Trim(), ' ', 13);
                            string OTH_SUPPLIER = alig.PutLeft(Set.Rows[a]["OTH_SUPPLIER"].ToString().Trim(), ' ', 8);
                            string VD_NAME = alig.PutRight(Set.Rows[a]["VD_NAME"].ToString().Trim(), ' ', 41);
                            string OTH_Gross_OPER = alig.PutRight(Set.Rows[a]["grossuser"].ToString().Trim(), ' ', 14);
                            string OTH_TOKEN_OPER = alig.PutRight(Set.Rows[a]["tokuser"].ToString().Trim(), ' ', 10);
                            string OTH_TARE_OPER = alig.PutRight(Set.Rows[a]["tareuser"].ToString().Trim(), ' ', 10);
                            //string USER_NAME = alig.PutLeft(Set.Rows[a]["USER_NAME"].ToString().Trim(), ' ', 10);
                            decimal _tempGross, _tempTare, _tempNet;
                            decimal.TryParse(OTH_GROSS, out _tempGross);
                            decimal.TryParse(OTH_TARE, out _tempTare);
                            decimal.TryParse(NETW, out _tempNet);
                            TGross = TGross + _tempGross;
                            TTare = TTare + _tempTare;
                            TNet = TNet + _tempNet;
                            if (row + 3 > 50)
                            {
                                row = 0;
                                pageNo++;
                                strb.Append(TokenNoWiseDetail_Head(pageNo));
                            }
                            srno++; row += 3;
                            strb.Append(alig.PutLeft(srno.ToString(), ' ', 4) + " " + OTH_NO + " " + IT_CODE + " " + IT_DESC + " " + OTH_TRUCK + " " + OTH_TOKEN_DATE + " " + OTH_GROSS_DATE + " " + OTH_Gross_OPER + " " + OTH_GROSS + " " + OTH_TARE + " " + NETW);
                            strb.Append("\r\n");
                            strb.Append(WTTYPE + TokenExtraSpace + "    " + VD_NAME + " " + OTH_TOKEN_OPER + " " + OTH_TARE_DATE + " " + OTH_TARE_OPER + Set.Rows[a]["CANCEL_STATUS"].ToString());
                            strb.Append("\r\n");
                            strb.Append("       DO Number: " + Set.Rows[a]["OTHER_IGP"].ToString().Trim() + "\r\n");
                        }

                    }
                    strb.Append("\r\n");
                    strb.Append("=============================================================================================================================");
                    strb.Append("\r\n");
                    strb.Append("Grand Total:                                                                                " + TokenExtraSpace + alig.PutLeft(TGross.ToString(), ' ', 10) + " " + alig.PutLeft(TTare.ToString(), ' ', 10) + " " + alig.PutLeft(TNet.ToString(), ' ', 10));
                    strb.Append("\r\n");
                    strb.Append("=============================================================================================================================");
                    strb.Append("\r\n");
                    strb.Append("\f\r\n");
                    if (Set.Rows.Count > 0)
                    {
                        try
                        {
                            FileStream fs = new FileStream(ReportFileName("TokenNowisStoreWeighmentLadger.txt"), FileMode.OpenOrCreate, FileAccess.ReadWrite);
                            fs.SetLength(0);
                            StreamWriter sw = new StreamWriter(fs);
                            sw.Write(strb);
                            sw.Close();
                            fs.Close();
                            frmTextReport frm = new frmTextReport(ReportFileName("TokenNowisStoreWeighmentLadger.txt"), strb.ToString());
                            frm.ShowDialog();
                        }
                        catch (Exception ex)
                        {

                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No Data Found");
                }
                #endregion
            }
            else if (cbReportType.SelectedIndex == 1)
            {
                #region Item wise Store Weighment Ladger
                if (cbSelectItem.SelectedIndex < 0 || cbSelectItem.SelectedValue == null)
                {
                    MessageBox.Show("Please select an item.");
                    return;
                }
                string itemFrom = txtItemFrom.Text;
                string itemTo = txtItemTo.Text;
                string selectedItem = cbSelectItem.SelectedValue.ToString();
                if (selectedItem.Length > 0)
                {
                    int itemCode;
                    if (!int.TryParse(selectedItem, out itemCode))
                    {
                        MessageBox.Show("The selected item code is invalid.");
                        return;
                    }
                    itemFrom = itemCode.ToString();
                    itemTo = itemCode.ToString();
                }
                DataTable Set = obj.ItemWiseDetail(itemFrom, itemTo, dtpfromDDate.Value, dtpToDDate.Value, ReportDt, cbCancel.Checked, weightType, txtDoNumber.Text);
                if (Set != null && Set.Rows.Count > 0)
                {
                    StringBuilder strb = new StringBuilder();
                    Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0; decimal TGross = 0; decimal TTare = 0; decimal TNet = 0;

                    decimal Item_TGross = 0; decimal Item_TTare = 0; decimal Item_TNet = 0;

                    int OldItemCode = -1;
                    //decimal TotalGross = 0, TotalTare = 0;
                    // Call REport column Header
                    //strb.Append(ItemWiseLadger_Head(pageNo));
                    // End Report column Header
                    for (int a = 0; a < Set.Rows.Count; a++)
                    {
                        if (Set.Rows.Count > 0)
                        {
                            string OTH_NO = TokenNumber(Set.Rows[a]["OTH_NO"]);
                            string IT_CODE = alig.PutLeft(Set.Rows[a]["IT_CODE"].ToString().Trim(), ' ', 3);
                            string IT_DESC = alig.PutRight(Set.Rows[a]["IT_DESC"].ToString().Trim(), ' ', 30);
                            string OTH_TRUCK = alig.PutRight(Set.Rows[a]["OTH_TRUCK"].ToString().Trim(), ' ', 10);
                            string OTH_TOKEN_DATE = alig.PutRight(Set.Rows[a]["OTH_TOKEN_DATE"].ToString().Trim(), ' ', 10);
                            string OTH_GROSS_DATE = alig.PutRight(Set.Rows[a]["OTH_GROSS_DATE"].ToString().Trim(), ' ', 10);
                            string OTH_TARE_DATE = alig.PutRight(Set.Rows[a]["OTH_TARE_DATE"].ToString().Trim(), ' ', 10);
                            string OTH_GROSS = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["OTH_GROSS"].ToString()).ToString("0.00").Trim(), ' ', 6);
                            string OTH_TARE = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["OTH_TARE"].ToString()).ToString("0.00").Trim(), ' ', 10);
                            string NETW = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["NETW"].ToString()).ToString("0.00").Trim(), ' ', 10);
                            string WTTYPE = alig.PutLeft(Set.Rows[a]["WTTYPE"].ToString().Trim(), ' ', 13);
                            string OTH_SUPPLIER = alig.PutLeft(Set.Rows[a]["OTH_SUPPLIER"].ToString().Trim(), ' ', 8);
                            string VD_NAME = alig.PutRight(Set.Rows[a]["VD_NAME"].ToString().Trim(), ' ', 20);
                            string OTH_Gross_OPER = alig.PutRight(Set.Rows[a]["grossuser"].ToString().Trim(), ' ', 14);
                            string OTH_TOKEN_OPER = alig.PutRight(Set.Rows[a]["tokuser"].ToString().Trim(), ' ', 10);
                            string OTH_TARE_OPER = alig.PutRight(Set.Rows[a]["tareuser"].ToString().Trim(), ' ', 10);
                            //string USER_NAME = alig.PutLeft(Set.Rows[a]["USER_NAME"].ToString().Trim(), ' ', 10);
                            int ItemCode = Convert.ToInt32(IT_CODE);
                            decimal _tempGross, _tempTare, _tempNet;
                            decimal.TryParse(OTH_GROSS, out _tempGross);
                            decimal.TryParse(OTH_TARE, out _tempTare);
                            decimal.TryParse(NETW, out _tempNet);
                            TGross = TGross + _tempGross;
                            TTare = TTare + _tempTare;
                            TNet = TNet + _tempNet;
                            if (a == 0)
                            {
                                strb.Append(ItemWiseLadger_Head(pageNo, "  " + IT_CODE + "  " + IT_DESC));
                            }
                            if (OldItemCode >= 0 && ItemCode != OldItemCode)
                            {
                                strb.Append("----------------------------------------------------------------------------------------------------------------");
                                strb.Append("\r\n");
                                strb.Append("Item  Total:                                                                   " + TokenExtraSpace + alig.PutLeft(Item_TGross.ToString(), ' ', 10) + " " + alig.PutLeft(Item_TTare.ToString(), ' ', 10) + " " + alig.PutLeft(Item_TNet.ToString(), ' ', 10));
                                strb.Append("\r\n");
                                strb.Append("----------------------------------------------------------------------------------------------------------------");
                                strb.Append("\r\n");
                                Item_TGross = 0;
                                Item_TTare = 0;
                                Item_TNet = 0;
                                row = 0;
                                pageNo++;
                                // Call REport column Header
                                strb.Append(ItemWiseLadger_Head(pageNo, "  " + IT_CODE + "  " + IT_DESC));
                                // End Report column Header
                            }
                            Item_TGross = Item_TGross + _tempGross;
                            Item_TTare = Item_TTare + _tempTare;
                            Item_TNet = Item_TNet + _tempNet;
                            if (row + 3 > 50)
                            {
                                row = 0;
                                pageNo++;
                                // Call REport column Header
                                strb.Append(ItemWiseLadger_Head(pageNo, "  " + IT_CODE + "  " + IT_DESC));
                                // End Report column Header
                            }
                            OldItemCode = ItemCode;
                            srno++; row += 3;
                            strb.Append(alig.PutLeft(srno.ToString(), ' ', 4) + " " + OTH_NO + " " + VD_NAME + " " + OTH_TRUCK + " " + OTH_TOKEN_DATE + " " + OTH_GROSS_DATE + " " + OTH_Gross_OPER + " " + OTH_GROSS + " " + OTH_TARE + " " + NETW);
                            strb.Append("\r\n");
                            strb.Append("        " + WTTYPE + TokenExtraSpace + "                         " + OTH_TOKEN_OPER + " " + OTH_TARE_DATE + " " + OTH_TARE_OPER + Set.Rows[a]["CANCEL_STATUS"].ToString());
                            strb.Append("\r\n");
                            strb.Append("       DO Number: " + Set.Rows[a]["OTHER_IGP"].ToString().Trim() + "\r\n");
                        }

                    }
                    strb.Append("----------------------------------------------------------------------------------------------------------------");
                    strb.Append("\r\n");
                    strb.Append("Item  Total:                                                                   " + TokenExtraSpace + alig.PutLeft(Item_TGross.ToString(), ' ', 10) + " " + alig.PutLeft(Item_TTare.ToString(), ' ', 10) + " " + alig.PutLeft(Item_TNet.ToString(), ' ', 10));
                    strb.Append("\r\n");
                    strb.Append("----------------------------------------------------------------------------------------------------------------");
                    strb.Append("\r\n");
                    strb.Append("================================================================================================================");
                    strb.Append("\r\n");
                    strb.Append("Grand Total:                                                                   " + TokenExtraSpace + alig.PutLeft(TGross.ToString(), ' ', 10) + " " + alig.PutLeft(TTare.ToString(), ' ', 10) + " " + alig.PutLeft(TNet.ToString(), ' ', 10));
                    strb.Append("\r\n");
                    strb.Append("================================================================================================================");
                    strb.Append("\r\n");
                    strb.Append("\f\r\n");
                    if (Set.Rows.Count > 0)
                    {
                        try
                        {
                            FileStream fs = new FileStream(ReportFileName("ItemwiseStoreWeighmentLadger.txt"), FileMode.OpenOrCreate, FileAccess.ReadWrite);
                            fs.SetLength(0);
                            StreamWriter sw = new StreamWriter(fs);
                            sw.Write(strb);
                            sw.Close();
                            fs.Close();
                            frmTextReport frm = new frmTextReport(ReportFileName("ItemwiseStoreWeighmentLadger.txt"), strb.ToString());
                            frm.ShowDialog();
                        }
                        catch (Exception ex)
                        {

                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No Data Found");
                }
                #endregion
            }
            else if (cbReportType.SelectedIndex == 2)
            {
                #region Pending Weighment Detail
                DataTable Set = obj.PendingDetail(txtItemFrom.Text, txtItemTo.Text, dtpfromDDate.Value, dtpToDDate.Value, ReportDt, cbCancel.Checked, weightType, txtDoNumber.Text);
                if (Set != null && Set.Rows.Count > 0)
                {

                    StringBuilder strb = new StringBuilder();
                    Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0; decimal TGross = 0; decimal TTare = 0; decimal TNet = 0;
                    decimal TotalGross = 0, TotalTare = 0;
                    // Call REport column Header
                    strb.Append(Pending_Head(pageNo));
                    // End Report column Header
                    for (int a = 0; a < Set.Rows.Count; a++)
                    {

                        if (Set.Rows.Count > 0)
                        {
                            string OTH_NO = TokenNumber(Set.Rows[a]["OTH_NO"]);
                            string IT_CODE = alig.PutLeft(Set.Rows[a]["IT_CODE"].ToString().Trim(), ' ', 3);
                            string IT_DESC = alig.PutRight(Set.Rows[a]["IT_DESC"].ToString().Trim(), ' ', 30);
                            string OTH_TRUCK = alig.PutRight(Set.Rows[a]["OTH_TRUCK"].ToString().Trim(), ' ', 10);
                            string OTH_TOKEN_DATE = alig.PutRight(Set.Rows[a]["OTH_TOKEN_DATE"].ToString().Trim(), ' ', 10);
                            string OTH_GROSS_DATE = alig.PutRight(Set.Rows[a]["OTH_GROSS_DATE"].ToString().Trim(), ' ', 10);
                            string OTH_TARE_DATE = alig.PutRight(Set.Rows[a]["OTH_TARE_DATE"].ToString().Trim(), ' ', 10);
                            string OTH_GROSS = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["OTH_GROSS"].ToString()).ToString("0.00").Trim(), ' ', 10);
                            string OTH_TARE = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["OTH_TARE"].ToString()).ToString("0.00").Trim(), ' ', 10);
                            string NETW = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["NETW"].ToString()).ToString("0.00").Trim(), ' ', 10);
                            string WTTYPE = alig.PutLeft(Set.Rows[a]["WTTYPE"].ToString().Trim(), ' ', 13);
                            string OTH_SUPPLIER = alig.PutLeft(Set.Rows[a]["OTH_SUPPLIER"].ToString().Trim(), ' ', 8);
                            string VD_NAME = alig.PutRight(Set.Rows[a]["VD_NAME"].ToString().Trim(), ' ', 41);
                            string OTH_Gross_OPER = alig.PutRight(Set.Rows[a]["grossuser"].ToString().Trim(), ' ', 14);
                            string OTH_TOKEN_OPER = alig.PutRight(Set.Rows[a]["tokuser"].ToString().Trim(), ' ', 10);
                            string OTH_TARE_OPER = alig.PutRight(Set.Rows[a]["tareuser"].ToString().Trim(), ' ', 10);
                            //string USER_NAME = alig.PutLeft(Set.Rows[a]["USER_NAME"].ToString().Trim(), ' ', 10);
                            decimal _tempGross, _tempTare, _tempNet;
                            decimal.TryParse(OTH_GROSS, out _tempGross);
                            decimal.TryParse(OTH_TARE, out _tempTare);
                            decimal.TryParse(NETW, out _tempNet);
                            TGross = TGross + _tempGross;
                            TTare = TTare + _tempTare;
                            TNet = TNet + _tempNet;
                            if (row + 3 > 50)
                            {
                                row = 0;
                                pageNo++;
                                strb.Append(Pending_Head(pageNo));
                            }
                            srno++; row += 3;
                            strb.Append(alig.PutLeft(srno.ToString(), ' ', 4) + " " + OTH_NO + " " + IT_CODE + " " + IT_DESC + " " + OTH_TRUCK + " " + OTH_TOKEN_DATE + " " + OTH_GROSS + " " + OTH_TARE);
                            strb.Append("\r\n");
                            strb.Append(WTTYPE + TokenExtraSpace + "    " + VD_NAME + " " + OTH_TOKEN_OPER + Set.Rows[a]["CANCEL_STATUS"].ToString());
                            strb.Append("\r\n");
                            strb.Append("       DO Number: " + Set.Rows[a]["OTHER_IGP"].ToString().Trim() + "\r\n");
                        }

                    }
                    strb.Append("\r\n");
                    strb.Append("============================================================================================");
                    strb.Append("\r\n");
                    strb.Append("Grand Total:                                                 " + TokenExtraSpace + alig.PutLeft(TGross.ToString(), ' ', 19) + " " + alig.PutLeft(TTare.ToString(), ' ', 10));
                    strb.Append("\r\n");
                    strb.Append("============================================================================================");
                    strb.Append("\r\n");
                    strb.Append("\f\r\n");
                    if (Set.Rows.Count > 0)
                    {
                        try
                        {
                            FileStream fs = new FileStream(ReportFileName("Pending Weighment Detail.txt"), FileMode.OpenOrCreate, FileAccess.ReadWrite);
                            fs.SetLength(0);
                            StreamWriter sw = new StreamWriter(fs);
                            sw.Write(strb);
                            sw.Close();
                            fs.Close();
                            frmTextReport frm = new frmTextReport(ReportFileName("Pending Weighment Detail.txt"), strb.ToString());
                            frm.ShowDialog();
                        }
                        catch (Exception ex)
                        {

                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No Data Found");
                }
                #endregion
            }
            else if (cbReportType.SelectedIndex == 3)
            {
                #region Date/Item wise Store Weighment Detail
                DataTable Set = obj.DateWiseItemWiseDetail(txtItemFrom.Text, txtItemTo.Text, dtpfromDDate.Value, dtpToDDate.Value, ReportDt, cbCancel.Checked, weightType, txtDoNumber.Text);
                if (Set != null && Set.Rows.Count > 0)
                {
                    StringBuilder strb = new StringBuilder();
                    Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0; decimal TGross = 0; decimal TTare = 0; decimal TNet = 0;
                    decimal Item_TGross = 0; decimal Item_TTare = 0; decimal Item_TNet = 0;
                    decimal Date_TGross = 0; decimal Date_TTare = 0; decimal Date_TNet = 0;
                    int OldItemCode = -1;
                    string OldDate = "";
                    //decimal TotalGross = 0, TotalTare = 0;
                    // Call REport column Header
                    //strb.Append(ItemWiseLadger_Head(pageNo));
                    // End Report column Header
                    for (int a = 0; a < Set.Rows.Count; a++)
                    {
                        if (Set.Rows.Count > 0)
                        {
                            string OTH_NO = TokenNumber(Set.Rows[a]["OTH_NO"]);
                            string IT_CODE = alig.PutLeft(Set.Rows[a]["IT_CODE"].ToString().Trim(), ' ', 3);
                            string IT_DESC = alig.PutRight(Set.Rows[a]["IT_DESC"].ToString().Trim(), ' ', 30);
                            string OTH_TRUCK = alig.PutRight(Set.Rows[a]["OTH_TRUCK"].ToString().Trim(), ' ', 10);
                            string OTH_TOKEN_DATE = alig.PutRight(Set.Rows[a]["OTH_TOKEN_DATE"].ToString().Trim(), ' ', 10);
                            string OTH_GROSS_DATE = alig.PutRight(Set.Rows[a]["OTH_GROSS_DATE"].ToString().Trim(), ' ', 10);
                            string OTH_TARE_DATE = alig.PutRight(Set.Rows[a]["OTH_TARE_DATE"].ToString().Trim(), ' ', 10);
                            string OTH_GROSS = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["OTH_GROSS"].ToString()).ToString("0.00").Trim(), ' ', 6);
                            string OTH_TARE = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["OTH_TARE"].ToString()).ToString("0.00").Trim(), ' ', 10);
                            string NETW = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["NETW"].ToString()).ToString("0.00").Trim(), ' ', 10);
                            string WTTYPE = alig.PutLeft(Set.Rows[a]["WTTYPE"].ToString().Trim(), ' ', 13);
                            string OTH_SUPPLIER = alig.PutLeft(Set.Rows[a]["OTH_SUPPLIER"].ToString().Trim(), ' ', 8);
                            string VD_NAME = alig.PutRight(Set.Rows[a]["VD_NAME"].ToString().Trim(), ' ', 20);
                            string OTH_Gross_OPER = alig.PutRight(Set.Rows[a]["grossuser"].ToString().Trim(), ' ', 14);
                            string OTH_TOKEN_OPER = alig.PutRight(Set.Rows[a]["tokuser"].ToString().Trim(), ' ', 10);
                            string OTH_TARE_OPER = alig.PutRight(Set.Rows[a]["tareuser"].ToString().Trim(), ' ', 10);
                            //string USER_NAME = alig.PutLeft(Set.Rows[a]["USER_NAME"].ToString().Trim(), ' ', 10);
                            int ItemCode = Convert.ToInt32(IT_CODE);
                            decimal _tempGross, _tempTare, _tempNet;
                            decimal.TryParse(OTH_GROSS, out _tempGross);
                            decimal.TryParse(OTH_TARE, out _tempTare);
                            decimal.TryParse(NETW, out _tempNet);
                            TGross = TGross + _tempGross;
                            TTare = TTare + _tempTare;
                            TNet = TNet + _tempNet;
                            if (a == 0)
                            {
                                strb.Append(DateItemWiseLadger_Head(pageNo, OTH_TOKEN_DATE));
                                strb.Append("Item Code & Description:   " + IT_CODE + "  " + IT_DESC);
                                strb.Append("\r\n");
                                strb.Append("--------------------------------------------------");
                                strb.Append("\r\n");
                                row += 2;

                            }

                            if (OldDate.Length > 0 && OldDate != OTH_TOKEN_DATE)
                            {
                                strb.Append("----------------------------------------------------------------------------------------------------------------");
                                strb.Append("\r\n");
                                strb.Append("Date  Total:                                                                   " + TokenExtraSpace + alig.PutLeft(Item_TGross.ToString(), ' ', 10) + " " + alig.PutLeft(Item_TTare.ToString(), ' ', 10) + " " + alig.PutLeft(Item_TNet.ToString(), ' ', 10));
                                strb.Append("\r\n");
                                strb.Append("----------------------------------------------------------------------------------------------------------------");
                                strb.Append("\r\n");
                                Item_TGross = 0;
                                Item_TTare = 0;
                                Item_TNet = 0;
                                row = 0;
                                pageNo++;
                                // Call REport column Header
                                strb.Append(DateItemWiseLadger_Head(pageNo, OTH_TOKEN_DATE));
                                // End Report column Header
                            }
                            if (a > 0 && OldItemCode != ItemCode)
                            {
                                strb.Append("----------------------------------------------------------------------------------------------------------------");
                                strb.Append("\r\n");
                                strb.Append("Item  Total:                                                                   " + TokenExtraSpace + alig.PutLeft(Date_TGross.ToString(), ' ', 10) + " " + alig.PutLeft(Date_TTare.ToString(), ' ', 10) + " " + alig.PutLeft(Date_TNet.ToString(), ' ', 10));
                                strb.Append("\r\n");
                                strb.Append("----------------------------------------------------------------------------------------------------------------");
                                strb.Append("\r\n");
                                strb.Append("Item Code & Description:   " + IT_CODE + "  " + IT_DESC);
                                strb.Append("\r\n");
                                strb.Append("--------------------------------------------------");
                                strb.Append("\r\n");
                                row += 5;
                                Date_TGross = 0;
                                Date_TTare = 0;
                                Date_TNet = 0;
                            }
                            Item_TGross = Item_TGross + _tempGross;
                            Item_TTare = Item_TTare + _tempTare;
                            Item_TNet = Item_TNet + _tempNet;

                            Date_TGross = Date_TGross + _tempGross;
                            Date_TTare = Date_TTare + _tempTare;
                            Date_TNet = Date_TNet + _tempNet;
                            if (row + 3 > 50)
                            {
                                row = 0;
                                pageNo++;
                                // Call REport column Header
                                strb.Append(DateItemWiseLadger_Head(pageNo, OTH_TOKEN_DATE));
                                // End Report column Header
                            }
                            OldItemCode = ItemCode;
                            OldDate = OTH_TOKEN_DATE;
                            srno++; row += 3;
                            strb.Append(alig.PutLeft(srno.ToString(), ' ', 4) + " " + OTH_NO + " " + VD_NAME + " " + OTH_TRUCK + " " + OTH_TARE_OPER + " " + OTH_GROSS_DATE + " " + OTH_Gross_OPER + " " + OTH_GROSS + " " + OTH_TARE + " " + NETW);
                            strb.Append("\r\n");
                            strb.Append("        " + WTTYPE + TokenExtraSpace + "                                    " + OTH_TARE_DATE + " " + OTH_TARE_OPER + Set.Rows[a]["CANCEL_STATUS"].ToString());
                            strb.Append("\r\n");
                            strb.Append("       DO Number: " + Set.Rows[a]["OTHER_IGP"].ToString().Trim() + "\r\n");
                        }
                    }
                    strb.Append("----------------------------------------------------------------------------------------------------------------");
                    strb.Append("\r\n");
                    strb.Append("Item  Total:                                                                   " + TokenExtraSpace + alig.PutLeft(Item_TGross.ToString(), ' ', 10) + " " + alig.PutLeft(Item_TTare.ToString(), ' ', 10) + " " + alig.PutLeft(Item_TNet.ToString(), ' ', 10));
                    strb.Append("\r\n");
                    strb.Append("----------------------------------------------------------------------------------------------------------------");
                    strb.Append("\r\n");
                    strb.Append("================================================================================================================");
                    strb.Append("\r\n");
                    strb.Append("Grand Total:                                                                   " + TokenExtraSpace + alig.PutLeft(TGross.ToString(), ' ', 10) + " " + alig.PutLeft(TTare.ToString(), ' ', 10) + " " + alig.PutLeft(TNet.ToString(), ' ', 10));
                    strb.Append("\r\n");
                    strb.Append("================================================================================================================");
                    strb.Append("\r\n");
                    strb.Append("\f\r\n");
                    if (Set.Rows.Count > 0)
                    {
                        try
                        {
                            FileStream fs = new FileStream(ReportFileName("Date_Item wise Store Weighment Detail.txt"), FileMode.OpenOrCreate, FileAccess.ReadWrite);
                            fs.SetLength(0);
                            StreamWriter sw = new StreamWriter(fs);
                            sw.Write(strb);
                            sw.Close();
                            fs.Close();
                            frmTextReport frm = new frmTextReport(ReportFileName("Date_Item wise Store Weighment Detail.txt"), strb.ToString());
                            frm.ShowDialog();
                        }
                        catch (Exception ex)
                        {

                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No Data Found");
                }
                #endregion
            }
            else if (cbReportType.SelectedIndex == 4)
            {
                #region Date/Item wise Store Weighment Summary
                DataTable Set = obj.Summary(txtItemFrom.Text, txtItemTo.Text, dtpfromDDate.Value, dtpToDDate.Value, ReportDt, cbCancel.Checked, weightType, txtDoNumber.Text);
                if (Set != null && Set.Rows.Count > 0)
                {

                    StringBuilder strb = new StringBuilder();
                    Int32 pageNo = 0; Int32 row = 0;
                    int T_TVEH = 0; int T_AG = 0; int T_AT = 0; int T_PW = 0; int T_CW = 0; decimal T_NET = 0;
                    int DT_TVEH = 0; int DT_AG = 0; int DT_AT = 0; int DT_PW = 0; int DT_CW = 0; decimal DT_NET = 0;

                    // Call REport column Header
                    strb.Append(Summary_Head(pageNo));
                    string OldDate = "";
                    // End Report column Header
                    for (int a = 0; a < Set.Rows.Count; a++)
                    {
                        if (Set.Rows.Count > 0)
                        {
                            string IT_CODE = alig.PutLeft(Set.Rows[a]["IT_CODE"].ToString().Trim(), ' ', 3);
                            string IT_DESC = alig.PutRight(Set.Rows[a]["IT_DESC"].ToString().Trim(), ' ', 30);
                            string WTTYPE = alig.PutRight(Set.Rows[a]["WTTYPE"].ToString().Trim(), ' ', 7);
                            string OTH_TOKEN_DATE = alig.PutRight(Set.Rows[a]["token_date"].ToString().Trim(), ' ', 10);
                            string TVEH = alig.PutLeft(Set.Rows[a]["TVEH"].ToString().Trim(), ' ', 6);
                            string AG = alig.PutLeft(Set.Rows[a]["AG"].ToString().Trim(), ' ', 6);
                            string AT = alig.PutLeft(Set.Rows[a]["AT"].ToString().Trim(), ' ', 6);
                            string PW = alig.PutLeft(Set.Rows[a]["PW"].ToString().Trim(), ' ', 6);
                            string CW = alig.PutLeft(Set.Rows[a]["CW"].ToString().Trim(), ' ', 6);
                            string NETW = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["NETW"].ToString()).ToString("0.00").Trim(), ' ', 10);
                            decimal _tempNet;
                            int _T_TVEH, _T_AG, _T_AT, _T_PW, _T_CW;
                            int.TryParse(TVEH, out _T_TVEH);
                            int.TryParse(AG, out _T_AG);
                            int.TryParse(AT, out _T_AT);
                            int.TryParse(PW, out _T_PW);
                            int.TryParse(CW, out _T_CW);
                            decimal.TryParse(NETW, out _tempNet);
                            T_TVEH += _T_TVEH;
                            T_AG += _T_AG;
                            T_AT += _T_AT;
                            T_PW += _T_PW;
                            T_CW += _T_CW;
                            T_NET += _tempNet;
                            if (a == 0)
                            {
                                strb.Append("Date:   " + OTH_TOKEN_DATE);
                                strb.Append("\r\n");
                                row += 1;
                            }
                            if (OldDate.Length > 0 && OldDate != OTH_TOKEN_DATE)
                            {
                                strb.Append("---------------------------------------------------------------------------------------");
                                strb.Append("\r\n");
                                strb.Append("Date Total:                               " + alig.PutLeft(DT_TVEH.ToString(), ' ', 6) + " " + alig.PutLeft(DT_AG.ToString(), ' ', 6) + " " + alig.PutLeft(DT_AT.ToString(), ' ', 6) + " " + alig.PutLeft(DT_PW.ToString(), ' ', 6) + " " + alig.PutLeft(DT_CW.ToString(), ' ', 6) + " " + alig.PutLeft(DT_NET.ToString(), ' ', 10));
                                strb.Append("\r\n");
                                strb.Append("---------------------------------------------------------------------------------------");
                                strb.Append("\r\n");
                                strb.Append("Date:   " + OTH_TOKEN_DATE);
                                strb.Append("\r\n");
                                row += 4;
                                DT_TVEH = 0;
                                DT_AG = 0;
                                DT_AT = 0;
                                DT_PW = 0;
                                DT_CW = 0;
                                DT_NET = 0;
                            }
                            DT_TVEH += _T_TVEH;
                            DT_AG += _T_AG;
                            DT_AT += _T_AT;
                            DT_PW += _T_PW;
                            DT_CW += _T_CW;
                            DT_NET += _tempNet;
                            OldDate = OTH_TOKEN_DATE;
                            row += 1;
                            strb.Append(IT_CODE + " " + IT_DESC + " " + WTTYPE + " " + TVEH + " " + AG + " " + AT + " " + PW + " " + CW + " " + NETW);
                            strb.Append("\r\n");
                            if (row > 50)
                            {
                                row = 0;
                                pageNo++;
                                // Call REport column Header
                                strb.Append(Summary_Head(pageNo));
                                // End Report column Header
                            }
                        }
                    }
                    strb.Append("---------------------------------------------------------------------------------------");
                    strb.Append("\r\n");
                    strb.Append("Date Total:                               " + alig.PutLeft(DT_TVEH.ToString(), ' ', 6) + " " + alig.PutLeft(DT_AG.ToString(), ' ', 6) + " " + alig.PutLeft(DT_AT.ToString(), ' ', 6) + " " + alig.PutLeft(DT_PW.ToString(), ' ', 6) + " " + alig.PutLeft(DT_CW.ToString(), ' ', 6) + " " + alig.PutLeft(DT_NET.ToString(), ' ', 10));
                    strb.Append("\r\n");
                    strb.Append("---------------------------------------------------------------------------------------");
                    strb.Append("\r\n");                    
                    strb.Append("\r\n");
                    strb.Append("=======================================================================================");
                    strb.Append("\r\n");
                    //strb.Append("Grand Total:                                                                                " + alig.PutLeft(TGross.ToString(), ' ', 10) + " " + alig.PutLeft(TTare.ToString(), ' ', 10) + " " + alig.PutLeft(TNet.ToString(), ' ', 10));
                    strb.Append("Grand Total:                              " + alig.PutLeft(T_TVEH.ToString(), ' ', 6) + " " + alig.PutLeft(T_AG.ToString(), ' ', 6) + " " + alig.PutLeft(T_AT.ToString(), ' ', 6) + " " + alig.PutLeft(T_PW.ToString(), ' ', 6) + " " + alig.PutLeft(T_CW.ToString(), ' ', 6) + " " + alig.PutLeft(T_NET.ToString(), ' ', 10));
                    strb.Append("\r\n");
                    strb.Append("=======================================================================================");
                    strb.Append("\r\n");
                    strb.Append("\f\r\n");
                    if (Set.Rows.Count > 0)
                    {
                        try
                        {
                            FileStream fs = new FileStream(ReportFileName("Date_ItemWiseStoreWeighmentSummary.txt"), FileMode.OpenOrCreate, FileAccess.ReadWrite);
                            fs.SetLength(0);
                            StreamWriter sw = new StreamWriter(fs);
                            sw.Write(strb);
                            sw.Close();
                            fs.Close();
                            frmTextReport frm = new frmTextReport(ReportFileName("Date_ItemWiseStoreWeighmentSummary.txt"), strb.ToString());
                            frm.ShowDialog();
                        }
                        catch (Exception ex)
                        {

                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No Data Found");
                }
                #endregion

            }

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtItemTo_Click(object sender, EventArgs e)
        {
            TextBox t = (TextBox)sender;
            t.SelectAll();
        }

        private void txtItemFrom_Leave(object sender, EventArgs e)
        {
            int value;
            int.TryParse(txtItemFrom.Text.Trim(), out value);
            if (txtItemFrom.Text == "")
            {
                txtItemFrom.Text = "0";
            }
            else if (value > 0)
            {
                txtItemTo.Text = value.ToString();
            }
            else
            {
                txtItemTo.Text = "999999";
            }
        }

        private void txtItemTo_Leave(object sender, EventArgs e)
        {
            if (txtItemTo.Text == "")
            {
                txtItemTo.Text = "999999";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataTable dt = obj.Export(txtDoNumber.Text);


            //if (dt != null && dt.Rows.Count > 0)
            //{
            //    SaveFileDialog sfd = new SaveFileDialog();
            //    sfd.Filter = "Excel Workbook|*.xlsx";
            //    sfd.Title = "Save Excel File";
            //    sfd.FileName = "ExportData.xlsx";

            //    if (sfd.ShowDialog() == DialogResult.OK)
            //    {
            //        using (XLWorkbook wb = new XLWorkbook())
            //        {
            //            wb.Worksheets.Add(dt, "Sheet1");
            //            wb.SaveAs(sfd.FileName);
            //        }

            //        MessageBox.Show("Excel file saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("No Data Found");
            //}

            if (dt != null && dt.Rows.Count > 0)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel XML|*.xml";
                sfd.Title = "Save Excel File";
                sfd.FileName = ReportFileName("ExportData.xml");

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();

                    sb.AppendLine("<?xml version=\"1.0\"?>");
                    sb.AppendLine("<?mso-application progid=\"Excel.Sheet\"?>");
                    sb.AppendLine("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\"");
                    sb.AppendLine(" xmlns:o=\"urn:schemas-microsoft-com:office:office\"");
                    sb.AppendLine(" xmlns:x=\"urn:schemas-microsoft-com:office:excel\"");
                    sb.AppendLine(" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\">");

                    sb.AppendLine(" <Worksheet ss:Name=\"Sheet1\">");
                    sb.AppendLine("  <Table>");

                    // --------------------------
                    // Add Header Row
                    // --------------------------
                    sb.AppendLine("   <Row>");
                    foreach (DataColumn col in dt.Columns)
                    {
                        sb.AppendLine($"    <Cell><Data ss:Type=\"String\">{col.ColumnName}</Data></Cell>");
                    }
                    sb.AppendLine("   </Row>");

                    // --------------------------
                    // Add Data Rows
                    // --------------------------
                    foreach (DataRow row in dt.Rows)
                    {
                        sb.AppendLine("   <Row>");
                        foreach (var item in row.ItemArray)
                        {
                            string value = item.ToString().Replace("&", "&amp;");
                            sb.AppendLine($"    <Cell><Data ss:Type=\"String\">{value}</Data></Cell>");
                        }
                        sb.AppendLine("   </Row>");
                    }

                    sb.AppendLine("  </Table>");
                    sb.AppendLine(" </Worksheet>");
                    sb.AppendLine("</Workbook>");

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

                    MessageBox.Show("Excel XML file saved successfully!", "Success",
                                     MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("No Data Found");
            }


        }
    }
}
