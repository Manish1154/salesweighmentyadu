using sql_san;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using VibrantLib.Classes;
using System.Drawing;

namespace CaneDevelopment.Weighments
{
    public partial class PurchyPorting : SForm
    {
        PortingBL obj = new PortingBL();
        DataTable dtNew;
        // StringBuilder rpt = new StringBuilder();
        DataTable dtCentre;
        DataTable dtMode;
        DataTable dtVillage;
        DataTable dtGrower;
        List<PurchyPortRemark> ReportList;
        public PurchyPorting()
        {
            InitializeComponent();
        }
        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            try
            {
                lblSatus.Text = "";
                lblSatus.BackColor = Color.Transparent;
                san_form1.start();
                GWControl.SetData(0);
                txtFile.ReadOnly = true;
                DataSet dttm = obj.GetSocMaster();
                cbSociety.DataSource = null;
                if (dttm.Tables[0].Rows.Count > 0)
                {
                    cbSociety.DataSource = dttm.Tables[0];
                    cbSociety.DisplayMember = "SO_NAME";
                    cbSociety.ValueMember = "SO_CU_CODE";
                }
            }
            catch (Exception ex) { }
        }
        public class PurchyPortStatus
        {
            public string PurchyNumber { get; set; }
            public string Message { get; set; }
            public PortReason PReason { get; set; }

        }
        public class PurchyPortRemark
        {
            public string PurchyNumber { get; set; }
            public string Message { get; set; }
            public RemarkReason RemReason { get; set; }

        }


        public enum PortReason
        {
            Duplicate = 1,
            GrowerOrFatherNameMismatch = 2,
            Revalidate = 3,
            CentreNotFound = 4,
            CentreNotActive = 5,
            VillageNotFound = 6,
            VillageNotActive = 7,
            ModeNotFound = 8,
            RevalidateError = 9,
            RevalidateDateIssue = 10,
            WeightedPurchy = 11,
            OK = 0
        }

        public enum RemarkReason
        {
            Centre_NotFound = 1,
            Centre_NotActive = 2,
            Village_NotFound = 3,
            Village_NotActive = 4,
            Mode_NotFound = 5,
            New_Grower = 6,
            Grower_ModeUpdate = 7,
            Grower_CentreChage = 8,
            Grower_Lock = 9,
            Unicode_Not14_DIGIT = 10,
            ZeroUnicode_Update = 11,
            Unicode_Update = 12,
            Grower_NameNotmatch = 13,
            Grower_FatherNameNotmatch = 14,
            Duplicate_Issue = 15,
            Revalidate_Purchy_Invalid_Date = 16,
            Revalidate_Purchy = 17,
            WeightedPurchy = 18,
            Revalidate = 19
        }
        public static DataTable GetDataTabletFromCSVFile(string csv_file_path)
        {
            DataTable csvData = new DataTable();
            try
            {
                if (csv_file_path.EndsWith(".csv") || csv_file_path.EndsWith(".txt"))
                {
                    using (Microsoft.VisualBasic.FileIO.TextFieldParser csvReader = new Microsoft.VisualBasic.FileIO.TextFieldParser(csv_file_path))
                    {
                        csvReader.SetDelimiters(new string[] {
                    "|"
                });
                        csvReader.HasFieldsEnclosedInQuotes = true;
                        csvData.Columns.Add("VIB_FACT_NAME", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_SOCIETY_NAME", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_VILL_NAME", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_GRW_NAME", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_FATH_NAME", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_BANK_NAME", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_BRANCK_NAME", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_SUPPLY_NAME", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_CENTRE_NAME", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_PURCHY_NUMBER", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_SOC_CODE", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_GRW_VILL", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_GRW_CODE", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_UNIQUE_CODE", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_BNK_CODE", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_IFSC_CODE", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_BANK_ACCOUNT", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_CATEG_PURCHYT", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_CATEG_NAME", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_SUP_MODE", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_MODE_WT", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_CENTRE_CODE", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_ISSUE_TYPE", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_ISSUE_TYPE_NAME", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_CAL_NO", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_FTN_NO", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_COL_NO", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_LONEE_FLAG", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_ISSUE_DATE", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_DEL_DATE", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_STATUS_PURCHY", Type.GetType("System.String"));
                        csvData.Columns.Add("VIB_STATUS_PURCHY_NAME", Type.GetType("System.String"));
                        while (!csvReader.EndOfData)
                        {
                            string[] fieldData = csvReader.ReadFields();
                            for (int i = 0; i < fieldData.Length; i++)
                            {
                                if (fieldData[i] == "")
                                {
                                    fieldData[i] = null;
                                }
                            }
                            csvData.Rows.Add(fieldData);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exce " + ex);
            }
            return csvData;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                lblMsg.Text = "";
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "Plain text files(*.csv; *.txt)| *.csv; *.txt";
                dialog.ShowDialog();
                string SourceURl = "";
                if (dialog.FileName != "")
                {
                    if (cbSociety.Items.Count > 0)
                        cbSociety.DataSource = null;
                    if (dialog.FileName.EndsWith(".csv") || dialog.FileName.EndsWith(".txt"))
                    {
                        dtNew = new DataTable();
                        dtNew = GetDataTabletFromCSVFile(dialog.FileName);
                        txtFile.Text = dialog.SafeFileName;
                        SourceURl = dialog.FileName;
                        if (dtNew.Rows.Count <= 0)
                        {
                            MessageBox.Show("No Data Found");
                            return;
                        }
                        lblMsg.Text = dtNew.Rows.Count + " Records Found";
                    }
                    else
                    {
                        MessageBox.Show("Selected File is Invalid, Please Select valid csv file.", "Purchy Porting", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception " + ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {           
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                pb.Value = 0;
                if (MessageBox.Show("Do You Want Insert  VIB_ISSUED_PORTING Log ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
                {
                    return;
                }
                int PCOUNT = 0;
                lblSatus.Text = "";
                this.Cursor = Cursors.WaitCursor;
                if (dtNew != null && dtNew.Rows.Count > 0)
                {
                    pb.Maximum = dtNew.Rows.Count;
                    obj.ResetData();
                    DataTable dtPortLog = null;
                    if (GWControl.IMP_DELETE_LOG == 0)
                    {
                        dtPortLog = obj.GetIssuePortingFV().Tables[0];
                    }
                    foreach (DataRow dr in dtNew.Rows)
                    {
                        PCOUNT++;
                        pb.Value = PCOUNT;
                        string VIB_FACT_NAME = dr["VIB_FACT_NAME"].ToString();
                        string VIB_SOCIETY_NAME = dr["VIB_SOCIETY_NAME"].ToString();
                        string VIB_VILL_NAME = dr["VIB_VILL_NAME"].ToString();
                        string VIB_GRW_NAME = dr["VIB_GRW_NAME"].ToString();
                        string VIB_FATH_NAME = dr["VIB_FATH_NAME"].ToString();
                        string VIB_BANK_NAME = dr["VIB_BANK_NAME"].ToString();
                        string VIB_BRANCK_NAME = dr["VIB_BRANCK_NAME"].ToString();
                        string VIB_SUPPLY_NAME = dr["VIB_SUPPLY_NAME"].ToString();
                        string VIB_CENTRE_NAME = dr["VIB_CENTRE_NAME"].ToString();
                        string VIB_PURCHY_NUMBER = dr["VIB_PURCHY_NUMBER"].ToString();
                        string VIB_SOC_CODE = dr["VIB_SOC_CODE"].ToString();
                        string VIB_GRW_VILL = dr["VIB_GRW_VILL"].ToString();
                        string VIB_GRW_CODE = dr["VIB_GRW_CODE"].ToString();
                        string VIB_UNIQUE_CODE = dr["VIB_UNIQUE_CODE"].ToString();
                        lblSatus.Text = VIB_GRW_VILL + "/" + VIB_GRW_VILL + "  " + VIB_PURCHY_NUMBER;
                        lblSatus.Update();
                        string VIB_BNK_CODE = dr["VIB_BNK_CODE"].ToString();
                        string VIB_IFSC_CODE = dr["VIB_IFSC_CODE"].ToString();
                        string VIB_BANK_ACCOUNT = dr["VIB_BANK_ACCOUNT"].ToString();
                        string VIB_CATEG_PURCHYT = dr["VIB_CATEG_PURCHYT"].ToString();
                        string VIB_CATEG_NAME = dr["VIB_CATEG_NAME"].ToString();
                        string VIB_SUP_MODE = dr["VIB_SUP_MODE"].ToString();
                        string VIB_MODE_WT = dr["VIB_MODE_WT"].ToString();
                        string VIB_CENTRE_CODE = dr["VIB_CENTRE_CODE"].ToString();
                        string VIB_ISSUE_TYPE = dr["VIB_ISSUE_TYPE"].ToString();
                        string VIB_ISSUE_TYPE_NAME = dr["VIB_ISSUE_TYPE_NAME"].ToString();
                        string VIB_CAL_NO = dr["VIB_CAL_NO"].ToString();
                        string VIB_FTN_NO = dr["VIB_FTN_NO"].ToString();
                        string VIB_COL_NO = dr["VIB_COL_NO"].ToString();
                        string VIB_LONEE_FLAG = dr["VIB_LONEE_FLAG"].ToString();
                        string VIB_ISSUE_DATE = dr["VIB_ISSUE_DATE"].ToString();
                        string VIB_DEL_DATE = dr["VIB_DEL_DATE"].ToString();
                        string VIB_STATUS_PURCHY = dr["VIB_STATUS_PURCHY"].ToString();
                        string VIB_STATUS_PURCHY_NAME = dr["VIB_STATUS_PURCHY_NAME"].ToString();
                        bool InsertL = true;
                        if (dtPortLog != null && dtPortLog.Rows.Count > 0)
                        {
                            // VIB_PURCHY_NUMBER,VIB_DEL_DATE
                            DataRow[] drr = dtPortLog.Select("VIB_PURCHY_NUMBER='" + VIB_PURCHY_NUMBER + "' AND VIB_DEL_DATE='" + VIB_DEL_DATE+"'");
                            if (drr != null && drr.Length > 0)
                            {
                                InsertL = false;
                            }
                        }
                        if (InsertL)
                            obj.InsertDataInTemp(VIB_FACT_NAME, VIB_SOCIETY_NAME, VIB_VILL_NAME, VIB_GRW_NAME, VIB_FATH_NAME, VIB_BANK_NAME, VIB_BRANCK_NAME, VIB_SUPPLY_NAME, VIB_CENTRE_NAME, VIB_PURCHY_NUMBER, VIB_SOC_CODE, VIB_GRW_VILL, VIB_GRW_CODE, VIB_UNIQUE_CODE, VIB_BNK_CODE, VIB_IFSC_CODE, VIB_BANK_ACCOUNT, VIB_CATEG_PURCHYT, VIB_CATEG_NAME, VIB_SUP_MODE, VIB_MODE_WT, VIB_CENTRE_CODE, VIB_ISSUE_TYPE, VIB_ISSUE_TYPE_NAME, VIB_CAL_NO, VIB_FTN_NO, VIB_COL_NO, VIB_LONEE_FLAG, VIB_ISSUE_DATE, VIB_DEL_DATE, VIB_STATUS_PURCHY, VIB_STATUS_PURCHY_NAME);
                    }
                    DataSet dttm = obj.GetSocMaster();
                    cbSociety.DataSource = null;
                    if (dttm.Tables[0].Rows.Count > 0)
                    {
                        cbSociety.DataSource = dttm.Tables[0];
                        cbSociety.DisplayMember = "SO_NAME";
                        cbSociety.ValueMember = "SO_CU_CODE";
                    }
                    this.Cursor = Cursors.Default;
                    //MessageBox.Show("Data Porting Done");
                }
                else
                {
                    this.Cursor = Cursors.Default;
                    MessageBox.Show("No Data Found");
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Port(true);
        }
        void Port(bool UpdateIssued)
        {
            try
            {
                pb.Value = 0;
                lblSatus.Text = "";
                if (cbSociety.SelectedIndex >= 0)
                {
                    string MSG = UpdateIssued ? "Do You Want TO Insert Issued Table" : "Do You Want TO View Only Report";
                    if (UpdateIssued)
                    {
                        if (MessageBox.Show(MSG, "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
                        {
                            this.Cursor = Cursors.Default;
                            return;
                        }
                    }
                    this.Cursor = Cursors.WaitCursor;
                    dtCentre = obj.GetCentre();
                    dtMode = obj.GetMode();
                    dtVillage = obj.GetVillage();
                    //dtGrower = obj.GetGrower();

                    if (dtCentre == null || dtCentre.Rows.Count <= 0)
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("Centre Master Not Found");
                        return;
                    }
                    if (dtMode == null || dtMode.Rows.Count <= 0)
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("Mode Master Not Found");
                        return;
                    }
                    if (dtVillage == null || dtVillage.Rows.Count <= 0)
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("Village Master Not Found");
                        return;
                    }
                    //if (dtGrower == null || dtGrower.Rows.Count <= 0)
                    //{
                    //    this.Cursor = Cursors.Default;
                    //    MessageBox.Show("Grower Master Not Found");
                    //    return;
                    //}

                    // rpt.Clear();
                    int SocCode;
                    int.TryParse(obj.GetSocByCU(cbSociety.SelectedValue.ToString()), out SocCode);
                    if (SocCode <= 0)
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("Invalid SocCode");
                        return;
                    }
                    List<PurchyPortStatus> PList = new List<PurchyPortStatus>();
                    ReportList = new List<PurchyPortRemark>();
                    DataSet ds = obj.GetDataFromTemp(cbSociety.SelectedValue.ToString());
                    int PCount = 0;
                    if (ds != null && ds.Tables[0].Rows.Count > 0)
                    {
                        pb.Maximum = ds.Tables[0].Rows.Count;
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            PCount++;
                            pb.Value = PCount;
                            //DrIssued["VIB_GRW_VILL"].ToString(), DrIssued["VIB_GRW_CODE"].ToString()
                            lblSatus.Text = dr["VIB_GRW_VILL"].ToString() + "/" + dr["VIB_GRW_CODE"].ToString() + "  " + dr["VIB_PURCHY_NUMBER"].ToString();
                            lblSatus.Update();
                            int FreeFlg = 0;

                            DateTime dtISSUE_DATE = DateTime.ParseExact(dr["VIB_ISSUE_DATE"].ToString(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                            DateTime dtDEL_DATE = DateTime.ParseExact(dr["VIB_DEL_DATE"].ToString(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                            int _FactMode;
                            PurchyPortStatus objst = new PurchyPortStatus();
                            objst.PurchyNumber = dr["VIB_PURCHY_NUMBER"].ToString();
                            if (!ValidateCentre(dr, objst))
                            {
                                PList.Add(objst);
                                continue;
                            }
                            if (!(dr["VIB_GRW_VILL"].ToString().Trim() == "0" && dr["VIB_GRW_CODE"].ToString().Trim() == "0" && GWControl.IMP_FREEPURCHY == 1))
                            {
                                if (!ValidateVillage(dr, objst))
                                {
                                    PList.Add(objst);
                                    continue;
                                }
                                if (!ValidateSupplyMode(dr, out _FactMode, objst))
                                {
                                    PList.Add(objst);
                                    continue;
                                }
                                if (!ValidateGrower(dr, UpdateIssued, _FactMode.ToString(), SocCode.ToString(), objst))
                                {
                                    PList.Add(objst);
                                    continue;
                                }
                            }
                            else
                            {
                                _FactMode = GWControl.IMP_FREEPURCHY_MODE;
                                FreeFlg = 1;
                            }
                            int Reval;
                            if (!ValidateIssued(dr, UpdateIssued, objst, FreeFlg, out Reval))
                            {
                                PList.Add(objst);
                                continue;
                            }
                            if (UpdateIssued)
                            {
                                int indsrno;
                                int.TryParse(txtIndSr.Text, out indsrno);
                                obj.InsertIssued(dr["VIB_PURCHY_NUMBER"].ToString(), SocCode, dr["VIB_GRW_VILL"].ToString(), dr["VIB_GRW_CODE"].ToString(), dr["VIB_CATEG_PURCHYT"].ToString(), _FactMode.ToString(), dr["VIB_CENTRE_CODE"].ToString(), dr["VIB_ISSUE_TYPE"].ToString(), dr["VIB_CAL_NO"].ToString(), dr["VIB_FTN_NO"].ToString(), dr["VIB_COL_NO"].ToString(), dr["VIB_LONEE_FLAG"].ToString(), dtISSUE_DATE, dtDEL_DATE, dr["VIB_STATUS_PURCHY"].ToString(), dr["VIB_STATUS_PURCHY_NAME"].ToString(), Reval, indsrno);
                                obj.UpdateUPDATE_FLG(dr["VIB_PURCHY_NUMBER"].ToString(),"1");
                            }
                            PList.Add(objst);
                        }
                        //WriteToFile(rpt.ToString());
                        string FinalString = AddSummary(PList);
                        this.Cursor = Cursors.Default;
                        new frmTextReport("QueryLog.txt", FinalString).ShowDialog();
                        // MessageBox.Show("Done");
                    }
                    else
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("No Data Found");
                    }
                }

            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.ToString());
            }
        }
        public string AddSummary(List<PurchyPortStatus> PurchyList)
        {
            string Group = "";
            if (PurchyList != null && PurchyList.Count > 0)
            {
                Group = "Total: " + PurchyList.Count;
                Group += Environment.NewLine;
                var numberGroups = PurchyList.GroupBy(i => i.PReason).OrderBy(g => g.Key).ToArray();
                foreach (var grp in numberGroups)
                {
                    var number = grp.Key;
                    var total = grp.Count();
                    Group += number + ": " + total;
                    Group += Environment.NewLine;
                }
                //Group += "==========================================";
                //Group += Environment.NewLine;
                //var PrintData = PurchyList.Where(i => i.Message.Length > 0).OrderBy(k => k.PReason).ToArray();
                //foreach (var item in PrintData)
                //{
                //    Group += item.Message;
                //    Group += Environment.NewLine;
                //}
                Group += "==========================================";
                Group += Environment.NewLine;
            }
            Group += Environment.NewLine;
            Group += Environment.NewLine;

            if (ReportList != null && ReportList.Count > 0)
            {
                var numberGroups = ReportList.GroupBy(i => i.RemReason).OrderBy(g => g.Key).ToArray();
                foreach (var grp in numberGroups)
                {
                    var number = grp.Key;
                    var total = grp.Count();
                    Group += Environment.NewLine;
                    Group += Environment.NewLine;
                    Group += number + ": " + total;
                    Group += Environment.NewLine;
                    var RemData = ReportList.Where(d => d.RemReason == number).ToArray();
                    foreach (var remitem in RemData)
                    {
                        Group += Environment.NewLine;
                        Group += "Purchy " + remitem.PurchyNumber + " " + remitem.Message;
                    }
                }
            }



            return Group;
        }


        private static void WriteToFile(string text)
        {
            try
            {
                string path = "QueryLog.txt";
                using (StreamWriter writer = new StreamWriter(path))
                {
                    writer.WriteLine(string.Format(text));
                    writer.Close();
                }
            }
            catch (Exception ex)
            {
            }
        }


        bool ValidateGrower(DataRow DrIssued, bool Update, string _FactMode, string SocCode, PurchyPortStatus objst)
        {
            bool isvalid = true;
            DataRow[] drMain = dtVillage.Select("v_code=" + DrIssued["VIB_GRW_VILL"].ToString());
            DataRow dr = obj.GetGrower(DrIssued["VIB_GRW_VILL"].ToString(), DrIssued["VIB_GRW_CODE"].ToString());
            if (dr == null)
            {
                if (Update)
                {
                    string G_CNT_CD = "0";
                    string G_ALT_CN = "0";
                    if (GWControl.IMP_CENTER_CODE_MISMATCH_UPDATE == 1)
                    {
                        G_CNT_CD = DrIssued["VIB_CENTRE_CODE"].ToString();
                        G_ALT_CN = drMain[0]["V_CNT_CD"].ToString();
                    }
                    else if (GWControl.IMP_CENTER_CODE_MISMATCH_UPDATE == 2)
                    {
                        G_CNT_CD = drMain[0]["V_CNT_CD"].ToString();
                        G_ALT_CN = DrIssued["VIB_CENTRE_CODE"].ToString();
                    }
                    else if (GWControl.IMP_CENTER_CODE_MISMATCH_UPDATE == 3 || GWControl.IMP_CENTER_CODE_MISMATCH_UPDATE == 0)
                    {
                        G_CNT_CD = DrIssued["VIB_CENTRE_CODE"].ToString();
                        G_ALT_CN = DrIssued["VIB_CENTRE_CODE"].ToString();
                    }
                    obj.InsertGrower(DrIssued["VIB_GRW_VILL"].ToString(), DrIssued["VIB_GRW_CODE"].ToString(), DrIssued["VIB_GRW_NAME"].ToString(), DrIssued["VIB_FATH_NAME"].ToString(), SocCode, G_CNT_CD, _FactMode, "2022", G_ALT_CN, DrIssued["VIB_UNIQUE_CODE"].ToString());
                    obj.AddInLogTable(DrIssued["VIB_PURCHY_NUMBER"].ToString(), " NEW GROWER ADDED");
                }
                ReportList.Add(new PurchyPortRemark
                {
                    PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                    Message = "Grower " + DrIssued["VIB_GRW_VILL"].ToString() + " / " + DrIssued["VIB_GRW_CODE"].ToString() + "NEW GROWER",
                    RemReason = RemarkReason.New_Grower
                });


            }
            else
            {
                if (dr["G_MODE"].ToString() != _FactMode)
                {
                    if (GWControl.IMP_MODE_UPDATE == 1)
                    {
                        if (Update)
                        {
                            obj.UpdateGrower(DrIssued["VIB_GRW_VILL"].ToString(), DrIssued["VIB_GRW_CODE"].ToString(), "G_MODE", _FactMode);
                            obj.AddInLogTable(DrIssued["VIB_PURCHY_NUMBER"].ToString(), " Update Mode " + dr["G_MODE"].ToString() + " TO " + _FactMode);
                        }
                        ReportList.Add(new PurchyPortRemark
                        {
                            PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                            Message = " Grower " + DrIssued["VIB_GRW_VILL"].ToString() + "/" + DrIssued["VIB_GRW_CODE"].ToString() + " Update Mode " + dr["G_MODE"].ToString() + "/" + _FactMode,
                            RemReason = RemarkReason.Grower_ModeUpdate
                        });
                    }
                }
                string Cnt = "0";
                if (GWControl.IMP_CENTER_CODE_MISMATCH_UPDATE == 1)
                {
                    Cnt = dr["G_CNT_CD"].ToString();
                }
                else
                {
                    Cnt = dr["G_ALT_CN"].ToString();
                }
                if (Cnt != DrIssued["VIB_CENTRE_CODE"].ToString())
                {
                    if (Update && GWControl.IMP_CENTER_CODE_MISMATCH_UPDATE > 0)
                    {
                        if (GWControl.IMP_CENTER_CODE_MISMATCH_UPDATE == 3)
                        {
                            obj.UpdateGrower(DrIssued["VIB_GRW_VILL"].ToString(), DrIssued["VIB_GRW_CODE"].ToString(), "G_CNT_CD", DrIssued["VIB_CENTRE_CODE"].ToString());
                            obj.UpdateGrower(DrIssued["VIB_GRW_VILL"].ToString(), DrIssued["VIB_GRW_CODE"].ToString(), "G_ALT_CN", DrIssued["VIB_CENTRE_CODE"].ToString());
                        }
                        else if (GWControl.IMP_CENTER_CODE_MISMATCH_UPDATE == 1)
                        {
                            obj.UpdateGrower(DrIssued["VIB_GRW_VILL"].ToString(), DrIssued["VIB_GRW_CODE"].ToString(), "G_CNT_CD", DrIssued["VIB_CENTRE_CODE"].ToString());
                        }
                        else if (GWControl.IMP_CENTER_CODE_MISMATCH_UPDATE == 2)
                        {
                            obj.UpdateGrower(DrIssued["VIB_GRW_VILL"].ToString(), DrIssued["VIB_GRW_CODE"].ToString(), "G_ALT_CN", DrIssued["VIB_CENTRE_CODE"].ToString());
                        }
                        obj.AddInLogTable(DrIssued["VIB_PURCHY_NUMBER"].ToString(), "Update Centre " + Cnt + " TO " + DrIssued["VIB_CENTRE_CODE"].ToString());
                    }
                    ReportList.Add(new PurchyPortRemark
                    {
                        PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                        Message = " Grower " + DrIssued["VIB_GRW_VILL"].ToString() + "/" + DrIssued["VIB_GRW_CODE"].ToString() + " Update Centre " + Cnt + "/" + DrIssued["VIB_CENTRE_CODE"].ToString(),
                        RemReason = RemarkReason.Grower_CentreChage
                    });
                }
                if (dr["G_LOCK"].ToString() != "0")
                {
                    if (Update)
                    {
                        if (GWControl.IMP_GROWER_LOCK_THEN_GROWER_UNLOCK == 1)
                        {
                            obj.UpdateGrower(DrIssued["VIB_GRW_VILL"].ToString(), DrIssued["VIB_GRW_CODE"].ToString(), "G_LOCK", "0");
                            obj.AddInLogTable(DrIssued["VIB_PURCHY_NUMBER"].ToString(), "Unlock Grower  " + dr["G_LOCK"].ToString() + " TO 0");
                        }
                    }
                    ReportList.Add(new PurchyPortRemark
                    {
                        PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                        Message = " Grower " + DrIssued["VIB_GRW_VILL"].ToString() + "/" + DrIssued["VIB_GRW_CODE"].ToString() + " Grower Lock " + dr["G_LOCK"].ToString(),
                        RemReason = RemarkReason.Grower_Lock
                    });
                }
                if (dr["G_UNIQUE_CODE"].ToString() == "0")
                {
                    if (DrIssued["VIB_UNIQUE_CODE"].ToString().Length != 14)
                    {
                        ReportList.Add(new PurchyPortRemark
                        {
                            PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                            Message = " Grower " + DrIssued["VIB_GRW_VILL"].ToString() + "/" + DrIssued["VIB_GRW_CODE"].ToString() + " ZERO UNICODE/" + DrIssued["VIB_UNIQUE_CODE"].ToString(),
                            RemReason = RemarkReason.Unicode_Not14_DIGIT
                        });
                    }
                    else
                    {
                        if (Update)
                        {
                            obj.UpdateGrower(DrIssued["VIB_GRW_VILL"].ToString(), DrIssued["VIB_GRW_CODE"].ToString(), "G_UNIQUE_CODE", DrIssued["VIB_UNIQUE_CODE"].ToString());
                            obj.AddInLogTable(DrIssued["VIB_PURCHY_NUMBER"].ToString(), " Update Unicode " + "0" + " TO " + DrIssued["VIB_UNIQUE_CODE"].ToString());
                        }
                        ReportList.Add(new PurchyPortRemark
                        {
                            PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                            Message = " Grower " + DrIssued["VIB_GRW_VILL"].ToString() + "/" + DrIssued["VIB_GRW_CODE"].ToString() + " Update ZERO Unicode " + "0" + "/" + DrIssued["VIB_UNIQUE_CODE"].ToString(),
                            RemReason = RemarkReason.ZeroUnicode_Update
                        });

                    }
                }
                else if (dr["G_UNIQUE_CODE"].ToString() != "0" && dr["G_UNIQUE_CODE"].ToString() != DrIssued["VIB_UNIQUE_CODE"].ToString())
                {
                    if (DrIssued["VIB_UNIQUE_CODE"].ToString().Length != 14)
                    {
                        ReportList.Add(new PurchyPortRemark
                        {
                            PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                            Message = " Grower " + DrIssued["VIB_GRW_VILL"].ToString() + "/" + DrIssued["VIB_GRW_CODE"].ToString() + "  UNICODE " + dr["G_UNIQUE_CODE"].ToString() + " / " + DrIssued["VIB_UNIQUE_CODE"].ToString(),
                            RemReason = RemarkReason.Unicode_Not14_DIGIT
                        });
                    }
                    else
                    {
                        if (Update)
                        {
                            string MSg = "Do you Want to Update Unicode " + DrIssued["VIB_GRW_VILL"].ToString() + "/" + DrIssued["VIB_GRW_CODE"].ToString() + " Old unicode" + dr["G_UNIQUE_CODE"].ToString() + " New Unicode" + DrIssued["VIB_UNIQUE_CODE"].ToString();
                            if (MessageBox.Show(MSg, "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                            {
                                obj.UpdateGrower(DrIssued["VIB_GRW_VILL"].ToString(), DrIssued["VIB_GRW_CODE"].ToString(), "G_UNIQUE_CODE", DrIssued["VIB_UNIQUE_CODE"].ToString());
                                obj.AddInLogTable(DrIssued["VIB_PURCHY_NUMBER"].ToString(), " Update Unicode " + dr["G_UNIQUE_CODE"].ToString() + " TO " + DrIssued["VIB_UNIQUE_CODE"].ToString());
                            }
                        }
                        ReportList.Add(new PurchyPortRemark
                        {
                            PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                            Message = " Grower " + DrIssued["VIB_GRW_VILL"].ToString() + "/" + DrIssued["VIB_GRW_CODE"].ToString() + "  UNICODE UPDATE" + dr["G_UNIQUE_CODE"].ToString() + " / " + DrIssued["VIB_UNIQUE_CODE"].ToString(),
                            RemReason = RemarkReason.Unicode_Update
                        });
                    }
                }
                if (dr["G_NAME"].ToString().Trim() != DrIssued["VIB_GRW_NAME"].ToString().Trim())
                {
                    objst.Message = "Purchy " + DrIssued["VIB_PURCHY_NUMBER"].ToString() + " Grower " + DrIssued["VIB_GRW_VILL"].ToString() + " / " + DrIssued["VIB_GRW_CODE"].ToString() + " Grower Name not match " + dr["G_NAME"].ToString() + " / " + DrIssued["VIB_GRW_NAME"].ToString();
                    objst.PReason = PortReason.OK;
                    if (GWControl.IMP_GROWER_OR_FATHER_NAME_MISMATCH != 1)
                    {
                        objst.PReason = PortReason.GrowerOrFatherNameMismatch;
                        isvalid = false;
                    }
                    ReportList.Add(new PurchyPortRemark
                    {
                        PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                        Message = " Grower " + DrIssued["VIB_GRW_VILL"].ToString() + "/" + DrIssued["VIB_GRW_CODE"].ToString() + " Grower Name not match " + dr["G_NAME"].ToString() + " / " + DrIssued["VIB_GRW_NAME"].ToString(),
                        RemReason = RemarkReason.Grower_NameNotmatch
                    });
                }
                if (dr["G_Father"].ToString().Trim() != DrIssued["VIB_FATH_NAME"].ToString().Trim())
                {
                    objst.Message = "Purchy " + DrIssued["VIB_PURCHY_NUMBER"].ToString() + " Grower " + DrIssued["VIB_GRW_VILL"].ToString() + "/" + DrIssued["VIB_GRW_CODE"].ToString() + " Grower Father Name not match " + dr["G_Father"].ToString() + "/" + DrIssued["VIB_FATH_NAME"].ToString();
                    objst.PReason = PortReason.OK;
                    if (GWControl.IMP_GROWER_OR_FATHER_NAME_MISMATCH != 1)
                    {
                        objst.PReason = PortReason.GrowerOrFatherNameMismatch;
                        isvalid = false;
                    }
                    ReportList.Add(new PurchyPortRemark
                    {
                        PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                        Message = " Grower " + DrIssued["VIB_GRW_VILL"].ToString() + "/" + DrIssued["VIB_GRW_CODE"].ToString() + " Grower Father Name not match " + dr["G_Father"].ToString() + "/" + DrIssued["VIB_FATH_NAME"].ToString(),
                        RemReason = RemarkReason.Grower_FatherNameNotmatch
                    });
                }
            }
            return isvalid;
        }
        bool ValidateCentre(DataRow DrIssued, PurchyPortStatus objst)
        {
            // DataRow dr = obj.GetCentre(DrIssued["VIB_CENTRE_CODE"].ToString());
            DataRow[] drMain = dtCentre.Select("c_code=" + DrIssued["VIB_CENTRE_CODE"].ToString());
            if (drMain == null || drMain.Length <= 0)
            {
                objst.Message = "Centre " + DrIssued["VIB_CENTRE_CODE"].ToString() + " Not Found";
                objst.PReason = PortReason.CentreNotFound;
                ReportList.Add(new PurchyPortRemark
                {
                    PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                    Message = "Centre " + DrIssued["VIB_CENTRE_CODE"].ToString() + " Not Found",
                    RemReason = RemarkReason.Centre_NotFound
                });
                return false;
            }
            DataRow dr = drMain[0];
            int _Status;
            int.TryParse(dr["C_CENTALLOTED"].ToString(), out _Status);
            if (_Status == 0)
            {
                objst.Message = " Centre " + DrIssued["VIB_CENTRE_CODE"].ToString() + " NOT ALLOTED";
                objst.PReason = PortReason.CentreNotActive;
                ReportList.Add(new PurchyPortRemark
                {
                    PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                    Message = "Centre " + DrIssued["VIB_CENTRE_CODE"].ToString() + " NOT ALLOTED",
                    RemReason = RemarkReason.Centre_NotActive
                });
                return false;
            }
            return true;
        }
        bool ValidateVillage(DataRow DrIssued, PurchyPortStatus objst)
        {
            // DataRow dr = obj.GetVillage(DrIssued["VIB_GRW_VILL"].ToString());                      
            DataRow[] drMain = dtVillage.Select("v_code=" + DrIssued["VIB_GRW_VILL"].ToString());
            if (drMain == null || drMain.Length <= 0)
            {
                objst.Message = " Village " + DrIssued["VIB_GRW_VILL"].ToString() + " Not Found";
                objst.PReason = PortReason.VillageNotFound;
                ReportList.Add(new PurchyPortRemark
                {
                    PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                    Message = objst.Message,
                    RemReason = RemarkReason.Village_NotFound
                });
                return false;
            }
            DataRow dr = drMain[0];
            int _Status;
            int.TryParse(dr["V_ALLOTED"].ToString(), out _Status);
            if (_Status == 0)
            {
                objst.Message = " Village " + DrIssued["VIB_GRW_VILL"].ToString() + " NOT ALLOTED";
                objst.PReason = PortReason.VillageNotActive;
                ReportList.Add(new PurchyPortRemark
                {
                    PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                    Message = objst.Message,
                    RemReason = RemarkReason.Village_NotActive
                });
                return false;
            }
            return true;
        }
        bool ValidateSupplyMode(DataRow DrIssued, out int Mode, PurchyPortStatus objst)
        {
            //DataRow dr = obj.GetMode(DrIssued["VIB_SUP_MODE"].ToString());
            DataRow[] drMain = dtMode.Select("MD_AGENCY_CODE=" + DrIssued["VIB_SUP_MODE"].ToString());
            if (drMain == null || drMain.Length <= 0)
            {
                objst.Message = " SupplyMode " + DrIssued["VIB_SUP_MODE"].ToString() + " Not Found";
                objst.PReason = PortReason.ModeNotFound;
                ReportList.Add(new PurchyPortRemark
                {
                    PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                    Message = objst.Message,
                    RemReason = RemarkReason.Mode_NotFound
                });
                Mode = 0;
                return false;
            }
            DataRow dr = drMain[0];
            int.TryParse(dr["MD_CODE"].ToString(), out Mode);
            return true;
        }
        bool ValidateIssued(DataRow DrIssued, bool Update, PurchyPortStatus objst,int FreeFlg, out int RevalNO)
        {
            RevalNO = 0;
            int OLDIS_VILL, OLDIS_GROW; DateTime OlddSDT;
            int NEWIS_VILL, NEWIS_GROW; DateTime NEWdSDT;
            DataRow dr = obj.GetIssued(DrIssued["VIB_PURCHY_NUMBER"].ToString());
            if (dr == null)
            {
                objst.Message = "";
                objst.PReason = PortReason.OK;
                return true;
            }
            if (dr["IS_STATUS"].ToString() != "0")
            {
                if (Update)
                {
                    obj.UpdateUPDATE_FLG(DrIssued["VIB_PURCHY_NUMBER"].ToString(), "5");
                    if (GWControl.FACTORY_CODE == 60)
                    {
                        obj.AddInLogTable(DrIssued["VIB_PURCHY_NUMBER"].ToString(), "ALREADEY WEIGHTED PURCHY");
                    }
                }
                objst.Message = "Alreadey Weighted Purchy";
                objst.PReason = PortReason.WeightedPurchy;
                ReportList.Add(new PurchyPortRemark
                {
                    PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                    Message = "Alreadey Weighted Purchy",
                    RemReason = RemarkReason.WeightedPurchy
                });
                return false;
            }
            OlddSDT = Convert.ToDateTime(dr["IS_DS_DT"].ToString());
            int.TryParse(dr["IS_VILL"].ToString(), out OLDIS_VILL);
            int.TryParse(dr["IS_GROW"].ToString(), out OLDIS_GROW);
            NEWdSDT = DateTime.ParseExact(DrIssued["VIB_DEL_DATE"].ToString(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
            int.TryParse(DrIssued["VIB_GRW_VILL"].ToString(), out NEWIS_VILL);
            int.TryParse(DrIssued["VIB_GRW_CODE"].ToString(), out NEWIS_GROW);
            if (OLDIS_VILL == NEWIS_VILL && OLDIS_GROW == NEWIS_GROW && NEWdSDT.Date == OlddSDT.Date)
            {
                objst.Message = "Purchy " + DrIssued["VIB_PURCHY_NUMBER"].ToString() + " Duplicate Indent ";
                objst.PReason = PortReason.Duplicate;
                ReportList.Add(new PurchyPortRemark
                {
                    PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                    Message = " Duplicate Indent ",
                    RemReason = RemarkReason.Duplicate_Issue
                });
                if (Update)
                {
                    obj.UpdateUPDATE_FLG(DrIssued["VIB_PURCHY_NUMBER"].ToString(), "1");
                }
                    return false;
            }
            else if (OLDIS_VILL == NEWIS_VILL && OLDIS_GROW == NEWIS_GROW && NEWdSDT.Date != OlddSDT.Date)
            {
                if (NEWdSDT.Date < OlddSDT.Date)
                {
                    objst.Message = "Purchy " + DrIssued["VIB_PURCHY_NUMBER"].ToString() + " Revalidate Purchy Invalid Date ";
                    objst.PReason = PortReason.RevalidateDateIssue;
                    ReportList.Add(new PurchyPortRemark
                    {
                        PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                        Message = "Purchy Not Updated " + NEWdSDT.Date.ToString("dd/MM/yyyy") + " / " + OlddSDT.Date.ToString("dd/MM/yyyy"),
                        RemReason = RemarkReason.Revalidate_Purchy_Invalid_Date
                    });
                    return false;
                }
                if (Update)
                {
                    ReportList.Add(new PurchyPortRemark
                    {
                        PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                        Message = NEWdSDT.Date.ToString("dd/MM/yyyy") + "/" + OlddSDT.Date.ToString("dd/MM/yyyy"),
                        RemReason = RemarkReason.Revalidate_Purchy
                    });
                    if (obj.UpdateIssued(DrIssued["VIB_PURCHY_NUMBER"].ToString()) > 0)
                    {
                        string NewReval = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT ISNULL(MAX(IS_REVAL),0)+1 FROM VIB_IMP_ISSUED WHERE IS_OLDNO='" + DrIssued["VIB_PURCHY_NUMBER"].ToString() + "'", Constr.constr);
                        int.TryParse(NewReval, out RevalNO);
                        obj.AddInLogTable(DrIssued["VIB_PURCHY_NUMBER"].ToString(), "PURCHY REVALIDATE ");
                        objst.Message = "Purchy " + DrIssued["VIB_PURCHY_NUMBER"].ToString() + " Revalidate Purchy ";
                        objst.PReason = PortReason.Revalidate;
                        return true;
                    }
                    else
                    {
                        objst.Message = "Purchy " + DrIssued["VIB_PURCHY_NUMBER"].ToString() + " Problem  while Revalidate Update ";
                        objst.PReason = PortReason.RevalidateError;
                        return false;
                    }
                }
                else
                {
                    ReportList.Add(new PurchyPortRemark
                    {
                        PurchyNumber = DrIssued["VIB_PURCHY_NUMBER"].ToString(),
                        Message = NEWdSDT.Date.ToString("dd/MM/yyyy") + "/" + OlddSDT.Date.ToString("dd/MM/yyyy"),
                        RemReason = RemarkReason.Revalidate_Purchy
                    });
                    objst.Message = "Purchy " + DrIssued["VIB_PURCHY_NUMBER"].ToString() + " Revalidate Purchy ";
                    objst.PReason = PortReason.Revalidate;
                    //rpt.Append(Environment.NewLine);
                    //rpt.Append(objst.Message);
                    return true;
                }
            }
            return false;
        }

        private void button3_Click(object sender, EventArgs e)
        {

            Port(false);
        }
    }
}
