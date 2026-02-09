using System;
using System.Drawing;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x0200022C RID: 556
	public class DrawListViewColumnHeaderEventArgs : EventArgs
	{
		// Token: 0x0600216D RID: 8557 RVA: 0x000A4A78 File Offset: 0x000A2C78
		public DrawListViewColumnHeaderEventArgs(Graphics graphics, Rectangle bounds, int columnIndex, ColumnHeader header, ListViewItemStates state, Color foreColor, Color backColor, Font font)
		{
			this.graphics = graphics;
			this.bounds = bounds;
			this.columnIndex = columnIndex;
			this.header = header;
			this.state = state;
			this.foreColor = foreColor;
			this.backColor = backColor;
			this.font = font;
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x0600216E RID: 8558 RVA: 0x000A4AC8 File Offset: 0x000A2CC8
		// (set) Token: 0x0600216F RID: 8559 RVA: 0x000A4AD0 File Offset: 0x000A2CD0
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

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06002170 RID: 8560 RVA: 0x000A4AD9 File Offset: 0x000A2CD9
		public Graphics Graphics
		{
			get
			{
				return this.graphics;
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06002171 RID: 8561 RVA: 0x000A4AE1 File Offset: 0x000A2CE1
		public Rectangle Bounds
		{
			get
			{
				return this.bounds;
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06002172 RID: 8562 RVA: 0x000A4AE9 File Offset: 0x000A2CE9
		public int ColumnIndex
		{
			get
			{
				return this.columnIndex;
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06002173 RID: 8563 RVA: 0x000A4AF1 File Offset: 0x000A2CF1
		public ColumnHeader Header
		{
			get
			{
				return this.header;
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06002174 RID: 8564 RVA: 0x000A4AF9 File Offset: 0x000A2CF9
		public ListViewItemStates State
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06002175 RID: 8565 RVA: 0x000A4B01 File Offset: 0x000A2D01
		public Color ForeColor
		{
			get
			{
				return this.foreColor;
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06002176 RID: 8566 RVA: 0x000A4B09 File Offset: 0x000A2D09
		public Color BackColor
		{
			get
			{
				return this.backColor;
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06002177 RID: 8567 RVA: 0x000A4B11 File Offset: 0x000A2D11
		public Font Font
		{
			get
			{
				return this.font;
			}
		}

		// Token: 0x06002178 RID: 8568 RVA: 0x000A4B1C File Offset: 0x000A2D1C
		public void DrawBackground()
		{
			if (Application.RenderWithVisualStyles)
			{
				VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(VisualStyleElement.Header.Item.Normal);
				visualStyleRenderer.DrawBackground(this.graphics, this.bounds);
				return;
			}
			using (Brush brush = new SolidBrush(this.backColor))
			{
				this.graphics.FillRectangle(brush, this.bounds);
			}
			Rectangle rect = this.bounds;
			rect.Width--;
			rect.Height--;
			this.graphics.DrawRectangle(SystemPens.ControlDarkDark, rect);
			rect.Width--;
			rect.Height--;
			this.graphics.DrawLine(SystemPens.ControlLightLight, rect.X, rect.Y, rect.Right, rect.Y);
			this.graphics.DrawLine(SystemPens.ControlLightLight, rect.X, rect.Y, rect.X, rect.Bottom);
			this.graphics.DrawLine(SystemPens.ControlDark, rect.X + 1, rect.Bottom, rect.Right, rect.Bottom);
			this.graphics.DrawLine(SystemPens.ControlDark, rect.Right, rect.Y + 1, rect.Right, rect.Bottom);
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x000A4C90 File Offset: 0x000A2E90
		public void DrawText()
		{
			HorizontalAlignment textAlign = this.header.TextAlign;
			TextFormatFlags textFormatFlags = (textAlign == HorizontalAlignment.Left) ? TextFormatFlags.Default : ((textAlign == HorizontalAlignment.Center) ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Right);
			textFormatFlags |= TextFormatFlags.WordEllipsis;
			this.DrawText(textFormatFlags);
		}

		// Token: 0x0600217A RID: 8570 RVA: 0x000A4CC8 File Offset: 0x000A2EC8
		public void DrawText(TextFormatFlags flags)
		{
			string text = this.header.Text;
			int width = TextRenderer.MeasureText(" ", this.font).Width;
			Rectangle rectangle = Rectangle.Inflate(this.bounds, -width, 0);
			TextRenderer.DrawText(this.graphics, text, this.font, rectangle, this.foreColor, flags);
		}

		// Token: 0x04000E82 RID: 3714
		private readonly Graphics graphics;

		// Token: 0x04000E83 RID: 3715
		private readonly Rectangle bounds;

		// Token: 0x04000E84 RID: 3716
		private readonly int columnIndex;

		// Token: 0x04000E85 RID: 3717
		private readonly ColumnHeader header;

		// Token: 0x04000E86 RID: 3718
		private readonly ListViewItemStates state;

		// Token: 0x04000E87 RID: 3719
		private readonly Color foreColor;

		// Token: 0x04000E88 RID: 3720
		private readonly Color backColor;

		// Token: 0x04000E89 RID: 3721
		private readonly Font font;

		// Token: 0x04000E8A RID: 3722
		private bool drawDefault;
	}
}
