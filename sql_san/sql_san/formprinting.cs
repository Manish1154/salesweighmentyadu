using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace sql_san
{
	public class formprinting
	{
		private PrintDocument pd = new PrintDocument();

		private Form currentform = null;

		private ArrayList AColumnLefts = new ArrayList();

		private ArrayList AColumnWidths = new ArrayList();

		private int TopMargin;

		private int HeaderHeight;

		private int TotalWidth = 0;

		private bool FirstPage = true;

		private bool NewPage = true;

		private int Row = 0;

		private int CellHeight;

		private StringFormat strFormat;

		public formprinting(Form form)
		{
			this.currentform = form;
			Color backColor = this.currentform.BackColor;
			this.currentform.BackColor = Color.White;
			this.pd.PrintPage += new PrintPageEventHandler(this.printwindowsform);
			PrintDialog printDialog = new PrintDialog()
			{
				Document = this.pd,
				UseEXDialog = true
			};
			if (DialogResult.OK == printDialog.ShowDialog())
			{
				this.pd.DocumentName = this.currentform.Text;
				this.pd.Print();
			}
			this.currentform.BackColor = backColor;
		}

		public formprinting(Form form, bool withdatagridview)
		{
			this.currentform = form;
			this.pd.PrintPage += new PrintPageEventHandler(this.pd_PrintPage);
			PrintDialog printDialog = new PrintDialog()
			{
				Document = this.pd,
				UseEXDialog = true
			};
			if (DialogResult.OK == printDialog.ShowDialog())
			{
				(new PaperSize()).Width = 9;
				this.pd.DocumentName = this.currentform.Text;
				this.pd.Print();
			}
		}

		private void datagridviewprint(DataGridView dgvshow, PrintPageEventArgs e)
		{
			//DataGridViewColumn column = null;
			int left = e.MarginBounds.Left;
			bool flag = false;
			int num = 0;
			this.HeaderHeight = dgvshow.ColumnHeadersHeight;
			foreach (DataGridViewColumn dataGridViewColumn in dgvshow.Columns)
			{
				this.TotalWidth += dataGridViewColumn.Width;
			}
			if (this.FirstPage)
			{
				foreach (DataGridViewColumn column in dgvshow.Columns)
				{
					double width = (double)column.Width / (double)this.TotalWidth * (double)this.TotalWidth;
					Rectangle marginBounds = e.MarginBounds;
					num = (int)Math.Floor((double)(width * ((double)marginBounds.Width / (double)this.TotalWidth)));
					SizeF sizeF = e.Graphics.MeasureString(column.HeaderText, column.InheritedStyle.Font, num);
					this.HeaderHeight = (int)sizeF.Height + 11;
					this.AColumnLefts.Add(left);
					this.AColumnWidths.Add(num);
					left += num;
				}
			}
			while (this.Row < dgvshow.Rows.Count)
			{
				DataGridViewRow item = dgvshow.Rows[this.Row];
				this.CellHeight = item.Height + 5;
				int num1 = 0;
				if (this.TopMargin + this.CellHeight < e.MarginBounds.Height + e.MarginBounds.Top)
				{
					if (this.NewPage)
					{
						foreach (DataGridViewColumn column1 in dgvshow.Columns)
						{
							e.Graphics.FillRectangle(new SolidBrush(Color.LightGray), new Rectangle((int)this.AColumnLefts[num1], this.TopMargin, (int)this.AColumnWidths[num1], this.HeaderHeight));
							e.Graphics.DrawRectangle(Pens.Black, new Rectangle((int)this.AColumnLefts[num1], this.TopMargin, (int)this.AColumnWidths[num1], this.HeaderHeight));
							e.Graphics.DrawString(column1.HeaderText, column1.InheritedStyle.Font, new SolidBrush(column1.InheritedStyle.ForeColor), new RectangleF((float)((int)this.AColumnLefts[num1] + 3), (float)(this.TopMargin + 2), (float)((int)this.AColumnWidths[num1]), (float)this.HeaderHeight), this.strFormat);
							num1++;
						}
						this.NewPage = false;
						formprinting topMargin = this;
						topMargin.TopMargin = topMargin.TopMargin + this.HeaderHeight + 10;
					}
					num1 = 0;
					foreach (DataGridViewCell cell in item.Cells)
					{
						if (cell.Value != null)
						{
							e.Graphics.DrawString(cell.Value.ToString(), cell.InheritedStyle.Font, new SolidBrush(cell.InheritedStyle.ForeColor), new RectangleF((float)((int)this.AColumnLefts[num1]), (float)this.TopMargin, (float)((int)this.AColumnWidths[num1]), (float)this.CellHeight), this.strFormat);
						}
						num1++;
					}
					this.Row++;
					this.TopMargin += this.CellHeight;
				}
				else
				{
					this.NewPage = true;
					this.FirstPage = false;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				e.HasMorePages = false;
			}
			else
			{
				e.HasMorePages = true;
			}
		}

		private void pd_PrintPage(object sender, PrintPageEventArgs e)
		{
			Control item = this.currentform.Controls["header"];
			this.TopMargin = 5;
			Bitmap bitmap = new Bitmap(item.Width, item.Height);
			item.DrawToBitmap(bitmap, new Rectangle(0, 0, item.Width, item.Height));
			PictureBox pictureBox = new PictureBox()
			{
				Image = bitmap,
				Width = e.PageBounds.Width,
				Height = item.Height,
				SizeMode = PictureBoxSizeMode.StretchImage
			};
			pictureBox.DrawToBitmap(bitmap, new Rectangle(0, 0, pictureBox.Width, pictureBox.Height));
			e.Graphics.DrawImage(bitmap, 0, this.TopMargin);
			formprinting topMargin = this;
			topMargin.TopMargin = topMargin.TopMargin + item.Height + 15;
			foreach (Control control in this.currentform.Controls)
			{
				if (control.GetType() == typeof(reportgrid))
				{
					this.datagridviewprint(control as DataGridView, e);
				}
			}
			Control item1 = this.currentform.Controls["footer"];
			bitmap = new Bitmap(item.Width, item.Height);
			item1.DrawToBitmap(bitmap, new Rectangle(0, 0, item1.Width, item1.Height));
			pictureBox = new PictureBox()
			{
				Image = bitmap,
				Width = e.PageBounds.Width,
				Height = item1.Height,
				SizeMode = PictureBoxSizeMode.StretchImage
			};
			pictureBox.DrawToBitmap(bitmap, new Rectangle(0, 0, pictureBox.Width, pictureBox.Height));
			e.Graphics.DrawImage(bitmap, 0, this.TopMargin);
		}

		private void printwindowsform(object sender, PrintPageEventArgs e)
		{
			Bitmap bitmap = new Bitmap(this.currentform.Width, this.currentform.Height);
			this.currentform.DrawToBitmap(bitmap, new Rectangle(0, 0, this.currentform.Width, this.currentform.Height));
			PictureBox pictureBox = new PictureBox()
			{
				Image = bitmap,
				Width = e.PageBounds.Width,
				Height = this.currentform.Height,
				SizeMode = PictureBoxSizeMode.StretchImage
			};
			pictureBox.DrawToBitmap(bitmap, new Rectangle(0, 0, pictureBox.Width, pictureBox.Height));
			e.Graphics.DrawImage(bitmap, 0, this.TopMargin);
		}

		public static Bitmap ResizeImage(Bitmap imgToResize, Size size)
		{
			Bitmap bitmap = new Bitmap(size.Width, size.Height);
			try
			{
				Graphics graphic = Graphics.FromImage(bitmap);
				try
				{
					graphic.InterpolationMode = InterpolationMode.HighQualityBicubic;
					graphic.DrawImage(imgToResize, 0, 0, size.Width, size.Height);
				}
				finally
				{
					if (graphic != null)
					{
						((IDisposable)graphic).Dispose();
					}
				}
			}
			catch
			{
			}
			return bitmap;
		}
	}
}