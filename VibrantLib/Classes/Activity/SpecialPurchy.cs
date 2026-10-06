using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Classes.Activity
{
    public class SpecialPurchy : comman.Comman
    {
        //DataSet dsIndents = new DataSet();
        //public string getVillageName(string VillCode)
        //{
        //    return get_text_data("Select v_name from Village where v_code=@code", Parameter("@code", VillCode));
        //}
        //public System.Data.DataRow getGrowerInfo(string vill, string code)
        //{
        //    return get_data_row("Select g_name,g_father,g_mode,g_lock,g_IndentLock,g_bad,g_cnt_cd,g_alt_cn from Grower where g_vill=@vill and g_code=@code", Parameter("@vill", vill), Parameter("@code", code));
        //}

        //public System.Data.DataTable getModes()
        //{
        //    return get_data_set("Select md_code,md_name from Mode").Tables[0];
        //}

        //public void ProcessSpecialPurchy(string vill, string code, string purchytype, string canetype, string mode, int CoutPurchy, int CentreCode, int AltCentreCode, DateTime BringingDate, out string msg)
        //{
        //    msg = "";
        //    if (purchytype == "0")
        //    {
        //        msg = priorityPurchy(vill, code, CoutPurchy, mode, CentreCode, AltCentreCode, canetype,BringingDate);
        //    }
        //    else if (purchytype == "2")
        //    {
        //        msg = BurntCaneIssuence(vill, code, CoutPurchy, mode, CentreCode, AltCentreCode,BringingDate);
        //    }
        //    else if (purchytype == "1")
        //    {
        //        msg = CropCutPurchy(vill, code, CoutPurchy, mode, CentreCode, AltCentreCode, canetype, BringingDate);
        //    }
        //    else if (purchytype == "3")
        //    {
        //        msg = LoanPurchyIssuance(vill, code, CoutPurchy, mode, CentreCode, AltCentreCode, BringingDate);
        //    }
        //}

        //private string LoanPurchyIssuance(string vill, string code, int CoutPurchy, string mode, int CentreCode, int AltCentreCode, DateTime BringingDate)
        //{
        //    int Issuance_Mode_LoanPurchy;
        //    long LoanPurchySerial;
        //    string FL = get_text_data("Select top 1 S_LoanPurchyMode from Season");
        //    string LoanSerial = get_text_data("Select top 1 S_LoanPurchySerial from Season");
        //    long.TryParse(LoanSerial, out LoanPurchySerial);
        //    int.TryParse(FL, out Issuance_Mode_LoanPurchy);
        //    DataSet dsPurchy = new DataSet();
        //    if (Issuance_Mode_LoanPurchy == 1)
        //    {
        //        dsPurchy = get_data_set("Select * from Indents where I_VILL=@vill and I_GROW=@grow and  I_NUMBER=0 and I_STATUS=0 order by I_ftn desc,I_col desc", Parameter("@vill", vill), Parameter("@grow", code));
        //    }
        //    else
        //    {
        //        dsPurchy = get_data_set("Select * from Indents where I_VILL=@vill and I_GROW=@grow and  I_NUMBER=0 and I_STATUS=0 order by I_ftn,I_col", Parameter("@vill", vill), Parameter("@grow", code));
        //    }
        //    List<VibrantLib.Classes.Indent> indentlist = new List<VibrantLib.Classes.Indent>();
        //    tabletolist(indentlist, dsPurchy.Tables[0]);
        //    int ModePurchy;
        //    String Modep = getModesPurchy(mode);
        //    int.TryParse(Modep, out ModePurchy);
        //    int count = 0;
        //    DataTable dtIssuance = CreateIssueDataTable();
        //    DataTable dtIndent = CreateIndentTable();
        //    while (count < CoutPurchy)
        //    {
        //        if (indentlist.Count > 0)
        //        {

        //            DateTime dt = Constr.getDateTime();
        //            if (ModePurchy == 1)
        //            {
        //                LoanPurchySerial++;
        //                VibrantLib.Classes.Indent _indent = indentlist.First<Indent>();
        //                dtIndent.Rows.Add(LoanPurchySerial, _indent.I_ROWNO, 5);
        //                indentlist.Remove(_indent);
        //                dtIssuance.Rows.Add(LoanPurchySerial, vill, code, _indent.I_CATEG,_indent.I_FTN, _indent.I_COL, mode, CentreCode, dt.ToString("MM/dd/yyyy"), BringingDate.ToString("MM/dd/yyyy"), 0, 0, 0, _indent.i_variety, AltCentreCode);
        //                count++;
        //            }
        //            else
        //            {
        //                LoanPurchySerial++;
        //                int[] arrvar = new int[ModePurchy];
        //                int[] arrcatag = new int[ModePurchy];
        //                int ftn = 0, col = 0;
        //                for (int i = 0; i < ModePurchy; i++)
        //                {
        //                    VibrantLib.Classes.Indent _indent = indentlist.First<Indent>();
        //                    dtIndent.Rows.Add(LoanPurchySerial, _indent.I_ROWNO, 5);
        //                    arrvar[i] = _indent.i_variety;
        //                    arrcatag[i] = _indent.I_CATEG;
        //                    ftn = _indent.I_FTN;
        //                    col = _indent.I_COL;
        //                    indentlist.Remove(_indent);
        //                }
        //                var var = (from item in arrvar
        //                           group item by item into g
        //                           orderby g.Count() descending
        //                           select new { Item = g.Key, Count = g.Count() }).First();
        //                var catag = (from item in arrcatag
        //                             group item by item into g
        //                             orderby g.Count() descending
        //                             select new { Item = g.Key, Count = g.Count() }).First();
        //                //catg,ftn,col
        //                dtIssuance.Rows.Add(LoanPurchySerial, vill, code, catag.Item, ftn, col, mode, CentreCode, dt.ToString("MM/dd/yyyy"), BringingDate.ToString("MM/dd/yyyy"), 0, 0, 0, var.Item, AltCentreCode);
        //                count++;
        //            }
        //        }
        //    }
        //    string Status = "";
        //    if (dtIssuance.Rows.Count > 0)
        //    {
        //        //// using (SqlConnection connection = new SqlConnection(Constr.constr))
        //        {

        //            //connection.Open();
        //            // SqlCommand // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            //cmd.CommandType = CommandType.StoredProcedure;
        //            SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
        //           string query = "LoanPurchy_Process";

        //           execute_Procedure(query,
        //            Parameter("@tblIssued", dtIssuance),
        //            Parameter("@tblIndent", dtIndent),
        //            Parameter("@user", Constr.currentuser),
        //            outCount);
        //            //cmd.CommandTimeout = 10000;
        //            //cmd.ExecuteNonQuery();
        //            Status = outCount.Value.ToString();
        //        }
        //    }
        //    return Status;
        //}

        //private string BurntCaneIssuence(string vill, string grower, int CoutPurchy, string mode, int CentreCode, int AltCentreCode, DateTime BringingDate)
        //{
        //    int Issuance_Mode_BurntCane;
        //    long BurntCaneSerial;
        //    string FL = get_text_data("Select top 1 S_BurtCaneMode from Season");
        //    string BurntSerial = get_text_data("Select top 1 S_BurntCaneSerial from Season");
        //    long.TryParse(BurntSerial, out BurntCaneSerial);
        //    int.TryParse(FL, out Issuance_Mode_BurntCane);
        //    DataSet dsPurchy = new DataSet();
        //    if (Issuance_Mode_BurntCane == 1)
        //    {
        //        dsPurchy = get_data_set("Select * from Indents where I_VILL=@vill and I_GROW=@grow and  I_NUMBER=0 and I_STATUS=0 order by I_ftn desc,I_col desc", Parameter("@vill", vill), Parameter("@grow", grower));
        //    }
        //    else
        //    {
        //        dsPurchy = get_data_set("Select * from Indents where I_VILL=@vill and I_GROW=@grow and  I_NUMBER=0 and I_STATUS=0 order by I_ftn,I_col", Parameter("@vill", vill), Parameter("@grow", grower));
        //    }
        //    List<VibrantLib.Classes.Indent> indentlist = new List<VibrantLib.Classes.Indent>();
        //    tabletolist(indentlist, dsPurchy.Tables[0]);
        //    int ModePurchy;
        //    String Modep = getModesPurchy(mode);
        //    int.TryParse(Modep, out ModePurchy);
        //    int count = 0;
        //    DataTable dtIssuance = CreateIssueDataTable();
        //    DataTable dtIndent = CreateIndentTable();
        //    while (count < CoutPurchy)
        //    {
        //        if (indentlist.Count > 0)
        //        {

        //            DateTime dt = Constr.getDateTime();
        //            if (ModePurchy == 1)
        //            {
        //                BurntCaneSerial++;
        //                VibrantLib.Classes.Indent _indent = indentlist.First<Indent>();
        //                dtIndent.Rows.Add(BurntCaneSerial, _indent.I_ROWNO, 5);
        //                indentlist.Remove(_indent);
        //                dtIssuance.Rows.Add(BurntCaneSerial, vill, grower, _indent.I_CATEG, _indent.I_FTN, _indent.I_COL, mode, CentreCode, dt.ToString("MM/dd/yyyy"), BringingDate.ToString("MM/dd/yyyy"), 0, 0, 0, _indent.i_variety, AltCentreCode);
        //                count++;
        //            }
        //            else
        //            {
        //                BurntCaneSerial++;
        //                int[] arrvar = new int[ModePurchy];
        //                int[] arrcatag = new int[ModePurchy];
        //                int ftn = 0, col = 0;
        //                for (int i = 0; i < ModePurchy; i++)
        //                {
        //                    VibrantLib.Classes.Indent _indent = indentlist.First<Indent>();
        //                    dtIndent.Rows.Add(BurntCaneSerial, _indent.I_ROWNO, 5);
        //                    arrvar[i] = _indent.i_variety;
        //                    arrcatag[i] = _indent.I_CATEG;
        //                    ftn = _indent.I_FTN;
        //                    col = _indent.I_COL;
        //                    indentlist.Remove(_indent);
        //                }
        //                var var = (from item in arrvar
        //                           group item by item into g
        //                           orderby g.Count() descending
        //                           select new { Item = g.Key, Count = g.Count() }).First();
        //                var catag = (from item in arrcatag
        //                             group item by item into g
        //                             orderby g.Count() descending
        //                             select new { Item = g.Key, Count = g.Count() }).First();
        //                //catg,ftn,col
        //                dtIssuance.Rows.Add(BurntCaneSerial, vill, grower, catag.Item, ftn, col, mode, CentreCode, dt.ToString("MM/dd/yyyy"), BringingDate.ToString("MM/dd/yyyy"), 0, 0, 0, var.Item, AltCentreCode);
        //                count++;
        //            }
        //        }
        //    }
        //    string Status = "";
        //    if (dtIssuance.Rows.Count > 0)
        //    {
        //        // using (SqlConnection connection = new SqlConnection(Constr.constr))
        //        {

        //            //connection.Open();
        //            // SqlCommand // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            //cmd.CommandType = CommandType.StoredProcedure;
        //            SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
        //            string query = "BurntCane_Process";
        //            execute_Procedure(query,
        //            Parameter("@tblIssued", dtIssuance),
        //            Parameter("@tblIndent", dtIndent),
        //            Parameter("@user", Constr.currentuser),
        //            outCount);
        //            //cmd.CommandTimeout = 10000;
        //            //cmd.ExecuteNonQuery();
        //            Status = outCount.Value.ToString();
        //        }
        //    }
        //    return Status;
        //}
        //private string priorityPurchy(string vill, string grower, int CoutPurchy, string mode, int CentreCode, int AltCentreCode, string catg, DateTime BringingDate)
        //{

        //    long PriorityPurchySerial;
        //    string PrioritySerial = get_text_data("Select top 1 S_PriorityPurchySerial from Season");
        //    long.TryParse(PrioritySerial, out PriorityPurchySerial);           
        //    DataSet dsPurchy = new DataSet();
        //    dsPurchy = get_data_set("Select * from Indents where I_VILL=@vill and I_GROW=@grow and I_NUMBER=0 and I_STATUS=0 and  I_Categ in(" + getCateg(catg) + ") order by I_ftn ,I_col ", Parameter("@vill", vill), Parameter("@grow", grower));           
        //    List<VibrantLib.Classes.Indent> indentlist = new List<VibrantLib.Classes.Indent>();
        //    tabletolist(indentlist, dsPurchy.Tables[0]);
        //    int ModePurchy;
        //    String Modep = getModesPurchy(mode);
        //    int.TryParse(Modep, out ModePurchy);
        //    int count = 0;
        //    DataTable dtIssuance = CreateIssueDataTable();
        //    DataTable dtIndent = CreateIndentTable();
        //    while (count < CoutPurchy)
        //    {
        //        if (indentlist.Count > 0)
        //        {

        //            DateTime dt = Constr.getDateTime();
        //            if (ModePurchy == 1)
        //            {
        //                PriorityPurchySerial++;
        //                VibrantLib.Classes.Indent _indent = indentlist.First<Indent>();
        //                dtIndent.Rows.Add(PriorityPurchySerial, _indent.I_ROWNO, 5);
        //                indentlist.Remove(_indent);
        //                dtIssuance.Rows.Add(PriorityPurchySerial, vill, grower, _indent.I_CATEG, _indent.I_FTN, _indent.I_COL, mode, CentreCode, dt.ToString("MM/dd/yyyy"), BringingDate.ToString("MM/dd/yyyy"), 0, 0, 0, _indent.i_variety, AltCentreCode);
        //                count++;
        //            }
        //            else
        //            {
        //                PriorityPurchySerial++;
        //                int[] arrvar = new int[ModePurchy];
        //                int[] arrcatag = new int[ModePurchy];
        //                int ftn = 0, col = 0;
        //                for (int i = 0; i < ModePurchy; i++)
        //                {
        //                    VibrantLib.Classes.Indent _indent = indentlist.First<Indent>();
        //                    dtIndent.Rows.Add(PriorityPurchySerial, _indent.I_ROWNO, 5);
        //                    arrvar[i] = _indent.i_variety;
        //                    arrcatag[i] = _indent.I_CATEG;
        //                    ftn = _indent.I_FTN;
        //                    col = _indent.I_COL;
        //                    indentlist.Remove(_indent);
        //                }
        //                var var = (from item in arrvar
        //                           group item by item into g
        //                           orderby g.Count() descending
        //                           select new { Item = g.Key, Count = g.Count() }).First();
        //                var catag = (from item in arrcatag
        //                             group item by item into g
        //                             orderby g.Count() descending
        //                             select new { Item = g.Key, Count = g.Count() }).First();
        //                //catg,ftn,col
        //                dtIssuance.Rows.Add(PriorityPurchySerial, vill, grower, catag.Item, ftn, col, mode, CentreCode, dt.ToString("MM/dd/yyyy"), BringingDate.ToString("MM/dd/yyyy"), 0, 0, 0, var.Item, AltCentreCode);
        //                count++;
        //            }
        //        }
        //    }
        //    string Status = "";
        //    if (dtIssuance.Rows.Count > 0)
        //    {
        //        // using (SqlConnection connection = new SqlConnection(Constr.constr))
        //        {
        //            //connection.Open();
        //            // SqlCommand // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            //cmd.CommandType = CommandType.StoredProcedure;
        //            SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
        //            string query = "PriorityPurchy_Process";
        //            execute_Procedure(query,
        //            Parameter("@tblIssued", dtIssuance),
        //            Parameter("@tblIndent", dtIndent),
        //            Parameter("@user", Constr.currentuser),
        //            outCount);
        //            //cmd.CommandTimeout = 10000;
        //            //cmd.ExecuteNonQuery();
        //            Status = outCount.Value.ToString();
        //        }
        //    }
        //    return Status;            
        //}
        //private string CropCutPurchy(string vill, string grower, int CoutPurchy, string mode, int CentreCode, int AltCentreCode, string catg, DateTime BringingDate)
        //{
        //    int Issuance_Mode_CropCut;
        //    long CropCutSerial;
        //    string CropCut = get_text_data("Select top 1 S_CropCutSerial from Season");
        //    string FL = get_text_data("Select top 1 S_CropCutMode from Season");
        //    long.TryParse(CropCut, out CropCutSerial);
        //    int.TryParse(FL, out Issuance_Mode_CropCut);
        //    DataSet dsPurchy = new DataSet();
        //    if (Issuance_Mode_CropCut == 1)
        //    {
        //        dsPurchy = get_data_set("Select * from Indents where I_VILL=@vill and I_GROW=@grow and I_NUMBER=0 and I_STATUS=0 and  I_Categ in(" + getCateg(catg) + ") order by I_ftn desc ,I_col desc", Parameter("@vill", vill), Parameter("@grow", grower));
        //    }
        //    else
        //    {
        //        dsPurchy = get_data_set("Select * from Indents where I_VILL=@vill and I_GROW=@grow and I_NUMBER=0 and I_STATUS=0 and  I_Categ in(" + getCateg(catg) + ") order by I_ftn  ,I_col ", Parameter("@vill", vill), Parameter("@grow", grower));
        //    }           
        //    List<VibrantLib.Classes.Indent> indentlist = new List<VibrantLib.Classes.Indent>();
        //    tabletolist(indentlist, dsPurchy.Tables[0]);
        //    int ModePurchy;
        //    String Modep = getModesPurchy(mode);
        //    int.TryParse(Modep, out ModePurchy);
        //    int count = 0;
        //    DataTable dtIssuance = CreateIssueDataTable();
        //    DataTable dtIndent = CreateIndentTable();
        //    while (count < CoutPurchy)
        //    {
        //        if (indentlist.Count > 0)
        //        {

        //            DateTime dt = Constr.getDateTime();
        //            if (ModePurchy == 1)
        //            {
        //                CropCutSerial++;
        //                VibrantLib.Classes.Indent _indent = indentlist.First<Indent>();
        //                dtIndent.Rows.Add(CropCutSerial, _indent.I_ROWNO, 5);
        //                indentlist.Remove(_indent);
        //                dtIssuance.Rows.Add(CropCutSerial, vill, grower, _indent.I_CATEG, _indent.I_FTN, _indent.I_COL, mode, CentreCode, dt.ToString("MM/dd/yyyy"), BringingDate.ToString("MM/dd/yyyy"), 0, 0, 0, _indent.i_variety, AltCentreCode);
        //                count++;
        //            }
        //            else
        //            {
        //                CropCutSerial++;
        //                int[] arrvar = new int[ModePurchy];
        //                int[] arrcatag = new int[ModePurchy];
        //                int ftn = 0, col = 0;
        //                for (int i = 0; i < ModePurchy; i++)
        //                {
        //                    VibrantLib.Classes.Indent _indent = indentlist.First<Indent>();
        //                    dtIndent.Rows.Add(CropCutSerial, _indent.I_ROWNO, 5);
        //                    arrvar[i] = _indent.i_variety;
        //                    arrcatag[i] = _indent.I_CATEG;
        //                    ftn = _indent.I_FTN;
        //                    col = _indent.I_COL;
        //                    indentlist.Remove(_indent);
        //                }
        //                var var = (from item in arrvar
        //                           group item by item into g
        //                           orderby g.Count() descending
        //                           select new { Item = g.Key, Count = g.Count() }).First();
        //                var catag = (from item in arrcatag
        //                             group item by item into g
        //                             orderby g.Count() descending
        //                             select new { Item = g.Key, Count = g.Count() }).First();
        //                //catg,ftn,col
        //                dtIssuance.Rows.Add(CropCutSerial, vill, grower, catag.Item, ftn, col, mode, CentreCode, dt.ToString("MM/dd/yyyy"), BringingDate.ToString("MM/dd/yyyy"), 0, 0, 0, var.Item, AltCentreCode);
        //                count++;
        //            }
        //        }
        //    }
        //    string Status = "";
        //    if (dtIssuance.Rows.Count > 0)
        //    {
        //        // using (SqlConnection connection = new SqlConnection(Constr.constr))
        //        {
        //            //connection.Open();
        //            // SqlCommand // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            //cmd.CommandType = CommandType.StoredProcedure;
        //            SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
        //           string query = "CropCut_Process";
        //           execute_Procedure(query,
        //            Parameter("@tblIssued", dtIssuance),
        //            Parameter("@tblIndent", dtIndent),
        //            Parameter("@user", Constr.currentuser),
        //            outCount);
        //            //cmd.CommandTimeout = 10000;
        //            //cmd.ExecuteNonQuery();
        //            Status = outCount.Value.ToString();
        //        }
        //    }
        //    return Status;
        //}

        //private void tabletolist(List<Indent> objList, DataTable dataTable)
        //{

        //    foreach (DataRow dr in dataTable.Rows)
        //    {
        //        Indent indent = new Indent();
        //        int.TryParse(dr["i_vill"].ToString(), out indent.I_VILL);
        //        int.TryParse(dr["I_GROW"].ToString(), out indent.I_GROW);
        //        int.TryParse(dr["I_CATEG"].ToString(), out indent.I_CATEG);
        //        int.TryParse(dr["I_FTN"].ToString(), out indent.I_FTN);
        //        int.TryParse(dr["I_COL"].ToString(), out indent.I_COL);
        //        int.TryParse(dr["i_variety"].ToString(), out indent.i_variety);
        //        long.TryParse(dr["I_ROWNO"].ToString(), out indent.I_ROWNO);
        //        objList.Add(indent);
        //    }
        //}
        //DataTable CreateIssueDataTable()
        //{
        //    DataTable dtTemp = new DataTable();
        //    dtTemp.Columns.Add(new DataColumn("IsNumber", typeof(long)));
        //    dtTemp.Columns.Add(new DataColumn("Vill", typeof(int)));
        //    dtTemp.Columns.Add(new DataColumn("Grow", typeof(int)));
        //    dtTemp.Columns.Add(new DataColumn("Categ", typeof(int)));
        //    dtTemp.Columns.Add(new DataColumn("Ftn", typeof(int)));
        //    dtTemp.Columns.Add(new DataColumn("Col", typeof(int)));
        //    dtTemp.Columns.Add(new DataColumn("Mode", typeof(int)));
        //    dtTemp.Columns.Add(new DataColumn("Centre", typeof(int)));
        //    dtTemp.Columns.Add(new DataColumn("IssueDate", typeof(string)));
        //    dtTemp.Columns.Add(new DataColumn("BringingDate", typeof(string)));
        //    dtTemp.Columns.Add(new DataColumn("CalNO", typeof(string)));
        //    dtTemp.Columns.Add(new DataColumn("SheetNo", typeof(string)));
        //    dtTemp.Columns.Add(new DataColumn("Pur_Serial", typeof(int)));
        //    dtTemp.Columns.Add(new DataColumn("Variety", typeof(int)));
        //    dtTemp.Columns.Add(new DataColumn("AltCnt", typeof(int)));
        //    return dtTemp;
        //}
        //DataTable CreateIndentTable()
        //{
        //    DataTable dtTemp = new DataTable();
        //    dtTemp.Columns.Add(new DataColumn("IsNumber", typeof(long)));
        //    dtTemp.Columns.Add(new DataColumn("RowNumber", typeof(int)));
        //    dtTemp.Columns.Add(new DataColumn("Status", typeof(int)));
        //    return dtTemp;
        //}

        //public string getFreePurchyforBurntCane(string Vill, string Grower)
        //{
        //    return get_text_data("Select Count(*) from Indents where I_VILL=@vill and I_GROW=@grow and  I_NUMBER=0 and I_STATUS=0", Parameter("@vill", Vill), Parameter("@grow", Grower));
        //}

        //public string getModesPurchy(String Code)
        //{
        //    return get_text_data("Select md_no_pu from Mode where md_code=@code", Parameter("@code", Code));
        //}
        //public string getBadCaneFromSetting()
        //{
        //    return get_text_data("Select top 1 S_MaxNoBadCane from Season");
        //}
        //public string getFreePurchy(string Vill, string grow, string cbCateg)
        //{
        //    return get_text_data("Select Count(*) from Indents where I_VILL=@vill and I_GROW=@grow and  I_NUMBER=0 and I_STATUS=0 and I_Categ in(" + getCateg(cbCateg) + ")", Parameter("@vill", Vill), Parameter("@grow", grow));
        //}
        //string getCateg(string cbCateg)
        //{
        //    string categ = "";
        //    if (cbCateg == "ER")
        //    {
        //        categ = "11,12";
        //    }
        //    else if (cbCateg == "EP")
        //    {
        //        categ = "13";
        //    }
        //    else if (cbCateg == "GR")
        //    {
        //        categ = "21,22";
        //    }
        //    else if (cbCateg == "GP")
        //    {
        //        categ = "23";
        //    }
        //    else if (cbCateg == "RR")
        //    {
        //        categ = "31,32";
        //    }
        //    else if (cbCateg == "RP")
        //    {
        //        categ = "33";
        //    }
        //    else if (cbCateg == "Early")
        //    {
        //        categ = "11,12,13";
        //    }
        //    else if (cbCateg == "General")
        //    {
        //        categ = "21,22,23";
        //    }
        //    else if (cbCateg == "Reject")
        //    {
        //        categ = "31,32,33";
        //    }
        //    return categ;
        //}
        //public string getLoanAmount(string Vill, string Grower)
        //{
        //    return get_text_data("Select SUM(Lo_Amount)Loan from Loan where Lo_VillCode=@vill and Lo_GrowerCode=@code", Parameter("@vill", Vill), Parameter("@code", Grower));
        //}

        //public string getMillPurAmount(string Vill, string Grower)
        //{
        //    return get_text_data("Select sum(M_AMOUNT)Amount from MILL_PUR where M_VILL=@vill and M_GROW=@code", Parameter("@vill", Vill), Parameter("@code", Grower));
        //}

        //public string getMinLoanPurchyAmount()
        //{
        //    return get_text_data("Select top 1 S_MinLoanPurchyAmount from Season"); 
        //}

        //public string getQty(string Code)
        //{
        //    return get_text_data("Select md_Qty from Mode where md_code=@code", Parameter("@code", Code));
        //}

        //public string getGenralRate()
        //{
        //    return get_text_data("Select top 1 S_GMGenTotRate from Season"); 
        //}

        //public string getIssuedPurchy(string Vill, string Grower)
        //{
        //    return get_text_data("Select COUNT(*) from Issued where IS_STATUS=0 and IS_VILL=@vill and IS_GROW=@code", Parameter("@vill", Vill), Parameter("@code", Grower));
        //}
        //public string getIssuePurchyTokenGross(string Vill, string Grower)
        //{
        //    return get_text_data("Select COUNT(*) from Issued where IS_STATUS=5 and (exists(select 1 from Token where T_IndentNo=IS_NO)or exists(select 1 from Gross where G_IndentNo=IS_NO)) and IS_VILL=@vill and IS_GROW=@code", Parameter("@vill", Vill), Parameter("@code", Grower));
        //}
    }
}
