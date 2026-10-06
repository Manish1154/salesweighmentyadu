using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.utility;

namespace CaneDevelopment.Weighments
{
    public partial class OtherWeightmentPrint : SForm
    {
        OthPrint Oth = new OthPrint();
        VibrantLib.Server.Command cmd = null;
        public static Int64 TempPurchy = 0;
        ToolStripMenuItem menuitem;
        string ControlNO = "";
        public OtherWeightmentPrint(string OthNo)
        {
            InitializeComponent();
            ControlNO = OthNo;

        }
        private void OtherWeightmentPrint_Load(object sender, EventArgs e)
        {
            san_form1.start();
            LoadData();
        }
        void LoadData()
        {
            DataTable Set = Oth.OthPrinting(ControlNO);
            if (Set != null && Set.Rows.Count > 0)
            {
                lblcounterno.Text = Set.Rows[0]["Oth_No"].ToString();
                lbltokdate.Text = Convert.ToDateTime(Set.Rows[0]["OTH_TOKEN_DATE"]).ToString("dd-MMM-yyyy");
                lblvechicleno.Text = Set.Rows[0]["OTH_TRUCK"].ToString();
                lblcustomer.Text = Set.Rows[0]["OTH_SUPPLIER"].ToString();
                lblgrosswt.Text = Set.Rows[0]["OTH_GROSS"].ToString();
                lblgrossdate.Text = Convert.ToDateTime(Set.Rows[0]["OTH_GROSS_DATE"]).ToString("dd-MMM-yyyy");
                string GrossTime = DateTime.ParseExact(Set.Rows[0]["OTH_GROSS_TIME"].ToString(), "HHmm", System.Globalization.CultureInfo.InvariantCulture).ToString("hh:mm tt");
                lblgrosstime.Text = GrossTime;
                lbltarewt.Text = Set.Rows[0]["OTH_TARE"].ToString();
                lbltaredate.Text = Convert.ToDateTime(Set.Rows[0]["OTH_TARE_DATE"]).ToString("dd-MMM-yyyy");
                string TareTime = DateTime.ParseExact(Set.Rows[0]["OTH_TARE_TIME"].ToString(), "HHmm", System.Globalization.CultureInfo.InvariantCulture).ToString("hh:mm tt");
                lbltaretime.Text = TareTime;
                lblnetwt.Text = Set.Rows[0]["NETWT"].ToString();
                lblopr.Text = Set.Rows[0]["OTH_TARE_OPER"].ToString();
                string GrossFIMGName = Set.Rows[0]["OTH_GR_FIMG"].ToString();
                string GrossBIMGName = Set.Rows[0]["OTH_GR_BIMG"].ToString();
                string TareFIMGName = Set.Rows[0]["OTH_TR_FIMG"].ToString();
                string TareBIMGName = Set.Rows[0]["OTH_TR_BIMG"].ToString();
                if (GrossFIMGName.Length > 5)
                {
                    try
                    {
                        PGRFI.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, GrossFIMGName));
                        PGRFI.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    catch (Exception ex)
                    {
                    }

                }
                if (GrossBIMGName.Length > 5)
                {
                    try
                    {
                        PGRBI.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, GrossBIMGName));
                        PGRBI.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    catch (Exception ex)
                    {
                    }
                }
                if (TareFIMGName.Length > 5)
                {
                    try
                    {
                        PTRFI.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, TareFIMGName));
                        PTRFI.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    catch (Exception ex)
                    {
                    }
                }
                if (TareBIMGName.Length > 5)
                {
                    try
                    {
                        PTRBI.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, TareBIMGName));
                        PTRBI.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }
        }
      

        private void gboxGross_Enter(object sender, EventArgs e)
        {

        }           
        

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Bitmap bmp = new Bitmap(gboxPrint.Width, gboxPrint.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            gboxPrint.DrawToBitmap(bmp, new System.Drawing.Rectangle(0, 0, gboxPrint.Width, gboxPrint.Height));
            e.Graphics.DrawImage((System.Drawing.Image)bmp, 0, 0);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            gboxPrint.Visible = true;
            PrintDocument Pd = new PrintDocument();
            PrintPreviewDialog ppd = new PrintPreviewDialog();
            Pd.PrintPage += this.printDocument1_PrintPage;
            ppd.Document = Pd;
            Pd.PrinterSettings.Copies = 1;
            Pd.Print();
            this.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
