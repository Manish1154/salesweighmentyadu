using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MandiWeighment.Printing;
using sql_san;

namespace MandiWeighment.Forms
{
    public partial class PurchyPrintingSetting : SForm
    {
        private PurchyPrintRoot format;
        private Label selectedLabel;
        private const int CellWidth = 8;
        private const int CellHeight = 18;

        public PurchyPrintingSetting()
        {
            InitializeComponent();
            listDataColumns.Items.Add("[Text]");
            listDataColumns.Items.AddRange(MandiPrintFormat.Fields);
            Button remove = new Button { Text = "Remove Item", Location = new Point(135, 13), Size = new Size(94, 25) };
            remove.Click += RemoveItem_Click;
            panel1.Controls.Add(remove);
            headinglabel1.Visible = false;
        }

        private void PurchyPrintingSetting_Load(object sender, EventArgs e)
        {
            Run(delegate { DisplayFormat(MandiPrintFormat.LoadActive()); });
        }

        private void DisplayFormat(PurchyPrintRoot loaded)
        {
            foreach (Label label in information_panel1.Controls.OfType<Label>().Where(l => l.Tag is ValueElement).ToArray())
                label.Dispose();
            format = loaded;
            selectedLabel = null;
            propertyGrid1.SelectedObject = null;
            txtPurchyLines.Text = format.Report.Page.Lines.ToString();
            txtpurchyperpage.Text = format.Report.Page.Purchyies.ToString();
            foreach (ValueElement item in format.Report.Page.ViewElement.Cast<ValueElement>())
                AddLabel(item);
            information_panel1.head_text = "Mandi slip layout";
        }

        private void AddLabel(ValueElement item)
        {
            Label label = new Label
            {
                AutoSize = true,
                Font = new Font(FontFamily.GenericMonospace, 9F),
                Padding = new Padding(0),
                Margin = new Padding(0),
                Tag = item
            };
            label.Click += CurrentLabel_Click;
            information_panel1.Controls.Add(label);
            PositionLabel(label);
        }

        private void PositionLabel(Label label)
        {
            ValueElement item = (ValueElement)label.Tag;
            item.PointX = Math.Max(0, item.Column - 1) * CellWidth;
            item.PointY = 25 + Math.Max(0, item.Row - 1) * CellHeight;
            label.Location = new Point(item.PointX, item.PointY);
            label.Text = item.Value ?? "";
        }

        private void CurrentLabel_Click(object sender, EventArgs e)
        {
            selectedLabel = (Label)sender;
            propertyGrid1.SelectedObject = selectedLabel.Tag;
        }

        private void listDataColumns_MouseDown(object sender, MouseEventArgs e)
        {
            int index = listDataColumns.IndexFromPoint(e.Location);
            if (index >= 0)
                listDataColumns.DoDragDrop(listDataColumns.Items[index].ToString(), DragDropEffects.Copy);
        }

        private void information_panel1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(string)))
                e.Effect = DragDropEffects.Copy;
        }

        private void information_panel1_DragDrop(object sender, DragEventArgs e)
        {
            if (format == null)
            {
                MessageBox.Show("Load a design or select New Design first.");
                return;
            }
            string value = (string)e.Data.GetData(typeof(string));
            Point location = information_panel1.PointToClient(new Point(e.X, e.Y));
            ValueElement item = new ValueElement
            {
                ViewType = value == "[Text]" ? "textvalue" : "columnvalue",
                Value = value == "[Text]" ? "TEXT" : value,
                Row = Math.Max(1, (location.Y - 25 - information_panel1.AutoScrollPosition.Y) / CellHeight + 1),
                Column = Math.Max(1, (location.X - information_panel1.AutoScrollPosition.X) / CellWidth + 1)
            };
            format.Report.Page.ViewElement.Add(item);
            AddLabel(item);
            selectedLabel = information_panel1.Controls.OfType<Label>().First(l => ReferenceEquals(l.Tag, item));
            propertyGrid1.SelectedObject = item;
        }

        private void propertyGrid1_PropertyValueChanged(object sender, PropertyValueChangedEventArgs e)
        {
            if (selectedLabel != null)
                PositionLabel(selectedLabel);
        }

        private void btnNewDesign_Click(object sender, EventArgs e)
        {
            if (format != null && MessageBox.Show("Discard the current unsaved design?", "New Design",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            DisplayFormat(new PurchyPrintRoot
            {
                Report = new PurchyPrintReport
                {
                    Page = new PurchyPrintPage { Lines = 16, Purchyies = 1, ViewElement = new System.Collections.Generic.List<Element>() }
                }
            });
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog { Filter = "Purchy Format (*.purformat)|*.purformat" })
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    Run(delegate { DisplayFormat(MandiPrintFormat.Load(dialog.FileName)); });
        }

        private void Save_Click(object sender, EventArgs e)
        {
            Run(delegate
            {
                int lines;
                if (format == null || !int.TryParse(txtPurchyLines.Text, out lines))
                    throw new InvalidOperationException("Enter the number of slip lines.");
                format.Report.Page.Lines = lines;
                MandiPrintFormat.SaveActive(format);
                MessageBox.Show("Design saved for this Windows user and will be used for Mandi LPT printing.");
            });
        }

        private void RemoveItem_Click(object sender, EventArgs e)
        {
            if (selectedLabel == null || format == null)
                return;
            format.Report.Page.ViewElement.Remove((Element)selectedLabel.Tag);
            selectedLabel.Dispose();
            selectedLabel = null;
            propertyGrid1.SelectedObject = null;
        }

        private void txtPurchyLines_TextChanged(object sender, EventArgs e)
        {
            int value;
            if (format != null && int.TryParse(txtPurchyLines.Text, out value))
                format.Report.Page.Lines = value;
        }

        private void txtpurchyperpage_TextChanged(object sender, EventArgs e)
        {
            int value;
            if (format != null && int.TryParse(txtpurchyperpage.Text, out value))
                format.Report.Page.Purchyies = value;
        }

        private void btnDelete_Click(object sender, EventArgs e) { Close(); }
        private void headinglabel1_Click(object sender, EventArgs e) { }

        private void Run(Action operation)
        {
            try { operation(); }
            catch (IOException ex) { MessageBox.Show("Print format file error: " + ex.Message); }
            catch (UnauthorizedAccessException ex) { MessageBox.Show("Print format access denied: " + ex.Message); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message); }
        }
    }
}
