using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x02000230 RID: 560
	public class DrawListViewSubItemEventArgs : EventArgs
	{
		// Token: 0x06002190 RID: 8592 RVA: 0x000A4F40 File Offset: 0x000A3140
		public DrawListViewSubItemEventArgs(Graphics graphics, Rectangle bounds, ListViewItem item, ListViewItem.ListViewSubItem subItem, int itemIndex, int columnIndex, ColumnHeader header, ListViewItemStates itemState)
		{
			this.graphics = graphics;
			this.bounds = bounds;
			this.item = item;
			this.subItem = subItem;
			this.itemIndex = itemIndex;
			this.columnIndex = columnIndex;
			this.header = header;
			this.itemState = itemState;
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06002191 RID: 8593 RVA: 0x000A4F90 File Offset: 0x000A3190
		// (set) Token: 0x06002192 RID: 8594 RVA: 0x000A4F98 File Offset: 0x000A3198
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

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06002193 RID: 8595 RVA: 0x000A4FA1 File Offset: 0x000A31A1
		public Graphics Graphics
		{
			get
			{
				return this.graphics;
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06002194 RID: 8596 RVA: 0x000A4FA9 File Offset: 0x000A31A9
		public Rectangle Bounds
		{
			get
			{
				return this.bounds;
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06002195 RID: 8597 RVA: 0x000A4FB1 File Offset: 0x000A31B1
		public ListViewItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06002196 RID: 8598 RVA: 0x000A4FB9 File Offset: 0x000A31B9
		public ListViewItem.ListViewSubItem SubItem
		{
			get
			{
				return this.subItem;
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06002197 RID: 8599 RVA: 0x000A4FC1 File Offset: 0x000A31C1
		public int ItemIndex
		{
			get
			{
				return this.itemIndex;
			}
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06002198 RID: 8600 RVA: 0x000A4FC9 File Offset: 0x000A31C9
		public int ColumnIndex
		{
			get
			{
				return this.columnIndex;
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06002199 RID: 8601 RVA: 0x000A4FD1 File Offset: 0x000A31D1
		public ColumnHeader Header
		{
			get
			{
				return this.header;
			}
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x0600219A RID: 8602 RVA: 0x000A4FD9 File Offset: 0x000A31D9
		public ListViewItemStates ItemState
		{
			get
			{
				return this.itemState;
			}
		}

		// Token: 0x0600219B RID: 8603 RVA: 0x000A4FE4 File Offset: 0x000A31E4
		public void DrawBackground()
		{
			Color color = (this.itemIndex == -1) ? this.item.BackColor : this.subItem.BackColor;
			using (Brush brush = new SolidBrush(color))
			{
				this.Graphics.FillRectangle(brush, this.bounds);
			}
		}

		// Token: 0x0600219C RID: 8604 RVA: 0x000A5048 File Offset: 0x000A3248
		public void DrawFocusRectangle(Rectangle bounds)
		{
			if ((this.itemState & ListViewItemStates.Focused) == ListViewItemStates.Focused)
			{
				ControlPaint.DrawFocusRectangle(this.graphics, Rectangle.Inflate(bounds, -1, -1), this.item.ForeColor, this.item.BackColor);
			}
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x000A5080 File Offset: 0x000A3280
		public void DrawText()
		{
			HorizontalAlignment textAlign = this.header.TextAlign;
			TextFormatFlags textFormatFlags = (textAlign == HorizontalAlignment.Left) ? TextFormatFlags.Default : ((textAlign == HorizontalAlignment.Center) ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Right);
			textFormatFlags |= TextFormatFlags.WordEllipsis;
			this.DrawText(textFormatFlags);
		}

		// Token: 0x0600219E RID: 8606 RVA: 0x000A50B8 File Offset: 0x000A32B8
		public void DrawText(TextFormatFlags flags)
		{
			string text = (this.itemIndex == -1) ? this.item.Text : this.subItem.Text;
			Font font = (this.itemIndex == -1) ? this.item.Font : this.subItem.Font;
			Color foreColor = (this.itemIndex == -1) ? this.item.ForeColor : this.subItem.ForeColor;
			int width = TextRenderer.MeasureText(" ", font).Width;
			Rectangle rectangle = Rectangle.Inflate(this.bounds, -width, 0);
			TextRenderer.DrawText(this.graphics, text, font, rectangle, foreColor, flags);
		}

		// Token: 0x04000E91 RID: 3729
		private readonly Graphics graphics;

		// Token: 0x04000E92 RID: 3730
		private readonly Rectangle bounds;

		// Token: 0x04000E93 RID: 3731
		private readonly ListViewItem item;

		// Token: 0x04000E94 RID: 3732
		private readonly ListViewItem.ListViewSubItem subItem;

		// Token: 0x04000E95 RID: 3733
		private readonly int itemIndex;

		// Token: 0x04000E96 RID: 3734
		private readonly int columnIndex;

		// Token: 0x04000E97 RID: 3735
		private readonly ColumnHeader header;

		// Token: 0x04000E98 RID: 3736
		private readonly ListViewItemStates itemState;

		// Token: 0x04000E99 RID: 3737
		private bool drawDefault;
	}
}
