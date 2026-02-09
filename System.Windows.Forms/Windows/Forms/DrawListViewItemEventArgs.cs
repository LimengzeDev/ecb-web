using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x0200022E RID: 558
	public class DrawListViewItemEventArgs : EventArgs
	{
		// Token: 0x0600217F RID: 8575 RVA: 0x000A4D23 File Offset: 0x000A2F23
		public DrawListViewItemEventArgs(Graphics graphics, ListViewItem item, Rectangle bounds, int itemIndex, ListViewItemStates state)
		{
			this.graphics = graphics;
			this.item = item;
			this.bounds = bounds;
			this.itemIndex = itemIndex;
			this.state = state;
			this.drawDefault = false;
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06002180 RID: 8576 RVA: 0x000A4D57 File Offset: 0x000A2F57
		// (set) Token: 0x06002181 RID: 8577 RVA: 0x000A4D5F File Offset: 0x000A2F5F
		public bool DrawDefault
		{
			get
			{
				return this.drawDefault;
			}
			set
			{
				this.drawDefault = value;
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06002182 RID: 8578 RVA: 0x000A4D68 File Offset: 0x000A2F68
		public Graphics Graphics
		{
			get
			{
				return this.graphics;
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06002183 RID: 8579 RVA: 0x000A4D70 File Offset: 0x000A2F70
		public ListViewItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06002184 RID: 8580 RVA: 0x000A4D78 File Offset: 0x000A2F78
		public Rectangle Bounds
		{
			get
			{
				return this.bounds;
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06002185 RID: 8581 RVA: 0x000A4D80 File Offset: 0x000A2F80
		public int ItemIndex
		{
			get
			{
				return this.itemIndex;
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06002186 RID: 8582 RVA: 0x000A4D88 File Offset: 0x000A2F88
		public ListViewItemStates State
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x06002187 RID: 8583 RVA: 0x000A4D90 File Offset: 0x000A2F90
		public void DrawBackground()
		{
			Brush brush = new SolidBrush(this.item.BackColor);
			this.Graphics.FillRectangle(brush, this.bounds);
			brush.Dispose();
		}

		// Token: 0x06002188 RID: 8584 RVA: 0x000A4DC8 File Offset: 0x000A2FC8
		public void DrawFocusRectangle()
		{
			if ((this.state & ListViewItemStates.Focused) == ListViewItemStates.Focused)
			{
				Rectangle originalBounds = this.bounds;
				ControlPaint.DrawFocusRectangle(this.graphics, this.UpdateBounds(originalBounds, false), this.item.ForeColor, this.item.BackColor);
			}
		}

		// Token: 0x06002189 RID: 8585 RVA: 0x000A4E12 File Offset: 0x000A3012
		public void DrawText()
		{
			this.DrawText(TextFormatFlags.Default);
		}

		// Token: 0x0600218A RID: 8586 RVA: 0x000A4E1B File Offset: 0x000A301B
		public void DrawText(TextFormatFlags flags)
		{
			TextRenderer.DrawText(this.graphics, this.item.Text, this.item.Font, this.UpdateBounds(this.bounds, true), this.item.ForeColor, flags);
		}

		// Token: 0x0600218B RID: 8587 RVA: 0x000A4E58 File Offset: 0x000A3058
		private Rectangle UpdateBounds(Rectangle originalBounds, bool drawText)
		{
			Rectangle result = originalBounds;
			if (this.item.ListView.View == View.Details)
			{
				if (!this.item.ListView.FullRowSelect && this.item.SubItems.Count > 0)
				{
					ListViewItem.ListViewSubItem listViewSubItem = this.item.SubItems[0];
					Size size = TextRenderer.MeasureText(listViewSubItem.Text, listViewSubItem.Font);
					result = new Rectangle(originalBounds.X, originalBounds.Y, size.Width, size.Height);
					result.X += 4;
					int num = result.Width;
					result.Width = num + 1;
				}
				else
				{
					result.X += 4;
					result.Width -= 4;
				}
				if (drawText)
				{
					int num = result.X;
					result.X = num - 1;
				}
			}
			return result;
		}

		// Token: 0x04000E8B RID: 3723
		private readonly Graphics graphics;

		// Token: 0x04000E8C RID: 3724
		private readonly ListViewItem item;

		// Token: 0x04000E8D RID: 3725
		private readonly Rectangle bounds;

		// Token: 0x04000E8E RID: 3726
		private readonly int itemIndex;

		// Token: 0x04000E8F RID: 3727
		private readonly ListViewItemStates state;

		// Token: 0x04000E90 RID: 3728
		private bool drawDefault;
	}
}
