using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Weighments
{
    public partial class PrintImgExit : Form
    {
        private String TokenNo = "";
        public PrintImgExit(string TokenNo)
        {
            InitializeComponent();
            this.TokenNo = TokenNo;
        }

        private void PrintImg_Load(object sender, EventArgs e)
        {
            string Query = "SELECT * FROM VIEW_OTH_WEIGHT_PRINT where OTH_NO=" + TokenNo ;
            DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
            if (PurchyData != null && PurchyData.Rows.Count == 0)
            {
                MessageBox.Show("Data Not Found");
                this.Close();
                return;
            }
            DataRow dr = PurchyData.Rows[0];
            lblToken.Text = dr["oth_no"].ToString();           
            lblVehicaleNo.Text = dr["oth_truck"].ToString();
            lblItemName.Text = dr["IT_DESC"].ToString();
            lblGross.Text = dr["oth_gross"].ToString() +" Kg";
            lblTare.Text = dr["oth_tare"].ToString() + " Kg"; 
            LblNet.Text = dr["NetW"].ToString() + " Kg";            
            LblWeightType.Text = dr["WtType"].ToString();
            lblGatePassTime.Text = dr["OTH_TOKENDATETIME"].ToString();
            lblGDT.Text = dr["OTH_GROSSDATETIME"].ToString();
            lblTDT.Text = dr["OTH_TAREDATETIME"].ToString();
            lblPrintDate.Text= dr["sysdate"].ToString();
            label69.Text = "Exit Gate Pass For Vehicle" + dr["Fullname"].ToString();            
            string OTH_TOK_FIMG = dr["OTH_TOK_FIMG"].ToString();
            string OTH_TOK_BIMG = dr["OTH_TOK_BIMG"].ToString();
            lblIssuedBy.Text = dr["exitopr"].ToString();           
            lblPrintBy.Text = Constr.UserName;
            try
            {
                pbW1Fimg1.Image = Image.FromFile(@"ImgFileBackup/" + OTH_TOK_FIMG);
                pbW1Fimg1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            catch (Exception ex)
            {
                //  MessageBox.Show(ex.Message);
            }
            try
            {
                pbW1Fimg2.Image = Image.FromFile(@"ImgFileBackup/" + OTH_TOK_BIMG);
                pbW1Fimg2.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            catch (Exception ex)
            {
                // MessageBox.Show(ex.Message);
            }
            Thread.Sleep(1000);
            PrintDocument Pd = new PrintDocument();
            Pd.DefaultPageSettings.PaperSize = new PaperSize("A5", 583, 827);
            Pd.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
            Pd.DefaultPageSettings.Landscape = false;
            PrintPreviewDialog ppd = new PrintPreviewDialog();
            Pd.PrintPage += this.printDocument1_PrintPage;
            ppd.Document = Pd;
            Pd.PrinterSettings.Copies = 1;
            Pd.Print();
            Thread.Sleep(2000);
            this.Close();

        }      
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
           
            groupBox4.Refresh();
            Bitmap bmp = new Bitmap(groupBox4.Width, groupBox4.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            groupBox4.DrawToBitmap(bmp, new System.Drawing.Rectangle(0, 0, groupBox4.Width, groupBox4.Height));
            e.Graphics.DrawImage((System.Drawing.Image)bmp, 0, 0);           
            groupBox4.Refresh();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
         
        }

        private void label69_Click(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void label51_Click(object sender, EventArgs e)
        {

        }

        private void label57_Click(object sender, EventArgs e)
        {

        }
    }
}
