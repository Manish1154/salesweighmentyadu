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
    public partial class PrintImgGatePass : Form
    {
        private String TokenNo = "";
        public PrintImgGatePass(string TokenNo)
        {
            InitializeComponent();
            this.TokenNo = TokenNo;
        }

        private void PrintImg_Load(object sender, EventArgs e)
        {
            string Query = "SELECT * FROM VIEW_OTH_WEIGHT_PRINT where OTH_NO=" + TokenNo;
            DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
            if (PurchyData != null && PurchyData.Rows.Count == 0)
            {
                MessageBox.Show("Data Not Found");
                this.Close();
                return;
            }
            DataRow dr = PurchyData.Rows[0];
            lblToken.Text = dr["oth_no"].ToString();
            lblCustomer.Text = dr["OTH_PARTY_NAME"].ToString();
            lblVehicaleNo.Text = dr["oth_truck"].ToString();
            lblItemName.Text = dr["IT_DESC"].ToString();           
            lblSupName.Text = dr["OTH_NARRATION"].ToString();
            lblDriverName.Text = dr["OTH_DRIVER"].ToString();
            lblDrverMobile.Text = dr["OTH_DRIVERMOB"].ToString();
            LblWeightType.Text = dr["WtType"].ToString();      
            lblPrintDate.Text= dr["sysdate"].ToString();
            label69.Text="Gate Pass For Vehicle IN          "+ dr["Fullname"].ToString();
            lblChallanWeight.Text = dr["OTH_CHALLANWT"].ToString();
            lblDONO.Text = dr["OTHER_IGP"].ToString();
            lblDateTime.Text = dr["OTH_TOKENDATETIME"].ToString();
            lblIssuedBy.Text = dr["tokuser"].ToString();
            lblCardNo.Text= dr["OTH_CARD_NO"].ToString(); 
            lblPrintBy.Text = Constr.UserName;
            Thread.Sleep(1000);
            PrintDocument Pd = new PrintDocument();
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
            button1.Visible = false;
            groupBox4.Refresh();
            Bitmap bmp = new Bitmap(groupBox4.Width, groupBox4.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            groupBox4.DrawToBitmap(bmp, new System.Drawing.Rectangle(0, 0, groupBox4.Width, groupBox4.Height));
            e.Graphics.DrawImage((System.Drawing.Image)bmp, 0, 0);
            button1.Visible = true;
            groupBox4.Refresh();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
         
        }

        private void label69_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void label45_Click(object sender, EventArgs e)
        {

        }

        private void label41_Click(object sender, EventArgs e)
        {

        }

        private void label126_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblChallanWeight_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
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
