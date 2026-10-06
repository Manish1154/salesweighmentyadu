using System;  
using System.Collections.Generic;  
using System.ComponentModel;  
using System.Data;  
using System.Drawing;  
using System.Linq;  
using System.Text;  
using System.Windows.Forms;  
using System.IO;  


namespace VibrantLib.Classes
{
public class PrintData
    {
        System.IO.StreamReader fileToPrint;  
        System.Drawing.Font printFont;  
        //PrintDoc printDocument1 =new PrintDialog()
        public void Print()
        {
            //string printPath = System.Environment.GetFolderPath(Environment.SpecialFolder.Desktop);  
            //fileToPrint = new System.IO.StreamReader(@"C:\Packing.txt");  
            //printFont = new System.Drawing.Font("Lucida Console", 10);  
            //var lineCount = File.ReadAllLines(@"C:\Packing.txt").Length;  
            //if (lineCount < 45)
            //{
            //    printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("PaperA4", 1000, 600);  
            //}
            //else if (lineCount < 60)
            //{
            //    printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("PaperA4", 1000, 800);  
            //}
            //else
            //{
            //    printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("PaperA4", 1000, 1150);  
            //}
            //DialogResult dr = printDialog1.ShowDialog();  
            //if (dr == System.Windows.Forms.DialogResult.OK)
            //{
            //    printDocument1.Print();  
            //}
            //fileToPrint.Close();  
            //File.Delete(@"C:\Packing.txt");  
        }

    }
}
