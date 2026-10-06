using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib;
using VibrantLib.Classes.Tool;
using System.Xml.Serialization;

namespace CaneDevelopment.Tool
{
    public partial class PurchyPrintingSetting : SForm
    {
        #region objects
        PurchyPrinting purchyprinting = new PurchyPrinting();
        PurchyPrintRoot purchyformat = null;
        PurchyPrintPage page = null;
        Label selectedlabel = null;
        //string filename = @"purchyprintingformat.purformat";
        public static string MFileName = "";

        #endregion
        public PurchyPrintingSetting()
        {
            InitializeComponent();
        }

        private void PurchyPrintingSetting_Load(object sender, EventArgs e)
        {
            try
            {
                //string[] purchydatacolumn = purchyprinting.GetColumnsForPurchy();
                //listDataColumns.DataSource = purchydatacolumn;
                //page = new PurchyPrintPage();
                //page.ViewElement = new List<Element>();
                //purchyformat = new PurchyPrintRoot()
                //{
                //    Report = new PurchyPrintReport()

                //};
                //purchyformat.Report.Page = page;
                if (MFileName.Length>0 &&File.Exists(MFileName))
                {
                    LoadDesignFromFile(MFileName);
                }

            }
            catch (Exception ex)
            {

            }
        }

        private void listDataColumns_MouseDown(object sender, MouseEventArgs e)
        {

            DoDragDrop((listDataColumns.SelectedItem), DragDropEffects.All);
        }

        private void information_panel1_DragEnter(object sender, DragEventArgs e)
        {
            try
            {
                if (e.Data.GetDataPresent(typeof(string)))
                {
                    e.Effect = DragDropEffects.Move;
                }
            }
            catch (Exception ex) { }
        }

        private void information_panel1_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                string data = ((string)e.Data.GetData(typeof(string)));

                Point dscreen = new Point(e.X, e.Y);
                Point dclient = information_panel1.PointToClient(dscreen);

                Label currentlabel = new Label()
                {
                    Text = data,
                    Top = dclient.Y,
                    Left = dclient.X,
                    AutoSize = true,
                    Padding = new Padding(0),
                    Margin = new Padding(0)
                };
                currentlabel.Click += currentlabel_Click;

                ValueElement ve = new ValueElement()
                {
                    Name = currentlabel.Name,
                    ViewType = elementtype.columnvalue.ToString(),
                    Value = data,
                    PointX = dclient.X,
                    PointY = dclient.Y
                };
                page.ViewElement.Add(ve);
                currentlabel.Tag = ve;
                selectedlabel = currentlabel;
                //purchyformat.Report.Page=page;
                propertyGrid1.SelectedObject = ve;
                information_panel1.Controls.Add(currentlabel);
                //information_panel.HitTestInfo hitinfo = gv_table_mapping.HitTest(dclient.X, dclient.Y);
                //gv_table_mapping.Rows[hitinfo.RowIndex].Cells[hitinfo.ColumnIndex].Value = listrow[0].ToString();
                //gv_table_mapping.Rows[hitinfo.RowIndex].Cells[hitinfo.ColumnIndex + 1].Value = listrow[1].ToString();
            }
            catch (Exception ex) { }
        }

        void currentlabel_Click(object sender, EventArgs e)
        {
            try
            {
                Label label = (Label)sender;
                selectedlabel = label;
                propertyGrid1.SelectedObject = label.Tag;
            }
            catch (Exception ex)
            {
              
            }
        }

        
        private void savebtn3_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Purchy Format (*.purformat)|*.purformat";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    if (ofd.CheckFileExists)
                    {
                        //File.Copy(ofd.FileName, filename, true);
                        LoadDesignFromFile(ofd.FileName);
                    }
                }
            }
            catch (Exception ex)
            {
                
            }
        }

        private void LoadDesignFromFile(string FileName)
        {
            try
            {
                MFileName = FileName;              
                information_panel1.head_text =Path.GetFileName(FileName);                
                btnNewDesign_Click(btnNewDesign, new EventArgs());
                XmlSerializer serializer = new XmlSerializer(typeof(PurchyPrintRoot));
                StreamReader reader = new StreamReader(FileName);
                purchyformat = (PurchyPrintRoot)serializer.Deserialize(reader);
                if(purchyformat!=null)
                page = purchyformat.Report.Page;
                List<Element> elements = purchyformat.Report.Page.ViewElement;
                txtPurchyLines.Text = purchyformat.Report.Page.Lines.ToString();
                txtpurchyperpage.Text = purchyformat.Report.Page.Purchyies.ToString();
                reader.Close();
                foreach (Element element in elements)
                {
                    if (element.GetType() == typeof(ValueElement))
                    {
                        ValueElement valueelement = (ValueElement)element;
                        Label currentlabel = new Label()
                        {
                            Text = valueelement.Value,
                            Top = valueelement.PointY,
                            Left = valueelement.PointX,
                            AutoSize = true,
                            Padding = new Padding(0),
                            Margin = new Padding(0)
                        };
                        currentlabel.Click += currentlabel_Click;

                        //ValueElement ve = new ValueElement()
                        //{
                        //    Name = valueelement.Name,
                        //    ViewType = valueelement.ViewType,
                        //    Value = valueelement.Value,
                        //    PointX=valueelement.
                        //};
                        currentlabel.Tag = valueelement;
                        propertyGrid1.SelectedObject = valueelement;
                        selectedlabel = currentlabel;
                        information_panel1.Controls.Add(currentlabel);
                        
                    }
                    else
                    {

                    }

                }
                string ViewName = Path.GetFileNameWithoutExtension(FileName);
                string[] purchydatacolumn = purchyprinting.GetColumnsForPurchy(ViewName);
                listDataColumns.DataSource = purchydatacolumn;
            }
            catch (Exception ex)
            {
                
            }
           
        }

        void propertyGrid1_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {

            if (e.ChangedItem.Label.ToLower() == "value")
            {
                selectedlabel.Text = e.ChangedItem.Value.ToString();
                selectedlabel.Update();
            }
            if (e.ChangedItem.Label.ToLower() == "pointy" || e.ChangedItem.Label.ToLower() == "pointx")
            {
                Element element = (Element)propertyGrid1.SelectedObject;
                selectedlabel.Top = element.PointY;
                selectedlabel.Left = element.PointX;
                selectedlabel.Update();
            }
        }

        private void btnSaveDesign_Click(object sender, EventArgs e)
        {
            
        }

        private void btnNewDesign_Click(object sender, EventArgs e)
        {
            try
            {
                selectedlabel = null;
                foreach (Element el1 in purchyformat.Report.Page.ViewElement)
                {
                    if (el1.GetType() == typeof(ValueElement))
                    {
                        ValueElement ve = (ValueElement)el1;
                        ve = null;
                    }

                }
                purchyformat.Report.Page.ViewElement.Clear();

                Panel infoheader = information_panel1.panel_heading;
                while (information_panel1.Controls.Count > 1)
                    foreach (Control ctr in information_panel1.Controls)
                    {
                        if (!ctr.Equals(infoheader))
                        {
                            ctr.Dispose();
                        }
                    }
                propertyGrid1.SelectedObject = null;

                //information_panel1.Controls.Clear();
                //information_panel1.Controls.Add(infoheader);
            }
            catch (Exception ex)
            {
            }


        }

        private void btnDeleteDesign_Click(object sender, EventArgs e)
        {
            try
            {
                btnNewDesign_Click(btnNewDesign, new EventArgs());
                if(File.Exists(MFileName))
                {
                    File.Delete(MFileName);
                    MessageBox.Show("Design Deleted");
                }
            }
            catch (Exception ex)
            {
              
            }
        }

        private void txtPurchyLines_TextChanged(object sender, EventArgs e)
        {
            try
            {
                purchyformat.Report.Page.Lines = Convert.ToInt32(txtPurchyLines.Text);
            }
            catch (Exception ex)
            {
              
            }
            
        }

        private void txtpurchyperpage_TextChanged(object sender, EventArgs e)
        {
            try
            {
                purchyformat.Report.Page.Purchyies = Convert.ToInt32(txtpurchyperpage.Text);
            }
            catch (Exception ex)
            {
             
            }
            
        }

        private void Save_Click(object sender, EventArgs e)
        {
            try
            {
                if (purchyformat != null)
                {                    
                    purchyformat.Report.Page.ViewElement.RemoveAll(d => d.ViewType.Trim().Length==0);
                    
                }
                XmlSerializer serializer = new XmlSerializer(typeof(PurchyPrintRoot));
                StreamWriter writer = new StreamWriter(MFileName);
                serializer.Serialize(writer, purchyformat);
                writer.Flush();
                writer.Close();
                MessageBox.Show("Design Saved");
            }
            catch (Exception ex)
            {


            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Purchy Format (*.purformat)|*.purformat";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    if (ofd.CheckFileExists)
                    {
                        //File.Copy(ofd.FileName, filename, true);
                        LoadDesignFromFile(ofd.FileName);
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void headinglabel1_Click(object sender, EventArgs e)
        {

        }

        private void PurchyPrintingSetting_FormClosed(object sender, FormClosedEventArgs e)
        {
            MFileName = "";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
