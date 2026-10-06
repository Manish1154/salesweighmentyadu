using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Model;

namespace CaneDevelopment
{
    public partial class frmTextReport : Form
    {
        public frmTextReport()
        {
            InitializeComponent();
        }
        string fileName = "",data="";
        public frmTextReport(string fileName,string data)
        {
            InitializeComponent();
            this.fileName = fileName;
            this.data = data;
        }

        private void frmTextReport_Load(object sender, EventArgs e)
        {
            if (System.IO.File.Exists(fileName))
            {
                //string value = System.IO.File.ReadAllText(fileName);
                rtbData.Text = data;
            }
            rtbData.Text = data;
            StreamWriter writer = new StreamWriter("print.vib");
            writer.Write(data);
            writer.Close();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string RunFile = "PRINT_";
                RunFile += "LPT1".Trim() + ".bat";
                System.Diagnostics.Process.Start(RunFile);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);               
            }
            
            //string PAT="";
            //if (System.IO.File.Exists("PrintLPT.txt") && data.Length > 0)
            //{
            //    PAT = System.IO.File.ReadAllText("PrintLPT.txt");
            //    System.IO.File.Copy(fileName, PAT, true);
            //}                       
        }
    }
}
